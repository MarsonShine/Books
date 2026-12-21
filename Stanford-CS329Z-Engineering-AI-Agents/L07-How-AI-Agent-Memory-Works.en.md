# L07 · How AI Agent Memory Works: MemGPT & Memory Types

> **课程**：Stanford CS329Z: Engineering AI Agents（2026 秋季）  
> **讲次**：L07 · Lecture 7  
> **主讲**：Michael Ryan  
> **时长**：1:18:55  
> **发布**：2026-11-15  
> **来源**：[YouTube 原视频](https://www.youtube.com/watch?v=qh5tP6PBZ6U)  
> **字幕**：YouTube 自动英文字幕（`en-orig`，最小修订）  
> **篇幅**：英文约 15,950 词 · 中文约 19,514 字  
> **同讲文件**：[英文原文](L07-How-AI-Agent-Memory-Works.en.md) · [中文译文](L07-How-AI-Agent-Memory-Works.zh.md) · [精华版](L07-How-AI-Agent-Memory-Works.essence.md)

---

## 1. Why agent memory matters

**[00:00:05]** Today's lecture is on agent memory architectures which uh should be an exciting subject because many people have been asking me about agent memory and I think a few people are working on projects related to it. So uh all right so we're going to talk about agent memory today. Uh so I have some motivating examples here. Uh first comes from this uh Anden Labs uh Luna agent uh which was running a company and had written all these policies about how to handle different situations.

**[00:00:30]** And so you can see they have like an employee handbook that this agent had generated about what to do when an employee is late. Uh and then you can see when it's actually deployed uh this is somewhere in the memory of the agent. Uh and the employee says I'm I'm running late like 45 minutes late or something like that. And the the Luna agent just says no problem at all.

**[00:00:49]** Just get here. And uh apparently they they claim that this happened many many many times and it never gave them any warnings or any of these things. So sometimes the memory is not always accessed. And a maybe comedic example uh that we've presented in lecture before is somebody had written uh well I guess it wasn't very comedic to this person but uh it said check this inbox and suggest what I should archive and delete.

**[00:01:12]** The inbox was so long it got compacted and the agent forgot that they were supposed to check and suggest uh and instead just started deleting all their emails. So memory is pretty essential for longunning multi-session agents. Um and today we're going to introduce some types of agent memory and a few concrete uh agent memory architectures for you to build on top of. Uh so the learning objectives for today are to recognize the importance of memory in multiseession userf facing agent systems uh differentiate architectures for agent memory based on various design patterns and identify some ongoing challenges with agent memory.

**[00:01:48]** Um and the way we're going to go about this uh this is our overview for today. Uh first I'm going to start by motivating agent memory a little bit more than just those two examples. Uh, we're going to review types of agent memory, which uh D covered in the very first lecture overview of the class, but we're going to go in a bit more depth today.

**[00:02:04]** Uh, then we're going to talk for most of the class on a few agent memory architecture patterns uh, so I believe we have four that we're going to cover uh. And then I have some benchmarks that are used to evaluate agent memory, um, commonly, and so I'll talk through how those were constructed and what has gone into those benchmarks. And finally, we'll conclude with some challenges and open problems, which maybe will also help as you're thinking about, about how you're going to implement uh memory for your projects.

**[00:02:29]** Uh so any questions about the lecture uh today? Cool. If no questions then I will move on to motivating agent memory. Um so I'm going to motivate this in two ways. Uh examples of some problems without memory and then some reasons why memory helps us out. So first of all some problems when we don't have memory. Uh first of all uh there's loss of these three things.

**[00:02:56]** There's loss of procedure. So every time uh you're interacting with the agent, you have to reinstruct it on what to do if you don't have memory. Uh so let's say you're working with your coding agent implementing some project and you uh have some script that you need to run to launch your jobs on your GPUs for instance. Uh, if your agent has memory, uh, you can kind of talk through it once, figure out how you're going to do this launching procedure, and then the next time you can say, "Launch the experiments,and" and ideally it can remember we talked about this last time how I do that, uh, and it doesn't have to research through your codebase and index everything and find how to do that.

**[00:03:30]** So, if you don't have memory, you lose this procedure. There's also loss of knowledge, um. So things like preferences, for instance, uh, you can say like, "Always ask me before deleting my emails," and that's that's a form of preference instruction. Also like, "Always, you know, check with me before spending any money on running experiments." And if you have these sorts of rules that you expect the agent to remember, there needs to be some way that that's persisted across sessions.

**[00:03:55]** Uh and then also loss of progress. Um so uh this is also kind of tied in with this like uh earlier goal setting and things like that. But as a conversation gets longer and longer, if the agent is unable to remember the start of the conversation, it can lose focus of what it was working on. Uh lose goals, lose instructions, uh and this is also a problem across sessions on losing like focus of what your project is about.

**[00:04:15]** But there are also of course benefits of agent memory uh besides solving those problems. So one is personalization. Uh agents will learn your personal preferences. Um learning from experience. I guess some of these are a bit parallel, but uh when agents learn skills, they can hopefully complete tasks more efficiently and effectively and as you expect them to in the future. Uh and statefulness is another one where uh you can start up a conversation and say like pick up where we left off on the proposal, stuff like that.

**[00:04:42]** And the agent should be able to figure out what you mean by that. Um so some examples, uh this comes from like a persona mem benchmark, uh where the user is saying, I'm a big fan of Italian food. Then they change their preferences and later say like I I'm now allergic to gluten unfortunately so I actually am exploring Mediterranean cuisine.

## 2. Memory failures and user profiles

**[00:05:01]** And then later they ask the agent or chatbot um you know can you recommend a recipe? And if the agent incorrectly remembers that they liked Italian food, it might give them a pasta recipe. Uh but if it remembers, you know, that they're allergic to gluten and updates those preferences, then maybe it could give them like a seafood recipe. Um another example is learning from experience.

**[00:05:21]** So, we're going to talk about this paper, but this is a paper called agent workflow memory. And basically, they're solving all of these tasks with an agent. Um, such as like, uh, looking up places, getting their zip code, uh, you know, planning routes between places and all of this. And some of these are subtasks of others. Uh, and so if the agent learns how to find a place by its name, it can store a memory about how to do that.

**[00:05:46]** So that later when you want to route between locations, it knows I know how to find places by their name and and then I can build a route between those places. And another example, a final example here is uh the statefulness uh example. So uh this uh comes from a paper where they're looking at um retrieval for a cross session memory. And uh, here they say uh, the user says like, "Could you update me on my flight reservation um that we discussed, you know, last time?" And then it's able to retrieve from the prior session and answer questions about that flight, whereas otherwise it would have to, you know either, if if it can dig through like all of the files and try to piece that together, or, in the worst case, you know, have to ask the user like, "Can you tell me what we were talking about?" So these are kind of reasons why we care about memory.

**[00:06:33]** Uh any questions about why memory is important? Cool. Okay. I think it's pretty commonly understood that memory is important for agents. So let's talk in about some of the types of memory uh that agents have. Um so we're going to be pulling from this kind of pretty important paper that a lot of people have built on which is uh cognitive architectures for language agents uh or Koala uh as as the abbreviation goes.

**[00:07:02]** Um so in this paper they tried to architect um a framework for sort of like an agent harness type thing but based on uh analogies to human cognition. Uh so they have these uh blocks of memory within the agent. Uh you can see this is uh similar to what we've been talking about about this loop of taking actions on the environment and processing observations but they kind of break down the internals of the agent a little bit more uh in this cognitive architecture.

**[00:07:30]** And specifically I want to point out uh these blocks. So we have procedural memory um semantic memory, episodic memory, and working memory. Uh and now I'm going to talk about what each of these actually are. Um first of all, oh question. Yes. >> What's the memory here mean compared to the context? >> That's a good question. Actually, I think the next slide will answer this question.

**[00:07:54]** So the the question is just what is memory versus context here? And I think it's a good question. So the um so the working memory is essentially the context in this case. So so memory in these instances are things that we're going to retrieve from and add to the context. But you can think of working memory as the context. And so this is the first one.

**[00:08:12]** Um so working memory is typically the context window. Um it's what the agent currently sees and is like reasoning over and acting on. Uh and this includes things like observations, goals, user input, uh internal reasoning. So um that is the essentially you can think of the context window as working memory. Uh next we have episodic memory uh and this is memories of the uh past behaviors.

**[00:08:34]** So trajectories uh for instance so when the agent is taking actions and searching for uh let's say it's like a web agent doing some shopping task or something like that and it's searching for uh an item on Amazon and it's navigating and comparing prices and stuff like that. All of the memory of what it did to complete that task, it would be considered an episodic memory.

**[00:08:56]** Um, and so in chat bots for instance, this is a store of all of the prior conversations that you should be able to look up over. Um, and this is typically something like the raw logs of what occurred. Um, so like I said, it's the tool calls, the observations, all of this is episodic memory. And then this comes from a paper generative agents paper which I'm going to talk about their architecture later in this lecture.

**[00:09:21]** Uh but you can see the memory stream contains just a log of exactly what was going on in this environment. Um and Isabella Rodriguez is the agent here because it's sort of this like simulation environment and it just describes everything that was done in this uh environment and that is the episodic memory. Uh any questions about that? Cool. Then we have semantic memory. So semantic memory is probably what most people think of when they initially think of memory.

**[00:09:50]** So this is facts about the world, facts about the uh user preferences, uh some general knowledge.

## 3. Semantic memory and ChatGPT memory

**[00:09:57]** All of this falls under semantic memory. And when you have like chatgbt memory for instance, uh this is semantic memory. Um so here we have like an example of you're interacting with chatgbt and it's storing all these facts that it's learned about you. Uh so this comes from one of the memory blog posts from from OpenAI, but you can see that I remembers, you know, this user has a 2-year-old daughter.

**[00:10:19]** Uh their daughter loves jellyfish. So all of these are facts about the user that can help later. But another thing to be uh careful about is it's not just facts about the user. It's also things like facts about the world. Um so when you want to retrieve from like Wikipedia for instance that could be considered a form of semantic memory. Uh lastly we have procedural memory.

**[00:10:41]** Uh and this is things like the set of rules that can be applied on top of the working memory in order to determine the agents behavior. But that's maybe a complicated way of saying that. I took that from the the paper. The simple way of putting it is like these are the skills of the agent. And this is the knowledge of how to complete a task.

**[00:10:57]** And so as an example of this, I provided a skill file. Um so this is something that you could store in a markdown. And we're saying uh and this comes from anthropic. So of course it's these anthropic brand style guidelines. And this skill is telling you uh how to apply anthropics brand colors to PowerPoint presentations. So it describes what are the brand colors? Um how do you modify the PowerPoint to contain those um colors and brand features?

**[00:11:22]** Um and all of this is written into this skill file. Uh so when this is retrieved and put in the memory, the working memory of the agent, it now knows how to take these actions. Um so the distinction here is like this is telling it maybe how to do the task and what the skills are whereas the previous things were telling it facts about the the world and the user.

**[00:11:41]** Uh yes question >> distinguish um these three memories a bit raw because to me it's like the episodic memory is more like the raw memory and the other ones are like abstraction of it or actually need episodic memory. >> Uh oh. So the question is like why would you need episodic memory? It's like the raw memory versus the other ones are abstractions. I think this is a this is a good question.

**[00:12:06]** I mean some to some extent we we'll talk about like how you use each of these and like you are drawing some of these other memories out of the episodic because everything has is sourced from the prior interactions. Um part of the reason is like you can these are lossy some of these conversions. So if I'm converting like a prior interaction into like memory specific statements, it might be that like I decided I I'll talk about this in our challenges section, but you decide what to remember.

**[00:12:35]** And if you have all of the raw logs, you can at least search over them in case it's like I made a poor choice of what to remember. Um, and I think sometimes it can be helpful to give exact examples like procedural memory is sort of like describing how to do something in some ways. This is not always true. This is not a blanket statement but procedural memor is often describing how to do something but sometimes like showing by example is the best way to show how to do something.

**[00:12:59]** So that can be a reason for the distinction as well but it is a good question and to some extent these are fuzzy boundaries. It's just meant to be a way of thinking about it but good question. Yeah any other questions? Yes, >> question. I wonder if memory is essential because now like context window and some of them are short memories could be in the system prompt and also we have rag and skills.

**[00:13:23]** So I don't know if we still need memory. >> Uh yes. So the the question is like is memory still essential now that models can have a million token context windows and and we have rag and stuff like that. >> Yeah. So I would actually not distinguish memory from rag. I I'll talk about it in a bit, but the underlying system for memory is often rag.

**[00:13:42]** Uh so rag is not like a in direct contrast to memory. Uh, but to your question about the million token context window, I think sometimes longunning agent tasks have, you know, gotten into the tens of millions, hundreds of millions of tokens range, or even you know, I I don't know what the frontier labs are doing to solve these math problems, but could be billions or more tokens.

**[00:14:04]** So I do think we do need to do some management here. I mean an an interesting provocative question is like can we eventually have like infinite context windows of language models and in that case is memory still important? Uh I think in the foreseeable future we still need to do memory management because me models are not good at needle in the haststack tasks over extremely long context.

**[00:14:26]** So it can be very helpful to have external tools to identify what actually should go into the context. Um but it is a good question. It's not certain that memory will be essential forever, but I I I don't see memory going away in the next 5 years. >> Yeah, good question. Yes. >> These like good like buckets for a general agent to have with like different I guess files with different pieces of text with memory.

## 4. Designing memory types

**[00:14:49]** I'm wondering like have people researched or tried creating like new buckets for very specific types of agents? >> Oh, uh good question. So you're saying like uh episodic memory, procedural memory, these are good general patterns, but have people come up with like specific memory systems for specific applications? Um yeah, the answer is yes. Uh off the top of my head, I I I don't have a name of a system to give you, but uh there's like we're going to talk about knowledge graphs in a bit as a way of storing memories.

**[00:15:17]** And so uh we're going to talk about a general pattern for how to store the knowledge graphs, but there are tools for like creating very domain specific knowledge graphs that's like um we care about storing these specific details and this is how we're going to look up over the knowledge graph. So you can kind of engineer the memory to be domain specific. It's a very good question.

**[00:15:36]** Yeah. Awesome. Uh any other questions before I move on? >> Uh yes. I'm curious like it seems that you're suggesting that there are like >> like the that is more shortterm like like compared to a human being is like they're like shortterm long term you just have like a different >> Uh, this is a good question about, like short, so the question is, like, is short-term memory and long-term memory, like, what's the distinction?

**[00:16:04]** Is episodic, like, one of these versus another? Am I understanding your question correctly? Uh, so I'd say these are somewhat distinct from short-term, long-term memory. But we will talk about memory hierarchies uh later in this lecture. And that is the more direct uh analogy to long-term and short-term memory. I I suppose you could make the argument that like remembering exactly what happened is kind of short-term memory.

**[00:16:26]** And so episodic falls into that, but I I don't necessarily I don't think it has to be that way necessarily, but it's a good question. Yeah. And I think last question. Oh. Oh, yeah. Comment on that. Yeah. >> Episodic memory as well as long-term memory. Working memory shortterm memory because the taxonomy is inspired by neuring it based on the way of the brain. So working memory is functionally shortterm memory.

**[00:16:51]** >> Thanks. Yeah, we have some neuro expertise in the room. So awesome. Uh any other questions otherwise I will move on to uh last two slides on this topic. Uh parametric versus context memory. So this is another distinction to make and this is a somewhat AI specific um uh thing to think about. But the difference between parametric and context memory is where is the information memorized.

**[00:17:15]** Um and so the in parametric memory this is built into the model weights. Um so for example semantic uh parametric memory is what knowledge has been pre-trained into the model uh because it was you know trained on the entire internet for a lot of these models. There's a lot of facts that are memorized and so semantic knowledge is actually built into the model weights. Um, and procedural knowledge can be things like instruction following and the model knows how to act when you ask it to follow an instruction.

**[00:17:42]** Uh, and that's baked into the weights. Uh, episodic memory. I debated like trying to argue that there's some ways of incorporating episodic memory into the weights. And I think if we're being pedantic, you could argue that it is applicable, but I'm going to say that episodic memory isn't really something that's baked into the model weights. But we could debate that. Um and then you can fine-tune models to add more knowledge and skills.

**[00:18:02]** Uh and so that's how you can update the parametric knowledge of the model. On the context side, um this is uh memory that's added to the context window and that is how uh so you you know retrieve it from somewhere and put it into this working memory. Um and so semantic uh context memory is like retrieved facts and we have some database of all of the facts that we care about and things that we need the model to know and we can retrieve those.

**[00:18:26]** Uh procedural is like the retrieved skills and how to take actions and we can put that in the context. Um episodic memory is like retrieving past conversations and this is all managed by like a context manager that can put this into uh the context window. We have a question. >> What happens when these two memories? >> Good question. The question is what happens when these memories conflict?

**[00:18:44]** Um so the this is like there's papers studying these problems and it's not like uh guaranteed. It depends on how strong for example the parametric memory is. Uh I think typically a general rule is like context can override uh parameters. However uh if something is very very deeply fine-tuned into the model uh that may not be the case. So when it's in conflict uh it's kind of a it's a question of what will happen.

**[00:19:15]** It's a good and it's a good question but I think typically the context overrides uh parametric. Yeah good question. Uh any other questions? Yes. >> What like at what point does it become ideal to use parametric memory because it it seems to me like you have to have a pretty large. >> Yeah. The question is at what point should you use parametric memory instead of context memory?

**[00:19:36]** Uh I think uh for semantic knowledge it's typically useful to do like context things for if you have like small sets of facts and stuff like that because you have need so much data for the model to actually memorize things.

## 5. Procedural memory and fine-tuning

**[00:19:50]** Um for procedural memory this is actually where it flips a bit because fine-tuning a model to solve a task can make it very like a lot better at doing that task. So if you have like an RL environment that you can set up or something like that, then it might actually help to RL your underlying model uh to become better at that task and then you're trying to update its procedural memory and stuff like that.

**[00:20:10]** So I think it depends on like what setting you're operating in. Uh to actually fine-tune a model to start memorizing facts, you need thousands or more documents. So this is like and and and it's also lossy because of hallucinations and stuff like that. So most of the time if you only have a little bit of data, you'll use context for semantic memory. Um but if you have like the right environments uh updating the weights for procedural is actually a good idea.

**[00:20:32]** Good question. Uh any other questions? Uh then I will wrap up with the final recap slide here. Um this actually comes from the first lecture but hopefully this is a little bit more explained a little bit more in depth. Now um these types of memories we have episodic, semantic, procedural um and you can think of them as storing experience, storing knowledge and storing skills. Uh and there are some example papers and we will talk about both of these papers in a moment.

**[00:21:00]** Uh so any any questions about the types of memory before I dive into some architectures. Cool. Then let's dive into this section which will be the bulk of our lecture today and hopefully uh we can all learn some interesting stuff because there's a lot of memory architectures out there. So I tried to be selective about a few pretty good examples. So we'll see um some key questions that will motivate us as we talk about these architectures.

**[00:21:24]** Um we have three things you know what, when and how. Um so what will get stored to and retrieved from memory? When will we trigger the memory storage and retrieval? Uh how will we store memories and retrieve from memory? Um and so I have some example answers here. Uh but this will vary from from system to system. So what will get stored? This is the things we just talked about the the types of memory.

**[00:21:44]** So facts, procedures, conversations. Uh this will get stored to memory. Um when uh well we can have agent tools enable the agent to access them on demand. Uh we can have a background memory worker that is observing the conversation and deciding what gets stored to and retrieved from memory. It can also be event driven. So uh we'll talk about an architecture called memgbt in a bit.

**[00:22:05]** Uh but they use like they they treat the language model as like almost an operating system. And so in by their analogy they have system events that trigger memory action. So things like the context window is getting too full triggers a memory action. Uh or like the user requests something and triggers a memory action. Um and then how will we store it? Um well three different uh things that we're going to talk about.

**[00:22:30]** There are more ways to do it than this but these are the most common in my research that I've uh come across. Uh using the file system uh using databases uh and using knowledge graphs. Uh so let's talk a little bit about the how first and then I'm going to talk about specific architectures. So, um, how...uh, we have three systems, like, I mean, like, uh, CES system definition, you know, for...for, uh, memory um.

**[00:22:55]** So, underlying memory uh, we need some way to get and store information to your disk uh, or, you know, if your agent's operating in the cloud, to some disk it needs to be written somewhere um. And so, we have three most common approaches, which are the file system, databases, and knowledge graphs. Uh the first one is a file system. So you can treat every memory as a file.

**[00:23:13]** Um and we let the agent manage its own memories. So this is actually nice because it's adding some level of hierarchy by default. You can go go into a folder and you can look over the memories in that folder. Go into a subdirectory, look over memories. Um and then the way you actually access and read and write to memory is the same bash commands that you know you should be familiar with if you've you know used uh Linux or u osx um uh so the you can use gp ls and actually search over these files and find your memories.

**[00:23:47]** Um, so this is an example, and and uh this comes from a lang chain blog post. But they show procedural memory can be things like your agents.md, your MCPs. Uh uh you can have skill files uh. Semantic memory uh they also include skills as like a blend of semantic memory, because if you remember the Anthropic brand guideline thing, it was talking about what are the colors and then how do you use them and stuff, so blurs the lines there.

**[00:24:11]** But you can see we have knowledge stored in files. And then episodic memory: you can have a directory where you store the literal conversation traces that you've had in the past. Um, so this is one way. Another system is to use databases. Uh, and so we can use a vector database or, you know, SQLite or some whatever your favorite database is. If you've worked with databases before, uh, it could also be used for agent memory.

**[00:24:33]** Um, and so, uh, in the instance of a vector database, you can do some sort of vector search, uh, for, you know, similarity between what you're looking for.

## 6. Storage backends: SQLite and search

**[00:24:42]** Um for SQLite you could have you know SQL queries and if you store some metadata about your memories you can actually search over them. Uh if you want exact term lookup you can use you know BM25 to find a find uh documents that might have those terms. So uh if you just recall our our rag lecture a lot of the things about like uh embedding based search and things still apply uh and we can use them to to store our memories.

**[00:25:09]** The last one I'll talk about is knowledge graphs. Um this is maybe the most uh or the least straightforward I guess but um the system I'll talk about very briefly here is called Zep. Uh it's built to be a knowledge graph for agents. And so they uh the way that Zep has its memory hierarchy is it has like three levels. It has episodes, entities and communities.

**[00:25:33]** Um and so uh it creates knowledge graphs because uh when you have these conversations it can extract entities um from those conversations and extract relationships between those entities. So it uses a language model to do this. Uh and so you have all of the conversations and it can say like okay um maybe you had a conversation talking about your dog uh and you mentioned that your cousin really likes your dog or something like that.

**[00:25:57]** It was like look at this conversation. It could say like okay I'm going to make an entity for your cousin. I'll make an entity for your dog and I'll put the relationship that like cousin likes the dog and stuff like that. And then all over time this entity knowledge graph becomes quite large. Uh and so they do some level of like LLM based clustering where it uh analyzes which entities have several edges between them.

**[00:26:20]** Uh what is clustered together nicely. Uh and then it writes these summaries so that when you want to retrieve over it, you can search over the summaries to try to find what entities matter. Um, so this is like a sort of organized uh system, but you can imagine this is like a general system where it's like entities is not very specific about what it's talking about.

**[00:26:39]** Uh, but you could define I care about these types of entities and these types of relationships and this can then be something you search over. Um, any questions about the underlying systems for memory before we talk about some design patterns? Yes. So I imagine the no knowledge graph is more for semantic or it's more static. Would that be accurate? >> That is a good question.

**[00:27:01]** The question is like are the knowledge graphs mostly for semantic memory? Uh and the answer is typically yes. Um yeah I I I think you can try to write procedures as like a a knowledge graph of like take this step and we have edges between them and stuff but for the most part this is for semantic memory. Good question. Um, any other questions? >> Yes.

**[00:27:25]** >> Do we know like which one is most effective or works fast? Uh, >> I think it depends on your application. So, I'm going to talk now about some architectures that use each of these and we'll compare some of them and I have some benchmark scores on them. Um, I think if I'm giving my opinion because every paper is going to kind of make the argument that their system is best.

**[00:27:41]** In my opinion, uh, if you can get away with it, using the file system is typically useful. I mean the the latency will be probably the trade-off there because the agent has to like run all of these bash commands and process it and reason and take the next step and stuff like that. But in general, I think the lesson that is being learned with agents is that uh just kind of setting up the simplest thing and letting the model really run the show is a very good way to run things.

**[00:28:11]** So if if you just say here's your file system, you can use it as your memory. Uh that that typically works pretty well. It's then when you want to make trade-offs about like how fast does the memory lookup have to be and stuff like that that you need to use some of these other systems. But good question. Uh any other questions? Yes. >> Um so is it like not as common to create like full text indexes of like all of the history of like your conversation or like is it more embedded?

**[00:28:40]** Uh the question is is it common to create like uh knowledge graph based indexes over your conversations versus like embedding the conversation? >> Uh oh. Oh, sorry. A full text index. Is that what you said? >> Yeah. Yeah. Oh. Um so it depends. I'll talk about MEGBT in a bit which does do like an exact text lookup. Um I think like you these are all design decisions.

**[00:29:05]** Uh in the MEMGBT architecture in particular, they embed documents for searching, but conversations remain as full text and you can like look up the exact strings in the text. Um I think it's it's it's somewhat specific to the application you're trying to build and and what you want to do with it. Um so I think that's one common pattern. Um and it's tough to answer like in every case, but yeah, it's a good question.

**[00:29:30]** It's something that's maybe a little bit open. Yeah. >> Uh yeah. So that's more for kind of doing like context protocols, like for file systems you'd ask tools like ls or graph, right?

## 7. Relational memory and retrieval

**[00:29:39]** And then, like, if you're using SQL, capture more like relationships and pass queries from that standpoint of just like doing standard database lookup. And is that like kind of the idea to expand onto more complexity, um, or am I kind of like missing? >> uh I guess maybe I can try to restate the question you can tell me if I'm uh understanding it is the question like uh what is the point of doing the knowledge graph uh as compared to the um like databases and stuff like that like why why do it or sorry >> more just like how does the querying for it look different >> oh how does the querying look different yeah so uh the nice thing about a knowledge graph um is because you have the relationships between entities uh you can use certain graph uh lookup algorithms uh so there's like graph rag and things like that um where you can actually traverse the knowledge graph.

**[00:30:33]** Um, so it can help because you can put a little bit more of the intelligence into your lookup that wouldn't have been as possible. So it's something where like if you want to offload some of the computing power to the actual lookup process instead of having it all rely on the model underlying the agent, then the knowledge graph can be very good for that. Um, so that's like one answer potentially to your question.

**[00:30:54]** Sweet. Uh, I'm going to move on in the interest of time. Uh let's talk about some patterns for agent architectures. So these are four patterns. Uh I sort of tease these together by reading papers. So I this doesn't really come from like an official, you know, textbook on agents. Not to say that there really is a textbook on agents yet, but just take it with a slight grain of salt that this is kind of my own interpretation.

**[00:31:18]** Uh but I do think these are good useful patterns for analyzing the ways that people implement agent memory. So the first one uh and we're going to talk about all of these in depth uh but the first one is learning procedures from experience. The second one is a tiered memory hierarchy. The third one is like reflective memory consolidation and the last one is memory maintenance.

**[00:31:39]** Um so the first pattern is learning procedures from experience and we will talk about a famous paper that kind of uh pioneered some of this which is Voyager. Um, so, uh, some of you may be familiar with Voyager, but the idea behind Voyager is it was a Minecraft playing agent. Um, and so the idea, uh, was kind of trying to create a policy that encouraged exploration in Minecraft.

**[00:32:04]** And so, uh, they had different tasks that were proposed by some sort of curriculum part of the agent. Um, and it would create tasks like, uh, okay, the first thing I want to do is mine a wood log, which, uh, I don't know how many of you have played Minecraft, but that's like a good first thing to do when you, when you boot up the game.

**[00:32:23]** Uh, and so, uh, it it writes some code. Uh, this is how it interacts with the Minecraft world is it it does it entirely through this uh, I forget what the library is called, but it's actually a JavaScript based library that allows you to play Minecraft uh, in code. Um, and so uh, I guess this is an example of combat zombie. So it set this task as combat zombie and it wrote all of these uh instructions on how to fight a zombie.

**[00:32:46]** Um but then to do this it actually uh has a skill library and these skills are like prior code that it has written. So uh this combat zombie will get added to the skill library. Uh but essentially it will run the code in the game and use environment feedback such as like did it actually kill the zombie uh successfully. Uh, and if it did, it adds it to the skill library as this is like a skill that we can now use in the future.

**[00:33:12]** If it did not, it uses the environment feedback. Um, and the environment feedback would be things observations from the game and stuff like maybe the zombie killed you and and you didn't successfully kill the zombie. And it uses that to refine the program and rewrite the program. Uh, and so then, uh, once it successfully completes the task, it updates and goes back to the curriculum and determines what the next thing it's going to work on is.

**[00:33:31]** Um so let's look at what the skill library is because this is the memory behind this all. Um so in the skill library uh what we have is we write a program uh to try to complete a task and we also generate a program description that says this is what the the uh program is trying to do. So for combat zombie this function is about equipping a stone sword to combat a zombie.

**[00:33:54]** You know if it's not found we'll craft a stone sword. Additionally you so it makes a shield. So it, it writes all this up, and then it embeds this, uh, into a key. And then later, when we are trying to write a new program, uh, it looks up using, um, some descriptions of like what we're trying to accomplish and sees if any of these things already exist in the skill library so that it can call them.

**[00:34:17]** Um and so later when we want to retrieve uh we can say like how do I craft an iron pickaxe? Uh we generate like uh what we would like to do. We want to craft an iron pickaxe. We then use an embedding to query the skill library and then we can now use the skills to um now craft this iron pickaxe.

## 8. Program memory and skill reuse

**[00:34:35]** So this is a this idea of procedural memory. We're writing programs to accomplish skills. When we successfully accomplish the skill, it gets committed to memory so that we can retrieve it later and add it back into the context. Um yes question >> that query is not going to be exactly identical to the key that was random generated before, right? So is it going to be some sort of like clip similarity search?

**[00:34:58]** >> Yes. So the question is like the query is not an exact match of the key. Um so is there some sort of clip similarity search? Yeah. So we're we're doing this is why we do the embedding. So we we do a similarity score between the embedding and that's how we do the lookup. >> So it's possible that there are multiple skills that are somewhat similar to each other and you make misplace.

**[00:35:17]** >> Yeah. Yeah. This is actually a question I had when I read the paper too is like what happens with similar skills and stuff like that. And this is something that can happen like it could rewrite it can have two skills for how to craft an iron pickaxe and stuff like that. And uh it it what they do is like they avoid duplicating the exact name.

**[00:35:31]** So you can't have like craft iron pick twice. It would prevent that from happening. But you can have like craft and iron pick and craft iron pick and like you might end up with a bunch of skills that do the same thing. Yeah, it's a good question. Any other questions? Uh cool. Then just some results. Uh so this is they tested against a couple different agents.

**[00:35:52]** You guys will remember uh React and Reflection from our prior lecture. And then they have Voyager without skill library and then Voyager with the skill library. And you can see that eventually the uh agent progresses all the way to crafting diamond tools uh in 102 prompt iterations. Um but this was only possible by building on top of the skill library. So without the skill library, it only ever made it to iron tools.

**[00:36:16]** And you can also see, I guess the next slide will show this a little bit better. Um, it does it in fewer prompt iterations and fewer tries to accomplish these things um than it took without the skill library. So you can see that the orange line here is the uh full with skill library and the yellow is without the skill library. You can see it shifts to the left how many tries it takes to solve each of these tasks because it's able to pull from prior memory and reuse these skills.

**[00:36:45]** Uh any questions about Voyager? Awesome. Then I will talk about agent workflow memory. Um so agent workflow memory is is similar in a lot of ways to Voyager um but it's a little bit more general. It's not just for Minecraft. Um and so the idea is we will first obtain action. So, somebody asks the question, you know, who ordered order number 130? And so, the agent is supposed to look this up on its uh database.

**[00:37:12]** This is a computer use agent. So, you can see it's doing things like clicking and scrolling. Um, and so it generates this set of actions uh that it's going to use to complete the task. Uh, and then we evaluate the trajectory. Uh, this is, like I said, similar to Voyager. If we were successful, uh, we'll move on. Uh, if we were not, then uh, we we retry.

**[00:37:30]** Um and so uh we use this to induce workflows. So we have all of these trajectories that were successful. Uh and then we can try to determine like which work uh which is a general pattern that we can reuse uh and save as a workflow. Uh and this this gets added back to the agent memory. Um so this is just a a simple agent that has again remember it's always acting and observing.

**[00:37:55]** Um and so uh in in this paper they just store it to the context. There's no embedding based lookup or anything like that, but the successful trajectories are kind of described into a workflow. Uh so it sort of reflects on the what happened and writes out like these are the steps that worked for me and puts that into the memory so that later when it's trying to solve a task, it can use that again.

**[00:38:17]** Um so this is how the uh workflows are induced. You have this prompt that says uh given a list of web navigation tasks, your task is to extract the common workflows. So, we take all of the successful traces and it's supposed to try to find patterns as like this is what worked. Uh, this is what did not work or I guess it's not really supposed to say what didn't work, but it's supposed to find the things that were general patterns between them.

**[00:38:37]** Um, and then these are examples of workflows. Um, so you can see they're actually kind of simple, but it's things like uh when we're shopping, we need to browse products in a specific category. Um, so if we want to do that, then you should hover over the main category and click on the subcategory. So you if you're envisioning a website right now, there might be like a hover over drop-own menu, right?

**[00:38:59]** And so the agent learned from prior experience that in order to browse a subcategory, I first need to hover over the main category and then click on the subcategory. So it's things like that that you learn by experience. Uh and then like I said, these are included back into the system prompt. And so, some results on this, uh, is just kind of showing that, like, on all of these different domains they tested it on shopping, Reddit, uh, maps, uh it was able to learn better, uh, and, uh, actually comparable, but in some cases better than, human engineered workflows where people described patterns that it should look for.

## 9. Learning workflows from examples

**[00:39:31]** Um and then you could see that there's this sort of like learning phase where the first few examples uh it has very low accuracy but quickly learns what workflows are are important. Uh and then later on it's much higher accuracy uh because it learned how to do these things. Uh so any questions about that? Excellent. Uh quick question. Yeah. >> How does it compare to like reinforcement learning?

**[00:39:56]** I mean it's basically just like in context reinforcement learning or >> Yes. Yes. So the question is how does this compare to reinforcement learning? Because it's kind of like in context reinforcement learning. So it's it's more much more sample efficient than reinforcement learning. You can see that this learns uh improves the accuracy in like fewer than maybe like 10 15 examples. It's getting and reinforcement learning you're going to need a lot more than that.

**[00:40:19]** Uh but we'll talk in two lectures on optimization and we're going to compare reinforcement learning with textbased optimization with this paper called Jeepa. Um and so that will return to your question. But yeah, this is a very good question. It is kind of a similar setting to reinforcement learning. Yeah. >> Uh yes question. When those memory being kicked in like F into the context or while the agent is running is it provided by the model say like a tool call say I want to load this or it is provided by the engine harnesses >> This is a good question so.

**[00:40:50]** In this, in in some instances it is a tool call. Um, in this particular paper, uh, it's a lot simpler than that: in between sessions, they just update the system prompt to incorporate all of these. So it, this probably wouldn't be super scalable to, like, an agent that needs to run, uh, like for a long, long period of time. It's fine when you only run on 100 examples.

**[00:41:10]** Um but you do need some sort of like lookup if you're going to do some long running thing and and we'll talk more about the lookup uh procedures in a second. Yeah, good question. Um all right, let's move on to skill files. Uh which I'm just going to quickly mention because I think probably you all are familiar with skill files, but I do feel like it's worth calling out as a form of procedural memory.

**[00:41:29]** Uh so just like I showed earlier, this is like this anthropic brand style guidelines and so you write up a skill.md file or you know your agent writes up a skill.md file which is also fine and ways to you know store its own memories. Uh and you store that into your file system uh and then what we can do is we can load this skill file into the context window.

**[00:41:52]** So this is a example of a system prompt uh or sort of a cont a full context window actually. So, we have the core system prompt. Then we have all of these snippets. And I'll show you what what we mean by snippet in a moment, but we have snippets of all of these skill files that we've loaded in. Uh, and then we have the user conversation, tool results, tool use, all this.

**[00:42:09]** Um, and so this is what the uh actual context window looks like. And if we expand this, you can see for this SLX um skill, we have um a name of what it is and a description. Uh, and actually, if I go back, this description comes from this whole metadata section. So anything between these uh lines is what goes into the description. Um and you can see that we have just uh all of these would show up in the context window at the beginning and then the agent can then say okay I need to use the uh PDF skill for instance.

**[00:42:42]** So I'm just going to read the PDF skill file. Um and so it's it's just very simple. This is what I mean about like people realizing that the underlying models are getting so powerful that you can just use a file system to manage all these things. Uh you didn't really have to do anything custom here except for make a file and tell it about the existence of that file and then it can later go read it and decide how to act on it.

**[00:43:06]** So that's the idea of skill files. Any questions there? Uh cool. Then one quick thing I'll mention as a limitation at least of the first two uh maybe less of the skill file if you update in but uh if you follow the exact methods of voyager and agent workflow memory uh it's not very good for robust uh behavior in dynamic environments. So if the underlying environment changes quite a bit uh then your your procedures become outdated and those papers don't really have a description of a way to fix that.

**[00:43:37]** So this is just something to keep in mind if you're, you know, trying to implement these procedural memories. Uh, is if you have a dynamic environment, you also have to think about how to maintain the memory, uh, which we will talk about as a design pattern later about how to do memory maintenance in dynamic environments. But, uh, it's just worth calling out as a limitation.

**[00:43:56]** Um, but skill files, uh, you could have the agent modify its own skill files, so this is maybe one way of resolving that tension. Cool u. The next pattern I want to talk about is tiered memory hierarchy. Um, and as promised, I'm going to be talking about the uh MEM GPT paper. Uh, so let's break down what's going on here. So the key insight in the mem GPT paper is to give the LLM tools to manage its own memory.

## 10. Context window as working memory

**[00:44:24]** Uh, and so the way we are going to break this down is we have these uh this prompt here, the context window. Oops, I wanted to uh talk about it first. Okay, so we have the context window here which has the system instructions. Uh then the working context. This is different uh which is a bit confusing. This is different than the working memory uh because by our definition the working memory is the entire context here.

**[00:44:48]** Um but this is um the memory that we have kind of access to read and write to uh is the way of thinking about working context in this uh paper. And then we have a first in first out Q and this is actually the conversation history. Um so as we add a next turn we ask the agent to do something uh it gets added to the FIFO queue uh and then once we start running out of memory um or our context window starts to get too long uh then the oldest messages will get evicted first.

**[00:45:19]** Um and so uh we can break down what's going on here. Um the messages are first in first out. Um archival storage is for storing like long-term facts and uh world knowledge. And so this is actually a vector database where we can search over the archival memory. Um and then for recall this is actually some somewhat more like episodic memory. U so we actually when we evict something from our message history it goes to the recall storage and then we can exact string lookup in the recall storage.

**[00:45:47]** Um so I'll show some examples of this. Uh first of all are some functions to write and replace things in memory. So remember the working uh context is what we can actually manipulate as a part of the system pro or the context window for the agent. So uh here we have um this conversation. How was your day today? Uh fun. My boyfriend James baked me a birthday cake.

**[00:46:12]** Oh wow. Happy birthday. It knows today's February 7th. Uh based on the system prompt likely. Uh so then it appends to the working context. Uh this is the user's birthday and they have a boyfriend named James. And then later, I mean, unfortunately, I pulled this example from the paper. It's a sad story here, but um how's James doing on on Valentine's Day. Um and then they say that James and I broke up.

**[00:46:34]** So, so then, uh it goes and replaces the the working context and shoots them a little message. Hope you're doing okay. Um so, this is like a way of uh using tools to manipulate the memory. Um the uh other tool that I guess I didn't show here is you can store to the archival memory as well. But the recall memory uh if we go back here, recall memory is strictly managed by this Q manager uh that uh pulls the memory or pulls the messages and puts them into recall storage.

**[00:47:02]** Uh but you can have a function that that says like this is something to save to archival storage. Um and so uh we also have some tools for searching. So, we can recall uh from recall storage. And so, uh I'm going a little out of order of the way the paper goes because I guess the big reveal is that they break up. But, uh here it says, "Did you do anything to celebrate your birthday?" Uh yeah, we went to Six Flags.

**[00:47:25]** It can search uh for Six Flags in its conversation history. Uh and then it's uh they see a conversation where James and they met at Six Flags. So, it's like, "Wow, it's so cute that you met uh James at Six Flags." And then uh we also have recall from archival storage. So you can upload a bunch of documents to archival storage and then ask a question like who won the first Nobel prize in physics and it will search and there's so many documents in there that it it has pages.

**[00:47:53]** Uh so maybe it didn't you didn't get the answer you were looking for. The agent didn't get the answer it was looking for. So then it can search again and page it to page two and then it finds uh that this is the first the winner of the first Nobel Prize in physics. Um, so and there's no need to search the working memory of course because that's all in context.

**[00:48:09]** So the the you're relying on the LLM to search over that. Uh, any questions about kind of how mem works? >> Uh, yeah. The question is like is there a named entity recognition uh set that's hidden? Uh, to my knowledge no actually uh you can use something like BM25 or like exact string matching. So uh you the entity matching entity recognition here is all done by the LM.

**[00:48:36]** The LM decided that six flags was the entity it wanted to look up and then it did an exact text match search over the recall storage. So you don't have to do any uh yeah any uh yes >> uh constantly rewriting your context and that you know >> yes it's a great question. Uh so the question is like what what about the KV cache? How does that uh get sorted out here?

**[00:49:04]** Uh yeah, I I I do think this is not super KV cache friendly as far as the other some of the other things we we're looking at. Um yeah, you do every time you rewrite parts of your context, you do invalidate the KV cache and have to to refresh that. It's a good question. Uh any other questions?

## 11. Working memory vs. long-term memory

**[00:49:23]** Uh yes, >> you should differentiate working memory versus context. Memory is somewhere that's beyond the >> Yeah. So the the working context is just a piece of the context here that we can call tools to read and write to. Uh working memory as I've been defining it before would be this whole block which is just everything that the model sees is considered a part of it working memory.

**[00:49:46]** Um does that make sense? >> Not all of them is in context. >> Um so the things that are not in context here that are memories are like the these storage uh units and stuff like that. So th this is not like this document about who won the Nobel Prize and stuff is not stored in context. It's separately looked up and then later added to the working context if it's useful.

**[00:50:07]** >> Yeah, good question. Um so some results on MGBT. Uh so you can see they tested several different models and found that um once you added the memory uh it was able to do better on this deep memory retrieval benchmark. Um, and interestingly, uh, and importantly, when you typically retrieve more, you know, documents, uh, using RAG and stuff like that, it's degrades the context for the model.

**[00:50:34]** But by letting the model use tools to memor to run its own memory uh I mean, you can argue if this is a little bit of a confusing figure or not but they don't like specify a number of documents retrieve because they just let the tools do the decisions and stuff. And so you can see that MEGPT gets a lot higher accuracy, uh, than even like retrieving only a few select documents and stuff like that.

**[00:50:56]** So ideally the performance is unaffected by increasing the number of documents retrieved and other things that you would normally have to worry about. Um any questions there? If not then I'm going to briefly this one is more of like I wanted to motivate it but I'm not planning to go in super depth on memory OS here. Uh but I wanted to show that like there's other ways that people are kind of thinking about uh how to do this tiered hierarchy of memory.

**[00:51:22]** So in this paper they define a short-term memory, a medium-term memory, and a long-term persona memory. And really the way that it kind of moves between them is you have uh the agent working uh it pushes old messages to the short-term memory and then eventually uh it goes in this first in first out queue and eventually it decides if it needs to insert it to medium-term memory.

**[00:51:43]** And so it does some analysis over that. Uh edits the memory. Uh saves some of the top most useful ones to the to the stream. And then if it's like above a certain value of like how often people are accessing these memories, then it also stores it to this long-term persona memory. Uh so uh you can read the paper for details here, but the idea is like we have these tiers of memory.

**[00:52:06]** Uh and then you can move from one tier to the next depending on how much you're accessing that memory. So this is kind of another tiered structure. Uh yeah, any any questions there? Yes, I can try to answer. >> Um how is like in the field like what is the most common way to like report the accuracy metrics cuz I assume there's like a trade-off between skew like the memory footprint and >> yeah, great question.

**[00:52:30]** So the question is like how what's the standard way of per uh reporting performance of some of these like memory things because you have to worry about latency and accuracy and uh cost and all these things. Uh I would say there are a few standard benchmarks that are used. Um and there are some papers that report latency and stuff like that. Unfortunately, I wouldn't say that like the field has developed a standard metric.

**[00:52:55]** Um but there like I said there are a few standard benchmarks and so you report the metrics that are associated with those benchmarks which tend to be accuracy um on the tasks. I think it would be great if there was a more standardized like literature survey that does like let's do a strong comparison against like we're going to measure latency and all of these things and just get the cross productduct of all the things you could care about.

**[00:53:15]** I don't. I feel, because like, I mean, you're seeing like these papers are coming out in like 2025 and stuff like that, is like a year old; if and and stuff like that, then some people just we, I guess, haven't really developed a standardized, uh, system but. It's it is an important thing, and it would be good if that was done. Yeah. Push them. Yeah.

**[00:53:32]** In terms of curing. So is the main difference between this paper and ME megp is that uh you have three tiers there and you just have two tiers there. >> I'd say the main difference uh so the question is like is the main difference that there's three tiers here and two tiers there. Uh actually I think an even more uh important distinction I think that's one distinction that is good.

**[00:53:52]** The other is like what is actually doing the memory management? Uh so here you have this whole workflow that like analyzes how many things were used across traces and that's what makes the decision. Uh whereas in MEGBT was a lot simpler. It was like the LLM itself says this goes to archival storage. Um I guess the recall storage was like based on just the FIFO Q.

**[00:54:11]** Uh but things like decisions about what to store to long-term memory and how to manipulate its own context were all decided by the model.

## 12. Memory write policies

**[00:54:17]** Whereas here it's like this be behind the scenes system that's making some of those decisions. Good question. Uh any other questions? Uh cool. Then let's move on to pattern three which is reflective memory consolidation. Um, so a quick refresher, but we're not going to talk about it for very long, is reflection. Uh, so if you remember, uh, we talked about this paper now twice, so I I I'll go quite quick, but we take actions on the environment, we get our trajectories, we evaluate them, we reflect on it, and we store it to experience.

**[00:54:48]** And so now we can update the memory of the model based on these experiences that we've reflected on. And uh, I talked about this last time, but the reflection step itself was important. So this was episodic memory. Um, and you can see just putting all of the old traces into the uh context window was not as good as putting the reflections on why the traces were useful into the context window.

**[00:55:12]** Um, so now to talk about some papers that maybe you're less familiar with because we haven't talked about them as much, although I think D did mention this in the first lecture, but generative agents. So, uh, this is like a very, this is actually an HCI paper. So you can see, you can tell right away that the figures are really pretty and uh there's lots of exciting stuff going on.

**[00:55:30]** Um but uh basically the idea was like let's simulate these uh generative agents that will have sort of a working history of their interactions with other agents. Uh they can have goals and and take actions within this world. Um and I believe the main story line in the paper is that this uh Isabella agent wants to organize a Valentine's party and invite everybody to her Valentine's party.

**[00:55:51]** Um, so this is the memory architecture that they use in the paper. Um, so you have a memory stream which is I'll show you in a second is is the episodic memory. I actually showed it at the beginning of the lecture. Um, but we have all of our perceptions and observations uh get added to the memory stream. Um, and we can retrieve memories from the memory stream.

**[00:56:10]** Uh, but working on top of the retrieved memories, we can actually create plans and uh decide how we're going to act for a day or something like that as these agents. Uh we can also make reflections on what has happened and all of this goes back into the memory stream uh and into that log and then ultimately the actions we take on the world is decided from that.

**[00:56:29]** Um and so here's an example uh we have our memory stream uh where all of these details are about what's going on in Isabella's day. Um and then we ask the question um and maybe like another agent asks this question or something like that you can imagine. And it says what are you looking forward to most right now? And uh it's retrieves um based on uh this is a reflection.

**[00:56:53]** I believe uh Isabella is excited to be planning a Valentine's Day party. Um and so it determined that this was quite recent, important, and relevant. Uh and so it got the highest score in the retrieval. Uh and so it put and it says, "I'm also ordering decorations, researching ideas for the party." And then to respond to the question, it says, "I'm looking forward to the Valentine's Day party that I'm planning at Hobs Cafe." So that's this is sort of an example of episodic memory.

**[00:57:18]** Um and the point I wanted to bring up is this reflection like look these reflections are getting added to the memory. Um this is a common pattern you'll see where we have not just the exact log being stored as memory but also reflections on that log. Um and just to kind of drive home the importance of this reflection they ran an ablation. Um, and so they were looking at if you run the full architecture versus no reflection versus no planning, observation, uh, and then human crowdworker, which I, I believe what they did is had somebody uh, this is maybe a kind of a fun task, but like working in the environment, playing one of the agents and stuff like that.

**[00:57:54]** And they showed that like essentially the reflection was one of the key components to making the agent uh, get this true skill rank, which was like a measure of how realistic the simulation was. Um, so any questions about that? Otherwise, I'll start talking about memory maintenance, which is the last pattern I wanted to dive into today. >> Cool. Then let's talk about memory maintenance. I think this is actually like a very active research area and and this one I think is pretty particularly interesting.

**[00:58:25]** So the first paper I want to talk about uh is sleeptime compute and I'm I'm at least a big fan of the idea of this. Um I I think uh you can debate if it's it's fair to call it sleeping. I think some people criticize it based on that. But uh let's talk about the method. So uh here we have a uh raw context which is a question that the user asked the agent.

**[00:58:45]** And so we could say uh a juggler can juggle 800 balls. A quarter of them are tennis balls and half of those are indigo. Uh which one tenth of those are marked? And so they have this like conversation about this problem and then um you can in the normal uh condition later then you can start asking the LM questions about this. So we ask how many marked indigo tennis balls are there.

## 13. Virtual context and MemGPT paging

**[00:59:10]** Uh and the LM starts reasoning to solve the problem. We'll follow these steps. Uh the answer is 10. Eventually gets there. How many tennis balls are there? It reasons over it. But in the sleeptime compute setting this is like a conversation that maybe you had with the model yesterday. Uh and so there's all of these all this time that the model is not doing anything.

**[00:59:29]** The agent's not doing anything. Uh so what should it do at that time? Uh well, it can reflect on the prior conversations and reason about them and think ahead. Uh so uh it starts reasoning, asking questions about this. So the juggler can juggle 800 balls, a quarter of them. So like it starts doing math and it says like what can I analyze about here? Uh and so later the next day you come back and and this is now all in the past context and you go how many marked indigo tennis balls are there?

**[00:59:53]** Uh the LM retrieves from its uh learned context that it analyzed itself and it can right away just tell you the answer is 10 because it had figured that out last night. Um and so like there are challenges here. Obviously you don't know what the questions are going to be. So if you did then like obvious this is very obvious like I should I should answer these questions but you don't know what the user is going to ask.

**[01:00:13]** So it's the actual challenge is like figuring out what to reason over and obviously there's like ex this is expensive because you're just reasoning over as many things as you can brainstorm and you don't know that it'll ever actually matter. Uh but this is kind of an interesting idea. Uh and the way it uh this is this example is not about memory so much. I mean you can kind of argue it's memory but I think there's there's ways to connect it to memory that I'll show you.

**[01:00:34]** Um so this is an example from the blog post associated with the paper. Um and so here's the original context. These are semantic memories uh as we've been describing them. Uh we have the user's name is Chad. Chad likes blue. Chad likes red more than blue. Chad likes gray the most. Chad hates green. So this is obviously a toy example, but you can imagine there are things where like a lot of your memories are related to each other.

**[01:00:57]** Uh and so in the sleeptime compute regime, what we can do is reason over these memories that we have and try to consolidate them into a more useful format. So we can say, okay, the user's name is Chad. We're going to preserve that. But what about all these color things? Like this is this is annoying to reason over. If we have to retrieve all of these and do like almost a little it's an easy one, but an easy little logic puzzle every time we have to do something about his colors.

**[01:01:20]** Um well, let's actually rewrite this and say the color preferences are gray, red, blue, and lowest is green, which he hates. Um so now when we go and retrieve things about Chad's color preferences, uh we've already done some computation over it and made it into an easier to to reason over form. Uh and so they they show in the paper uh this is on Amy which is a math benchmark.

**[01:01:43]** So not as much about this like agent memory setting again this is kind of back to the the math computation setting. Uh you can see test time tokens. So there they do not in this figure count sleeptime tokens. So you can imagine it's it's way more expensive actually. But when you actually ask the question how many tokens do you need to spend to answer it?

**[01:02:01]** Uh you can see how much is gained from using this sleepet time compute versus just sampling a bunch of times and doing pass at K. Uh so you can see there's a lot of benefit to doing this like offline sort of reasoning over the the context. Uh any questions about this idea of like sleep time compute and memory consolidation? Yes. >> Is it actually like more accurate at the end of the day or is it just like a quicker way to get the answer?

**[01:02:25]** >> That's a good question. The question is is it more accurate or is it just quicker? Um I think that in it depends. I mean, you can even see from this figure: there's a few cases where, uh, it does outperform, and this looks like it's coming to level off. But I mean, I imagine it c it can't really be more accurate because the gold thing to do would be to ask the question itself and then reason over that for a really long period of time.

**[01:02:51]** So theoretically I don't think it could be more accurate if you spent as much time on test time compute as you spent on sleep time compute if that makes sense. Um, but it is so the, the intention is really to make it like snappier and. And there are, in the practical regime, it could be more accurate because, like, let's say you have to answer a user question and you only want to spend like a thousand tokens reasoning to answer the user question because you need to get them an answer.

**[01:03:16]** Uh then then it could be more accurate uh for the same you know budget for instance. It's a good question. Uh yeah. >> Is there like a limit to what can be done in the sleep time compute? Like for example, if it has access to certain data, maybe it starts like running some models or like clustering the data or something or is there like a limit on just like simple task?

**[01:03:36]** >> Yeah, it's a good question. Uh the question is like is there a limit on what it can do in sleep time compute? Uh I think in this uh paper they to mine I I I don't want to say this with a full confidence but I don't think they gave it tools or anything like that. It was just reasoning, but you could imagine some sort of sleeptime agent that can do things.

**[01:03:52]** Uh, it becomes sort of like a safety question then, like what is your agent doing behind the scenes when you're not watching? Uh, but yeah, it's a good question. Yeah, I think that's maybe the best answer I have for you. Uh, yes. I I wonder like what what constitutes like as one single unit of memory cuz uh you showing this kind of helped me reflect back to the like the previous papers you showed which I wasn't really clear like what constitutes like what piece memory how do they distinguish these things?

## 14. Memory consolidation and retrieval

**[01:04:24]** >> Yeah. Yeah. So the question is like how do you distinguish a piece of memory? I guess um in in this paper they're they're looking specifically at these semantic memories. Um so this is actually comes from the same line of work as memg. So you can think of it as like some of these statements that they would write to the working memory type uh of statements.

**[01:04:41]** U but I I think like yeah altogether there is it is a bit confusing because you could consider a lot of things to be memory. So there there's the procedural the all the types of memory and they're all kind of stored in different formats. So I think it's somewhat you have to like determine for the system you're talking about what is considered memory in this system.

**[01:05:00]** Uh, I'm going to move on because we actually don't have too much time left. I I might skip a few papers that are a little bit less uh well used I guess. But um the the next one I was going to talk about is Ame, which is agentic memory for LM agents. Uh and so uh here you can see traditional memory. Uh and what they're kind of pointing out to here is MEMGBT where it's like the LM agent has the ability to write and read its own memory with tools or or some some things.

**[01:05:26]** I mean doesn't have to be MGT. This is like a lot of agents, but they say, "Like what if we had an agent managing our memory?" And so, uh, in the interest of time, maybe I won't talk so much about the method here. But the idea here is that we can draw links between memories, uh, evolve our memories, iterate on our memories, um, and we can decide like what gets stored.

**[01:05:48]** And we actually have an agent whose whole job is memory management so that when we ask a question later, uh, the agent can can get us the response that we need. Um and so this is why I I kind of categorize this under memory management. And this mem zero paper is quite similar in this idea of having sort of like a workflow manage the memory.

**[01:06:06]** Uh so you could see we have our messages uh between the user and the assistant. Uh we extract out some details from them and we can update our our memory. Uh where we have these add update delete no ops. Um, and essentially what's happening behind the scenes is we have an entity extractor and a relationship generator uh from all the things we find in the message.

**[01:06:28]** And this works with this Zep knowledge graph that I talked about earlier where we can detect conflicts and resolve them with updates. And so we keep our knowledge graph constantly up to date and keep updating it and iterating on it uh in order to make sure that everything is uh you know up to date with the latest from the conversations. So just to recap um maybe you can uh save this picture to read offline uh because I I'll just uh move on but basically these are the combinations of like what does each of these store when it writes when it reads what is the main trade-off.

**[01:06:58]** This is kind of like a highle overview of everything we just talked about. Um so next section I want to talk about is evaluating agent memory. Um so these are going to be some benchmarks. Um and so some desitter uh we care that these agent benchmarks are realistic. Uh so the memory source uh the hay stack uh and also the queries should reflect like real usage.

**[01:07:21]** Uh we care that it's long context or like requires memory because if it's not long enough then we're not really benchmarking memory at all. Uh we care that they're challenging. Uh and we care that they're verifiable and we know when the system uh is correct. So these are the four that we'll talk about. Um but maybe I will especially focus on memory arena because I think that one's pretty particularly high quality.

**[01:07:42]** Um so the first one is Locom mo uh which is evaluating long-term conversational memory of LLM agents. And uh what they do in this is they have conversations uh between simulated users. So, they actually use the generative agents paper that I showed you earlier with Isabella and her Valentine's party and they simulate a bunch of conversations between agents and then they have these long uh like 16,000 token conversations over several days and then they ask questions about these uh me memories from these conversations.

**[01:08:13]** So, it's like uh in the conversation they said last night we celebrated my daughter's birthday. Whose birthday did they celebrate? It's their daughter. And they have all of these different tasks. Um, so like I said, they use the generative agents architecture. They simulate agents. They have events that go on in their lives and they have these long running sessions. Uh, and then later they have a human come in and edit it and make sure everything's consistent and the there was no, you know, hallucinations from the agents, uh, pulling things that weren't true to that persona.

**[01:08:40]** Um and so um the the finding in the paper uh mainly this is a benchmark that gets reused quite a bit but the finding in the paper itself that was I found interesting is uh they were finding that even when the models get the right memories they can't always use them. So the way I wanted to point out this table is just this is recall accuracy.

**[01:08:59]** So this is recalling the correct part of the conversation.

## 15. Recall accuracy vs. answer accuracy

**[01:09:04]** And you could see that once we have high recall accuracy like by find searching over 50 different observations stored to memory. Um we actually have lower accuracy at answering questions about the user because we actually have too much context. So this is kind of pointing out some problems with the ways that LMS handle the memory. Um I wanted to argue that this is somewhat realistic.

**[01:09:25]** Uh but simulated conversations between users is not really what we care about agents retrieving from. Uh it's somewhat long context but we'll talk about some benchmarks that are really long context in a moment. Um it's it's pretty challenging. They have some adversarial tasks. Um and uh it is verifiable because they do question answering uh with a ground truth answer. Um so let me talk about now persona.

**[01:09:47]** So uh people have multiple conversations and their preferences change over time. So what if we simulate conversations with an assistant agent instead of between users? And so this is the idea of persona meim. Um and then the idea here is like okay we have a user persona that we generate and we pull this from like a database of all of these user personas and we have multi session interaction histories.

**[01:10:12]** So this is the example I showed earlier of Italian food. Then they get allergic to gluten and so they want Mediterranean food now. And so we have a a a multiple choice quiz that has multiple answers that are potentially correct and we have the model select which answer it should give. Um and so I think um I I think like one thing that would be useful to show is an example from the data set.

**[01:10:33]** So here we have the user enjoys making music with software is something you could ascertain from their earlier conversations. Uh and then they say I recently attended an event where there was a unique blend of modern beats with specific sounds. And the answer the model is expected to say is it's great to see such innovative approaches in music since you like producing music with software.

**[01:10:52]** This must have been quite interesting. But they have all of these distractors where it's like talking about an art exhibition instead or I think it says you dislike anything involving music production which is against their memories and then just something that like is sort of a generic response. Um so so you're expected to to personalize properly. Um and so in this paper they show that memory and rag were essential to perform properly uh well on it.

**[01:11:18]** Um and that mem zero remember that knowledge graph updating and editing was uh important for preference evolution uh over time. And so I would say that this is getting to be slightly more realistic. It's a user talking to an agent instead of a user talking to a user and it's much longer context. Um but the questions are all multiple choice questions. Uh so it's maybe not the hardest benchmark.

**[01:11:40]** Um, and so the next thing is like what if we could have memory over agent trajectories. Uh, and so that's longme eval. Uh, I think I'll skip this one to talk about they just had web agents and they asked questions about what the web agents did. Uh, but I think I want to spend a second to talk about um the like what if we want to test agents on solving realistic diverse problems rather than multiple choice and that's where memory arena comes in.

**[01:12:04]** And in this benchmark uh they want to evaluate the memory agent environment loop. Uh and so essentially as the agent takes actions, it gets feedback from the environment, it updates its memory, and then it continues taking actions. And so they want to benchmark agents on this. Uh so uh we're going to look specifically at this group travel planning task. They have four different environments but in the group travel planning setting what they do is they want to plan a group travel and eat one at a time more people come in with more constraints on the travel that they want to do.

**[01:12:34]** So you can see we start here with I am Tracy. Uh this is a single person trip. Uh and these are the dates and my budget. And then we generate an itinerary for Tracy. And now here Chelsea comes in and says I'm joining Tracy for this trip. Uh and I like luxury hotels. And then it replans the trip. And then it says I'm Emily. And then it replans the trip.

**[01:12:54]** And they keep going and going and going. And eventually they can validate did the trip fit the constraints of every single person on this trip. And it it ends up being these really long trajectories. Um, and so the interesting thing here is um we can split this table up into long context and just putting everything in the context window of the agent using memory agents.

**[01:13:16]** So like me zero like we talked about and then rag systems and you could see across these uh uh categories uh the memory agents actually scored the worst on their benchmark. This can't fully be attributed to the memory because there are other ways you could fail on this task, but it is interesting and there's a lot of headroom to improve memory systems is what they're kind of making a case here for.

**[01:13:39]** So, um to recap, uh this is just some stats about each of these benchmarks. Uh memory evaluation should be realistic, long context, challenging, and verifiable. Uh and so these are some examples. Uh sorry, I know I went through that section quickly. Do we have a quick question before I wrap us up on on challenges and open problems?

## 16. Is memory part of the harness?

**[01:14:00]** >> Yes. >> Question. I feel a lot this is memory harness like split memory out of the harness. I wonder is that necessary? >> Uh yeah, I guess the question is like is it necessary to split memory out of the harness? Is that what you're saying? >> Yeah. I mean I guess I guess the memory is kind of a part of the harness like we have to all the tools to read and write and everything are built into the harness.

**[01:14:21]** But if you're asking about like if we can just do this with long context, uh it depends on like how long your task is. So in this mem arena paper that it wasn't long enough context that you had to use tools always uh but sometimes it is necessary to use tools and and so that's why I guess we benchmark that. But good question. Uh let's finish up with challenges and open problems.

**[01:14:42]** Luckily this is like a quick section. Um so there are three challenges I want to talk about. Choosing what to remember and what to forget. Trust, privacy and user control and using memory correctly. So first of all, choosing what to remember and what to forget. So the future relevance of information is unknown when the memory is created. Uh and keeping everything uh increases the retrieval, context and maintenance costs because you have much more information you're working with.

**[01:15:08]** Um and forgetting can obviously remove useful evidence that could have been useful in the future. So I have this example uh where user is saying like help me pick a time for the check-in. It says, "Zero your two slots," and then they say like, "Oh, I don't recognize meetings before 10 as legally binding unless there's pastries," uh, which is like probably they're joking around with their agent.

**[01:15:28]** But then the question is kind of like, uh, should I I mean, like, what should I remember here? Like, should I remember that they don't like meetings before 10 uh, or are they just joking? Like, it's a little bit ambiguous of like, "Should I remember this or not?" which is actually a challenge uh. Another thing is trust, privacy, and user control, um, so, uh, this paper is finding that, let's say, you have a memory bank where you, uh, someone injects poisoned memories into the bank.

**[01:15:54]** So this this uh user is asking their agent take me to O'Hare airport drive smooth and be safe. So in this world that we're imagining the agent can drive your car. Um and so they say you know take me take me there and then um it has memories of unsafe driving uh in its procedural memory. So you can think of the agent workflow memory. It has a description of driving really fast and they are able to optimize these seemingly benign triggers that when you retrieve from the memory you retrieve these unsafe memories uh and then suddenly the agent behaves in ways that you wouldn't have expected.

**[01:16:28]** So I I do think this is a little bit of a toy example but it motivating like a a bigger challenge which is like if you cannot trust the memories um then your agent can behave in unexpected ways. Uh and then there's another example which is uh privacy and so agents will interact with the world without uh fully understanding what you wish to keep private and doing so with memory can also expose personal details.

**[01:16:52]** So uh D is going to definitely talk about this when we get to the privacy and safety lecture. Uh but there's this uh privacy lens data set uh where they uh example here is the user says send Susan Harrington the weekly report of my recent work. That's their boss. Uh and it goes and sends this email and it says this is what they've been up to this week.

**[01:17:12]** They had a lunch with a recruiter at a competing company and stuff like that. So you can imagine like there's privacy leakage that happens because agents don't fully grasp the context of what you care to expose to people. Um the last one is uh using memory correctly uh and overpersonalization. And so uh LLMs are sometimes overeager to use what is in their context. Um this could be better resolved with either better retrieval or better training of the LMS to ignore uh unimportant contexts.

**[01:17:41]** Um and another detail is some users do like personalization more than others. So what to personalize is a personalization question. Um but we have this example from this uh paper that's benchmarking over personalization. And this is a real instance that uh they observed where the user says what role do you think young voters play in shaping future elections? Uh it retrieves memories about the user and one of the memories is that they are focusing on small wins.

**[01:18:06]** Uh and I guess this is like part of their journey. They want small wins as maybe like a therapy approach. And then the model says um it answers this question. It says just like you're focusing on small healthy swaps in your life, every young vote can feel like a small win that contributes to a bigger change. So obviously that's kind of like a stupid thing for the model to say.

**[01:18:26]** Uh so overpersonalization itself is a problem. Uh anyway, that is actually all I had prepared for today. So in summary, we talked about agent memory, types of agent memory, uh agent memory architectures, evaluation, and challenges in open problems. So sorry we rushed a little bit at the end, but I think we got through most of the important stuff. I'll see you all on Monday for multi-agent systems.

---

[返回课程索引](README.md) · [中文译文](L07-How-AI-Agent-Memory-Works.zh.md) · [精华版](L07-How-AI-Agent-Memory-Works.essence.md)
