# L16 · Proactive AI Agents: When Should AI Act on Its Own?

> **课程**：Stanford CS329Z: Engineering AI Agents（2026 秋季）  
> **讲次**：L16 · Lecture 16  
> **主讲**：Diyi Yang  
> **时长**：1:02:10  
> **发布**：2026-12-04  
> **来源**：[YouTube 原视频](https://www.youtube.com/watch?v=qGPH0rxoBwE)  
> **字幕**：YouTube 自动英文字幕（`en-orig`，最小修订）  
> **篇幅**：英文约 9,788 词 · 中文约 13,149 字  
> **同讲文件**：[英文原文](L16-Proactive-AI-Agents.en.md) · [中文译文](L16-Proactive-AI-Agents.zh.md) · [精华版](L16-Proactive-AI-Agents.essence.md)

---

## 1. From reactive to proactive agents

**[00:00:05]** Okay, so this class we are going to look at proactive agents, agents that can start helping you before you even ask them. Let's see if I have a talk tomorrow and I'm still working on the slides. So what would an agent do or need to know before it can actually offer help? I think that's the topic we are going to look at today. So we'll start with proactive agents and I want to tell you why they are getting very important these days and then we will follow the systems from what it perceives to what it learns about the user and to what it predicts and what it takes actions.

**[00:00:48]** We will end up with some kind of privacy and open questions. So here are some of the names you probably have seen this year in 2026 from the very earlier days of OpenClaw which is a open source system and then the other examples are more from companies and teams building assistant into different products such as Muse, Dots, etc. As we go through the lecture, you can simply just like ask questions for each of them in terms of what can it notice, observe or do on its own and then before you even give it a task.

**[00:01:28]** Some of them may be more proactive, some of them may be more reactive. We will talk about the difference in a minute. So why people start to talk about proactive agent right now? Why is it getting more popular and more possible? Well, as we mentioned throughout the course, models are getting better at understanding user intent, user behaviors. Long horizon tasks are become very very possible.

**[00:01:57]** It's also getting cheaper, uh much compared to a few years ago, to run those models in the back end. Um, you can also have like a use MCPs where you can actually work with a wider range of applications on your computers, such as emails, calendar, uh like coding environment. Memory are also getting much better, so now you can actually enable the carryover of contacts across different sessions here.

**[00:02:27]** I was using this word reactive versus proactive here, and I want to give you some distinction in terms of what I mean by that. So reactive agent is talking about that type of AI basically wait for an explicit instruction. Uh users need to specify everything. You need to tell them a command with appropriate contacts, and then the system basically carries like what we call a limited model of you.

**[00:02:57]** In the proactive fashion, proactive AI anticipates what you need and then take actions before you ask. It can uh prefill or fill in the goal, the contacts, the preference uh that you probably never like explicitly stated. And then it also maintains a model of you that can evolve as you do different type of actions on your computer.

## 2. Reactive vs. proactive example

**[00:03:21]** So the key difference here is whether the model actually have a good model of you and knows when to chime in to help. So let's use one example of to kind of compare reactive versus proactive agent. So here, this is one example where the user John is asking for a meeting. And then on the left side you can see that uh the person takes that email and then ask AI to schedule it.

**[00:03:51]** On the right, this is more of the proactive vision where the agent notice that there is this email and then offer to help. The person still needs to decide whether to put that meeting on their calendar. So there are few reasons why today people want proactive agents. Just to name a few here. I think it can do some work in the background while you are not watching the agent.

**[00:04:18]** So it's definitely helping with productivity. It also lower the burden of users for prompting. One of the key challenge today is that users need to know everything. You need to know what kind of questions to ask your agent, what kind of contacts is appropriate to bring to your agent. It's actually a lot of burden on the user. So proactive agent is going to mitigate many of those issues.

**[00:04:46]** You can see from this figure in the bottom. Researchers were looking at proactive assistant compared to like a baseline agent. It turns out that with this kind of productivity, every proactive assistant variant basically completes more task than the green baseline here. On the top corner, this is recent app from OpenAI and I think you can see that it look at what it has prepared for you and then show it to you when you have time and you can also give it a feedback about what to look for like tomorrow.

**[00:05:24]** So this is about the proactive agent. I always like showing histories. So how does the agent really know what you might need? And this is the idea that actually goes back like a long time ago. So around like I think that this is probably the first type of work. Conant and Ashby argued that in order to kind of regulate a system, you need some model of it.

**[00:05:48]** And then later researchers come up with this kind of GOMS system where basically it bring idea to software that can help people. So if I'm explaining something to you, what do you already know about it? And then that kind of uh information would change the way I I should interact with you. So in around the 1980s I think people were also like a modeling how a user actually gets something done.

**[00:06:16]** Uh let's see your goal is to save a document here. Uh the GOMS system will give us a way to kind of describe the methods you might be uh using like going through the menu or using a keyboard or shortcut etc. The keystroke level model here uh basically let us to predict how long each sequence would take for a experienced user.

## 3. History of proactive assistants

**[00:06:40]** So it was a lot of this kind of user behavioral ish modeling. Um by 1990s um interface agents were proposed. So the key idea here is actually pretty related to our today's like a screen recording agent. It basically asks a question that if an AI could learn by watching what you are doing on your computer, what would happen? So if I deal with a certain type of task uh over and over again, uh the AI should try to learn that pattern and then they then it has also like determine or has to decide how confident it is before suggesting the action to users.

**[00:07:24]** Um this is actually one of the formal core. You will see different variants of it coming back later called the mixed initiative systems from Eric Horvitz. Uh it's worth kind of walking slowly here. So if you look at this table uh this is taking from the paper screenshot. So the resolution is not very high. Uh but basically there are two dimensions uh whether the agent should do a action, whether the user has that a specific goal.

**[00:07:51]** And then you basically have four outcomes here. The agent either takes a action or not and then the user either has a goal or not. So each cell you can define a utility. For example uh here this is a utility of the agent that taking the action when the goal is real or present. So this is actually quite intuitive. I'll show you some of those like systems building upon this kind of mixed initiative systems later.

**[00:08:22]** Um but let me kind of translate it into modern color for you in terms of the design principles. So if you look at the mixed initiative systems from 1990s, you can actually distill a set of design principles and many of them are actually very applicable today. So from the top you can see value added automation and certainty about user goals, users attention timing. We need to understand the cost of poor guess, score precision to uncertainty, socially appropriate behaviors etc. I'm not going to enumerate this, but you probably notice how many of them are actually about uncertainty.

**[00:09:01]** The system should reason about whether it knows the user or not, whether they should understand the scope appropriately and what kind of actions they should take. Um the last few here are really about the learning and the social behaviors. So this is pretty much the space. And I think the reason why I want to give a quick overview of those is that many of the recent problems or recent challenges we have are actually very related to this kind of proactive personal agent.

**[00:09:34]** If you think about recommendation system, recommending TV, movies, music, friends, a lot of those also belong to the scope of like personal or kind of like proactive agent to some extent if you have a broader definition of agent.

## 4. Architecture of a proactive agent

**[00:09:53]** So that's some kind of like quick background. Now I want to kind of go a little bit deep into how we actually build such proactive agent. So I'm going to share with you that there are four categories that I put together. I don't know whether this is the best framework for proactive agents, but I think it's a very clean one for us to think about different key components of proactive agent.

**[00:10:23]** So perceive means that the agent needs to observe what I'm doing or understand what I'm doing. And then they use those kind of observations to learn about me. This is the model part. They need to infer latent structures, preference, knowledge, goal, habits, etc. Then it may need to predict what I'm going to do next or what I'm not going to do next. And then finally it take actions.

**[00:10:48]** It decide whether they should help, when to help, and what kind of help to offer. So it's basically this kind of four key steps, perceive, model, predict, act. I would say that the predict here is a little it's somewhat optional, optional. You can definitely do perceive, model, and act, and that still could work. But I like to use this kind of four steps to go through high view proactive agent.

**[00:11:20]** Okay, so this is a figure that actually coming back again again in this course. It refers to the key component of agents. By now you should remember the the core of agent, our M core, to use agent actions, environment, memory, planning, and reasoning. So this is the classic component. So if we look at the proactive agents, I'm actually going to add more components here. And basically there are three things we are adding here.

**[00:11:52]** First, there is a trigger. Like how to trigger the agent to do something. You may want to have like events. Event may be enough to wake up the agent. You may also want to have this separate interrupt gate to decide whether to speak up or chime in. This actually a separate decision here about whether the agent should like show the user something. And then the feedback, like basically what do I do with the suggestions it gives to me?

**[00:12:23]** Um, and then you can use those feedback for next time. So if you kind of like make a contrast here of proactive agent versus um, let's say classic agents, I think those three additional components actually give you some difference. And I also want to mention that this is a very simple conceptual visualization. Um, just take it with some Um, so let's go back to one of the earlier kind of like proactive or agent here.

**[00:12:59]** Uh, so this is a simple setup most people probably came across uh, if you run like OpenClaw like a few months ago.

## 5. Devices, permissions and outbox

**[00:13:07]** Uh, so let's say you actually have several things going on. First, you have your phone. This is basically where you use a chat app to message it. Um, you message your agent basically from the chat app on your phone. And then the OpenClaw Gateway is basically on a Mac Mini. Um, so it actually receives the message and then does the work. The Mac does not run the model.

**[00:13:30]** So a lot of the inference actually you need to trigger this kind of like cloud model here. Um, and then this is like basically paid per use. Uh, the answer stream come back. So this is actually a pretty kind of like high level visualization. Um, one thing I do want to mention is that many people use Mac Mini here. Uh, it's choosing because the agent can actually read your local files and then control your apps.

**[00:13:58]** But this is also where the risk is. We talk about some of the examples related to information access control earlier related to OpenClaw. So let's go a little bit deeper into the OpenClaw setup. So I think a few things are quite familiar to us already. For example, there are instructions to tell the agent what the job is and where it stops. You are going to have skills to to give it the steps it can follow.

**[00:14:28]** Maybe that's something very personalized. Um plugins and MCPs basically light the agent to use different type of tools. And then you also have the automation here that can start the job on a schedule. So, schedule the job is actually something very important for proactive agent. So, in the deployment, I think what you can see is that this gateway basically stays at the CPU and then they wake up the GPU when it needs the model inference or a wake up like a cloud inference, etc. Um I think like another thing that I want to mention here is called a wake proxy here.

**[00:15:08]** So, this wake proxy is a very important concept. It basically sits between the two. Um if there is a status check, it can basically keep the GPU sleep. Uh if there is a new message or a new event, it basically will wake up the agent. And then the answer stream come back. Um so basically you can view it as kind of a very nice controller here of deciding whether to wake up the GPU, what kind of task to do with, etc. Here is another way of building an always on agent.

**[00:15:46]** Um so just to give you some visualizations, if you look at the timeline, most of the time this kind of always on agent is basically just like a waiting or sleeping. And when a event, let's say when a event arrives, the agent basically starts a session, um does a short run and writes back what it needs to kind of remember or to carry to the next um session.

**[00:16:11]** And then it goes back to sleep until the next event to wake up them. So it's a pretty kind of intuitive process to build this proactive agent.

## 6. Managing autonomy and privacy

**[00:16:24]** I do want to mention two things here. So on the top you can see that I also put the permissions and outbox here. Those basically cover what the agent may do when no one is watching them and also how it's work get back to you. So those two require some additional design for you to think about. So you can imagine that giving this is going to be a always on agent without appropriate permission control you may end up with very high stake or very consequential risk.

**[00:17:00]** So let's let's just follow one event putting them together here. So let's see if a event comes in you can see that it basically comes in through the inbox or from a timer. Like timer is more about like schedule the task. Then the agent reads its memory and also its permission to determine what kind of tools or resources it can use. If it has something to tell the user it actually go through the outbox here then the user's reply can be the next event that starts the run.

**[00:17:34]** So keep in mind that the two examples I shared with you so far the always on agent from Anthropic and then the OpenClaw they wake on events and timers. This is actually quite different compared to what I'm going to show you next. Okay any quick questions here? So those are just like some quick overview of always on agent setup. Now I'm going to share with you like in addition to like perceive how should we think about learning about the user and the modeling part.

**[00:18:12]** So putting everything like set by set. So we mentioned the OpenClaw and also the always on agent from Anthropic. So you can see that they wake on different conditions. They remember also different type of information. They take actions through different channels. The next thing I want to share with you is called the general user model. Basically, the model is going to wake up what the user does on their screen.

**[00:18:40]** So the perceptron is actually going to be more ubiquitous here. It does actions or remember stuff about the user by utilizing propositions about the user with some kind of confidence. And then the action is actually more through like suggestions, executions, etc. So let's take a look at. So here is a video. Let's see the user is actually just like watching ice cream recipes online. And then this kind of action basically indicates something about the user.

**[00:19:18]** It could mean that the user is very interested in ice cream or maybe they are trying to learn to cook or etc. Or maybe they are just like browsing something random. With just this on the screen, you can actually make some inference about the user with some confidence. So here for the shorter video I showed you, one of the proposition could be the user enjoy eating ice cream and viewing ice cream recipes with a confidence of 0.8.

## 7. Modeling user propositions

**[00:19:46]** So as you use your laptop, the model is generating propositions and the confidence for you. Okay, now let's look at some of examples about myself. So this is actually the model observe what I'm doing on my computers. And you can see each of the box is basically the proposition and the confidence I have showed with you. So I was nervous or I'm still nervous about teaching CS 224N next quarter, the confidence 0.4.

**[00:20:15]** And then I wake up every day at a 5:00 a.m. 0.9 confidence. I'm very excited about retreat in general, also good confidence. So you can see that as I use my computers, the model is actually generating a lot of like propositions about me. Okay, and then what happened is that let's see I was working on my slides trying to make a slides and then I got this message.

**[00:20:41]** The message basically triggered the agent. Someone sent me a message asking me do you wear your slides? And the model knows that I'm on my PowerPoint and I was not making any progress. So it actually knows that some of my exciting research is around the general user model and then it pop up with this suggestion. This is the action here. It says that I dropped a message to your student Omar.

**[00:21:05]** If you send it, he will finish the talk slides for you. So this is actually very proactive if you reflect that where where like it knows me in a way that a lot of my talk slides are actually made up by my student. So instead of offering to make slides for me, it knows how I do stuff on my computer. So it proactively make this suggestion.

**[00:21:30]** One of the thing that I would recommend is that you can look at many of the inference boxes here and you will find something interesting or a Easter egg here. Okay, so let's look at the underlying methods. I'll first present to you like I think a lot of the proactive agent today basically leverage like prompting or different type of design. So let's see what it would look like.

**[00:21:54]** What the model does at each time step is actually doing inference. But in order to do inference, they need to let's say take a screenshot and then decide whether that's okay information to use. The model is going to as I said like make propositions about the user and maybe do some kind of retrieval. Remember our lecture on rag, doing some retrieval and combine them to see whether I want to revise any of my current propositions etc. And then throughout this process in a continuous fashion, you end up with a local user model.

**[00:22:32]** On top of that, you can actually build this kind of proactive agent. So this is actually one of the system we built called a Gumball. Now let's go back to the mixed initiative systems that I mentioned earlier. How many of you still remember Clippy or used? Okay. So it's a very interesting system earlier days that's actually largely inspired by this kind of mixed initiative system.

## 8. From propositions to predictions

**[00:23:01]** And I want to see that it's actually pretty ahead of its time. So I want to kind of show you some of the equations to see how could we actually use the same idea to build a proactive agent. Okay, so one of the very important design is when the agent should interrupt the user to offer the suggestion, right? So this is going to be a key design because this is where the proactivity is.

**[00:23:26]** So what we are doing is that basically at each determining or like each like critical moment, you need to make a prediction whether the agent should interrupt the user or not interrupt the user. So you are basically doing this kind of utility tradeoff here. So now let's flash out what that means. So for interrupting the user, we are going to define a probability called how confident the model think this suggestion or this action is going to be helpful or useful.

**[00:24:00]** We also define benefits. If this suggestion is useful, what's the benefit of finishing this useful suggestion for the user? And then you can also define what if the suggestion is not useful, but then you interrupt, what's the cost of false positive here? Not interrupting basically means that oh, if the suggestion is useful and you didn't do it, so what's the cost of mixed helpful suggestion?

**[00:24:26]** Now you can see that we basically turn this very kind of fuzzy problem into something we can actually quantify at each uh point. Um one thing I do want to mention is um so as I said this idea actually goes back to like really earlier days and in the last 10-ish years many researchers, systems, companies probably want to build the models to estimate that. So for the let's say parameter P tau here or B all of those are something that you need to have a separate model to do feature engineering to build it.

**[00:25:02]** So then when you combine everything together it's going to suffer from error cascade or a compound errors. Now today because you could have this kind of like local user model you can just ask your user model what is P tau here? What is B? What is like a manner CFP here? So you basically use a meta-ish model to get the parameters here. As the user model gets better you get a better estimation of your parameter.

**[00:25:31]** As your parameter get better you get a better user model. So this is actually versions become uh possible. So now let me show you some results. Uh so the first evaluation of general user model was performed uh six sorry 3,600 emails from 18 uh users. Um overall like if you ask people whether the inference uh accurate or not people think like in general it's pretty accurate.

**[00:26:02]** The collaboration basically stay as a little bit kind of conservative which is actually like okay because you want the models to only make a very confident um propositions about you and then you do not want them to be very kind of like uncalibrated.

## 9. Evaluating proactive suggestions

**[00:26:19]** Uh so this is only on the propositions. For the proactive agent um in this study uh five users try out the system for over a week and you can see that come I like the previous kind of like results and tables that I always show you. Here I'm telling you that we can also have a more qualitative approach to see how people use the system.

**[00:26:43]** Overall, I think people like it. I will show you some of the propositions. So participant one is struggling with fixing bugs in their research project. Participant three prioritizing communicating with their advisors over other people. So as the model sees what what are you doing on your computers, it actually gets to make inference about you. This is actually another kind of like a banker situation we have discovered.

**[00:27:10]** So this is a student who was I think I'm moving to Seattle for internship. And then they told us that it knew what our budget was, where we were moving, that I was worried about this move. It worked backward from our moving date, planned a schedule, and identified the moving services. And half of my conversation wasn't in English. So now like you can you can spend some time reflecting here.

**[00:27:39]** I think this is the potential power of proactive agent in a way that if it's a reactive agent, you need to tell them I need to move to Seattle. My budget is $2,000. Find me a flight. I want to move in this day and that day. And then you basically need to talk in English and then send it to AI, let's say. So there are a lot a lot of burdens a user needs to know.

**[00:28:03]** And the many of us probably do not have a super clear idea of what I need to prepare. But now if the model can actually figure it out in the background and then offer it as a suggestion, that's actually going to be probably like a magical moment. Okay, I will stop here. Any questions? >> Like the GUM has a >> Yeah, great question. So, the question is that like when the model made propositions about you, this is going back to the same classic challenge for memory where information may be out of date or information may conflict with each other.

**[00:28:53]** So, I think this is actually a core challenge as you pointed out. What the system does so far is that it only kind of remember what happened in the let's see last two weeks, three weeks, use it as a way and then it always updates the information. And then despite the different information may exist, it also have different confidence. So, you can actually store them even with more like contextual descriptors.

**[00:29:20]** So, you know that when I said I don't like ice cream on the day where when I was an adult versus like whatever, then you can differentiate them to some extent.

## 10. Context for situating memory

**[00:29:31]** So, context is going to play a huge role here to situate many of the propositions. But as I will show you later, this is actually a big challenge for for proactive agent because the memory needs to remember everything and the people are evolving. Your your preference are changing. Sometimes especially at the boundaries, it may not captured that very well. Okay. So, so so far I I shared a study where what we can learn about the person by really perceiving what they are doing on their computers and then try to use this mixed initiative systems to do the design.

**[00:30:12]** So, now let's ask a more specific question. Can we predict what a user would do next on their computer? I also want to kind of give you a disclaimer here that is not every proactive agent has an explicit prediction stage for which I'm going to talk about. Triggers and standing and other type of like goals work too. So, basically what I'm going to show you is if you think a prediction is going to be necessary for your proactive agent, how can we actually build this kind of next action prediction here?

**[00:30:46]** Because with a good next action prediction, it serves as a very kind of universal or generalizable approach that you do not need to write like specific rules like in previous agents. Okay, so again, since we are talking about like computer use and then actions that you are doing on your computer, so I'm going to show you like this is actually someone probably like watching videos and then they got a message from their advisors of like what's your research updates?

**[00:31:17]** And then the model is going to make a prediction of what the user is going to do next. And then what I'm going to show you is a system called long context next action prediction. It basically predicts exactly like in the next five minutes what this user is going to do. So let's go a little bit a concrete here. If you think about like this kind of next action prediction, like this is only one approach to kind of think about this.

**[00:31:48]** But basically what we want to do is to make some kind of forecast like what the user is going to do, what is something they are not going to do. Because if they were already on the trajectory to to correct the tuple, then you offer a suggestion that oh, I think you should fix this tuple. It's probably not going to be very useful and efficient because it's much faster for the user to fix the tuple themselves since they were about to do it like the next second.

**[00:32:14]** So here very formally you can imagine that in order to do next action prediction, we could just take the very classic framework where we give them some contexts and we want to predict some future events giving those recent contexts here. And then let's put them into some kind of like formulations. So here um you can define what is the past context window size you want to use.

## 11. Temporal prediction and timing

**[00:32:43]** Maybe you want to use the last two minutes or last five minutes. And then you can also predict uh the future, maybe next second, next three minutes, next one hour is going to be very very challenging. And then uh we basically want to learn a policy here that can help us make this kind of predictions. So this is a very kind of like high level formulation of next action prediction.

**[00:33:09]** Uh I'm going to show you a more like a modeling approach, but you can always also use like similar mindset to think about, oh what if I give some past context prompt to summarize what has happened and then let the model articulate or predict or anticipate what would happen for the specific user. Um so one of the key challenge here is that if I want to train like do fine tuning rather than just like a prompt optimization, uh we would need to get a lot of data.

**[00:33:39]** So uh here I'm showing you that actually when you observe someone uh how they are doing stuff on their computer, in addition to screenshots, you actually also have a lot of like keyboard activities, uh like whether they click something etc. So those information, raw clicks, scrolls can also be used. Um so what I'm going to show you next is uh we actually used a data set with like several hundred of users like screen recording themselves for over a month, and then we used the only 1,800 hours of screen use, but it's already like 1.9 million screenshots.

**[00:34:18]** So now we can actually train a model here. Um so the model we are going to show you is called a long context next action prediction. But before I show you the math, I want us to kind of reflect a little bit. So what should be some guiding principles when we think about building uh a model here? So if you think about next action prediction, new data basically should immediately inform what the user is going to do next.

**[00:34:47]** So we we are looking for something very fast here. If you just do like weight-based or latent learning, it's going to be quite quite slow. We know that in context learning is actually very fast. So the key design here is that what if we can train a policy to kind of maybe instead of doing everything, we retrieve some relevant past reasoning for a specific user and then use those as examples for our in context learning.

**[00:35:17]** So here is like a very high level idea. On the left, you can see the person was checking their emails and read a paper review here. And then what they have done basically serve as a context to let our models reason and then predict what would happen next. One last thing about the next action prediction is that you can make several guess about the future.

**[00:35:39]** And then as long as you wait for two seconds, one minute, you know what the user actually did. So you get your natural or like self-supervised label just by waiting here. And then you can assign different reward to see did the user actually do this or that. So you get your reward in this kind of self-supervised fashion.

## 12. Retrieval, inference and action steps

**[00:36:04]** Okay, so let's go a bit deeper. There are three steps that I want to show you. So as I mentioned, whenever we get a context, the model is actually going to do retrieval. They need to reason about what to retrieve. And then we can use what comes back to reason about the current situation. Finally, you you can use such reasoning to really just predict the next few actions.

**[00:36:33]** During the training, what you do is that you just wait and just wait and the watch for a few seconds. You know what the person actually did. And then you can look at that and your prediction to use that as a reward to score the prediction. And I think the best best scoring traces basically go back to the memory. Now this is actually how you make prediction like step by step.

**[00:36:58]** Uh so let's look at the results here. Um giving this kind of like a very sensitive data, sometimes model choices really matter. Either you need to host them in house or you need to have certain kind of ZDR in place. So on two models we have tried, you can see that LongNAP actually performs better than SFT or just doing few shot prompting. One very interesting thing I want to show you is that each of the curve here, since we are actually training a model for each user, you can also train a much bigger model on many users data.

**[00:37:32]** But here, if you train each model for each user, you can see that some people are actually very predictable while others are really really hard to predict. So it's actually a very interesting dynamics. So if you realize what the model is actually doing here, so you can see that it sometimes goes back to like a few days ago when they are making predictions for the current step.

**[00:37:57]** So it's it's leveraging this kind of retrieval in a very good fashion. Here I'm showing you like it's quite interesting to read how models reason about the users. So the top you can see it says that the users action suggest a habitual and possibly pattern behavior of completing surveys and managing their Yahoo mailbox. This could involve clicking next on survey to continue, possibly indicating the completion of a set of survey questions.

**[00:38:32]** And the second one, the user goes through a interactive map, view detailed the photos of house on the listing detail page. So as users do stuff, the model is actually extracting those information and then make predictions about what's happening. Okay, so that's about the prediction part. So as I mentioned, not every proactive agent needs to have an explicit prediction stage, but it's actually a very important part if you want to make a proactive agent more realistic.

**[00:39:06]** Any quick questions here before we move forward? Maybe this one first. >> Yeah, I have a question >> Yeah.

## 13. Dataset construction with participants

**[00:39:16]** >> I think there's some background stories about when you during the research used 20 people to collect the data and how did you design that? >> Yeah. So here the data set is called Screenomics. It's actually a effort at Stanford where they they tracked over 1,000 people for over a month. So there are a lot of this kind of like screen use data. So for us, we randomly sample like 20 users from it.

**[00:39:42]** It's a huge amount of data even just for a small number of users. >> Um I think maybe some prediction is objective, but maybe I don't like this kind of description because maybe it will hurt my emotions or something like that or I don't know because it's kind of very weird when someone describe everything your your your actions and I don't know whether if >> Yeah.

**[00:40:09]** I will I will talk about this kind of like influence on the user side like in in about 20 minutes. But I think it's true that if the model is literally just like describing everything in a way that that annoy the user, that's definitely not what the system builders want. So I I want to see there are two things. First is that this is literally going on in the back end of the model.

**[00:40:35]** So the vision is that you are going to have a local model. I'll talk about the local compute and on-device agent later. So people want agents to help them to do a lot of stuff, but then the key bottleneck today is that the the agent does not know you that well. If they only just look at your coding agent sessions, there's no way they know what kind of ask from you like.

**[00:40:56]** Uh so by giving more uh context, you gain more utility. By gaining more utility, you also get a more data exposed to some extent. So it's really um around like utility and privacy tradeoff to some extent. So this is one thing. Second is that just like a qualitative example I have. Um since like many people were doing the systems, uh people also shared that they start to know more about themselves.

**[00:41:25]** Um so I think there are definitely some interesting parts um as as you see what the model make inference about you. >> media where they are like profile So I was wondering how this relates to like social media recommender systems because it's kind of like just recommending your next action or what you prefer. >> Yeah, great question. So the question is that whether this has connections to recommendation systems and then user modeling etc. So as you can probably see um a lot of those actually related.

**[00:42:01]** So recommendation systems I would have viewed it as a like a earlier stage of user model. It's basically you have your let's say browsing history and I recommend what you would watch next for your movie. This is recommendation system. I have your TV watching history. I recommend which TV you are going to do next. I know your friend circle. I'm going to recommend who you should follow next.

**[00:42:26]** This is recommendation system. I think it's very similar. The only difference is that the context is different.

## 14. Beyond one-user recommendation systems

**[00:42:31]** So when you are doing recommendation system, you have one context, one model, one application, one context, one model, one application. Here with a lot of the proactive agent, this is what I mean by tradeoff. You basically could give a lot of context there. So when the model knows your shopping history and then your coding agent sessions, it knows more about you. And then the more you gave it to them, the more context you give to them, the more for realistic the user models would be.

**[00:43:03]** But then by the end of day it's definitely going to be a design. So like how much information we want to give, how much utility we want to get. So it's going to be a very interesting tradeoff. Here what I'm showing you is that if we just like take some seconds and forget about this really kind of realistic setting, what's the extreme you can go if you give a lot of context.

**[00:43:28]** But this is not suggesting that you should just use this for every single application. I think that's a great idea. So the question is that if we have better user models, can we use better user models or the perception prediction to create a better user simulators? I I think so because then you can build the simulators like more from a digital twin perspective. Now like it was really hard to know what I'm doing on my computer, but now you know that a typical process of how I would do coding is like this.

**[00:44:03]** So you actually know more about my workflow, how I would tap, etc. So I think that's definitely one way to think about the applications. I will move on and then we can go back to discussion. Okay, so I talk about this kind of different visions of how we could build a proactive agent. This is actually a very very hard topic. I think a lot of the questions we were talking about is actually around this kind of boundaries, right?

**[00:44:32]** What not to suggest contextual integrity, more context, better results, but also more context, more disclosure of information. How should we really think about that? From the technical side I think timing is also very critical. Like when the agent should chime in? If the agent basically just chat me every second, you are going to feel like this is annoying, like it just like suggest stuff all the time.

**[00:45:01]** But if they stay quiet the entire day, you also don't think that's useful because why are they not doing stuff for me? Uh relevance, um picking the right time and then you need to suggest stuff. What if the content is not good? Then you basically waste my time. Like think about the extreme where I'm already like very focused on my writing, but then there is something like urgent happens that's so high value.

**[00:45:27]** Even at that time the the model decided to interrupt me, I won't be annoyed because it's a really high value information. But if we pop up saying like, oh, there's a discount for ice cream, then that's probably This is probably the lecture with the most ice cream mentioned in history. Um so yeah, like you you can imagine that it's really about this kind of tradeoff.

## 15. Timing thresholds and user burden

**[00:45:49]** That's the thing that I want to share with you. Like it feels like many of those problems there recent there there isn't a magic threshold like here is good, there is bad. Um we will have a lot of design choices to make in the process. Okay, I'll show you a few kind of research methodologies in terms of how to think about the proactive agent evaluation.

**[00:46:13]** Uh so one thing you can think about is really from like a reward. We like maximization of certain objectives. So if we could define the prediction like I was making earlier, you have the environment information, you have what the action the user's activity, and then you can predict some of the future possible task to offer to users. And then we are going to define a reward.

**[00:46:39]** So for this user activities, what if I'm going to do next like PT here? And then what's my reward? A user going to tick that or a user is going to reject it? And then you can put them into a maximization process. So in this way you can score like proactive agent. So um I'll show you like a lot of researchers actually try to build a synthetic environment to do such assessment because it's actually really hard to do this with real data.

**[00:47:14]** Uh so here the authors use examples from real computer use to build some kind of simulated coding writing everyday task. And then they got a user agent, a user simulator to role play the person doing the work. And then the environment and gym basically turns their actions into events and then also keep track of what has happened. So the proactive agent will see those events and then basically offer help.

**[00:47:38]** So that's basically how you get some synthetic data. And then if the um simulate the user like a like a ticket action or accepts the agents basically just like do the certain actions in this environment gym and that will generate more events. If you repeat this loop you'll get a lot of training data points. So here they got around like 6,000 uh training events. So then they used a reward model here.

**[00:48:09]** Um basically they first get human annotators to judge whether they would accept uh the proposed help or not. And then uh their reward model learned to make similar judgment and scored like a 91.8 which is pretty good. Um so I think the key question is that does training on those synthetic data help? Uh I think uh here both open models actually improve. So if you look at some of the F1 score here uh from 60 to 67.

**[00:48:42]** Um I also want to let you pay attention to this column. This is the false alarm. Um so you can see that for Qwen here it drops from 56 to about 50. It looks impressive but uh that's basically like half of the time uh what the model offered actually rejected. This is already after fine tuned.

## 16. When should an agent intervene?

**[00:49:04]** So this is actually a very high number. It means that still like timing in the right time and offering the right support is actually not easy at all. So I just mentioned about like scoring the time. You can actually score both the time and the content here. So on timing wise you can ask when to assist. Is the current time step good? You can frame this as a classification task for each time point and then quantify accuracy, precision and recall.

**[00:49:37]** From a relevance perspective you can see like how to help. Then we are going to generate a contextual property content and then evaluate like the intention accuracy, the semantic similarity etc. So this basically turned this task into something we can actually quantify. So again like if you look at the results seems seems to be like pretty standard many numbers. One thing I do want to let you to contrast is that if you look at the one to assist those numbers are relative higher 60 70 ish.

**[00:50:15]** If you look at the how to assist this is actually relative lower like it's only I think the best performance is only like 38 percent. So it's really hard here. In this particular setup they use when someone opened the AI tool as a ground truth. But then you can imagine that it's actually really hard to tell whether the person would have welcomed the suggestion two minutes earlier, three minutes earlier or one minutes later.

**[00:50:44]** It's really hard to draw such boundary. So last I want to show you a case study. This is actually another system. It's a more proactive agent by putting everything together here. So this is a system called Coco. It basically like what you are doing on your computer, like for everything that I have shared with you, across apps over time, maybe for a few days. And then it also needs to decide like when static contacts is enough for it to offer help.

**[00:51:19]** Um the interesting thing I do want to mention for such a design is that there is this very interesting like a dual agent architecture. So you're basically going to divide the space into two. First is that you are going to have a observer agent. This is a always on agent on your local computer. Uh it learns to trigger proactive support. It learns to observe what has happened.

**[00:51:43]** It learns to have the user model etc. So this is the observer side, stays on a local agent. The execution agent will be triggered on demand. The execution agent could be something like on a server, things like that. So you basically have this kind of very clean separation. And whenever the execution agent does something, the user can interact with it and such feedback will be used to further improve the on-device observer agent.

**[00:52:15]** Um there are two learning signals that you can quickly leverage in this process. First, there are user reactions, whether users like it, uh not like it, whether they ignore it.

## 17. Learning from edits and feedback

**[00:52:28]** Uh sometimes people also make uh edits on top of the suggestions. So you can also use such added difference to learn about the user. Uh the other thing is that you can actually analyze the user's workflow. As user do their task, you can see that, oh this is when they are super focused, so they do not want any kind of um uh like chime in.

**[00:52:50]** Here is when they are pretty stuck. They may need some help. So the model actually analyze the workflow and then offer help. Um so 10 people used the Coco for a week and then on this particular study is proxy for what is good timing. You can see that the F1 score jump from 0.2 to 0.5 which is actually pretty big improvement. So the left side is actually a visualization.

**[00:53:18]** So Coco just like look at you what you are doing on your computer and sometimes you are maybe working on a document. They are going to decide whether they want to help you. Depends on how you interact with it. On day two, on day two, day three they basically use such interaction to improve the interaction. Okay, so I think so far we look at what our agent can do if it has more contacts.

**[00:53:47]** We also talk about like some of the evaluation of proactivity. The next part I'm going to go back to many of the questions people have to see what we are comfortable comfortable like lighting the sea and what we are comfortable of lighting to use. So more from this kind of user interaction aspect. Okay, so I want to share you a quote. One of the users said if I didn't know and trust you, I would never install this thing.

**[00:54:18]** So this actually happened to one of the studies that I mentioned to you. And I think like there is always this kind of very interesting like paradox. You give model more information it knows more about you and become more useful for you. But then in the process there is also a lot of exposure of your personal data. There actually has been some kind of frameworks we can think about.

**[00:54:41]** So one of the framework is called privacy as a contextual integrity. Some information are okay to use for some audience. Certain kind of information is just never okay to use. So information flow is actually very contextualized. So you can use such kind of contextualized privacy to do audit to not observe something, to not use certain kind of information, to not output a certain type of uh evidence.

**[00:55:11]** So this is this needs to be something very contextualized. Uh so this is actually a example happened a few days ago on on X. Uh as you can see um this is news. A personal agent was trying to suggest something for a user and uh it turns out that this is definitely not a great suggestion and they actually lead to a lot a lot of debate and discussions online which you can check out.

## 18. Privacy and contextual integrity

**[00:55:42]** Um so whenever people think about the proactive agent, I think uh there are a lot of issues. Uh contextual privacy. Um information flows. Some information may be okay for my parents to know but not okay for my classmates to know. Um when you have this kind of always on observation, your screen, your messages, your calendar, your location, many of those information may be used. How should we think about that?

**[00:56:10]** There are also this kind of bystander data where uh it's not only just about you on Slack. You are talking to your friends. So even you give consent of what is okay, your friends, other meeting participants on your meeting uh video call, do they need to give consent? Sensitive inference. Um if the model knows that a certain scenes are going on with your health, with your finances, should it help you?

**[00:56:36]** Uh what's what's the boundary here? And uh last uh lecture we talk about like safety and risk. So you can also imagine that there may be like like malicious or like unprompted disclosure. There may be different type of injections, uh wrong audience, wrong recipient. Like this is definitely a situation of like wrong audience or wrong recipient here. So a lot of issues. But just like many other AI technology and advances we have, uh we need to look at this from like how can we actually use them by taking care of their strengths and also limitations to develop better mitigations so we can enjoy this kind of technology um in some ways.

**[00:57:25]** Um so I'll briefly share with you some kind of different aspects here. Um so I talk about privacy is really hard. It's contextualized, but you can also do this kind of contextual integrity check to audit the information flow. If you worry about this kind of always on observation, you can have very minimal information capture. You can use on device local capture where the data and information only belongs to you.

**[00:57:54]** If you like um worry about the bystander data, there has been a lot of like third party kind of data removal stuff you can work on. Uh sensitive inference, maybe this is something we can give the control back to users. User can opt in, opt out sensitive topic inference. Uh unprompted disclosure. Uh maybe this is something you want to reach out to user for confirmation before you share it.

**[00:58:21]** Prompt injection and then I think we talk about different mitigations last class. So you can see that it's not like because of this issue we will not be able to use it. I think of the um right side to think about is for certain kind of issues, what are some mitigations? Where could we draw the boundary? Um so in the next two minutes, I want to quickly share you like one such thing.

**[00:58:46]** We already look at this from an on device perspective. So the Coco system I mentioned actually is run on DGX Spark and then basically you can really set it up on this kind of like on device local compute fashion to enable this deep personalization.

## 19. Local observers and open problems

**[00:59:00]** Only the observer agent is local and then very powerful execution agent, you can still use like external APIs or other type of models. Uh so here you can see that the first token actually comes sooner and then the model can reuse more of its earlier calculations. Um to kind of like going a little bit deeper into the agentic system stack here. Um so this kind of like a separation that I mentioned like a local on-device observer and then external execution agent.

**[00:59:34]** Uh you can actually set it up in a very efficient way. I think both definitely need a GPU, but then you can see that the execution manager can actually switch in between the two. And then during inference the memory manager can actually move training state to kind of like host memory and then bring it back when training kind of resumes. Um so this kind of separation is actually a very good way to think about how to balance this kind of um like on-device versus always-on observation.

**[01:00:09]** So just to kind of recap I think we basically talk about the proactive agent. Um this is a new topic, very exciting to some extent. And also suffer from a lot of other issues. Um I think this is also the right way to kind of like think about what we can do with it. And a really good way to like connect a lot of the topics we have covered in this course.

**[01:00:36]** And I want to end with you um end uh with some kind of like open questions here. Uh what is the right time for proactively interrupting? How do we know when the whether the help is useful? What should the agent keep, forget, or never use? How does it take action safely for us? Is always-on really affordable and for whom? We didn't go deep into like the memory, the battery, a lot of the hardware topics today.

**[01:01:07]** But then if you think about this, if in the future we are going to have this kind of proactive personal Is this really affordable and how can we make it more affordable? Um, whose agent is it? Uh, a platform's agent may carry certain incentives like engagement or purchase. So when we use different type of agents or when we build different type of agents, those are all the design questions.

**[01:01:36]** Okay, the bystander effect is that um if you think about like other people in your chats, calendars, screen use, they are also observed. So there needs to be some way for us to think about this. Okay, um so I think that basically bring us to the end of today's lecture and also to the end of CS 329Z. Uh, I want to say congrats on finishing and then thank you for being part of the class.

---

[返回课程索引](README.md) · [中文译文](L16-Proactive-AI-Agents.zh.md) · [精华版](L16-Proactive-AI-Agents.essence.md)
