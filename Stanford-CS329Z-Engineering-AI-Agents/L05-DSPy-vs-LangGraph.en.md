# L05 · DSPy vs. LangGraph: AI Agent Frameworks Explained

> **课程**：Stanford CS329Z: Engineering AI Agents（2026 秋季）  
> **讲次**：L05 · Lecture 5  
> **主讲**：Michael Ryan  
> **时长**：1:17:14  
> **发布**：2026-11-13  
> **来源**：[YouTube 原视频](https://www.youtube.com/watch?v=q0Q-Hy8TTps)  
> **字幕**：YouTube 自动英文字幕（`en-orig`，最小修订）  
> **篇幅**：英文约 15,688 词 · 中文约 16,485 字  
> **同讲文件**：[英文原文](L05-DSPy-vs-LangGraph.en.md) · [中文译文](L05-DSPy-vs-LangGraph.zh.md) · [精华版](L05-DSPy-vs-LangGraph.essence.md)

---

## 1. Frameworks and orchestration overview

**[00:00:05]** Today's lecture is on frameworks and orchestration. It's a very, very practical lecture, so I'm I'm excited for you all to We're going to get our hands dirty with some programming today. So I'm going to start with a quick poll by a show of hands. Who in the room has has used PyTorch before? You want to raise your hand? Awesome. So almost almost everybody. It's fine if you haven't.

**[00:00:26]** We're not using PyTorch today, but then you'll be familiar with what an abstraction means in a framework. So what I'm showing here on this slide is what it would take to write back propagation by hand if you were going to write it in just Python and NumPy. And you have to do all of this math to to calculate the derivative and then figure out how we're going to get the derivative with respect to each of the weights in the model and apply them in back in in PyTorch.

**[00:00:52]** All you have to do to write back propagation is you write your forward pass where you say what needs to be multiplied together and and produce the outputs and then you just call loss dot backward. This is nice because there was a lot of underlying math that's still going on when we write things in PyTorch and that it's still good to understand, but we don't want to have to do this all by hand every single time.

**[00:01:11]** And so frameworks abstract away some of the underlying system details. And in the rest of the course, our goal is to implement and understand these system details. That's what we're doing in most of the lectures in this course. But our goal for today is to understand these abstractions and the frameworks that make writing code for agents a lot easier. So the learning objectives today are going to be to identify common frameworks used in agent system engineering, relate these abstractions introduced by the frameworks back to the underlying system designs that we've been discussing throughout the course and we'll continue to discuss, and assessing the usefulness of different tools for agent orchestration and reliability.

**[00:01:50]** So hopefully you'll get a taste of what these different tools can do. We're going to start by talking about what does it mean to engineer agents. We're going to talk about frameworks workflows and agent programs, uh, open source agent harnesses. That'll be a kind of brief summary of like what exists in the space. Uh, then we'll talk about different libraries for orchestration, telemetry, um, and observation of agent, uh, workflows.

**[00:02:12]** And then finally, we'll conclude with some best practices and ongoing challenges, uh, in the space. So, one thing I'll leave this up for a second. So, if you want to take a a picture or or type this into your terminal, we're going to have code today. And if you want to like scroll through the code locally, I've I've posted the slides on the website. They should be up.

**[00:02:32]** And then also the, um, you can use this GitHub repository. We have an a Jupiter notebook. Um, if you put your open router key in that we've sent to you all, it should cost less than $1 to run this. Um, so, uh, you can follow along with the code. But, um, that's that's up to you if you want to do that. All right. So, let's get us started with what does it mean to engineer agents?

**[00:02:53]** Um, I would say, uh, there these three pillars of AI systems. Uh, we talked about this a little bit in the first lecture, uh, but there are three things. There's the system itself, so the the language model or the compound AI system or the agent, um, is something that you have to build. You also have your data. This could be like training data, rollouts, demonstrations, human feedback, all of these things that are, uh, passed into your system to make it better or, uh, actually produced by your system in the case of rollouts.

**[00:03:19]** And you also have your evaluation and metric, uh, which you have to define for your system. So, it could be things like pass rate or uh, we have like an exact match if it's like an information extraction task. Uh, the LLM as a judge could be your metric. Um, and so, uh, building an AI system, all that you need is is you can you can throw a system together.

**[00:03:37]** You can, you know, build your agent. And I'll show you today how you can build an agent without any data or any evals. But if you want to, uh, engineer an AI system, then you need all three. And I'm going to talk about how all of these three are built into the frameworks. So, we talk about these throughout the course just to give you a sense of like where we are coming from, where we're headed.

**[00:03:57]** Um, these are all the lectures that we will be covering in this course. And we're still in the system part of the course, but soon enough we'll be talking about data, metrics, uh, and and later emerging topics. So I want this to be clear that when you're engineering AI systems, it's not just about building the system, which is still what we're talking about right now, but you really do have to think about your data and your evaluations.

**[00:04:19]** So, uh, I'm going to talk about, uh, the framework landscape. So, uh, here let me get my animations up. So basically, um, what we're going to look at here is a spectrum of, uh, agency. So on the left we have models. These are small parts of a larger system. Um, then we have, um, workflows or compound AI systems. And so this is like, um, you have multiple model calls strung together to complete a task.

**[00:04:47]** Uh, there could be some sort of looping and and control flow. The main thing is that the control flow lies in the program. So you are writing what, uh, goes into the logic. Uh, so like we need to call the model three times. We need to route to this model for this case, this model for the other case. So you're writing a program, uh, that gets stepped through and the model is just a piece of that program.

**[00:05:06]** And then finally all the way to the right we have agents.

## 2. Control flow in workflows vs. agents

**[00:05:10]** Um, and the here the control flow is in the AI model itself. Uh, and so, uh, here you might specify the task, but it's actually the model that's deciding I need to use this tool to complete this task or I need to, you know, make this function call, uh, and I need to call another model. Uh, so where the control flow lies is kind of what changes on this spectrum.

**[00:05:30]** And we have different frameworks for all of these things. So we have, um, OpenAI API, Anthropic API, LiteLLM. That's ways you can call a model. If you want to build these workflows where you chain together multiple calls of models to achieve some goal, then you could use something like DSPy or LangGraph. Uh, and if you want to build an agent, uh, now these things do blend together because I'll show you how you can build agents with DSPy and LangGraph also.

**[00:05:53]** Uh, but there's specific libraries that are just about building agents. Um, and then we also care about the reliability of these systems. So there's tools like Temporal that make sure that the system can run over long periods of time and stay functional. Um and then there's observability tools. So we want to see uh what is actually happening under the system, under the hood, um when we're running it.

**[00:06:16]** Uh are there errors? What does the trace look like? That's what these LangChain MLflow type tools are for. Um and so in this lecture uh we're going to start by talking about the workflows or compound AI systems. I guess I'm making a somewhat of an assumption that you can figure out how to use the OpenAI API for yourself. But uh we will talk about these workflows and compound systems.

**[00:06:34]** Then we're going to talk about these open source agent harnesses. Uh and finally we're going to conclude by talking about these like reliability uh and observation observability tools. Um so any questions about the roadmap for this lecture? This slide will will come back as I remind you of where we are on this spectrum. But yeah, any questions here? Cool. Then um I think one question I've gotten before uh is like well okay like are you just grabbing a bunch of libraries and like these are like random projects on GitHub and and just showing these to us?

**[00:07:08]** Um I would say uh no and like a quick slide to justify this is like you can see these are very popular repositories, so they have a lot of stars on GitHub. But actually if you look for jobs in agent engineering and just Google it, you'll see like DSPy and LangGraph are like on some job listings they're like required skills or like recommended skills. So these are things that are actually practically used like in the industry if you're going to be an agent engineer.

**[00:07:32]** Um so to recap on what we've talked about so far, uh engineering AI systems requires the three core components, the data, the system, and the evals. Um the spectrum of agency ranges from the models to the workflows to the agents and that's where where does the agency lie? Does it lie in your code or does it lie in the system deciding what code to run?

**[00:07:51]** Um and then there's frameworks for each level of this spectrum um and then there's also frameworks dedicated to the observability and reliability of these systems. Um so now we're going to actually talk about uh some of the frameworks for for workflows and programs. But before I jump into it, uh any questions so far? >> Yes, can you distinguish between the and and the reliability? >> Yeah, yeah, this is a good question.

**[00:08:18]** So the question is what is the difference between observability and reliability? Uh, in practice a lot of these things blend together. So I'm I'm creating a bit of a taxonomy where there isn't necessarily one. Uh, but the way I would draw the distinction is that the observability is meant to be about looking at what is happening and traces and um if there is errors and stuff like that like it's surfacing it to you to go and fix it.

**[00:08:43]** Whereas the reliability tools they do all of those things, but on top of that it's like I need to make sure that if this crashes it comes back online and like it's automatically healing the system and stuff like that to make sure it continues running. So the difference is like is it surfacing it to you or is it automatically handling it and then you look at it later basically.

**[00:08:59]** Yeah, good question. Uh, any other questions? Uh, cool. Then we are going to start here on our framework landscape. Um, so we're going to talk about these workflows and compound AI systems. Uh, and first I'm going to talk about DSPy. Now full disclosure I'm biased because I worked on DSPy for a time a few years ago. Uh, but I think this is like a really really good library.

**[00:09:22]** So you you know I'm coming with a bit of bias, but I think it's really great. So we're going to start by talking about what are the what are the three core ideas that you need to know about in DSPy. So uh the first thing is signatures and don't worry I'm going to show you code for all of this in a second so it's not like you have to internalize this and fully understand it right on this slide.

**[00:09:38]** Um, but the signatures are kind of like what the language model sees. So it's uh strictly defining the inputs and outputs to the language model. Um, then we have modules and these define how the model is going to actually do the inference on these signatures. So uh you can compose signatures and program logic into these callable functions and that that's a module. Uh, and then we have optimizers which will automatically improve the prompts and the weights in your system.

**[00:10:07]** Um, so we're going to do now the live programming demo. So if you have cloned the repo, you can follow along. If not, no worries. We're going to be doing it up here. Okay, I have a notebook here. Um so uh we are going to start I'm just going to run some setup code that just like loads all of the libraries um and it's also going to open up something here that I want to show you all.

## 3. Building a calendar tool

**[00:10:27]** Uh I had Claude build a little calendar application that we're going to uh refer back to today. So this is going to be our external uh like tool uh calling environment. So the tools will be things like adding to the calendar, deleting from the calendar, moving events around and stuff. So this is just to make things a little bit more visually uh interpretable uh instead of just like all text today.

**[00:10:50]** Um but we'll come back to this library or sorry the the calendar here. Um so we're going to start with DSPy um and we within DSPy we're going to start with signatures. So right here this is a signature um and it's very simple. I mean I'll show you a class-based signature in a bit, but this is extremely simple. We're just defining the inputs and outputs.

**[00:11:11]** We're saying the input to the model is going to be a message and the output will be a response. Uh and so this is like you can imagine like a little chat that we've just built here. Uh we specify predict this this is we'll get into it in a moment, but this is a module here um and uh this is telling us how we should process the signature.

**[00:11:29]** But predict is the simplest one, so we're just basically giving the model a prompt that's frame framed around this. And so I'm going to send I have built my chat module, so I pass a message to it and I say hello, how are you? And I ask for the response. So notice that the uh response here matches this, the message here matches this. And if I run this, we should see well there we go.

**[00:11:53]** Hello, I'm doing well. Thanks for asking. So I'm talking to I believe I set this up with a GPT 5.4 Nano or something like that. Um and so now uh the thing that's great about signatures is uh it's useful for structured input and output. So you can imagine before I would have to write a prompt if I want to do like sentiment classification, I'd have to write a prompt that describes um answer in this format and uh make sure you respond in a specific way.

**[00:12:16]** But if I just say I want message and I want to get sentiment, uh I can run this on I'm happy, I'm angry, I'm I'm confused, and we get uh positive, negative, negative. But something's actually bad here. Uh I'll answer your question in a second. I just want to point out what's bad is like look, we've got positive, lowercase, negative, uppercase, negative. Like we didn't actually do a very strict way of defining what we wanted the output to look like.

**[00:12:39]** And I'm going to show you in a second how we can make this more strict. But there was a question. >> in enforcing the signature because >> Yeah. Yeah. >> Very good chance >> That's a good question. So the question uh for anyone who didn't hear is like how do you actually enforce that it follows the signature? Uh so there's something in DSPy that I'm not going to talk about today in depth, but it's called adapters.

**[00:13:04]** Uh adapters are what turn your signature into a prompt that allows it to be processed uh and strictly adhered to. But it follows basically um the adapter is and I I I'll show you what a prompt actually looks like. Um but it enforces either JSON following or like following a certain format. And then DSPy itself does the validation to make sure that it hit the format correctly.

**[00:13:25]** Good question. Is there another question? I saw I maybe saw a hand. >> Yes. >> It's like your is message just sentiment and we just relying on the reducer the LLM is just deciding what it thinks sentiment means. Like that's not a >> In this case yes. So I will show you in just a moment. Oh uh the question was like is the LLM just deciding what sentiment means?

**[00:13:46]** Uh yes, but I'll show you in a second how we can do type enforcement on the outputs. Good question. Uh and in fact that's the next thing. So we can apply types. So um here's a type signature. Um I I feel that the string signatures are starting to get a little messy here. So no we're in a second we're going to switch this to to be something a little more uh class based.

**[00:14:07]** But um here we say the message is a string and the sentiment is a literal which is positive, negative, neutral. And here I'm actually also adding comma here, which says like we want another output and we want the a confidence, which is a float. Um and you could also do things to specify that I want to float between like X and Y, you know, and stuff like that.

**[00:14:27]** Um but now if I run this, uh we get uh these predictions which says sentiment positive with confidence 0.98, sentiment negative 0.9. So you you get this structured output here. Um and now uh to to the question of like how does this actually get enforced? Uh we can look at how the prompt is actually written. So you can see the adapter converted your prompt into something like this, which is your input fields are this, this and this.

**[00:14:52]** All interactions will structured like this. You have message, then the sentiment. This is where you put your sentiment. Uh and then uh you can see respond with the following output fields. And then the response is in this format. And then DSPy parses this back into the the uh format uh the the prediction that you can actually use. Um any any questions about how this works or or what's going on here?

**[00:15:16]** Uh yes. >> prompt this will it catch that and then like force it like repeat until it gets something valid? >> Yeah, the question is like if it LLM does not follow the prompt, will it catch it and repeat and how does it handle that?

## 4. DSPy adapters and typed outputs

**[00:15:31]** Yes. So uh the adapters built into DSPy have fallbacks. So the chat is the first thing it tries. This is considered the chat adapter. Um if that fails, it has a JSON adapter. Uh you can also add custom adapters. Eventually, if it just can't do it, it will like error. But um yeah, it it tries several things to get the output. Uh any other questions?

**[00:15:55]** Cool. Then um all right. Uh so now how about when your signature gets more complicated? Uh maybe let's stop using a string to to define our signature. Uh you can do this. Now this is a signature class and we're saying the email is a dspy.input of type string. Um and so this is going to be about extracting event details from an email. So like let's say you get saying like there's a talk at 5:00 p.m.

**[00:16:21]** Then what this can do is take that email, it will extract what is the event name, what is the date. This is just coming from like this date time package. And you can see like we can do somewhat arbitrary types and and DSP will figure out how to format the model outputs to adhere to these types. So we say the date, we say the time.

**[00:16:40]** Here we can give it a little hint like use a 24-hour clock. So this this also goes into the prompt and gets formatted by DSP. And then we say duration in minutes and how long the event is if if it's in the email. With all of these types, you'll also see I did string or none. And this is like if it's not included, it can also just output none.

**[00:16:58]** So there's like a little bit of a nice complicated type handling here. Yes, question. >> Is the name of the variable the only thing that gives it description as to what to look for? Like what if there were like two dates in the email? >> That's a good question. So the the question is like is the name of the variable all it uses to to know what to look for or like what if there are two dates?

**[00:17:18]** Now the answer to that is like yes, you're you're limited to the signature. So if there was like oh, it would have been really nice to tell the user like this other thing about the email, but it's not in the signature, it can't do that. And the other thing is the only thing it knows that it should put here is like this word date. Like this this is what decides defines what goes here.

**[00:17:37]** Now if you add a description, it gets other descriptions of like what should go into this slot. But otherwise, it's just literally using the word date and and its type. It knows its type too to decide what goes here. So this is like maybe the difference between an agentic thing where it's like making a lot of decisions about what it should tell you about versus like we've told it very strictly this is what we want as inputs and outputs.

**[00:17:59]** It's a good question. Another question? >> Yeah, yeah. The question is like could you have a system prompt that tells you some of these details about how to do this? So yes, and in fact, this is the equivalent of a system prompt in DSP. It's This is a little bit of a weird like a hack, um but we take the doc string from the the function or the class and use that as a system prompt.

**[00:18:29]** So if I was like uh if there are multiple dates, pick the first one. Like I could put that here or something like that. Uh so that's how you can kind of do those things. Yeah. Another question? >> Is it better to be like less descriptive with that string or is it like does that help it? >> Uh good question. The question's like is it better to be less descriptive or should you put a lot of detail into that string?

**[00:18:48]** Uh I think it depends on your task. Another thing I'll show you in a moment is optimizers in DSP and what optimizers do is take this string and optimize it for you. So I think the most important thing is to put every like thing that's key and essential to your task here and then the like little details let the optimizer figure it out. Uh good question.

**[00:19:06]** I think I'm going to move on just in the interest of time, but uh save your questions and and I'll leave a spot to ask questions again in a moment. Um uh oh yeah, so I want to actually run this. Um so you can see here I had We have a meeting scheduled for this Friday, October 9th at 10:00 a.m. And it extracted it. Uh it said the event name is meeting.

**[00:19:21]** Here's the the date. Here's the time and we don't know the duration. Um so that's that how that worked. Uh and then you could see it did the same thing uh where it formatted this into a prompt uh where this is what the prompt looked like and then we got the output from the model for that. Uh cool. Uh I guess maybe if there's if there is one question about signatures, just uh like anything that's confusing, anyone have like a final question about signatures before I move on?

**[00:19:50]** Cool. Okay. Oh yes, last question. >> Um does DSP handle conversions uh in an LLM or like in a these are missing parts? >> Um it it Okay, the question is like is the maybe if I'm understanding correctly, the question is like is the conversion from the uh signature code to the prompt done by an LLM or is it done deterministically? Uh the answer is that it's done deterministically.

**[00:20:12]** Yeah. Uh cool. Okay, so modules. Um so sometimes you might want a different inference strategy than the default predict that I showed you. Um so here uh I have a chain of thought. And so all this does I think it's easiest if I just show you. This is the same signature, the extract event that we just defined, right? And we're going to run this with a chain of thought instead of predict.

**[00:20:35]** And you'll see that it added this reasoning.

## 5. DSPy signatures and predictions

**[00:20:37]** The order here kind of matters actually. So the prediction the first thing it produced was reasoning to say okay the email stated this this this this all of these details and now it's going to put these other fields. So what chain of thought does is it just simply actually adds a reasoning output to make sure that the model reasons through what it's going to output before it says the the rest of the output.

**[00:21:02]** And then I'm going to show you this is this is not to demonstrate anything about modules but I just want to have two signatures for the next part where I can post stuff. So here's another thing. This is a signature I wrote to pick one emoji that best just represents a calendar event. And so we'll say the event name as input and the emoji as output.

**[00:21:19]** So I'm going to say dentist and you can see it decided that a tooth emoji would be like something that relates nicely to that. Yeah we have a quick question. >> Why have that system prompt as like a in a comment rather than like another variable that's like prompt? Like what's the advantage? >> Yeah the question is like why have it as a system prompt instead of another variable?

**[00:21:45]** I think that's a reasonable question. I so my role in the library was about the optimizer so I didn't have a ton of sway over here. I think this is like somewhat, I I, I do think like calling out the system prompt (there's only one system prompt per module) and calling it out as a very easy to read thing for someone scrolling through, maybe, is intuitively nice.

**[00:22:04]** So, like, when you look at the code oh, maybe I'll just finish the thing I was going to say and then can share. But it's like nice that it's one thing it's so when you're looking at the code you can read like this is exactly what this signature is supposed to do. So there's some some properties there but I guess maybe you have a two >> Um, you'll notice that each of the fields are some kind of output.

**[00:22:31]** Imagine the validator would then say, oh, okay, you know, we're going to look at the inputs, look at the outputs, and you know, they can be arbitrary number of them. Suppose you wanted to design a scheme for which system prompt, you know, you would have like that's just great. But then maybe a different user showed up and said, you know what? What we're going to write is a user is going to write a system prompt colon float is equal to dspy.system_prompt.

**[00:22:59]** And suddenly that's a type error. And then to be able to guard against this, then the adapter has to spend all of this work and try to like scan across every one of their fields, check the types, check if it's a string. Okay, did the user use this correctly? Did the user only get one system prompt instead of many? Whereas like this structurally makes it so that a mistake is literally impossible about how to put a system prompt.

**[00:23:17]** And so it like makes more structural sense to the end user. Yeah, that makes sense. It's just an interesting like it blurs the line between executable and non-executable. >> Yeah, yeah. I think it is confusing a little bit that it blurs the line between like you're using documentation as an executable part of code. And I think that's a totally fair point and it is kind of an interesting decision.

**[00:23:36]** Cool. All right. So the next thing is that we can compose modules and include Python logic. So here we have a dspy.module and so I'm calling it update calendar from email. So you can imagine what I'm going to try to accomplish here is we're going to call some Python code to update our calendar based on the email. So I'm going to initialize it with two two modules here, self.extract and self.pick_emoji, which is going to be a chain of thought for extracting the event and a chain of thought for picking the emoji.

**[00:24:04]** So hopefully everyone understands like everything that built up to here so that we can get to this point. We have the signatures, we have the modules, and now we're storing them within this module. And now we're going to define a forward pass, which is it's important that you call it a forward pass. This is kind of similar inspired by PyTorch. And so we're going to say the input is going to be an email And the output will be a DSP.prediction.

**[00:24:32]** And so first thing we're going to do is extract from the email to get these details. And so we call this module here, self.extract with an email. And remember this will return the date, the time, the name. And so what we're going to say is if the event name is none or the details the date is none or we don't have a start time, we'll just say this is like you could you could probably poke holes in my code here, but this is not something about the library.

**[00:24:56]** This is like I've made the decision if I don't have the date, time, and name I can't put it on my calendar. And so we're going to say we're going to return event is none and the status was no event was found in the email. If there was so this is just Python, right? So if there was an event found in the email, now I'm going to pick an emoji for it.

**[00:25:14]** And I will use this tiny calendar API SDK thing that I that I had Claude make for me to say add event which is the title, date, start, duration, minutes, and an emoji. And we'll assume 1 hour if it wasn't specified in the email. And here we'll return this event which is just like some event type returned by tinycal. I guess the it's a dict.

**[00:25:40]** And then we'll say that we added it to the calendar. So let me run this to define the module. And now you can see we create the module and now we can pass remember the input was email.

## 6. Running the email-to-calendar program

**[00:25:53]** So we're just going to pass an email here. We have a meeting scheduled for this Friday at 10:00 a.m. So look quickly at the calendar here. You can see Friday there is no events. But now I will run this. And you could see and the second thing was like an email that doesn't have a an event. So we ran it. The first one said that it added to the calendar with some details about the event.

**[00:26:14]** And the other one says none, no event found in email. And now I look back at my calendar you can see we have a meeting scheduled here. So any questions about this? Awesome. Okay. Now we're going to talk about Optimizers, which is the part of the DSP library that I'm actually most familiar with. This is what I did some research on two or so years ago.

**[00:26:41]** So the question that I want to motivate you in this section is like, okay, I just did this, but I used GPT 5.4 Nano. Is there like maybe small is a weird thing to say to compare against Nano cuz we don't know how big it is and stuff, but maybe let's say like can a can a local or like open weights model do this task too?

**[00:26:59]** And let's say it's like something that would be efficient enough to be able to run on like reasonable hardware. So what we're going to do is I've created 50 synthetic emails that have these that are somewhat realistic that have these gold labels. So I have a folder of all these emails. So if you have the repo locally, you can look at this, but I'll show you an example here which is like okay, we have this like dear professor, my thesis committee meeting is on this is here at this time and and it will last one one hour.

**[00:27:31]** And so the gold label for this is thesis committee meeting. The name doesn't matter. I'll show you in a second what our metric is, but we we ignore the name, but we want to make sure that we get the date, the start time, and the duration correct for every email in our data set here. So if you think back to remember I had the three pillars.

**[00:27:49]** I had the data, the system, and the metric. This is this is the data in this case. So so we have data. We have all these emails that are labeled. And now we're going to turn them into dspy.examples. This is just necessary for like making sure that it's the right input format so that DSP knows how to operate on it. And so we're going to say the inputs are the email field and then the rest we aren't labeling.

**[00:28:12]** So they're going to be our outputs. And so we just do a split this up into a train and test set. So 30 examples in the train set, 20 in the test set. And now I'm going to define a metric. And the metric has to have this particular signature. Okay? So so this is actually important for using DSP metrics. You say what the take gold as input, the prediction as input.

**[00:28:34]** Uh, some of these are like you can optionally use them or not. Like trace would show you like the actual calls to the model. Um, uh, and like these you don't like you could have actually like ended this uh, here cuz those are the default. So you really just need to care about gold and predicted. Um, but I'll I'll leave it just because stuff is cached in this notebook, so I don't want to I don't want to change things right now.

**[00:28:55]** Um, and then we'll say these are the checks. So the first check is going to be that you don't have to write this part is just Python code, okay? So you don't have to write this exactly how I wrote it, but um, we said uh, the date we want to check that the prediction date matches the gold date. We want to check that the start time uh, matches the gold start time and the duration of the event matches.

**[00:29:15]** Uh, so we want to just make this is like an exact match metric. We're trying to make sure that all the details in the email are the same. And so we will just do this all function which is built into Python that returns true if every if all the things are true in it and it's just going to loop over these three criteria and say are these all true and turn it into a float which would just be zero or one.

**[00:29:34]** Um, if it's wrong, um, then we can actually format. So this this is an an optional thing in the DS Pi um, metrics, but you can actually format it into plain text feedback. And so here this is just doing all this formatting to say like what is wrong. Um, you don't have to do that. You just have to return a score, but if you return the feedback, it's going to really help the optimizer and and we'll have a lecture specifically talking about how the optimizers work.

**[00:29:56]** Um, but then you can run this DS Pi dot evaluate uh, on the test set on this event metric. Um, you can just say how many threads and if you want a progress bar. And so I'll run this. Um, and so now we've built our evaluator. Um, but you actually you have to call the evaluator. So that's why nothing happened there. We just initialized the evaluator.

**[00:30:14]** And so what I'm going to do is take GBT 5.4 Nano and show that if you evaluate it on our test set, uh, we get 100% accuracy. So nice. Our our big quote unquote in this analogy big model works great, but let's see if we can get a small model to do the same. Um, so we have uh, Gemma 312B uh, which I chose because it was one of the smaller available models on OpenRider that seemed like it could at least do the task somewhat out of the box but needs some pushing.

**[00:30:46]** And so all we do is we set a extract we make a extract small thing on this extract event. We set the LLM for it and now we score before our optimization.

## 7. Optimizing prompts with labeled examples

**[00:30:55]** So I will run this and you see we got 55%. So 11 out of the 20 emails we got the correct details on. And so again just to show you like instructions before it was just extract event details from the email, which was that doc string. Remember that we specifically typed out we had a little discussion about it the the exact thing in quotes. So this was our instruction and then we had the full prompt here.

**[00:31:21]** So now what we're going to do is optimize with the Jeppa optimizer. I'm not going to tell you guys how this works because in two weeks we'll have a lecture in depth talking about optimizer algorithms, but just know that it's going to roll out a bunch of times reflect and try to update the prompt. So I'll run this. Now if you're following along locally, this is not going to just take 0.6 seconds.

**[00:31:42]** It's going to take a lot longer, but I have everything cached so this can be an efficient lecture. This might take like five minutes. And now it rewrote the prompt and so I run this and you could see our small model now is getting 100% accuracy. So and what changed it's just the instruction. So this is the new instruction that it came up with. So it said you're given a single email, your job is to extract events.

**[00:32:08]** This is like how you should format it. These are the output fields. So like you could have written this all by hand and put all the details into your doc string there, but instead we let the the optimizer figure it out and it wrote a prompt that gets us like a lot better accuracy on our on our on our test set. Or I guess it optimized on the train set but on the test set.

**[00:32:28]** Yes. Sorry, how many tokens does it take? So yeah, this is a good question. Off the top of my head, I don't know how many tokens this run took, but in general it takes uh it actually actually run your thing a couple hundred times. So it probably would take on the order it could take on the order of a million or so tokens. So you do want to make sure or like depends on what you set your budget to.

**[00:32:51]** But yes, you want to be careful about this because this is like a cost for sure. But it's something you run once and then now your system is optimized. So I think there's a tradeoff to it. But good question. Yeah. Um yes, another question. >> That did overfit your evaluation set because I believe it's taking the use of context learning? >> Uh yeah, it can.

**[00:33:12]** Well, actually in this case, it's not doing um like the the prompt that it came up with here did not put any examples in it, but some DSP optimizers will do in context learning. Sorry, to recap the question was uh is this overfit to your to your set? Um train dev test split all still applies just like you're optimizing like you would do if you were training the weights of a model.

**[00:33:31]** Um so this only looked at the train set. So that 100% accuracy is on the test set. Um so this is an important thing to be thoughtful of though is like designing this, making sure you have a train dev test split and all of the same practices that apply to any sort of ML engineering. Good question. Uh yes. >> Can you optimize prompt uh like the prompt is stored like if you run it again, it's going to generate the same thing?

**[00:33:56]** >> Uh it's so the question is how is this stored? Like if you run it again, will it generate the same thing? Um so DSP has a cache which I won't talk about too many details about how it works, but essentially every call to a language model, if you use the exact same input, exact same hyperparameters, it will get the exact same output because it saves it to your disk.

**[00:34:13]** If you did not save that cache, it would not be deterministic and you would get a different prompt. Yeah. Good question. Uh cool. Yes, last question. >> Random words like still breaking jail breaking? >> Uh good question. So the question is like have you seen the prompt just become random words like it's like some sort of jail breaking thing? In the past, yes, I have seen weird things.

**[00:34:36]** So like an example I can remember is one time I was I didn't do this, but somebody else used my the optimizer I wrote to optimize a model to be good at math. And it wasn't random words per say, but it made the model it wrote something like you are a captain on a star fleet. Like it was like it wrote like this really really wacky scenario.

**[00:34:55]** It was like based on Star Trek and it did make the model better at math, but it is weird that that works. This is no longer as much of a problem. Models have gotten better. This was like two years ago. I don't see this as much, but it's it's certainly feasible that you could get a weird prompt out of this. Um well, we do care about like held out test accuracy and stuff.

**[00:35:21]** So I think it's like you you should just be careful that your metric and your data is measuring what you care about. And then a weird prompt that does better on a good evaluation maybe is a good prompt. But if your evaluation is hackable, then you might get a bad prompt that isn't doing what you wanted to do. So I think that's the the part to be careful about.

**[00:35:39]** Good question. I'm going to move on cuz I think I'm spending a lot of time on DSPy because I like it so much, but we do have other libraries we want to talk about. So now just want to show quickly how you build an agent in DSPy. So remember this breakdown of data system evals. There's also the spectrum that I was talking about, model workflow agent.

**[00:35:57]** So I just showed you how to build a workflow, which is where all of the orchestration logic is in your Python code that described this is the inputs and outputs and this is how I'm going to call the model.

## 8. DSPy ReAct and tool-using modules

**[00:36:08]** But what if we wanted the model to actually make decisions about how it calls tools and everything itself? Well, DSPy has a solution for that. You might remember in lecture one D introduced the React architecture for agents. So this is built into DSPy. If you don't remember, it's okay because on Monday I'm going to teach it again in more depth. But React is an agent architecture.

**[00:36:32]** We can It's also built into DSPy as a module. So now we say I want to go from a request to a summary. And the way at least that I interpreted this and it seems like DSPy understood what I meant and the model understood what I meant. Is like I give a request, you do all of the things I put in request and produce a summary at the end.

**[00:36:50]** But you can imagine probably doing a better signature. This is a little hand wavy. Um and then I specify my tools. So this is the tiny call dot tools and these are all the tools that are built into tiny Cal, which is like the the calendar thing. Um and essentially we have like these are just functions. So these are all callable functions. They all have their own signatures, all have their own inputs and outputs.

**[00:37:10]** And essentially this one line is all that it takes to build an agent in DSP. So it's very simple. Um and we can say, okay, I want to schedule a 30-minute coffee with John on October 7th in the afternoon after my lectures and put a put a book emoji on all my lectures too. Uh so I'm going to run this and let's see. It'll take a little bit of time, but not very long cuz it's making a few calls here.

**[00:37:39]** And there we go. So okay, so here's the summary that I wrote. Remember I I wanted a summary. This is the output as I requested it. So it said I added a book emoji to the two lectures and I scheduled coffee with John. So now if I go back to my calendar, you can see we now have a book emoji and coffee with John. So we have we built a little agent here.

**[00:37:58]** Um and then one other quick thing I'll mention before moving on is recursive language models, which I talked about on the language model lecture, can handle really long context and this is also built into DSP. So here I'm loading all of the emails in my data set. I'm just joining them together into a really long string and I'm saying I want to go from my full inbox and a question to a list of event names as an answer to the question.

**[00:38:24]** And so my question is which events are held in the Gates building and on what dates? And now I'm putting in 50 emails or something like that to the context, which wouldn't saturate the context of a small model, but just like imagine it could have we could have done like a million emails or something like that. And if I run this, it will tell me that there's a thesis defense on this date.

**[00:38:46]** So it was able to to process a really long input by um I I I don't expect you to remember how this works, but it was basically like it had built a REPL environment where it could treat the prompt as a variable and then call tools on the prompt itself. Anyway, I want to move on because we've spoken about DSPy for quite a while, but any final questions about DSPy?

**[00:39:11]** Uh okay, we have two and then I'll move on. So first you. >> So for that last thing where you were Is that like where you put in all the emails you So you can It's like I'm treating context as a fuzzy thing here. The model itself does not read all the emails actually. The model gets a variable that says inbox like you have an inbox variable and then it has a code execution environment where it calls the inbox variable.

**[00:39:34]** So it might have like done some sort of like grep or something on that to look for the word gates. And so that that's what it's actually doing in that last example. Every other example the context is what the language model sees. Yeah, good question. Other question? >> I have two quick questions, but the first one is where do you specify like the model? Like did you specify >> That was in the setup section.

**[00:39:55]** I put it at the beginning. There was like dspy.set_lm or something like that. Yeah yeah yeah. >> You never really like wrote your own prompt, right? Everything was like Python code and then you run this optimizer that like creates like a system prompt or like >> Yes. >> can you like create your own prompt as well and like then it would be like that? >> The question is can you write your own prompt and still use DSPy?

**[00:40:15]** And the answer is yes. You would have to put it in the docstring thing. Try to find one of these. Yeah, this is where you would write your own prompt if you didn't want to use an optimizer. You would just write it yourself here. I recommend using the optimizers, but like there's there's reasons why you wouldn't. Good question. >> If you write your own prompt and then use the optimizer do you like copy it to the optimizer?

**[00:40:41]** >> it'll start from your prompt. If if you you write a prompt and then use the optimizer, it'll start from your prompt and optimize on top of it. Cool. All right, let's move on uh in the interest of time. I think the other libraries will be quicker though because I'm less knowledgeable and less passionate about it. So we'll but uh let's uh let's me skip to I just wanted to show I have some slides.

**[00:41:01]** So this is the code we just went through. Uh but but but okay. So React just to remind you what it was, it was doing a thought action observations format.

## 9. ReAct failures and programmatic control

**[00:41:12]** So this is what happened when we used DSPy.react. The RLM was something like this where it was like we put the prompt into a variable and then let the model execute code on it. So just just so you know what was happening under the hood, you can find this in lecture two, you can find this again in lecture one, and I'll talk about it again on Monday.

**[00:41:29]** Uh and so the DSPy summary is that signatures define the inputs and output contracts. The modules compose and specify how the signature contract should be fulfilled. Um three examples are DSPy predict, chain of thought, best of N. I didn't show you best of N, but there's documentation online if you want to learn about it. Uh optimizers can improve the prompts and weights of the program uh given data and a metric.

**[00:41:49]** I showed you a prompt optimizer. There's also weight optimizers if you have access to the model weights. Uh and then DSPy has built-in modules to enable agents. So DSPy react, DSPy.rlm. Um cool. Any any final questions about DSPy? >> Yes. Um for the optimizer, uh what is the model being used? >> Uh you specify it. You specify a teacher model uh for the optimizer. In this case, I used GPT 5.4 nano.

**[00:42:20]** Cool. Uh so we're going to talk about LangGraph now. Um so this is an outline of what a LangGraph workflow looks like. Uh so LangGraph also does something LangGraph I would say is somewhere between DSPy and some of the orchestration libraries we'll talk about. Um but with LangGraph, the state is a shared workspace for the graph and you can think of it as an object that the graph will modify.

**[00:42:39]** Uh so so we define state and maybe it's like a a set of variables that that are fixed throughout this whole uh workflow. And then you need a start and end node uh for your graph. Um and then you'll define nodes uh which are functions that read to and write uh read from and write to the shared state. So let's imagine the state is a list of variables that matter to us, then a node will update one of the variables in the state um or or read from that state to decide how it takes actions.

**[00:43:10]** Uh and then you have edges that define control flow and in this figure I've put dashed edges as conditional. So like maybe we end up in uh we uh let me do this with my cursor so uh online people can see. We we may start here, go to this node and then make a decision that sends us to either this node or the end uh for instance.

**[00:43:29]** Um and then uh here is what a LangGraph agent looks like. It's a very simple graph here. We have the LLM and tools and you can loop as many times as you need to and then you finally decide to end. Um and the state could be something like message history. So I have a live programming demo for LangGraph as well. Let's make sure to be efficient with it uh but um let's go back.

**[00:43:58]** Okay. Uh okay. So defining a graph uh so here we go. So structured output is possible in LangGraph too. So here I'm doing I'm I'm so that you don't have to re-internalize the program I'm going to be writing the same program again in LangGraph and temporal when we get to temporal. Um but so we have uh event details uh where we are going to extract the event details from an email uh and then so uh this is the same thing.

**[00:44:26]** We have the event name, date, start time, duration and then you can lock in your LLM to have a structured output. So we say LangChain LLM which I defined at the top so you can look at how you initialize everything later. But LangChain LLM dot with structured output uh and then you give it this structure here. Um and so I'll run this and now we have our LLM that has a structured input and output.

**[00:44:48]** Um and then we'll say um the state is going to be an email and details. So remember the state is shared amongst the whole graph. Um, and so I'll run this. And now I want to define a node. So, the node will take the state as input and update the state as output. Uh, so I'm going to say I need an extract node which will take the state and it will add this details thing.

**[00:45:10]** So, I have email which will already be in the state, so I'll use that. And then I will write details and the LangChain engine will look at this and say, okay, the only field that you touched was details, so I will like update the details field. Um, so this is what a node will look like. And then I'm going to build the graph. So, I'll build I will make a state graph builder.

**[00:45:32]** I'll add an extract node which just is this function and then I need to add a start and an end and you can see you're adding basically the edges between these and then you can compile the graph. So, I've compiled it and now I I think it'll make a lot of sense if I just show you what the graph looks like so we can visualize it.

**[00:45:49]** It's a very simple graph. We start, we go to this extract node that operates on the state and it goes to the end node and there's nothing conditional here. We always follow the same path. Um, so I can invoke the graph on an email and say we have a meeting scheduled for this Friday and I'll run it. And now you can see that the output is the state.

**[00:46:09]** So, the state is the email and now the details which all the extracted details go here. Okay, so I know I went a little quicker here. Any questions about LangGraph? And I will do my best to answer them but I know DSPy a lot better than I know LangGraph.

## 10. Branching and control flow

**[00:46:25]** Yes. >> How would you make like an edge conditional? >> Uh, good question which is exactly what we'll talk about in a second. No, no, no. Good perfect question. I like the transition. Any other questions though before I do that? >> Yes. >> What's the like unique utility of like graph really putting it in this format? >> Yeah, what's the unique utility of LangGraph? Why why would we put it in this format?

**[00:46:42]** It's about like the orchestration of the graph. So, like you can do things like oh retry this node and stuff like that. It's easier for observability. And it's like somewhat robust and so and like I think it's like state machines can be a nice way think of a problem. This is also good for distributed computing too. Like you could have each node operate on a different machine and stuff like that.

**[00:47:02]** So there's there's like some perks like that essentially. Like that. >> So does LangGraph produce this graph for you or does the user need to put in that? >> So the question is does LangGraph produce this graph for you or does the user need to put it in? I guess like the way I would think about it is that you define the graph in LangGraph and then like so you have to do everything I did here you have to do when you're using LangGraph.

**[00:47:26]** And then it depends on do you I guess in to ask you a question do you consider the user to be the person writing code with LangGraph or like the person using your agent system? >> The ladder. >> The ladder, the person using your system. Then no they don't have to touch this graph or anything like that. You just hand off your output and it'll run through the graph and stuff like that.

**[00:47:46]** Yeah. Okay. So conditional edges. So now I'm going to define this calendar state which is going to be the emoji and the status. So we're building a new graph here. This has a new state to it. And I'm going to create nodes. So pick emoji is going to be a node on this graph and add to calendar is going to be a node on this graph.

**[00:48:11]** And this will just be an LLM call to reply with the emoji and then this is going to be a call to have our tiny calendar add an event. Okay. So hopefully you remember what all the nodes do and how that works. And then to create a conditional edge you actually define a function. And the function is going to or a method I guess we're working in Python so it's a method.

**[00:48:31]** And we're going to say a route that takes a state as input and the output is going to be the name of the next the next node that you should go to. So if the state contains details if it has an event name, date, and start time, then we are going to route to the pick emoji because remember that logic that we wrote in Python earlier where we tried to extract the event.

**[00:48:55]** If we didn't get an event we say no event. If we do we pick an emoji and we add it to the calendar. So we're writing that same program here. Um and so we say pick emoji if we have one, otherwise route straight to the end. And so this is now a conditional edge and we can build the graph uh where we say uh we're going to add an extract node, a pick emoji node, and add to calendar node.

**[00:49:14]** And our edges are going to be So we're going to start, go straight to extract. We'll add a conditional edge that goes from extract to the route, which is this function that we defined. And now um we will go from pick emoji to add to calendar and from add to calendar to end. And I think the easiest thing to do is just look at what this looks like.

**[00:49:34]** Uh this is the state machine that we built. So we always extract. If we have an event, we pick emoji, add it to calendar, otherwise we go straight to the end. Uh does this make sense? Cool. Uh so now I'm going to invoke this and I'm going to say um uh the dentist appointment confirmed for this time and then this was added to the calendar.

**[00:49:57]** And if you remember our calendar, it should be over here. Um now we've added a dentist appointment onto here. Yeah. >> What is the primary difference between LangGraph and DSPy? Is it better for context management because it uses graphs? >> Uh yeah, the question is what is the primary difference between LangGraph and DSPy? Uh I think DSPy is more built around this like um right your control flow in Python sort of like um uh optimize your prompts.

**[00:50:24]** These are like the use cases that people come to DSPy for. LangGraph is more about orchestrating um building like these robust graphs that can uh that follow some certain control flow. I think the interesting thing is you could actually compose them. Like you could actually have DSPy calls be a node in your LangGraph graph. Um so the use cases sort of like they they fit similar problems, but you can have different reasons that you would want to use each one and it's somewhat of also a matter of preference.

**[00:50:56]** Yeah. Cool. And the last question. >> Does LangGraph have optimizers? >> Does Does have optimizers? To my knowledge, it does Uh, but I don't want to say that with like with extreme confidence. Yeah, yeah. Um, cool. Um, and then here I have an email about open Reddit open router credits have arrived. This one should not add to the graph. So you'll see this one uh did returned just the event name, but it didn't actually add an event to the calendar.

**[00:51:25]** Cool. And then how do how do you do agents in LangGraph? Um, so similar to GSP, we can make an agent in just two lines here.

## 11. LangGraph state graphs

**[00:51:31]** Uh, we say from LangChain that agents I won't get into it, but LangChain was like LangGraph and LangChain are like connected. Um, and you can say create agent. Um, and then you say what the LLM is going to be and you list your tools. Um, very very similar. And I believe under the hood it's doing something like React. Um, and so the image here is like we have start, it goes to the model, loops over the tools conditionally and gets to the end.

**[00:52:01]** And now if I say please move my coffee with John to be 30 minutes later, just so you remember the coffee is very shortly after class, so I need a little bit of a breather. So we're going to run this and ideally it will go and here's the list of all the actions it took in the messages. And it ultimately said I moved the coffee with John and let's see that it actually did it.

**[00:52:20]** Now it's 3:30 to 4:00. Uh, so that is LangGraph. Any final questions? Otherwise I'll move back to the lecture slides. Yes. >> All right. So if you want let's say you're doing a massive data processing project and you need a consistent like output format from like the LLMs, which tool would you choose? >> Uh, yeah. The question is like if you had a massive project or like massive lots of data you want to do data processing, which one would you use?

**[00:52:55]** Consistent format. I actually don't think that the strength of either lies in the structured format. I think they both do that a pretty good job of that. So I would say the um thing that you maybe lean to LangGraph for is like you want to execute like a massive thing distributed parallel like run like this huge graph orchestration. Um so maybe like that would be a reason to use LangGraph.

**[00:53:17]** You can and again though you could use like DSPy within LangGraph and like optimize your prompts and stuff and then have the LangGraph do the like massive orchestration of that. And so that would be like one reason to use that. Good good question. You got a question too? >> Um just small. First one, I assume you can use chain of thought reasoning? >> Uh yeah yeah.

**[00:53:36]** I I don't off the top of my had no but how to but yeah there's a way to do that in LangGraph too. >> Can you assign different models? >> Uh to different nodes? Uh yes yeah. So the question was can you assign different models to different nodes? Yes. What you do within a module is within a node is like kind of just free form code so you can have multiple LLMs and stuff like that.

**[00:54:01]** Uh okay sweet. I think this is a question and then I'm going to move on. >> When you're defining the graph for the agent in LangChain, can you modify it to be more than just like the model tool loop or is that the only thing it does? >> Um yeah the question is like can you modify the agent in LangChain to be more than the model tool loop?

**[00:54:17]** Uh yes I think so. They have some package called like deep agents or something like that uh and I think that's what fits the use case you're describing. Um I I don't know the details on that but I believe it is possible. Yeah. Cool. Uh let's get back to the slides uh cuz I spent I I think it was valuable cuz I feel hopefully we all learned a lot about how to write these things but uh I do have a lot more slides.

**[00:54:39]** So let's go to the slides. Um okay so uh LangGraph summary. LangGraph operates on the shared state over a graph. Um nodes will read and write to the state. Edges define the control flow and some edges can be conditional um and then we have built-in tooling to create agents. Uh so the recap is that workflows will compose model calls, tools, program logic into larger AI systems.

**[00:55:03]** The frameworks expose different abstractions so DSPy has signatures and modules. LangGraph has the states, nodes, edges. Um, but you can use them to solve uh the same problems, or you could compose them and and use the strengths of both of them. Uh, so we design the control flow and choose where the model makes decisions within this. And improvement is going to require data and evaluation.

**[00:55:25]** So DSP makes this explicit through the optimizers, but even if you were optimizing the system yourself by hand and redesigning the system, you still want that data and evaluations to do that. Um, now I'm going to talk about open source agent harnesses. This is actually a relatively quick section. Uh, and if if it's taking too long, I I may skip some of these, but basically now you are here in the framework landscape.

**[00:55:45]** Um, so these are like pre-built agents essentially. Um, and so what is an agent harness? Uh, this this comes from lecture one. Uh, so DSP I don't know what I I think I was thinking of DSP T introduced um what an agent like uh looks like uh whereas planning and reasoning, memory, tools, all these things uh everything except for you kind of your external environment is what you would consider the agent harness.

**[00:56:11]** So it's like things that are built around the LLM to make the agent work. Um, and and what differen differentiates these different agent harnesses? Um, well, there's a lot of design choices. Uh, the tools that you provide to the model, uh the memory management, context management, how the tools are executed, how those the tool executions go back into the context after the tool returns. Um, different harnesses make different trade-offs.

**[00:56:36]** Um, and a good harness must balance the success on the task at hand, the cost, the latency, uh what level of user control there is.

## 12. Human-in-the-loop and checkpointing

**[00:56:45]** And this all depends on the use case. Like Claude Code, for instance, it matters of quite a bit how the user interacts with it. Uh, but some agent harnesses that we'll discuss are really meant to be just like solving tasks and stuff like that. So it actually doesn't matter how much the user is involved. Um, so the first one I'm going to talk about is mini sui agent.

**[00:57:02]** Um, this one uh is very simple. It doesn't have any tools other than bash. Um, the history to the so the context is built literally by just stacking everything that is seen. So you have a tool call, you add it to the context. Uh, you read a file, you add it to the context. So there isn't like any super complicated context management. It's just basically what you're familiar with.

**[00:57:24]** Like if you chat with ChatGPT, how it always adds to the conversation, that's how it handles context in Mini Swee Agent. Um, it executes actions with a subprocess.run, which means that instead of having a stateful shell, which is like the agent writes something to the terminal, it all of the state is preserved the next time it writes to the terminal. In in Mini Swee Agent is actually every single time it's starting up like a new terminal, which means you don't have to worry about like all these complicated things for evaluating agents with with Docker environments and stuff like that.

**[00:57:55]** So that's kind of this is meant to be like a minimalist agent. We have Open Hands. Um, this is one where it stores every step as like this event and then rebuilds the context from these events. So it has like this whole lookup of events to to put these together. And so it's instead of that linear history, this is like a more complicated way of managing the context.

**[00:58:18]** In this case, it keeps the persistent terminal, which is the contrast of Mini Swee Agent. And it has like different ways of stopping itself if it's failing. So I put a few of these details in. I mean, I think you get the idea. Like Pi Agent is another simple one. Only has four tool calls, no permissions system. This one stores the context history as a tree instead of a list.

**[00:58:39]** Very simple. And then you probably heard of Open Claw, which is like very like very mainstream. People beyond like the community of AI engineers is like something that like people have set up where like this is an agent that operates on your machine. It wakes itself up every 30 minutes. That's an interesting design decision. It runs as like one long process where it's like consistently coming back to the main agent that's running, builds its own identity from these like markdown files, stores memories every night.

**[00:59:13]** So they they tried to make like something kind of unique here. Uh uh these are like different design decisions. So my point in showing you all of these was just to say like these are design decisions that go into an agent harness. Like there is no one way to build an agent harness and it's very interesting. You can put a lot of trade-offs into into what goes into it.

**[00:59:30]** And it also does make a a big difference. Uh so I think I showed this um figure before on lecture two, but basically this was showing that um Pi, Codex, Claude Code, you run the models on it and the success rate on terminal bench, which is this agent terminal benchmark evaluation, um changes based on which uh harness you use and which model. So these are things to like check and optimize for.

**[00:59:54]** Um and then um another like interesting type of harness that this is a this one's from a research paper is a meta harness. And the idea here is like the LLM can write its own code to um to write its own harness and you can then basically optimize for downstream tasks. So you have like I want an agent that's really good at writing code for science.

**[01:00:19]** Uh and so you set up some Evals, some science Evals, and you say write your own harness and it builds its own tools. That's like oh I need I need tools that have to do with chemistry. I need to build these things and stuff. And they show that on terminal bench two, which is the same benchmark I was showing on the other side, it can like evolve to make itself better at this task.

**[01:00:36]** Although I would say like comparisons between like a meta harness and like Claude Code and stuff is a little unfair because the way they do this is like they look at tasks from terminal bench and optimize it to be good at terminal bench, whereas Claude Code is supposed to be good at everything. So like take some of that with a grain of salt, but it's just like an interesting research idea I wanted to expose you all too.

**[01:00:55]** So to bring it together, there's no one way to build an agent. Uh in this course you'll be experimenting with the science the design decisions and that's what homework one is all about. So you are building an agent harness for homework one and you will have to think about these things about how do you manage context, what tools to expose. Although we tell you some required tools.

**[01:01:10]** Um how do I handle memory, all of these things will go into the agent harness. And so hopefully you can build the next popular agent harness if if it's something you desire to do. Uh any questions about that? Cool. Okay, yeah, one question. >> Are there like existing policies that actually uses like let's say our own cloud subscription credits instead of individual uh API calls?

**[01:01:42]** >> Oh, good question. Is there some that use your subscription instead of using API calls?

## 13. Hosted agent frameworks and portability

**[01:01:49]** Yeah, yeah. I think this sort of works. I I think there there are people that have set up stuff to do this. It's maybe against the terms of service of some of these providers, so you have to be careful to to read into that. But I mean a very simple answer to your question is Claude code. I mean it works with your subscription instead. But open harnesses maybe maybe not in a way that abides by the terms of service, I guess.

**[01:02:15]** Yeah. Uh cool. I'm going to talk quickly about orchestration and telemetry. So this is here on the framework landscape. And so why is orchestration and telemetry needed? This is a plot that shows you LLM release date on the x-axis and task duration on the y-axis. And you can see that LLMs are solving longer and longer tasks. Now one thing that is important if you look closely at this, you'll notice this is human time on the y-axis, not model time.

**[01:02:47]** Uh so but you can imagine it these are things that take a longer time to solve too. But so we have models trying to solve longer and longer tasks. And so agents are running for long periods of time and so the infra supporting them must be reliable or else you're certainly going to fail the task if like the the machine running the agent has some issue.

**[01:03:04]** So it's useful to have logs and observability for debugging these long running processes. And this is also like lessons that are taught from software engineering that transfers over to agent engineering. So, uh I'm going to talk about Temporal. Um, and so Temporal uh has your code uh on one uh one side of this and the server will be on the other. And we have these activities which are functional units that can fail.

**[01:03:33]** Um, and so you build workflows by linking these activities together. Um, and then you have workers. So, every activity can have its own worker, every workflow can have its own worker, and these are actually executing the code. Um, and then on the server you have a queue that says, okay, next I'm going to dispatch to this worker and this worker based on like everything that you've linked together, and it stores all the execution history and state.

**[01:03:58]** So, I think based on how much time we have, I don't actually think we have time to run the Temporal code. Um, but maybe what I'll just quickly do is a quick demo. I think if you want to learn how to use Temporal, it's a very very popular tool. I've spoken to many agent engineers that use this. So, I do recommend uh you take a look at this, but I'm just going to run it and show you what the output is.

**[01:04:20]** So, um essentially I'll run these three things um and I want to pull up the Temporal server so I can show you the observability aspect. So, suffice it to say I rewrote the same program in Temporal. Uh so even if you're looking at it on your own time, we did the same thing where we add events to the calendar. Um, and I'm going to go I think up at the top here I have a local host uh server that was set up for Temporal.

**[01:04:47]** Um, so let me open this up and make sure I have the correct um port. Okay, should be localhost 8233. So, now I will go back here and open this up. And so um when I go here, you'll see the interface for Temporal, and you can see all the things that we ran. Um, and some of the things were uh like adding things to the calendar under a flaky worker.

**[01:05:18]** So, you can imagine let's say my pick function fails every once in a while. Um, can look at this retry workflow and you can see I started by extracting the event and then I had to retry selecting the emoji three times before I added it to the calendar, which took two seconds and then it finally did it. Um, and so you can do things like this to look at it and try to debug, look through the event history and see how the timestamps of everything and how things executed.

**[01:05:43]** So this helps you observe uh what happened. And also it has like these robust mechanisms built in to retry when when parts of the system fail. Um, so I encourage you if you have some of your own time to to clone the repo and try this out or at least just look at the code. Um, but you can see um this is uh another example I guess of um what a timeline will look like.

**[01:06:05]** So how much like how it extracted the event and uh different different things to look at here. But um I think I want to make sure we finish talking about all the things I have prepared for today. So I won't go through the code for temporal at the moment. Um, so the last uh topic here is Okay, I wanted to talk about um the different observability frameworks.

**[01:06:29]** So uh essentially we have other things like ML flow. You can see these are all doing similar things like it's showing you the inputs and outputs. You can look in and look at what actually executed. Uh we have LangSmith. This one is related to the Lang graph ecosystem. So it's for observing Lang Lang graph programs uh especially. Uh but you can see it ran. Uh you can see how many tokens it used, the latency.

**[01:06:54]** You can look at evaluation scores.

## 14. Debugging and observability

**[01:06:57]** So these are all about like debugging your system, understanding your system better. Uh Lang fuse uh is another one that you can use to measure like look over time like how reliable was your system, uh how many how expensive were things. So these are just this is the point of the observability frameworks is to be able to look and peer behind uh what what is happening under the hood um and and under your system.

**[01:07:22]** Uh so the recap is orchestration keeps agents reliable, um and observability enables debugging and monitoring. Um we pull best practices and tools from software engineering and these carry over into agent engineering. And then setting up the evals, monitoring, durable execution, that's the things that separate building agents from engineering agents. Um so last topic I want to talk about is just best practices and I felt this was important so I I did want to leave some time to talk about it.

**[01:07:50]** But are there any questions? I know sorry that we had to skip the code demo for Temporal. Hopefully hopefully it's interpretable at home if you want to. Cool. All right. So best practices. Um first of all, I would say keep it simple. So you might not always need to build an agent to solve your task. In you may want to actually build a workflow instead or a compound system.

**[01:08:18]** There's a lot more reliability in and ability to debug a system when you have like a workflow. And so if you have a very niche thing like for all my emails I want them added to my calendar. That is a case where I feel a workflow is a good fit, you know. Whereas like if you have some more open-ended things like oh I want an assistant to manage my calendar for me, you know, that's a little harder to find.

**[01:08:42]** Maybe then you do need to build an agentic system. When you do build an agent, you should think carefully about what tools you should include in the agent. And if you have a lot of data, you actually might find yourself back all the way on the the left. It it does depend on the task like how many steps there are. But sometimes you might find yourself wanting to have something where I just have one input, one output and it's a it's a model that's been specifically trained for this task.

**[01:09:10]** I I think like an example could be some things around like information extraction or something like that. Instead of building a workflow that like has multiple chain steps to extract a document, if you want to fine-tune a model to be really good at extracting information from a document, like that might be a case where you find yourself all the way on the left where you actually want to train a model if you have the data for it.

**[01:09:29]** Another tip is to make failures observable and recoverable, and this is where the observability frameworks come in. So you should always be tracing the model calls, tool calls, state changes, errors, logging these somewhere. Um you should be setting timeouts, having retry limits, uh execution budgets, uh log the outputs, diagnose failures, and then just overall monitor the state of your system. Uh an example here is uh in Claude Code, for instance, this is what I mean by um you well one thing is like you can raise the error to the agent to try again.

**[01:10:00]** So you may be familiar I I'm not sure you can read this, but basically like the model executed a tool call, it failed, and then the Claude Code harness passed that back to the model and said like look, this tool call failed or like this code failed, like try again. And so this is another way you can make things recoverable uh in agents. Um so this is just a good practice.

**[01:10:22]** Uh an example of this is Shepard. So this is again like meta harness. I'm showing a research example, although this this lecture is very like practical industry kind of focused, but uh here's another research example. Um so Shepard defines these meta agents uh which will do which will do the observability layer for you. So it's actually an agent that does the observability and you can have your agent that does a tool call, it may have a bug.

**[01:10:44]** Uh the meta agent can intercept this and say okay, try again, uh fork this into another uh branch, and then suddenly things work. So you have like a meta agent that that oversees what's going on and does this observability layer. Um and so um this is uh these are just different coding benchmarks again, and you could see that they show that as compared to without having this like meta agent observing what the uh what the uh task agent is doing, uh then you get lower performance.

**[01:11:15]** So you want to have some sort of like observability layer. Um and that's that's the idea with this. Um the next tip is to uh run evaluations. So I think the best way to make design decisions about your agent is to ground them in evals. Um, and evaluations enable optimization. So earlier, I showed you we can define data for a task and we run an optimizer to make our system better at that task.

**[01:11:42]** This is all possible because we built an evaluation. You know, we had to define that exact match score for our email data and now we can actually optimize on top of it. So building a proper evaluation is one of the most important steps in building an AI system and with your project proposals, I really really encourage you to deeply think about what the evaluation is going to look like for your project because this is like a somewhat underrated thing.

**[01:12:04]** To build a good system, you absolutely need a good evaluation.

## 15. Evaluation-driven development

**[01:12:08]** Otherwise, you're just kind of shooting in the dark. Like I think this is this would be a good way to build this. So if you have a good evaluation, you can test your hypothesis and see is it actually helping. So spend a lot of time on your evals. Probably one of the first things you should do in your project too is really build a good eval.

**[01:12:25]** And so definitely think deeply about this. I'd also say choose your metrics wisely. Obvious things would be things like accuracy, but depending on your application, the cost, latency, all of these might matter too, especially if it's user-facing for latency. And then make sure that when you're testing, you test representative cases, diverse cases, edge cases, different failure scenarios and put your system into these really challenging scenarios.

**[01:12:49]** So don't just put it on the happy path because you might make design decisions incorrectly if you think it's always going to work a certain way. One thing I'll mention is like it can be tempting to look at these like headline benchmarks that all the companies run their agents on and say that's what I need to optimize for. I would actually argue you should focus on your custom domain.

**[01:13:10]** So whatever you're trying to build in particular, like for your project or something, if you're trying to build an agent that's really good at helping you schedule your your your calendar. On this because that's what we just talked about. Then you should build a calendar eval. Don't like try to show that your agent is really good at sweep bench because that's not what matters. Like that's not what you're using your agent for.

**[01:13:31]** Now if I I have this caveat, if you're building a general coding agent harness, yes, these are the right benchmarks, because that's what the purpose of these benchmarks is. But if you have a specific domain that you're optimizing for, you know, that's the type of eval that you should be running. Last sort of point here is on challenges and limitations. So abstractions are lifting you further from the underlying system details.

**[01:13:55]** I showed you this with PyTorch earlier. Somebody who just learned PyTorch can write, you know, a neural network without having to ever learn backpropagation. But it's important sometimes to know backpropagation. And so similarly, you could use the frameworks I just showed you today and write code for an agent without having taken this class. But hopefully you should, you know, want to peer under the underlying system and understand how it works.

**[01:14:21]** And I think it's important because you can build better systems when you really understand what's going on. And that is the point of this class. So I guess you already understand this, but it is a it is an important limitation to bring up about frameworks. Also, when building a complex AI system, it can be challenging to identify where the failures come from. So I showed you very simple systems today, but let's imagine we're stringing together a dozen or a hundred language model calls.

**[01:14:46]** It's important to look at the traces and you can use observability tools to help with this. You can also use agents to help you do this. So make sure you try to really understand where failures are coming from and diagnose them. And then building on top of frameworks adds dependencies and reliance on external libraries to be maintained. So the three libraries I showed you today are very actively maintained and they can be good picks, but maybe some some library comes along that does something in a really elegant way that you really like.

**[01:15:11]** Another consideration is just like, you know, if I'm building this system that I want to last for five years, 10 years, more, is this library going to always be around? And is this always going to be maintained? So there's a limitation there. And I showed I have this little meme from a blog post that's kind of talking about some of the limitations of frameworks where it's like, look, you know, we have a framework that that does this magic stuff with LLMs and it's like, well, you should understand it.

**[01:15:34]** Like, make sure you know what's actually happening. Show me the prompt is the headline that the blog post had. So, to recap, you engineer AI agents by building, running, evaluating, improving. This is like a cycle here. You build the agent, you run the agent, run your evals, improve the agent, and and just iterate on that. Don't just think that the first system you build is going to be the one that you should ship.

**[01:15:57]** Start simple and justify any added complexity. You should design for failure and recovery. Use tools like Temporal, for instance, that will help you recover from failures. And think about what you're going to do if your if a system fails. And then use evidence and evaluation to assess quality, cost, and latency. So my point here is like set up your evals, run the evals, make your design decision based on the evals.

**[01:16:24]** And just overall fully understand how your system works because if something breaks, you know, it might have been an underlying thing. The same motivation I had for giving the lecture on LLMs, we should understand how the system works. Same applies here. So in summary, today we talked about what does it mean to engineer agents. We talked about frameworks for workflows and programs. We spent a lot of time on DSPy, so hopefully I've converted you all to be interested.

**[01:16:48]** We talked about open source agent harnesses. We briefly talked about orchestration and telemetry. So if you're interested in more there, I do recommend you check out the repo and and read the code yourself. And then lastly, we went over the best practices and challenges that go along with using frameworks. So that's the end of my presentation today, and I'll I'll remain after for questions.

---

[返回课程索引](README.md) · [中文译文](L05-DSPy-vs-LangGraph.zh.md) · [精华版](L05-DSPy-vs-LangGraph.essence.md)
