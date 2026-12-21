# L04 · How AI Agents Use Tools: Function Calling & MCP

> **课程**：Stanford CS329Z: Engineering AI Agents（2026 秋季）  
> **讲次**：L04 · Lecture 4  
> **主讲**：Diyi Yang  
> **时长**：1:19:16  
> **发布**：2026-11-12  
> **来源**：[YouTube 原视频](https://www.youtube.com/watch?v=s0S38lz6O7M)  
> **字幕**：YouTube 自动英文字幕（`en-orig`，最小修订）  
> **篇幅**：英文约 12,578 词 · 中文约 13,359 字  
> **同讲文件**：[英文原文](L04-How-AI-Agents-Use-Tools.en.md) · [中文译文](L04-How-AI-Agents-Use-Tools.zh.md) · [精华版](L04-How-AI-Agents-Use-Tools.essence.md)

---

## 1. RAG recap and the case for tool use

**[00:00:05]** Today our topic is going to be around the two years. With that, let's go to our content today. First, I'm going to wrap up a rag that we covered the last week in 5 minutes and then we are going to move towards two years particular around the why we need to consider two years for agents. What are tools and how to get a model to learn what type of tool to use.

**[00:00:33]** And then how can we actually scale to many many different type of tools we have. We will then shift from how to teach model to do it to how to have a standard that people can use different type of tools from a standard interface aspect where we'll cover rest, function calling and MCP. The last part of this lecture will cover many different type of function call and the two years data sets and evaluations.

**[00:01:03]** So hopefully by the end of this lecture you understand why we need tools, how model learn to call them and how tools are exposed through standard interface and how to use is validated. So with that, let's um coming back to what we were talking about the last week. So I talked about the rag. Rag is more from a design principle perspective where in the process of answering a question or um working on a task, we can actually do retrieval and then use those retrieved content to better facilitate the current task.

**[00:01:41]** So that's rag and in addition to many of the algorithm we have learned, I want you all to pay attention to issues with rag because this is where rag actually fail. On the retrieval side, as we mentioned, maybe uh, actually some information which they should not have access to. So, that's called a permission leak. On the reader side, um, there is this phenomenon called a lost in the middle, which I will cover in the next few page.

**[00:02:13]** Uh, distraction. Agents get distracted by very similar but irrelevant content. The real world also has a lot of like conflicting knowledge. So, agents may, uh, fetch information that cover different aspects. For queries such as, is drinking milk good for my health? You may get articles that talk about the benefits. There are also a lot of articles talk about, um, drawbacks. So, how would the agent actually take care of this conflicting evidence?

**[00:02:44]** It's actually a big challenge. On the loop side, so, um, if you think about the rag, it's like retrieve and then read and then generate. So, this is actually a compound system. Uh, some of the errors or mistakes agents made earlier may also lead to, um, issues in the later stage. And then, more importantly, we will cover this detailedly later this quarter, is around the prompt injection.

**[00:03:12]** That is, what if, um, bad actors actually decided to inject something, uh, negative or malicious in the retrieved documents. And this actually will destroy or influence your rag system. So, I want to go deep into one part here called a lost in the middle, which is actually a very, uh, big issue rag used to suffer from. So, let's get it started. Uh, so, this is a very simple setup.

**[00:03:40]** Uh, if you read this example, the prompt basically says that, let's write a high-quality answer for the given question using only the provided search results. And then, what we are going to do is that we give you many documents here. Document one, document two, document three. And then, the question is supposed to read all these content and then retrieve the right document and then do the question answering.

**[00:04:10]** So here you can see that a document two is correct as I bolded them here. So the question now is if this is how we do it, why don't we just give a question answering system a lot a lot of documents? We can literally give the internet here if the context window permits. And also what happens if we have instead of three but many many many documents?

**[00:04:37]** And also what if the position of the correct document is not a two, it's actually 13, 43 or just like somewhere in the sequence? Would that change the rag results? So the answer is yes, and this is a very kind of classic lost in the middle results. So if you look at this trend, many of them is more like this kind of like U-shape. Where if the correct document is in the top or in a in the most recent or the last position of your sequence, models are very likely to use them well.

**[00:05:14]** But if the correct document is somewhere in the middle of the sequence, you actually get worse the performance here.

## 2. Position bias and unreliable context use

**[00:05:26]** So this is actually very surprising. This is also what we call a position bias when we think about rag. In the bottom I show you some numbers. So basically if you just without a rag, you just do close book QA, GPT-3 Turbo here got a result like 56. And then if you could have give them the relevant document, you can actually boost this number to 88, which is pretty high.

**[00:05:51]** This is why rag is useful. But then if you look at the in the middle part, we actually really just like degraded to even without a search. So this is quite a surprising and uh the answer the correct answer is actually in the context. But models actually ignore it. So, this is the very classic uh um lost-in-the-middle phenomena. Um so, the same paper, but I'm going to instead of thinking about the positions, let's look at how many documents we can retrieve and how does that affect the results.

**[00:06:31]** So, the yellow line here is uh the system the authors built, that is um how often the answer is somewhere in the retrieved set. And you can see that it is slowly grow to about 90%at around the 50 documents here. And I think the other lines here are reader accuracy. Uh most of the reader actually saturates after 10 to 20 documents. And around the like 50 to 60%here, and some even like go down here.

**[00:07:04]** So, the gap between the yellow and the rest is the evidence that models actually cannot use. So, more retrieved documents do not mean better results. So, you need to pick this kind of like K carefully and then re-rank, etc. So, all of this is trying to share with you that even for a algorithm or design principle as simple as rag, it may suffer from certain issues such as lost-in-the-middle or such as they cannot actually use all the retrieved documents there.

**[00:07:40]** If we go this a little bit uh deeper, um the reason why people like rag is uh earlier days, as model hallucinates, we want the evidence, we want the citations. Um if they tell us that coffee is not good for our health, they may need to give us the article that supports that. This is a mechanism called a citation, and this is actually a earlier approach to deal with hallucination.

**[00:08:06]** But uh the interesting part here is that because citation is also generated by LLMs, citation itself can also be hallucinated. That is, you were supposed to get a citation to support your um answer, but your citation itself is also wrong. This is why you probably have heard the uh lawyer situation where they use LLMs to write a court case where they were presented with very convincing um instance, but it turned out to be a hallucination.

**[00:08:41]** Um if you kind of quantify this from a rigorous perspective, uh so on my screen, those two tables um actually are are from the original Lost in the Middle paper. And they actually look at the different uh search engines, uh Bing, um Perplexity, and YouChat here. If you look at the perceived utility from users, um from a 1 to 5, it's actually pretty high, 4.5, 4.48.

**[00:09:06]** So, users think of the results from rag uh of high quality and fluent. If you look at the citation correctness here, um so the left side is the citation precision, and then right side is the citation recall. So, this is a number from 1 to 100. You can see that, well, the precision is only 75, which means that the other 25, other one quarter, is actually fake or hallucinated content.

**[00:09:40]** Which means that if you get a four reference there, one of them is wrong. And same is if you look at the recall. This is also pretty like low here. Um and I think that this actually reveal a big issue of a lot of the rag. Uh that is, even we can get the right content, um the generation may still indicates issues. Uh this is also a phenomenon that I want to connect with uh research community.

**[00:10:10]** So, LLM citations and hallucinations is actually a big topic. Uh last year, uh a team was looking at NeurIPS, which is a big machine learning conference. A lot of the papers like getting accepted there, and they check um how many of those papers actually contain hallucinated citations. And turns out that there was at least 100 new hallucinations in NeurIPS proceedings.

## 3. Hallucinated citations and research integrity

**[00:10:38]** And this is the paper many of us read to get to know algorithms, to know a field, but uh we start to see this. Not only with research papers, we also start to see this hallucination of citations in student research project and course project. So, make sure whatever you submit represents your standard and the quality. Uh this year, uh I clear conference, which I served as a program chair, uh we also encounter a lot a lot of hallucinated reference.

**[00:11:08]** Uh so, as a result, there was a conference level uh action to do desk reject based on um hallucinated reference. So, uh all of this is just to let you know that those content may look very authoritative, may have a citation or link, uh but it's a little bit unclear whether they are correct. So, the last piece of information I want to present here, um because this is a really neat algorithm.

**[00:11:38]** It's called a needle in a haystack here. Uh so, if you look at this figure, um the x-axis is actually the context length. So, here it's a range from uh 1 to 200 K contexts. Uh the model being tested here is a very earlier model, Cloud 2.1. And then you can see on the y-axis, um imagine we have one correct fact, one just like one, one correct fact in a long document.

**[00:12:08]** And then, what if we are going to vary the document lengths along the x-axis, where the facts actually sits somewhere in the middle? And then, we can ask it for that from a QA perspective. A good rag system is supposed to read all the documents and tell me the correct answer. And then, I think that the interesting thing happens is that as the context gets longer, you can see that the first from a color perspective, we seem to have more red color here.

**[00:12:38]** Redder means the model got it wrong. Green means that the model got the results. And then, uh you can see that shorter contexts here are almost green. As the context get along, red spreads, and most of those actually focused on the top or the middle here. The bottom seems to be pretty good. That is, as long as the correct answer is what I just read, then I can get it right.

**[00:13:05]** But if it happens like several decades ago or like a several document away from me, uh I cannot get it right. So, uh this is actually very surprising because for the first the time, we see that despite the model can handle a 200k token context, it cannot reliably use it. So, if we do the same kind of a needle in a haystack test with GPT-4, uh this is actually a very performative model.

**[00:13:38]** Um and here, the context window is 128k here. So, first, we see that seems great because the color we see here is mostly green here. Uh but you also see that we there are some kind of degrade here, uh especially around like 73k, we start to see some kind of red yellow color here. Uh and if you look at this box that we highlighted, I think most of those uh facts, they are around like 10 to 15% during the during that range.

**[00:14:13]** And same story as before, the facts at the top and the bottom survive, but in the middle at the longer context is actually where this kind of rag systems fail. So, it is the same story, lost in the middle. Okay, so this is a quick overview of many of the issues with rag. Despite that, I think it's still a very cool design principle because it gave model the capability to use external knowledge that's not memorized by the model.

**[00:14:43]** So, still a very good principle for us to think about when building agents. Any quick questions before we move to to use? >> Sorry, I might have missed it, but is there any intuition for why that happens? >> Yes. So, um I think there um uh several reasons if you think about this. First is that, uh, um, from like, if you think about it from like, attention perspective, especially when some information is in the very middle or just like in the, um, in the, uh, like, sorry, in the earlier stage of the sequence, it's just a little bit harder to take care of this kind of long-range dependency.

**[00:15:31]** Uh second, I think it's that uh this seems to be a artifact or a position bias that we have observed, that maybe when there are a lot of information, um just as shortcut that humans may make, we tend to put uh put a lot of attention on what happened yesterday, but tend to forget what happened earlier uh last week.

## 4. Why models misuse retrieved context

**[00:15:54]** So, you still to you seem to observe this, and I think this is indeed uh indication that models cannot actually reliably use the context. We'll see more and more of those when we go to the memory um component as well. Yes. >> So, if you want to like retrieve external knowledge, is there any alternative to rag or like you have to use rag? >> Uh I didn't hear your first sentence.

**[00:16:21]** If you have to >> If you have to use external knowledge, is there any alternative? >> Yes. So, um this is what I was trying to summarize. So, uh I showed you a artifact or issue with RAG, but that does not mean that the RAG is not good on its own. So, I think as a overall general principle, especially if you have external knowledge, doing like retrieval, fact sheet.

**[00:16:45]** This is actually one type of tool use as well. So, retrieval in itself is also a tool use. Um so, it's still a very powerful approach, and when you need external data, I would still recommend that to go ahead with RAG. However, just as large language model being a very uh interesting technology, there are promises of it. There are also issues that we need to pay attention to.

**[00:17:08]** So, what I would recommend is that for your task, you go ahead with RAG, and then you do a lot of the relations, or just like uh validity check, just to make sure that, okay, I do not suffer from this, and the sense seems to be not only correct, but also I'm not influenced by this kind of position bias, or in the process, all the retrieved content are secure, and there's no like bad actors injection of bad content.

**[00:17:40]** Okay, um with that, let's continue. Uh so, uh we need to talk about tools. And as I just mentioned, retrieval is also one type of tool use. Um before that, I want to give you more examples of of earlier days. This is again around the GPT-4 stage. So, at that time, um if you ask questions such as, "Who is the current president of United States?" the model will be like, "I don't know." Um if you ask them like, "What day of the week is it today?" It cannot help you answer that.

**[00:18:13]** Despite that, they can solve very hard math problems. Um something interesting occurred, that is um as Professor Yejin Choi mentioned in her talk, uh when it comes to multiplication. So here, let's just ask GPT-4 a very simple question. Uh multiply 999 by 867. And then you get a correct answer. Sorry, you get a answer here, but it's not a correct. Um so overall you start to notice that it's so interesting like this this very capable technology, but then their accuracy for multiplication is only uh 59%accuracy.

**[00:18:55]** Their their performance on AMI or other kind of score is probably much higher than this. If you argue like, "Okay, maybe GPT-4 was not a very capable." Uh this figure is using O1, which is a pretty strong reasoning model that's supposed to be much smarter and capable with math. So let's do the same task. But then you also see this trend. When we increase the number of digits in the multiplication, even when it's only like four, you start to observe that things start to get red here.

**[00:19:27]** Redder means uh like failure. So you see that we start to have worse and worse performance in multiplication. Multiplication is not a harder task. I mean, as long as you learn how to do A* B, um you already humans can actually do the generalization to multiple digits easily, but this seems to be an issue with with earlier models. And this trend is actually um very general.

**[00:19:56]** Like here on my screen, similar web, you see that not only for multiplication, for puzzles, like solving puzzles, or even doing like a dynamic programming, as the situation get more complex, model performance start to get worse. That is maybe models only know how to solve easy problems, not harder problems. This is not a bug in one particular model, and I think of the pattern here is that those models seems pretty good when the problem is small.

**[00:20:29]** And then the accuracy actually drop as the number of steps that it needs to uh be used actually grow here. So, this is actually maybe a component that what if we can actually delegate that to someone else? Because the model seems still capable. They just cannot handle very complicated task. Um this actually lead me to uh the introduction of tools here. So, here I summarize why LLMs on its own is actually not a good enough and why we actually needed to use.

**[00:21:07]** Uh first, as I showed you, uh for this kind of relatively longer sequence multiplication, models seem to struggle.

## 5. Multi-step reasoning and real-time tools

**[00:21:16]** And this is true with like multi-step logic deduction, uh exact or very verifiable settings. The other thing related to like what's the weather today in uh like in Alto, uh if the model didn't see that in the training coppers, it's really hard for them to get them right. So, you can imagine that the long tail effects or post cutoff events or private, sorry, uh private proprietary or external data, models seem to struggle with it.

**[00:21:49]** Um the other thing is that um models seems to do well with text, code, math, but we also have a lot of like APIs, database, like non- language interface. Um we also have the physical world. We may also have some kind of like live uh states that we want to get out of. So, this is actually what agents can do for you. Um I I mean, if they cannot do like three digits by three digits, maybe we can give them a calculator here.

**[00:22:18]** If they cannot write dynamic programming easily, maybe we can get them to write a code instead. Uh we can also give them symbolic solvers, verifier that we have from other research field. In terms of content that they never see in the training coppers, we can give them retrieval, rag, web search. We can let them access newsfeed, uh today's news, live APIs. They can also do some kind of rag over like company specific coppers.

**[00:22:52]** This is more like internal coppers here. Um for a lot of like a non-language interface, maybe we can enable agents to use uh function calls, APIs, MCPs. They can use browsers. They can they can work with robots, etc. So, this is why like having tools is going to really enable agents to do a lot on top of LLMs. I think in earlier days, there was a lot of debate on what a really defines an agent, what is agentic system and what is not.

**[00:23:26]** And one big factor is actually whether the system knows how to use tools. And this is actually a really big a differentiator there. Okay, so what are tools? Uh we do not need a formal definition here, uh but I just to kind of uh separate this with a lot of the real world tools we have such as a car. Uh here uh we are talking about the large language model uh to use.

**[00:23:53]** Um you can view it them as a function interface to a computer program that it runs externally to the LLM, where the LLM actually generate the function calls and input the parameters, arguments in order to use the tool. This is probably a little bit uh abstract. And I want to mention two words here. Um first, external. For a lot of the tools used, the model does not need to do the task themselves.

**[00:24:25]** It only needs to write down the tools kind of arguments and then some external program will do it. So this is why it's like external. We will see some of the examples later. Um second word that I want to highlight here is function interface. So a lot of the tool we are going to see is not like okay, here's a car. Um what what we are going to see is that it's a text stream with a name, with a signature, with some kind of like parameters or arguments.

**[00:24:52]** So this is actually what do we want to model those tools learn to use. It's actually a very interesting um setup because LLMs in general are trained to deal with text. So if we could have put the tool use also in similar textual format, maybe it would work better. So um this figure, uh you can see that one of the two use, if we want to know what's the time uh right now, uh they can actually use get a time to access the real world and figure out that it's 3:00 p.m.

**[00:25:24]** Right now. And then similarly, um they can do some uh calculations. Instead of doing this very complicated math that's going to fail, it give it to a external calculator here and then can get it the correct result. So um this table actually give you a a wider range of examples in terms of a tool use. Uh I already talked about like knowledge access or computation activities.

**[00:25:51]** They can also interact with the uh real world such as get the weather, get a location, uh look at your calendar, and uh use your email. Um they can deal with non-text uh non-text modalities uh such as maybe they will call uh image generation tool to generate a um meme for your specific task. So otherwise, you are going to rely on the model themselves to do image generation, but now you can actually delegate it to external image generation tool.

## 6. Tool use across domains and APIs

**[00:26:26]** Um so the last uh column here is actually Samsung I think uh open to use to a wider range of domains. Not only this kind of very ready-to-use tools such as calculator or like get the weather API. We also have models that we have trained in the past. We may have really good a machine translation systems. Maybe there's a dictionary that is someone maintains and it's just awesome to explain the meaning of a word in your favorite language.

**[00:26:55]** And then a lot of those external tools or systems models that we have built, they can also be used as a tool here. So the definition of tool is actually very broad. Okay. So again, let's look at the one last example here before I go deep into tool use. So our familiar multiplication example here. What is 17,423*3892? I do not know the answer, but models also do not.

**[00:27:29]** However, they can actually write it down in this format. So the one that I highlighted here in yellow is actually a specific tool call here. So you can see that it's not like some other format. It's actually in text. It uses like a specific indicator to let the models know that here you need to call a calculator here to calculate this kind of digits multiplication.

**[00:28:00]** And the same on the right. So you can see that how is the weather today? It's actually pretty hot. And then the model is going to call check weather and then look at the some external dashboard or database and then tells us that oh, it's sunny today. So this is how they do the tool call and then internally it's all this kind of like arguments or string here.

**[00:28:25]** Okay. So before we talk about how to really enable models to learn how to use tools. Any questions so far? >> So maybe a decade ago we had all these interface definition languages and all the distributed object stuff, all about type checking in order to make sure that we could get an interface call right. And it seems like all your examples were strings. So now we've blown away type checking and now we're to semantic questions.

**[00:28:55]** So how do you deal with versioning of the semantics? Is that all just both sides have to make it right? It doesn't seem like it's caller makes right. It doesn't seem like it's callee makes right. How do you deal with that? >> Yeah, great question. So we'll briefly hint about that when we come to the standard interface as well. The short answer is that models suffer from that.

**[00:29:20]** So you can imagine because you rely on AI to generate string with that is specified input arguments, functions, things like that. It's very likely since they can already hallucinate the citations. They can also hallucinate the data string, which means that if you're going to do external type check, things like that, they fail. So this is actually a bigger failure of tool use, which we are going to cover later.

**[00:29:45]** Yeah. >> Um so when it calls functions, would it also be possible that it sells like Python code and then creates like this children code? >> Yeah. So good question. In case I didn't hear you clearly, I think you are asking whether the models actually can come up with tools themselves on the fly. The answer is yes. So in addition to a lot of the widely used tools that I'm going to share, you can also imagine if the model is intelligent enough, they realize that in order to do this task, it will be much easier if I generate an interface so that I can just do everything on the interface.

**[00:30:22]** Then that's actually a generated tool on the fly. This is actually very possible and there has been research showing that. But again, since it's going to be a new tool, right? You suffer from all the issues that I talk about it such as hallucinations or maybe this two is actually not the generated by the model but the model memorize someone else two and then as a result it give it a here to you.

**[00:30:49]** Okay, we are going to continue. In the next 15 minutes we are going to learn a little bit of math. So I want to give a warning first. So the question that I want to share here is so far I tell you why we need a tools and then what a tool is. So if you think about it from a model perspective how does the model know when to use tool?

**[00:31:10]** How does the model know what kind of tool to use? It feels like a lot of decisions we need to make. And I think many of us have learned the machine learning. If you figure out that there is a question that we need to like decide whether to do it, which which tool to use. This is actually a very classic kind of machine learning question.

**[00:31:32]** So what I'm going to show next is let's teach models to use tools. So the title here is literally what I have been saying that is large language large language models they can teach themselves to use tools.

## 7. Toolformer: learning when to call APIs

**[00:31:49]** So let's be a little bit of slow here. The system I'm going to share with you is called a tool former earlier from meta. It basically trains large language model to decide which API tool to use, when to use them, what arguments I'm going to generate to pass and how to better incorporate those results. So we have four stage here. On the right this is actually what a tool call look like in earlier days.

**[00:32:21]** So I'll just use the a shorter example here. So out of the 14,000 participants 500 sorry 400 or passed the test. So here in order for the model to know that the next token is 29%. They actually need to do some calculation. So, what's happening in a hypothetical stream is that we now insert this this like two arguments stream here so that the model knows that here I need to do a calculation of 400 divided by 1,400 here, which is 29, and then they use the 29 as the next token.

**[00:33:06]** And similarly here, if you look at the first one, the New England Journal of Medicine is a registered trademark of So, at this stage, it feels like a good timing for models to use a QA system. The QA system is going to ask, "Who is the publisher?" And then you get a like Massachusetts Medical Society. And then the model generates the MMS here. So, like now let's figure out when should I ask this question?

**[00:33:35]** Why is it here, not here? And then, why is the QA not a translation? So, those are the questions we need a models to learn. Okay, so before I talk about what's going to happen, I'll share you that in two formers, uh the first system that they kind of learn how to use tools, or maybe the first of many systems, um actually only work with five tools.

**[00:34:01]** Today, our agents can actually use thousands of tools. But this is actually a earlier idea. So, uh there was only five systems we provide. A QA system, a cal-calcu-calculator here, a search engine, a translation system, a calendar. And this is all what we have. Okay, only five tools. So, now think about a method. So, what would it be a good training? I already showed you some of the examples earlier, such as this like very slightly different uh format that uh very different than natural language, but it's also certain temp-type of thing that's related to natural language.

**[00:34:43]** So, what if we can actually create a data set? The data set is going to be that a kind of um string that I showed you. So, every real sentence will have some kind of augmented format with API calls. And then, what if we can actually train a model on top of that? Then, at inference stage, my model knows when to generate the such uh tokens, when to uh how to parse the results.

**[00:35:11]** So, we literally turn that into a learning problem here. On my screen, you probably saw that I showed you this like this is a very earlier model called the GPT-J here. Um so, we are going to kind of fine-tune a small model. Now, I'm going to show you how we actually decide how to really train this kind of system. So, take a many step back.

**[00:35:34]** What I want to have is I want to have a regular text string. And I want to insert a few two calls in this string that are making it look like the format I shared earlier. And then, I'm going to train a model on top of that. In the inference stage, whenever they saw this kind of prefix, they are going to generate a two call at a certain position.

**[00:35:57]** So, this is this is literally a learning problem. So, as I mentioned, there are many steps. So, let's now kind of like go a little bit of deeper here. First is a sentence has so many words. Like this sentence, Pittsburgh is known as the Steel City here. So, if you need to insert a API call, or if you know where to insert the API call, where is actually a design choice.

**[00:36:26]** So, we are going to call this magic position I here. So, for any kind of input, uh we first need to select that position I, um where if we insert a API call there, that it makes a lot of sense. So, assume we know this. This is actually how we pick where to insert that API call. And where is actually determined by this probability here that is PI equals everything so far and then the probability of I insert an API here.

**[00:36:56]** So we basically want to find those positions that can give us the highest probability of inserting an API call.

## 8. Toolformer data generation and filtering

**[00:37:06]** So this is the first step. Once I decide that okay, this is the position I want to insert the API call, what should I do next? I'm going to just like sample different API call I can use here because once I know the position is three, I could have used a QA system. I could have used a math. I could have used a search engine.

**[00:37:26]** I can use many many choices here. So which call is going to be great? So here we will have several candidates of API call and then we literally are going to execute those API calls. On the figure here you can see that while I know that I need a QA call here, I got the answer that it's called the Steel City and then I execute that and get the answer.

**[00:37:51]** So all the execution actually happened externally. So that's the execution part. But now like imagine I tried to find different APIs and they all give me some kind of execution outcome. Which one should I use as my ground truth here? So this is what we call a filtering process. The process is also very kind of straightforward. So we are going to make this as a learning problem as I mentioned.

**[00:38:20]** First I'm going to share you the loss function here. This is a very classic cross entropy loss on the tokens from position I and onwards. So basically J starts from I so everything that I'm going to generate from the current token till the end. One minor thing different from the classic cross entropy is that we also add this W um like weight here. Uh this basically decays with distance.

**[00:38:50]** So tokens right after the call actually count a more, but tokens like really for further away actually does not count a lot. So then what are this model does to kind of filter this is literally a comparison. Okay. So we have LI plus. This is that we are going to give not only the current prefix, but also the tool call and the execution output. So this is a complete package.

**[00:39:18]** This is our LI plus. LI minus is like two baselines. What if I just do not do API call? What's the loss function? What if I did API call, but I do not have output? What's the What's the loss function? And I take whichever is the better and then compare it with my like finished tool call loss. If this is bigger than a threshold, then I'm going to keep this specific API call.

**[00:39:47]** So this is actually what's happening here. Um let's look at a one example. Um so the loss function that I mentioned to you that weighted decay cross entropy. So let's see we use it to calculate my example of Pittsburgh is known by uh what? And then the prefix is Pittsburgh is known by. And then um let's see we got a Steel City from this kind of like QA API call.

**[00:40:17]** So the condition is that I'm not going to do any API call. I will just have this prefix and then you get your loss 2.5 here. If I get in the QA call, but I didn't give them the answer. This is what I like one of the stronger baseline there. You can see that my loss is only 2.1. If I executed this QA API call and also give them the answer.

**[00:40:42]** And then this give me a loss of 0.8. Loss in general is lower the better. So, here if I look at the usefulness of this API call for the current situation, it's actually 1.3. It seems pretty good. So, I'm going to keep QA call as a choice here. Of course, you can do this for many other API calls and select whichever give you the smallest loss.

**[00:41:12]** >> My question is you're being very clear with why So, it's not just a textual comparison. You are actually executing the call, getting the response. So, if it was caching the answer to these questions uh cuz you don't have any control over what the server's doing. Um I guess my question is how robust will this be uh cuz you could easily just get cached answers.

**[00:41:38]** >> Yes. So, um a few things. First, you are right that here everything need to be executed by a external system, right? And then when they execute that, you fetch back the results and then you see how good is this fetched back result. This is what's happening here. And it's totally plausible that I called this QA server, but the QA server was down. So, I get a nothing back.

**[00:42:02]** So, you just use whatever has been produced here. Or uh you you you you give it, but then because your format is wrong or whatever, you didn't get anything. You get a error or the number is wrong. And then that's also the cost that you would have to pay here.

## 9. Limits of learned tool use

**[00:42:17]** So, this is why this learning-based approach may not be the best and then we'll see the evolution of how things go. Okay. I hope that part is clear like in terms of how they determine uh where to insert API call and then how to determine which API call to use. And overall like if you just look at a more examples, um so uh I give you the usefulness score that is the loss comparison.

**[00:42:44]** So, you can see that the first the one um the WIO be open on Friday, uh March 10th. So actually they can figure out this with a right API call. And then the useful this score of this one versus the last one is not very useful. So you can see the score is pretty low. So this is actually how you are going to determine whether a particular API call is useful in a position or not.

**[00:43:12]** So two formers actually work pretty well when it was first introduced. So on my screen you see five different type of task, fact checking, question answering, math, temporal, multilingual. Uh you can see that models are doing extremely well, especially like two former is probably like many times smaller than GPT-3. Um you can see that uh two former is actually trained on GPT-J here. So it's much smaller than uh GPT-3.

**[00:43:41]** Uh you can see that at least the two former results on math uh is just like so much better on temporal information, even on factor uh completion, on multilinguality. So it's just like a much better if the model actually know how to use tools. And they can actually outperform a very big model. >> So I'd say this this actually like how model agents system actually work.

**[00:44:05]** That basically inside of an output token stream the model decides to switch to a tool or is it more like like after one agent turn the agent decides okay I want to use these tools and then another agent turn it does the output. Like uh do you understand my question? >> Yes. So here the fashion uh again I'm going to show you a evolution of how the agent uh tool use evolve.

**[00:44:27]** At what I'm covering right now is actually like uh when you generate each token, one of the token may trigger the tool use and then you put it that as part of your generation. So this is the current fashion. Later when we go to the very agentic systems today it's more like agents actually decided that okay I need to use a tool for this particular question.

**[00:44:48]** And then they uh retrieve one tool and maybe it didn't work. And then they go to another tool, etc. So you get a trace of how agent use tools. Okay, let's continue. Since this is a very classic work and the people are already eager to ask modern questions. Um so even for a model like a GPT-2 size with and without two formers, the change is actually a lot.

**[00:45:16]** So the blue curve is actually when we have two former and then the right is without a two former. And the dash line here to GPT-3. So you can see that this is actually a very important design. Um going back to some of the earlier question that is oh, this is a fashion where the model is generating next token and then suddenly we let them to do this kind of tool use.

**[00:45:41]** And apparently since this has a lot of connection to words, tokens, there was a lot of work talking about what if we just view tools as words. And then there's this study called a token GPT. So you basically view each tool as a token. And then you can actually learn a embedding for it. So whenever in the generation process, a token, not token, a token is triggered, large language model will complement the arguments and then for the tool to execute.

**[00:46:13]** So now we actually really use it in token-based fashion. So I'll give you a quick example. We'll be very fast here. So imagine you are solving a kind of like a math problem here and then at this point, the model needs to generate the answer for this math question. And then they decided that I need to use GCD function here. And then they they trigger that.

**[00:46:38]** They use the embedding like that embedding get triggered and then they do this kind of calculation. So as a result, you can see that there is this reasoning mode. There is this tool mode. There is this kind of plugging back mode. We have talked about like word embeddings briefly. Um so, word embedding, the key idea is that okay, uh how can I get a dense representation for each word?

**[00:47:04]** So, here we also want to just view token like token as a regular token. Um this is a process of how it got triggered. First, you predict a token here. And then once the model see that I need to use the tool, they stop the generation and they're going to switch to uh something else. Um they look at the available tools and to decide which tool I want to use.

**[00:47:29]** What is the arguments, the parameter I need to give to my tool?

## 10. Gorilla and retrieval-aware API use

**[00:47:33]** And then they will give this tool to a external model like um in-context learning or others. And then they get the results, execute that, and then bring the results back. And then it goes back to the original generation. So, you can view this as whenever they they realize they need to do a tool call, they pause, they do the tool calculation. Once they get the results, then they continue.

**[00:47:56]** So, this is the process of Tool Ken GPT. Um very briefly, um they do a lot of synthetic data to kind of uh construct these training coppers and then they can actually train uh the specific uh token embeddings. Um this kind of Tool Ken GPT also works well. Uh one thing I do want you to notice is that um you see here I have one hop versus multi-hop here.

**[00:48:30]** Multi-hop means that the agent actually to use a sequence of tools. It's not like enough if they only use one. And then if you look at the numbers like one hop is 0.7, 0.5, it's pretty high. But then if it's multi-hops, this is literally like 0.03, 0.09, it's pretty bad. So, this is actually a big challenge earlier for tool use. That is, if the agent needs to use a sequence of tools, this is actually much harder.

**[00:49:01]** Okay, I'll stop here. You all just finished the most math heavy part of this class. Any questions? Okay. Yes. >> Why are multi-cops multi-cops like really bad? Like is it is it on the two-sided problem or is it the positional embedding problem? >> Yeah, I think there are many reasons of why multi-cop is more challenging. First is that if you just view this as like each step is a degree of freedom.

**[00:49:35]** Many steps, you just have so many choices there, right? Like the combination of possible sequences is just huge. This is the one. Second is that I think in a lot of the like what I was talking about how they train the model, they do have some kind of ground truth data. If you look at a ground truth data, a lot of them is actually just like a single tool cop.

**[00:49:52]** The reality is that as AI gets better and better, we expect them to do a lot. And that kind of sequence of tool use is just not a very well like represented in the natural world. So that's another thing. But I think the major reason is just like the search space is huge. Yes. >> I wonder every day there are new new tools out there being created.

**[00:50:18]** How does How does it even know what are the new tools out there? It's not looking at the training and which ones can >> Okay, great question. We will talk about that in 10 minutes. Okay. Um so I will continue. So what I shared here is really just like how tool cop get introduced to us like 2 years ago. And then a lot of things have changed.

**[00:50:38]** First is that you probably noticed that in the uh two former, they only use five tools. But we actually have a lot of tools. How can we actually scale this to many many tools here? Um the first work that I want to share with you is actually called a tool LM. They actually enable AI to use over 16,000 APIs. Uh the way how they do it is actually very um straightforward.

**[00:51:05]** You can also view this as a modern fashion of self self-supervised or like uh like a synthetic data construction. So, what it does is that it first just crawl a lot of APIs because those are available online. And then they come to ChatGPT. They ask ChatGPT like, "Okay, uh here is a tool use. Pretend that you are a user asking for something that would trigger this tool call.

**[00:51:33]** Give me the input and output." So, they actually work with AI with our arms to generate this kind of synthetic data. Okay, once they generated this kind of input request and then which kind of tools to potentially use, they can then ask ChatGPT again like, "Okay, now pretend that you have this question and you may want to use this kind of tools. Just try to solve it." Then the ChatGPT is going to like use this tool solve it and if it didn't uh like succeed, uh try different tool etc. So, there is actually a tree series of how AI solve this kind of complicated user query.

**[00:52:14]** Okay, so that's actually the data data set that called a tool bench. This is literally a self or machine constructed uh data sets where we use AI to simulate user queries. We use AI to solve how to do it. Okay, now you have a ChatGPT h solution trees of how to do tool use. Well, then we can do the simulation. We take a llama, which is a earlier model from uh Meta, and then we'll just do SFT on this like ChatGPT reasoning trees.

**[00:52:46]** We can then have a pretty capable tool llama that uh knows how to do uh tool call.

## 11. Scaling tool selection with retrieval

**[00:52:56]** Okay, so this is a key idea of two LLMs. And then at inference stage, what the model does is that um they get a instruction from the user, Um they look for different APIs, then they give it a tool the tool llama and the tool llama will produce the final answer. So, this is actually how it works. This is a constructed data set to give them over 16,000 APIs.

**[00:53:24]** Yeah. Okay, so this kind of like distillation. So, first I want to make a claim that this is not the classic like Jeff Hinton H knowledge distillation. This is a new wave of distillation where we have a very capable model and we know if we know their reasoning traces or if we know how they solve the problems, we can actually do SFT to enable a much smaller model to have similar capabilities here.

**[00:54:33]** If you pay attention to news, you actually see a lot of discussions about distillation these days between different the frontier model providers. Going back here, so I know this may seem like, oh wow, this is even like is this even possible? Like the data seems not even not a very high quality or reliable or whatever. The reality is that you can actually do this kind of synthetic data generation where you you pretend a user is going to ask some question that it involve this set of tools.

**[00:55:06]** So, you then ChatGPT can help you write a search a question because this is a very clear task. Not the tool ask them for their reasoning choices, but ask them to do a specific task, right? Once they did that, and then you frame it as, "Okay, now this is a question. You may could use this set of tools. How would you solve it?" Again, the how is actually a process.

**[00:55:29]** They are going to describe like, "Okay, I'm going to do this and do that." Uh still we are not attaching the internal reasoning choices. So, slightly different here. Um and then once you have this kind of synthetic data, your training set, you can train a much smaller model on top of that. >> Exactly. >> Yeah. So, you basically use them to do very specific user instruct task.

**[00:55:59]** And then maybe we need a multiple steps to construct a training set. Okay, I'm going to continue. Um so, this is about the two arms. And then um one thing actually occurred in this process. So, this is again even at the GPT-4 like more recent at Cloud stage. Um if you want the model to help you with speech-to-text, they need to call certain type of models to do this, right?

**[00:56:25]** And then on the left side you can see that uh here a particular model they call it from TorchHub is actually ASR and the source equals local. Those two are actually wrong. Like, it does not exist. So, the model actually hallucinate certain type of parameters in the process. In the middle, um Cloud was also trying to do the same task. And then they said that, "Okay, you are going to use translation here." The user wanted speech-to-text.

**[00:56:53]** So, it actually calls a translation model here, uh which is a wrong library. So, the model actually used a wrong API here. Uh especially when they are so similar to each other, uh this is where issues may occur. And then um what do you really want is actually speech to text, going to torch hub and load this particular transcribable model here. So, now like how could we really teach models to use a lot of those tools and especially have a way to quantify hallucination in the process.

**[00:57:24]** So far, we haven't talked anything about how to quantify hallucination in two years. It's only like correct or incorrect, but is there a way for us to even do this? So, the Gorilla is actually a system from Berkeley where they are trying to connect LLMs with a lot of APIs. By a lot, I mean 1.6 thousand here, which is actually 10 times smaller than 2 LLM.

**[00:57:48]** Um so, what they do is very similar to the construction I just mentioned. You are going to scan a lot of the APIs. So, here they actually focus on a lot of the modern AI tool use, hugging face, the model hub, PyTorch hub, the TensorFlow hub, and then they get a lot of API calls in JSON format.

## 12. Synthetic instruction data for tool calling

**[00:58:14]** And then they use GPT-4 to generate a synthetic instruction data. So, here's a query, here's what kind of tool you should use, etc. Um on top of this synthetic data, just like how I mentioned with 2 LLMs, they are going to train a model. But the the training here may not always be trivial because if you only train the model with correct docs in the prompt, then the model only learns to copy whatever it's given and a wrong doc actually will lead to the wrong call.

**[00:58:49]** So, the way how they deal with it is to do this kind of retrieval-aware training where they introduce both correct and incorrect retrieval during the instruction fine-tuning process, with the goal that this kind of setup will teach the model to first to recognize what is correct, what is incorrect retrieval, and then do a lot of the generation on top of that. So, at inference stage, like here, let's say you can do a zero-shot inference.

**[00:59:15]** If the user says that I want to see some cats dancing. Um the model is going to look at all the available API database and decided that, "Okay, I can actually call stable diffusion pipeline here." And then you call stable diffusion by giving them this query. And then you get a specific result. And then Gorilla actually return that. And then from a user side, what do you see is only this execution results.

**[00:59:43]** Everything that I just described are just like in the middle. Today, that in the middle just means that a lot of token, a lot of like cost produced. Um so, how would you evaluate an API call? If you are going to do string matching, it's going to be very strict, very hard because those two call, like here, it's actually very detailed, like 1.1 version is very different than 10.1, etc. Um so, what this work produced is that we can actually pass the generated call into a syntax tree.

**[01:00:23]** For many of us, when we learn programming earlier days or like computer computer graph, you can actually turn many of them into a graph representation here. So, on the left, this is actually a syntax tree of what do we have here for this particular API call. And then we are going to check whether this is a subtree of the tree that we are going to build from a real API database.

**[01:00:49]** So, if it match, then at least it means that this is a valid valid API call. Um so, you will also get us some other numbers. First, if the tree does the subtree does not match, then you know that the model probably hallucinated an API that it does not exist in my database, right? So, it gives you a very intuitive idea. Or Um, maybe it a but it give you a wrong node or something like that, then that's a error.

**[01:01:19]** You know that this is a error, not a hallucination. Um, to show you the results, uh, first, uh, definitely they are better, uh, than a lot of the baselines they compare. What I want you to see is actually this figure. So, the zero shot here, you can see that if we quantify hallucination of API call, uh, versus accuracy on a like a parental analysis figure here, uh, Gorilla, because of this like AST-based uh, uh, like setup, they're actually having a much lower, um, hallucination and a much higher accuracy compared to many of the other models.

**[01:01:57]** So, this is actually one way to teach models to use certain type of tools. Okay, so now I I actually shared a lot. Those are actually four classic learning frameworks to think about how to get let the models use tools. And then, again, like take a many steps back. Um, this is again like a a learning approach, which means that we want models to know what a kind of API to use, where to use, what type of things to use, and they need to know how to fetch back the results.

**[01:02:28]** So, this is actually a very different thinking. Um, but the issue here is that if, let's say, as some of the question asked earlier, like today, different API and the tools come out every day. Uh, whenever someone introduce a new API, if you train the model before, now you need to retrain your model. This is actually very costly. Or, uh, you need to retrain your word embedding, which is not going to be very flexible as well.

**[01:02:55]** So, um, what if what if instead of training the model, we are going to change how those tools are described, so that any model can actually use them at runtime? That is, I'm not going to, uh, get my model to know what a kind of things to use as a intrinsic capability. I'm going to make sure those tools are specified in some kind of like universal format so that as long as I can have a conversation with the tool, I know what kind of tool to use, what the functions they have, etc. So, this is what I I'm going to share next.

## 13. Standard interfaces and JSON schema

**[01:03:33]** That is it's actually a not a from a learning perspective, but more from a industry or like a easy-to-use perspective. This is what we call standard interface. Um so, just to kind of recap what I have said or like why we need a standard interface. Um what I have covered so far is um we are changing the model to fit the tools. And then basically every new API means that we need to do another training.

**[01:04:05]** But now what I want to share is that in practice, what it works better is that we are going to change how the tools are described so that any model know how to use that. So, this is going to be a mindset shift. Also means that no more math for the next 15 minutes. Okay, so I'm going to share you three generations that we have.

**[01:04:28]** Um so, this is also where a lot of debates about tool use happen. Like there was also even a lot of debate on whether we should redesign the internet so that um the internet is going to be agent-friendly because a lot of the APIs we have were human-facing. Okay, so the very last thing I said is that this is actually a human-facing uh tool called the REST API.

**[01:04:50]** Um a lot of details that you can um learn about that. I will have examples next page. But this is literally um you uh give like the model or like something uh uh string and then they are going to read it or ask you that. And then um this is this this is what's happening. And then you can see that the process is also very human-readable.

**[01:05:13]** So, it's like get and then weather CT equals SF here. So, function call is slightly different. It's designed for developers or like designed for the model. So, each tool is going to get a JSON format and then the model every time just emits the name and arguments. And you can also have a harness around it to validate whether the call is is specified correctly. Um and here again, if the tool change, the function call needs to change as well.

**[01:05:50]** Okay. So, that's probably also not a very like very easy to use. So, what if we just have a lot of agents now and they all want to use different type of tools. So, this is actually from an ecosystem facing perspective of MSCP. Uh model context protocol is designed for the ecosystem. We will have a server that expose its tools. I'll show you the tool list discovery.

**[01:06:17]** Then others or any client can actually discover that at the run time with like tool list or or invoke them with like tool use to call. And then the server is only need to be written once and then reused across many different host. So, I guess like plain language summary here is that rest, those are more like English docs like written for humans. Function calls are written in a JSON schema so that the models can read.

**[01:06:44]** And MSCP, they are written in a protocol format that every model, every application can reuse. So, let's just look at some examples to make it a very clear. So, this is a very classic REST API. A lot of them is actually over like HTTP request. So, here if I want to know the weather at a Stanford today, you just use a get and then give them this kind of URL query.

**[01:07:12]** And then you get a code 200 means that success. And then it give you the specific temperature. This is actually what it will look like. Um, there are four different actions or even more. Um, I think this is the whole vocabulary like get, um, post, put, delete. So, those are very limited actions you can do. So, the limitation for a lot of the rest APIs that the model must know the URL parameter names and response shape.

**[01:07:43]** So, you need to get all of those information there. Um, the second generation as I was talking about is like a function call. That is, what if we actually could get those tools in this kind of very structured JSON schema? This is actually a concept I think OpenAI introduced in around 2023 in the summer and then after that, uh, many companies follow this tradition. So, the key idea here is that we give tools to the model as some kind of JSON schema since like JSON is just much easier to work with.

**[01:08:20]** Um, and then the model is going to answer with a tool name and type type the arguments uh, instead of some kind of free text here. And then the code is going to run the call and then return the results. So, here for the same query, uh, instead of a URL, we actually give them a schema and then the model is going to give us some kind of output also in JSON format.

**[01:08:40]** This is just like a much easier.

## 14. JSON schema prompting and tool selection

**[01:08:44]** Very earlier days actually this kind of JSON schema is a great way to do prompt uh, engineering because if you just ask the question, it's really hard to get it correct. But if you let them to return the output in a JSON format, uh, you get a a little bit more luck with it. Um, so again, the limitation here is that, since this is a tool call, there is a tool schema etc. Um, if I have a new tool, then the API or this kind of JSON schema needs to be rewritten, which is not a very uh, scalable.

**[01:09:18]** Uh, this is why like the third generation we are talking about MCP. Um, so it's one protocol between any AI applications and any tools or data source. So on the left you can see that we can have chat, cloud desktop, IDE, cloud code, or other AI applications here. And then MCP sits in the middle and then on the right those are different data sources. This could have be data on the file systems or even your Slack or developer tools such as Git here.

**[01:09:51]** And then this is just like a very interesting setup because with function call or function calling we need to do this kind of JSON schemas. Here it seems that we just need to figure out how to do this standardized protocol. Um so if we go a little bit deeper here and there are a few terms that you will encounter. So MCP host is the is the app that you tap into such as like cloud desktop.

**[01:10:19]** And then a server is like a tool provider. Um so your local files, your database, remote service. And then client is actually the connection object the host actually creates for each server. So you will have one per server. It would does the handshaking, um deal with the tool list protocols, return results, etc. So you can see that here we actually have four clients here. Means that there are four open connections we have, not four users.

**[01:10:52]** It's like four connections. Uh you also see that like server A serves file system, server B uh deal with database, and uh both client three and the client four actually link to this specific server C here. So the host never learns anything about a specific file or database format. It only need to know how to speak MCP language and then they talk to it with this kind of MCP protocol.

**[01:11:25]** So you can view it as like a one layer abstraction. So, uh let's see uh you just established a connection between the server and the client. And then, how do I know which tools to use? In the past, we need to get you to train a model to figure out which one gave the lowest the loss. Here, you are just going to ask, "What are the tools do you have?" And this is like tools/list.

**[01:11:50]** The server is going to return you a list. And then, each tool will have a name, description, a JSON input schema. And then, your job is to decide, "Okay, based on the description, is this the tool I want to use or not?" There is another like tool execution that we keep talking about. And this is like the tool/call in MCP. Basically, it tells the model that, "Now I know which tool to use.

**[01:12:16]** Run this tool with those arguments." You need to first pick a tool using the name. And the arguments basically just like fulfill all the input schema. And then, you get a certain kind of results. So, this is actually the process. One matter of thing, if you are just reading this or hearing this for the first time, you probably notice that, "Wow, this format is like insane.

**[01:12:40]** Like, am I going to write this kind of like code in my in my code?" The answer is no. We are not going to write it. As I was talking about, like MCP being a protocol, we want the models to actually generate those kind of detailed like schema stuff like that. We are only in charge of some kind of a high-level specification. So, let's let's look at a real example.

**[01:13:09]** So, let's see our course actually has a like learning management system. And there's a API. You can have like assignments submissions or deal with grade. So, in the MCP fashion, like there is this like a package called a fast MCP. So, you can basically just tell them like "Uh this is the specific API I want to uh visit. And then what is the specific like specification I want to give?" And then uh you establish this.

**[01:13:40]** Then the model is going to let's see if some some of your agent want to access our uh course uh LMS LMS, and then they are going to see like what are tools do you support? And then our course uh will tell you like we support to give you the list of assignments, get the submissions, or even post the grade.

## 15. Function calling, MCP and permissions

**[01:14:02]** Okay. This seems fine, right? But then think about any of you can build the agents to access our course website. And then post the grade is probably not a something that everyone will have access to. So, in addition to also enable the connection, we could also control who has access to what kind of tools. So, very uh simple again, let's uh using this as an example.

**[01:14:26]** Uh you can see that the course MCP server actually sits between your agent and then our kind of like rest API here. And then there is going to be an inbound kind of check whether you have access for a specific thing. But again, there is also outbound here. Uh one interesting thing is that agent never sees my like MS token here. And likewise, like API you never see the agent token.

**[01:14:54]** So, everything is like kind of separate. So, you are only allowed to use whatever tools you are allowed to do. Anything beyond that, we will gate it with like access or off here. So, this is actually uh what we have in terms of standard interface. Uh it may look like a lot of content, but it's really just like a protocol change. And uh people have been using them uh very often these days.

**[01:15:20]** And so, it's a very practical thing that you can play around. So, in the next 3 minutes, I'm going to quickly mention uh a few tool use data sets uh just as a information for you to know where to look at. Uh this is actually the live leaderboard from Berkeley called the Berkeley function call leaderboard. So, if you care about the function call, this is actually a great resource to check out.

**[01:15:45]** They benchmark different models in terms of the data set. Um so, the evaluation here, we already briefly talked about that. So, you can do this abstract syntax tree matching to quantify hallucination. You can also look at the execution to see whether you get it right or or wrong. Uh you can also do like a lot of like state-based evaluation for multi-step or multi-turn function call here.

**[01:16:10]** Their data set is created by looking at a lot of real-world use case established from different taxonomies. Um they also try to insert some situations where um you can also check for a specific query if the answer is no, there's no not available tool, or no, I cannot deal with this, model knows how to uh fact like factor it back. Not only just to give you a like fixed the query or API.

**[01:16:39]** Um if you are interested in checking out the data set, I think like this is literally what a function call look like. Um multiplication, parallel function, or even like a relevance detection here. So, a wide range of function call situations. I already talked about the tool bench uh where they use this kind of synthetic data construction to come up with how ChatGPT solve a particular user query, and then you can use it to quantify whether your systems can use tools correctly or not.

**[01:17:13]** Um tool bench is actually another uh widely used approach or data set. It basically introduced the role of customer. So, now you have a agent, and then the customer is interacting with the agent. Um the customer may want to cancel their flight or may want to change their flight, and then the agent needs to know which correct uh tool call to use to make the action happen.

**[01:17:33]** So, it's actually this kind of tool agent and user interaction data set. Uh last thing that I want to mention here is if you think about evaluation. For a lot of retrieval we talked about the last class. We use pass at a K that is if you tried it a K times, if you succeed once, then that's good. However, when it comes to this kind of multi-turn interactions, we actually want reliability and the consistency.

**[01:18:05]** The user is not going to try your systems eight times and then as long as one time work, they are happy. As long as the user tried it, it didn't work, user is going to be very angry, right? So, this is why we need a new metric called a pass hat at K here. It literally means that if I tried it at K times out of N, I want all my K times to succeed.

**[01:18:25]** So, this is actually a much stronger metric. Um Top Bench the first version include the retail and the line. You can see the numbers here. Um what I can share with you especially in the bottom is that pass hat at K and pass at K has a very different trend. So, this is why we need to be very careful in terms of what the metrics we are going to use.

**[01:18:51]** Top Bench also has evolved a lot. The one that I've mentioned is from 2024. You can see that over the last the two years, now we just have Top Square Bench, Top Knowledge, Top Voice, a lot of those. So, with that, that's all what I want to cover today and thank you. See you next class.

---

[返回课程索引](README.md) · [中文译文](L04-How-AI-Agents-Use-Tools.zh.md) · [精华版](L04-How-AI-Agents-Use-Tools.essence.md)
