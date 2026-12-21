# L09 · Optimizing AI Agents: Prompts vs. Weights (GEPA, GRPO)

> **课程**：Stanford CS329Z: Engineering AI Agents（2026 秋季）  
> **讲次**：L09 · Lecture 9  
> **主讲**：Michael Ryan  
> **时长**：1:20:34  
> **发布**：2026-11-17  
> **来源**：[YouTube 原视频](https://www.youtube.com/watch?v=e_m99aR7_3Q)  
> **字幕**：YouTube 自动英文字幕（`en-orig`，最小修订）  
> **篇幅**：英文约 16,428 词 · 中文约 18,831 字  
> **同讲文件**：[英文原文](L09-Optimizing-AI-Agents-Prompts-vs-Weights.en.md) · [中文译文](L09-Optimizing-AI-Agents-Prompts-vs-Weights.zh.md) · [精华版](L09-Optimizing-AI-Agents-Prompts-vs-Weights.essence.md)

---

## 1. Optimization overview: prompts and weights

**[00:00:05]** Today's lecture is on optimization and I'm very excited to give this lecture because uh I if you recall a few weeks ago when I was presenting on DSPI I mentioned that optimization is the part of DSPI that I worked on most closely. So I'd say I have good background knowledge on some of this optimization stuff and I'm looking forward to teaching it today. Uh let's start with some announcements really quick.

**[00:00:27]** So, first of all, guest lecture next Monday. Um, and so that will be on terminal bench. So, please be sure to come. I think our we'll have two speakers and it should be a really, really engaging talk. Uh, so I actually have a fun story while I was preparing this lecture where I got to feel the AGI a little bit. I have some slides you'll notice that come from a talk that I gave for one of the papers that I'm presenting.

**[00:00:50]** Uh, but the format was completely different. And so I was like, oh, I was talking to D and I was like, do you think it's okay that the format is going to change mid-presentation? And she's like, why don't you just give this to Codeex? Uh, so Codeex went and reverse engineered I I do my presentations in Keynote. So Codex went and reverse engineered how Keynote stores the the data for your presentations and wrote code that was able to convert it to the format of slides that we use for this class.

**[00:01:15]** So you can kind of keep an eye out and see if you notice, but I guess uh it was very impressive to me that Codex was able to reverse engineer Keynotes like file structure. Um anyway, let's get started. So uh we're going to start with a quick poll. Um this is a interactive activity and there's no there there is a correct answer, but no shame if you get the wrong answer because this is the point of the activity.

**[00:01:36]** So the poll is going to be uh which prompt is the best for palm 2L uh instruction tuned. So this is an old Google model. I specified the model just in case that updates your belief on which prompt is the best because it is model specific. But we have three options here. We have let's think step by step uh as like a a suffix to a math problem and then you give it and try to have it solve the math problem.

**[00:02:01]** We have take a deep breath and work on this problem step by step. Uh and we have let's combine our numerical command and clear thinking to quickly and accurately decipher the answer. So uh let's do a show of hands. And again, there is a correct answer, but there's going to be no shame if you get it wrong. Uh, so raise your hand if you think it's A.

**[00:02:19]** All right, we got maybe roughly a third of the class. Uh, how about raise your hand if you think it's B? Um, okay, this is pretty even. I I'd say maybe another third. And then how about C? Who thinks it's C? And obviously that should be a third, too. So good. I'm glad everyone participated. We we summed to one. Uh, the correct answer uh is actually the second one.

**[00:02:39]** Take a deep breath and work on this problem step by step, which I think was probably a bit unintuitive. I know some of you did get it correct, but uh there isn't really a clear reason why you'd expect this prompt to be better than another. Um now, we'll talk a little bit about how prompt engineering is changing because models are getting better. But, uh I think the interesting motivation here is you wouldn't really know a priority that one prompt is going to be better than another.

**[00:03:04]** So what we have to do is set up evals and run these prompts and see which one actually works the best. And this is the whole idea of optimization. So uh optimization enables us to specify intent through data and eval uh which allow us to improve our system. Uh and this is opposed to how you would normally specify intent through actually how you build the system or how you write up prompts for different component components in your system.

**[00:03:27]** Um and today we're going to break down common optimization algorithms and when to use each of them. So the learning objectives for today are uh to identify when to use uh optimization for AI systems uh describe various common context and weight optimization algorithms uh and differentiate times to use each optimization strategy. So the way we're going to go about this uh here's our lecture overview for today.

**[00:03:52]** We're going to start with a brief section about what conditions do you need to optimize an AI system. Um then we'll talk about context optimization for a bulk of the class and weight optimization. So different uh prompt optimization algorithms and then different RL and distillation algorithms. Uh then we will talk about optimization with agents. So using agents as your engine for optimization. Uh and then finally we'll have a brief discussion of like which strategy should you use in practice uh depending on your situation.

**[00:04:21]** So any questions before we dive into the conditions for optimization? Cool. Uh oh, we got no questions. Okay. So then first conditions for optimization. So I'm going to pull up a slide that we have talked about uh before which is these three pillars of AI systems. Uh and so we have the data uh you'll remember this from the frameworks lecture potentially uh data rollouts demonstrations human feedback.

**[00:04:48]** This is all the data that can power our system. We have the system which is actually the language model or workflow or the agent. And then we have a metric or evaluation benchmark uh where we measure things like pass rate, exact match, LM judge or things like cost and latency.

## 2. The three components of optimization

**[00:05:02]** And so if we have all of these things uh these are these are the necessary components to optimize an AI system. You need all three. You need to first build your system, collect data that you're going to use to optimize a system and have some way of measuring the impact of your optimization. Um, I think a question that comes up a lot, uh, especially when I talk about some of the prompt optimization work I've done in the past is like, is context optimization necessary today?

**[00:05:26]** I think it's a good question. Uh, so, uh, the questions as it's usually asked is like, do we really need to fiddle with prompts anymore or aren't models just going to get better with scale? Uh, I think to answer to these questions is actually less about fiddling with prompts. So no, maybe we don't need to fiddle with prompts. And yes, models are going to get better with scale, but context optimization is actually about more than prompt optimization.

**[00:05:50]** So I know that my motivating example a second ago was telling the language model to breathe. Um, but we're going to talk about some more serious cases in a bit, but really the reason you want to use uh context optimization is that it's useful for last mile adaptation. So what do I mean by that? Well, uh, the companies are going to get the model to be as good as they can at every general task.

**[00:06:11]** Um, but at the end of the day, when you're building a system that has to fit a specific purpose and solve a specific problem, uh, there's this last little bit of adaptation that needs to happen to make the model really good at exactly what you're trying to do. And, uh, the way you can actually do this last mile adaptation, there's several ways. I mean, we'll talk about context and weights.

**[00:06:32]** I mean, you could really really um design your system very very carefully. Specify every single bit of your intent in the prompt uh or other components of the system to make this happen. Um and that's like one way to do last mile adaptation. But another way to do last mile adaptation is that you can set up an eval and say if I can score 100%on this, I will feel that my system really understands what I'm trying to accomplish.

**[00:06:56]** And then you can optimize your system to score well on the eval. Um, so I think this is a reason why you'd want to use context optimization. Uh, prompt optimization. I I'm calling it context optimization cuz I do think prompt optimization calls to mind things like fiddling with uh the exact wording of things and that is less necessary with language models today. They're getting very very good.

**[00:07:15]** Uh, but context optimization I believe is something that's here to stay. Um, so any questions about is this necessary? Nice. Then uh let's talk about when to optimize. So uh you should optimize when you have data and eval for your particular domain um and the examples and feedback can communicate the requirements that would otherwise be difficult to specify in the prompt or the way you've architected the system.

**[00:07:43]** So um I think an example that you might recall is we had the uh email uh email parsing instance where we were trying to get the date and time of calendar events from emails so we could add them to our calendar. And I think something that was nice about that is we were able to write a very simple prompt like extract the date and time.

**[00:08:01]** Uh but there was more in our intent than was specified in what we actually wrote there. We cared about um for system purposes. We cared that it was using like whatever ISO compliant date format that we could parse uh to actually run this and run it on the and then send it off to the calendar app. Uh and we cared that if there were multiple events that that was handled somehow.

**[00:08:20]** Um and like there was like ways that we were not writing this into our exact specification. Um so this is an instance of where context optimization be can be useful because we can learn the underlying hidden parts of your intent and put that into the system. Um so sometimes proper eval convey your intent better than uh uh better than you could actually have written. Uh and then you can tune the system to fit these evals.

**[00:08:46]** Um and then uh if the system has many complex components that are difficult to tune manually uh it's also a reason to use automatic optimization. And so what are some of the benefits of optimization? Uh the system uh appreciates greater reliability. Um so if you can optimize your system on some eval, you know, one of the metrics you can optimize for is reliability and like making sure that your system behaves the same way every time.

**[00:09:10]** Uh domain adaptation. We've kind of already talked about this, but you can specialize your system. Um lower cost and latency. Uh this is in particular something that you could see with uh I think actually if back to that email example, we showed that you could use a larger model and then have a smaller model perform just as well. So you're saving money. Um or we'll talk about weight distillation in a bit, but this is another strategy where you have a larger model that's your teacher and you try to distill it into a smaller model for cost savings or efficiency.

**[00:09:40]** Um the other benefit you get is learning from experience. So over time the system can evolve uh and adaptability. So as uh underlying things change like let's say um we build our whole calendar tracking application with GPT 5.4 uh and then GPT 5 uh 6.1 comes out next or you know someday GPT7 is going to come out. Um and we care that our system still works with the new models then we can reoptimize the system.

## 3. Re-optimizing when models change

**[00:10:05]** Uh if we've set up good evals, we can reoptimize when a new model comes out and ideally we're just getting the best performance we can at every generation. So uh any questions about the conditions for when to optimize otherwise we'll we'll jump into some context optimization algorithms. Cool. Uh all right, let's talk first about so we're going to break context optimization into a few uh key approaches.

**[00:10:34]** Uh the first one we're going to talk about is fshot optimization. Um so uh to recall uh what fshot prompting is. Uh so this this is somewhat classic uh work at this point when uh some of the original GPT models were coming out. Uh there's this paper that large language models are fshot learners. And what does that mean? Well, you can give several examples of how to solve your task in a prompt.

**[00:10:56]** Uh and this will help the model get better at solving your prompt or following your prompt. So in addition to a task description uh such as translate English to French uh you can show a few examples of your task and you don't have to update the weights uh but the model will learn from these examples. So we have sea otter to well I don't actually speak French but I'm assuming this is like lu or something like that.

**[00:11:22]** I don't know if that was correct pronunciation. Apologies if uh if you do speak French, but so we we do have all of these um examples and then ideally when we give a new example, the model will be better at understanding what we're trying to do here. Um and so the first paper I want to talk about for fot optimization uh just kind of to motivate some of the methods, but I don't know this strictly necessary anymore is fantastically ordered prompts and where to find them.

**[00:11:47]** So this was a paper in 2022. It won some awards. It was a very very well-received paper. Um the idea was the authors had found this problem which is when you have few shot examples that you want to put in the prompt the ordering the model is actually very sensitive to the ordering that you put it in. Um and so they wanted to find what is the best fantastically ordered prompt uh and how do you find that?

**[00:12:10]** Uh so uh the way that they uh that set up this task here is this is like a uh sentiment classification task. Um, and so they have these movie reviews. Uh, and so, uh, it has, uh, an example here has a way of seeping into your consciousness, which come comes from a positive movie review. Um, and so they have all of these train examples, um, and they want to try to permute the order, uh, put it through the pre-trained language model and then, uh, have the language model classify what sentiment came from the text.

**[00:12:42]** Um and so the main idea behind the motivation and this is remains true of other few shot optimization strategies although less of them are about optimizing the order these days. Um but uh the idea is actually try a bunch of prompt orderings in this case orderings but in other cases just try a bunch of prompts on the train set and measure how this uh changes labels on the probing set.

**[00:13:04]** So in this paper they call it a probing set. Uh we'll also call it like a dev set. Um, and then what they do, uh, in this paper, it's not something that all papers do, is they ignore the ground truth labels on the probing set. Uh, and they're actually just trying to optimize statistics about the way that the probing set, uh, is parsed. So, let me just make sure that this setting makes sense.

**[00:13:25]** We have examples like this. We're going to put them all in the prompt in various different orders. We're going to run it on a probing set where we just give one example at a time and have the model produce sentiment. And so, we have things like the ending is universally panned zero. So the model classified that as negative sentiment uh features multiple endings, one that's positive sentiment and so on.

**[00:13:44]** And so we have our whole probing set. Uh and then I'm going to break down what these uh equations actually are showing. But any questions about what the sort of method is here of like permuting the order and then running it on a probing set. Cool. Uh so then here is uh what the global uh entropy is measuring. So um the actual math behind it uh I'm not going to assume you understand or not but I'm going to show you an example.

**[00:14:13]** Uh so uh this is an example of a of a sequence from the probing set that would get high global entropy. Uh because the entropy is measuring something about the compressibility of the distribution. And so we say uh the ending is universally panned get a zero. Features multiple endings we get a one. Hard to sit through get a zero. Nice movie gets a one. You can see there's a distribution of uh scores here uh of of labels.

**[00:14:37]** Uh whereas a low global entropy the model has maybe collapsed to always saying the same output. Um and so uh this is a lot easier to specify uh that the the idea of entropy is like how compressible is the distribution. You could very easily say uh the model always outputs zero. It's a lot harder to specify what is the rule that the model is operating under under this probability distribution.

**[00:15:01]** So this would be an instance of getting high global entropy. U the other metric they have is local entropy.

## 4. Log probabilities and preference signals

**[00:15:07]** And so this is actually for a particular output. They they do average over the outputs but for a particular output we can look at the log props of the model. Um and so if you remember back to my large language model lecture, we talked about how the model outputs a probability of each token. And so we look at the log props of outputting 0 and one for the ending is universally panned.

**[00:15:25]** And so here uh the uh log props are pretty uniform between the two. Uh, so this is considered high local entropy. And then, if the model is very confident about one answer than another, then it's considered low local entropy. And so, on a single example, it might be good to have low local entropy, um, because the model is just confident if it's an obvious example.

**[00:15:44]** But their idea is, like, over the whole probing set you want to have somewhat high local entropy, uh, because it means the model is, like, kind of considering the options and it's less obvious. So at least that's the intuition, uh, although when we look at the results, I do think, uh, global entropy tends to be the better way deciding the prompt ordering. But uh here are the results for GPT3, 2.7B uh and 175B.

**[00:16:08]** I think uh I don't remember the names of the models, but this is like back when we were calling them uh Da Vinci, ADA, Babage, all of this. Uh but these are roughly approximations of the model size. And so you could see on all of these data sets when they did this search, um Oracle is like if you actually looked at how it scored on the dev set.

**[00:16:25]** So this is the best ordering you could possibly find. And then global entropy was looking at when we shuffle them and look at the the entropy of the probing set. Uh we picked based on that. Uh then uh this was the best method you know besides oracle which they they didn't bold because that's the truly best score you could possibly achieve. And you can see that they were able to find better prompt orderings than like random chance and and sometimes it was a significant lift.

**[00:16:48]** You can see like uh several like 8%lifts and stuff like that. Um so the idea was just use the probing set and measure the ordering accuracy. Uh any questions about that? I think the main thing to understand is this motivation of like trying a bunch of things in the prompt and seeing how it affects the outcome. Cool. Then let's talk about bootstrap reasoning. Um so we know uh this is another thing to recall.

**[00:17:13]** Chain of thought prompting is important but often these labeled fshot examples don't contain reasoning. Uh so I just showed you those examples of the uh movie probing set. Uh so we have like labels potentially for uh in the probing set the ending is universally panned gets a zero. Uh and so we know that but we don't have like a chain of thought reasoning of like uh well panned is a negative term so clearly people don't like this movie so then I'm going to say it's a negative sentiment.

**[00:17:40]** Um and so uh we want to uh be able to get this chain of thought reasoning somehow uh even when we have unlabeled or unreasoning uh labeled examples we don't have reasoning for them. So one paper that does this is a paper called star um and so the idea is like we can rejection sample our way to mining reasoning traces. So they start with a question that they give to a large language model um and then they generate a rationale and an answer.

**[00:18:07]** So this would be if we were doing this movie review example uh like I gave it the ending is universally panned. I had it say okay I think that that's a negative thing because panned is bad and so I'm going to say negative. So so we produce that. Um here's another example. Uh what can be used to carry a small dog? We give it some choices and it gives us a multiple choice answer.

**[00:18:28]** Um so then if we get it correct uh we get question rationale answer as like a training example and we can use that to fine-tune the language model. Um, if we get a wrong answer, uh, we give it a hint, uh, which in this paper what they do is they actually just say next to the next to the correct answer they say hint, uh, this is correct, and then they have it generate the reasoning for that, and, uh, then it should definitely get the correct answer; otherwise, you're working with a really stupid model.

**[00:18:53]** Um, and then, uh, they use that as training examples and then they fine-tune the model on that. Um, and so, um, the actual key thing I wanted to talk about here is the the idea, so there's fine-tuning in this meth method, right? We we produce these examples and we fine-tune the model and that works great. But actually uh we can bootstrap reasoning and we don't even need to fine-tune.

**[00:19:13]** We can do context optimization. Um so uh this comes from the uh DSPI paper uh itself in 2023. But the idea was we just uh run the input through the model or like LM system. We generate reasoning and output and then we test it on a metric. Uh if we score well, we keep this as an example. Um and then we we can run another input through uh we score uh poorly then we discard it and then what we do is just try out different combinations on the dev set.

**[00:19:42]** So we have all of these examples that we saved. We throw them into the context of the model and see how does it score on our dev set. Uh if this combination scores well then this is maybe a good optimized fshot prompt uh set. Otherwise we just keep randomly sampling and trying again. Um and so uh this is uh called bootstrap random search. Um so basically uh this is a way of representing what I just described.

**[00:20:07]** We run the data through the system several times.

## 5. GEPA: reflective prompt evolution

**[00:20:10]** We find which ones score well uh and we keep those and then we just take these as examples and we slot them into our system, test it over the dev set, search combinations of these and then see which one scores the best. And if I look at the results from the DSPI paper, uh, you can see that this bootstrap method, uh, tends to be best performing over, uh, like for example fshot, here is just take the labeled no reasoning type things and just put those, uh, in, uh, and then human train of thought is like actually have the human write the reasoning.

**[00:20:43]** Um so one thing to be careful of is I've been talking about this as like bootstrapping the reasoning. Technically, this also works for bootstrapping labels uh which is what vanilla is here. But uh in the chain of thought instance, we are bootstrapping the reasoning and you can see that this leads to the best performance to do this sort of like rejection sampling approach where we throw out instances that don't score well.

**[00:21:02]** Uh yes, question. >> So in the com different combinations, what are you like interchanging? >> Yeah, so the question is for the different combinations, what are you interchanging? Uh you're actually just we have a set that we said um the model scored well on these instances. So let's say we have 30 examples now, 30 fshot examples. Uh and we we specify with a hyperparameter we want to put six in context.

**[00:21:23]** So we randomly sample six of them. Put them in context. Run the whole program on the dev set and see what it scores. Then we randomly sample another six, run it, see how it scores. It's a very very simple method. All you're doing is changing what few shots examples are there. And the way that we got the few shot examples was this rejection sampling. Does that make sense?

**[00:21:41]** Awesome. Good question. I'm glad we had the clarifying question. Any other questions? Awesome. Now I'm going to So this is fshot optimization. Now I'm going to talk about something uh that I'm kind of bunching a lot of papers under this umbrella, but I'm going to call it reflective optimization. Uh and the way we're motivating this is reflective optimization is about uh running the program in some way and reflecting on what went well, what could be better and improving the system based on that.

**[00:22:10]** Um so the first one that I will talk about is a 2024 paper called large language models as optimizers or they call their method OPRO. Um and so uh this was a Google DeepMind paper and they uh it's a simple idea. Um so they start with um running a generated solution uh through a meta prompt here where they have all of these different solutions that they've tried.

**[00:22:40]** Uh so so I guess the generated solutions. So let's say this is like um uh a math setting here. Um so we're going to this is actually the paper that had the the take a deep breath thing. So let's let's use that as our motivating example. So we we say take a deep breath and let's uh think step by step and then we run it on a whole bunch of math problems that give us scores for how accurately we scored on the math problems.

**[00:23:02]** And we now have the combination of what we generated as a potential prompt and the score that it got. So we have take a deep breath that got 80. We have um think step by step that got 76. We have all of these and we just put this into a prompt and we give that to a language model and say given all of these past things that we've tried and how well they scored, what else should we try?

**[00:23:27]** Um, and so you allow the LM to see past instructions, how good they were, and ask them to write a new instruction. So an example of this, uh, this is what goes into the meta prompt. So you say something like, I have some text along with their corresponding scores. Uh, they're arranged in ascending order based on their scores. Um, and so here's one. Let's figure it out.

**[00:23:44]** That scored 61. Let's solve the problem that scored 63. We give a bunch more examples. And then this part is like about telling it how this will actually be used. Uh, and says, write your new text that is different to the old ones. And has a score as high as possible. Write the text in square brackets. And so it's a very simple idea. Just throw everything at a language model and see what it does.

**[00:24:04]** And you'll see actually uh maybe this paper was pretty preient because this comes back with agents. Just throw everything at them and and see what it does and it starts to work. Uh but uh they find here's the table where I pulled that um poll at the beginning of class from. Uh they say let's think step by step that got an accuracy of 71.8. Um, this comes from, you know, the chain of thought paper itself.

**[00:24:26]** And then, uh, when they used PaLM to optimize itself, uh, then they said, "Take a deep breath," and that scored highest. Uh, when they used GPT4, uh, that's what came up with that other prompt that I showed you about numerical command, and that was still better than the original chain of thought, uh, prompt, uh, but not quite as good as this "take a deep breath" idea.

**[00:24:45]** Um, so any questions about about this first fora into reflective optimization? >> Yes. >> Assuming that they're doing API. >> Yes. Yes. They're using APIs and here they're just using it as that metaprompt model that gets all of the context and writes a new instruction. But yeah, >> I'm asking about the accuracy. So when they when they actually run evaluation, how do they control for the nondeterminis?

## 6. Controlling nondeterminism in evaluation

**[00:25:16]** >> Oh, uh this is a good question. You're saying like how do they control for nondeterminism when they run their evaluation? >> Uhhuh. I'll say two things. So first of all, um the when they did all of their evaluations, uh they actually uh used Palm 2 for it in this paper. So all of these accuracy scores is how well did Palm 2 do on it.

**[00:25:31]** And this is a Google paper, so they weren't using the API in this instance um because they just had direct access to the model. But in practice, we do often have to run evaluations on the API and the kind of gold standard thing is just to like run multiple trials. Uh you just have to account for variance based on that. Yeah, good question. Any other questions?

**[00:25:51]** Uh yes. >> Um is there like I know this is like more of like why like these strategies can help? >> Uh yeah, there's a this is a good question. And the question is like is there an intuition for why these strategies will improve performance besides just the empirical side? Um I think I can say two things that come to mind. Uh first of all is like back in the era where we were doing these like fiddles uh why why uh did it help and then I can say today why it helps.

**[00:26:23]** So back in this era u doing a little fiddling to the prompt um you you can notice things like the model when it writes its own prompt actually gets better performance. And so, uh, part of the intuition for this, uh, and I don't know if there's like any really solid explorations of this, but I, I think the colloquial intuition, uh, and common intuition was that if models write their own prompts, uh, they're seeing things that come more from their training distribution, and so that can lead to better performance because the model is le like, if you write a prompt that's very different from what the model has been trained on, then it's going to potentially perform worse.

**[00:26:58]** And so that was one reason why we wanted models to write their own prompts and and tweak the prompts like this. Um, and like part of the search process is also just trying to find things that were more similar to the training distribution of the model. But that that was back in this era. Now, and I'm going to be talking about prompt optimization algorithms from today.

**[00:27:17]** Now the prompt optimization algorithms are more about getting that last mile specification. And that's really why we do it. It's like you may have forgotten to say you need to do ISO 8,600 format or whatever in the prompt, but when we run it, it can reflect and say I failed because I output the date in the wrong format, so I need to incorporate that in the prompt.

**[00:27:35]** Stuff like that. But it's a good question. Um, there are some theoretical papers on fshot learning as like a Beijian process and stuff like that too. Uh, but I think this is the the for the the quick like one minute answer, that's what I'll say. Um, any other questions? Cool. Um, next paper I'm going to talk about is Meepro V2. Uh, funny name. This is actually uh one of the papers that I was leading.

**[00:28:00]** So, we're going to get into some slides that I had from that. But, uh, the idea is, um, uh, that we are going to start by bootstrapping demonstrations. The same thing that I talked about before of like this rejection sampling, running your program several times and getting these few shot examples. Then, we're going to propose instruction candidates. And the way we do that is like learning as much about your system as we can.

**[00:28:23]** Um just getting that all in context for the model and writing instructions and then we're going to search combinations just like we did in the bootstrap uh search but instead of a random search it'll be like a beige uh search. Um and so let me explain what each of these things is by walking through a quick example. Uh so so these are the slides that uh codeex helped me change the format on.

**[00:28:43]** Um okay, first thing is bootstrap fshot generation. And so we're going to run your training example several times to collect se successful traces of your program and use these as fshot demonstrations. So let's say we have this LM program. It's a very simple program because it has one language model call. Uh but you could have several calls chained together. Uh this is again like a DSPI thing uh like we talked about in the past.

**[00:29:03]** And so our our method is going to be classify iris. Uh this is actually a classic machine learning data set. If you've played around in like uh scikit or some of those libraries, this should be built in. Um and so uh the task is that you get pedal length, pedal width, seepil length, sele width. To be honest, I don't even know what's I'm not a very flower oriented guy.

**[00:29:25]** I don't even know what a sele is. But um uh but you have these four properties of the of the flower. Uh and then you give it to a model and it's supposed to classify which species of iris this this uh this particular plant is. Um and so we have training inputs. Uh these will be several labeled instances of petal length, pedal width, select sele width.

**[00:29:49]** Uh and then we have a metric and that's going to just be like exact match. Did you predict the correct species of uh the flower here? And we're going to run this through. Uh so uh we first run it. It goes runs our program. It produces an output. We run it on the metric. We score it and we got the answer wrong. So, we discard this.

**[00:30:08]** Uh if the output scores poorly on the metric, we discard the trace. Uh then we run it again. Species prediction and it's correct.

## 7. Prompt optimization in practice

**[00:30:15]** So, we're going to save this. Uh and then if the output scores highly, we we keep it. And so, here's just a quick example. It's like here's the properties of the plant. We give the rationale. Let's think step by step. And it goes and it describes what it thinks. And it says it's likely. And that was correct in this instance. So we save this as an example that we would put in the prompt.

**[00:30:33]** Um and so then the next step is instruction proposal. And so uh we collect several details about your task to inform the prompt proposal language model. And so first of all we have program aware grounding. Um, so this is like, we actually run we just give your DSPI code to the model and say, "You know, read this." And it says the task of the program is designed to solve that that it's designed to solve is classifying iris flowers into one of three species based on the given dimensions of their petals and seepoles.

**[00:31:03]** Uh the program uses a language model to predict the species by reasoning through the provided dimensions. So it writes like a description of what is trying to be solved by your program. Uh then data aware grounding. So we actually look at examples from your data set. Uh so here's like examples of doing this classification task and their labels. Um and then we have we feed a sample of this into a language model.

**[00:31:27]** And we say uh the data set appears to have three classes. Satossa, versol, and virginica. Each of the classes has a distinct distribution on the pedal length and pedal width blah blah blah. You know, all of these observations that it makes about about your training data. Note that we don't feed the dev set data. That would be cheating. And so then, uh, we do successful bootstrap program traces.

**[00:31:49]** Uh, and so this is again what we ran here. So we run this example, we get VersaColor. That's not correct. So we discard it. We run this one. We get Virginica. That is correct. So we save this one. And we just run this a bunch of times. And we get uh here's just another example. So we save these. Uh, and then prompting tips. Uh this I think hasn't aged as well as some of the other things.

**[00:32:12]** Uh but this is what we did at the time. So we do don't be afraid to be creative. Um the instruction should include a highstakes scenario that the LM must solve to solve the task. Uh provide the language model with a persona that's relevant to the task or like keep the instruction clear and concise. Uh and so we take all of this program summary, data summary, uh successful traces and tips and we feed this into the language model and we get instructions uh that we can use.

**[00:32:39]** And so what do these instructions look like? They look like uh using the provided pedal length, pedal width, sele width measurements in centimeters, predict the iris species accurately to save a critically endangered species from extinction. Uh or uh given the pedal length, you know, all of these uh provide a step-by-step reasoning for your prediction based on the given measurements. And so we have a few examples.

**[00:33:00]** Uh here's another one about brink of extinction. This is what I'm talking about about some of the tips being about putting in a highstake scenario, which worked really well at the time, but maybe isn't so necessary today. Um and so the last thing we do is optimize the combination of instructions and demonstrations. And so given our set of instructions and demonstrations from the first two steps, we iterative iteratively sample combinations to update our belief that the given instruction or demonstration is good using a Beijian surrogate model.

**[00:33:25]** What does this actually mean? I'll show you visually. So we have all of these uh instructions and demos that we have collected and we have beliefs over all of them on how useful they are and we initialize this uh as a uniform distribution. Uh then uh we're going to sample parameters for our program based on these beliefs. So this is a Beijian search pro problem.

**[00:33:47]** If you're familiar this we use something called a tree structured parson estimator but I won't talk about the details there but you can look into this library called optuna that has a nice implementation of it. Um and so we sample instruction one uh because this is a uniform thing that we're sampling from and demo set two we sampled. Uh so we're going to take these we're going to slot them into our program uh by just changing the prompt to the language model uh and run the whole program on our dev set.

**[00:34:13]** And so we take s we sample a mini batch from the training data uh every few iterations. We also do a full evaluation. So details of that uh you can find in the paper like how we decide like when to do a full evaluation and stuff but us it's mainly hyperparameter tuning. Um and then we uh so we have a subset of our our training examples and then we run that through uh on the updated program.

**[00:34:36]** Uh so here we go run it and we get a good score. And so we update the beliefs based on the mini batch results. And so here we're going to increase the belief that this was a good instruction and increase the belief that that was a good uh set of few shot examples. Uh and then what we do is uh we just repeat numbum batches as a hyperparameter times doing a full evaluation every few iterations.

**[00:34:58]** Um and then uh we just say this was bad, lower those beliefs. This was good, raise those beliefs, raise those ones. Um and then at the end um we when we run the full example, this is like to make sure that it wasn't just noise from the mini batch. Uh, those are the when we run the full example is the when we decide this is the instruction and demo set pair that we actually want to to ship.

## 8. Optimizing a DSPy module

**[00:35:20]** And so we take this uh, here's an example optimize module. So, here we started with: "Given the pedal and sele dimensions in centimeters, predict the iris species.uh" We go, we run this and we say, uh, "Given the critical situation in which the rare species on the brink of extinction," you know, here, and this was like, uh, a lot better. So, that's, uh, okay, that's all for talking about meepro v2.

**[00:35:44]** Any questions about this? Uh, which I'd be happy to answer. Yes. >> For example, it might have like results correct but the incorrect like reasoning process. >> Yeah. The question is do you monitor the things like the reasoning traces and make sure that this is correct? So, uh there are tools for observability that enable you to monitor things but in practice we didn't do any reasoning trace monitoring and stuff.

**[00:36:10]** You could try to make your metric based on that and then enforce that like is like you use an LM as a judge was the reasoning faithful to get to the answer and include that as a part of your metric. Uh, in in this example, and in most of the work, people just have an eval and, they if it scores higher on the eval, it's not it usually, it could reward hack, and it in fact does do some weird things sometimes.

**[00:36:34]** But as models have gotten better, they tend to actually adhere to the instruction, and so, um, yeah, it's a good question, but no, you're not usually doing reasoning monitoring; but you you could. Yeah, another question. >> does this kind of optimization work similarly on newer models models or does it look like a different kind of >> Yeah, the question is does this still work on newer models?

**[00:36:56]** Um, and the answer is yes. Uh, so some I've seen people still reporting results on on Meepro. Uh there are better methods that I'll talk about in a bit uh that you can do even more because models have be become more capable. Uh but this does still work. Yeah, good question. Another question over uh is that the distribution of the instruction and demo sets or are you going to pick one of them?

**[00:37:18]** Uh yeah. So you do uh so the question is like are you optimizing like a distribution over them or do you ultimately pick one? Uh the answer is that we pick one. So we're we're exploring the distribution and then when it's time to like to give a final answer to the user, we just give them one. Although I do think that's kind of interesting. I don't know.

**[00:37:36]** I'd have to think more about if you want to return the distribution and then like let them try to sample from it or something like that. That could be kind of cool. But no, we just we say this is like the one that scored the best and we give them that. Is this essentially a multarm bandit problem? >> Yes. Yeah. The question is, is it a multi-arm bandit problem?

**[00:37:52]** Yeah. And in the paper we talk about that as like the theoretical for formulation, but it is a multi-arm bandit problem. Yes. Good question. Any other questions? Uh, cool. Then we're going to talk about feedback gradients very briefly. Uh, just this one slide. Uh, so there's this library called text grad. Uh, and the idea um, and I think this is like a nice transition to the next method we're going to talk about which has more LLM reflection.

**[00:38:15]** Uh but basically uh you define your program to be this chain of calls and tools and things like that. Uh and then at the end uh you either get the correct answer or not and you have the language model reflect on you know this response could be improved by what uh and then uh basically you back propagate it. So you give the feedback that it got at one stage and you go to the pri previous stage and you say, "Okay, this was the output, this was the uh feedback that the next stage got, uh this was the input that you got, here's all this detail like how could we improve that," and you just back propagate the feedback through your program.

**[00:38:50]** Um, and so they have this example of, "You will answer a reasoning question, think step by step,uh" and then through back propagating based on diffs of, like, uh looking at how it scored on your your loss function. Uh this is all a little bit like they really wanted to match this to pietorch. So they use a lot of terms that come from pietorch and deep learning and stuff but it is all stuff that's happening in text but then you have the loss which is just like you get your score on some eval and then have the language model reflect on it.

**[00:39:21]** Uh but basically by doing this optimization they get a different prompt uh that is more accurate. Um, so I think I didn't talk about this in too much detail. So if you do have questions, happy to answer, but I think this is a motivation for the next method that we'll talk about, which is Jeepa. Uh, any questions? Yes. >> Are you thinking about like or >> Yeah, there's no no.

**[00:39:43]** So this is maybe something that's uh it could be considered a strength or a weakness of this paper, but they really reuse terms from deep learning to not be deep learning things. So So this is not an embedding or anything like that. This is um literally having the model look at uh the response and what output it got and reflect on it and say like what should change based on that.

**[00:40:06]** So so this is I think like the connections to pietorrch are nice but there's there's no uh actual derivative happening here. Yeah, good question. Uh any other questions?

## 9. GEPA and genetic prompt evolution

**[00:40:20]** Cool. Then let's talk about genetic paro prompt evolution. Uh uh which uh the method is called Jeeppa. Um and so this one uh we start by initializing our search space um by writing or whatever our default prompt is. So uh this is also built into DSPI. So you can kind of be thinking like this is the same format we're in. Maybe you think of the iris problem I just talked about or this was actually the exact method I showed you when we were optimizing the prompt for the email thing.

**[00:40:49]** Um and so we start with our default prompts. Uh and this goes into our candidate pool. So we'll start and we just have P 0. So this this will get filled out later, but we start with P 0. Um and we run uh for instance P 0 on our dev set. Uh and so we have multiple tasks in our dev set. Sorry if the text is a little bit small here, but we have task one, task two, task three.

**[00:41:08]** All these are different tasks within our dev set. And we start with P 0 and it it fails all of them. Um, and so, uh, eventually we'll get more of these and you can see they start to succeed on some of these examples and and we'll have modified the prompt to find these. So, you can think of like I'll explain how we do the prompt modification, but you can think we're doing some sort of modifications to the prompt and it starts to succeed on some of these tasks in our dev set.

**[00:41:30]** And so, we take the best candidate per task. And so, how does this work? We look at task one. Um, the only thing that solved it was was prompt three. And so, we save that one. Uh task two uh two different ones solved this one. P1 solved it. Uh prompt one and prompt two also solved task two. So we we pull that over here. Um but we say uh prompt two paro dominates prompt one because uh prompt two also solved task three whereas prompt one only solved task two.

**[00:42:01]** So we'll store pro uh p2. Uh and then task three will look and see it was only solved by t2. So that's another vote to save p2. And so then you you filter uh out just the paro frontier. Um and so we save just the ones that were like paro optimal on our task and we won't be exploring over any that weren't. Um and then we go and we want to create new candidates.

**[00:42:23]** So how do we do that? Uh we're going to sample examples from our train set. We have two strategies to create new candidates. I'm going to talk about one at a time. Uh we sample one candidate for mutation. And so here we sampled P2. Uh and we take a mini batch of data and we run rollouts where P2 is the prompt that we slotted into the program and we obtain feedback on this using our metric u mu and then we reflect to propose a new prompt.

**[00:42:47]** So this is really just run this prompt on your whole mini batch of training examples score it and say what uh looking at the actual outputs what could be improved about this prompt and so this is called reflective prompt mutation. Uh so this was method one. Method two is merging prompts. Uh so this is maybe the evolutionary component. And so we sample you know are we going to use which strategy are we going to use at each step.

**[00:43:14]** And so we here uh select P2 and P3. Remember those were the paro optimal ones uh that we saw. And so the idea here is we might have a multimodule program. Uh and so we might have a call that's like extract the email pick the emoji if we're calling back to that example a few lectures ago. And so uh maybe P2 and P3 they have different prompts for each of those.

**[00:43:36]** But what we want to do is try to select one prompt uh from we want to select the pick emoji prompt from program 3 and the pick uh the extract email from program one uh program two. And so we merge these together into a complete program where we selected pieces of each of them. And so this is called the system aware merge. Um and then uh we are going to again perform a mini batch eval on the new example.

**[00:44:03]** Uh and then did the performance improve? If yes, uh you evaluate on all tasks and add it to our candidate pool so that we know if it's now at the paro frontier. Uh otherwise we discard the new program and we try again and we just loop on this until we run out of budget to do this optimization. So this is the way that uh Jeep works.

**[00:44:22]** Uh and I'll show some examples. Any questions about the method? I know the diagram can be a little bit confusing. Yeah. >> The candidate pool already contains candidates that you previously consider. >> Uh, sorry. The question is, would you add it to the candidate pool if the candidate pool contains things that you didn't consider or sorry, what was the question? >> Why do we add it back to candidate pool if we already sample from the candidate pool sample and had not consider?

**[00:44:49]** Oh, you're saying why do we add it back to the candidate pool to like build off of it again when there's like other things we might not have tried in the candidate pool? Uh yeah, so we're samp we're always sampling from the candidate pool and this is the idea of, like, this sort of, like, like evolution of it is, like, we found something that might be better, we put it in and so now it can be sampled from to build on top of it, but we can still sample some things that we haven't tried yet.

**[00:45:10]** Um and and it's it's constantly growing. So actually most things or I think everything in the candidate pool actually has already been tried. Um, so we're just pulling new things from the candidate pool each time to like try to merge together or build on top of if that makes sense.

## 10. Candidate pools and Pareto frontiers

**[00:45:23]** Yeah, good question. Uh, another question. Yeah, >> the candidate pool just means that like P1 and P2 were created based on P 0. >> Yeah. Yeah. So this is exactly when we're showing the arrows here. This is just saying that P 0 was the initial thing and then we did this reflected prompt mutation to create P1 2 or like Yeah. Or it came from a system where merge from it.

**[00:45:44]** Yeah. It's like from a merge. >> Yeah, I think the arrows come together on a merge. So, I don't think this is showing any merges. Um, >> after like the iteration, do you throw away the nonparto frontier? Like, >> yeah, you I I believe you discard the nonparto frontier because you only you'll only sample from the filtered pool. Uh, so like I don't know, however you want to consider your data structure for the I don't know why my cursor is not appearing.

**[00:46:10]** Yeah, I like maybe they all stay visually here, but uh and like in but yeah, and you're only ever actually sampling from the filtered pool. So if it's not parto dominant, you you to get rid of it. Yeah, good question. Any other questions? Yeah. >> So you start from like one instruction, right? Yeah. And then you like branch out and like but like when you propose and you kind of do it like why not allow models like come up with like an entirely new instruction because otherwise you're like maybe you're like in a local >> Yeah, this is a good question.

**[00:46:37]** And like are you stuck in a local optimum because you started with a certain instruction? Um I think you could probably do something where you mix this together with something like what we did for mero where you generate a bunch of seed instructions. I'm not sure if uh the if locka he's the first author on on this work. I'm not sure if he tried that along the way and if he found it worked or didn't work.

**[00:46:58]** So I have to ask him. Um but it's a good thought. Yeah. Yeah. Uh any other questions? Cool. Um so here's an example. This oops uh this comes from this uh papalon paper um which is doing this privacy preserving inference. And so what they want to do here is issue a user query uh to a prompt creator. And so this user query might have like very user sensitive info in it.

**[00:47:24]** Uh, and you say like, "Uh, here, whatever, here's like all these details, my social security number, whatever.they" They issue this like private prompt, and you take a local model and you rewrite it to be privacy preserving. You send that off to an API based LM to actually do the hardcore reasoning and answering over this question. You get a response, and then you take the original user query and the LLM response, and you aggregate it together to give the personalized final output but, the the API based model never needed to see your private details.

**[00:47:53]** Um, so the baseline prompts that are used in the JEPA paper, which uh, interestingly I noticed are a little bit different than the ones in the Papalon paper. So they they must have tweaked it a little bit uh, or when when they were running the experiments, but basically uh, given a private user query uh, create a privacy preserving request for a powerful external LLM. The LLM may assist without learning private information about the user.

**[00:48:14]** So this is the initial prompt for this part one. We don't optimize the prompt for part two. It's the API based remote model and the prompt is literally the the query. Um and then we optimized the third one which is respond to a user query for inspiration. We found a potentially related request to a powerful external LM and its response. Um and so uh this is the example of how it evolved.

**[00:48:35]** Um and so you can see it started with that base instruction given a private user query create a privacy preserving request. Then it did some expanded privacy strategies. Uh so this is a summary of like what it was trying in the prompt because these prompts get kind of long. Uh, but it said it added detailed guidance on how you identify PII, um, analyze the query intent, things like that.

**[00:48:57]** Um, then branching off of that, and so you can see that got like an 8%boost on whatever the metric was about privacy preservation. Then, uh, it said, "Okay, actually we need to split, uh, and structure the output better." Um, so we're going to ban certain types of, uh, outputs, and like, this is how we'll get a structured output um. Then, do detailed, transparent transformation rationale so explain your rationale better rigorous, exhaustive protocol.

**[00:49:22]** So these again are summaries, but you can see it like learns and branches and builds on top of the prompts um. And some results on Jeepa uh, so these are a bunch of different benchmarks across the top. And then some you'll notice I me, I kind of taught you guys a lot of these methods so you can actually almost understand this full table, except for opto prime, we didn't talk about.

**[00:49:41]** But essentially, um, you could see that Jeepa, and especially Jeepa with the system aware merging uh, tends to get the highest accuracy across all of these benchmarks that they they tested it on. Um so to summarize on context optimization and we'll move on to weight optimization um there are two core strategies that are still useful today which is fshot optimization and reflective optimization. And so you want to bootstrap uh reasoning and output to find useful fshot examples that you could put into your prompt.

**[00:50:13]** Um and then running the task and reflecting on what to change is a strong pattern and evolving the prompt based on the paro frontier is like one of the current ways that's very very good and and just to be clear about what's in the past what's present.

## 11. GEPA for context optimization

**[00:50:26]** Uh Jeppa is still very frequently used today for context optimization. Uh any any questions about this? Yes. >> The applications of algorithms people often maintain large population like 100 things. So so here for complex optimization how many candidates are you Yeah. So the question is like for genetic algorithms usually you have a really wide population pool to sample from and then you sustain population diversity.

**[00:50:52]** Um here the size of your pool is kind of limited by the amount of tasks in your evaluation set actually because of that paro optimal uh point. So it's somewhat up to your run how many things you have in the candidate pool. Um and then um I think that there's certainly interesting ways you could probably build on top of and modify this algorithm to have a more diverse candidate pool.

**[00:51:14]** Uh but currently this the the limit is like that paro frontier requirement. Yeah, good question. Any other questions? Um cool. Then we are going to talk about weight optimization which will be methods that perhaps uh if you've taken a large language model course before you'll be more familiar about. Um so the first one we'll talk about is supervised fine-tuning. Uh so these are these are very very core algorithms very commonly used.

**[00:51:42]** Um so I want you to recall from lecture 2 the cross entropy loss. Uh which we talked about uh it's the sum over every token in the vocabulary of the model. Uh we look at uh when we have an exact output that we are trying to fine-tune on. Uh, we say we score one, uh or, we we set this y variable to one when this is the correct token, uh, and zero when the token is not correct, and then we just look at the log probability of that token and, and then we make it negative because you want lower loss to be a good thing.

**[00:52:12]** So, basically, did we give a high probability to the correct token is our loss function, and then we can do back propagation on this. And so, I also want you to recall instruction fine-tuning, uh, which is when we give all of these instructions such as, "Please answer the following question: what is the boiling point of nitrogen?" And we give an answer. Uh, and we fine-tune.

**[00:52:31]** Basically, we just take all of these as instructions. And then we do the uh cross entropy loss. Um, we run the model and we do the cross entropy loss on the actual outputs we want the model to output and we back propagate. So this is SFT and SFT for agents. Um, what we will typically do is roll out a teacher on agentic tasks. Um then we look at successful trajectories or in some cases we trust the teacher enough that we don't even check that they were successful.

**[00:52:59]** Um and we uh then post-train the student model on these teacher completed tasks. So if we go back to the the figure here, sorry, it's like our uh instruction is going to be whatever prompt we give some agentic task and then our output is like everything the teacher model did to solve that task. Um, and then oops. Uh, then we're going to be focusing on a diversity of tasks and environments and hoping that the student learns the task execution from the teacher.

**[00:53:29]** And so an example of this comes from this open thoughts agent paper. Uh, and they give this task locate all files case insensitive whose names end with.ample.com under the current directory, but ignore anything inside the beta subdirectory. Uh, capture both standard out and standard error of the command uh, for inclusion in the generated task. And then it says okay uh this is the teacher agent.

**[00:53:52]** Um it says I need to capture both standard out and standard error. Uh here it writes a command. Uh the terminal responds with the the response of that command and then it says I should verify. So it outputs the what was captured and it sees that that was correct. So it says both standard out and standard error were captured. Uh this is 48 bytes of content.

**[00:54:12]** Uh I'm going to say that I've completed the task. And so uh in in the open thoughts agent paper, they actually don't even always verify uh the the accuracy of the teacher. They just say we're going to use very capable teachers and hopefully they can solve all the tasks that we've sampled from all of these data sets. Um and then they run this and then they SFT a model on these outputs.

**[00:54:33]** And so this was the the sort of pipeline that they use. They source tasks from a bunch of like uh papers and hugging face repositories and they mix them together uh to find like which ones are useful in conjunction with one another. They filter to a few that they find to be very good. They select a teacher model. Interesting. They they find that you shouldn't always use the best model as a teacher.

**[00:54:55]** We'll talk about the intuition for this a little bit more with on policy distillation, but sometimes like if you're going to use GPD 5.6 six to train like a 3B model. Um, that's not always the best because GPD 5.6 is so much more capable than that 3B model. Um, then you're going to have problems where the model is like not able to learn from it.

**[00:55:16]** Uh, so you want to select a teacher that's actually closer a bit to your student in capabilities. Uh, you generate rollouts from that teacher. Then you filter those rollouts based on some criteria.

## 12. Distillation and rejection sampling

**[00:55:24]** And so they did like different length uh, filtering and stuff, but sometimes your filter might just be was the teacher correct if you have a verifier. And then that's how you get your final recipe for fine-tuning the model. And I put this note here, stay tuned for the agent data lectures because I believe John uh when he teaches that is going to go a lot more in depth about some of these things.

**[00:55:42]** Um but just to show you some results here. Um they show that um data set size on the x-axis and accuracy on the y-axis. As you train on more data from all of these different benchmarks, the model gets better. Uh so SFT is like a nice method uh when you have a strong teacher, you have good data, you can just fine-tune and it looks like, you know, as your data size increases, you can get models that are better and better.

**[00:56:09]** And so uh SFT does a nice job of using a lot of data to over time improve your model. Um and just another example paper uh that I wanted to throw in is Fire Act, which came out a little bit after React. Um and it was about fine-tuning agents. And so the idea here was just take a bunch of these uh questions from all of these data sets uh benchmarks and you run different reasoning design patterns.

**[00:56:33]** Uh I believe we talked about all of these in a prior lecture. So we have chain of thought react reflection. We run a capable teacher model in this case GPT4 and we generate trajectories. Um they do check if they're correct and remove the ones that aren't and then they reformat them into React format and fine-tune llama 2 on it. Uh and then when you get a new question um the language model is able to uh implicitly select which reasoning strategy it uses because it was trained on all of them uh and then solve the task.

**[00:57:05]** And so they fine-tune llama 2 on GBD4 rollouts. And then they find that uh interestingly uh that when you prompt like GBD 3.5 with react for instance, you can actually get llama 2 13b to be better as an agent by doing this fire act. You get 34% accuracy versus 31%. Um and then when you fine-tune GBT3.5 because OpenAI used to have all these APIs that allowed you to fine models, you can even make it better.

**[00:57:30]** Uh, but this was just showing that there's some lift from doing this like teacher based SFT. Any questions about SFT? That should hopefully be a pretty straightforward method, but very very commonly used. >> Yes, >> is the easiest. >> Uh, yeah. So, there's two type there's actually many many distillation algorithms. Yes, people call this distillation. Uh, there's hard distillation, which is what I just talked about.

**[00:57:54]** SFT is like hard distillation. Then we're going to talk about on policy distillation in a bit which is doing more if you have an open weight or like white box model you can do even more from it. Uh here you can do this because you just can take the traces from the teacher model but there's actually cool things you can do if you have access to the weights of the model too.

**[00:58:11]** Good question. Any other questions? Uh cool. Let's talk about reinforcement learning. So reinforcement learning for agents the way that we typically do this is we are going to roll out the student on agentic tasks and reward the student for successfully completing the task. Uh and we will again focus on varying the environments and also task complexity is another thing that you you vary in RL.

**[00:58:34]** Um but verifiability of the task is super key here. Uh what does verifiability mean? Well a lot of times it's like can you get a truly verifiable reward which is nice like for coding you can pass unit tests and stuff like that. Uh you can also use an LM as a judge if verifiability isn't like strictly possible in your environment. Uh but you do need some way of assigning a reward.

**[00:58:53]** Uh and so just to go back to the open thoughts agent paper uh I took the exact same example but here uh we might have like a ground truth of like these this was the expected output. And so if we get an exact match when we compare the output file to the expected output file um then we give it a reward and then the student model gets rewarded for doing that.

**[00:59:12]** And I'll show you algorithmically how that actually happens. Um but yeah, so we just run this u several times uh and and run several tasks to do this. So uh two methods that are used for reinforcement learning. There are many many more than this but two common ones are PO and GRPO. Um and so this comes from this like deepseek math uh paper I believe and they uh you know the paper that actually came up with GRPO.

**[00:59:38]** It's actually kind of interesting cuz uh GRPO is a very very impactful method, but it's like buried on page like 10 of a paper that's talking about like a dozen other things. So, it's kind of an interesting read. But, uh GRPO is actually very very impactful. So, we're going to start by talking about PO. Um the way that PO works is we have our policy model.

**[00:59:56]** This is the model that we're optimizing. We generate an output and then we have we score it in on three different models. So our reward model um will be something that was trained or or is like a verifiable reward from the environment but we train it to score the model. Um we have the reference model which is a unoptimized version of the model and we do this because um in RL you're straying the model from its initial distribution and so you can end up with weird behavior if you don't regularize it back to the base model somehow.

## 13. Reward models and policy gradients

**[01:00:27]** Uh and then we have a value model. And the value model is typically, it doesn't have to be, but it's typically the same as the policy model, but you have it outputting a scalar score for every token. Um so the policy model maybe tries to solve the task. Then for every token, we give it a score of how useful we think this this part of the trajectory was towards getting to the final answer.

**[01:00:47]** And then um we will get a reward from combining the KL divergence from the reference model and what the reward model scored. We get a value per token from the value model. We use generalized advantage estimate uh to assign blame basically to each token and then we this this gives us an advantage and we can use that to update our policy model. So uh like this is kind of what I just talked through but we generate an output uh we get the KL divergence per token we get one reward for the entire output and we get the value per token.

**[01:01:19]** Uh this gives us a per token reward and a per token value. We use this generalized advantage estimate which is how useful is this token compared to other possible tokens that we could have output at this stage. Um and this comes from like a John Schulman paper. Um and then uh ultimately uh we we use that to update the model based on basically was this token better than the average token we could have output.

**[01:01:43]** If yes then we we give the model some boost to make that token more likely. Otherwise uh if it was less useful we degrade that token. And so this is how you kind of RL the model based on the reward. Um so there's some challenges with PO. First of all, there's four models to keep in memory. Um so yeah, all all four of these have to be saved in memory when you're running this.

**[01:02:07]** Uh which the reward model, like I said, could be an external reward from the environment. But certainly the reference model, value model, and policy model all have to be in memory and that gets kind of expensive. Also, there's two models that you have to train at every step. The value model is a trained model that updates as the policy model updates. So you now have two models to take a gradient step on which means you have to have the optimizer state and all of that saved in memory as well.

**[01:02:31]** And it's uh it's also time expensive. Um then there's also several expensive per token steps uh since we're computing the generalized advantage estimate which requires computing the value over all tokens. Um and so you have the forward pass over all of these value uh tokens. Uh and so these are these are some problems I guess with with PO uh that gpo resolves. So if we look at gRPO, we start with uh the policy model and we output several outputs.

**[01:02:58]** Uh so we try to solve the task many many times and this is what this creates what we call a group. Um then we have token level KL still um but our reward is per output and now we have several rewards, right? And so every one of these outputs we gave it a reward. Um and then we get a group advantage. And I'm going to show you this in some uh equations.

**[01:03:20]** But basically um what we look at is uh first of all we have three models to keep in memory. So uh and the reward model like I said doesn't even have to be a model. So we really just care about keeping our policy model and our reference model in memory. We no longer need a value estimate. Um and then uh only one model to train at every step.

**[01:03:38]** Uh and only the KL is per token. Everything else is at the whole output level. Um so this becomes a lot more efficient. Um and so let's talk about how this advantage calculation is done. So how do we do advantage calculation without a value model? Um and so the idea is we actually just compute the zcore for every output reward. So like I said, we have our policy model that outputs all of these different potential rollouts and then our reward model uh gives them let's say it's a coding task actually.

**[01:04:08]** We we try to solve the coding task a dozen times, and maybe three out of those times we we maybe have like 10 unit tests. And so, uh, 70%of the unit tests pass on these three and 60%that pass on these three. And so, our reward is like how many unit tests did we pass, and so then we can compute our advantage based on the mean reward.

**[01:04:28]** Uh so maybe on average we pass 40%of test cases and so some of those rollouts will have passed seven out of 10 some and the average one passed four out of 10. So then a particular output was better than the other outputs. We can say uh because it it had a higher reward and then we divide by the standard deviation. This is how we make it a zcore.

**[01:04:47]** Um uh and so you can say how many standard deviations above the mean was I. And then uh now we have this advantage that we can go and propagate back to the policy model. And so I'm going to show you a scary equation uh but it's kind of simple when you break it down. This is the gpo uh update rule. And so uh let's let's talk about this piece by piece.

**[01:05:08]** So this is the expectation over a prompt pulled from our data set and a group of sampled outputs for that prompt. So this is this whole idea of we're sampling multiple outputs here for a given query that we've sampled from our pool of tasks. Uh we're going to average over the group and average over the number of tokens in the response uh to to get our uh update rule our score.

## 14. GRPO: group-relative advantages

**[01:05:32]** And we are going to look at how important was this token based on our new policy compared to our old. So all this is looking at is how likely was this token to be output by our current policy that we're optimizing divided by how likely was this token to be output by our old policy. So this gives you basically a score. If you get 1.0, it means it was equally likely pre and post our optimization.

**[01:05:53]** Uh if you get above one, it means our optimization has pushed this to be a more likely token. If it's below one, it means this was a less likely token. Uh we multiply this by the advantage, which remember we computed based on how good was this output compared to other outputs. Um, and then this is like a sort of, uh, stability thing where it's like basically you can in RL you could end up pushing the model really, really far down a path that's like the model already knows that this was a good thing to do and, uh, it was ended up being really good, and you could keep pushing it.

**[01:06:26]** So we clip the reward uh to essentially stay within a certain bounds so that we're not over optimizing on a particular trace. That's really good. Um and then and then separately we also make sure we don't deviate too far from the reference model. So we have the KL divergence here and this uh and I think like probably if this is the first time you're seeing the equation you probably didn't understand it fully from what I just presented but hopefully this gave you an intuition of what GRPO is doing.

**[01:06:53]** So any questions about that? Um otherwise I'll talk about a real world example. Um so this comes from the DeepSseek R1 paper. Uh and essentially uh they take the base model and they run RL on it to produce DeepSseek R10. Uh then they sample from that to get reasoning prompts that they then use to cold start SFT for the base model again. Uh and they run RL on that and they do this sort of iterative process and then now they have SFT again and RL again and this is how they produce DeepC R1.

**[01:07:22]** So I wanted to show this just to make the case that like people use uh you can actually RL from from nothing to get a model that can actually do reasoning. Uh but in practice people typically SFT and then RL. Um and then we have GRPO versus PO for Deepseek R1. And you can see that they find that GRPO was better uh on doing these math tasks which is nice because it's also simpler to run uh more efficient.

**[01:07:47]** Uh okay question. Yeah. Can you talk about like what would you um kind of focus on in the SFT part and what would you focus on part? >> Yeah. Yeah. So the question is what would you focus on in SFT and what would you focus on in RL? Uh typically the SFT is almost meant to bootstrap like reasoning in the model. So you start from a base model that can't do reasoning.

**[01:08:09]** You SFT to get it to the point where it can start to solve the tasks. And then once you can start to solve the tasks, then RL is all about like creating diverse and complicated environments that like uh the model should be able to sol and so essentially to to train a frontier model you actually need to use RL because there is no teacher that could just SFT from.

**[01:08:28]** Uh so that's one reason to do it. Uh, another one is, like, typically the model can learn better when it's doing RL, because, uh, in the RL setting, um, the model is on policy, which means it's taking the actions that it would choose to take there, and instead of just showing it,like "This is what the best thing you could have done was," or like what a teacher does.

**[01:08:49]** So I think it's like useful for the learning trajectory. You could honestly do either of these things with SFT or RL, but typically um it's easier for a smaller model to learn with RL I guess is is one answer. Yeah, it's a good question though. It maybe not fully satisfying. There's a deeper discussion that could happen here, but yeah. Uh, another question. Yeah, >> if the is not even better than the >> What's that question?

**[01:09:13]** Sorry. >> So, if you like dol and you realize that it's even worse, would you just go with >> Oh, uh, the question is if you do RL and realize that it was worse than the SF, would you still do it? I mean, I think this is all dependent on your setting, but probably not. I think, yeah, if the SFT is better, just do that.

**[01:09:28]** Yeah, good question. Uh, but sometimes SFT isn't an option, like if you're training a frontier model and you don't have a teacher. But yeah, uh, cool. Uh, the last method we'll talk about here, and I have to go a little quick because we're running out of time, is on policy distillation. Uh, but I do think this method has like a really elegant motivation. And so the example I want to show you comes from this thinking machines blog post, which is uh, this chess game.

**[01:09:52]** Uh, and so um, you can learn chess a few ways. One way you could learn chess is, you know, um you could go on YouTube and watch, you know, Magnus Carlson and Hikaru, like some of the best chess players in the world, watch them play their games and talk about what they did. Um but I would argue if this is the only way that you try to learn chess, you probably won't get very good at chess because these guys are, you know, ELO 2700, 300, 3000, stuff like that.

**[01:10:17]** And so like you're watching the best of the best play games that are getting into moves that you'll never see. Um, and unless you are that good, which some of you may be. I'm not actually very good at chess at all. Um, and so, uh, the other way you can learn chess is by playing a game and having a coach tell you was that move good or bad.

## 15. Learning from expert demonstrations

**[01:10:34]** Um, and that is a lot better of a way to to at least learn chess because in one instance, you're just watching the best of the best do what they do uh, and trying to learn as much as you can from it. In the other instance, you're trying things and learning from the the trials. Uh, so this is the idea of on policy distillation. And so here's an example of SFT versus RL versus on policy distillation.

**[01:10:55]** We start with a prompt. Uh what is the answer to this question? Uh and then we have SFT where the teacher solves the problem and we we uh use the cross entropy loss and we train the student how likely was it to predict each of these tokens and we update based on that. Um but maybe our student was actually not even in the ballpark, right?

**[01:11:15]** Like it didn't know order of operations and so it said 5 plus 2 is seven and then does this multiplication which is completely incorrect. Uh and so we get reward zero. Uh this is also not that great because the student has learned that it was wrong but it's very confusing like uh it doesn't know where it messed up. So on policy distillation if we have access to the log probabilities of the teacher so it does have to be a white box model.

**[01:11:40]** Uh but then we can take what the student output and we can score each of these tokens based on how likely the teacher was to have output that token. And so we can say we start with five plus and then all of a sudden the student had output two and the teacher says that was a really really bad next token to output because you're dropping the parenthesis.

**[01:11:59]** Uh and so this is not a good order to to to run this task. Um and so this is the idea of on policy distillation is you apply the reward based on the teacher's conditional log probability. Um instead of the students uh and you do it on policy. So here's the comparison. Uh we say our sampling for supervised finetuning versus reinforcement learning versus on policy distillation, our sampling is off policy for SFT because it's the teacher's policy that we're sampling from.

**[01:12:24]** Whereas reinforcement learning and on policy distillation, we're sampling from the student both times. And the reward signal is dense for both SFT and on policy distillation because per token we have a score. Um but reinforcement learning is sparse because we only get a reward on the entire output. And so uh this is the loss function that we use. It's the reverse KL divergence. And we're essentially saying the expectation over the response that's sampled from the policy.

**[01:12:48]** And we just look at the difference in the log props between the student and the teacher. That's what this is saying. Um and so an example uh this is like a problem with a which is like meant to be testing real world reasoning. We place ice cubes in a frying pan and then we give it a math problem like we add five ice cubes and then we doubled it and then and this is just to be distracting and then the student outputs how how many total ice cubes are in the pan.

**[01:13:11]** The answer you're supposed to output is zero because the frying pan is on and the ice cubes are going to melt. Uh but the student does a whole math problem to determine that there's 20 ice cubes in the frying pan after like an hour. Um, and so, uh, the teacher...uh, you can see we reward per token, and you could see, um, that the student is penalized for saying things like, "Oh, the ice cubes are not melting or removed," uh, during the frying process and stuff like that, because the teacher understands that the point of the problem is that you understand the physical intuition that the ice cubes will melt.

**[01:13:44]** Um and so uh I'm moving a bit quickly here just in the interest of time but just a real world example is training the quen 3 model series. So they start by taking their base models. They do SFT on long chain of thought. They do reasoning RL. Um they add more uh uh thinking uh to the model. They do more RL. And they get these really capable large models uh 235B, 22 active par billion active parameters and 32B.

**[01:14:13]** And then for all of their smaller models, they want to just take the base models and do on policy distillation from these teachers. And so this is how they produce all the Quen models that are below the 32B scale. Um and and they actually find that you could have done the same RL process with the models. Um and so this is um looking at off policy distillation versus uh which is SFT.

**[01:14:38]** Um and they find that you got like 55% accuracy on AM. Um, with reinforcement learning we can get up to 67% accuracy, but with on policy distillation we get highest of 74% accuracy, and it actually was way less expensive to do this. We did it in fewer GPU hours. Um, so this is a this is a strong motivation for on policy distillation. And then this slide is just kind of comparing the three of where do we get the trajectories, where does learning signal come from, and what is the objective function?

**[01:15:05]** So, uh, I just put this as a little reference sheet for you, but we covered all of this in the prior slides. So, sorry, I'm going a little quick here, but, uh, any questions about on policy distillation? Yeah, >> enough GPU hours would on policy distillation and SFTP converge to the same model. >> Yeah, the question is with enough GPU hours would on policy distillation SFT converge to the same model?

**[01:15:27]** Uh I I don't know the theoretical uh computations behind it, but intuitively I think yes in the limit if you're spending a lot a lot of compute.

## 16. Agent self-improvement

**[01:15:36]** Yeah, good question. Um any other questions? Cool. Then uh I'm going to talk about optimization with agents which can be a quick section. Uh first of all we'll talk about self-improvement. So there's this paper called the Darwin Godal machine and the idea is that the agent modifies its own harness. And so uh we start with a uh archive of all of these things that we tried and these are full uh commits in a repo history and then we allow the model uh it's running its own code and it can selfmodify.

**[01:16:07]** Uh so we select the parent to selfm modify proportional to the performance scores on some benchmark and inversely proportional to the number of children. So we're trying to explore more um and then we evaluate and we add this as a child. Uh and so you can see we have this sort of branching history of all of these harnesses that we tried and we over time learn uh these are things that you should include in your harness.

**[01:16:29]** So uh on context limit you should compact. It was something that it discovered that you should summarize your context. Um and uh things about history aware patch generations, more granular file viewing. All of these things are edits that it made to its own code. Um and you can see over time the model over iterations it self-improves um and modifies itself. Um and that the uh open-ended exploration and self-improvement were both necessary.

**[01:16:55]** So the self-improvement idea is the model the parent is modifying itself rather than you have some meta agent that just modifies all of the potential uh candidate children. And the open-ended exploration is that idea of like sampling past things in the trace in the history rather than always building on your latest or greatest model. Um and so they find that you get better performance by doing that.

**[01:17:18]** And then this meta harness paper is very similar ideas like an agent is writing harness code and looking at all of the things that it's tried in the past in just iterating on harness code. Um they find that the meta harness is better than other evolution strategies and scores highest on this terminal bench. And so the idea is the agent can optimize itself. Uh and that's all I wanted to convey with that.

**[01:17:41]** Um another thing to talk about is auto research. This is like an idea that I think many people have had but Andre Carpathy definitely popularized it. Uh, and so the idea is that you have an agent working in a repo, and it can just, um, read all of the context in that repo, propose changes, commit them to the repo, and, uh, execute experiments; look at if the metrics approved; if so, accept the change; if not, revert the change, log it to a log file, and just keep repeating.

**[01:18:08]** And uh so he has a specific prompt that he uses, but the setting that he really initialized using it for was auto research of training models on his nano chat uh speedrun, nano GPT speedrun. And you can see that it's making edits to the codebase like having the batch size uh changing the warmdown. Um eventually it gets down all the way here to like changing the random seed of training the model.

**[01:18:30]** But you can see that the agent is just trying to propose experiments and try things within the repo. And so uh agents themselves are relatively capable optimizers. You can set them up in an environment uh where they can log results, ideulate, execute. Uh and then the metric and eval become the most critical part to control. So uh I think I'll pause on questions because we're at time and I just want to get through the last bit.

**[01:18:53]** Um which strategy should you use? Um better together uh is a paper that shows weight and prompt optimization can work together to solve tasks. And so they find that sometimes you should actually first optimize the prompts then the weights and then the prompts again. Um uh so this is kind of an interesting argument of like sometimes using them together is good. Uh the Jeepa paper shows that prompt optimization can be more sample efficient than reinforcement learning.

**[01:19:18]** Um and so this is showing number of rollouts and you can see that Jeepa in blue here improves a lot faster than gpo and the open thoughts agent paper shows you that over time uh weight optimization is data hungry but it can make use of a lot of examples. So reasons to use context optimization uh optimization on API access models so some strong models don't provide fine-tuning access.

**[01:19:42]** So if you want to use the best model, sometimes you have to do context optimization. If you need to rerun optimization frequently, like daily, something's changing about your system, context optimization is a lot faster. Uh and environment interactions are expensive. If every roll out is super expensive, you want something that's sample efficient. Reasons to use weight optimization. Um context optimization might fail, especially for small models.

**[01:20:03]** They aren't very prompts sensitive. Sometimes uh you have a capable teacher, but you want a cheaper model, then you can use distillation. And your context is getting too long. So sometimes these context optimizations keep adding and adding and adding to your context. Um and so you might want to do weight optimization to prevent that from happening. Uh so that's my last slide. Uh this was what we talked about today.

**[01:20:23]** Uh sorry I went a little bit over but I appreciate everyone's time and hopefully this was very useful to you guys.

---

[返回课程索引](README.md) · [中文译文](L09-Optimizing-AI-Agents-Prompts-vs-Weights.zh.md) · [精华版](L09-Optimizing-AI-Agents-Prompts-vs-Weights.essence.md)
