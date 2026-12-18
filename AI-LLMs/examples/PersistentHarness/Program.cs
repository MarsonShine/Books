using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };

try
{
    if (args is ["--self-test"])
    {
        PolicyTests.Run();
        return 0;
    }
    bool live = false, once = false;
    int? seconds = null;
    Guid? resume = null;
    for (int i = 0; i < args.Length; i++)
    {
        switch (args[i])
        {
            case "--live": live = true; break;
            case "--once": once = true; break;
            case "--seconds" when i + 1 < args.Length: seconds = int.Parse(args[++i]); break;
            case "--resume" when i + 1 < args.Length: resume = Guid.Parse(args[++i]); break;
            default: throw new ArgumentException("Usage: [--live] [--once] [--seconds N | --resume ID]");
        }
    }
    if (seconds is < 1 or > 86400 || (resume != null && seconds != null))
        throw new ArgumentException("Use 1..86400 seconds for new jobs only.");

    using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        { MaxResponseContentBufferSize = 1024 * 1024 };
    IPlanner planner = live ? new ChatPlanner(http) : new DemoPlanner();
    var id = resume ?? Guid.NewGuid();
    var dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "PersistentHarness-v1"));
    var file = Path.Combine(dir.FullName, $"{id}.json");
    using var lease = File.Open(file + ".lock", FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
    var job = resume == null
        ? new Job(DateTimeOffset.UtcNow.AddSeconds(seconds ?? 120), live)
        : JsonSerializer.Deserialize<Job>(File.ReadAllText(file)) ?? throw new JsonException();
    if (job.Live != live)
        throw new ArgumentException("Resume using the same mode (--live or offline).");

    void Save()
    {
        File.WriteAllText(file + ".tmp", JsonSerializer.Serialize(job));
        File.Move(file + ".tmp", file, overwrite: true);
    }

    Console.WriteLine($"Job {id}  deadline {job.Deadline:O}");
    Console.WriteLine($"Checkpoint {file}");
    Save();
    return await new Harness(job, planner, Save).RunAsync(once, stop.Token);
}
catch (OperationCanceledException)
{
    Console.Error.WriteLine("CANCELLED");
    return 130;
}
catch (Exception ex) when (ex is IOException or JsonException or HttpRequestException
    or ArgumentException or FormatException or OverflowException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"ERROR {ex.GetType().Name}: {ex.Message}");
    return 1;
}

sealed record Job(DateTimeOffset Deadline, bool Live)
{
    public int Attempts { get; set; }
    public int Stalled { get; set; }
    public string Feedback { get; set; } = "First attempt";
    public Plan? Best { get; set; }
    public bool Accepted { get; set; }
    public bool ClosedLocally { get; set; }
    public double? MeanSeconds { get; set; }

    // A scheduling estimate, not the request timeout or a confidence bound.
    [System.Text.Json.Serialization.JsonIgnore]
    public double ModelAllowance => Math.Max(0.25, (MeanSeconds ?? 4) * 1.5);

    public void Observe(double seconds) =>
        MeanSeconds = MeanSeconds is double old ? (old + seconds) / 2 : seconds;
}

sealed record Plan(string Left, string Right)
{
    // Return a score only for feasible schedules. Lower is better.
    public (int? End, string Feedback) Check()
    {
        if (Left is null || Right is null || Left.Length + Right.Length != 4
            || !(Left + Right).Order().SequenceEqual("ABCD"))
            return (null, "Use A, B, C and D exactly once.");

        int end = 0, finishB = 0, startC = 0;
        foreach (var row in new[] { Left, Right })
        {
            int t = 0;
            foreach (var task in row)
            {
                if (task == 'C') startC = t;
                t += task switch { 'A' => 6, 'B' => 4, 'C' => 5, _ => 3 };
                if (task == 'B') finishB = t;
            }
            end = Math.Max(end, t);
        }
        string detail = $"{Left}/{Right} end={end}, finishB={finishB}, startC={startC}";
        return startC < finishB ? (null, detail + ", C starts too early") : (end, detail);
    }
}

enum Strategy { Explore, Refine, Local }

static class Policy
{
    public static Strategy Choose(Job job, double secondsLeft)
    {
        if (secondsLeft < job.ModelAllowance || (job.Stalled >= 2 && job.Best != null))
            return Strategy.Local;
        if (job.Stalled == 0 && job.Best?.Check().End is <= 11)
            return Strategy.Refine;
        return Strategy.Explore;
    }

    // Keep row lengths fixed. Test each cross-machine swap, not every schedule.
    public static Plan LocalSearch(Plan? best)
    {
        if (best == null) return new("AC", "BD"); // Alternate A, B, C, D.
        var winner = best;
        int score = best.Check().End ?? int.MaxValue;
        for (int i = 0; i < best.Left.Length; i++)
        for (int j = 0; j < best.Right.Length; j++)
        {
            var left = best.Left.ToCharArray();
            var right = best.Right.ToCharArray();
            (left[i], right[j]) = (right[j], left[i]);
            var candidate = new Plan(new string(left), new string(right));
            if (candidate.Check().End is int end && end < score)
            {
                winner = candidate;
                score = end;
            }
        }
        return winner;
    }
}

sealed class Harness(Job job, IPlanner planner, Action save)
{
    const int MaxAttempts = 6;
    static readonly TimeSpan Reserve = TimeSpan.FromSeconds(2);
    TimeSpan ExploreLeft => job.Deadline - DateTimeOffset.UtcNow - Reserve;

    public async Task<int> RunAsync(bool once, CancellationToken stop)
    {
        if (job.Accepted && job.Best?.Check().End is <= 9)
            return Report("PASS (saved)", 0);
        if (job.ClosedLocally) return Report("BUDGET_STOP", 2);

        while (job.Attempts < MaxAttempts && job.Stalled < 3)
        {
            stop.ThrowIfCancellationRequested();
            if (ExploreLeft <= TimeSpan.Zero) break;

            // Charge the attempt before I/O, so a crash cannot reset the call limit.
            job.Attempts++;
            save();
            var left = ExploreLeft;
            if (left <= TimeSpan.Zero) break;

            var strategy = Policy.Choose(job, left.TotalSeconds);
            bool tight = left.TotalSeconds < job.ModelAllowance;
            Console.WriteLine($"Decision {strategy} left={left.TotalSeconds:F2}s " +
                $"allowance={job.ModelAllowance:F2}s stalled={job.Stalled}");
            Plan? proposal;
            if (strategy == Strategy.Local)
            {
                proposal = Policy.LocalSearch(job.Best);
            }
            else
            {
                using var call = CancellationTokenSource.CreateLinkedTokenSource(stop);
                var timeout = TimeSpan.FromSeconds(Math.Min(30, left.TotalSeconds));
                call.CancelAfter(timeout);
                var input = new Brief(job.Best, job.Feedback, left.TotalSeconds,
                    MaxAttempts - job.Attempts + 1, strategy.ToString());
                var timer = Stopwatch.StartNew();
                try
                {
                    proposal = await planner.ProposeAsync(input, call.Token);
                    call.Token.ThrowIfCancellationRequested();
                }
                catch (OperationCanceledException) when (!stop.IsCancellationRequested)
                {
                    // The true duration is unknown. Keep at least this lower bound.
                    job.MeanSeconds = Math.Max(job.MeanSeconds ?? 0, timer.Elapsed.TotalSeconds);
                    save();
                    return Report("TIMEOUT", 2);
                }
                catch (JsonException)
                {
                    proposal = null;
                }
                job.Observe(timer.Elapsed.TotalSeconds);
                if (ExploreLeft <= TimeSpan.Zero)
                {
                    save();
                    break;
                }
            }

            stop.ThrowIfCancellationRequested();
            if (ExploreLeft <= TimeSpan.Zero) break;
            var (end, feedback) = proposal?.Check() ?? (null, "Return a JSON object with left and right.");
            job.Feedback = feedback;
            int bestEnd = job.Best?.Check().End ?? int.MaxValue;
            if (end < bestEnd)
            {
                job.Best = proposal;
                job.Stalled = 0;
            }
            else job.Stalled++;

            Console.WriteLine($"Attempt {job.Attempts}: {feedback}");
            stop.ThrowIfCancellationRequested();
            if (job.Best?.Check().End is <= 9 && DateTimeOffset.UtcNow < job.Deadline)
            {
                job.Accepted = true;
                save();
                return Report("PASS", 0);
            }
            job.ClosedLocally = tight;
            save();
            if (tight) return Report("BUDGET_STOP", 2);
            if (once && job.Attempts < MaxAttempts && job.Stalled < 3 && ExploreLeft > TimeSpan.Zero)
                return Report("PAUSED", 3);
        }
        return Report(ExploreLeft <= TimeSpan.Zero ? "TIME_LIMIT" :
            job.Stalled >= 3 ? "NO_PROGRESS" : "ATTEMPT_LIMIT", 2);
    }

    int Report(string status, int code)
    {
        Console.WriteLine($"{status} best={job.Best?.Check().Feedback ?? "none"}");
        return code;
    }
}

sealed record Brief(Plan? Best, string Feedback, double ExplorationSeconds, int CallsLeft, string Strategy);

interface IPlanner
{
    Task<Plan?> ProposeAsync(Brief input, CancellationToken token);
}

sealed class DemoPlanner : IPlanner
{
    public Task<Plan?> ProposeAsync(Brief input, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        Plan plan = input.Strategy == "Refine" ? new("AD", "BC") : new("AC", "BD");
        return Task.FromResult<Plan?>(plan);
    }
}

sealed class ChatPlanner : IPlanner
{
    sealed record Completion(Choice?[]? Choices);
    sealed record Choice(Message? Message);
    sealed record Message(string? Content);

    readonly HttpClient http;
    readonly Uri endpoint;
    readonly string model;

    public ChatPlanner(HttpClient client)
    {
        http = client;
        endpoint = new Uri(Required("AGENT_ENDPOINT"), UriKind.Absolute);
        if (endpoint.Scheme != "https" && !(endpoint.Scheme == "http" && endpoint.IsLoopback))
            throw new ArgumentException("Use HTTPS or a local HTTP endpoint.");
        model = Required("AGENT_MODEL");
        if (Environment.GetEnvironmentVariable("AGENT_API_KEY") is { Length: > 0 } key)
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
    }

    static string Required(string name) => Environment.GetEnvironmentVariable(name)
        ?? throw new ArgumentException($"Set {name} for --live.");

    public async Task<Plan?> ProposeAsync(Brief input, CancellationToken token)
    {
        const string goal = """
            Schedule A=6, B=4, C=5, D=3 minutes exactly once on two machines.
            Both start at zero. No idle time, preemption or overlap on a machine.
            C must start at or after B finishes. Finish both machines within 9 minutes.
            For Strategy Explore, build a fresh schedule, changing the assignment
            if an earlier one failed. For Refine, try a minimal edit of Best
            (swap or move a task) to close the remaining gap.
            Improve on Best using Feedback. ExplorationSeconds is your search budget,
            not machine time. CallsLeft includes this call.
            Return only JSON {"left":"...","right":"..."} with task letters in order.
            """;
        var request = new
        {
            model,
            messages = new[] { new { role = "user", content = goal + "\n" + JsonSerializer.Serialize(input) } }
        };
        using var response = await http.PostAsJsonAsync(endpoint, request, token);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<Completion>(token);
        var content = body?.Choices?.FirstOrDefault()?.Message?.Content
            ?? throw new HttpRequestException("Expected choices[0].message.content.");
        return JsonSerializer.Deserialize<Plan>(content, JsonSerializerOptions.Web);
    }
}

static class PolicyTests
{
    public static void Run()
    {
        var job = new Job(DateTimeOffset.MaxValue, false);
        void Expect(double left, Strategy expected)
        {
            var actual = Policy.Choose(job, left);
            Console.WriteLine($"estimate={job.ModelAllowance:F2}s left={left}s " +
                $"best={job.Best?.Check().End ?? 0} stalled={job.Stalled} => {actual}");
            if (actual != expected) throw new InvalidOperationException($"Expected {expected}");
        }

        Expect(10, Strategy.Explore);
        job.Best = new("AC", "BD");
        job.Observe(2);
        Expect(10, Strategy.Refine);
        job.Observe(14); // (2 + 14) / 2 = 8, allow 12 seconds.
        job = JsonSerializer.Deserialize<Job>(JsonSerializer.Serialize(job))!;
        if (job.ModelAllowance != 12) throw new InvalidOperationException("Timing lost");
        Expect(10, Strategy.Local);
        Expect(12, Strategy.Refine);
        job.Stalled = 1;
        Expect(12, Strategy.Explore);
        job.Stalled = 2;
        Expect(12, Strategy.Local);
        if (Policy.LocalSearch(job.Best).Check().End != 9 ||
            Policy.LocalSearch(new("ABC", "D")).Check().End == 9)
            throw new InvalidOperationException("Unexpected local result");
        Console.WriteLine("Policy tests passed");
    }
}
