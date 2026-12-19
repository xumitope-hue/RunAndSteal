![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/1bfd15d1f53515f6d1223a32ecc91712def537ff7ace209c96ea7b3879ad5e02.jpg)



Figure 21.4 Producer/ consumer processes sharing a circular buffer


In some cases, for new systems, you may be able to follow a fairly abstract approach where you start with the stimuli and associated processing, and decide on the hardware and execution platforms late in the process. In other cases, the choice of hardware and operating system is made before the software design starts. You then have to design the software to take account of the constraints imposed by the system hardware. 

Processes in a real-time system have to be coordinated and share information. Process coordination mechanisms ensure mutual exclusion to shared resources. When one process is modifying a shared resource, other processes should not be able to change that resource. Mechanisms for ensuring mutual exclusion include semaphores, monitors, and critical regions. These process synchronization mechanisms are described in most operating system books (Silberschaltz, Galvin, and Gagne 2013; Stallings 2014). 

When designing the information exchange between processes, you have to take into account that these processes may be running at different speeds. One process is producing information, and the other process is consuming that information. If the producer is running faster than the consumer, new information could overwrite a previously read information item before the consumer process has read the original information. If the consumer process is running faster than the producer process, the same item could be read twice. 

To avoid this problem, you should implement information exchange using a shared buffer and use mutual exclusion mechanisms to control access to that buffer. This means that information can’t be overwritten before it has been read and that information cannot be read twice. Figure 21.4 illustrates the organization of a shared buffer. This is usually implemented as a circular queue, using a list data structure. Mismatches in speed between the producer and consumer processes can be accommodated without having to delay process execution. 

The producer process always enters data in the buffer location at the end of the queue (represented as v10 in Figure 21.4). The consumer process always retrieves information from the head of the queue (represented as v1 in Figure 21.4). After the consumer process has retrieved the information, the tail of the queue is adjusted to point at the next item (v2). After the producer process has added information, the tail of the queue is adjusted to point at the next free slot in the queue. 

Obviously, it is important to ensure that the producer and consumer process do not attempt to access the same item at the same time (i.e., when Head = Tail). If they do, the value of the item is unpredictable. The system also has to ensure that the producer process does not add items to a full buffer and that the consumer process does not try to take items from an empty buffer. 

To do this, you implement the circular buffer as a process with Get and Put operations to access the buffer. The Put operation is called by the producer process and the Get operation by the consumer process. Synchronization primitives, such as semaphores or critical regions, are used to ensure that the operation of Get and Put are synchronized, so that they don’t access the same location simultaneously. If the buffer is full, the Put process has to wait until a slot is free; if the buffer is empty, the Get process has to wait until an entry has been made. 

Once you have chosen the execution platform for the system, designed a process architecture, and decided on a scheduling policy, you have to check that the system will meet its timing requirements. You can perform this check through static analysis of the system using knowledge of the timing behavior of components, or through simulation. This analysis may reveal that the system will not perform adequately. The process architecture, the scheduling policy, the execution platform, or all of these may then have to be redesigned to improve the performance of the system. 

Timing constraints or other requirements may sometimes mean that it is best to implement some system functions, such as signal processing, in hardware. Modern hardware components, such as FPGAs (field-programmable gate arrays), are flexible and can be adapted to different functions. Hardware components deliver much better performance than the equivalent software. System processing bottlenecks can be identified and replaced by hardware, thus avoiding expensive software optimization. 

## 21.1.1 Real-time system modeling

The events that a real-time system must react to often cause the system to move from one state to another. For this reason, state models, which I introduced in Chapter 5, are used to describe real-time systems. A state model of a system assumes that, at any time, the system is in one of a number of possible states. When a stimulus is received, this may cause a transition to a different state. For example, a system controlling a valve may move from a state “Valve open” to a state “Valve closed” when an operator command (the stimulus) is received. 

State models are an integral part of real-time system design methods. The UML supports the development of state models based on Statecharts (Harel 1987, 1988). Statecharts are formal state machine models that support hierarchical states, so that groups of states can be considered as a single entity. Douglass discusses the use of the UML in real-time systems development (Douglass 1999). 

I have already illustrated this approach to system modeling in Chapter 5 where I used an example of a model of a simple microwave oven. Figure 21.5 is another example of a state model that shows the operation of a fuel delivery software system embedded in a petrol (gas) pump. The rounded rectangles represent system states, and the arrows represent stimuli that force a transition from one state to another. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/d20e52460feede4b737a6cfa0250716af6e7f9faa4790d4006626f5853db4a49.jpg)



Figure 21.5 State machine model of a petrol (gas) pump


The names chosen in the state machine diagram are descriptive. The associated information indicates actions taken by the system actuators or information that is displayed. Notice that this system never terminates but idles in a waiting state when the pump is not operating. 

The fuel delivery system is designed to allow unattended operation, with the following sequence of actions: 

1. The buyer inserts a credit card into a card reader built into the pump. This causes a transition to a Reading state where the card details are read and the buyer is then asked to remove the card. 

2. Removal of the card triggers a transition to a Validating state where the card is validated. 

3. If the card is valid, the system initializes the pump and, when the fuel hose is removed from its holster, transitions to the Delivering state, where is ready to deliver fuel. Activating the trigger on the nozzle causes fuel to be pumped; this stops when the trigger is released (for simplicity, I have ignored the pressure switch that is designed to stop fuel spillage). 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/dfcf76aa632014e21fabe329d5e972369da242c80069007172965ca43605f885.jpg)


## Real-time Java

The Java programming language has been modified to make it suitable for real-time systems development. These modifications include asynchronous communications, the addition of time, including absolute and relative time, a new thread model where threads cannot be interrupted by garbage collection, and a new memory management model that avoids the unpredictable delays that can result from garbage collection. 

http://software-engineering-book.com/web/real-time-java/ 

4. After the fuel delivery is complete and the buyer has replaced the hose in its holster, the system moves to a Paying state where the user’s account is debited. 

5. After payment, the pump software returns to the Waiting state. 

State models are used in model-driven engineering, which I discussed in Chapter 5, to define the operation of a system. They can be transformed automatically or semiautomatically to an executable program. 

## 21.1.2 Real-time programming

Programming languages for real-time systems development have to include facilities to access system hardware, and it should be possible to predict the timing of particular operations in these languages. Hard real-time systems, running on limited hardware, are still sometimes programmed in assembly language so that tight deadlines can be met. Systems programming languages, such as C, which allow efficient code to be generated, are widely used. 

The advantage of using a systems programming language like C is that it allows the development of efficient programs. However, these languages do not include constructs to support concurrency or the management of shared resources. Concurrency and resource management are implemented through calls to primitives provided by the real-time operating system for mutual exclusion. Because the compiler cannot check these calls, programming errors are more likely. Programs are also often more difficult to understand because the language does not include realtime features. As well as understanding the program, the reader also has to know how real-time support is provided using system calls. 

Because real-time systems must meet their timing constraints, you may not be able to use object-oriented development for hard real-time systems. Object-oriented development involves hiding data representations and accessing attribute values through operations defined with the object. There is a significant performance overhead in object-oriented systems because extra code is required to mediate access to attributes and handle calls to operations. The consequent loss of performance may make it impossible to meet real-time deadlines. 

A version of Java has been developed for embedded systems development (Burns and Wellings 2009; Bruno and Bollella 2009). This language includes a modified thread mechanism, which allows threads to be specified that will not be interrupted by the language garbage collection mechanism. Asynchronous event handling and timing specification has also been included. However, at the time of writing, this specification has mostly been used on platforms that have significant processor and memory capacity (e.g., a cell phone) rather than simpler embedded systems, with more limited resources. These systems are still usually implemented in C. 

## 21.2 	 Architectural patterns for real-time software

Architectural patterns are abstract, stylized descriptions of good design practice. They capture knowledge about the organization of system architectures, when these architectures should be used, and their advantages and disadvantages. You use an architectural pattern to understand an architecture and as starting point for creating your own, specific architectural design. 

The difference between real-time and interactive software means that there are distinct architectural patterns for real-time embedded systems. Real-time systems patterns are process-oriented rather than object- or component-oriented. In this section, I discuss three real-time architectural patterns that are commonly used: 

1. Observe and React This pattern is used when a set of sensors are routinely monitored and displayed. When the sensors show that some event has occurred (e.g., an incoming call on a cell phone), the system reacts by initiating a process to handle that event. 

2. Environmental Control This pattern is used when a system includes sensors, which provide information about the environment and actuators that can change the environment. In response to environmental changes detected by the sensor, control signals are sent to the system actuators. 

3. Process Pipeline This pattern is used when data has to be transformed from one representation to another before it can be processed. The transformation is implemented as a sequence of processing steps, which may be carried out concurrently. This allows for very fast data processing, because a separate core or processor can execute each transformation. 

These patterns can of course be combined, and you will often see more than one of them in a single system. For example, when the Environmental Control pattern is used, it is very common for the actuators to be monitored using the Observe and React pattern. In the event of an actuator failure, the system may react by displaying a warning message, shutting down the actuator, switching in a backup system, and so forth. 

The patterns that I cover are architectural patterns that describe the overall structure of an embedded system. Douglass (Douglass 2002) describes lower-level, realtime design patterns that support more detailed design decision making. These patterns include design patterns for execution control, communications, resource allocation, and safety and reliability. 


Figure 21.6 The Observe and React pattern


<table><tr><td>Name</td><td>Observe and React</td></tr><tr><td>Description</td><td>The input values of a set of sensors of the same types are collected and analyzed. These values are displayed in some way. If the sensor values indicate that some exceptional condition has arisen, then actions are initiated to draw the operator&#x27;s attention to that value and, if necessary, take actions in response to the exceptional value.</td></tr><tr><td>Stimuli</td><td>Values from sensors attached to the system.</td></tr><tr><td>Responses</td><td>Outputs to display, alarm triggers, signals to reacting systems.</td></tr><tr><td>Processes</td><td>Observer, Analysis, Display, Alarm, Reactor.</td></tr><tr><td>Used in</td><td>Monitoring systems, alarm systems.</td></tr></table>


Figure 21.7 The Observe and React process structure 


![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/316f63cd1f67305697880524bbe22abc6c53c95543e3e21fb59f367e96a930f7.jpg)


These architectural patterns should be the starting point for an embedded systems design; however, they are not design templates. If you use them as such, you will probably end up with an inefficient process architecture. You have to optimize the process structure to ensure that you do not have too many processes. You also should ensure that there is a clear correspondence between the processes and the sensors and actuators in the system. 

## 21.2.1 Observe and react

Monitoring systems are an important class of embedded real-time systems. A monitoring system examines its environment through a set of sensors and usually displays the state of the environment in some way. This could be on a built-in screen, on special-purpose instrument displays, or on a remote display. If the system detects some exceptional event or sensor state, the monitoring system takes some action. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/058073cfec67d87c482e71978fa7273ba1ce669b9de046e6030a4c796b4180c6.jpg)



Figure 21.8 The process structure of a burglar alarm system


This often involves raising an alarm to draw an operator’s attention to the event. Sometimes the system may initiate some other preventative action, such as shutting down the system to preserve it from damage. 

The Observe and React pattern (Figures 21.6 and 21.7) is commonly used in monitoring systems. The values of sensors are observed, and the system initiates actions that depend on these sensor values. Monitoring systems may be composed of several instantiations of the Observe and React pattern, one for each type of sensor in the system. Depending on the system requirements, you may then optimize the design by combining processes (e.g., you may use a single display process to display the information from all of the different types of sensor). 

As an example of the use of this pattern, consider the design of a burglar alarm system to be installed in an office building: 

A software system is to be implemented as part of a burglar alarm system for commercial buildings. This uses several different types of sensors. These sensors include movement detectors in individual rooms, door sensors that detect corridor doors opening, and window sensors on ground-floor windows that can detect when a window has been opened. 

When a sensor detects the presence of an intruder, the system automatically calls the local police and, using a voice synthesizer, reports the location of the alarm. It switches on lights in the rooms around the active sensor and sets off an audible alarm. The sensor system is normally powered by mains power but is equipped with a battery backup. Power loss is detected using a separate power circuit monitor that monitors the mains voltage. If a voltage drop is detected, the system assumes that intruders have interrupted the power supply, so an alarm is raised. 

A process architecture for the alarm system is shown in Figure 21.8. The arrows represent signals sent from one process to another. This system is a “soft” real-time system that does not have stringent timing requirements. The sensors only need to detect the presence of people rather than high-speed events, so they only need to be polled 2 or 3 times per second. I cover the timing requirements for this system in Section 21.3. 

<table><tr><td>Name</td><td>Environmental Control</td></tr><tr><td>Description</td><td>The system analyzes information from a set of sensors that collect data from the system&#x27;s environment. Further information may also be collected on the state of the actuators that are connected to the system. Based on the data from the sensors and actuators, control signals are sent to the actuators, which then cause changes to the system&#x27;s environment. Information about the sensor values and the state of the actuators may be displayed.</td></tr><tr><td>Stimuli</td><td>Values from sensors attached to the system and the state of the system actuators.</td></tr><tr><td>Responses</td><td>Control signals to actuators display information.</td></tr><tr><td>Processes</td><td>Monitor, Control, Display, Actuator driver, Actuator monitor.</td></tr><tr><td>Used in</td><td>Control systems.</td></tr></table>


Figure 21.9 The Environmental Control pattern



Figure 21.10 The Environmental Control process structure


![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/e7230d22005dcc99e6bb4f3efe6b7d56c7ec9fd3d5124537d60a6b06d71b3bc7.jpg)


I have already introduced the stimuli and responses in this alarm system in Figure 21.1. These responses are used as a starting point for the system design. The Observe and React pattern is used in this design. There are observer processes associated with each type of sensor and reactor processes for each type of reaction. A single analysis process checks the data from all of the sensors. The display processes in the pattern are combined into a single display process. 

## 21.2.2 Environmental Control

The most widespread use of real-time embedded software is in control systems. In these systems, the software controls the operation of equipment, based on stimuli 

Figure 21.11 Control system architecture for an anti-skid braking system 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/dd46361aa02b7a49dc496648452f8c27558696658497faa2d56d12532bfe74f5.jpg)


from the equipment’s environment. For example, an anti-skid braking system in a car monitors the car’s wheels and brake system (the system’s environment). It looks for signs that the wheels are skidding when brake pressure is applied. If this is the case, the system adjusts the brake pressure to stop the wheels locking and reduce the likelihood of a skid. 

Control systems may make use of the Environmental Control pattern, which is a general control pattern that includes sensor and actuator processes. This pattern is described in Figure 21.9, with the process architecture shown in Figure 21.10. A variant of this pattern leaves out the display process. This variant is used in situations where user intervention is not required or where the rate of control is so high that a display would not be meaningful. 

This pattern can be the basis for a control system design with an instantiation of the Environmental Control pattern for each actuator (or actuator type) being controlled. You then optimize the design to reduce the number of processes. For example, you may combine actuator monitoring and actuator control processes, or you may have a single monitoring and control process for several actuators. The optimizations that you choose depend on the timing requirements. You may need to monitor sensors more frequently than you send control signals, in which case it may be impractical to combine control and monitoring processes. There may also be direct feedback between the actuator control and the actuator monitoring process. This allows fine-grain control decisions to be made by the actuator control process. 

You can see how this pattern is used in Figure 21.11, which shows an example of a controller for a car braking system. The starting point for the design is associating an instance of the pattern with each actuator type in the system. In this case, there are four actuators, with each controlling the brake on one wheel. The individual sensor processes are combined into a single wheel-monitoring process that monitors the sensors on all 

Figure 21.13 Process Pipeline process structure 

<table><tr><td>Name</td><td>Process Pipeline</td></tr><tr><td>Description</td><td>A pipeline of processes is set up with data moving in sequence from one end of the pipeline to another. The processes are often linked by synchronized buffers to allow the producer and consumer processes to run at different speeds. The culmination of a pipeline may be display or data storage, or the pipeline may terminate in an actuator.</td></tr><tr><td>Stimuli</td><td>Input values from the environment or some other process</td></tr><tr><td>Responses</td><td>Output values to the environment or a shared buffer</td></tr><tr><td>Processes</td><td>Producer, Buffer, Consumer</td></tr><tr><td>Used in</td><td>Data acquisition systems, multi-media systems</td></tr></table>

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/a33f1cdfc8f040b990ebefdc3bdd2e32d01aad58b07700599e8871c4961de82d.jpg)


wheels. This monitors the state of each wheel to check if the wheel is turning or locked. A separate process monitors the pressure on the brake pedal exerted by the car driver. 

The system includes an anti-skid feature, which is triggered if the sensors indicate that a wheel is locked when the brake has been applied. This means that there is insufficient friction between the road and the tire; in other words, the car is skidding. If the wheel is locked, the driver cannot steer that wheel. To counteract this effect, the system sends a rapid sequence of on/off signals to the brake on that wheel, which allows the wheel to turn and control to be regained. 

The Wheel monitor process monitors whether or not each wheel is turning. If a wheel is skidding (not turning), it informs the Analysis process. This then signals the processes associated with the wheels that are skidding to initiate anti-skid braking. 

## 21.2.3 Process pipeline

Many real-time systems are concerned with collecting analog data from the system’s environment. They then digitize that data for analysis and processing by the system. The system may also convert digital data to analog data, which it then sends to its environment. For example, a software radio accepts incoming packets of digital data representing the radio transmission and transforms the data into a sound signal that people can listen to. 

The data processing involved in many of these systems has to be carried out very quickly. Otherwise, incoming data may be lost and outgoing signals may be broken up because essential information is missing. The Process Pipeline pattern makes this rapid processing possible by breaking down the required data processing into a sequence of separate transformations. Each of these transformations is implemented by an independent process. This architecture is efficient for systems that use multiple processors or multicore processors. Each process in the pipeline can be associated with a separate processor or core, so that the processing steps can be carried out in parallel. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/5d9e3d4b0bf22b6b0632dbe466a9e035c561fcc895b8418e37a8b3c33761ceb6.jpg)



Figure 21.14 Neutron flux data acquisition


Figure 21.12 is a brief description of the data pipeline pattern, and Figure 21.13 shows the process architecture for this pattern. Notice that the processes involved produce and consume information. The processes exchange information using synchronized buffers, as I explained in Section 21.1. Producer and consumer processes can thereby operate at different speeds without data losses. 

An example of a system that may use a process pipeline is a high-speed data acquisition system. Data acquisition systems collect data from sensors for subsequent processing and analysis. These systems are used in situations where the sensors are collecting large volumes of data from the system’s environment and it isn’t possible or necessary to process that data in real time. Rather, it is collected and stored for later analysis. Data acquisition systems are often used in scientific experiments and process control systems where physical processes, such as chemical reactions, are very rapid. In these systems, the sensors may be generating data very quickly, and the data acquisition system has to ensure that a sensor reading is collected before the sensor value changes. 

Figure 21.14 is a simplified model of a data acquisition system that might be part of the control software in a nuclear reactor. This system collects data from sensors monitoring the neutron flux (the density of neutrons) in the reactor. The sensor data is placed in a buffer from which it is extracted and processed. The average flux level is displayed on an operator’s display and stored for future processing. 

## 21.3 	 Timing analysis

As I discussed in the introduction to this chapter, the correctness of a real-time system depends not just on the correctness of its outputs but also on the time at which these outputs were produced. Therefore, timing analysis is an important activity in the embedded, real-time software development process. In such an analysis, you calculate how often each process in the system must be executed to ensure that all inputs are processed and all system responses are produced in a timely way. The results of the timing analysis are used to decide how frequently each process should execute and how these processes should be scheduled by the real-time operating system. 

Timing analysis for real-time systems is particularly difficult when the system has to deal with a mixture of periodic and aperiodic stimuli and responses. Because aperiodic stimuli are unpredictable, you have to make assumptions about the probability of these stimuli occurring and therefore requiring service at any particular time. These assumptions may be incorrect, and system performance after delivery may not be adequate. Cooling’s book (Cooling 2003) discusses techniques for real-time system performance analysis that takes aperiodic events into account. 

As computers have become faster, it has become possible in many systems to design using only periodic stimuli. When processors were slow, aperiodic stimuli had to be used to ensure that critical events were processed before their deadline, as delays in processing usually involved some loss to the system. For example, the failure of a power supply in an embedded system may mean that the system has to shut down attached equipment in a controlled way, within a very short time (say 50 milliseconds). This could be implemented as a “power fail” interrupt. However, it can also be implemented using a periodic process that runs frequently and checks the power. As long as the time between process invocations is short, there is still time to perform a controlled shutdown of the system before the lack of power causes damage. For this reason, I only discuss timing issues for periodic processes. 

When you are analyzing the timing requirements of embedded real-time systems and designing systems to meet these requirements, you have to consider three key factors: 

1. Deadlines The times by which stimuli must be processed and some response produced by the system. If the system does not meet a deadline, then, if it is a hard real-time system, this is a system failure; in a soft real-time system, it results in degraded system service. 

2. Frequency The number of times per second that a process must execute so that you are confident that it can always meet its deadlines. 

3. Execution time The time required to process a stimulus and produce a response. Execution time is not always the same because of the conditional execution of code, delays waiting for other processes, and so on. Therefore, you may have to consider both the average execution time of a process and the worst-case execution time for that process. The worst-case execution time is the maximum time that the process takes to execute. In a hard real-time system, you may have to make assumptions based on the worst-case execution time to ensure that deadlines are not missed. In soft real-time systems, you can base your calculations on the average execution time. 

To continue the example of a power supply failure, let’s calculate the worstcase execution time for a process that switches equipment power from mains 

Voltage 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/8ed83428bcefdd257174250e6a5c3041772e48c5c5ed09800c74b784d643e49b.jpg)



Figure 21.15 Power failure timing analysis


power to a battery backup. Figure 21.15 presents a timeline showing the events in the system: 

1. Assume that, after a mains power failure event, it takes 50 milliseconds (ms) for the supplied voltage to drop to a level where the equipment may be damaged. The battery backup must therefore be activated and in operation within 50 ms. Usually, you allow for a margin of error, so you should set a shorter deadline of 40 ms because of physical variations in the equipment. This means that all equipment must be running on the battery backup power sup ply within 40 ms. 

2. However, the battery backup system cannot be instantaneously activated. It takes 16 ms from starting the backup power supply to the supply being fully operational. This means that the time available to detect the power failure and start the battery backup system is 24 ms. 

3. There is a process that is scheduled to run 250 times per second, that is, every 4 ms. This process assumes that there is a power supply problem if a significant drop in voltage occurs between readings and is sustained for three readings. This time is allowed so that temporary fluctuations do not cause a switch to the battery backup system. 

4. In the above timeline, the power fails immediately after a reading has been taken. Therefore, reading R1 is the start reading for the power fail check. The voltage continues to drop for readings R2–R4, so a power failure is assumed. This is the worst possible case, where a power failure event occurs immediately after a sensor check, so 16 ms have elapsed since that event. 

5. At this stage, the process that switches to the battery backup is started. Because the battery backup takes 16 ms to become operational, the worst-case execution time for this process is 8 ms, so that the 40 ms deadline can be reached. 

<table><tr><td>Stimulus/Response</td><td>Timing requirements</td></tr><tr><td>Audible alarm</td><td>The audible alarm should be switched on within half a second of an alarm being raised by a sensor.</td></tr><tr><td>Communications</td><td>The call to the police should be started within 2 seconds of an alarm being raised by a sensor.</td></tr><tr><td>Door alarm</td><td>Each door alarm should be polled twice per second.</td></tr><tr><td>Lights switch</td><td>The lights should be switched on within half a second of an alarm being raised by a sensor.</td></tr><tr><td>Movement detector</td><td>Each movement detector should be polled twice per second.</td></tr><tr><td>Power failure</td><td>The switch to backup power must be completed within a deadline of 50 ms.</td></tr><tr><td>Voice synthesizer</td><td>A synthesized message should be available within 2 seconds of an alarm being raised by a sensor.</td></tr><tr><td>Window alarm</td><td>Each window alarm should be polled twice per second.</td></tr></table>


Figure 21.16 Timing requirements for the burglar alarm system


The starting point for timing analysis in a real-time system is the timing requirements, which should set out the deadlines for each required response in the system. Figure 21.16 shows possible timing requirements for the office building burglar alarm system discussed in Section 21.2.1. To simplify this example, let us ignore stimuli generated by system testing procedures and external signals to reset the system in the event of a false alarm. This means there are only two types of stimulus processed by the system: 

1. Power failure is detected by observing a voltage drop of more than 20%. The required response is to switch the circuit to backup power by signaling an electronic power-switching device that switches the mains power to battery backup. 

2. Intruder alarm is a stimulus generated by one of the system sensors. The response to this stimulus is to compute the room number of the active sensor, set up a call to the police, initiate the voice synthesizer to manage the call, and switch on the audible intruder alarm and building lights in the area. 

As shown in Figure 21.16, you should list the timing constraints for each class of sensor separately, even when (as in this case) they are the same. By considering them separately, you leave scope for future change and make it easier to compute the number of times the controlling process has to be executed each second. 

Allocating the system functions to concurrent processes is the next design stage. Four types of sensors must be polled periodically, each with an associated process: the voltage sensor, door sensors, window sensors, and movement detectors. Normally, the processes associated with the sensor will execute very quickly as all they are doing is checking whether or not a sensor has changed its status (e.g., from off to on). It is reasonable to assume that the execution time to check and assess the state of one sensor is less than 1 millisecond. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/aefaaf437525855e542b66999d4368d3e19186acc871e984bb9bad00b83a1259.jpg)



Figure 21.17 Alarm process timing


To ensure that you meet the deadlines defined by the timing requirements, you then have to decide how frequently the related processes have to run and how many sensors should be examined during each execution of the process. There are obvious trade-offs here between frequency and execution time: 

1. The deadline for detecting a change of state is 0.25 second, which means that each sensor has to be checked 4 times per second. If you examine one sensor during each process execution, then if there are N sensors of a particular type, you must schedule the process 4N times per second to ensure that all sensors are checked within the deadline. 

2. If you examine four sensors, say, during each process execution, then the execution time is increased to about 4 ms, but you need only run the process N times/ second to meet the timing requirement. 

In this case, because the system requirements define actions when two or more sensors are positive, the best strategy is to examine sensors in groups, with groups based on the physical proximity of the sensors. If an intruder has entered the building, then it will probably be adjacent sensors that are positive. 

When you have completed the timing analysis, you may then annotate the process model with information about frequency of execution and their expected execution time (see Figure 21.17). Here, periodic processes are annotated with their frequency, processes that are started in response to a stimulus are annotated with R, and the testing process is a background process, annotated with B. This background process only runs when processor time is available. In general, it is simpler to design a system so that there are a small number of process frequencies. The execution times represent the required worst-case execution times of the processes. 

The final step in the design process is to design a scheduling system that will ensure that a process will always be scheduled to meet its deadlines. You can only do this if you know the scheduling approaches that are supported by the real-time operating system (OS) used (Burns and Wellings 2009). The scheduler in the real-time OS allocates a process to a processor for a given amount of time. The time can be fixed, or it may vary depending on the priority of the process. 

In allocating process priorities, you have to consider the deadlines of each process so that processes with short deadlines receive processor time to meet these deadlines. For example, the voltage monitor process in the burglar alarm needs to be scheduled so that voltage drops can be detected and a switch made to backup power before the system fails. This should therefore have a higher priority than the processes that check sensor values, as these have fairly relaxed deadlines compared to their expected execution time. 

## 21.4 	 Real-time operating systems

The execution platform for most application systems is an operating system that manages shared resources and provides features such as a file system and runtime process management. However, the extensive functionality in a conventional operating system takes up a great deal of space and slows down the operation of programs. Furthermore, the process management features in the system may not be designed to allow fine-grain control over the scheduling of processes. 

For these reasons, standard operating systems, such as Linux and Windows, are not normally used as the execution platform for real-time systems. Very simple embedded systems may be implemented as “bare metal” systems. The systems provide their own execution support and so include system startup and shutdown, process and resource management, and process scheduling. More commonly, however, embedded applications are built on top of a real-time operating system (RTOS), which is an efficient operating system that offers the features needed by real-time systems. Examples of RTOS are Windows Embedded Compact, VxWorks, and RTLinux. 

A real-time operating system manages processes and resource allocation for a real-time system. It starts and stops processes so that stimuli can be handled, and it allocates memory and processor resources. The components of an RTOS (Figure 21.18) depend on the size and complexity of the real-time system being developed. For all except the simplest systems, they usually include: 

1. A real-time clock, which provides the information required to schedule processes periodically. 

2. If interrupts are supported, an interrupt handler, which manages aperiodic requests for service. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/1a4c46cb3b26e77497d6108a73c05b340474d182aac3e48714779a589a386a47.jpg)


3. A scheduler, which is responsible for examining the processes that can be executed and for choosing one of these processes for execution. 

4. A resource manager, which allocates appropriate memory and processor resources to processes that have been scheduled for execution. 

5. A dispatcher, which is responsible for starting the execution of processes. 

Real-time operating systems for large systems, such as process control or telecommunication systems, may have additional facilities, namely, disk storage management, fault management facilities that detect and report system faults, and a configuration manager that supports the dynamic reconfiguration of real-time applications. 

## 21.4.1 Process management

Real-time systems have to handle external events quickly and, in some cases, meet deadlines for processing these events. The event-handling processes must therefore be scheduled for execution in time to detect the event. They must also be allocated sufficient processor resources to meet their deadline. The process manager in an RTOS is responsible for choosing processes for execution, allocating processor and memory resources, and starting and stopping process execution on a processor. 

Figure 21.19 RTOS actions required to start a process 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/49d9f53b46bc257bd4e37953166a26e58c90de3fe7e31b622d82c8b4c62d1917.jpg)


The process manager has to manage processes with different priorities. For some stimuli, such as those associated with certain exceptional events, it is essential that their processing should be completed within the specified time limits. Other processes may be safely delayed if a more critical process requires service. Consequently, the RTOS has to be able to manage at least two priority levels for system processes: 

1. Clock level This level of priority is allocated to periodic processes. 

2. Interrupt level This is the highest priority level. It is allocated to processes that need a very fast response. One of these processes will be the real-time clock process. This process is not required if interrupts are not supported in the system. 

A further priority level may be allocated to background processes (such as a selfchecking process) that do not need to meet real-time deadlines. These processes are scheduled for execution when processor capacity is available. 

Periodic processes must be executed at specified time intervals for data acquisition and actuator control. In most real-time systems, there will be several types of periodic process. Using the timing requirements specified in the application program, the RTOS arranges the execution of periodic processes so that they can all meet their deadlines. 

The actions taken by the operating system for periodic process management are shown in Figure 21.19. The scheduler examines the list of periodic processes and selects a process to be executed. The choice depends on the process priority, the process periods, the expected execution times, and the deadlines of the ready processes. Sometimes two processes with different deadlines should be executed at the same clock tick. In such a situation, one process must be delayed. Normally, the system will choose to delay the process with the longest deadline. 

Processes that have to respond quickly to asynchronous events may be interruptdriven. The computer’s interrupt mechanism causes control to transfer to a predetermined memory location. This location contains an instruction to jump to a simple and fast interrupt service routine. The service routine disables further interrupts to avoid being interrupted itself. It then discovers the cause of the interrupt and initiates, with a high priority, a process to handle the stimulus causing the interrupt. In some high-speed data acquisition systems, the interrupt handler saves the data that the interrupt signaled was available in a buffer for later processing. Interrupts are then enabled again, and control is returned to the operating system. 

At any one time several processes, all with different priorities, could be executed. The process scheduler implements system-scheduling policies that determine the order of process execution. There are two commonly used scheduling strategies: 

1. Nonpreemptive scheduling After a process has been scheduled for execution, it runs to completion or until it is blocked for some reason, such as waiting for input. This can cause problems if there are processes with different priorities and a high-priority process has to wait for a low-priority process to finish. 

2. Preemptive scheduling The execution of an executing process may be stopped if a higher-priority process requires service. The higher-priority process preempts the execution of the lower-priority process and is allocated to a processor. 

Within these strategies, different scheduling algorithms have been developed. These include round-robin scheduling, where each process is executed in turn; rate monotonic scheduling, where the process with the shortest period (highest frequency) is given priority; and shortest deadline first scheduling, where the process in the queue with the shortest deadline is scheduled (Burns and Wellings 2009). 

Information about the process to be executed is passed to the resource manager. The resource manager allocates memory and, in a multiprocessor system, also adds a processor to this process. The process is then placed on the “ready list,” a list of processes that are ready for execution. When a processor finishes executing a process and becomes available, the dispatcher is invoked. It scans the ready list to find a process that can be executed on the available processor and starts its execution. 

## Key Points

■ An embedded software system is part of a hardware/software system that reacts to events in its environment. The software is “embedded” in the hardware. Embedded systems are normally real-time systems. 

■ A real-time system is a software system that must respond to events in real time. System correctness does not just depend on the results it produces, but also on the time when these results are produced. 

■ Real-time systems are usually implemented as a set of communicating processes that react to stimuli to produce responses. 

■ State models are an important design representation for embedded real-time systems. They are used to show how the system reacts to its environment as events trigger changes of state in the system. 

■ Several standard patterns can be observed in different types of embedded system. These include a pattern for monitoring the system’s environment for adverse events, a pattern for actuator control, and a data-processing pattern. 

■ Designers of real-time systems have to do a timing analysis, which is driven by the deadlines for processing and responding to stimuli. They have to decide how often each process in the system should run and the expected and worst-case execution time for processes. 

■ A real-time operating system is responsible for process and resource management. It always includes a scheduler, which is the component responsible for deciding which process should be scheduled for execution. 

## Fu rth er R eading

Real-time Systems and Programming Language: Ada, Real-time Java and C/Real-time POSIX, 4th ed. An excellent and comprehensive text that provides broad coverage of all aspects of real-time systems. (A. Burns and A. Wellings, Addison-Wesley, 2009). 

“Trends in Embedded Software Engineering.” This article suggests that model-driven development (as discussed in Chapter 5 of this book) will become an important approach to embedded systems development. This is part of a special issue on embedded systems, and other articles, such as the one by Ebert and Jones, are also useful reading. (IEEE Software, 26 (3), May–June 2009). http://dx. doi.org/10.1109/MS.2009.80 

Real-time systems: Design Principles for Distributed Embedded Applications, 2nd ed. This is a comprehensive textbook on modern real-time systems that may be distributed and mobile systems. The author focuses on hard real-time systems and covers important topics such as Internet connectivity and power management. (H. Kopetz, Springer, 2013). 

## W e bsi te

PowerPoint slides for this chapter: 

www.pearsonglobaleditions.com/Sommerville 

Links to supporting videos: 

http://software-engineering-book.com/videos/systems-engineering/ 

## Ex ercis e s

21.1. Explain why responsiveness in real time is the critical difference between embedded systems and other software systems. 

21.2. Identify possible stimuli and the expected responses for an embedded system that controls a home refrigerator or a domestic washing machine. 

21.3. Using the state-based approach to modeling, as discussed in Section 21.1.1, model the operation of the embedded software for a voicemail system that is included in a landline phone. 

## Train protection system

•  The system acquires information on the speed limit of a segment from a trackside transmitter, which continually broadcasts the segment identifier and its speed limit. The same transmitter also broadcasts information on the status of the signal controlling that track segment. The time required to broadcast track segment and signal information is 50 ms. 

•  The train can receive information from the trackside transmitter when it is within 10 m of a transmitter. 

•  The maximum train speed is 180 kph. 

•  Sensors on the train provide information about the current train speed (updated every 250 ms) and the train brake status (updated every 100 ms). 

•  If the train speed exceeds the current segment speed limit by more than 5 kph, a warning is sounded in the driver’s cabin. If the train speed exceeds the current segment speed limit by more than 10 kph, the train’s brakes are automatically applied until the speed falls to the segment speed limit. Train brakes should be applied within 100 ms of the time when the excessive train speed has been detected. 

•  If the train enters a track segment that is signaled with a red light, the train protection system applies the train brakes and reduces the speed to zero. Train brakes should be applied within 100 ms of the time when the red light signal is received. 

•  The system continually updates a status display in the driver’s cabin. 

## Figure 21.20

Requirements for a train protection system 

This should display the number of recorded messages on an LED display and should allow the user to dial-in and listen to the recorded messages. 

21.4. What are the commonly used architectural patterns in real-time systems and when are they used? 

21.5. Show how the Environmental Control pattern could be used as the basis of the design of a system to control the temperature in a greenhouse. The temperature should be between 10 and 30 degrees Celsius. If it falls below 10 degrees, the heating system should be switched on; if it goes above 30, the windows should be automatically opened. 

21.6. Design a process architecture for an environmental monitoring system that collects data from a set of air quality sensors situated around a city. There are 5000 sensors organized into 100 neighborhoods. Each sensor must be interrogated four times per second. When more than 30% of the sensors in a particular neighborhood indicate that the air quality is below an acceptable level, local warning lights are activated. All sensors return the readings to a central computer, which generates reports every 15 minutes on the air quality in the city. 

21.7. A train protection system automatically applies the brakes of a train if the speed limit for a segment of track is exceeded or if the train enters a track segment that is currently signaled with a red light (i.e., the segment should not be entered). Details are shown in Figure 21.20. Identify the stimuli that must be processed by the on-board train control system and the associated responses to these stimuli. 

21.8. Suggest a possible process architecture for this system. 

21.9. If a periodic process in the on-board train protection system is used to collect data from the trackside transmitter, how often must it be scheduled to ensure that the system is guaranteed to collect information from the transmitter? Explain how you arrived at your answer. 

21.10. With the help of examples, define what a real-time operating system is. Explain how it is different from a conventional operating system. What are the components included in real-time operating systems and what are their responsibilities? 

## R efere n ce s



Berry, G. 1989. “Real-Time Programming: Special-Purpose or General-Purpose Languages.” In Information Processing, edited by G. Ritter, 89:11–17. Amsterdam: Elsevier Science Publishers. 





Bruno, E. J., and G. Bollella. 2009. Real-Time Java Programming: With Java RTS. Boston: Prentice-Hall. 





Burns, A., and A. Wellings. 2009. Real-Time Systems and Programming Languages: Ada, Real-Time Java and C/Real-Time POSIX. Boston: Addison-Wesley. 





Cooling, J. 2003. Software Engineering for Real-Time Systems. Harlow, UK: Addison-Wesley. 





Douglass, B. P. 1999. Real-Time UML: Developing Efficient Objects for Embedded Systems, 2nd ed. Boston: Addison-Wesley. 





–. 2002. Real-Time Design Patterns: Robust Scalable Architecture for Real-Time Systems. Boston: Addison-Wesley. 





Ebert, C., and C. Jones. 2009. “Embedded Software: Facts, Figures and Future.” IEEE Computer 26 (3): 42–52. doi:10.1109/MC.2009.118. 





Harel, D. 1987. “Statecharts: A Visual Formalism for Complex Systems.” Sci. Comput. Programming 8 (3): 231–274. doi:10.1016/0167-6423(87)90035-9. 





––––––. 1988. “On Visual Formalisms.” Comm. ACM 31 (5): 514–530. doi:10.1145/42411.42414. 





Lee, E A. 2002. “Embedded Software.” In Advances in Computers, edited by M. Zelkowitz. Vol. 56. London: Academic Press. 





Silberschaltz, A., P. B. Galvin, and G. Gagne. 2013. Operating System Concepts, 9th ed. New York: John Wiley & Sons. 





Stallings, W. 2014. Operating Systems: Internals and Design Principles, 8th ed. Boston: Prentice-Hall. 



This page intentionally left blank 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/fb233a36a0c3c675aaeaa2f61805cbdac31f442abe1f89220306c77e4d7cf9c2.jpg)


It is sometimes suggested that the key difference between software engineering and other types of programming is that software engineering is a managed process. By this, I mean that the software development takes place within an organization and is subject to a range of schedule, budget and organizational constraints. I introduce a range of management topics in this part of the book with a focus on technical management issues rather than ‘softer’ management issues such as people management, or the more strategic management of enterprise systems. 

Chapters 22 and 23 focus on the essential project management activities, planning, risk management and people management. Chapter 22 introduces software project management and its first major section is concerned with risk management where managers identify what might go wrong and plan what they might do about it. This chapter also includes sections on people management and team working. 

Chapter 23 covers project planning and estimation. I introduce bar charts as fundamental planning tools and explain why plan-driven development will remain an important development approach, in spite of the success of agile methods. I also discuss issues that influence the price charged for a system and techniques of software cost estimation. I use the COCOMO family of cost models to describe algorithmic cost modeling and explain the benefits and disadvantages of algorithmic approaches. 

Chapters 24 explains the basics of software quality management, as practised in large projects. Quality management is concerned with processes and techniques for ensuring and improving the quality of software. I discuss the importance of standards in quality management, the use of reviews and inspections in the quality assurance process. The final section of this chapter covers software measurement and I discuss the benefits and problems in using metrics and software data analytics in quality management. 

Finally, Chapter 25 discusses configuration management, a critical issue for all large systems. However, the need for configuration management is not always obvious to students who have only been concerned with personal software development, so I describe the various aspects of this topic here, including version management, system building, change management and release management. I explain why continuous integration or daily system building is important. An important change in this edition is the inclusion of new material on distributed version management systems, such as Git, which are being increasingly used to support software engineering by distributed teams. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/885243be281a22b4a6a07c4d98b0847f56a5a753179d1175710a5cbda147f205.jpg)


# Project management

## Objectives

The objective of this chapter is to introduce software project management and two important management activities, namely, risk management and people management. When you have read the chapter you will: 

■ know the principal tasks of software project managers; 

■ have been introduced to the notion of risk management and some of the risks that can arise in software projects; 

■ understand factors that influence personal motivation and what these might mean for software project managers; 

■ understand key issues that influence team working, such as team composition, organization, and communication. 

## Contents

22.1 Risk management 

22.2 Managing people 

22.3 Teamwork 

Software project management is an essential part of software engineering. Projects need to be managed because professional software engineering is always subject to organizational budget and schedule constraints. The project manager’s job is to ensure that the software project meets and overcomes these constraints as well as delivering high-quality software. Good management cannot guarantee project success. However, bad management usually results in project failure: The software may be delivered late, cost more than originally estimated, or fail to meet the expectations of customers. 

The success criteria for project management obviously vary from project to project, but, for most projects, important goals are: 

■ to deliver the software to the customer at the agreed time; 

■ to keep overall costs within budget; 

■ to deliver software that meets the customer’s expectations; 

■ to maintain a coherent and well-functioning development team. 

These goals are not unique to software engineering but are the goals of all engineering projects. However, software engineering is different from other types of engineering in a number of ways that make software management particularly challenging. Some of these differences are: 

1. The product is intangible A manager of a shipbuilding or a civil engineering project can see the product being developed. If a schedule slips, the effect on the product is visible—parts of the structure are obviously unfinished. Software is intangible. It cannot be seen or touched. Software project managers cannot see progress by looking at the artifact that is being constructed. Rather, they rely on others to produce evidence that they can use to review the progress of the work. 

2. Large software projects are often “one-off” projects Every large software development project is unique because every environment where software is developed is, in some ways, different from all others. Even managers who have a large body of previous experience may find it difficult to anticipate problems. Furthermore, rapid technological changes in computers and communications can make experience obsolete. Lessons learned from previous projects may not be readily transferable to new projects. 

3. Software processes are variable and organization-specific The engineering process for some types of system, such as bridges and buildings, is well understood. However, different companies use quite different software development processes. We cannot reliably predict when a particular software process is likely to lead to development problems. This is especially true when the software project is part of a wider systems engineering project or when completely new software is being developed. 

Because of these issues, it is not surprising that some software projects are late, overbudget, and behind schedule. Software systems are often new, very complex, and technically innovative. Schedule and cost overruns are also common in other engineering projects, such as new transport systems, that are complex and innovative. Given the difficulties involved, it is perhaps remarkable that so many software projects are delivered on time and to budget. 

It is impossible to write a standard job description for a software project manager. The job varies tremendously depending on the organization and the software being developed. Some of the most important factors that affect how software projects are managed are: 

1. Company size Small companies can operate with informal management and team communications and do not need formal policies and management structures. They have less management overhead than larger organizations. In larger organizations, management hierarchies, formal reporting and budgeting, and approval processes must be followed. 

2. Software customers If the customer is an internal customer (as is the case for software product development), then customer communications can be informal and there is no need to fit in with the customer’s ways of working. If custom software is being developed for an external customer, agreement has to be reached on more formal communication channels. If the customer is a government agency, the software company must operate according to the agency’s policies and procedures, which are likely to be bureaucratic. 

3. Software size Small systems can be developed by a small team, which can get together in the same room to discuss progress and other management issues. Large systems usually need multiple development teams that may be geographically distributed and in different companies. The project manager has to coordinate the activities of these teams and arrange for them to communicate with each other. 

4. Software type If the software being developed is a consumer product, formal records of project management decisions are unnecessary. On the other hand, if a safety-critical system is being developed, all project management decisions should be recorded and justified as these may affect the safety of the system. 

5. Organizational culture Some organizations have a culture that is based on supporting and encouraging individuals, while others are group focused. Large organizations are often bureaucratic. Some organizations have a culture of taking risks, whereas others are risk averse. 

6. Software development processes Agile processes typically try to operate with “lightweight” management. More formal processes require management monitoring to ensure that the development team is following the defined process. 

These factors mean that project managers in different organizations may work in quite different ways. However, a number of fundamental project management activities are common to all organizations: 

1. Project planning Project managers are responsible for planning, estimating, and scheduling project development and assigning people to tasks. They supervise the work to ensure that it is carried out to the required standards, and they monitor progress to check that the development is on time and within budget. 

2. Risk management Project managers have to assess the risks that may affect a project, monitor these risks, and take action when problems arise. 

3. People management Project managers are responsible for managing a team of people. They have to choose people for their team and establish ways of working that lead to effective team performance. 

4. Reporting Project managers are usually responsible for reporting on the progress of a project to customers and to the managers of the company developing the software. They have to be able to communicate at a range of levels, from detailed technical information to management summaries. They have to write concise, coherent documents that abstract critical information from detailed project reports. They must be able to present this information during progress reviews. 

5. Proposal writing The first stage in a software project may involve writing a proposal to win a contract to carry out an item of work. The proposal describes the objectives of the project and how it will be carried out. It usually includes cost and schedule estimates and justifies why the project contract should be awarded to a particular organization or team. Proposal writing is a critical task as the survival of many software companies depends on having enough proposals accepted and contracts awarded. 

Project planning is an important topic in its own right, which I discuss in Chapter 23. In this chapter, I focus on risk management and people management. 

## 22.1 Risk management

Risk management is one of the most important jobs for a project manager. You can think of a risk as something that you’d prefer not to have happen. Risks may threaten the project, the software that is being developed, or the organization. Risk management involves anticipating risks that might affect the project schedule or the quality of the software being developed, and then taking action to avoid these risks (Hall 1998; Ould 1999). 

Risks can be categorized according to type of risk (technical, organizational, etc.), as I explain in Section 22.1.1. A complementary classification is to classify risks according to what these risks affect: 

1. Project risks affect the project schedule or resources. An example of a project risk is the loss of an experienced system architect. Finding a replacement architect with appropriate skills and experience may take a long time; consequently, it will take longer to develop the software design than originally planned. 

2. Product risks affect the quality or performance of the software being developed. An example of a product risk is the failure of a purchased component to perform as expected. This may affect the overall performance of the system so that it is slower than expected. 

3. Business risks affect the organization developing or procuring the software. For example, a competitor introducing a new product is a business risk. The introduction of a competitive product may mean that the assumptions made about sales of existing software products may be unduly optimistic. 

Of course, these risk categories overlap. An experienced engineer’s decision to leave a project, for example, presents a project risk because the software delivery schedule will be affected. It inevitably takes time for a new project member to understand the work that has been done, so he or she cannot be immediately productive. Consequently, the delivery of the system may be delayed. The loss of a team member can also be a product risk because a replacement may not be as experienced and so could make programming errors. Finally, losing a team member can be a business risk because an experienced engineer’s reputation may be a critical factor in winning new contracts. 

For large projects, you should record the results of the risk analysis in a risk register along with a consequence analysis. This sets out the consequences of the risk for the project, product, and business. Effective risk management makes it easier to cope with problems and to ensure that these do not lead to unacceptable budget or schedule slippage. For small projects, formal risk recording may not be required, but the project manager should be aware of them. 

The specific risks that may affect a project depend on the project and the organizational environment in which the software is being developed. However, there are also common risks that are independent of the type of software being developed. These can occur in any software development project. Some examples of these common risks are shown in Figure 22.1. 

Software risk management is important because of the inherent uncertainties in software development. These uncertainties stem from loosely defined requirements, requirements changes due to changes in customer needs, difficulties in estimating the time and resources required for software development, and differences in individual skills. You have to anticipate risks, understand their impact on the project, the product, and the business, and take steps to avoid these risks. You may need to draw up contin gency plans so that, if the risks do occur, you can take immediate recovery action. 

An outline of the process of risk management is presented in Figure 22.2. It involves several stages: 

1. Risk identification You should identify possible project, product, and business risks. 

2. Risk analysis You should assess the likelihood and consequences of these risks. 

3. Risk planning You should make plans to address the risk, either by avoiding it or by minimizing its effects on the project. 

4. Risk monitoring You should regularly assess the risk and your plans for risk mitigation and revise these plans when you learn more about the risk. 

<table><tr><td>Risk</td><td>Affects</td><td>Description</td></tr><tr><td>Staff turnover</td><td>Project</td><td>Experienced staff will leave the project before it is finished.</td></tr><tr><td>Management change</td><td>Project</td><td>There will be a change of company management with different priorities.</td></tr><tr><td>Hardware unavailability</td><td>Project</td><td>Hardware that is essential for the project will not be delivered on schedule.</td></tr><tr><td>Requirements change</td><td>Project and product</td><td>There will be a larger number of changes to the requirements than anticipated.</td></tr><tr><td>Specification delays</td><td>Project and product</td><td>Specifications of essential interfaces are not available on schedule.</td></tr><tr><td>Size underestimate</td><td>Project and product</td><td>The size of the system has been underestimated.</td></tr><tr><td>Software tool underperformance</td><td>Product</td><td>Software tools that support the project do not perform as anticipated.</td></tr><tr><td>Technology change</td><td>Business</td><td>The underlying technology on which the system is built is superseded by new technology.</td></tr><tr><td>Product competition</td><td>Business</td><td>A competitive product is marketed before the system is completed.</td></tr></table>


Figure 22.1 Examples 



of common project, 



product, and business risks 


![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/e626a944ffc09a47167f73e5b5fe47dc55a6f75290a7d5e20bac94c0e7c6dad6.jpg)


## Figure 22.2 The risk management process

For large projects, you should document the outcomes of the risk management process in a risk management plan. This should include a discussion of the risks faced by the project, an analysis of these risks, and information on how you plan to manage the risk if it seems likely to be a problem. 

The risk management process is an iterative process that continues throughout a project. Once you have drawn up an initial risk management plan, you monitor the situation to detect emerging risks. As more information about the risks becomes available, you have to re-analyze the risks and decide if the risk priority has changed. You may then have to change your plans for risk avoidance and contingency management. 

Risk management in agile development is less formal. The same fundamental activities should still be followed and risks discussed, although these may not be formally documented. Agile development reduces some risks, such as risks from requirements changes. However, agile development also has a downside. Because of its reliance on people, staff turnover can have significant effects on the project, product, and business. Because of the lack of formal documentation and its reliance on informal communications, it is very hard to maintain continuity and momentum if key people leave the project. 

## 22.1.1 Risk identification

Risk identification is the first stage of the risk management process. It is concerned with identifying the risks that could pose a major threat to the software engineering process, the software being developed, or the development organization. Risk identification may be a team process in which a team gets together to brainstorm possible risks. Alternatively, project managers may identify risks based on their experience of what went wrong on previous projects. 

As a starting point for risk identification, a checklist of different types of risk may be used. Six types of risk may be included in a risk checklist: 

1. Estimation risks arise from the management estimates of the resources required to build the system. 

2. Organizational risks arise from the organizational environment where the software is being developed. 

3. People risks are associated with the people in the development team. 

4. Requirements risks come from changes to the customer requirements and the process of managing the requirements change. 

5. Technology risks come from the software or hardware technologies that are used to develop the system. 

6. Tools risks come from the software tools and other support software used to develop the system. 

Figure 22.3 shows examples of possible risks in each of these categories. When you have finished the risk identification process, you should have a long list of risks that could occur and that could affect the product, the process, and the business. You then need to prune this list to a manageable size. If you have too many risks, it is practically impossible to keep track of all of them. 

<table><tr><td>Risk type</td><td>Possible risks</td></tr><tr><td>Estimation</td><td>1. The time required to develop the software is underestimated.2. The rate of defect repair is underestimated.3. The size of the software is underestimated.</td></tr><tr><td>Organizational</td><td>4. The organization is restructured so that different management are responsible for the project.5. Organizational financial problems force reductions in the project budget.</td></tr><tr><td>People</td><td>6. It is impossible to recruit staff with the skills required.7. Key staff are ill and unavailable at critical times.8. Required training for staff is not available.</td></tr><tr><td>Requirements</td><td>9. Changes to requirements that require major design rework are proposed.10. Customers fail to understand the impact of requirements changes.</td></tr><tr><td>Technology</td><td>11. The database used in the system cannot process as many transactions per second as expected.12. Faults in reusable software components have to be repaired before these components are reused.</td></tr><tr><td>Tools</td><td>13. The code generated by software code generation tools is inefficient.14. Software tools cannot work together in an integrated way.</td></tr></table>

## 22.1.2 Risk analysis

During the risk analysis process, you have to consider each identified risk and make a judgment about the probability and seriousness of that risk. There is no easy way to do so. You have to rely on your judgment and experience of previous projects and the problems that arose in them. It is not possible to make precise, numeric assessment of the probability and seriousness of each risk. Rather, you should assign the risk to one of a number of bands: 

1. The probability of the risk might be assessed as insignificant, low, moderate, high, or very high. 

2. The effects of the risk might be assessed as catastrophic (threaten the survival of the project), serious (would cause major delays), tolerable (delays are within allowed contingency), or insignificant. 

You may then tabulate the results of this analysis process using a table ordered according to the seriousness of the risk. Figure 22.4 illustrates this for the risks that I have identified in Figure 22.3. Obviously, the assessment of probability and seriousness is arbitrary here. To make this assessment, you need detailed information about the project, the process, the development team, and the organization. 

<table><tr><td>Risk</td><td>Probability</td><td>Effects</td></tr><tr><td>Organizational financial problems force reductions in the project budget (5).</td><td>Low</td><td>Catastrophic</td></tr><tr><td>It is impossible to recruit staff with the skills required (6).</td><td>High</td><td>Catastrophic</td></tr><tr><td>Key staff are ill at critical times in the project (7).</td><td>Moderate</td><td>Serious</td></tr><tr><td>Faults in reusable software components have to be repaired before these components are reused (12).</td><td>Moderate</td><td>Serious</td></tr><tr><td>Changes to requirements that require major design rework are proposed (9).</td><td>Moderate</td><td>Serious</td></tr><tr><td>The organization is restructured so that different managements are responsible for the project (4).</td><td>High</td><td>Serious</td></tr><tr><td>The database used in the system cannot process as many transactions per second as expected (11).</td><td>Moderate</td><td>Serious</td></tr><tr><td>The time required to develop the software is underestimated (1).</td><td>High</td><td>Serious</td></tr><tr><td>Software tools cannot be integrated (14).</td><td>High</td><td>Tolerable</td></tr><tr><td>Customers fail to understand the impact of requirements changes (10).</td><td>Moderate</td><td>Tolerable</td></tr><tr><td>Required training for staff is not available (8).</td><td>Moderate</td><td>Tolerable</td></tr><tr><td>The rate of defect repair is underestimated (2).</td><td>Moderate</td><td>Tolerable</td></tr><tr><td>The size of the software is underestimated (3).</td><td>High</td><td>Tolerable</td></tr><tr><td>Code generated by code generation tools is inefficient (13).</td><td>Moderate</td><td>Insignificant</td></tr></table>


Figure 22.4 Risk types and examples


Of course, both the probability and the assessment of the effects of a risk may change as more information about the risk becomes available and as risk management plans are implemented. You should therefore update this table during each iteration of the risk management process. 

Once the risks have been analyzed and ranked, you should assess which of these risks are most significant. Your judgment must depend on a combination of the probability of the risk arising and the effects of that risk. In general, catastrophic risks should always be considered, as should all serious risks that have more than a moderate probability of occurrence. 

Boehm (Boehm 1988) recommends identifying and monitoring the “top 10” risks. However, I think that the right number of risks to monitor must depend on the project. It might be 5 or it might be 15. From the risks identified in Figure 22.4, I think that it is appropriate to consider the eight risks that have catastrophic or serious consequences (Figure 22.5). 

## 22.1.3 Risk planning

The risk planning process develops strategies to manage the key risks that threaten the project. For each risk, you have to think of actions that you might take to minimize the disruption to the project if the problem identified in the risk occurs. You should also think about the information that you need to collect while monitoring the project so that emerging problems can be detected before they become serious. 

In risk planning, you have to ask “what-if” questions that consider both individual risks, combinations of risks, and external factors that affect these risks. For example, questions that you might ask are: 

1. What if several engineers are ill at the same time? 

2. What if an economic downturn leads to budget cuts of 20% for the project? 

3. What if the performance of open-source software is inadequate and the only expert on that open-source software leaves? 

4. What if the company that supplies and maintains software components goes out of business? 

5. What if the customer fails to deliver the revised requirements as predicted? 

Based on the answers to these “what-if” questions, you may devise strategies for managing the risks. Figure 22.5 shows possible risk management strategies that have been identified for the key risks (i.e., those that are serious or intolerable) shown in Figure 22.4. These strategies fall into three categories: 

1. Avoidance strategies Following these strategies means that the probability that the risk will arise is reduced. An example of a risk avoidance strategy is the strategy for dealing with defective components shown in Figure 22.5. 

2. Minimization strategies Following these strategies means that the impact of the risk is reduced. An example of a risk minimization strategy is the strategy for staff illness shown in Figure 22.5. 

3. Contingency plans Following these strategies means that you are prepared for the worst and have a strategy in place to deal with it. An example of a contingency strategy is the strategy for organizational financial problems that I have shown in Figure 22.5. 

You can see a clear analogy here with the strategies used in critical systems to ensure reliability, security, and safety, where you must avoid, tolerate, or recover from failures. Obviously, it is best to use a strategy that avoids the risk. If this is not possible, you should use a strategy that reduces the chances that the risk will have serious effects. Finally, you should have strategies in place to cope with the risk if it arises. These should reduce the overall impact of a risk on the project or product. 

<table><tr><td>Risk</td><td>Strategy</td></tr><tr><td>Organizational financial problems</td><td>Prepare a briefing document for senior management showing how the project is making a very important contribution to the goals of the business and presenting reasons why cuts to the project budget would not be cost-effective.</td></tr><tr><td>Recruitment problems</td><td>Alert customer to potential difficulties and the possibility of delays; investigate buying-in components.</td></tr><tr><td>Staff illness</td><td>Reorganize team so that there is more overlap of work and people therefore understand each other&#x27;s jobs.</td></tr><tr><td>Defective components</td><td>Replace potentially defective components with bought-in components of known reliability.</td></tr><tr><td>Requirements changes</td><td>Derive traceability information to assess requirements change impact; maximize information hiding in the design.</td></tr><tr><td>Organizational restructuring</td><td>Prepare a briefing document for senior management showing how the project is making a very important contribution to the goals of the business.</td></tr><tr><td>Database performance</td><td>Investigate the possibility of buying a higher-performance database.</td></tr><tr><td>Underestimated development time</td><td>Investigate buying-in components; investigate use of automated code generation.</td></tr></table>


Figure 22.5 Strategies to help manage risk


## 22.1.4 Risk monitoring

Risk monitoring is the process of checking that your assumptions about the product, process, and business risks have not changed. You should regularly assess each of the identified risks to decide whether or not that risk is becoming more or less probable. You should also think about whether or not the effects of the risk have changed. To do this, you have to look at other factors, such as the number of requirements change requests, which give you clues about the risk probability and its effects. These factors are obviously dependent on the types of risk. Figure 22.6 gives some examples of factors that may be helpful in assessing these risk types. 

You should monitor risks regularly at all stages in a project. At every management review, you should consider and discuss each of the key risks separately. You should decide if the risk is more or less likely to arise and if the seriousness and consequences of the risk have changed. 

<table><tr><td>Risk type</td><td>Potential indicators</td></tr><tr><td>Estimation</td><td>Failure to meet agreed schedule; failure to clear reported defects.</td></tr><tr><td>Organizational</td><td>Organizational gossip; lack of action by senior management.</td></tr><tr><td>People</td><td>Poor staff morale; poor relationships among team members; high staff turnover.</td></tr><tr><td>Requirements</td><td>Many requirements change requests; customer complaints.</td></tr><tr><td>Technology</td><td>Late delivery of hardware or support software; many reported technology problems.</td></tr><tr><td>Tools</td><td>Reluctance by team members to use tools; complaints about software tools; requests for faster computers/more memory, and so on.</td></tr></table>


Figure 22.6 Risk indicators 


## 22.2 Managing people

The people working in a software organization are its greatest assets. It is expensive to recruit and retain good people, and it is up to software managers to ensure that the engineers working on a project are as productive as possible. In successful companies and economies, this productivity is achieved when people are respected by the organization and are assigned responsibilities that reflect their skills and experience. 

It is important that software project managers understand the technical issues that influence the work of software development. Unfortunately, however, good software engineers are not always good people managers. Software engineers often have strong technical skills but may lack the softer skills that enable them to motivate and lead a project development team. As a project manager, you should be aware of the potential problems of people management and should try to develop people management skills. 

There are four critical factors that influence the relationship between a manager and the people that he or she manages: 

1. Consistency All the people in a project team should be treated in a comparable way. No one expects all rewards to be identical, but people should not feel that their contribution to the organization is undervalued. 

2. Respect Different people have different skills, and managers should respect these differences. All members of the team should be given an opportunity to make a contribution. In some cases, of course, you will find that people simply don’t fit into a team and they cannot continue, but it is important not to jump to conclusions about them at an early stage in the project. 

3. Inclusion People contribute effectively when they feel that others listen to them and take account of their proposals. It is important to develop a working environment where all views, even those of the least experienced staff, are considered. 

4. Honesty As a manager, you should always be honest about what is going well and what is going badly in the team. You should also be honest about your level of technical knowledge and be willing to defer to staff with more knowledge when necessary. If you try to cover up ignorance or problems, you will eventually be found out and will lose the respect of the group. 

Practical people management has to be based on experiences so my aim in this section and the following section on teamwork is to raise awareness of the most important issues that project managers may have to deal with. 

## 22.2.1 Motivating people

As a project manager, you need to motivate the people who work with you so that they will contribute to the best of their abilities. In practice, motivation means organizing work and its environment to encourage people to work as effectively as possible. If people are not motivated, they will be less interested in the work they are doing. They will work slowly, be more likely to make mistakes, and will not contribute to the broader goals of the team or the organization. 

To provide this encouragement, you should understand a little about what motivates people. Maslow (Maslow 1954) suggests that people are motivated by satisfying their needs. These needs are arranged in a series of levels, as shown in Figure 22.7. The lower levels of this hierarchy represent fundamental needs for food, sleep, and so on, and the need to feel secure in an environment. Social need is concerned with the need to feel part of a social grouping. Esteem need represents the need to feel respected by others, and self-realization need is concerned with personal development. People need to satisfy lower-level needs such as hunger before the more abstract, higher-level needs. 

People working in software development organizations are not usually hungry, thirsty, or physically threatened by their environment. Therefore, making sure that peoples’ social, esteem, and self-realization needs are satisfied is most important from a management point of view. 

1. To satisfy social needs, you need to give people time to meet their co-workers and provide places for them to meet. Software companies such as Google provide social space in their offices for people to get together. This is relatively easy when all of the members of a development team work in the same place, but, increasingly, team members are not located in the same building or even the same town or state. They may work for different organizations or from home most of the time. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/13bdf9a46c1c6cd5ec32ba0bea2a01d75b1463e35e57303f9d48d4a31a583e54.jpg)



Figure 22.7 Human needs hierarchy


Social networking systems and teleconferencing can be used for remote communications, but my experience with these systems is that they are most effective when people already know each other. You should arrange some face-to-face meetings early in the project so that people can directly interact with other members of the team. Through this direct interaction, people become part of a social group and accept the goals and priorities of that group. 

2. To satisfy esteem needs, you need to show people that they are valued by the organization. Public recognition of achievements is a simple and effective way of doing this. Obviously, people must also feel that they are paid at a level that reflects their skills and experience. 

3. Finally, to satisfy self-realization needs, you need to give people responsibility for their work, assign them demanding (but not impossible) tasks, and provide opportunities for training and development where people can enhance their skills. Training is an important motivating influence as people like to gain new knowledge and learn new skills. 

Maslow’s model of motivation is helpful up to a point, but I think that a problem with it is that it takes an exclusively personal viewpoint on motivation. It does not take adequate account of the fact that people feel themselves to be part of an organization, a professional group, and one or more cultures. Being a member of a cohesive group is highly motivating for most people. People with fulfilling jobs often like to go to work because they are motivated by the people they work with and the work that they do. Therefore, as a manager, you also have to think about how a group as a whole can be motivated. I discuss this and other teamwork issues in Section 22.3. 

In Figure 22.8, I illustrate a problem of motivation that managers often have to face. In this example, a competent group member loses interest in the work and in the group as a whole. The quality of her work falls and becomes unacceptable. This situation has to be dealt with quickly. If you don’t sort out the problem, the other group members will become dissatisfied and feel that they are doing an unfair share of the work. 

## Case study: Motivation

Alice is a software project manager working in a company that develops alarm systems. This company wishes to enter the growing market of assistive technology to help elderly and disabled people live independently. Alice has been asked to lead a team of six developers that can develop new products based on the company’s alarm technology. 

Alice’s assistive technology project starts well. Good working relationships develop within the team, and creative new ideas are developed. The team decides to develop a system that a user can initiate and control the alarm system from a cell phone or tablet computer. However, some months into the project, Alice notices that Dorothy, a hardware expert, starts coming into work late, that the quality of her work is deteriorating, and, increasingly, that she does not appear to be communicating with other members of the team. 

Alice talks about the problem informally with other team members to try to find out if Dorothy’s personal circumstances have changed and if this might be affecting her work. They don’t know of anything, so Alice decides to talk with Dorothy to try to understand the problem. 

After some initial denials of any problem, Dorothy admits that she has lost interest in the job. She expected that she would be able to develop and use her hardware interfacing skills. However, because of the product direction that has been chosen, she has little opportunity to use these skills. Basically, she is working as a C programmer on the alarm system software. 

While she admits that the work is challenging, she is concerned that she is not developing her interfacing skills. She is worried that finding a job that involves hardware interfacing will be difficult after this project. Because she does not want to upset the team by revealing that she is thinking about the next project, she has decided that it is best to minimize conversation with them. 

In this example, Alice tries to find out if Dorothy’s personal circumstances could be the problem. Personal difficulties commonly affect motivation because people cannot therefore concentrate on their work. You may have to give them time and support to resolve these issues, although you also have to make it clear that they still have a responsibility to their employer. 

Dorothy’s motivation problem is one that can arise when projects develop in an unexpected direction. People who expect to do one type of work may end up doing something completely different. In those circumstances, you may decide that the team member should leave the team and find opportunities elsewhere. In this example, however, Alice decides to try to convince Dorothy that broadening her experience is a positive career step. She gives Dorothy more design autonomy and organizes training courses in software engineering that will give her more opportunities after her current project has finished. 

Psychological personality type also influences motivation. Bass and Dunteman (Bass and Dunteman 1963) identified three classifications for professional workers: 

1. Task-oriented people, who are motivated by the work they do. In software engineering, these are people who are motivated by the intellectual challenge of software development. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/284f30d90d1776880dbe283d3fac1e1d44040b824acbcf628e33fde15384a53b.jpg)


## The People Capability Maturity Model

The People Capability Maturity Model (P-CMM) is a framework for assessing how well organizations manage the development of their staff. It highlights best practice in people management and provides a basis for organizations to improve their people management processes. It is best suited to large rather than small, informal companies. 

http://software-engineering-book.com/web/people-cmm/ 

2. Self-oriented people, who are principally motivated by personal success and recognition. They are interested in software development as a means of achieving their own goals. They often have longer-term goals, such as career progression, that motivate them, and they wish to be successful in their work to help realize these goals. 

3. Interaction-oriented people, who are motivated by the presence and actions of co-workers. As more and more attention is paid to user interface design, interaction-oriented individuals are becoming more involved in software engineering. 

Research has shown that interaction-oriented personalities usually like to work as part of a group, whereas task-oriented and self-oriented people usually prefer to act as individuals. Women are more likely to be interaction-oriented than men are. They are often more effective communicators. I discuss the mix of these different person ality types in groups in the case study shown later in Figure 22.10. 

Each individual’s motivation is made up of elements of each class, but one type of motivation is usually dominant at any one time. However, individuals can change. For example, technical people who feel they are not being properly rewarded can become self-oriented and put personal interests before technical concerns. If a group works particularly well, self-oriented people can become more interaction-oriented. 

## 22.3 Teamwork

Most professional software is developed by project teams that range in size from two to several hundred people. However, as it is impossible for everyone in a large group to work together on a single problem, large teams are usually split into a number of smaller groups. Each group is responsible for developing part of the overall system. The best size for a software engineering group is 4 to 6 members, and they should never have more than 12 members. When groups are small, com munication problems are reduced. Everyone knows everyone else, and the whole group can get around a table for a meeting to discuss the project and the software that they are developing. 

Putting together a group that has the right balance of technical skills, experience, and personalities is a critical management task. However, successful groups are more than simply a collection of individuals with the right balance of skills. A good group is cohesive and thinks of itself as a strong, single unit. The people involved are motivated by the success of the group as well as by their own personal goals. 

In a cohesive group, members think of the group as more important than the individuals who are group members. Members of a well-led, cohesive group are loyal to the group. They identify with group goals and other group members. They attempt to protect the group, as an entity, from outside interference. This makes the group robust and able to cope with problems and unexpected situations. 

The benefits of creating a cohesive group are: 

1. The group can establish its own quality standards Because these standards are established by consensus, they are more likely to be observed than external standards imposed on the group. 

2. Individuals learn from and support each other Group members learn by working together. Inhibitions caused by ignorance are minimized as mutual learning is encouraged. 

3. Knowledge is shared Continuity can be maintained if a group member leaves. Others in the group can take over critical tasks and ensure that the project is not unduly disrupted. 

4. Refactoring and continual improvement is encouraged Group members work collectively to deliver high-quality results and fix problems, irrespective of the individuals who originally created the design or program. 

Good project managers should always try to encourage group cohesiveness. They may try to establish a sense of group identity by naming the group and establishing a group identity and territory. Some managers like explicit group-building activities such as sports and games, although these are not always popular with group members. Social events for group members and their families are a good way to bring people together. 

One of the most effective ways of promoting cohesion is to be inclusive. That is, you should treat group members as responsible and trustworthy, and make information freely available. Sometimes managers feel that they cannot reveal certain information to everyone in the group. This invariably creates a climate of mistrust. An effective way of making people feel valued and part of a group is to make sure that they know what is going on. 

You can see an example in the case study in Figure 22.9. Alice arranges regular informal meetings where she tells the other group members what is going on. She makes a point of involving people in the product development by asking them to come up with new ideas derived from their own family experiences. The “away 

## Case study: Team spirit

Alice, an experienced project manager, understands the importance of creating a cohesive group. As her company is developing a new product, she takes the opportunity to involve all group members in the product specification and design by getting them to discuss possible technology with elderly members of their families. She encourages them to bring these family members to meet other members of the development group. 

Alice also arranges monthly lunches for everyone in the group. These lunches are an opportunity for all team members to meet informally, talk around issues of concern, and get to know each other. At the lunch, Alice tells the group what she knows about organizational news, policies, strategies, and so forth. Each team member then briefly summarizes what they have been doing, and the group discusses a general topic, such as new product ideas from elderly relatives. 

Every few months, Alice organizes an “away day” for the group where the team spends two days on “technology updating.” Each team member prepares an update on a relevant technology and presents it to the group. This is an offsite meeting, and plenty of time is scheduled for discussion and social interaction. 

days” are also good ways of promoting cohesion: People relax together while they help each other learn about new technologies. 

Whether or not a group is effective depends, to some extent, on the nature of the project and the organization doing the work. If an organization is in a state of turmoil with constant reorganizations and job insecurity, it is difficult for team members to focus on software development. Similarly, if a project keeps changing and is in danger of cancellation, people lose interest in it. 

Given a stable organizational and project environment, the three factors that have the biggest effect on team working are: 

1. The people in the group You need a mix of people in a project group as software development involves diverse activities such as negotiating with clients, programming, testing, and documentation. 

2. The way the group is organized A group should be organized so that individuals can contribute to the best of their abilities and tasks can be completed as expected. 

3. Technical and managerial communications Good communication between group members, and between the software engineering team and other project stakeholders, is essential. 

As with all management issues, getting the right team cannot guarantee project success. Too many other things can go wrong, including changes to the business and the business environment. However, if you don’t pay attention to group composition, organization, and communications, you increase the likelihood that your project will run into difficulties. 

## 22.3.1 Selecting group members

A manager or team leader’s job is to create a cohesive group and organize that group so that they work together effectively. This task involves selecting a group with the right balance of technical skills and personalities. Sometimes people are hired from outside the organization; more often, software engineering groups are put together from current employees who have experience on other projects. Managers rarely have a completely free hand in team selection. They often have to use the people who are available in the company, even if they are not the ideal people for the job. 

Many software engineers are motivated primarily by their work. Software development groups, therefore, are often composed of people who have their own ideas about how technical problems should be solved. They want to do the best job possible, so they may deliberately redesign systems that they think can be improved and add extra system features that are not in the system requirements. Agile methods encourage engineers to take the initiative to improve the software. However, sometimes this means that time is spent doing things that aren’t really needed and that different engineers compete to rewrite each other’s code. 

Technical knowledge and ability should not be the only factor used to select group members. The “competing engineers” problem can be reduced if the people in the group have complementary motivations. People who are motivated by the work are likely to be the strongest technically. People who are self-oriented will probably be best at pushing the work forward to finish the job. People who are interaction-oriented help facilitate communications within the group. I think that it is particularly important to have interaction-oriented people in a group. They like to talk to people and can detect tensions and disagreements at an early stage, before these problems have a serious impact on the group. 

In the case study in Figure 22.10, I have suggested how Alice, the project manager, has tried to create a group with complementary personalities. This particular group has a good mix of interaction- and task-oriented people, but I have already discussed, in Figure 22.8, how Dorothy’s self-oriented personality has caused problems because she has not been doing the work that she expected. Fred’s part-time role in the group as a domain expert might also be a problem. He is mostly interested in technical challenges, so he may not interact well with other group members. The fact that he is not always part of the team means that he may not fully relate to the team’s goals. 

It is sometimes impossible to choose a group with complementary personalities. If this is the case, the project manager has to control the group so that individual goals do not take precedence over organizational and group objectives. This control is easier to achieve if all group members participate in each stage of the project. Individual initiative is most likely to develop when group members are given instructions without being aware of the part that their task plays in the overall project. 

For example, say a software engineer takes over the development of a system and notices that possible improvements could be made to the design. If he or she implements these improvements without understanding the rationale for the original design, any changes, though well-intentioned, might have adverse implications for 

## Case study: Group composition

In creating a group for assistive technology development, Alice is aware of the importance of selecting members with complementary personalities. When interviewing potential group members, she tried to assess whether they were task-oriented, selforiented, or interaction-oriented. She felt that she was primarily a self-oriented type because she considered the project to be a way of getting noticed by senior management and possibly being promoted. She therefore looked for one or perhaps two interaction-oriented personalities, with task-oriented individuals to complete the team. The final assessment that she arrived at was: 

Alice—self-oriented 

Brian—task-oriented 

Chun—interaction-oriented 

Dorothy—self-oriented 

Ed—interaction-oriented 

Fiona—task-oriented 

Fred—task-oriented 

Hassan—interaction-oriented 

other parts of the system. If all the members of the group are involved in the design from the start, they are more likely to understand why design decisions have been made. They may then identify with these decisions rather than oppose them. 

## 22.2.3 Group organization

The way a group is organized affects the group’s decisions, the ways information is exchanged, and the interactions between the development group and external project stakeholders. Important organizational questions for project managers include the following: 

1. Should the project manager be the technical leader of the group? The technical leader or system architect is responsible for the critical technical decisions made during software development. Sometimes the project manager has the skill and experience to take on this role. However, for large projects, it is best to separate technical and managerial roles. The project manager should appoint a senior engineer to be the project architect, who will take responsibility for technical leadership. 

2. Who will be involved in making critical technical decisions, and how will these decisions be made? Will decisions be made by the system architect or the project manager or by reaching consensus among a wider range of team members? 

3. How will interactions with external stakeholders and senior company management be handled? In many cases, the project manager will be responsible for these interactions, assisted by the system architect if there is one. However, an alternative organizational model is to create a dedicated role concerned with external liaison and appoint someone with appropriate interaction skills to that role. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/840bf05aa81ade5f76148d20e815e118b87705c51dab1faf00989d746cf52ebb.jpg)


## Hiring the right people

Project managers are often responsible for selecting the people in the organization who will join their software engineering team. Getting the best possible people in this process is very important as poor selection decisions may be a serious risk to the project. 

Key factors that should influence the selection of staff are education and training, application domain and technology experience, communication ability, adaptability, and problem solving ability. 

http://software-engineering-book.com/web/people-selection/ 

4. How can groups integrate people who are not co-located? It is now common for groups to include members from different organizations and for people to work from home as well as in a shared office. This change has to be considered in group decision-making processes. 

5. How can knowledge be shared across the group? Group organization affects information sharing as certain methods of organization are better for sharing than others. However, you should avoid too much information sharing as people become overloaded and excessive information distracts them from their work. 

Small programming groups are usually organized in an informal way. The group leader gets involved in the software development with the other group members. In an informal group, the group as a whole discusses the work to be carried out, and tasks are allocated according to ability and experience. More senior group members may be responsible for the architectural design. However, detailed design and implementation is the responsibility of the team member who is allocated to a particular task. 

Agile development teams are always informal groups. Agile enthusiasts claim that formal structure inhibits information exchange. Many decisions that are usually seen as management decisions (such as decisions on schedule) may be devolved to group members. However, there still needs to be a project manager who is responsible for strategic decision making and communications outside of the group. 

Informal groups can be very successful, particularly when most group members are experienced and competent. Such a group makes decisions by consensus, which improves cohesiveness and performance. However, if a group is composed mostly of inexperienced or incompetent members, informality can be a hindrance. With no experienced engineers to direct the work, the result can be a lack of coordination between group members and, possibly, eventual project failure. 

In hierarchical groups the group leader is at the top of the hierarchy. He or she has more formal authority than the group members and so can direct their work. There is a clear organizational structure, and decisions are made toward the top of the hierarchy and implemented by people lower down. Communications are primarily instructions from senior staff; the people at lower levels of the hierarchy have relatively little communication with the managers at the upper levels. 

Hierarchical groups can work well when a well-understood problem can be easily broken down into software components that can be developed in different parts of the hierarchy. This grouping allows for rapid decision making, which is why military organizations follow this model. However, it rarely works well for complex software engineering. In software development, effective team communications at all levels is essential: 

1. Changes to the software often require changes to several parts of the system, and this requires discussion and negotiation at all levels in the hierarchy. 

2. Software technologies change so fast that more junior staff may know more about new technologies than experienced staff. Top-down communications may mean that the project manager does not find out about the opportunities of using these new technologies. More junior staff may become frustrated because of what they see as old-fashioned technologies being used for development. 

A major challenge facing project managers is the difference in technical ability between group members. The best programmers may be up to 25 times more productive than the worst programmers. It makes sense to use these “super-programmers” in the most effective way and to provide them with as much support as possible. 

At the same time, focusing on the super-programmers can be demotivating for other group members who are resentful that they are not given responsibility. They may be concerned that this will affect their career development. Furthermore, if a “superprogrammer” leaves the company, the impact on a project can be huge. Therefore, adopting a group model that is based on individual experts can pose significant risks. 

## 22.3.3 Group communications

It is absolutely essential that group members communicate effectively and efficiently with each other and with other project stakeholders. Group members must exchange information on the status of their work, the design decisions that have been made, and changes to previous design decisions. They have to resolve problems that arise with other stakeholders and inform these stakeholders of changes to the system, the group, and delivery plans. Good communication also helps strengthen group cohesiveness. Group members come to understand the motivations, strengths, and weak nesses of other people in the group. 

The effectiveness and efficiency of communications are influenced by: 

1. Group size As a group gets bigger, it gets harder for members to communicate effectively. The number of one-way communication links is $n ^ { * } \left( n - 1 \right)$ , where n is the group size, so, with a group of eight members, there are 56 possible communication pathways. This means that it is quite possible that some people will rarely communicate with each other. Status differences between group members mean that communications are often one-way. Managers and experienced engineers tend to dominate communications with less experienced staff, who may be reluctant to start a conversation or make critical remarks. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/a46fa04f335f8e2a303e9bde5970305317fb9fa901817c86302d2510d7ad9e72.jpg)


## The physical work environment

Group communications and individual productivity are both affected by the team’s working environment. Individual workspaces are better for concentration on detailed technical work as people are less likely to be distracted by interruptions. However, shared workspaces are better for communications. A well-designed work environment takes both of these needs into account. 

http://software-engineering-book.com/web/workspace/ 

2. Group structure People in informally structured groups communicate more effectively than people in groups with a formal, hierarchical structure. In hierarchical groups, communications tend to flow up and down the hierarchy. People at the same level may not talk to each other. This is a particular problem in a large project with several development groups. If people working on different subsystems only communicate through their managers, then there are more likely to be delays and misunderstandings. 

3. Group composition People with the same personality types (discussed in Section 22.2) may clash, and, as a result, communications can be inhibited. Communication is also usually better in mixed-sex groups than in single-sex groups (Marshall and Heslin 1975). Women are often more interaction-oriented than men and may act as interaction controllers and facilitators for the group. 

4. The physical work environment The organization of the workplace is a major factor in facilitating or inhibiting communications. While some companies use standard open-plan offices for their staff, others invest in providing a workspace that includes a mixture of private and group working areas. This allows for both collaborative activities and individual development that require a high level of concentration. 

5. The available communication channels There are many different forms of communication—face to face, email messages, formal documents, telephone, and technologies such as social networking and wikis. As project teams become increasingly distributed, with team members working remotely, you need to make use of interaction technologies, such as conferencing systems, to facilitate group communications. 

Project managers usually work to tight deadlines, and, consequently, they often try to use communication channels that don’t take up too much of their time. They may rely on meetings and formal documents to pass on information to project staff and stakeholders and send long emails to project staff. Unfortunately, while this may be an efficient approach to communication from a project manager’s perspective, it is not usually very effective. There are often good reasons why people can’t attend meetings, and so they don’t hear the presentation. People do not have time to read long documents and emails that are not directly relevant to their work. When several versions of the same document are produced, readers find it difficult to keep track of the changes. 

Effective communication is achieved when communications are two-way and the people involved can discuss issues and information and establish a common understanding of proposals and problems. All this can be done through meetings, although these meetings are often dominated by powerful personalities. Informal discussions when a manager meets with the team for coffee are sometimes more effective. 

More and more project teams include remote members, which also makes meetings more difficult. To involve them in communications, you may make use of wikis and blogs to support information exchange. Wikis support the collaborative creation and editing of documents, and blogs support threaded discussions about questions and comments made by group members. Wikis and blogs allow project members and external stakeholders to exchange information, irrespective of their location. They help manage information and keep track of discussion threads, which often become confusing when conducted by email. You can also use instant messaging and teleconferences, which can be easily arranged, to resolve issues that need discussion. 

## Key Points

■ Good software project management is essential if software engineering projects are to be developed on schedule and within budget. 

■ Software management is distinct from other engineering management. Software is intangible. Projects may be novel or innovative, so there is no body of experience to guide their management. Software processes are not as mature as traditional engineering processes. 

■ Risk management involves identifying and assessing major project risks to establish the probability that they will occur and the consequences for the project if that risk does arise. You should make plans to avoid, manage, or deal with likely risks if or when they arise. 

■ People management involves choosing the right people to work on a project and organizing the team and its working environment so that they are as productive as possible. 

■ People are motivated by interaction with other people, by the recognition of management and their peers, and by being given opportunities for personal development. 

■ Software development groups should be fairly small and cohesive. The key factors that influence the effectiveness of a group are the people in that group, the way that it is organized, and the communication between group members. 

■ Communications within a group are influenced by factors such as the status of group members, the size of the group, the gender composition of the group, personalities, and available commu nication channels. 

## Fu rthe r Reading

The Mythical Man Month: Essays on Software Engineering (Anniversary Edition). The problems of software management have remained largely unchanged since the 1960s, and this is one of the best books on the topic. It presents an interesting and readable account of the management of one of the first very large software projects, the IBM OS/360 operating system. The anniversary edition (published 20 years after the original edition in 1975) includes other classic papers by Brooks. (F. P. Brooks, 1995, Addison-Wesley). 

Peopleware: Productive Projects and Teams, 2nd ed. This now classic book focuses on the importance of treating people properly when managing software projects. It is one of the few books that recognizes how the place where people work influences communications and productivity. Strongly recommended. (T. DeMarco and T. Lister, 1999, Dorset House). 

Waltzing with Bears: Managing Risk on Software Projects. A very practical and easy-to-read introduction to risks and risk management. (T. DeMarco and T. Lister, 2003, Dorset House). 

Effective Project Management: Traditional, Agile, Extreme. 2014 (7th ed.). This is a textbook on project management in general rather than software project management. It is based on the so-called PMBOK (Project Management Body of Knowledge) and, unlike most books on this topic, discusses PM techniques for agile projects. (R. K. Wysocki, 2014). 

## Websi te

PowerPoint slides for this chapter: 

www.pearsonglobaleditions.com/Sommerville 

Links to supporting videos: 

http://software-engineering-book.com/videos/software-management/ 

## E xe rcises

22.1.	 Explain why the intangibility of software systems poses special problems for software project management. 

22.2. Explain how company size and software size are factors that affect software project management. 

22.3.	 Using reported instances of project problems in the literature, list management difficulties and errors that occurred in these failed programming projects. (I suggest that you start with The Mythical Man Month, as suggested in Further Reading.) 

22.4.	 In addition to the risks shown in Figure 22.1, identify at least six other possible risks that could arise in software projects. 

22.5.	 What is risk monitoring? How can risks be monitored? List a few examples of types of risks and their potential indicators. 

22.6. Fixed-price contracts, where the contractor bids a fixed price to complete a system development, may be used to move project risk from client to contractor. If anything goes wrong, the contractor has to pay. Suggest how the use of such contracts may increase the likelihood that product risks will arise. 

22.7. Explain why keeping all members of a group informed about progress and technical decisions in a project can improve group cohesiveness. 

22.8. What qualities of a cohesive group’s members make the group robust? List out the key benefits of creating a cohesive group. 

22.9.	 Write a case study in the style used here to illustrate the importance of communications in a project team. Assume that some team members work remotely and that it is not possible to get the whole team together at short notice. 

22.10. Your manager asks you to deliver software to a schedule that you know can only be met by asking your project team to work unpaid overtime. All team members have young children. Discuss whether you should accept this demand from your manager or whether you should persuade your team to give their time to the organization rather than to their families. What factors might be significant in your decision? 

## Re f e r en ces



Bass, B. M., and G. Dunteman. 1963. “Behaviour in Groups as a Function of Self, Interaction and Task Orientation.” J. Abnorm. Soc. Psychology. 66 (4): 19–28. doi:10.1037/h0042764. 





Boehm, B. W. 1988. “A Spiral Model of Software Development and Enhancement.” IEEE Computer 21 (5): 61–72. doi:10.1109/2.59. 





Hall, E. 1998. Managing Risk: Methods for Software Systems Development. Reading, MA: Addison-Wesley. 





Marshall, J. E., and R. Heslin. 1975. “Boys and Girls Together. Sexual Composition and the Effect of Density on Group Size and Cohesiveness.” J. of Personality and Social Psychology 35 (5): 952–961. doi:10.1037/h0076838. 





Maslow, A. A. 1954. Motivation and Personality. New York: Harper & Row. 





Ould, M. 1999. Managing Software Quality and Business Risk. Chichester, UK: John Wiley & Sons. 



![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/6dae0386bdc23879c229469995fc2eb1cc229d456aa6196cf10b90646a47f138.jpg)


## 23 Project planning

## Objectives

The objective of this chapter is to introduce project planning, scheduling, and cost estimation. When you have read the chapter, you will: 

■ understand the fundamentals of software costing and the factors that affect the price of a software system to be developed for external clients; 

■ know what sections should be included in a project plan that is created within a plan-driven development process; 

■ understand what is involved in project scheduling and the use of bar charts to present a project schedule; 

■ have been introduced to agile project planning based on the “planning game”; 

■ understand cost estimation techniques and how the COCOMO II model can be used for software cost estimation. 

## Contents

23.1 Software pricing 

23.2 Plan-driven development 

23.3 Project scheduling 

23.4 Agile planning 

23.5 Estimation techniques 

23.6 COCOMO cost modeling 

Project planning is one of the most important jobs of a software project manager. As a manager, you have to break down the work into parts and assign them to project team members, anticipate problems that might arise, and prepare tentative solutions to those problems. The project plan, which is created at the start of a project and updated as the project progresses, is used to show how the work will be done and to assess progress on the project. 

Project planning takes place at three stages in a project life cycle: 

1. At the proposal stage, when you are bidding for a contract to develop or provide a software system. You need a plan at this stage to help you decide if you have the resources to complete the work and to work out the price that you should quote to a customer. 

2. During the project startup phase, when you have to plan who will work on the project, how the project will be broken down into increments, how resources will be allocated across your company, and so on. Here, you have more information than at the proposal stage, and you can therefore refine the initial effort estimates that you have prepared. 

3. Periodically throughout the project, when you update your plan to reflect new information about the software and its development. You learn more about the system being implemented and the capabilities of your development team. As software requirements change, the work breakdown has to be altered and the schedule extended. This information allows you to make more accurate estimates of how long the work will take. 

Planning at the proposal stage is inevitably speculative, as you do not have a complete set of requirements for the software to be developed. You have to respond to a call for proposals based on a high-level description of the software functionality that is required. A plan is often a required part of a proposal, so you have to produce a credible plan for carrying out the work. If you win the contract, you then have to re-plan the project, taking into account changes since the proposal was made and new information about the system, the development process, and the development team. 

When you are bidding for a contract, you have to work out the price that you will propose to the customer for developing the software. As a starting point for calculating this price, you need to draw up an estimate of your costs for completing the project work. Estimation involves working out how much effort is required to complete each activity and, from this step, calculating the total cost of activities. You should always calculate software costs objectively, with the aim of accurately predicting the cost of developing the software. Once you have a reasonable estimate of the likely costs, you are then in a position to calculate the price that you will quote to the customer. As I discuss in the next section, many factors influence the pricing of a software project—it is not simply cost plus profit. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/07965cf42410b308a340bb6445042a4e85bd6baf796703a3daae46dc78581857.jpg)


## Overhead costs

When you estimate the costs of effort on a software project, you don’t simply multiply the salaries of the people involved by the time spent on the project. You have to take into account all of the organizational overheads (office space, administration, etc.) that must be covered by the income from a project. You calculate the costs by computing these overheads and adding a proportion to the costs of each engineer working on a project. 

http://software-engineering-book.com/web/overhead-costs/ 

You should use three main parameters when computing the costs of a software development project: 

■ effort costs (the costs of paying software engineers and managers); 

■ hardware and software costs, including hardware maintenance and software support; and 

■ travel and training costs. 

For most projects, the biggest cost is the effort cost. You have to estimate the total effort (in person-months) that is likely to be required to complete the work of a project. Obviously, you have limited information to make such an estimate. You therefore make the best possible estimate and then add contingency (extra time and effort) in case your initial estimate is optimistic. 

For commercial systems, you normally use commodity hardware, which is relatively cheap. However, software costs can be significant if you have to license middleware and platform software. Extensive travel may be needed when a project is developed at different sites. While travel costs themselves are usually a small fraction of the effort costs, the time spent traveling is often wasted and adds significantly to the effort costs of the project. You can use electronic meeting systems and other collaborative software to reduce travel and so have more time available for productive work. 

Once a contract to develop a system has been awarded, the outline project plan for the project has to be refined to create a project startup plan. At this stage, you should know more about the requirements for this system. Your aim should be to create a project plan with enough detail to help make decisions about project staffing and budgeting. You use this plan as a basis for allocating resources to the project from within the organization and to help decide if you need to hire new staff. 

The plan should also define project monitoring mechanisms. You must keep track of the progress of the project and compare actual and planned progress and costs. Although most companies have formal procedures for monitoring, a good manager should be able to form a clear picture of what is going on through informal discussions with project staff. Informal monitoring can predict potential project problems by revealing difficulties as they occur. For example, daily discussions with project staff might reveal that the team is having problems with a software fault in the communications systems. The project manager can then immediately assign a communications expert to the problem to help find and solve the problem. 

The project plan always evolves during the development process because of requirements changes, technology issues, and development problems. Development planning is intended to ensure that the project plan remains a useful document for staff to understand what is to be achieved and when it is to be delivered. Therefore, the schedule, cost estimate, and risks all have to be revised as the software is developed. 

If an agile method is used, there is still a need for a project startup plan because regardless of the approach used, the company still needs to plan how resources will be allocated to a project. However, this is not a detailed plan, and you only need to include essential information about the work breakdown and project schedule. During development, an informal project plan and effort estimates are drawn up for each release of the software, with the whole team involved in the planning process. Some aspects of agile planning have already been covered in Chapter 3, and I discuss other approaches in Section 23.4. 

## 23.1 	 Software pricing

In principle, the price of a software system developed for a customer is simply the cost of development plus profit for the developer. In practice, however, the relationship between the project cost and the price quoted to the customer is not usually so simple. When calculating a price, you take broader organizational, economic, political, and business considerations into account (Figure 23.1). You need to think about organizational concerns, the risks associated with the project, and the type of contract that will be used. These issues may cause the price to be adjusted upward or downward. 

To illustrate some of the project pricing issues, consider the following scenario: 

A small software company, PharmaSoft, employs 10 software engineers. It has just finished a large project but only has contracts in place that require five development staff. However, it is bidding for a very large contract with a major pharmaceutical company that requires 30 person-years of effort over two years. The project will not start for at least 12 months but, if granted, it will transform the finances of the company. 

PharmaSoft gets an opportunity to bid on a project that requires six people and has to be completed in 10 months. The costs (including overheads of this project) are estimated at $1.2 million. However, to improve its competitive position, PharmaSoft decides to bid a price to the customer of $0.8 million. This means that, although it loses money on this contract, it can retain specialist staff for the more profitable future projects that are likely to come on stream in a year’s time. 

<table><tr><td>Factor</td><td>Description</td></tr><tr><td>Contractual terms</td><td>A customer may be willing to allow the developer to retain ownership of the source code and reuse it in other projects. The price charged might then be reduced to reflect the value of the source code to the developer.</td></tr><tr><td>Cost estimate uncertainty</td><td>If an organization is unsure of its cost estimate, it may increase its price by a contingency over and above its normal profit.</td></tr><tr><td>Financial health</td><td>Companies with financial problems may lower their price to gain a contract. It is better to make a smaller-than-normal profit or break even than to go out of business. Cash flow is more important than profit in difficult economic times.</td></tr><tr><td>Market opportunity</td><td>A development organization may quote a low price because it wishes to move into a new segment of the software market. Accepting a low profit on one project may give the organization the opportunity to make a greater profit later. The experience gained may also help it develop new products.</td></tr><tr><td>Requirements volatility</td><td>If the requirements are likely to change, an organization may lower its price to win a contract. After the contract is awarded, high prices can be charged for changes to the requirements.</td></tr></table>


Figure 23.1 Factors affecting software pricing


This is an example of an approach to software pricing called “pricing to win.” Pricing to win means that a company has some idea of the price that the customer expects to pay and makes a bid for the contract based on the customer’s expected price. This may seem unethical and unbusinesslike, but it does have advantages for both the customer and the system provider. 

A project cost is agreed on the basis of an outline proposal. Negotiations then take place between client and customer to establish the detailed project specification. This specification is constrained by the agreed cost. The buyer and seller must agree on what is acceptable system functionality. The fixed factor in many projects is not the project requirements but the cost. The requirements may be changed so that the project costs remain within budget. 

For example, say a company (OilSoft) is bidding for a contract to develop a fuel delivery system for an oil company that schedules deliveries of fuel to its service stations. There is no detailed requirements document for this system, so OilSoft estimates that a price of $900,000 is likely to be competitive and within the oil company’s budget. After being granted the contract, OilSoft then negotiates the detailed requirements of the system so that basic functionality is delivered. It then estimates the additional costs for other requirements. 

This approach has advantages for both the software developer and the customer. The requirements are negotiated to avoid requirements that are difficult to implement and potentially very expensive. Flexible requirements make it easier to reuse software. The oil company has awarded the contract to a known company that it can trust. Furthermore, it may be possible to spread the cost of the project over several versions of the system. This may reduce the costs of system deployment and allow the client to budget for the project cost over several financial years. 

## 23.2 	 Plan-driven development

Plan-driven or plan-based development is an approach to software engineering where the development process is planned in detail. A project plan is created that records the work to be done, who will do it, the development schedule, and the work products. Managers use the plan to support project decision making and as a way of measuring progress. Plan-driven development is based on engineering project management techniques and can be thought of as the “traditional” way of managing large software development projects. Agile development involves a different planning process, discussed in Section 23.4, where decisions are delayed. 

The problem with plan-driven development is that early decisions have to be revised because of changes to the environments in which the software is developed and used. Delaying planning decisions avoids unnecessary rework. However, the arguments in favor of a plan-driven approach are that early planning allows organizational issues (availability of staff, other projects, etc.) to be taken into account. Potential problems and dependencies are discovered before the project starts, rather than once the project is underway. 

In my view, the best approach to project planning involves a sensible mixture of plan-based and agile development. The balance depends on the type of project and skills of the people who are available. At one extreme, large security and safetycritical systems require extensive up-front analysis and may have to be certified before they are put into use. These systems should be mostly plan-driven. At the other extreme, small to medium-size information systems, to be used in a rapidly changing competitive environment, should be mostly agile. Where several companies are involved in a development project, a plan-driven approach is normally used to coordinate the work across each development site. 

## 23.2.1 Project plans

In a plan-driven development project, a project plan sets out the resources available to the project, the work breakdown, and a schedule for carrying out the work. The plan should identify the approach that is taken to risk management as well as risks to the project and the software under development. The details of project plans vary depending on the type of project and organization but plans normally include the following sections: 

1. Introduction Briefly describes the objectives of the project and sets out the constraints (e.g., budget, time) that affect the management of the project. 

2. Project organization Describes the way in which the development team is organized, the people involved, and their roles in the team. 

<table><tr><td>Plan</td><td>Description</td></tr><tr><td>Configuration management plan</td><td>Describes the configuration management procedures and structures to be used.</td></tr><tr><td>Deployment plan</td><td>Describes how the software and associated hardware (if required) will be deployed in the customer&#x27;s environment. This should include a plan for migrating data from existing systems.</td></tr><tr><td>Maintenance plan</td><td>Predicts the maintenance requirements, costs, and effort.</td></tr><tr><td>Quality plan</td><td>Describes the quality procedures and standards that will be used in a project.</td></tr><tr><td>Validation plan</td><td>Describes the approach, resources, and schedule used for system validation.</td></tr></table>

## Figure 23.2 Project plan supplements

3. Risk analysis Describes possible project risks, the likelihood of these risks arising, and the risk reduction strategies (discussed in Chapter 22) that are proposed. 

4. Hardware and software resource requirements Specifies the hardware and support software required to carry out the development. If hardware has to be purchased, estimates of the prices and the delivery schedule may be included. 

5. Work breakdown Sets out the breakdown of the project into activities and identifies the inputs to and the outputs from each project activity. 

6. Project schedule Shows the dependencies between activities, the estimated time required to reach each milestone, and the allocation of people to activities. The ways in which the schedule may be presented are discussed in the next section of the chapter. 

7. Monitoring and reporting mechanisms Defines the management reports that should be produced, when these should be produced, and the project monitoring mechanisms to be used. 

The main project plan should always include a project risk assessment and a schedule for the project. In addition, you may develop a number of supplementary plans for activities such as testing and configuration management. Figure 23.2 shows some supplementary plans that may be developed. These are all usually needed in large projects developing large, complex systems. 

## 23.2.2 The planning process

Project planning is an iterative process that starts when you create an initial project plan during the project startup phase. Figure 23.3 is a UML activity diagram that shows a typical workflow for a project planning process. Plan changes are inevitable. As more information about the system and the project team becomes available during the project, you should regularly revise the plan to reflect requirements, schedule, and risk changes. Changing business goals also leads to changes in project plans. As business goals change, this could affect all projects, which may then have to be re-planned. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/0456458e0fd7575943414b9b10cd7e7069c0775b96937011e127ca1f0a417ab7.jpg)


At the beginning of a planning process, you should assess the constraints affecting the project. These constraints are the required delivery date, staff available, overall budget, available tools, and so on. In conjunction with this assessment, you should also identify the project milestones and deliverables. Milestones are points in the schedule against which you can assess progress, for example, the handover of the system for testing. Deliverables are work products that are delivered to the customer, for example, a requirements document for the system. 

The process then enters a loop that terminates when the project is complete. You draw up an estimated schedule for the project, and the activities defined in the schedule are initiated or are approved to continue. After some time (usually about two to three weeks), you should review progress and note discrepancies from the planned schedule. Because initial estimates of project parameters are inevitably approximate, minor slippages are normal and you will have to make modifications to the original plan. 

You should make realistic rather than optimistic assumptions when you are defining a project plan. Problems of some description always arise during a project, and these lead to project delays. Your initial assumptions and scheduling should therefore be pessimistic and take unexpected problems into account. You should include contingency in your plan so that if things go wrong, then your delivery schedule is not seriously disrupted. 

If there are serious problems with the development work that are likely to lead to significant delays, you need to initiate risk mitigation actions to reduce the risks of project failure. In conjunction with these actions, you also have to re-plan the project. This may involve renegotiating the project constraints and deliverables with the customer. A new schedule of when work should be completed also has to be established and agreed to with the customer. 

If this renegotiation is unsuccessful or the risk mitigation actions are ineffective, then you should arrange for a formal project technical review. The objectives of this review are to find an alternative approach that will allow the project to continue. Reviews should also check that the customer’s goals are unchanged and that the project remains aligned with these goals. 

The outcome of a review may be a decision to cancel a project. This may be a result of technical or managerial failings but, more often, is a consequence of external changes that affect the project. The development time for a large software project is often several years. During that time, the business objectives and priorities inevitably change. These changes may mean that the software is no longer required or that the original project requirements are inappropriate. Management may then decide to stop software development or to make major changes to the project to reflect the changes in the organizational objectives. 

## 23.3 	 Project scheduling

Project scheduling is the process of deciding how the work in a project will be organized as separate tasks, and when and how these tasks will be executed. You estimate the calendar time needed to complete each task and the effort required, and you suggest who will work on the tasks that have been identified. You also have to estimate the hardware and software resources that are needed to complete each task. For example, if you are developing an embedded system, you have to estimate the time that you need on specialized hardware and the costs of running a system simulator. In terms of the planning stages that I introduced in the introduction of this chapter, an initial project schedule is usually created during the project startup phase. This schedule is then refined and modified during development planning. 

Both plan-based and agile processes need an initial project schedule, although less detail is included in an agile project plan. This initial schedule is used to plan how people will be allocated to projects and to check the progress of the project against its contractual commitments. In traditional development processes, the complete schedule is initially developed and then modified as the project progresses. In agile processes, there has to be an overall schedule that identifies when the major phases of the project will be completed. An iterative approach to scheduling is then used to plan each phase. 

Scheduling in plan-driven projects (Figure 23.4) involves breaking down the total work involved in a project into separate tasks and estimating the time required to complete each task. Tasks should normally last at least a week and no longer than 2 months. Finer subdivision means that a disproportionate amount of time must be spent on re-planning and updating the project plan. The maximum amount of time for any task should be 6 to 8 weeks. If a task will take longer than this, it should be split into subtasks for project planning and scheduling. 

Some of these tasks are carried out in parallel, with different people working on different components of the system. You have to coordinate these parallel tasks and organize the work so that the workforce is used optimally and you don’t introduce unnecessary dependencies between the tasks. It is important to avoid a situation where the whole project is delayed because a critical task is unfinished. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/7124f312b2d29534084f1c9d9a42b6290def2edaacf15392f7106ad7ee8f80d6.jpg)



Figure 23.4 The project scheduling process


If a project is technically advanced, initial estimates will almost certainly be optimistic even when you try to consider all eventualities. In this respect, software scheduling is no different from scheduling any other type of large advanced project. New aircraft, bridges, and even new models of cars are frequently late because of unanticipated problems. Schedules, therefore, must be continually updated as better progress information becomes available. If the project being scheduled is similar to a previous project, previous estimates may be reused. However, projects may use different design methods and implementation languages, so experience from previous projects may not be applicable in the planning of a new project. 

When you are estimating schedules, you must take into account the possibility that things will go wrong. People working on a project may fall ill or leave, hardware may fail, and essential support software or hardware may be delivered late. If the project is new and technically advanced, parts of it may turn out to be more difficult and take longer than originally anticipated. 

A good rule of thumb is to estimate as if nothing will go wrong and then increase your estimate to cover anticipated problems. A further contingency factor to cover unanticipated problems may also be added to the estimate. This extra contingency factor depends on the type of project, the process parameters (deadline, standards, etc.), and the quality and experience of the software engineers working on the project. Contingency estimates may add 30 to 50% to the effort and time required for the project. 

## 23.3.1 Schedule presentation

Project schedules may simply be documented in a table or spreadsheet showing the tasks, estimated effort, duration, and task dependencies (Figure 23.5). However, this style of presentation makes it difficult to see the relationships and dependencies between the different activities. For this reason, alternative graphical visualizations of project schedules have been developed that are often easier to read and understand. Two types of visualization are commonly used: 

1. Calendar-based bar charts show who is responsible for each activity, the expected elapsed time, and when the activity is scheduled to begin and end. Bar charts are also called Gantt charts, after their inventor, Henry Gantt. 

<table><tr><td>Task</td><td>Effort (person-days)</td><td>Duration (days)</td><td>Dependencies</td></tr><tr><td>T1</td><td>15</td><td>10</td><td></td></tr><tr><td>T2</td><td>8</td><td>15</td><td></td></tr><tr><td>T3</td><td>20</td><td>15</td><td>T1 (M1)</td></tr><tr><td>T4</td><td>5</td><td>10</td><td></td></tr><tr><td>T5</td><td>5</td><td>10</td><td>T2, T4 (M3)</td></tr><tr><td>T6</td><td>10</td><td>5</td><td>T1, T2 (M4)</td></tr><tr><td>T7</td><td>25</td><td>20</td><td>T1 (M1)</td></tr><tr><td>T8</td><td>75</td><td>25</td><td>T4 (M2)</td></tr><tr><td>T9</td><td>10</td><td>15</td><td>T3, T6 (M5)</td></tr><tr><td>T10</td><td>20</td><td>15</td><td>T7, T8 (M6)</td></tr><tr><td>T11</td><td>10</td><td>10</td><td>T9 (M7)</td></tr><tr><td>T12</td><td>20</td><td>10</td><td>T10, T11 (M8)</td></tr></table>


Figure 23.5 Tasks, durations, and dependencies


2. Activity networks show the dependencies between the different activities making up a project. These networks are described in an associated web section. 

Project activities are the basic planning element. Each activity has: 

■ a duration in calendar days or months; 

■ an effort estimate, which shows the number of person-days or person-months to complete the work; 

■ a deadline by which the activity should be complete; and 

■ a defined endpoint, which might be a document, the holding of a review meeting, the successful execution of all tests, or the like. 

When planning a project, you may decide to define project milestones. A milestone is a logical end to a stage of the project where the progress of the work can be reviewed. Each milestone should be documented by a brief report (often simply an email) that summarizes the work done and whether or not the work has been completed as planned. Milestones may be associated with a single task or with groups of related activities. For example, in Figure 23.5, milestone M1 is associated with task T1 and marks the end of that activity. Milestone M3 is associated with a pair of tasks T2 and T4; there is no individual milestone at the end of these tasks. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/0c7bfa8ff981567f3ee62508ff674fcabe3f7fa4d4b937268feaa165d517371c.jpg)


## Activity charts

An activity chart is a project schedule representation that presents the project plan as a directed graph. It shows which tasks can be carried out in parallel and those that must be executed in sequence due to their dependencies on earlier activities. If a task is dependent on several other tasks, then all of these tasks must be completed before it can start. The “critical path” through the activity chart is the longest sequence of dependent tasks. This defines the project duration. 

http://software-engineering-book.com/web/planning-activities/ 

Some activities create project deliverables—outputs that are delivered to the software customer. Usually, the deliverables that are required are specified in the project contract, and the customer’s view of the project’s progress depends on these deliverables. Milestones and deliverables are not the same thing. Milestones are short reports that are used for progress reporting, whereas deliverables are more substantial project outputs such as a requirements document or the initial implementation of a system. 

Figure 23.5 shows a hypothetical set of tasks, their estimated effort and duration, and task dependencies. From this table, you can see that task T3 is dependent on task T1. This means that task T1 has to be completed before T3 starts. For example, T1 might be the selection of a system for reuse and T3, the configuration of the selected system. You can’t start system configuration until you have chosen and installed the application system to be modified. 

Notice that the estimated duration for some tasks is more than the effort required and vice versa. If the effort is less than the duration, the people allocated to that task are not working full time on it. If the effort exceeds the duration, this means that several team members are working on the task at the same time. 

Figure 23.6 takes the information in Figure 23.5 and presents the project schedule as a bar chart showing a project calendar and the start and finish dates of tasks. Reading from left to right, the bar chart clearly shows when tasks start and end. The milestones (M1, M2, etc.) are also shown on the bar chart. Notice that tasks that are independent may be carried out in parallel. For example, tasks T1, T2, and T4 all start at the beginning of the project. 

As well as planning the delivery schedule for the software, project managers have to allocate resources to tasks. The key resource is, of course, the software engineers who will do the work. They have to be assigned to project activities. The resource allocation can be analyzed by project management tools, and a bar chart can be generated showing when staff are working on the project (Figure 23.7). People may be working on more than one task at the same time, and sometimes they are not working on the project. They may be on holiday, working on other projects, or attending training courses. I show part-time assignments using a diagonal line crossing the bar. 

Large organizations usually employ a number of specialists who work on a project when needed. In Figure 23.7, you can see that Mary is a specialist who works on only a single task (T5) in the project. The use of specialists is unavoidable when complex systems are being developed, but it can lead to scheduling problems. If one project is delayed while a specialist is working on it, this may affect other projects where the specialist is also required. These projects may be delayed because the specialist is not available. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/468f4d4ca30e7191b86e0e4c6f09cbf90b69e8904a73fa5f08930b40c848b007.jpg)



Figure 23.6 Activity bar chart


If a task is delayed, later tasks that are dependent on it may be affected. They cannot start until the delayed task is completed. Delays can cause serious problems with staff allocation, especially when people are working on several projects at the same time. If a task (T) is delayed, the people allocated to it may be assigned to other work (W). To complete this work may take longer than the delay, but, once assigned, they cannot simply be reassigned back to the original task. This may then lead to further delays in T as they complete W. 

Normally, you should use a project planning tool, such as the Basecamp or Microsoft project, to create, update, and analyze project schedule information. Project management tools usually expect you to input project information into a table, and they create a database of project information. Bar charts and activity charts can then be generated automatically from this database. 

<table><tr><td>Week 0</td><td>1</td><td>2</td><td>3</td><td>4</td><td>5</td><td>6</td><td>7</td><td>8</td><td>9</td><td>10</td><td>11</td></tr><tr><td>Jane</td><td colspan="2">T1</td><td colspan="3">T3</td><td colspan="2">T9</td><td>T10</td><td></td><td colspan="2">T12</td></tr><tr><td>Ali</td><td colspan="2">T1</td><td colspan="5">T8</td><td></td><td></td><td rowspan="3"></td><td rowspan="3"></td></tr><tr><td>Geetha</td><td colspan="3">T2</td><td>T6</td><td colspan="2">T7</td><td colspan="3">T10</td></tr><tr><td>Maya</td><td colspan="2"></td><td>T3</td><td></td><td></td><td></td><td></td><td></td><td></td></tr><tr><td>Fred</td><td colspan="2">T4</td><td colspan="5">T8</td><td colspan="2">T11</td><td colspan="2">T12</td></tr><tr><td>Mary</td><td colspan="2"></td><td colspan="3">T5</td><td></td><td></td><td></td><td></td><td rowspan="2"></td><td rowspan="2"></td></tr><tr><td>Hong</td><td colspan="2"></td><td colspan="3">T7</td><td></td><td></td><td></td><td></td></tr></table>


Figure 23.7 Staff allocation chart


## 23.4 	 Agile planning

Agile methods of software development are iterative approaches where the software is developed and delivered to customers in increments. Unlike plan-driven approaches, the functionality of these increments is not planned in advance but is decided during the development. The decision on what to include in an increment depends on progress and on the customer’s priorities. The argument for this approach is that the customer’s priorities and requirements change, so it makes sense to have a flexible plan that can accommodate these changes. Cohn’s book (Cohn 2005) is an excellent introduction to agile planning. 

Agile development methods such as Scrum (Rubin 2013) and Extreme Programming (Beck and Andres 2004) have a two-stage approach to planning, corresponding to the startup phase in plan-driven development and development planning: 

1. Release planning, which looks ahead for several months and decides on the features that should be included in a release of a system. 

2. Iteration planning, which has a shorter term outlook and focuses on planning the next increment of a system. This usually represents 2 to 4 weeks of work for the team. 

I have already explained the Scrum approach to planning in Chapter 3, which is based on project backlogs and daily reviews of work to be done. It is primarily geared to iteration planning. Another approach to agile planning, which was developed as part of Extreme Programming, is based on user stories. The so-called planning game can be used in both release planning and iteration planning. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/c8a564a02eab906b8e18f7ad145acc41830c8354397ca1a8b2df82ea25e2b7d5.jpg)


The basis of the planning game (Figure 23.8) is a set of user stories (see Chapter 3) that cover all of the functionality to be included in the final system. The development team and the software customer work together to develop these stories. The team members read and discuss the stories and rank them based on the amount of time they think it will take to implement the story. Some stories may be too large to implement in a single iteration, and these are broken down into smaller stories. 

The problem with ranking stories is that people often find it difficult to estimate how much effort or time is needed to do something. To make this easier, relative ranking may be used. The team compares stories in pairs and decides which will take the most time and effort, without assessing exactly how much effort will be required. At the end of this process, the list of stories has been ordered, with the stories at the top of the list taking the most effort to implement. The team then allocates notional effort points to all of the stories in the list. A complex story may have 8 points and a simple story 2 points. 

Once the stories have been estimated, the relative effort is translated into the first estimate of the total effort required by using the idea of “velocity.” Velocity is the number of effort points implemented by the team, per day. This can be estimated either from previous experience or by developing one or two stories to see how much time is required. The velocity estimate is approximate but is refined during the development process. Once you have a velocity estimate, you can calculate the total effort in person-days to implement the system. 

Release planning involves selecting and refining the stories that will reflect the features to be implemented in a release of a system and the order in which the stories should be implemented. The customer has to be involved in this process. A release date is then chosen, and the stories are examined to see if the effort estimate is consistent with that date. If not, stories are added or removed from the list. 

Iteration planning is the first stage in developing a deliverable system increment. Stories to be implemented during that iteration are chosen, with the number of stories reflecting the time to deliver an workable system (usually 2 or 3 weeks) and the team’s velocity. When the delivery date is reached, the development iteration is complete, even if all of the stories have not been implemented. The team considers the stories that have been implemented and adds up their effort points. The velocity can then be recalculated, and this measure is used in planning the next version of the system. 

At the start of each development iteration, there is a task planning stage where the developers break down stories into development tasks. A development task should take 4–16 hours. All of the tasks that must be completed to implement all of the stories in that iteration are listed. The individual developers then sign up for the specific tasks that they will implement. Each developer knows their individual velocity and so should not sign up for more tasks than they can implement in the time allotted. 

This approach to task allocation has two important benefits: 

1. The whole team gets an overview of the tasks to be completed in an iteration. They therefore have an understanding of what other team members are doing and who to talk to if task dependencies are identified. 

2. Individual developers choose the tasks to implement; they are not simply allocated tasks by a project manager. They therefore have a sense of ownership in these tasks, and this is likely to motivate them to complete the task. 

Halfway through an iteration, progress is reviewed. At this stage, half of the story effort points should have been completed. So, if an iteration involves 24 story points and 36 tasks, 12 story points and 18 tasks should have been completed. If this is not the case, then there has to be discussions with the customer about which stories should be removed from the system increment that is being developed. 

This approach to planning has the advantage that a software increment is always delivered at the end of each project iteration. If the features to be included in the increment cannot be completed in the time allowed, the scope of the work is reduced. The delivery schedule is never extended. However, this can cause problems as it means that customer plans may be affected. Reducing the scope may create extra work for customers if they have to use an incomplete system or change the way they work between one release of the system and another. 

A major difficulty in agile planning is that it relies on customer involvement and availability. This involvement can be difficult to arrange, as customer representatives sometimes have to prioritize other work and are not available for the planning game. Furthermore, some customers may be more familiar with traditional project plans and may find it difficult to engage in an agile planning process. 

Agile planning works well with small, stable development teams that can get together and discuss the stories to be implemented. However, where teams are large and/or geographically distributed, or when team membership changes frequently, it is practically impossible for everyone to be involved in the collaborative planning that is essential for agile project management. Consequently, large projects are usually planned using traditional approaches to project management. 

## 23.5 	 Estimation techniques

Estimating project schedules is difficult. You have to make initial estimates on the basis of an incomplete user requirements definition. The software may have to run on unfamiliar platforms or use new development technology. The people involved in the project and their skills will probably not be known. There are so many uncertainties that it is impossible to estimate system development costs accurately during the early stages of a project. Nevertheless, organizations need to make software effort and cost estimates. Two types of techniques can be used for making estimates: 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/6e6279e855579d31889cecea464dcffe8cb3d1583acdc2849a13034dd1c3ed24.jpg)


1. Experience-based techniques The estimate of future effort requirements is based on the manager’s experience of past projects and the application domain. Essentially, the manager makes an informed judgment of what the effort requirements are likely to be. 

2. Algorithmic cost modeling In this approach, a formulaic approach is used to compute the project effort based on estimates of product attributes, such as size, process characteristics, and experience of staff involved. 

In both cases, you need to use your judgment to estimate either the effort directly or the project and product characteristics. In the startup phase of a project, these estimates have a wide margin of error. Based on data collected from a large number of projects, Boehm et al. (B. Boehm et al. 1995) discovered that startup estimates vary significantly. If the initial estimate of effort required is x months of effort, they found that the range may be from 0.25x to 4x of the actual effort as measured when the system was delivered. During development planning, estimates become more and more accurate as the project progresses (Figure 23.9). 

Experience-based techniques rely on the manager’s experience of past projects and the actual effort expended in these projects on activities that are related to software development. Typically, you identify the deliverables to be produced in a project and the different software components or systems that are to be developed. You document these in a spreadsheet, estimate them individually, and compute the total effort required. It usually helps to get a group of people involved in the effort estimation and to ask each member of the group to explain their estimate. This often reveals factors that others have not considered, and you then iterate toward an agreed group estimate. 

The difficulty with experience-based techniques is that a new software project may not have much in common with previous projects. Software development changes very quickly, and a project will often use unfamiliar techniques such as web services, application system configuration, or HTML5. If you have not worked with these techniques, your previous experience may not help you to estimate the effort required, making it more difficult to produce accurate costs and schedule estimates. 

It is impossible to say whether experience-based or algorithmic approaches are more accurate. Project estimates are often self-fulfilling. The estimate is used to define the project budget, and the product is adjusted so that the budget figure is real ized. A project that is within budget may have achieved this at the expense of features in the software being developed. 

To make a comparison of the accuracy of these techniques, a number of controlled experiments would be required where several techniques were used independently to estimate the project effort and costs. No changes to the project would be allowed, and the final effort could them be compared. The project manager would not know the effort estimates, so no bias would be introduced. However, this scenario is completely impossible in real projects, so we will never have an objective comparison of these approaches. 

## 23.5.1 Algorithmic cost modeling

Algorithmic cost modeling uses a mathematical formula to predict project costs based on estimates of the project size, the type of software being developed, and other team, process, and product factors. Algorithmic cost models are developed by analyzing the costs and attributes of completed projects, then finding the closest-fit formula to the actual costs incurred. 

Algorithmic cost models are primarily used to make estimates of software development costs. However, Boehm and his collaborators (B. W. Boehm et al. 2000) discuss a range of other uses for these models, such as the preparation of estimates for investors in software companies, alternative strategies to help assess risks and to inform decisions about reuse, redevelopment, or outsourcing. 

Most algorithmic models for estimating effort in a software project are based on a simple formula: 

$$
\text { Effort } = A \times \text { Size } ^ {B} \times M
$$

A: a constant factor, which depends on local organizational practices and the type of software that is developed. 

Size: an assessment of the code size of the software or a functionality estimate expressed in function or application points. 

B: represents the complexity of the software and usually lies between 1 and 1.5. 

M: is a factor that takes into account process, product and development attributes, such as the dependability requirements for the software and the experience of the development team. These attributes may increase or decrease the overall difficulty of developing the system. 

The number of lines of source code (SLOC) in the delivered system is the fundamental size metric that is used in many algorithmic cost models. To estimate the number of lines of code in a system, you may use a combination of approaches: 

1. Compare the system to be developed with similar systems and use their code size as the basis for your estimate. 

2. Estimate the number of function or application points in the system (see the following section) and formulaically convert these to lines of code in the programming language used. 

3. Rank the system components using judgment of their relative sizes and use a known reference component to translate this ranking to code sizes. 

Most algorithmic estimation models have an exponential component (B in the above equation) that increases with the size and complexity of the system. This reflects the fact that costs do not usually increase linearly with project size. As the size and complexity of the software increase, extra costs are incurred because of the communication overhead of larger teams, more complex configuration management, more difficult system integration, and so on. The more complex the system, the more these factors affect the cost. 

The idea of using a scientific and objective approach to cost estimation is an attractive one, but all algorithmic cost models suffer from two key problems: 

1. It is practically impossible to estimate Size accurately at an early stage in a project, when only the specification is available. Function-point and applicationpoint estimates (see later) are easier to produce than estimates of code size but are also usually inaccurate. 

2. The estimates of the complexity and process factors contributing to B and M are subjective. Estimates vary from one person to another, depending on their background and experience of the type of system that is being developed. 

Accurate code size estimation is difficult at an early stage in a project because the size of the final program depends on design decisions that may not have been made when the estimate is required. For example, an application that requires high-performance data management may either implement its own data management system or use a commercial database system. In the initial cost estimation, you are unlikely to know if there is a commercial database system that performs well enough to meet the performance requirements. You therefore don’t know how much data management code will be included in the system. 

The programming language used for system development also affects the number of lines of code to be developed. A language like Java might mean that more lines of code are necessary than if C (say) was used. However, this extra code allows more compile-time checking, so validation costs are likely to be reduced. It is not clear how this should be taken into account in the estimation process. Code reuse also 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/82197cd372f7a6f46fc95aaa4470b9fe4d651353b1d3eba1593a3e77a216db27.jpg)


## Software productivity

Software productivity is an estimate of the average amount of development work that software engineers complete in a week or a month. It is therefore expressed as lines of code/month, function points/month, and so forth 

However, while productivity can be easily measured where there is a tangible outcome (e.g., an administrator processes N travel claims/day), software productivity is more difficult to define. Different people may implement the same functionality in different ways, using different numbers of lines of code. The quality of the code is also important but is, to some extent, subjective. Therefore, you can’t really compare the productivity of individual engineers. It only makes sense to use productivity measures with large groups. 

http://software-engineering-book.com/web/productivity/ 

makes a difference, and some models explicitly estimate the number of lines of code reused. However, if application systems or external services are reused, it is very difficult to compute the number of lines of source code that these replace. 

Algorithmic cost models are a systematic way to estimate the effort required to develop a system. However, these models are complex and difficult to use. There are many attributes and considerable scope for uncertainty in estimating their values. This complexity means that the practical application of algorithmic cost modeling has been limited to a relatively small number of large companies, mostly working in defense and aerospace systems engineering. 

Another barrier that discourages the use of algorithmic models is the need for calibration. Model users should calibrate their model and the attribute values using their own historical project data, as this reflects local practice and experience. However, very few organizations have collected enough data from past projects in a form that supports model calibration. Practical use of algorithmic models, therefore, has to start with the published values for the model parameters. It is practically impossible for a modeler to know how closely these relate to his or her organization. 

If you use an algorithmic cost estimation model, you should develop a range of estimates (worst, expected, and best) rather than a single estimate and apply the costing formula to all of them. Estimates are most likely to be accurate when you understand the type of software that is being developed and have calibrated the costing model using local data, or when programming language and hardware choices are predefined. 

## 23.6 	 COCOMO cost modeling

The best known algorithmic cost modeling technique and tool is the COCOMO II model. This empirical model was derived by collecting data from a large number of software projects of different sizes. These data were analyzed to discover the formulas that were the best fit to the observations. These formulas linked the size of the 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/b3f37c6139dbb2061b1907941c6f0f77e15113c06fb7d1abe3c8acce9b66de1c.jpg)


## Figure 23.10 COCOMO estimation models

system and product, project, and team factors to the effort to develop the system. COCOMO II is a freely available model that is supported with open-source tools. 

COCOMO II was developed from earlier COCOMO (Constructive Cost Modeling) cost estimation models, which were largely based on original code development (B. W. Boehm 1981; B. Boehm and Royce 1989). The COCOMO II model takes into account modern approaches to software development, such as rapid development using dynamic languages, development with reuse, and database programming. COCOMO II embeds several submodels based on these techniques, which produce increasingly detailed estimates. 

The submodels (Figure 23.10) that are part of the COCOMO II model are: 

1. An application composition model This models the effort required to develop systems that are created from reusable components, scripting, or database programming. Software size estimates are based on application points, and a simple size/productivity formula is used to estimate the effort required. 

2. An early design model This model is used during early stages of the system design after the requirements have been established. The estimate is based on the standard estimation formula that I discussed in the introduction of this chapter, with a simplified set of seven multipliers. Estimates are based on function points, which are then converted to number of lines of source code. 

Function points are a language-independent way of quantifying program functionality. You compute the total number of function points in a program by measuring or estimating the number of external inputs and outputs, user interactions, external interfaces, and files or database tables used by the system. 

3. A reuse model This model is used to compute the effort required to integrate reusable components and/or automatically generated program code. It is normally used in conjunction with the post-architecture model. 

4. A post-architecture model Once the system architecture has been designed, a more accurate estimate of the software size can be made. Again, this model uses the standard formula for cost estimation discussed above. However, it includes a more extensive set of 17 multipliers reflecting personnel capability, product, and project characteristics. 

Of course, in large systems, different parts of the system may be developed using different technologies, and you may not have to estimate all parts of the system to the same level of accuracy. In such cases, you can use the appropriate submodel for each part of the system and combine the results to create a composite estimate. 

The COCOMO II model is a very complex model and, to make it easier to explain, I have simplified its presentation. You could use the models as I have explained them here for simple cost estimation. However, to use COCOMO properly, you should refer to Boehm’s book and the manual for the COCOMO II model (B. W. Boehm et al. 2000; Abts et al. 2000). 

## 23.6.1 The application composition model

The application composition model was introduced into COCOMO II to support the estimation of effort required for prototyping projects and for projects where the software is developed by composing existing components. It is based on an estimate of weighted application points (sometimes called object points), divided by a standard estimate of application point productivity (B. W. Boehm et al. 2000). The number of application points in a program is derived from four simpler estimates: 

■ the number of separate screens or web pages that are displayed; 

■ the number of reports that are produced; 

■ the number of modules in imperative programming languages (such as Java); and 

■ the number of lines of scripting language or database programming code. 

This estimate is then adjusted according to the difficulty of developing each application point. Productivity depends on the developer’s experience and capability as well as the capabilities of the software tools (ICASE) used to support development. Figure 23.11 shows the levels of application-point productivity suggested by the COCOMO model developers. 

Application composition usually relies on reusing existing software and configuring application systems. Some of the application points in the system will therefore be implemented using reusable components. Consequently, you have to adjust the estimate to take into account the percentage of reuse expected. Therefore, the final formula for effort computation for system prototypes is: 

<table><tr><td>Developer&#x27;s experience and capability</td><td>Very low</td><td>Low</td><td>Nominal</td><td>High</td><td>Very high</td></tr><tr><td>ICASE maturity and capability</td><td>Very low</td><td>Low</td><td>Nominal</td><td>High</td><td>Very high</td></tr><tr><td>PROD (NAP/month)</td><td>4</td><td>7</td><td>13</td><td>25</td><td>50</td></tr></table>


Figure 23.11 Applicationpoint productivity


$$
\mathrm{PM} = (\mathrm{NAP} \times (1 - \% \text {reuse} / 1 0 0)) / \text {PROD}
$$

PM: the effort estimate in person-months. 

NAP: the total number of application points in the delivered system. 

%reuse: an estimate of the amount of reused code in the development. 

PROD: the application-point productivity as shown in Figure 23.11. 

## 23.6.2 The early design model

This model may be used during the early stages of a project, before a detailed architectural design for the system is available. The early design model assumes that user requirements have been agreed and initial stages of the system design process are underway. Your goal at this stage should be to make a quick and approximate cost estimate. Therefore, you have to make simplifying assumptions, such as the assumption that there is no effort involved in integrating reusable code. 

Early design estimates are most useful for option exploration where you need to compare different ways of implementing the user requirements. The estimates produced at this stage are based on the standard formula for algorithmic models, namely: 

$$
\text { Effort } = \mathsf {A} \times \text { Size } ^ {\mathsf {B}} \times \mathsf {M}
$$

Based on his own large dataset, Boehm proposed that the co-efficient A should be 2.94. The size of the system is expressed in KSLOC, which is the number of thousands of lines of source code. You calculate KSLOC by estimating the number of function points in the software. You then use standard tables, which relate software size to function points for different programming languages (QSM 2014) to compute an initial estimate of the system size in KSLOC. 

The exponent B reflects the increased effort required as the size of the project increases. This can vary from 1.1 to 1.24 depending on the novelty of the project, the development flexibility, the risk resolution processes used, the cohesion of the development team, and the process maturity level (see web Chapter 26) of the organization. I discuss how the value of this exponent is calculated using these parameters in the description of the COCOMO II post-architecture model. 

This results in an effort computation as follows: 

PM 5 2.94 3 Size<sup>(1.1</sup> <sup>to</sup> <sup>1.24)</sup> 3 M 

M 5 PERS 3 PREX 3 RCPX 3 RUSE 3 PDIF 3 SCED 3 FSIL 

PERS: personnel capability 

PREX: personnel experience 

RCPX: product reliability and complexity 

RUSE: reuse required 

PDIF: platform difficulty 

SCED: schedule 

FSIL: support facilities 

The multiplier M is based on seven project and process attributes that increase or decrease the estimate. I explain these attributes on the book’s web pages. You estimate values for these attributes using a six-point scale, where 1 corresponds to “very low” and 6 corresponds to “very high”; for example, PERS = 6 means that expert staff are available to work on the project. 

## 23.6.3 The reuse model

The COCOMO reuse model is used to estimate the effort required to integrate reusable or generated code. As I have discussed in Chapter 15, software reuse is now the norm in all software development. Most large systems include a significant amount of code that has been reused from previous development projects. 

COCOMO II considers two types of reused code. Black-box code is code that can be reused without understanding the code or making changes to it. Examples of black-box code are components that are automatically generated from UML models or application libraries such as graphics libraries. It is assumed that the development effort for blackbox code is zero. Its size is not taken into account in the overall effort computation. 

White-box code is reusable code that has to be adapted to integrate it with new code or other reused components. Development effort is required for reuse because the code has to be understood and modified before it can work correctly in the system. White-box code could be automatically generated code that needs manual changes or additions. Alternatively, it can be reused components from other systems that have to be modified in the system that is being developed. 

Three factors contribute to the effort involved in reusing white-box code components: 

1. The effort involved in assessing whether or not a component could be reused in a system that is being developed. 

2. The effort required to understand the code that is being reused. 

3. The effort required to modify the reused code to adapt it and integrate it with the system being developed. 

The development effort in the reuse model is calculated using the COCOMO early design model and is based on the total number of lines of code in the system. The code size includes new code developed for components that are not reused plus an additional factor that allows for the effort involved in reusing and integrating existing code. This additional factor is called ESLOC, the equivalent number of lines of new source code. That is, you express the reuse effort as the effort that would be involved in developing some additional source code. 

The formula used to calculate the source code equivalence is: 

$$
\mathrm{ESLOC} = (\text { ASLOC } \times (1 - \mathrm{AT} / 1 0 0) \times \mathrm{AAM})
$$

ESLOC: the equivalent number of lines of new source code. 

ASLOC: an estimate of the number of lines of code in the reused components that have to be changed. 

AT: the percentage of reused code that can be modified automatically. 

AAM: an Adaptation Adjustment Multiplier that reflects the additional effort required to reuse components. 

In some cases, the adjustments required to reuse code are syntactic and can be implemented by an automated tool. These do not involve significant effort, so you should estimate what fraction of the changes made to reused code can be automated (AT). This reduces the total number of lines of code that have to be adapted. 

The Adaptation Adjustment Multiplier (AAM) adjusts the estimate to reflect the additional effort required to reuse code. The COCOMO model documentation (Abts et al. 2000) discusses in detail how AAM should be calculated. Simplistically, AAM is the sum of three components: 

1. An assessment factor (referred to as AA) that represents the effort involved in deciding whether or not to reuse components. AA varies from 0 to 8 depending on the amount of time you need to spend looking for and assessing potential candidates for reuse. 

2. An understanding component (referred to as SU) that represents the costs of understanding the code to be reused and the familiarity of the engineer with the code that is being reused. SU ranges from 50 for complex, unstructured code to 10 for well-written, object-oriented code. 

3. An adaptation component (referred to as AAF) that represents the costs of making changes to the reused code. These include design, code, and integration changes. 

Once you have calculated a value for ESLOC, you apply the standard estimation formula to calculate the total effort required, where the Size parameter = ESLOC. Therefore, the formula to estimate the reuse effort is: 

$$
\text { Effort } = A \times E S L O C ^ {B} \times M
$$

where A, B, and M have the same values as used in the early design model. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/3996afedb3f0d28e80f27b4602c8c7be1d19f8681ca26d1f35d7d4e91f410467.jpg)


## COCOMO cost drivers

COCOMO II cost drivers are attributes that reflect some of the product, team, process, and organizational factors that affect the amount of effort needed to develop a software system. For example, if a high level of reliability is required, extra effort will be needed; if there is a need for rapid delivery, extra effort will be required; if the team members change, extra effort will be required. 

There are 17 of these attributes in the COCOMO II model, which have been assigned estimated values by the model developers. 

http://software-engineering-book.com/web/cost-drivers/ 

## 23.6.4 The post-architecture level

The post-architecture model is the most detailed of the COCOMO II models. It is used when you have an initial architectural design for the system. The starting point for estimates produced at the post-architecture level is the same basic formula used in the early design estimates: 

$$
\mathsf {P M} = \mathsf {A} \times \mathsf {S i z e} ^ {\mathsf {B}} \times \mathsf {M}
$$

By this stage in the process, you should be able to make a more accurate estimate of the project size, as you know how the system will be decomposed into subsystems and components. You make this estimate of the overall code size by adding three code size estimates: 

1. An estimate of the total number of lines of new code to be developed (SLOC). 

2. An estimate of the reuse costs based on an equivalent number of source lines of code (ESLOC), calculated using the reuse model. 

3. An estimate of the number of lines of code that may be changed because of changes to the system requirements. 

The final component in the estimate—the number of lines of modified code— reflects the fact that software requirements always change. This leads to rework and development of extra code, which you have to take into account. Of course there will often be even more uncertainty in this figure than in the estimates of new code to be developed. 

The exponent term (B) in the effort computation formula is related to the levels of project complexity. As projects become more complex, the effects of increasing system size become more significant. The value of the exponent B is based on five factors, as shown in Figure 23.12. These factors are rated on a sixpoint scale from 0 to 5, where 0 means “extra high” and 5 means “very low.” To calculate B, you add the ratings, divide them by 100, and add the result to 1.01 to get the exponent that should be used. 

<table><tr><td>Scale factor</td><td>Explanation</td></tr><tr><td>Architecture/risk resolution</td><td>Reflects the extent of risk analysis carried out. Very low means little analysis; extra-high means a complete and thorough risk analysis.</td></tr><tr><td>Development flexibility</td><td>Reflects the degree of flexibility in the development process. Very low means a prescribed process is used; extra-high means that the client sets only general goals.</td></tr><tr><td>Precedentedness</td><td>Reflects the previous experience of the organization with this type of project. Very low means no previous experience; extra-high means that the organization is completely familiar with this application domain.</td></tr><tr><td>Team cohesion</td><td>Reflects how well the development team knows each other and works together. Very low means very difficult interactions; extra-high means an integrated and effective team with no communication problems.</td></tr><tr><td>Process maturity</td><td>Reflects the process maturity of the organization as discussed in web chapter 26. The computation of this value depends on the CMM Maturity Questionnaire, but an estimate can be achieved by subtracting the CMM process maturity level from 5.</td></tr></table>


Figure 23.12 Scale factors used in the exponent computation in the post-architecture model


For example, imagine that an organization is taking on a project in a domain in which it has little previous experience. The project client has not defined the process to be used or allowed time in the project schedule for significant risk analysis. A new development team must be put together to implement this system. The organization has recently put in place a process improvement program and has been rated as a Level 2 organization according to the SEI capability assessment, as discussed in Chapter 26 (web chapter). These characteristics lead to estimates of the ratings used in exponent calculation as follows: 

1. Precedentedness, rated low (4). This is a new project for the organization. 

2. Development flexibility, rated very high (1). There is no client involvement in the development process, so there are few externally imposed changes. 

3. Architecture/risk resolution, rated very low (5). There has been no risk analysis carried out. 

4. Team cohesion, rated nominal (3). This is a new team, so there is no information available on cohesion. 

5. Process maturity, rated nominal (3). Some process control is in place. 

The sum of these values is 16. You then calculate the final value of the exponent by dividing this sum by 100 and adding 0.01 to the result. The adjusted value of B is therefore 1.17. 

The overall effort estimate is refined using an extensive set of 17 product, process, and organizational attributes (see breakout box) rather than the seven attributes used in the early design model. You can estimate values for these attributes because you have more information about the software itself, its non-functional requirements, the development team, and the development process. 

<table><tr><td>Exponent value</td><td>1.17</td></tr><tr><td>System size (including factors for reuse and requirements volatility)</td><td>128 KLOC</td></tr><tr><td>Initial COCOMO estimate without cost drivers</td><td>730 person-months</td></tr><tr><td>Reliability</td><td>Very high, multiplier = 1.39</td></tr><tr><td>Complexity</td><td>Very high, multiplier = 1.3</td></tr><tr><td>Memory constraint</td><td>High, multiplier = 1.21</td></tr><tr><td>Tool use</td><td>Low, multiplier = 1.12</td></tr><tr><td>Schedule</td><td>Accelerated, multiplier = 1.29</td></tr><tr><td>Adjusted COCOMO estimate</td><td>2306 person-months</td></tr><tr><td>Reliability</td><td>Very low, multiplier = 0.75</td></tr><tr><td>Complexity</td><td>Very low, multiplier = 0.75</td></tr><tr><td>Memory constraint</td><td>None, multiplier = 1</td></tr><tr><td>Tool use</td><td>Very high, multiplier = 0.72</td></tr><tr><td>Schedule</td><td>Normal, multiplier = 1</td></tr><tr><td>Adjusted COCOMO estimate</td><td>295 person-months</td></tr></table>


Figure 23.13 The effect of cost drivers on effort estimates 


Figure 23.13 shows how the cost driver attributes influence effort estimates. Assume that the exponent value is 1.17 as discussed in the above example. Reliability (RELY), complexity (CPLX), storage (STOR), tools (TOOL), and schedule (SCED) are the key cost drivers in the project. All of the other cost drivers have a nominal value of 1, so they do not affect the effort computation. 

In Figure 23.13, I have assigned maximum and minimum values to the key cost drivers to show how they influence the effort estimate. The values used are those from the COCOMO II reference manual (Abts et al. 2000). You can see that high values for the cost drivers lead an effort estimate that is more than three times the initial estimate, whereas low values reduce the estimate to about one third of the original. This highlights the significant differences between different types of project and the difficulties of transferring experience from one application domain to another. 

## 23.6.5 Project duration and staffing

As well as estimating the overall costs of a project and the effort that is required to develop a software system, project managers must also estimate how long the software will take to develop and when staff will be needed to work on the project. Increasingly, organizations are demanding shorter development schedules so that their products can be brought to market before their competitor’s. 

The COCOMO model includes a formula to estimate the calendar time required to complete a project: 

$$
\mathrm{TDEV} = 3 \times (\mathrm{PM}) ^ {(0. 3 3 + 0. 2 * (B - 1. 0 1))}
$$

TDEV: the nominal schedule for the project, in calendar months, ignoring any multiplier that is related to the project schedule. 

PM: the effort computed by the COCOMO model. 

B: a complexity-related exponent, as discussed in section 23.5.2. 

$$
\mathrm{If} \mathsf {B} = 1. 1 7 \mathrm{and} \mathsf {P M} = 6 0 \mathrm{then}
$$

$$
\mathrm{TDEV} = 3 \times (6 0) ^ {0. 3 6} = 1 3 \text { months }
$$

The nominal project schedule predicted by the COCOMO model does not necessarily correspond with the schedule required by the software customer. You may have to deliver the software earlier or (more rarely) later than the date suggested by the nominal schedule. If the schedule is to be compressed (i.e., software is to be developed more quickly), this increases the effort required for the project. This is taken into account by the SCED multiplier in the effort estimation computation. 

Assume that a project estimated TDEV as 13 months, as suggested above, but the actual schedule required was 10 months. This represents a schedule compression of approximately 25%. Using the values for the SCED multiplier as derived by Boehm’s team, we see that the effort multiplier for this level of schedule compression is 1.43. Therefore, the actual effort that will be required if this accelerated schedule is to be met is almost 50% more than the effort required to deliver the software according to the nominal schedule. 

There is a complex relationship between the number of people working on a project, the effort that will be devoted to the project. and the project delivery schedule. If four people can complete a project in 13 months (i.e., 52 person-months of effort), then you might think that by adding one more person, you could complete the work in 11 months (55 person-months of effort). However, the COCOMO model suggests that you will, in fact, need six people to finish the work in 11 months (66 personmonths of effort). 

The reason for this is that adding people to a project reduces the productivity of existing team members. As the project team increases in size, team members spend more time communicating and defining interfaces between the parts of the system developed by other people. Doubling the number of staff (for example) therefore does not mean that the duration of the project will be halved. 

Consequently, when you add an extra person, the actual increment of effort added is less than one person as others become less productive. If the development team is large, adding more people to a project sometimes increases rather than reduces the development schedule because of the overall effect on productivity. 

You cannot simply estimate the number of people required for a project team by dividing the total effort by the required project schedule. Usually, a small number of people are needed at the start of a project to carry out the initial design. The team then builds up to a peak during the development and testing of the system, and then declines in size as the system is prepared for deployment. A very rapid build-up of project staff has been shown to correlate with project schedule slippage. As a project manager, you should therefore avoid adding too many staff to a project early in its lifetime. 

## Key Points

■ The price charged for a system does not just depend on its estimated development costs and the profit required by the development company. Organizational factors may mean that the price is increased to compensate for increased risk or decreased to gain competitive advantage. 

■ Software is often priced to gain a contract, and the functionality of the system is then adjusted to meet the estimated price. 

■ Plan-driven development is organized around a complete project plan that defines the project activities, the planned effort, the activity schedule, and who is responsible for each activity. 

■ Project scheduling involves the creation of various graphical representations of part of the project plan. Bar charts, which show the activity duration and staffing timelines, are the most commonly used schedule representations. 

■ A project milestone is a predictable outcome of an activity or set of activities. At each milestone, a formal report of progress should be presented to management. A deliverable is a work product that is delivered to the project customer. 

■ The agile planning game involves the whole team in project planning. The plan is developed incrementally, and, if problems arise, it is adjusted so that software functionality is reduced instead of delaying the delivery of an increment. 

■ Estimation techniques for software may be experience-based, where managers judge the effort required, or algorithmic, where the effort required is computed from other estimated project parameters. 

■ The COCOMO II costing model is a mature algorithmic cost model that takes project, product, hardware, and personnel attributes into account when formulating a cost estimate. 

## Furth e r Reading

Further reading suggested in Chapter 22 is also relevant to this chapter. 

“Ten Unmyths of Project Estimation.” A pragmatic article that discusses the practical difficulties of project estimation and challenges some fundamental assumptions in this area. (P. Armour, Comm. ACM, 45(11), November 2002). http://dx.doi.org/10.1145/581571.581582 

Agile Estimating and Planning. This book is a comprehensive description of story-based planning as used in XP, as well as a rationale for using an agile approach to project planning. The book also includes a good, general introduction to project planning issues. (M. Cohn, 2005, Prentice-Hall). 

“Achievements and Challenges in COCOMO-based Software Resource Estimation.” This article presents a history of the COCOMO models and influences on these models, and discusses the variants of these models that have been developed. It also identifies further possible developments in the COCOMO approach. (B. W. Boehm and R. Valeridi, IEEE Software, 25 (5), September/October 2008). http://dx.doi.org/10.1109/MS.2008.133 

All About Agile; Agile Planning. This website on agile methods includes an excellent set of articles on agile planning from a number of different authors. (2007–2012). http://www.allaboutagile.com/ category/agile-planning/ 

Project Management Knowhow: Project Planning. This website has a number of useful articles on project management in general. These are aimed at people who don’t have previous experience in this area. (P. Stoemmer, 2009–2014). http://www.project-management-knowhow.com/project_ planning.html 

## W e b s it e

PowerPoint slides for this chapter: 

www.pearsonglobaleditions.com/Sommerville 

Links to supporting videos: 

http://software-engineering-book.com/videos/software-management/ 

## Ex e r cises

23.1. Describe the factors that affect software pricing. Define the “pricing to win” approach in software pricing. 

23.2. Explain why the process of project planning is iterative and why a plan must be continually reviewed during a software project. 

23.3. Define project scheduling. What are the things to be considered while estimating schedules? 

23.4. What is algorithmic cost modeling? What problems does it suffer from when compared with other approaches to cost estimation? 

23.5. Figure 23.14 sets out a number of tasks, their durations, and their dependencies. Draw a ba chart showing the project schedule. 

Figure 23.14 Scheduling example 

<table><tr><td>Task</td><td>Duration</td><td>Dependencies</td></tr><tr><td>T1</td><td>10</td><td></td></tr><tr><td>T2</td><td>15</td><td>T1</td></tr><tr><td>T3</td><td>10</td><td>T1, T2</td></tr><tr><td>T4</td><td>20</td><td></td></tr><tr><td>T5</td><td>10</td><td></td></tr><tr><td>T6</td><td>15</td><td>T3, T4</td></tr><tr><td>T7</td><td>20</td><td>T3</td></tr><tr><td>T8</td><td>35</td><td>T7</td></tr><tr><td>T9</td><td>15</td><td>T6</td></tr><tr><td>T10</td><td>5</td><td>T5, T9</td></tr><tr><td>T11</td><td>10</td><td>T9</td></tr><tr><td>T12</td><td>20</td><td>T10</td></tr><tr><td>T13</td><td>35</td><td>T3, T4</td></tr><tr><td>T14</td><td>10</td><td>T8, T9</td></tr><tr><td>T15</td><td>20</td><td>T12, T14</td></tr><tr><td>T16</td><td>10</td><td>T15</td></tr></table>

23.6. Figure 23.14 shows the task durations for software project activities. Assume that a serious, unanticipated setback occurs, and instead of taking 10 days, task T5 takes 40 days. Draw up new bar charts showing how the project might be reorganized. 

23.7. The planning game is based on the notion of planning to implement the stories that represent the system requirements. Explain the potential problems with this approach when software has high performance or dependability requirements. 

23.8. A software manager is in charge of the development of a safety-critical software system, which is designed to control a radiotherapy machine to treat patients suffering from cancer. This system is embedded in the machine and must run on a special-purpose processor with a fixed amount of memory (256 Mbytes). The machine communicates with a patient database system to obtain the details of the patient and, after treatment, automatically records the radiation dose delivered and other treatment details in the database. 

The COCOMO method is used to estimate the effort required to develop this system, and an estimate of 26 person-months is computed. All cost driver multipliers were set to 1 when making this estimate. 

Explain why this estimate should be adjusted to take project, personnel, product, and organizational factors into account. Suggest four factors that might have significant effects on the initial COCOMO estimate and propose possible values for these factors. Justify why you have included each factor. 

23.9. Some very large software projects involve writing millions of lines of code. Explain why the effort estimation models, such as COCOMO, might not work well when applied to very large systems. 

23.10. Is it ethical for a company to quote a low price for a software contract knowing that the requirements are ambiguous and that they can charge a high price for subsequent changes requested by the customer? 

## Refe r e n ces



Abts, C., B. Clark, S. Devnani-Chulani, and B. W. Boehm. 2000. “COCOMO II Model Definition Manual.” Center for Software Engineering, University of Southern California. http://csse.usc.edu/csse/ research/COCOMOII/cocomo2000.0/CII_modelman2000.0.pdf 





Beck, K., and C. Andres. 2004. Extreme Programming Explained: 2nd ed. Boston: Addison-Wesley. 





Boehm, B., B. Clark, E. Horowitz, C. Westland, R. Madachy, and R. Selby. 1995. “Cost Models for Future Software Life Cycle Processes: COCOMO 2.” Annals of Software Engineering: 1–31. doi:10.1007/BF02249046. 





Boehm, B., and W. Royce. 1989. “Ada COCOMO and the Ada Process Model.” In Proc. 5th COCOMO Users’ Group Meeting. Pittsburgh: Software Engineering Institute. http://www.dtic.mil/dtic/tr/ fulltext/u2/a243476.pdf 





Boehm, B. W. 1981. Software Engineering Economics. Englewood Cliffs, NJ: Prentice-Hall. 





Boehm, B. W., C. Abts, A. W. Brown, S. Chulani, B K. Clark, E. Horowitz, R. Madachy, D. Reifer, and B. Steece. 2000. Software Cost Estimation with COCOMO II. Englewood Cliffs, NJ: Prentice-Hall. 





Cohn, M. 2005. Agile Estimating and Planning. Englewood-Cliffs, NJ: Prentice Hall. 





QSM. 2014. “Function Point Languages Table.” http://www.qsm.com/resources/function-pointlanguages-table 





Rubin, K. S. 2013. Essential Scrum. Boston: Addison-Wesley. 



![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/d6d05debcd70db68eed96795bc1052506fc8f52ccee11a2a2025beae88c8d9d3.jpg)


# 24 Quality management

## Objectives

The objectives of this chapter are to introduce software quality management and software measurement. When you have read the chapter, you will: 

■ have been introduced to the quality management process and know why quality planning is important; 

■ be aware of the importance of standards in the quality management process and know how standards are used in quality assurance; 

■ understand how reviews and inspections are used as a mechanism for software quality assurance; 

■ understand how quality management in agile methods is based on the development of a team quality culture; 

■ understand how measurement may be helpful in assessing some software quality attributes, the notion of software analytics, and the limitations of software measurement. 

## Contents

24.1 Software quality 

24.2 Software standards 

24.3 Reviews and inspections 

24.4 Quality management and agile development 

24.5 Software measurement 

Software quality management is concerned with ensuring that developed software systems are “fit for purpose.” That is, systems should meet the needs of their users, should perform efficiently and reliably, and should be delivered on time and within budget. The use of quality management techniques along with new software technologies and testing methods has led to significant improvements in the level of software quality over the past 20 years. 

Formalized quality management (QM) is particularly important in teams that are developing large, long-lifetime systems that take several years to develop. These systems are developed for external clients, usually using a plan-based process. For these systems, quality management is both an organizational and an individual project issue: 

1. At an organizational level, quality management is concerned with establishing a framework of organizational processes and standards that will lead to high-quality software. The QM team should take responsibility for defining the software development processes to be used and standards that should apply to the software and related documentation, including the system requirements, design, and code. 

2. At a project level, quality management involves the application of specific quality processes, checking that these planned processes have been followed, and ensuring that the project outputs meet the defined project standards. Project quality management may also involve defining a quality plan for a project. The quality plan should set out the quality goals for the project and define what processes and standards are to be used. 

Software quality management techniques have their roots in methods and techniques that were developed in manufacturing industries, where the terms quality assurance and quality control are widely used. Quality assurance is the definition of processes and standards that should lead to high-quality products and the introduction of quality processes into the manufacturing process. Quality control is the application of these quality processes to weed out products that are not of the required level of quality. Both quality assurance and quality control are part of quality management. 

In the software industry, some companies see quality assurance as the definition of procedures, processes, and standards to ensure that software quality is achieved. In other companies, quality assurance also includes all configuration management, verification, and validation activities that are applied after a product has been handed over by a development team. 

Quality management provides an independent check on the software development process. The QM team checks the project deliverables to ensure that they are consistent with organizational standards and goals (Figure 24.1). They also check process documentation, which records the tasks that have been completed by each team working on this project. The QM team uses documentation to check that important tasks have not been forgotten or that one group has not made incorrect assumptions about what other groups have done. 

The QM team in large companies is usually responsible for managing the release testing process. As I discussed in Chapter 8, this means that they manage the testing of the software before it is released to customers. In addition, they are responsible for checking that the system tests provide coverage of the requirements and that proper records of the testing process are maintained. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/739d1ea6ebf70d96f8573b28714c864363d3ad72d36f5be49f461419edf4e888.jpg)



Figure 24.1 Quality management and software development


The QM team should be independent and not part of the software development group so that they can take an objective view of the quality of the software. They can report on software quality without being influenced by software development issues. Ideally, the QM team should have organization-wide responsibility for quality management. They should report to management above the project manager level. 

Because project managers have to maintain the project budget and schedule, they may be tempted to compromise on product quality to meet that schedule. An independent QM team ensures that the organizational goals of quality are not influenced by short-term budget and schedule considerations. In smaller companies, however, this is practically impossible. Quality management and software development are inevitably intertwined with people having both development and quality responsibilities. 

Formalized quality planning is an integral part of plan-based development processes. It is the process of developing a quality plan for a project. The quality plan should set out the desired software qualities and describe how these qualities are to be assessed. It defines what “high-quality” software actually means for a particular system. Engineers, therefore, have a shared understanding of the most important software quality attributes. 

Humphrey (Humphrey 1989), in his classic book on software management, suggests an outline structure for a quality plan. This outline includes the following: 

1. Product introduction A description of the product, its intended market, and the quality expectations for the product. 

2. Product plans The critical release dates and responsibilities for the product, along with plans for distribution and product servicing. 

3. Process descriptions The development and service processes and standards that should be used for product development and management. 

4. Quality goals The quality goals and plans for the product, including an identification and justification of critical product quality attributes. 

5. Risks and risk management The key risks that might affect product quality and the actions to be taken to address these risks. 

Quality plans, which are developed as part of the general project planning process, differ in detail depending on the size and type of system being developed. However, when writing quality plans, you should try to keep them as short as possible. If the document is too long, people will not read it, so defeating the purpose of producing the quality plan. 

Traditional quality management is a formal process that relies on maintaining extensive documentation about testing and system validation and on how processes have been followed. In this respect, it is diametrically opposed to agile development, where the aim is to spend as little time as possible in writing documents and formalizing how the development work should be done. QM techniques have therefore had to evolve when agile methods are used. I discuss QM and agile development in Section 24.4. 

## 24.1 	 Software quality

The manufacturing industry established the fundamentals of quality management in a drive to improve the quality of the products that were being made. As part of this effort, the industry developed a definition of quality that was based on conformance with a detailed product specification. The underlying assumption was that products could be completely specified and procedures could be established that could check a manufactured product against its specification. Of course, products will never exactly meet a specification, so some tolerance was allowed. If the product was “almost right,” it was classed as acceptable. 

Software quality is not directly comparable with quality in manufacturing. The idea of tolerances is applicable in analog systems but does not apply to software. Furthermore, it is often impossible to come to an objective conclusion about whether or not a software system meets its specification: 

1. It is difficult to write complete and unambiguous software requirements. Software developers and customers may interpret the requirements in different ways, and it may be impossible to reach agreement on whether or not software conforms to its specification. 

2. Specifications usually integrate requirements from several classes of stakeholder. These requirements are inevitably a compromise and may not include the requirements of all stakeholder groups. The excluded stakeholders may therefore perceive the system as a poor-quality system, even though it implements the agreed requirements. 

3. It is impossible to measure certain quality characteristics (e.g., maintainability) directly, and so they cannot be specified in an unambiguous way. I discuss the difficulties of measurement in Section 24.4. 

Because of these problems, the assessment of software quality is a subjective process. The quality management team uses their judgment to decide if an acceptable level of quality has been achieved. They decide whether or not the software is fit for its intended purpose. This decision involves answering questions about the system’s characteristics. For example: 


Figure 24.2 Software quality attributes


<table><tr><td>Safety</td><td>Understandability</td><td>Portability</td></tr><tr><td>Security</td><td>Testability</td><td>Usability</td></tr><tr><td>Reliability</td><td>Adaptability</td><td>Reusability</td></tr><tr><td>Resilience</td><td>Modularity</td><td>Efficiency</td></tr><tr><td>Robustness</td><td>Complexity</td><td>Learnability</td></tr></table>

1. Has the software been properly tested, and has it been shown that all requirements have been implemented? 

2. Is the software sufficiently dependable to be put into use? 

3. Is the performance of the software acceptable for normal use? 

4. Is the software usable? 

5. Is the software well structured and understandable? 

6. Have programming and documentation standards been followed in the development process? 

There is a general assumption in software quality management that the system will be tested against its requirements. The judgment on whether or not it delivers the required functionality should be based on the results of these tests. Therefore, the QM team should review the tests that have been developed and examine the test records to check that testing has been properly carried out. In some companies, the QM group carries out final system testing; in others, a dedicated system testing team reports to the system quality manager. 

The subjective quality of a software system is largely based on its non-functional characteristics. This reflects practical user experience—if the software’s functionality is not what is expected, then users will often just work around this deficiency and find other ways to do what they want to do. However, if the software is unreliable or too slow, then it is practically impossible for them to achieve their goals. 

Therefore, software quality is not just about whether the software functionality has been correctly implemented, but also depends on non-functional system attributes as shown in Figure 24.2. These attributes reflect the software dependability, usability, efficiency, and maintainability. 

It is not possible for any system to be optimized for all of these attributes. For example, improving security may lead to loss of performance. The quality plan should therefore define the most important quality attributes for the software that is being developed. It may be that efficiency is critical and other factors have to be sacrificed to achieve it. If you have emphasized the importance of efficienty in the quality plan, the engineers working on the development can work together to achieve this. The plan should also include a definition of the quality assessment process. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/fb7ff020546f16708fc6b808dd783f2f1d8821d3ea95981a890ef87d8ef0cc68.jpg)


This process should be an agreed way of assessing whether some quality, such as maintainability or robustness, is present in the product. 

Traditional software quality management is based on the assumption that the quality of software is directly related to the quality of the software development process. This assumption comes from manufacturing systems where product quality is intimately related to the production process. A manufacturing process involves configuring, setting up, and operating the machines involved in the process. Once the machines are operating correctly, product quality naturally follows. You measure the quality of the product and change the process until you achieve the quality level that you need. Figure 24.3 illustrates this process-based approach to achieving product quality. 

There is a clear link between process and product quality in manufacturing because the process is relatively easy to standardize and monitor. Once manufacturing systems are calibrated, they can be run again and again to output high-quality products. However, software is designed rather than manufactured, and the relationship between process quality and product quality is more complex. Software design is a creative process, so the influence of individual skills and experience is significant. External factors, such as the novelty of an application or commercial pressure for an early product release, also affect product quality irrespective of the process used. 

Without doubt, the development process used has a significant influence on the quality of the software, and good processes are more likely to lead to good quality software. Process quality management and improvement can result in fewer defects in the software being developed. However, it is difficult to assess software quality attributes, such as reliability and maintainability, without using the software for a long period. Consequently, it is hard to tell how process characteristics influence these attributes. Furthermore, because of the role of design and creativity in the software process, process standardization can sometimes stifle creativity, which may lead to poorer rather than better quality software. 

Defined processes are important, but quality managers should also aim to develop a “quality culture” in which everyone responsible for software development is committed to achieving a high level of product quality. They should encourage teams to take responsibility for the quality of their work and to develop new approaches to quality improvement. While standards and procedures are the basis of quality management, good-quality managers recognize that there are intangible aspects to software quality (elegance, readability, etc.) that cannot be embodied in standards. They should support people who are interested in the intangible aspects of quality and encourage professional behavior in all team members. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/f93531411a0dd31aac117913015c5ca8fb1862fca6a3194247c886cf50c03c03.jpg)


## Documentation standards

Project documents are a tangible way of describing the different representations of a software system (requirements, UML, code, etc.) and its production process. Documentation standards define the organization of different types of document as well as the document format. They are important because they make it easier to check that important material has not been omitted from documents and ensure that project documents have a common “look and feel.” Standards may be developed for the process of writing documents, for the documents themselves and for document exchange. 

http://software-engineering-book.com/web/documentation-standards/ 

## 24.2 	 Software standards

Software standards play an important role in plan-based software quality management. As I have discussed, an important part of quality assurance is the definition or selection of standards that should apply to the software development process or software product. As part of this process, tools and methods to support the use of these standards may also be chosen. Once standards have been selected for use, project-specific processes have to be defined to monitor the use of the standards and check that they have been followed. Softy 

Software standards are important for three reasons: 

1. Standards capture wisdom that is of value to the organization. They are based on knowledge about the best or most appropriate practice for the company. This knowledge is often acquired only after a great deal of trial and error. Building it into a standard helps the company reuse this experience and avoid previous mistakes. 

2. Standards provide a framework for defining what quality means in a particular setting. As I have discussed, software quality is subjective, and by using standards you establish a basis for deciding if a required level of quality has been achieved. Of course, this depends on setting standards that reflect user expectations for software dependability, usability, and performance. 

3. Standards assist continuity when work carried out by one person is taken up and continued by another. Standards ensure that all engineers within an organization adopt the same practices. Consequently, the learning effort required when starting new work is reduced. 

Two related types of software engineering standard may be defined and used in software quality management: 

1. Product standards These apply to the software product being developed. They include document standards, such as the structure of requirements documents, documentation standards, such as a standard comment header for an object class definition, and coding standards, which define how a programming language should be used. 

<table><tr><td>Product standards</td><td>Process standards</td></tr><tr><td>Design review form</td><td>Design review conduct</td></tr><tr><td>Requirements document structure</td><td>Submission of new code for system building</td></tr><tr><td>Method header format</td><td>Version release process</td></tr><tr><td>Java programming style</td><td>Project plan approval process</td></tr><tr><td>Project plan format</td><td>Change control process</td></tr><tr><td>Change request form</td><td>Test recording process</td></tr></table>

2. Process standards These define the processes that should be followed during software development. They should encapsulate good development practice. Process standards may include definitions of specification, design, and validation processes, process support tools, and a description of the documents that should be written during these processes. 

Examples of product and process standards that may be used are shown in Figure 24.4. 

Standards have to deliver value, in the form of increased product quality. There is no point in defining standards that are expensive in terms of time and effort to apply that only lead to marginal improvements in quality. Product standards have to be designed so that they can be applied and checked in a cost-effective way, and process standards should include the definition of processes that check if product standards have been followed. 

The software engineering standards that are used within a company are usually adapted from broader national or international standards. National and international standards have been developed covering software engineering terminology, programming languages such as Java and C++, notations such as charting symbols, procedures for deriving and writing software requirements, quality assurance procedures, and software verification and validation processes (IEEE 2003). More specialized standards have been developed for safety and security critical systems. 

Software engineers sometimes consider standards to be overprescriptive and irrelevant to the technical activity of software development. This is particularly likely when project standards require tedious documentation and work recording. Although they usually agree about the general need for standards, engineers often find good reasons why standards are not necessarily appropriate to their particular project. Quality managers who set the standards should therefore consider possible actions to convince engineers of the value of standards: 

1. Involve software engineers in the selection of product standards If developers understand why standards have been selected, they are more likely to be committed to these standards. Ideally, the standards document should not just set out the standard to be followed but should also include commentary explaining why standardization decisions have been made. 

2. Review and modify standards regularly to reflect changing technologies Standards are expensive to develop, and they tend to be enshrined in a company standards handbook. Because of the costs and discussion required, there is often a reluctance to change them. A standards handbook is essential, but it should evolve to reflect changing circumstances and technology. 

3. Make sure that tool support is available to support standards-based development Developers often find standards to be a bugbear when conformance to them involves tedious manual work that could be done by a software tool. If tool support is available, standards can be followed without much extra effort. For example, program layout standards can be defined and implemented by a syntax-directed program editing system. 

Different types of software need different development processes, so standards have to be adaptable. There is no point in prescribing a particular way of working if it is inappropriate for a project or project team. Each project manager should have the authority to modify process standards according to individual circumstances. However, when changes are made, it is important to ensure that these changes do not lead to a loss of product quality. 

The project manager and the quality manager can avoid the problems of inap propriate standards by careful quality planning early in the project. They should decide which of the organizational standards should be used without change, which should be modified, and which should be ignored. New standards may have to be created in response to customer or project requirements. For example, standards for formal specifications may be required if these standards have not been used in previous projects. 

## 24.2.1 The ISO 9001 standards framework

The international set of standards used in the development of quality management systems in all industries is called ISO 9000. ISO 9000 standards can be applied to a range of organizations from manufacturing through to service industries. ISO 9001, the most general of these standards, applies to organizations that design, develop, and maintain products, including software. The ISO 9001 standard was originally developed in 1987. I explain the 2008 version of the standard here, but the standard may change in 2015 when a new version is scheduled for release. 

The ISO 9001 standard is not a standard for software development but rather is a framework for developing software standards. It sets out general quality principles, describes quality processes in general, and lays out the organizational standards and procedures that should be defined. These should be documented in an organizational quality manual. 

A major revision of the ISO 9001 standard in 2000 reoriented the standard around nine core processes (Figure 24.5). If an organization is to be ISO 9001 conformant, it must document how its processes relate to these core processes. It must also define and maintain records demonstrating that the defined organizational processes have been followed. The company quality manual should describe the relevant processes and the process data that has to be collected and maintained. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/405c9e2f7efb3e90220e18125e39208b0a83b0b1d17a1a343ed3c73a4222092e.jpg)


The ISO 9001 standard does not define or prescribe the specific quality processes that a company should use. To be conformant with ISO 9001, a company must define the types of process shown in Figure 24.5 and have procedures in place demonstrating that its quality processes are being followed. This allows flexibility across industrial sectors and company sizes. 

Quality standards can be defined that are appropriate for the type of software being developed. Small companies can have simple processes without much documentation and still be ISO 9001 compliant. However, this flexibility means that you cannot make assumptions about the similarities or differences between the processes in different ISO 9001–compliant companies. Some companies may have very rigid quality processes that keep detailed records while others may be much less formal, with minimal additional documentation. 

The relationships between ISO 9001, organizational quality manuals, and individual project quality plans are shown in Figure 24.6. This diagram has been adapted from a model given by Ince (Ince 1994), who explains how the general ISO 9001 standard can be used as a basis for software quality management processes. Bamford and Deibler (Bamford and Deibler 2003) explain how the later ISO 9001: 2000 standard can be applied in software companies. 

Some software customers demand that their suppliers be ISO 9001 certified. The customers can then be confident that the software development company has an approved quality management system in place. Independent accreditation authorities examine the quality management processes and process documentation and decide if these processes cover all of the areas specified in ISO 9001. If so, they certify that a company’s quality processes, as defined in the quality manual, conform to the ISO 9001 standard. 

Some people mistakenly think that ISO 9001 certification means that the quality of the software produced by certified companies will always be better than that from 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/f2edc1a8a0703e1059d82a5b068dca4828d41791579daa0ce3021bc53f0a3f5a.jpg)


Supports 

uncertified companies. The ISO 9001 standard focuses on ensuring that the organization has quality management procedures in place and that it follows these procedures. There is no guarantee that ISO 9001 certified companies use the best software development practices or that their processes lead to high-quality software. 

The ISO 9001 certification is inadequate, in my view, because it defines quality to be the conformance to standards. It takes no account of quality as experienced by users of the software. For example, a company could define test coverage standards specifying that all methods in objects must be called at least once. Unfortunately, this standard can be met by incomplete software testing that does not include tests with different method parameters. As long as the defined testing procedures are followed and test records are maintained, the company could be ISO 9001 certified. 

## 24.3 	 Reviews and inspections

Reviews and inspections are quality assurance activities that check the quality of project deliverables. This involves checking the software, its documentation, and records of the process to discover errors and omissions as well as standards violations. As I explained in Chapter 8, reviews and inspections are used alongside program testing as part of the general process of software verification and validation. 

During a review, several people examine the software and its associated documentation, looking for potential problems and nonconformance with standards. The review team makes informed judgments about the level of quality of the software or project documents. Project managers may then use these assessments to make planning decisions and allocate resources to the development process. 

Quality reviews are based on documents that have been produced during the software development process. As well as software specifications, designs, code, process models, test plans, configuration management procedures, process standards, and user manuals may all be reviewed. The review should check the consistency and completeness of the documents or code under review and, if standards have been defined, make sure that these quality standards have been followed. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/99a0c5296a5a805da7e1a3463e9b5a6fdc59bfc85bc1b13646d68e777c492d17.jpg)



Figure 24.7 The software review process


Reviews are not just about checking conformance to standards. They are also used to help discover problems and omissions in the software or project documentation. The conclusions of the review should be formally recorded as part of the quality management process. If problems have been discovered, the reviewers’ comments should be passed to the author of the software or whoever is responsible for correcting errors or omissions. 

The purpose of reviews and inspections is to improve software quality, not to assess the performance of people in the development team. Reviewing is a public process of error detection, compared with the more private component-testing process. Inevitably, mistakes that are made by individuals are revealed to the whole programming team. To ensure that all developers engage constructively with the review process, project managers have to be sensitive to individual concerns. They must develop a working culture that provides support without blame when errors are discovered. 

Quality reviews are not management progress reviews, although information about the software quality may be used in making management decisions. Progress reviews compare the actual progress in a software project against the planned progress. Their prime concern is whether or not the project will deliver useful software on time and on budget. Progress reviews take external factors into account, and changed circumstances may mean that software under development is no longer required or has to be radically changed. Projects that have developed high-quality software may have to be canceled because of changes to the business or its operating environment. 

## 24.3.1 The review process

Although there are many variations in the details of reviews, review processes (Figure 24.7) are structured into three phases: 

1. Pre-review activities These are preparatory activities that are essential for the review to be effective. Typically, pre-review activities are concerned with review planning and review preparation. Review planning involves setting up a  review team, arranging a time and place for the review, and distributing the documents to be reviewed. During review preparation, the team may meet to get an overview of the software to be reviewed. Individual review team members read and understand the software or documents and relevant standards. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/220018a5aba56ca68db65359a6465c4b0cb58a88f24f3052d86162d5a48f0638.jpg)


## Roles in the inspection process

When program inspection was established at IBM (Fagan, 1986), a number of formal roles were defined for members of the inspection team. These included moderator, code reader, and scribe. Other users of inspections have modified these roles, but it is generally accepted that an inspection should involve the code author, an inspector, and a scribe and should be chaired by a moderator. 

## http://software-engineering-book.com/web/qm-roles

They work independently to find errors, omissions, and departures from standards. Reviewers may supply written comments on the software if they cannot attend the review meeting. 

2. The review meeting During the review meeting, an author of the document or program being reviewed should “walk through” the document with the review team. The review itself should be relatively short—two hours at most. One team member should chair the review, and another should formally record all review decisions and actions to be taken. During the review, the chair is responsible for ensuring that all submitted comments are considered. The review chair should sign a record of comments and actions agreed during the review. 

3. Post-review activities After a review meeting has ended, the issues and problems raised during the review must be addressed. Actions may involve fixing software bugs, refactoring software so that it conforms to quality standards, or rewriting documents. Sometimes the problems discovered in a quality review are such that a management review is also necessary to decide if more resources should be made available to correct them. After changes have been made, the review chair may check that all the review comments have been taken into account. Sometimes a further review will be required to check that the changes made cover all of the previous review comments. 

Review teams should normally have a core of three to four people who are selected as principal reviewers. One member should be an experienced designer who will take the responsibility for making significant technical decisions. The principal reviewers may invite other project members, such as the designers of related subsystems, to contribute to the review. They may not be involved in reviewing the whole document but should concentrate on those sections that affect their work. Alternatively, the review team may circulate the document and ask for written comments from a broad spectrum of project members. The project manager need not be involved in the review, unless problems are anticipated that require changes to the project plan. 

The processes suggested for reviews assume that the review team has a face-toface meeting to discuss the software or documents they are reviewing. However, project teams are now often distributed, sometimes across countries or continents, so it is impractical for team members to meet face to face. Remote reviewing can be supported using shared documents where each review team member can annotate the document with their comments. Face-to-face meetings may be impossible because of work schedules or the fact that people work in different time zones. The review chair is responsible for coordinating comments and for discussing changes individually with the review team members. 

## 24.3.2 Program inspections

Program inspections are peer reviews where team members collaborate to find bugs in the program that is being developed. As I discussed in Chapter 8, inspections may be part of the software verification and validation processes. They complement testing as they do not require the program to be executed. Incomplete versions of the system can be verified, and representations such as UML models can be checked. Program tests may be reviewed. Test reviews often find problems with tests and so improve their effectiveness in detecting program bugs. 

Program inspections involve team members from different backgrounds who make a careful, line-by-line review of the program source code. They look for defects and problems and describe them at an inspection meeting. Defects may be logical errors, anomalies in the code that might indicate an erroneous condition or features that have been omitted from the code. The review team examines the design models or the program code in detail and highlights anomalies and problems for repair. 

During an inspection, a checklist of common programming errors is often used to focus the search for bugs. This checklist may be based on examples from books or from knowledge of defects that are common in a particular application domain. You use different checklists for different programming languages because each language has its own characteristic errors. Humphrey (Humphrey, 1989), in a comprehensive discussion of inspections, gives a number of examples of inspection checklists. 

Possible checks that might be made during the inspection process are shown in Figure 24.8. Organizations should develop their own inspection checklists based on local standards and practices. These checklists should be regularly updated, as new types of defects are found. The items in the checklist vary according to programming language because of the different levels of checking that are possible at compiletime. For example, a Java compiler checks that functions have the correct number of parameters; a C compiler does not. 

Companies that use inspections have found that they are effective in finding bugs. In early work, Fagan (Fagan 1986) reported that more than 60% of the errors in a program were detected using informal program inspections. McConnell (McConnell 2004) compares unit testing, where the defect detection rate is about 25%, with inspections, where the defect detection rate was 60%. These comparisons were made before widespread automated testing. We don’t know how inspections compare to this approach. 

In spite of their well-publicized cost-effectiveness, many software development companies are reluctant to use inspections or peer reviews. Software engineers with experience in program testing are sometimes unwilling to accept the fact that inspections can be more effective for defect detection than testing. Managers may be suspicious because inspections require additional costs during design and development. They may not want to take the risk that there will be no corresponding savings in program testing costs. 

<table><tr><td>Fault class</td><td>Inspection check</td></tr><tr><td>Data faults</td><td>Are all program variables initialized before their values are used?Have all constants been named?Should the upper bound of arrays be equal to the size of the array or Size -1?If character strings are used, is a delimiter explicitly assigned?Is there any possibility of buffer overflow?</td></tr><tr><td>Control faults</td><td>For each conditional statement, is the condition correct?Is each loop certain to terminate?Are compound statements correctly bracketed?In case statements, are all possible cases accounted for?If a break is required after each case in case statements, has it been included?</td></tr><tr><td>Input/output faults</td><td>Are all input variables used?Are all output variables assigned a value before they are output?Can unexpected inputs cause corruption?</td></tr><tr><td>Interface faults</td><td>Do all function and method calls have the correct number of parameters?Do formal and actual parameter types match?Are the parameters in the right order?If components access shared memory, do they have the same model of the shared memory structure?</td></tr><tr><td>Storage management faults</td><td>If a linked structure is modified, have all links been correctly reassigned?If dynamic storage is used, has space been allocated correctly?Is space explicitly de-allocated after it is no longer required?</td></tr><tr><td>Exception management faults</td><td>Have all possible error conditions been taken into account?</td></tr></table>


Figure 24.8 An



inspection checklist


## 24.4 	 Quality management and agile development

Agile methods of software engineering focus on the development of code. They minimize documentation and processes that are not directly concerned with code development and emphasize the importance of informal communications among team members rather than communications based on project documents. Quality, in agile development, means code quality and practices such as refactoring, and testdriven development are used to ensure that high-quality code is produced. 

Quality management in agile development is informal rather than document-based. It relies on establishing a quality culture, where all team members feel responsible for soft ware quality and take actions to ensure that quality is maintained. The agile community is fundamentally opposed to what it sees as the bureaucratic overhead of standards-based approaches and quality processes as embodied in ISO 9001. Companies that use agile development methods are rarely concerned with ISO 9001 certification. 

In agile development, quality management is based on shared good practice rather than formal documentation. Some examples of this good practice are: 

1. Check before check-in Programmers are responsible for organizing their own code reviews with other team members before the code is checked in to the build system. 

2. Never break the build It is not acceptable for team members to check in code that causes the system as a whole to fail. Therefore, individuals have to test their code changes against the whole system and be confident that these codes work as expected. If the build is broken, the person responsible is expected to give top priority to fixing the problem. 

3. Fix problems when you see them The code of the system belongs to the team rather than to individuals. Therefore, if a programmer discovers problems or obscurities in code developed by someone else, he or she can fix these problems directly rather than referring them back to the original developer. 

Agile processes rarely use formal inspection or review processes. In Scrum, the development team meets after each iteration to discuss quality issues and problems. The team may decide on changes to the way they work to avoid any quality problems that have emerged. A collective decision may be made to focus on refactoring and quality improvement during a sprint rather than the addition of new system functionality. 

Code reviews may be the responsibility of individuals (check before check-in) or may rely on the use of pair programming. As I discussed in Chapter 3, pair programming is an approach in which two people are responsible for code development and work together to achieve it. Code developed by an individual is therefore constantly being examined and reviewed by another team member. Two people look at every line of code and check it before it is accepted. 

Pair programming leads to a deep knowledge of a program, as both programmers have to understand the program in detail to continue development. This depth of knowledge is sometimes difficult to achieve in other inspection processes, and so pair programming can find bugs that sometimes would not be discovered in formal inspections. However, the two people involved cannot be as objective as an external inspection team inasmuch as they are examining their own work. Potential problems are: 

1. Mutual misunderstandings Both members of a pair may make the same mistake in understanding the system requirements. Discussions may reinforce these errors. 

2. Pair reputation Pairs may be reluctant to look for errors because they do not want to slow down the progress of the project. 

3. Working relationships The pair’s ability to discover defects is likely to be compromised by their close working relationship that often leads to reluctance to criticize work partners. 

The informal approach to quality management adopted in agile methods is particularly effective for software product development where the company developing the software also controls its specification. There is no need to deliver quality reports to an external customer, nor is there any need to integrate with other quality management teams. However, when a large system is being developed for an external customer, agile approaches to quality management with minimal documentation may be impractical: 

1. If the customer is a large company, it may have its own quality management processes and may expect the software development company to report on progress in a way that is compatible with these processes. Therefore, the development team may have to produce a formal quality plan and quality reports as required by the customer. 

2. Where several geographically distributed teams are involved in development, perhaps from different companies, then informal communications may be impractical. Different companies may have different approaches to quality management, and you may have to agree to produce some formal documentation. 

3. For long-lifetime systems, the team involved in development will change over time. If there is no documentation, new team members may find it impossible to understand why development decisions have been made. 

Consequently, the informal approach to quality management in agile methods may have to be adapted so that some quality documentation and processes are introduced. Generally, this approach is integrated with the iterative development process. Instead of developing software, one of the sprints or iterations should focus on producing essential software documentation. 

## 24.5 	 Software measurement

Software measurement is concerned with quantifying some attribute of a software system such as its complexity or its reliability. By comparing the measured values to each other and to the standards that apply across an organization, you may be able to draw conclusions about the quality of software or assess the effectiveness of software processes, tools, and methods. In an ideal world, quality management could rely on measurements of attributes that affect the software quality. You could then objectively assess process and tool changes that aim to improve software quality. 

For example, say you work in a company that plans to introduce a new softwaretesting tool. Before introducing the tool, you record the number of software defects discovered in a given time. This is a baseline for assessing the effectiveness of the tool. After using the tool for some time, you repeat this process. If more defects have been found in the same amount of time, after the tool has been introduced, then you may decide that it provides useful support for the software validation process. 

The long-term goal of software measurement is to use measurement to make judgments about software quality. Ideally, a system could be assessed using a range of metrics to measure its attributes. From the measurements made, a value for the quality of the system could be inferred. If the software had reached a required quality threshold, then it could be approved without review. When appropriate, the measurement tools might also highlight areas of the software that could be improved. 

Figure 24.9 Predictor and control measurements 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/885992aa374918966c5ffc9393afe0334ff99a4fb6c23ac1c5844763aed307ab.jpg)


However, we are still a long way from this ideal situation, and automated quality assessment is unlikely to become a reality in the near future. 

A software metric is a characteristic of a software system, system documentation, or development process that can be objectively measured. Examples of metrics include the size of a product in lines of code, the Fog index, which is a measure of the readability of narrative text, the number of reported faults in a delivered software product, and the number of person-days required to develop a system component. 

Software metrics may be either control metrics or predictor metrics. As the names imply, control metrics support process management, and predictor metrics help you predict characteristics of the software. Control metrics are usually associated with software processes. Examples of control or process metrics are the average effort and the time required to repair reported defects. Three kinds of process metrics can be used: 

1. The time taken for a particular process to be completed This can be the total time devoted to the process, calendar time, the time spent on the process by particular engineers, and so on. 

2. The resources required for a particular process Resources might include total effort in person-days, travel costs, or computer resources. 

3. The number of occurrences of a particular event Examples of events that might be monitored include the number of defects discovered during code inspection, the number of requirements changes requested, the number of bug reports in a delivered system, and the average number of lines of code modified in response to a requirements change. 

Predictor metrics (sometimes called product metrics) are associated with the software itself. Examples of predictor metrics are the cyclomatic complexity of a module, the average length of identifiers in a program, and the number of attributes and operations associated with object classes in a design. Both control and predictor metrics may influence management decision making as shown in Figure 24.9. Managers use process measurements to decide if process changes should be made and predictor metrics to decide if software changes are necessary and if the software is ready for release. 

Figure 24.10 Relationships between internal and external software attributes 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/8300edf9d8bb6fd0d4d46ae9ac6d61c9857d7e5b362f4d9bd2e54373cd2c5bf3.jpg)


In this chapter, I focus on predictor metrics, whose values are automatically assessed by analyzing code or documents. I discuss control metrics and how they are used in process improvement in web Chapter 26. 

Measurements of a software system may be used in two ways: 

1. To assign a value to system quality attributes By measuring the characteristics of system components and then aggregating these measurements, you may be able to assess system quality attributes, such as maintainability. 

2. To identify the system components whose quality is substandard Measurements can identify individual components with characteristics that deviate from the norm. For example, you can measure components to discover those with the highest complexity. These components are most likely to contain bugs because the complexity makes it more likely that the component developer has made mistakes. 

It is difficult to make direct measurements of many of the software quality attributes shown in Figure 24.2. Quality attributes such as maintainability, understandability, and usability are external attributes that relate to how developers and users experience the software. They are affected by subjective factors, such as user experience and education, and they cannot therefore be measured objectively. To make a judgment about these attributes, you have to measure some internal attributes of the software (such as its size and complexity) and assume that these are related to the quality characteristics that you are concerned with. 

Figure 24.10 shows some external software quality attributes and internal attributes that could, intuitively, be related to them. The diagram suggests that there may be relationships between external and internal attributes, but it does not say how these attributes are related. Kitchenham (Kitchenham 1990) suggested that if the measure of the internal attribute is to be a useful predictor of the external software characteristic, three conditions must hold: 

1. The internal attribute must be measured accurately. However, measurement is not always straightforward and may require specially developed tools. 

2. A relationship must exist between the attribute that can be measured and the external quality attribute that is of interest. That is, the value of the quality attribute must be related, in some way, to the value of the attribute than can be measured. 

3. This relationship between the internal and external attributes must be understood, validated, and expressed in terms of a formula or model. Model formulation involves identifying the functional form of the model (linear, exponential, etc.) by analysis of collected data, identifying the parameters that are to be included in the model and calibrating these parameters using existing data. 

Recent work in the area of software analytics (Zhang et al. 2013) has used datamining and machine-learning techniques to analyze repositories of software product and process data. The idea behind software analytics (Menzies and Zimmermann 2013) is that we do not, in fact, need a model that reflects the relationships between software quality and collected data. Rather, if there is enough data, correlations can be discovered and predictions made about software attributes. I discuss software analytics in Section 24.5.4. 

We have very little published information about systematic software measurement in industry. Many companies do collect information about their software, such as the number of requirements change requests or the number of defects discovered in testing. However, it is not clear if they then use these measurements systematically to compare software products and processes or assess the impact of changes to software processes and tools. There are several reasons why this is difficult: 

1. It is impossible to quantify the return on investment of introducing an organizational metrics or software analytics program. We have seen significant improvements in software quality over the past few years without the use of metrics, so it is difficult to justify the initial costs of introducing systematic software measurement and assessment. 

2. There are no standards for software metrics or standardized processes for measurement and analysis. Many companies are reluctant to introduce measurement programs until such standards and supporting tools are available. 

3. Measurement may require the development and maintenance of specialized software tools. It is difficult to justify the costs of tool development when the returns from measurement are unknown. 

4. In many companies, software processes are not standardized and are poorly defined and controlled. As such, there is too much process variability within the same company for measurements to be used in a meaningful way. 

5. Much of the research on software measurement and metrics has focused on code-based metrics and plan-driven development processes. However, more and more software is now developed by reusing and configuring existing application systems, or by using agile methods. We don’t know how previous research on metrics applies to these software development techniques. 

6. Introducing measurement adds overhead to processes. This contradicts the aims of agile methods, which recommend the elimination of process activities that are not directly related to program development. Companies that have adopted agile methods are therefore not likely to adopt a metrics program. 

Software measurement and metrics are the basis of empirical software engineering. In this research area, experiments on software systems and the collection of data about real projects have been used to form and validate hypotheses about software engineering methods and techniques. Researchers working in this area argue that we can be confident of the value of software engineering methods and techniques only if we can provide concrete evidence that they actually provide the benefits their inventors suggest. 

However, research on empirical software engineering has not had a significant impact on software engineering practice. It is difficult to relate generic research to an individual project that differs from the research study. Many local factors are likely to be more important than general empirical results. For this reason, researchers in software analytics argue that analysts should not try to draw general conclusions but should provide analyses of the data for specific systems. 

## 24.5.1 Product metrics

Product metrics are predictor metrics used to quantify internal attributes of a software system. Examples of product metrics include the system size, measured in lines of code, or the number of methods associated with each object class. Unfortunately, as I have explained earlier in this section, software characteristics that can be easily measured, such as size and cyclomatic complexity, do not have a clear and consistent relationship with quality attributes such as understandability and maintainability. The relationships vary depending on the development processes and technology used and the type of system that is being developed. 

Product metrics fall into two classes: 

1. Dynamic metrics, which are collected by measurements made of a program in execution. These metrics can be collected during system testing or after the system has gone into use. An example might be the number of bug reports or the time taken to complete a computation. 

2. Static metrics, which are collected by measurements made of representations of the system, such as the design, program, or documentation. Examples of static metrics are shown in Figure 24.11. 

These types of metrics are related to different quality attributes. Dynamic metrics help to assess the efficiency and reliability of a system. Static metrics help assess the complexity, understandability, and maintainability of a system or its components. 

<table><tr><td>Software metric</td><td>Description</td></tr><tr><td>Fan-in/Fan-out</td><td>Fan-in is a measure of the number of functions or methods that call another function or method (say X). Fan-out is the number of functions that are called by function X. A high value for fan-in means that X is tightly coupled to the rest of the design and changes to X will have extensive knock-on effects. A high value for fan-out suggests that the overall complexity of X may be high because of the complexity of the control logic needed to coordinate the called components.</td></tr><tr><td>Length of code</td><td>This is a measure of the size of a program. Generally, the larger the size of the code of a component, the more complex and error-prone that component is likely to be. Length of code has been shown to be one of the most reliable metrics for predicting error-proneness in components.</td></tr><tr><td>Cyclomatic complexity</td><td>This is a measure of the control complexity of a program. This control complexity may be related to program understandability. I discuss cyclomatic complexity in Chapter 8.</td></tr><tr><td>Length of identifiers</td><td>This is a measure of the average length of identifiers (names for variables, classes, methods, etc.) in a program. The longer the identifiers, the more likely they are to be meaningful and hence the more understandable the program.</td></tr><tr><td>Depth of conditional nesting</td><td>This is a measure of the depth of nesting of if-statements in a program. Deeply nested if-statements are hard to understand and potentially error-prone.</td></tr><tr><td>Fog index</td><td>This is a measure of the average length of words and sentences in documents. The higher the value of a document&#x27;s Fog index, the more difficult the document is to understand.</td></tr></table>

A clear relationship usually exists between dynamic metrics and software quality characteristics. It is fairly easy to measure the execution time required for particular functions and to assess the time required to start up a system. These functions relate directly to the system’s efficiency. Similarly, the number of system failures and the type of failure can be logged and related directly to the reliability of the software. I have explained how reliability can be measured in Chapter 12. 

Static metrics, as shown in Figure 24.11, have an indirect relationship with quality attributes. A large number of different metrics have been proposed, and many experiments have tried to derive and validate the relationships between these metrics and attributes, such as system complexity and maintainability. None of these experiments have been conclusive, but program size and control complexity appear be the most reliable predictors of understandability, system complexity, and maintainability. 

The metrics in Figure 24.11 are applicable to any program, but more specific object-oriented metrics have also been proposed. Figure 24.12 summarizes Chidamber and Kemerer’s suite (sometimes called the CK suite) of six objectoriented metrics (Chidamber and Kemerer 1994). Although these metrics were originally proposed in the early 1990s, they are still the most widely used object-oriented (OO) metrics. Some UML design tools automatically collect values for these metrics as UML diagrams are created. 

El-Amam’s review of object-oriented metrics discussed the CK metrics and other OO metrics (El-Amam 2001). It concluded that there was insufficient evidence to understand how these and other object-oriented metrics relate to external software qualities. This situation has not really changed since his analysis in 2001. We still don’t know how to use measurements of object-oriented programs to draw reliable conclusions about their quality. 

<table><tr><td>Object-oriented metric</td><td>Description</td></tr><tr><td>Weighted methods per class (WMC)</td><td>This is the number of methods in each class, weighted by the complexity of each method. Therefore, a simple method may have a complexity of 1, and a large and complex method a much higher value. The larger the value for this metric, the more complex the object class. Complex objects are more likely to be difficult to understand. They may not be logically cohesive, so they cannot be reused effectively as superclasses in an inheritance tree.</td></tr><tr><td>Depth of inheritance tree (DIT)</td><td>This represents the number of discrete levels in the inheritance tree where subclasses inherit attributes and operations (methods) from superclasses. The deeper the inheritance tree, the more complex the design. Many object classes may have to be understood to understand the object classes at the leaves of the tree.</td></tr><tr><td>Number of children (NOC)</td><td>This is a measure of the number of immediate subclasses in a class. It measures the breadth of a class hierarchy, whereas DIT measures its depth. A high value for NOC may indicate greater reuse. It may mean that more effort should be made in validating base classes because of the number of subclasses that depend on them.</td></tr><tr><td>Coupling between object classes (CBO)</td><td>Classes are coupled when methods in one class use methods or instance variables defined in a different class. CBO is a measure of how much coupling exists. A high value for CBO means that classes are highly dependent. Therefore, it is more likely that changing one class will affect other classes in the program.</td></tr><tr><td>Response for a class (RFC)</td><td>RFC is a measure of the number of methods that could potentially be executed in response to a message received by an object of that class. Again, RFC is related to complexity. The higher the value for RFC, the more complex a class, and hence the more likely it is that it will include errors.</td></tr><tr><td>Lack of cohesion in methods (LCOM)</td><td>LCOM is calculated by considering pairs of methods in a class. LCOM is the difference between the number of method pairs without shared attributes and the number of method pairs with shared attributes. The value of this metric has been widely debated, and it exists in several variations. It is not clear if it really adds any additional, useful information over and above that provided by other metrics.</td></tr></table>


Figure 24.12 The CK object-oriented metrics suite


## 24.5.2 Software component analysis

A measurement process that may be part of a software quality assessment process is shown in Figure 24.13. Each system component can be analyzed separately using a range of metrics. The values of these metrics may then be compared for different components and, perhaps, with historical measurement data collected on previous projects. Anomalous measurements, which deviate significantly from the norm, usually indicate problems with the quality of these components. 

The key stages in this component measurement process are: 

1. Choose measurements to be made The questions that the measurement is intended to answer should be formulated and the measurements required to 

Figure 24.13 The process of product measurement 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/c2208759147dc339ee51e722ffbbd152d227a6468f190c044d4cc5427ed78357.jpg)


answer these questions defined. Measurements that are not directly relevant to these questions need not be collected. 

2. Select components to be assessed You may not need to assess metric values for all of the components in a software system. Sometimes you can select a representative selection of components for measurement, allowing you to make an overall assessment of system quality. At other times, you may wish to focus on the core components of the system that are in almost constant use. The quality of these components is more important than the quality of components that are infrequently executed. 

3. Measure component characteristics The selected components are measured, and the associated metric values are computed. This step normally involves processing the component representation (design, code, etc.) using an automated data collection tool. This tool may be specially written or may be a feature of design tools that are already in use. 

4. Identify anomalous measurements After the component measurements have been made, you then compare them with each other and to previous measurements that have been recorded in a measurement database. You should look for unusually high or low values for each metric, as these suggest that there could be problems with the component exhibiting these values. 

5. Analyze anomalous components When you have identified components that have anomalous values for your chosen metrics, you should examine them to decide whether or not these anomalous metric values mean that the quality of the component is compromised. An anomalous metric value for complexity (say) does not necessarily mean a poor-quality component. There may be some other reason for the high value, so there may not be any component quality problems. 

If possible, you should maintain all collected data as an organizational resource and keep historical records of all projects even when data has not been used during a particular project. Once a sufficiently large measurement database has been established, you can then make comparisons of software quality across projects and validate the relations between internal component attributes and quality characteristics. 

## 24.5.3 Measurement ambiguity

When you collect quantitative data about software and software processes, you have to analyze that data to understand its meaning. It is easy to misinterpret data and to make incorrect inferences. You cannot simply look at the data on its own. You must also consider the context in which the data is collected. 

To illustrate how collected data can be interpreted in different ways, consider the following scenario, which is concerned with the number of change requests made by a system’s users: 

A manager decides to measure the number of change requests submitted by customers based on an assumption that there is a relationship between these change requests and product usability and suitability. She assumes that the higher the number of change requests, the less the software meets the needs of the customer. 

Handling change requests and changing the software are expensive. The organization therefore decides to modify its process with the aim of improving customer satisfaction and, at the same time, reducing the costs of making changes. The intent is that the process changes will result in better products and fewer change requests. Processes are changed to increase customer involvement in the software design process. Beta testing of all products is introduced, and customer-requested modifications are incorporated in the delivered product. 

After the process changes have been made, the measurement of change requests continues. New versions of products, developed with the modified process, are delivered. In some cases, the number of change requests is reduced; in others, it is increased. The manager is baffled and finds it impossible to understand the effects of the process changes on the product quality. 

To understand why this kind of ambiguity can occur, you have to understand why users might make change requests: 

1. The software is not good enough and does not do what customers want it to do. They therefore request changes to deliver the functionality they require. 

2. Alternatively, the software may be very good, and so it is widely and heavily used. Change requests may be generated because many software users creatively think of new things that could be done with the software. 

Increasing the customer’s involvement in the process may reduce the number of change requests for products where the customers were unhappy. The process changes have been effective and have made the software more usable and suitable. Alternatively, however, the process changes may not have worked, and customers may have decided to look for an alternative system. The number of change requests might decrease because the product has lost market share to a rival product and there are consequently fewer product users. 

On the other hand, the process changes might lead to many new, happy customers who wish to participate in the product development process. They therefore generate more change requests. Changes to the process of handling change requests may contribute to this increase. If the company is more responsive to customers, they may generate more change requests because they know that these requests will be taken seriously. They believe that their suggestions will probably be incorporated in later versions of the software. Alternatively, the number of change requests might have increased because the beta-test sites were not typical of most usage of the program. 

To analyze the change request data, you do not simply need to know the number of change requests. You need to know who made the request, how the software is used, and why the request was made. You also need information about external factors such as modifications to the change request procedure or market changes that might have an effect. With this information, you are in a better position to find out if the process changes have been effective in increasing product quality. 

This illustrates the difficulties of understanding the effects of changes. The “scientific” approach to this problem is to reduce the number of factors that might affect the measurements made. However, processes and products that are being measured are not insulated from their environment. The business environment is constantly changing, and it is impossible to avoid changes to work practice just because they may make comparisons of data invalid. As such, quantitative data about human activities cannot always be taken at face value. The reasons a measured value changes are often ambiguous. These reasons must be investigated in detail before any conclusions can be drawn from any measurements. 

## 24.5.4 Software analytics

Over the past few years, the notion of “big data analysis” has emerged as a means of discovering insights by automatically mining and analyzing very large volumes of automatically collected data. It is possible to discover relationships between data items that could not be found by manual data analysis and modeling. Software analytics is the application of such techniques to data about software and software processes. 

Two factors have made software analytics possible: 

1. The automated collection of user data by software product companies when their product is used. If the software fails, information about the failure and the state of the system can be sent over the Internet from the user’s computer to servers run by the product developer. As a result, large volumes of data about individual products such as Internet Explorer or Photoshop have become available for analysis. 

2. The use of open-source software available on platforms such as Sourceforge and GitHub and open-source repositories of software engineering data (Menzies and Zimmermann 2013). The source code of open-source software is available for automated analysis and can sometimes be linked with data in the opensource repository. 

Menzies and Zimmerman (Menzies and Zimmermann 2013) define software analytics as: 

Software analytics is analytics on software data for managers and software engineers with the aim of empowering software development individuals and teams to gain and share insight from their data to make better decisions. 

Menzies and Zimmermann emphasize that the point of analytics is not to derive general theories about software but to identify specific issues that are of interest to software developers and managers. Analytics aims to provide information about these issues in real time so that actions can be taken in response to the information provided by the analysis. In a study of managers at Microsoft, Buse and Zimmermann (Buse and Zimmermann 2012) identified information needs such as how to target testing, inspections, and refactoring, when to release software, and how to understand the needs of software customers. 

A range of different data mining and analysis tools can be used for software analytics (Witten, Frank, and Hall 2011). In general, it is impossible to know what are the best analysis tools to use in a particular situation. You have to experiment with several tools to discover which are most effective. Buse and Zimmerman suggest a number of guidelines for tool use: 

■ Tools should be easy to use, as managers are unlikely to have experience with analysis. 

■ Tools should run quickly and produce concise outputs rather than large volumes of information. 

■ Tools should make many measurements using as many parameters as possible. It is impossible to predict in advance what insights might emerge. 

Tools should be interactive and allow managers and developers to explore the analyses. They should recognize that managers and developers are interested in different things. They should not be predictive but should support decision making based on the analysis of past and current data. 

Zhang and her colleagues (Zhang et al. 2013) describe an excellent practical application of software analytics for performance debugging. User software was instrumented to collect data on response times and the associated system state. When the response time was greater than expected, this data was sent for analysis. The automated analysis highlighted performance bottlenecks in the software. The development team could then improve the algorithms to eliminate the bottleneck so that performance was improved in a later software release. 

At the time of writing, software analytics is immature, and it is too early to say what effect it will have. Not only are there general problems of “big data” processing (Harford 2013), but it will always be the case that our knowledge depends on collected data from large companies. This data is primarily from software products, and it is unclear if the tools and techniques that are appropriate for products can also be used with custom software. Small companies are unlikely to invest in the data collection systems that are required for automated analysis and so they may not be able to use software analytics. 

## Key Points

■ Software quality management is concerned with ensuring that software has a low number of defects and that it reaches the required standards of maintainability, reliability, portability, and so forth. It includes defining standards for processes and products and establishing processes to check that these standards have been followed. 

■ Software standards are important for quality assurance as they represent an identification of best practice. When developing software, standards provide a solid foundation for building good-quality software. 

■ Reviews of the software process deliverables involve a team of people who check that quality standards are being followed. Reviews are the most widely used technique for assessing quality. 

■ In a program inspection or peer review, a small team systematically checks the code. They read the code in detail and look for possible errors and omissions. The problems detected are then discussed at a code review meeting. 

■ Agile quality management does not usually rely on a separate quality management team. Instead, it relies on establishing a quality culture where the development team works togethe to improve software quality. 

■ Software measurement can be used to gather quantitative data about software and the software process. You may be able to use the values of the software metrics that are collected to make inferences about product and process quality. 

■ Product quality metrics are particularly useful for highlighting anomalous components that may have quality problems. These components should then be analyzed in more detail. 

■ Software analytics is the automated analysis of large volumes of software product and process data to discover relationships that may provide insights for project managers and developers. 

## Fu r the r Reading

Software Quality Assurance: From Theory to Implementation. An excellent, still relevant, book on the principles and practice of software quality assurance. It includes a discussion of standards such as ISO 9001. (D. Galin, Addison-Wesley, 2004). 

“Misleading Metrics and Unsound Analyses.” An excellent article by leading metrics researchers that discusses the difficulties of understanding what measurements really mean. (B. Kitchenham, R. Jeffrey and C. Connaughton, IEEE Software, 24 (2), March–April 2007). http://dx.doi.org/10.1109/MS.2007.49 

“A Practical Guide to Implementing an Agile QA Process on Scrum Projects.” This slide set presents an overview of how to integrate software quality assurance with agile development using Scrum. (S. Rayhan, 2008). https://www.scrumalliance.org/system/resource_files/0000/0459/agileqa.pdf 

“Software Analytics: So What?” This is a good introductory article that explains what software analytics is and why it is increasingly important. It is the introduction to a special issue on software analytics, and you may find several other articles in that issue to be helpful in understanding software analytics. (T. Menzies and T. Zimmermann, IEEE Software, 30 (4), July–August 2013). http://dx.doi.org/10.1109/MS.2013.86 

## Web s ite

PowerPoint slides for this chapter: 

www.pearsonglobaleditions.com/Sommerville 

Links to supporting videos: 

http://software-engineering-book.com/videos/software-management/ 

## E xe rci s e s

24.1. Define the terms quality assurance and quality control. List out the key points included in Humphrey’s outline structure for software management. 

24.2. Explain how standards may be used to capture organizational wisdom about effective methods of software development. Suggest four types of knowledge that might be captured in organizational standards. 

24.3. Discuss the assessment of software quality according to the quality attributes shown in Figure 24.2. You should consider each attribute in turn and explain how it might be assessed 

24.4. Briefly describe possible standards that might be used for: 

■ the use of control constructs in C, C#, or Java; 

■ reports that might be submitted for a term project in a university; 

■ the process of making and approving program changes (web Chapter 26); and 

■ the process of purchasing and installing a new computer. 

24.5. Assume you work for an organization that develops database products for individuals and small businesses. This organization is interested in quantifying its software development. Write a report suggesting appropriate metrics and suggest how these can be collected. 

24.6. Briefly explain what happens during the software quality review process and the software quality inspection process. 

24.7. What problems are likely to arise if formalized program inspections are introduced in a company where some software is developed using agile methods. 

24.8. What is a software metric? Define different types of software metrics with examples. 

24.9. You work for a software product company and your manager has read an article on software analytics. She asks you to do some research in this area. Survey the literature on analytics and write a short report that summarizes work in software analytics and issues to be considered if analytics is introduced. 

24.10 A colleague who is a very good programmer produces software with a low number of defects but consistently ignores organizational quality standards. How should her managers react to this behavior? 

## Re f e r en ce s



Bamford, R., and W. J. Deibler. 2003. “ISO 9001:2000 for Software and Systems Providers: An Engi neering Approach.” Boca Raton, FL: CRC Press. 





Buse, R. P. L., and T. Zimmermann. 2012. “Information Needs for Software Development Analytics.” In Int. Conf. on Software Engineering, 987–996. doi:10.1109/ICSE.2012.6227122. 





Chidamber, S., and C. Kemerer. 1994. “A Metrics Suite for Object-Oriented Design.” IEEE Trans. on Software Eng. 20 (6): 476–493. doi:10.1109/32.295895. 





El-Amam, K. 2001. “Object-Oriented Metrics: A Review of Theory and Practice.” National Research Council of Canada. http://seg.iit.nrc.ca/English/abstracts/NRC44190.html. 





Fagan, M. E. 1986. “Advances in Software Inspections.” IEEE Trans. on Software Eng. SE-12 (7): 744–751. doi:10.1109/TSE.1986.6312976. 





Harford, T. 2013. “Big Data: Are We Making a Big Mistake?” Financial Times, March 28. http:// timharford.com/2014/04/big-data-are-we-making-a-big-mistake/ 





Humphrey, W. 1989. Managing the Software Process. Reading, MA: Addison-Wesley. 





IEEE. 2003. IEEE Software Engineering Standards Collection on CD-ROM. Los Alamitos, CA: IEEE Computer Society Press. 





Ince, D. 1994. ISO 9001 and Software Quality Assurance. London: McGraw-Hill. 





Kitchenham, B. 1990. “Software Development Cost Models.” In Software Reliability Handbook, edited by P. Rook, 487–517. Amsterdam: Elsevier. 





McConnell, S. 2004. Code Complete: A Practical Handbook of Software Construction, 2nd ed. Seat tle, WA: Microsoft Press. 





Menzies, T., and T. Zimmermann. 2013. “Software Analytics: So What?” IEEE Software 30 (4): 31–37. doi:10.1109/MS.2013.86. 





Witten, I. H., E. Frank, and M. A. Hall. 2011. Data Mining: Practical Machine Learning Tools and Techniques. Burlington, MA: Morgan Kaufmann. 





Zhang, D, S. Han, Y. Dang, J-G. Lou, H. Zhang, and T. Xie. 2013. “Software Analytics in Practice.” IEEE Software 30 (5): 30–37. doi:10.1109/MS.2013.94. 



![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/d46dcbba992f7a44af980c26fa6714561a7e65af1610271b131bceda90339bc4.jpg)


# Configuration management

## Objectives

The objective of this chapter is to introduce you to software configuration management processes and tools. When you have read the chapter, you will: 

know the essential functionality that should be provided by a version control system, and how this is realized in centralized and distributed systems; 

■ understand the challenges of system building and the benefits of continuous integration and system building; 

■ understand why software change management is important and the essential activities in the change management process; 

■ understand the basics of software release management and how it differs from version management. 

## Contents

25.1 Version management 

25.2 System building 

25.3 Change management 

25.4 Release management 

Software systems are constantly changing during development and use. Bugs are discovered and have to be fixed. System requirements change, and you have to implement these changes in a new version of the system. New versions of hardware and system platforms are released, and you have to adapt your systems to work with them. Competitors introduce new features in their system that you have to match. As changes are made to the software, a new version of a system is created. Most systems, therefore, can be thought of as a set of versions, each of which may have to be maintained and managed. 

Configuration management (CM) is concerned with the policies, processes, and tools for managing changing software systems (Aiello and Sachs 2011). You need to manage evolving systems because it is easy to lose track of what changes and component versions have been incorporated into each system version. Versions implement proposals for change, corrections of faults, and adaptations for different hardware and operating systems. Several versions may be under development and in use at the same time. If you don’t have effective configuration management procedures in place, you may waste effort modifying the wrong version of a system, delivering the wrong version of a system to customers, or forgetting where the software source code for a particular version of the system or component is stored. 

Configuration management is useful for individual projects as it is easy for one person to forget what changes have been made. It is essential for team projects where several developers are working at the same time on a software system. Sometimes these developers are all working in the same place, but, increasingly, development teams are distributed with members in different locations across the world. The configuration management system provides team members with access to the system being developed and manages the changes that they make to the code. 

The configuration management of a software system product involves four closely related activities (Figure 25.1): 

1. Version control This involves keeping track of the multiple versions of system components and ensuring that changes made to components by different developers do not interfere with each other. 

2. System building This is the process of assembling program components, data, and libraries, then compiling and linking these to create an executable system. 

3. Change management This involves keeping track of requests for changes to delivered software from customers and developers, working out the costs and impact of making these changes, and deciding if and when the changes should be implemented. 

4. Release management This involves preparing software for external release and keeping track of the system versions that have been released for customer use. 

Because of the large volume of information to be managed and the relationships between configuration items, tool support is essential for configuration management. Configuration management tools are used to store versions of system components, build systems from these components, track the releases of system versions to customers, and keep track of change proposals. CM tools range from simple tools that support a single configuration management task, such as bug tracking, to integrated environments that support all configuration management activities. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/9bc6e6d698b3ecd7be14b80b357685b3f6de8965b0dba041a1cc95d88d3a8bf4.jpg)


Agile development, where components and systems are changed several times a day, is impossible without using CM tools. The definitive versions of components are held in a shared project repository, and developers copy them into their own workspace. They make changes to the code and then use system-building tools to create a new system on their own computer for testing. Once they are happy with the changes made, they return the modified components to the project repository. This makes the modified components available to other team members. 

The development of a software product or custom software system takes place in three distinct phases: 

1. A development phase where the development team is responsible for managing the software configuration and new functionality is being added to the software. The development team decides on the changes to be made to the system. 

2. A system testing phase where a version of the system is released internally for testing. This may be the responsibility of a quality management team or an individual or group within the development team. At this stage, no new functionality is added to the system. The changes made at this stage are bug fixes, performance improvements, and security vulnerability repairs. There may be some customer involvement as beta testers during this phase. 

3. A release phase where the software is released to customers for use. After the release has been distributed, customers may submit bug reports and change requests. New versions of the released system may be developed to repair bugs and vulnerabilities and to include new features suggested by customers. 

For large systems, there is never just one “working” version of a system; there are always several versions of the system at different stages of development. Several 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/264dc1a935cf4de85dd98283c502d7989bce9fbabc9c6cb9d67208b46bd3085b.jpg)



Figure 25.2 Multiversion system development



teams may be involved in the development of different system versions. Figure 25.2 shows situations where three versions of a system are being developed:


1. Version 1.5 of the system has been developed to repair bug fixes and improve the performance of the first release of the system. It is the basis of the second system release (R1.1). 

2. Version 2.4 is being tested with a view to it becoming release 2.0 of the system. No new features are being added at this stage. 

3. Version 3 is a development system where new features are being added in response to change requests from customers and the development team. This will eventually be released as release 3.0. 

These different versions have many common components as well as components or component versions that are unique to that system version. The CM system keeps track of the components that are part of each version and includes them as required in the system build. 

In large software projects, configuration management is sometimes part of software quality management (covered in Chapter 24). The quality manager is responsible for both quality management and configuration management. When a pre-release version of the software is ready, the development team hands it over to the quality management team. The QM team checks that the system quality is acceptable. If so, it then becomes a controlled system, which means that all changes to the system have to be agreed on and recorded before they are implemented. 

Many specialized terms are used in configuration management. Unfortunately, these are not standardized. Military software systems were the first systems in which software CM was used, so the terminology for these systems reflected the processes and terminology used in hardware configuration management. Commercial systems developers did not know about military procedures or terminology and so often invented their own terms. Agile methods have also devised new terminology in order to distinguish the agile approach from traditional CM methods. 

<table><tr><td>Term</td><td>Explanation</td></tr><tr><td>Baseline</td><td>A collection of component versions that make up a system. Baselines are controlled, which means that the component versions used in the baseline cannot be changed. It is always possible to re-create a baseline from its constituent components.</td></tr><tr><td>Branching</td><td>The creation of a new codeline from a version in an existing codeline. The new codeline and the existing codeline may then develop independently.</td></tr><tr><td>Codeline</td><td>A set of versions of a software component and other configuration items on which that component depends.</td></tr><tr><td>Configuration (version) control</td><td>The process of ensuring that versions of systems and components are recorded and maintained so that changes are managed and all versions of components are identified and stored for the lifetime of the system.</td></tr><tr><td>Configuration item or software configuration item (SCI)</td><td>Anything associated with a software project (design, code, test data, document, etc.) that has been placed under configuration control. Configuration items always have a unique identifier.</td></tr><tr><td>Mainline</td><td>A sequence of baselines representing different versions of a system.</td></tr><tr><td>Merging</td><td>The creation of a new version of a software component by merging separate versions in different codelines. These codelines may have been created by a previous branch of one of the codelines involved.</td></tr><tr><td>Release</td><td>A version of a system that has been released to customers (or other users in an organization) for use.</td></tr><tr><td>Repository</td><td>A shared database of versions of software components and meta-information about changes to these components.</td></tr><tr><td>System building</td><td>The creation of an executable system version by compiling and linking the appropriate versions of the components and libraries making up the system.</td></tr><tr><td>Version</td><td>An instance of a configuration item that differs, in some way, from other instances of that item. Versions should always have a unique identifier.</td></tr><tr><td>Workspace</td><td>A private work area where software can be modified without affecting other developers who may be using or modifying that software.</td></tr></table>


Figure 25.3 CM terminology


The definition and use of configuration management standards are essential for quality certification in both ISO 9000 and the SEI’s capability maturity model (Bamford and Deibler 2003; Chrissis, Konrad, and Shrum 2011). CM standards in a company may be based on generic standards such as IEEE 828-2012, an IEEE standard for configuration management. These standards focus on CM processes and the documents produced during the CM process (IEEE 2012). Using the external standards as a starting point, companies may then develop more detailed, company-specific standards that are tailored to their specific needs. However, agile methods rarely use these standards because of the documentation overhead involved. 

## 25.1 Version management

Version management is the process of keeping track of different versions of software components and the systems in which these components are used. It also involves ensuring that changes made by different developers to these versions do not interfere with each other. In other words, version management is the process of managing codelines and baselines. 

Figure 25.4 illustrates the differences between codelines and baselines. A codeline is a sequence of versions of source code, with later versions in the sequence derived from earlier versions. Codelines normally apply to components of systems so that there are different versions of each component. A baseline is a definition of a specific system. The baseline specifies the component versions that are included in the system and identifies the libraries used, configuration files, and other system information. In Figure 25.4, you can see that different baselines use different versions of the components from each codeline. In the diagram, I have shaded the boxes representing components in the baseline definition to indicate that these are actually references to components in a codeline. The mainline is a sequence of system versions developed from an original baseline. 

Baselines may be specified using a configuration language in which you define what components should be included in a specific version of a system. It is possible to explicitly specify an individual component version (X.1.2, say) or simply to specify the component identifier (X). If you simply include the component identifier in the configuration description, the most recent version of the component should be used. 

Baselines are important because you often have to re-create an individual version of a system. For example, a product line may be instantiated so that there are specific system versions for each system customer. You may have to re-create the version delivered to a customer if they report bugs in their system that have to be repaired. 

Version control (VC) systems identify, store, and control access to the different versions of components. There are two types of modern version control system: 

1. Centralized systems, where a single master repository maintains all versions of the software components that are being developed. Subversion (Pilato, Collins-Sussman, and Fitzpatrick 2008) is a widely used example of a centralized VC system. 

2. Distributed systems, where multiple versions of the component repository exist at the same time. Git (Loeliger and McCullough 2012), is a widely used example of a distributed VC system. 

Centralized and distributed VC systems provide comparable functionality but implement this functionality in different ways. Key features of these systems include: 

1. Version and release identification Managed versions of a component are assigned unique identifiers when they are submitted to the system. These identifiers allow different versions of the same component to be managed, without changing the component name. Versions may also be assigned attributes, with the set of attributes used to uniquely identify each version. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/43b7b3c2ccff5d1a9fe57a5eaec0ad734ca969d0fec7524c8469ee462e4bc209.jpg)


B1.3 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/333315d0c1df40bcf09e0e8a4fe7121a07ce8251adab504f619856cc40c40038.jpg)


![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/6fe22062cd8cb3f36c0764edbb1b8f4c710a8d076a3d7c289ad1a0db46889c72.jpg)


## Figure 25.4 Codelines and baselines

Libraries and external components L1 L2 Ex1 Ex2 

2. Change history recording The VC system keeps records of the changes that have been made to create a new version of a component from an earlier version. In some systems, these changes may be used to select a particular system version. This involves tagging components with keywords describing the changes made. You then use these tags to select the components to be included in a baseline. 

3. Independent development Different developers may be working on the same component at the same time. The version control system keeps track of components that have been checked out for editing and ensures that changes made to a component by different developers do not interfere. 

4. Project support A version control system may support the development of several projects, which share components. It is usually possible to check in and check out all of the files associated with a project rather than having to work with one file or directory at a time. 

5. Storage management Rather than maintain separate copies of all versions of a component, the version control system may use efficient mechanisms to ensure that duplicate copies of identical files are not maintained. Where there are only small differences between files, the VC system may store these differences rather than maintain multiple copies of files. A specific version may be automatically re-created by applying the differences to a master version. 

Most software development is a team activity, so several team members often work on the same component at the same time. For example, let’s say Alice is making some changes to a system, which involves changing components A, B, and C. At the same time, Bob is working on changes that require making changes to components X, Y, and C. Both Alice and Bob are therefore changing C. It’s important to avoid situations where changes interfere with each other—Bob’s changes to C overwriting Alice’s or vice versa. 

To support independent development without interference, all version control systems use the concept of a project repository and a private workspace. The project repository maintains the “master” version of all components, which is used to create baselines for system building. When modifying components, developers copy 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/1c935b49af96a5734ab64c8c5575295b5927db13775a79919b20dd3419d504e8.jpg)



Figure 25.5 Check-in and check-out from a centralized version repository


Version management system 

(check-out) these from the repository into their workspace and work on these copies. When they have completed their changes, the changed components are returned (checked-in) to the repository. However, centralized and distributed VC systems support independent development of shared components in different ways. 

In centralized systems, developers check out components or directories of components from the project repository into their private workspace and work on these copies in their private workspace. When their changes are complete, they check-in the components back to the repository. This creates a new component version that may then be shared. For an illustration, see Figure 25.5. 

Here, Alice has checked out versions A1.0, B1.0, and C1.0. She has worked on these versions and has created new versions A1.1, B1.1, and C1.1. She checks these new versions into the repository. Bob checks out X1.0, Y1.0, and C1.0. He creates new versions of these components and checks them back in to the repository. However, Alice has already created a new version of C, while Bob has been working on it. His check-in therefore creates another version C1.2, so that Alice’s changes are not overwritten. 

If two or more people are working on a component at the same time, each must check out the component from the repository. If a component has been checked out, the version control system warns other users wanting to check out that component that it has been checked out by someone else. The system will also ensure that when the modified components are checked in, the different versions are assigned different version identifiers and are stored separately. 

In a distributed VC system, such as Git, a different approach is used. A “master” repository is created on a server that maintains the code produced by the development team. Instead of simply checking out the files that they need, a developer creates a clone of the project repository that is downloaded and installed on his or her computer. 

Developers work on the files required and maintain the new versions on their private repository on their own computer. When they have finished making changes, they “commit” these changes and update their private server repository. They may then “push” these changes to the project repository or tell the integration manager that changed versions are available. He or she may then “pull” these files to the project repository (see Figure 25.6). In this example, both Bob and Alice have cloned the project repository and have updated files. They have not yet pushed these back to the project repository. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/0681b60c96e391d08bbed953d1f2e2ca854e75a148fc80e1cd5cea1b65e6686f.jpg)


## Figure 25.6 Repository cloning

This model of development has a number of advantages: 

1. It provides a backup mechanism for the repository. If the repository is corrupted, work can continue and the project repository can be restored from local copies. 

2. It allows for offline working so that developers can commit changes if they do not have a network connection. 

3. Project support is the default way of working. Developers can compile and test the entire system on their local machines and test the changes they have made. 

Distributed version control is essential for open-source development where several people may be working simultaneously on the same system without any central coordination. There is no way for the open-source system “manager” to know when changes will be made. In this case, as well as a private repository on their own computer, developers also maintain a public server repository to which they push new versions of components that they have changed. It is then up to the open-source system “manager” to decide when to pull these changes into the definitive system. This organization is shown in Figure 25.7. 

In this example, Charlie is the integration manager for the open-source system. Alice and Bob work independently on system development and clone the definitive project repository (1). As well as their private repositories, both Alice and Bob maintain a public repository on a server than can be accessed by Charlie. When they have made and tested changes, they push the changed versions from their private repositories to their personal public repositories and tell Charlie that these repositories are available (2). Charlie pulls these from their repositories into his 

Figure 25.8 Branching and merging 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/b58af188da7113748e8e770fab9416f8df3eb219c5f89b92d6515496dfbf92c4.jpg)



Figure 25.7 Opensource development


own private repository for testing (3). Once he is satisfied that the changes are acceptable, he then updates the definitive project repository (4). 

A consequence of the independent development of the same component is that codelines may branch. Rather than a linear sequence of versions that reflect changes to the component over time, there may be several independent sequences, as shown in Figure 25.8. This is normal in system development, where different developers work independently on different versions of the source code and change it in different ways. It is generally recommended when working on a system that a new branch should be created so that changes do not accidentally break a working system. 

At some stage, it may be necessary to merge codeline branches to create a new version of a component that includes all changes that have been made. This is also shown in Figure 25.8, where component versions 2.1.2 and 2.3 are merged to create version 2.4. If the changes made involve completely different parts of the code, the component versions may be merged automatically by the version control system by combining the code changes. This is the normal mode of operation when new features have been added. These code changes are merged into the master copy of the system. However, the changes made by different developers sometimes overlap. The changes may be incompatible and interfere with each other. In this case, a developer has to check for clashes and make changes to the components to resolve the incompatibilities between the different versions. 

When version control systems were first developed, storage management was one of their most important functions. Disk space was expensive, and it was important to 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/f78dcdf50c1f003208a17feaf66579f4d3572ac2a26752a54f115c8d0ad8cf27.jpg)


Figure 25.9 Storage management using deltas 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/792f3b630f451994d17b180969676d91ea7bcbbc1d167cade05914940356b482.jpg)


minimize the disk space used by the different copies of components. Instead of keeping a complete copy of each version, the system stores a list of differences (deltas) between one version and another. By applying these to a master version (usually the most recent version), a target version can be re-created. This is illustrated in Figure 25.9. 

When a new version is created, the system simply stores a delta, a list of differences, between the new version and the older version used to create that new version. In Figure 25.9, the shaded boxes represent earlier versions of a component that are automatically re-created from the most recent component version. Deltas are usually stored as lists of changed lines, and, by applying these automatically, one version of a component can be created from another. As the most recent version of a component will most likely be the one used, most systems store that version in full. The deltas then define how to re-create earlier system versions. 

One of the problems with a delta-based approach to storage management is that it can take a long time to apply all of the deltas. As disk storage is now relatively cheap, Git uses an alternative, faster approach. Git does not use deltas but applies a standard compression algorithm to stored files and their associated meta-information. It does not store duplicate copies of files. Retrieving a file simply involves decompressing it, with no need to apply a chain of operations. Git also uses the notion of packfiles where several smaller files are combined into an indexed single file. This reduces the overhead associated with lots of small files. Deltas are used within packfiles to further reduce their size. 

## 25.2 System building

System building is the process of creating a complete, executable system by compiling and linking the system components, external libraries, configuration files, and other information. System-building tools and version control tools must be integrated as the build process takes component versions from the repository managed by the version control system. 

System building involves assembling a large amount of information about the software and its operating environment. Therefore, it always makes sense to use an automated build tool to create a system build (Figure 25.10). Notice that you don’t just need the source code files that are involved in the build. You may have to link these with externally provided libraries, data files (such as a file of error messages), and configuration files that define the target installation. You may have to specify the versions of the compiler and other software tools that are to be used in the build. Ideally, you should be able to build a complete system with a single command or mouse click. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/6884f49f618c05bf292c3c293b473c483951c74425156e20aba3c168b3107f58.jpg)


Tools for system integration and building include some or all of the following features: 

1. Build script generation The build system should analyze the program that is being built, identify dependent components, and automatically generate a build script (configuration file). The system should also support the manual creation and editing of build scripts. 

2. Version control system integration The build system should check out the required versions of components from the version control system. 

3. Minimal recompilation The build system should work out what source code needs to be recompiled and set up compilations if required. 

4. Executable system creation The build system should link the compiled object code files with each other and with other required files, such as libraries and configuration files, to create an executable system. 

5. Test automation Some build systems can automatically run automated tests using test automation tools such as JUnit. These check that the build has not been “broken” by changes. 

6. Reporting The build system should provide reports about the success or failure of the build and the tests that have been run. 

7. Documentation generation The build system may be able to generate release notes about the build and system help pages. 

The build script is a definition of the system to be built. It includes information about components and their dependencies, and the versions of tools used to compile and link the system. The configuration language used to define the build script includes constructs to describe the system components to be included in the build and their dependencies. 

Building is a complex process, which is potentially error-prone, as three different system platforms may be involved (Figure 25.11): 

1. The development system, which includes development tools such as compilers and source code editors. Developers check out code from the version control system into 

Figure 25.11 Development, build, and target platforms 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/2e2cad56e6c6da0659db580719f2cc157aab94323f3db9efe05a9f0a5d486548.jpg)


a private workspace before making changes to the system. They may wish to build a version of a system for testing in their development environment before committing changes that they have made to the version control system. This involves using local build tools that use checked-out versions of components in the private workspace. 

2. The build server, which is used to build definitive, executable versions of the system. This server maintains the definitive versions of a system. All of the system developers check in code to the version control system on the build server for system building. 

3. The target environment, which is the platform on which the system executes. This may be the same type of computer that is used for the development and build systems. However, for real-time and embedded systems, the target environment is often smaller and simpler than the development environment (e.g., a cell phone). For large systems, the target environment may include databases and other application systems that cannot be installed on development machines. In these situations, it is not possible to build and test the system on the development computer or on the build server. 

Agile methods recommend that very frequent system builds should be carried out, with automated testing used to discover software problems. Frequent builds are part of a process of continuous integration as shown in Figure 25.12. In keeping with the agile methods notion of making many small changes, continuous integration involves rebuilding the mainline frequently, after small source code changes have been made. The steps in continuous integration are: 

1. Extract the mainline system from the VC system into the developer’s private workspace. 

2. Build the system and run automated tests to ensure that the built system passes all tests. If not, the build is broken, and you should inform whoever checked in the last baseline system. He or she is responsible for repairing the problem. 

3. Make the changes to the system components. 

4. Build the system in a private workspace and rerun system tests. If the tests fail, continue editing. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/612e50d1c2ac92b8608361701b40fb2d99ca8cf5d274c58c987a90d6cd1002ab.jpg)


## Figure 25.12 Continuous integration

5. Once the system has passed its tests, check it into the build system server but do not commit it as a new system baseline in the VC system. 

6. Build the system on the build server and run the tests. Alternatively, if you are using Git, you can pull recent changes from the server to your private workspace. You need to do this in case others have modified components since you checked out the system. If this is the case, check out the components that have failed and edit these so that tests pass on your private workspace. 

7. If the system passes its tests on the build system, then commit the changes you have made as a new baseline in the system mainline. 

Tools such as Jenkins (Smart 2011) are used to support continuous integration. These tools can be set up to build a system as soon as a developer has completed a repository update. 

The advantage of continuous integration is that it allows problems caused by the interactions between different developers to be discovered and repaired as soon as possible. The most recent system in the mainline is the definitive working system. However, although continuous integration is a good idea, it is not always possible to implement this approach to system building: 

1. If the system is very large, it may take a long time to build and test, especially if integration with other application systems is involved. It may be impractical to build the system being developed several times per day. 

2. If the development platform is different from the target platform, it may not be possible to run system tests in the developer’s private workspace. There may be differences in hardware, operating system, or installed software. Therefore, more time is required for testing the system. 

For large systems or for systems where the execution platform is not the same as the development platform, continuous integration is usually impossible. In those circumstances, frequent system building is supported using a daily build system: 

1. The development organization sets a delivery time (say 2 p.m.) for system components. If developers have new versions of the components that they are writing, they must deliver them by that time. Components may be incomplete but should provide some basic functionality that can be tested. 

2. A new version of the system is built from these components by compiling and linking them to form a complete system. 

3. This system is then delivered to the testing team, which carries out a set of predefined system tests. 

4. Faults that are discovered during system testing are documented and returned to the system developers. They repair these faults in a subsequent version of the component. 

The advantages of using frequent builds of software are that the chances of finding problems stemming from component interactions early in the process are increased. Frequent building encourages thorough unit testing of components. Psychologically, developers are put under pressure not to “break the build”; that is, they try to avoid checking in versions of components that cause the whole system to fail. They are therefore reluctant to deliver new component versions that have not been properly tested. Consequently, less time is spent during system testing discovering and coping with software faults that could have been found by the developer. 

As compilation is a computationally intensive process, tools to support system building may be designed to minimize the amount of compilation that is required. They do this by checking if a compiled version of a component is available. If so, there is no need to recompile that component. Therefore, there has to be a way of unambiguously linking the source code of a component with its equivalent object code. 

This linking is accomplished by associating a unique signature with each file where a source code component is stored. The corresponding object code, which has been compiled from the source code, has a related signature. The signature identifies each source code version and is changed when the source code is edited. By comparing the signatures on the source and object code files, it is possible to decide if the source code component was used to generate the object code component. 

Two types of signature may be used, as shown in Figure 25.13: 

1. Modification timestamps The signature on the source code file is the time and date when that file was modified. If the source code file of a component has been modified after the related object code file, then the system assumes that recompilation to create a new object code file is necessary. 

For example, say components Comp.java and Comp.class have modification signatures of 17:03:05:02:14:2014 and 16:58:43:02:14:2014, respectively. This means that the Java code was modified at 3 minutes and 5 seconds past 5 on the 14th of February 2014 and the compiled version was modified at 58 minutes and 43 seconds past 4 on the 14th of February 2014. In this case, the system would automatically recompile Comp.java because the compiled version has an earlier modification date than the most recent version of the component. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/e6cc272b07de0f8126461b955656e03b1dd1c3d843b0626204e499da52294e6d.jpg)


## Figure 25.13 Linking source and object code

2. Source code checksums The signature on the source code file is a checksum calculated from data in the file. A checksum function calculates a unique number using the source text as input. If you change the source code (even by one character), this will generate a different checksum. You can therefore be confident that source code files with different checksums are actually different. The checksum is assigned to the source code just before compilation and uniquely identifies the source file. The build system then tags the generated object code file with the checksum signature. If there is no object code file with the same signature as the source code file to be included in a system, then recompilation of the source code is necessary. 

As object code files are not normally versioned, the first approach means that only the most recently compiled object code file is maintained in the system. This is normally related to the source code file by name; that is, it has the same name as the source code file but with a different suffix. Therefore, the source file Comp.Java may generate the object file Comp.class. Because source and object files are linked by name, it is not usually possible to build different versions of a source code component into the same directory at the same time. The compiler would generate object files with the same name, so only the most recently compiled version would be available. 

The checksum approach has the advantage of allowing many different versions of the object code of a component to be maintained at the same time. The signature rather than the filename is the link between source and object code. The source code and object code files have the same signature. Therefore, when you recompile a component, it does not overwrite the object code, as would normally be the case when the timestamp is used. Rather, it generates a new object code file and tags it with the source code signature. Parallel compilation is possible, and different versions of a component may be compiled at the same time. 

## 25.3 Change management

Change is a fact of life for large software systems. Organizational needs and requirements change during the lifetime of a system, bugs have to be repaired, and systems have to adapt to changes in their environment. To ensure that the changes are applied to the system in a controlled way, you need a set of tool-supported, change management processes. Change management is intended to ensure that the evolution of the system is controlled and that the most urgent and cost-effective changes are prioritized. 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/c19b05defe12789358e4c8a316dcc91494467e4f3810423799d1e4250b299cd1.jpg)



Figure 25.14 The change management process


Change management is the process of analyzing the costs and benefits of proposed changes, approving those changes that are cost-effective, and tracking which components in the system have been changed. Figure 25.14 is a model of a change management process that shows the main change management activities. This process should come into effect when the software is handed over for release to customers or for deployment within an organization. 

Many variants of this process are in use depending on whether the software is a custom system, a product line, or an off-the-shelf product. The size of the company also makes a difference—small companies use a less formal process than large companies that are working with corporate or government customers. However, all change management processes should include some way of checking, costing, and approving changes. 

Tools to support change management may be relatively simple issue or bug tracking systems or software that is integrated with a configuration management package for large-scale systems, such as Rational Clearcase. Issue tracking systems allow anyone to report a bug or make a suggestion for a system change, and they keep track of how the development team has responded to the issues. These systems do not impose a process on the users and so can be used in many different settings. More complex systems are built around a process model of the change management process. They 

Figure 25.15 A partially completed change request form 

## Change Request Form

<table><tr><td>Project: SICSA/AppProcessing</td><td>Number: 23/02</td></tr><tr><td>Change requester: I. Sommerville</td><td>Date: 20/07/12</td></tr><tr><td colspan="2">Requested change: The status of applicants (rejected, accepted, etc.) should be shown visually in the displayed list of applicants.</td></tr><tr><td>Change analyzer: R. Looek</td><td>Analysis date: 25/07/12</td></tr><tr><td colspan="2">Components affected: ApplicantListDisplay, StatusUpdater</td></tr><tr><td colspan="2">Associated components: StudentDatabase</td></tr><tr><td colspan="2">Change assessment: Relatively simple to implement by changing the display color according to status. A table must be added to relate status to colors. No changes to associated components are required.</td></tr><tr><td colspan="2">Change priority: Medium</td></tr><tr><td colspan="2">Change implementation:</td></tr><tr><td colspan="2">Estimated effort: 2 hours</td></tr><tr><td>Date to SGA app. team: 28/07/12</td><td>CCB decision date: 30/07/12</td></tr><tr><td colspan="2">Decision: Accept change. Change to be implemented in Release 1.2</td></tr><tr><td>Change implementor:</td><td>Date of change:</td></tr><tr><td>Date submitted to QM:</td><td>QM decision:</td></tr><tr><td colspan="2">Date submitted to CM:</td></tr><tr><td colspan="2">Comments:</td></tr></table>

automate the entire process of handling change requests from the initial customer proposal to final change approval and change submission to the development team. 

The change management process is initiated when a system stakeholder completes and submits a change request describing the change required to the system. This could be a bug report, where the symptoms of the bug are described, or a request for additional functionality to be added to the system. Some companies handle bug reports and new requirements separately, but, in principle, both are simply change requests. Change requests may be submitted using a change request form (CRF). Stakeholders may be system owners and users, beta testers, developers, or the marketing department of a company. 

Electronic change request forms record information that is shared between all groups involved in change management. As the change request is processed, information is added to the CRF to record decisions made at each stage of the process. At any time, it therefore represents a snapshot of the state of the change request. In addition to recording the change required, the CRF records the recommendations regarding the change, the estimated costs of the change, and the dates when the change was requested, approved, implemented, and validated. The CRF may also include a section where a developer outlines how the change may be implemented. Again, the degree of formality in the CRF varies depending on the size and type of organization that is developing the system. 

Figure 25.15 is an example of a type of CRF that might be used in a large complex systems engineering project. For smaller projects, I recommend that change requests should be formally recorded; the CRF should focus on describing the 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/01cac65300308137ffc935f0e1b67f3fc3280bcc6b5cc23aa5f8fe04cb4b5c91.jpg)


## Customers and changes

Agile methods emphasize the importance of involving customers in the change prioritization process. The customer representative helps the team decide on the changes that should be implemented in the next development iteration. While this can be effective for systems that are in development for a single customer, it can be a problem in product development where no real customer is working with the team. In those cases, the team has to make its own decisions on change prioritization. 

http://software-engineering-book.com/web/agile-changes/ 

change required, with less emphasis on implementation issues. System developers decide how to implement the change and estimate the time required to complete the change implementation. 

After a change request has been submitted, it is checked to ensure that it is valid. The checker may be from a customer or application support team or, for internal requests, may be a member of the development team. The change request may be rejected at this stage. If the change request is a bug report, the bug may have already been reported and repaired. Sometimes, what people believe to be problems are actually misunderstandings of what the system is expected to do. On occasions, people request features that have already been implemented but that they don’t know about. If any of these features are true, the issue is closed and the form is updated with the reason for closure. If it is a valid change request, it is then logged as an outstanding request for subsequent analysis. 

For valid change requests, the next stage of the process is change assessment and costing. This function is usually the responsibility of the development or maintenance team as they can work out what is involved in implementing the change. The impact of the change on the rest of the system must be checked. To do this, you have to identify all of the components affected by the change. If making the change means that further changes elsewhere in the system are needed, this will obviously increase the cost of change implementation. Next, the required changes to the system modules are assessed. Finally, the cost of making the change is estimated, taking into account the costs of changing related components. 

Following this analysis, a separate group decides if it is cost-effective for the business to make the change to the software. For military and government systems, this group is often called the change control board (CCB). In industry, it may be called something like a “product development group” responsible for making decisions about how a software system should evolve. This group should review and approve all change requests, unless the changes simply involve correcting minor errors on screen displays, web pages, or documents. These small requests should be passed to the development team for immediate implementation. 

The CCB or product development group considers the impact of the change from a strategic and organizational rather than a technical point of view. It decides whether the change in question is economically justified, and it prioritizes accepted changes for implementation. Accepted changes are passed back to the development group; 

rejected change requests are closed and no further action is taken. The factors that influence the decision on whether or not to implement a change include: 

1. The consequences of not making the change When assessing a change request, you have to consider what will happen if the change is not implemented. If the change is associated with a reported system failure, the seriousness of that failure has to be taken into account. If the system failure causes the system to crash, this is very serious, and failure to make the change may disrupt the operational use of the system. On the other hand, if the failure has a minor effect, such as incorrect colors on a display, then it is not important to fix the problem quickly. The change should therefore have a low priority. 

2. The benefits of the change Will the change benefit many users of the system, or will it only benefit the change proposer? 

3. The number of users affected by the change If only a few users are affected, then the change may be assigned a low priority. In fact, making the change may be inadvisable if it means that the majority of system users have to adapt to it. 

4. The costs of making the change If making the change affects many system components (hence increasing the chances of introducing new bugs) and/or takes a lot of time to implement, then the change may be rejected. 

5. The product release cycle If a new version of the software has just been released to customers, it may make sense to delay implementation of the change until the next planned release (see Section 25.4). 

Change management for software products (e.g., a CAD system product), rather than custom systems specifically developed for a certain customer, are handled in a different way. In software products, the customer is not directly involved in decisions about system evolution, so the relevance of the change to the customer’s business is not an issue. Change requests for these products come from the customer support team, the company marketing team, and the developers themselves. These requests may reflect suggestions and feedback from customers or analyses of what is offered by competing products. 

The customer support team may submit change requests associated with bugs that have been discovered and reported by customers after the software has been released. Customers may use a web page or email to report bugs. A bug management team then checks that the bug reports are valid and translates them into formal system change requests. Marketing staff may meet with customers and investigate competitive products. They may suggest changes that should be included to make it easier to sell a new version of a system to new and existing customers. The system developers themselves may have some good ideas about new features that can be added to the system. 

The change request process shown in Figure 25.14 is initiated after a system has been released to customers. During development, when new versions of the system are created through daily (or more frequent) system builds, there is no need for a formal change management process. Problems and requested changes are recorded in an issue tracking system and discussed in daily meetings. Changes that only affect individual components are passed directly to the system developer, who either accepts them or makes a case for why they are not required. However, an independent authority, such as the system architect, should assess and prioritize changes that cut across system modules that have been produced by different development teams. 

<table><tr><td colspan="5">// SICSA project (XEP 6087)</td></tr><tr><td colspan="5">//</td></tr><tr><td colspan="5">// APP-SYSTEM/AUTH/RBAC/USER_ROLE</td></tr><tr><td colspan="5">//</td></tr><tr><td colspan="5">// Object: currentRole</td></tr><tr><td colspan="5">// Author: R. Looek</td></tr><tr><td colspan="5">// Creation date: 13/11/2012</td></tr><tr><td colspan="5">//</td></tr><tr><td colspan="5">// © St Andrews University 2012</td></tr><tr><td colspan="5">//</td></tr><tr><td colspan="5">// Modification history</td></tr><tr><td>// Version</td><td>Modifier</td><td>Date</td><td>Change</td><td>Reason</td></tr><tr><td>// 1.0</td><td>J. Jones</td><td>11/11/2009</td><td>Add header</td><td>Submitted to CM</td></tr><tr><td>// 1.1</td><td>R. Looek</td><td>13/11/2009</td><td>New field</td><td>Change req. R07/02</td></tr></table>

In some agile methods, customers are directly involved in deciding whether a change should be implemented. When they propose a change to the system requirements, they work with the team to assess the impact of that change and then decide whether the change should take priority over the features planned for the next increment of the system. However, changes that involve software improvement are left to the discretion of the programmers working on the system. Refactoring, where the software is continually improved, is not seen as an overhead but as a necessary part of the development process. 

As the development team changes software components, they should maintain a record of the changes made to each component. This is sometimes called the derivation history of a component. A good way to keep the derivation history is in a standardized comment at the beginning of the component source code (Figure 25.16). This comment should reference the change request that triggered the software change. These comments can be processed by scripts that scan all components for the derivation histories and then generate component change reports. For documents, records of changes incorporated in each version are usually maintained in a separate page at the front of the document. I discuss this in the web chapter on documentation (Chapter 30). 

## 25.4 Release management

A system release is a version of a software system that is distributed to customers. For mass-market software, it is usually possible to identify two types of release: major releases, which deliver significant new functionality, and minor releases, which repair bugs and fix customer problems that have been reported. For example, this book is being written on an Apple Mac computer where the operating system is OS 10.9.2. This means minor release 2 of major release 9 of OS 10. Major releases are very important economically to the software vendor, as customers usually have to pay for them. Minor releases are usually distributed free of charge. 

A software product release is not just the executable code of the system. The release may also include: 

■ configuration files defining how the release should be configured for particular installations; 

■ data files, such as files of error messages in different languages, that are needed for successful system operation; 

■ an installation program that is used to help install the system on target hardware; 

■ electronic and paper documentation describing the system; 

■ packaging and associated publicity that have been designed for that release. 

Preparing and distributing a system release for mass-market products is an expensive process. In addition to the technical work involved in creating a release distribution, advertising and publicity material have to be prepared. Marketing strategies may have to be designed to convince customers to buy the new release of the system. Careful thought must be given to release timing. If releases are too frequent or require hardware upgrades, customers may not move to the new release, especially if they have to pay for it. If system releases are infrequent, market share may be lost as customers move to alternative systems. 

The various technical and organizational factors that you should take into account when deciding on when to release a new version of a software product are shown in Figure 25.17. 

Release creation is the process of creating the collection of files and documentation that include all components of the system release. This process involves several steps: 

1. The executable code of the programs and all associated data files must be identified in the version control system and tagged with the release identifier. 

2. Configuration descriptions may have to be written for different hardware and operating systems. 

3. Updated instructions may have to be written for customers who need to configure their own systems. 

4. Scripts for the installation program may have to be written. 

5. Web pages have to be created describing the release, with links to system documentation. 

6. Finally, when all information is available, an executable master image of the software must be prepared and handed over for distribution to customers or sales outlets. 

For custom software or software product lines, the complexity of the system release management process depends on the number of system customers. Special releases of the system may have to be produced for each customer. Individual customers may be running several different releases of the system at the same time on different hardware. Where the software is part of a complex system of systems, several different variants of the individual systems may have to be created. For example, in specialized fire-fighting vehicles, each type of vehicle may have its own version of a software system that is adapted to the equipment in that vehicle. 

<table><tr><td>Factor</td><td>Description</td></tr><tr><td>Competition</td><td>For mass-market software, a new system release may be necessary because a competing product has introduced new features and market share may be lost if these are not provided to existing customers.</td></tr><tr><td>Marketing requirements</td><td>The marketing department of an organization may have made a commitment for releases to be available at a particular date. For marketing reasons, it may be necessary to include new features in a system so that users can be persuaded to upgrade from a previous release.</td></tr><tr><td>Platform changes</td><td>You may have to create a new release of a software application when a new version of the operating system platform is released.</td></tr><tr><td>Technical quality of the system</td><td>If serious system faults are reported that affect the way in which many customers use the system, it may be necessary to correct them in a new system release. Minor system faults may be repaired by issuing patches, distributed over the Internet, which can be applied to the current release of the system.</td></tr></table>


Figure 25.17 Factors influencing system release planning


A software company may have to manage tens or even hundreds of different releases of their software. Their configuration management systems and processes have to be designed to provide information about which customers have which releases of the system and the relationship between releases and system versions. In the event of a problem with a delivered system, you have to be able to recover all of the component versions used in that specific system. 

Therefore, when a system release is produced, it must be documented to ensure that it can be re-created exactly in the future. This is particularly important for customized, long-lifetime embedded systems, such as military systems and those that control complex machines. These systems may have a long lifetime—30 years in some cases. Customers may use a single release of these systems for many years and may require specific changes to that release long after it has been superseded. 

To document a release, you have to record the specific versions of the source code components that were used to create the executable code. You must keep copies of the source code files, corresponding executables, and all data and configuration files. It may be necessary to keep copies of older operating systems and other support software because they may still be in operational use. Fortunately, this no longer means that old hardware always has to be maintained. The older operating systems can run in a virtual machine. 

You should also record the versions of the operating system, libraries, compilers, and other tools used to build the software. These tools may be required in order to build exactly the same system at some later date. Accordingly, you may have to store copies of the platform software and the tools used to create the system in the version control system, along with the source code of the target system. 

When planning the installation of new system releases, you cannot assume that customers will always install new system releases. Some system users may be happy with an existing system and may not consider it worthwhile to absorb the cost of changing to a new release. New releases of the system cannot, therefore, rely on the installation of previous releases. To illustrate this problem, consider the following scenario: 

1. Release 1 of a system is distributed and put into use. 

2. Release 2 requires the installation of new data files, but some customers do not need the facilities of release 2 and so remain with release 1. 

3. Release 3 requires the data files installed in release 2 and has no new data files of its own. 

The software distributor cannot assume that the files required for release 3 have already been installed in all sites. Some sites may go directly from release 1 to release 3, skipping release 2. Some sites may have modified the data files associated with release 2 to reflect local circumstances. Therefore, the data files must be distributed and installed with release 3 of the system. 

One benefit of delivering software as a service (SaaS) is that it avoids all of these problems. It simplifies both release management and system installation for customers. The software developer is responsible for replacing the existing release of a system with a new release, which is made available to all customers at the same time. However, this approach requires that all servers running the services be updated at the same time. To support server updates, specialized distribution management tools such as Puppet (Loope 2011) have been developed for “pushing” new software to servers. 

## Key Points

■ Configuration management is the management of an evolving software system. When maintaining a system, a CM team is put in place to ensure that changes are incorporated into the system in a controlled way and that records are maintained with details of the changes that have been implemented. 

■ The main configuration management processes are concerned with version control, system building, change management, and release management. Software tools are available to support all of these processes. 

■ Version control involves keeping track of the different versions of software components that are created as changes are made to them. 

■ System building is the process of assembling system components into an executable program to run on a target computer system. 

■ Software should be frequently rebuilt and tested immediately after a new version has been built. This makes it easier to detect bugs and problems that have been introduced since the last build. 

■ Change management involves assessing proposals for changes from system customers and other stakeholders and deciding if it is cost-effective to implement these changes in a new release of a system. 

■ System releases include executable code, data files, configuration files, and documentation. Release management involves making decisions on system release dates, preparing all information for distribution and documenting each system release. 

## Fu r the r Reading

Software Configuration Management Patterns: Effective Teamwork, Practical Integration. A relatively short, easy-to-read book that gives good practical advice on configuration management practice, especially for agile methods of development. (S. P. Berczuk with B. Appleton, Addison-Wesley, 2003). 

“Agile Configuration Management for Large Organizations.” This web article describes configuration management practices that can be used in agile development processes, with a particular emphasis on how these can scale to large projects and companies. (P. Schuh, 2007). http://www.ibm.com/ developerworks/rational/library/mar07/schuh/index.html 

Configuration Management Best Practices This is a nicely written book that presents a broader view of configuration management than I have discussed here, including hardware configuration management. It’s geared to large systems projects and does not really cover agile development issues. (Bob Aiello and Leslie Sachs, Addison-Wesley, 2011). 

“A Behind the Scenes Look at Facebook Release Engineering.” This is an interesting article that covers the problems of releasing new versions of large systems in the cloud, something that I haven’t discussed in this chapter. The challenge here is to make sure that all of the servers are updated at the same time so that users don’t see different versions of the system. (P. Ryan, arstechnica.com, 2012). http://arstechnica. com/business/2012/04/exclusive-a-behind-the-scenes-look-at-facebook-release-engineering/ 

“Git SVn Comparison.” This wiki compares the Git and Subversion version control systems. (2013, https://git.wiki.kernel.org/index.php/GitSvnComparsion). 

## Web s ite

PowerPoint slides for this chapter: 

www.pearsonglobaleditions.com/Sommerville 

Links to supporting videos: 

http://software-engineering-book.com/videos/software-management/ 

## E xe rci s e s

25.1. Suggest five possible problems that could arise if a company does not develop effective configuration management policies and processes. 

25.2. In version management, what do codeline and baseline terminologies stand for? List the features included in a version control system. 

25.3. Imagine a situation where two developers are simultaneously modifying three different software components. What difficulties might arise when they try to merge the changes they have made? 

25.4. Software is now often developed by distributed teams, with team members working at different locations and in different time zones. Suggest features in a version control system that could be included to support distributed software development. 

25.5. Describe the difficulties that may arise when building a system from its components. What particular problems might occur when a system is built on a host computer for some target machine? 

25.6. With reference to system building, explain why you may sometimes have to maintain obsolete computers on which large software systems were developed. 

25.7. A common problem with system building occurs when physical filenames are incorporated in system code and the file structure implied in these names differs from that of the target machine. Write a set of programmer’s guidelines that helps avoid this and any other systembuilding problems that you can think of. 

25.8. What are the factors that influence the decision on whether or not a change should be implemented? 

25.9. Describe six essential features that should be included in a tool to support change management processes. 

25.10. Explain why preparing and distributing a system release for mass-market products is an expensive process. 

## Re f e r en ce s



Aiello, B., and L. Sachs. 2011. Configuration Management Best Practices. Boston: Addison-Wesley. 





Bamford, R., and W. J. Deibler. 2003. “ISO 9001:2000 for Software and Systems Providers: An Engineering Approach.” Boca Raton, FL: CRC Press. 





Chrissis, M. B., M. Konrad, and S. Shrum. 2011. CMMI for Development: Guidelines for Process Integration and Product Improvement, 3rd ed. Boston: Addison-Wesley. 





IEEE. 2012. “IEEE Standard for Configuration Management in Systems and Software Engineering” (IEEE Std 828-2012).” doi:10.1109/IEEESTD.2012.6170935. 





Loeliger, J., and M. McCullough. 2012. Version Control with Git: Powerful Tools and Techniques for Collaborative Software Development. Sebastopol, CA: O’Reilly and Associates. 





Loope, J. 2011. Managing Infrastructure with Puppet. Sebastopol, CA: O’Reilly and Associates. 





Pilato, C., B. Collins-Sussman, and B. Fitzpatrick. 2008. Version Control with Subversion. Sebastopol, CA: O’Reilly and Associates. 





Smart, J. F. 2011. Jenkins: The Definitive Guide. Sebastopol, CA: O’Reilly and Associates. 



This page intentionally left blank 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/49ad0c1e9ef82810f49c4c2d9d4359745bc33d204fb1e8d747d1f02eeb87d670.jpg)


# Glossary

## abstract data type

A type that is defined by its operations rather than its representation. The representation is private and may only be accessed by the defined operations. 

## acceptance testing

Customer tests of a system to decide if it is adequate to meet their needs and so should be accepted from a supplier. 

## activity chart

A chart used by project managers to show the dependencies between tasks that have to be completed. The chart shows the tasks, the time expected to complete these tasks and the task dependencies. The critical path is the longest path (in terms of the time required to complete the tasks) through the activity chart. The critical path defines the minimum time required to complete the project. Sometimes called a PERT chart. 

## Ada

A programming language that was developed for the US Department of Defense in the 1980s as a standard language for developing military software. It is based on programming language research from the 1970s and includes constructs such as abstract data types and support for concurrency. It is still used for large, complex military and aerospace systems. 

## agile manifesto

A set of principles encapsulating the ideas underlying agile methods of software development. 

## agile methods

Methods of software development that are geared to rapid software delivery. The software is developed and delivered in increments, and process documentation and bureaucracy are minimized. The focus of development is on the code itself, rather than supporting documents. 

## algorithmic cost modeling

An approach to software cost estimation where a formula is used to estimate the project cost. The parameters in the formula are attributes of the project and the software itself. 

## application family

A set of software application programs that have a common architecture and generic functionality. These can be tailored to the needs of specific customers by modifying components and program parameters. 

## application framework

A set of reusable concrete and abstract classes that implement features common to many applications in a domain (e.g. user interfaces). The classes in the application framework are specialized and instantiated to create an application. 

## application program interface (API)

An interface, generally specified as a set of operations, that allows access to an application program’s functionality. This means that this functionality can be called on directly by other programs and not just accessed through the user interface. 

## architectural pattern (style)

An abstract description of a software architecture that has been tried and tested in a number of different software systems. The pattern description includes information about where it is appropriate to use the pattern and the organization of the components of the architecture. 

## architectural view

A description of a software architecture from a particular perspective. 

## availability

The readiness of a system to deliver services when requested. Availability is usually expressed as a decimal number, so an availability of 0.999 means that the system can deliver services for 999 out of 1000 time units. 

## B

A formal method of software development that is based on implementing a system by systematic transformation of a formal system specification. 

## bar chart (Gantt chart)

A chart used by project managers to show the project tasks, the schedule associated with these tasks and the people who will work on them. It shows the tasks’ start and end dates and the staff allocations against a timeline. 

## black-box testing

An approach to testing where the testers have no access to the source code of a system or its components. The tests are derived from the system specification. 

## BPMN

Business Process Modeling Notation. A notation for defining workflows that describe business processes and service composition. 

## brownfield software development

The development of software for an environment where there are several existing systems that the software being developed must integrate with. 

## C

A programming language that was originally developed to implement the Unix system. C is a relatively low-level system implementation language that allows access to the system hardware and which can be compiled to efficient code. It is widely used for low-level systems programming and embedded systems development. 

## C++

An object-oriented programming language that is a superset of C. 

## C#

An object-oriented programming language, developed by Microsoft, that has much in common with C++, but which includes features that allow more compile-time type checking. 

## Capability Maturity Model (CMM)

The Software Engineering Institute’s Capability Maturity Model, which is used to assess the level of software development maturity in an organization. It has now been superseded by CMMI, but is still widely used. 

## Computer-Aided Software Engineering (CASE)

The term that was invented in the 1980s to describe process of developing software using automated tool support. Virtually all software development is now reliant on tool support so the term ’CASE is no longer widely used. 

## CASE tool

A software tool, such as a design editor or a program debugger, used to support an activity in the software development process. 

## CASE workbench

An integrated set of CASE tools that work together to support a major process activity such as software design or configuration management. Now often called a programming environment. 

## change management

A process to record, check, analyze, estimate and implement proposed changes to a software system. 

## class diagram

A UML diagram types that shows the object classes in a system and their relationships. 

## client–server architecture

An architectural model for distributed systems where the system functionality is offered as a set of services provided by a server. These are accessed by client computers that make use of the services. Variants of this approach, such as three-tier client–server architectures, use multiple servers. 

## cloud computing

The provision of computing and/or application services over the Internet using a ‘cloud’ of servers from an external provider. The ‘cloud’ is implemented using a large number of commodity computers and virtualization technology to make effective use of these systems. 

## CMMI

An integrated approach to process capability maturity modeling based on the adoption of good software engineering practice and integrated quality management. It supports discrete and continuous maturity modeling and integrates systems and software engineering process maturity models. Developed from the original Capability Maturity Model. 

## COCOMO II

See Constructive Cost Modeling. 

## code of ethics and professional practice

A set of guidelines that set out expected ethical and professional behavior for software engineers. This was defined by the major US professional societies (the ACM and the IEEE) and defines ethical behavior under eight headings: public, client and employer, product, judgment, management, colleagues, profession and self. 

## Common Request Broker Architecture (CORBA)

A set of standards proposed by the Object Management Group (OMG) that defines distributed component models and communications. Influential in the development of distributed systems but no longer widely used. 

## component

A deployable, independent unit of software that is completely defined and accessed through a set of interfaces. 

## component model

A set of standards for component implementation, documentation and deployment. These cover the specific interfaces that may be provided by a component, component naming, component interoperation and component composition. Component models provide the basis for middleware to support executing components. 

## component-based software engineering (CBSE)

The development of software by composing independent, deployable software components that are consistent with a component model. 

## conceptual design

The development of a high-level vision of a complex system and a description of its essential capabilities. Designed to be understood by people who are not systems engineers. 

## configurable application system

An application system product, developed by a system vendor, that offers functionality that may be configured for use in different companies and environments. 

## configuration item

A machine-readable unit, such as a document or a source code file, that is subject to change and where the change has to be controlled by a configuration management system. 

## configuration management

The process of managing the changes to an evolving software product. Configuration management involves version management, system building, change management and release management. 

## Constructive Cost Modeling (COCOMO)

A family of algorithmic cost estimation models. COCOMO was first proposed in the early-1980s and has been modified and updated since then to reflect new technology and changing software engineering practice. COCOMO II is its latest instantiation and is a freely available algorithmic cost estimation model that is supported by open source software tools. 

## CORBA

See Common Request Broker Architecture. 

## control metric

A software metric that allows managers to make planning decisions based on information about the software process or the software product that is being developed. Most control metrics are process metrics. 

## critical system

A computer system whose failure can result in significant economic, human or environmental losses. 

## COTS system

A Commercial Off-the-Shelf system. The term COTS is now mostly used in military systems. See configurable application system. 

## CVS

A widely used, open-source software tool used for version management. 

## data processing system

A system that aims to process large amounts of structured data. These systems usually process the data in batches and follow an input-process-output model. Examples of data processing systems are billing and invoicing systems, and payment systems. 

## denial of service attack

An attack on a web-based software system that attempts to overload the system so that it cannot provide its normal service to users. 

## dependability

The dependability of a system is an aggregate property that takes into account the system’s safety, reliability, availability, security, resilience and other attributes. The dependability of a system reflects the extent to which it can be trusted by its users. 

## dependability requirement

A system requirement that is included to help achieve the required dependability for a system. Non-functional dependability requirements specify dependability attribute values; functional dependability requirements are functional requirements that specify how to avoid, detect, tolerate or recover from system faults and failures. 

## dependability case

A structured document that is used to back up claims made by a system developer about the dependability of a system. Specific types of dependability case are safety cases and security cases. 

## design pattern

A well-tried solution to a common problem that captures experience and good practice in a form that can be reused. It is an abstract representation than can be instantiated in a number of ways. 

## digital learning environment

An integrated set of software tools, educational applications and content that is geared to support learning. 

## distributed system

A software system where the software sub-systems or components execute on different processors. 

## domain

A specific problem or business area where software systems are used. Examples of domains include real-time control, business data processing and telecommunications switching. 

## domain model

A definition of domain abstractions, such as policies, procedures, objects, relationships and events. It serves as a base of knowledge about some problem area. 

## DSDM

Dynamic System Development Method. Claimed to be one of the first agile development methods. 

## embedded system

A software system that is embedded in a hardware device e.g. the software system in a cell phone. Embedded systems are usually real-time systems and so have to respond in a timely way to events occurring in their environment. 

## emergent property

A property that only becomes apparent once all of the components of the system have been integrated to create the system. 

## Enterprise Java Beans (EJB)

A Java-based component model. 

## enterprise resource planning (ERP) system

A large-scale software system that includes a range of capabilities to support the operation of business enterprises and which provides a means of sharing information across these capabilities. For example, an ERP system may include support for supply chain management, manufacturing and distribution. ERP systems are configured to the requirements of each company using the system. 

## ethnography

An observational technique that may be used in requirements elicitation and analysis. The ethnographer immerses him or herself in the users’ environment and observes their day-to-day work habits. Requirements for software support can be inferred from these observations. 

## event-based systems

Systems where the control of operation is determined by events that are generated in the system’s environment. Most real-time systems are event-based systems. 

## extreme programming (XP)

A widely-used agile method of software development that includes practices such as scenario-based requirements, test-first development and pair programming. 

## fault avoidance

Developing software in such a way that faults are not introduced into that software. fault detection 

The use of processes and run-time checking to detect and remove faults in a program before these result in a system failure. 

## fault tolerance

The ability of a system to continue in execution even after faults have occurred. 

## fault-tolerant architectures

System architectures that are designed to allow recovery from software faults. 

These are based on redundant and diverse software components. 

## formal methods

Methods of software development where the software is modeled using formal mathematical constructs such as predicates and sets. Formal transformation converts this model to code. Mostly used in the specification and development of critical systems. 

## Gantt chart

See bar chart. 

## Git

A distributed version management and system building tool where developers take complete copies of the project repository to allow concurrent working. 

## GitHub

A server that maintains a large number of Git repositories. Repositories may be private or public. The repositories for many open-source projects are maintained on GitHub. 

## hazard

A condition or state in a system that has the potential to cause or contribute to an accident. 

## host-target development

A mode of software development where the software is developed on a separate computer from where it is executed. The normal approach to development for embedded and mobile systems. 

## iLearn system

A digital learning environment to support learning in schools. Used as a case study in this book. 

## incremental development

An approach to software development where the software is delivered and deployed in increments. 

## information hiding

Using programming language constructs to conceal the representation of data structures and to control external access to these structures. 

## inspection

See program inspection. 

## insulin pump

A software-controlled medical device that can deliver controlled doses of insulin to people suffering from diabetes. Used as a case study in this book. 

## integrated application system

An application system that is created by integrating two or more configurable application systems or legacy systems. 

## interface

A specification of the attributes and operations associated with a software component. The interface is used as the means of accessing the component’s functionality. 

## ISO 9000/9001

A set of standards for quality management processes that is defined by the International Standards Organization (ISO). ISO 9001 is the ISO standard that is most applicable to software development. These may be used to certify the quality management processes in an organization. 

## iterative development

An approach to software development where the processes of specification, design, programming and testing are interleaved. 

## J2EE

Java 2 Platform Enterprise Edition. A complex middleware system that supports the development of component-based web applications in Java. It includes a component model for Java components, APIs, services, etc. 

## Java

A widely used object-oriented programming language that was designed by Sun (now Oracle) with the aim of platform independence. 

## language processing system

A system that translates one language into another. For example, a compiler is a language-processing system that translates program source code to object code. 

## legacy system

A socio-technical system that is useful or essential to an organization but which has been developed using obsolete technology or methods. Because legacy systems often perform critical business functions, they have to be maintained. 

## Lehman’s Laws

A set of hypotheses about the factors that influence the evolution of complex software systems. 

## maintenance

The process of making changes to a system after it has been put into operation. mean time to failure (MTTF) 

The average time between observed system failures. Used in reliability specification. Mentcare system 

Mental Health Care Patient Management System. This is a system used to record information about consultations and treatments prescribed for people suffering from mental health problems. Used as a case study in this book. 

## middleware

The infrastructure software in a distributed system. It helps manage interactions between the distributed entities in the system and the system databases. Examples of middleware are an object request broker and a transaction management system. 

## misuse case

A description of a possible attack on a system that is associated with a system use case. model-driven architecture (MDA) 

An approach to software development based on the construction of a set of system models, which can be automatically or semi-automatically processed to generate an executable system. 

## model checking

A method of static verification where a state model of a system is exhaustively analyzed in an attempt to discover unreachable states. 

## model-driven development (MDD)

An approach to software engineering centered around system models that are expressed in the UML, rather than programming language code. This extends MDA to consider activities other than development such as requirements engineering and testing. 

## multi-tenant databases

Databases where information from several different organizations is stored in the same database. Used in the implementation of software as a service. 

## mutual exclusion

A mechanism to ensure that a concurrent process maintains control of memory until updates or accesses have been completed. 

## .NET

A very extensive framework used to develop applications for Microsoft Windows systems. Includes a component model that defines standards for components in Windows systems and associated middleware to support component execution. 

## object class

An object class defines the attributes and operations of objects. Objects are created at run-time by instantiating the class definition. The object class name can be used as a type name in some object-oriented languages. 

## object model

A model of a software system that is structured and organized as a set of object classes and the relationships between these classes. Various different perspectives on the model may exist such as a state perspective and a sequence perspective. 

## object-oriented (OO) development

An approach to software development where the fundamental abstractions in the system are independent objects. The same type of abstraction is used during specification, design and development. 

## object constraint language (OCL)

A language that is part of the UML, used to define predicates that apply to object classes and interactions in a UML model. The use of the OCL to specify components is a fundamental part of model-driven development. 

## Object Management Group (OMG)

A group of companies formed to develop standards for object-oriented development. Examples of standards promoted by the OMG are CORBA, UML and MDA. 

## open source

An approach to software development where the source code for a system is made public and external users are encouraged to participate in the development of the system. 

## operational profile

A set of artificial system inputs that reflect the pattern of inputs that are processed in an operational system. Used in reliability testing. 

## pair programming

A development situation where programmers work in pairs, rather than individually, to develop code. A fundamental part of extreme programming. 

## peer-to-peer system

A distributed system where there is no distinction between clients and servers. A distributed system where there is no distinction between clients and servers. 

Computers in the system can act as both clients and servers. Peer-to-peer applications include file sharing, instant messaging and cooperation support systems. 

## People Capability Maturity Model (P-CMM)

A process maturity model that reflects how effective an organization is at managing the skills, training and experience of the people in that organization. 

## plan-driven process

A software process where all of the process activities are planned before the software is developed. 

## planning game

An approach to project planning based on estimating the time required to implement user stories. Used in some agile methods. 

## predictor metric

A software metric that is used as a basis for making predictions about the characteristics of a software system, such as its reliability or maintainability. 

## probability of failure on demand (POFOD)

A reliability metric that is based on the likelihood of a software system failing when a demand for its services is made. 

## process improvement

Changing a software development process with the aim of making that process more efficient or improving the quality of its outputs. For example, if your aim is to reduce the number of defects in the delivered software, you might improve a process by adding new validation activities. 

## process model

An abstract representation of a process. Process models may be developed from various perspectives and can show the activities involved in a process, the artifacts used in the process, constraints that apply to the process, and the roles of the people enacting the process. 

## process maturity model

A model of the extent to which a process includes good practice and reflective and measurement capabilities that are geared to process improvement. 

## program evolution dynamics

The study of the ways in which an evolving software system changes. It is claimed that Lehman’s Laws govern the dynamics of program evolution. 

## program generator

A program that generates another program from a high-level, abstract specification. The generator embeds knowledge that is reused in each generation activity. 

## program inspection

A review where a group of inspectors examine a program, line by line, with the aim of detecting program errors. A checklist of common programming errors often drives inspections. 

## Python

A programming language with dynamic types, which is particularly well-suited to the development of web-based systems. 

## quality management (QM)

The set of processes concerned with defining how software quality can be achieved and how the organization developing the software knows that the software has met the required level of quality. 

## quality plan

A plan that defines the quality processes and procedures that should be used. This involves selecting and instantiating standards for products and processes and defining the system quality attributes that are most important. 

## rapid application development (RAD)

An approach to software development aimed at rapid delivery of the software. It often involves the use of database programming and development support tools such as screen and report generators. 

## rate of occurrence of failure (ROCOF)

A reliability metric that is based on the number of observed failures of a system in a given time period. 

## Rational Unified Process (RUP)

A generic software process model that presents software development as a fourphase iterative activity, where the phases are inception, elaboration, construction and transition. Inception establishes a business case for the system, elaboration defines the architecture, construction implements the system, and transition deploys the system in the customer’s environment. 

## real-time system

A system that has to recognize and process external events in ’real-time’. The correctness of the system does not just depend on what it does but also on how quickly it does it. Real-time systems are usually organized as a set of concurrent processes. 

## reductionism

An engineering approach that relies on breaking down a problem to sub-problems, solving these sub-problems independently then integrating these solutions to create the solution to the larger problem. 

## reengineering

The modification of a software system to make it easier to understand and change. Reengineering often involves software and data restructuring and organization, program simplification and redocumentation. 

## reengineering, business process

Changing a business process to meet a new organizational objective such as reduced cost and faster execution. 

## refactoring

Modifying a program to improve its structure and readability without changing its functionality. 

## reference architecture

A generic, idealized architecture that includes all the features that systems might incorporate. It is a way of informing designers about the general structure of that class of system rather than a basis for creating a specific system architecture. 

## release

A version of a software system that is made available to system customers. 

## reliability

The ability of a system to deliver services as specified. Reliability can be specified quantitatively as a probability of failure on demand or as the rate of occurrence of failure. 

## reliability growth modeling

The development of a model of how the reliability of a system changes (improves) as it is tested and program defects are removed. 

## requirement, functional

A statement of some function or feature that should be implemented in a system. requirement, non-functional 

A statement of a constraint or expected behavior that applies to a system. This constraint may refer to the emergent properties of the software that is being developed or to the development process. 

## requirements management

The process of managing changes to requirements to ensure that the changes made are properly analyzed and tracked through the system. 

## resilience

A judgement of how well a system can maintain the continuity of its critical services in the presence of disruptive events, such as equipment failure and cyberattacks. 

## REST

REST (Representational State Transfer) is a style of development based around simple client/server interaction which uses the HTTP protocol for communications. REST is based around the idea of an identifiable resource, which has a URI. All interaction with resources is based on HTTP POST, GET, PUT and DELETE. Widely used for implementing low overhead web services (RESTful services). 

## revision control systems

See version control systems. 

## risk

An undesirable outcome that poses a threat to the achievement of some objective. A process risk threatens the schedule or cost of a process; a product risk is a risk that may mean that some of the system requirements may not be achieved. A safety risk is a measure of the probability that a hazard will lead to an accident. 

## risk management

The process of identifying risks, assessing their severity, planning measures to put in place if the risks arise and monitoring the software and the software process for risks. 

## Ruby

A programming language with dynamic types that is particularly well-suited to web application programming. 

## SaaS

See software as a service. 

## safety

The ability of a system to operate without behavior that may injure or kill people or damage the system’s environment. 

## safety case

A body of evidence and structured argument from that evidence that a system is safe and/or secure. Many critical systems must have associated safety cases that are assessed and approved by external regulators before the system is certified for use. 

## SAP

A German company that has developed a well-known and widely-used ERP system. It also refers to the name given to the ERP system itself. 

## scenario

A description of one typical way in which a system is used or a user carries out some activity. 

## scenario testing

An approach to software testing where test cases are derived from a scenario of system use. 

## Scrum

An agile method of development, which is based on sprints – short development, cycles. Scrum may be used as a basis for agile project management alongside other agile methods such as XP. 

## security

The ability of a system to protect itself against accidental or deliberate intrusion. Security includes confidentiality, integrity and availability. 

## SEI

Software Engineering Institute. A software engineering research and technology transfer center, founded with the aim of improving the standard of software engineering in US companies. 

## sequence diagram

A diagram that shows the sequence of interactions required to complete some operation. In the UML, sequence diagrams may be associated with use cases. 

## server

A program that provides a service to other (client) programs. 

## service

See web service. 

## socio-technical system

A system, including hardware and software components, that has defined operational processes followed by human operators and which operates within an organization. It is therefore influenced by organizational policies, procedures and structures. 

## software analytics

Automated analysis of static and dynamic data about software systems to discover relationships between these data. These relationships may provide insights about possible ways to improve the quality of the software. 

## software architecture

A model of the fundamental structure and organization of a software system. software as a service (SaaS) 

Software applications that are accessed remotely through a web browser rather than installed on local computers. Increasingly used to deliver application services to end-users. 

## software development life cycle

Often used as another name for the software process. Originally coined to refer to the waterfall model of the software process. 

## software metric

An attribute of a software system or process that can be expressed numerically and measured. Process metrics are attributes of the process such as the time taken to complete a task; product metrics are attributes of the software itself such as size or complexity. 

## software process

The activities and processes that are involved in developing and evolving a software system. 

## software product line

See application family. 

## spiral model

A model of a development process where the process is represented as a spiral, with each round of the spiral incorporating the different stages in the process. As you move from one round of the spiral to another, you repeat all of the stages of the process. 

## state diagram

A UML diagram type that shows the states of a system and the events that trigger a transition from one state to another. 

## static analysis

Tool-based analysis of a program’s source code to discover errors and anomalies. 

Anomalies, such as successive assignments to a variable with no intermediate use may be indicators of programming errors. 

## structured method

A method of software design that defines the system models that should be developed, the rules and guidelines that should apply to these models and a process to be followed in developing the design. 

## Structured Query Language (SQL)

A standard language used for relational database programming. 

## Subversion

A widely-used, open source version control and system building tool that is available on a range of platforms. 

## Swiss cheese model

A model of system defenses against operator failure or cyberattack that takes vulnerabilities in these defenses into account. 

## system

A system is a purposeful collection of interrelated components, of different kinds, which work together to deliver a set of services to the system owner and users. 

## system building

The process of compiling the components or units that make up a system and linking these with other components to create an executable program. System building is normally automated so that recompilation is minimized. This automation may be built in to the language processing system (as in Java) or may involve software tools to support system building. 

## systems engineering

A process that is concerned with specifying a system, integrating its components and testing that the system meets its requirements. System engineering is concerned with the whole socio-technical system—software, hardware and operational processes—not just the system software. 

## system of systems

A system that is created by integrating two or more existing systems. 

## system testing

The testing of a completed system before it is delivered to customers. 

## test coverage

The effectiveness of system tests in testing the code of an entire system. Some companies have standards for test coverage e.g. the system tests shall ensure that all program statements are executed at least once. 

## test-driven development

An approach to software development where executable tests are written before the program code. The set of tests are run automatically after every change to the program. 

## TOGAF

An architectural framework, supported by the Object Management Group, that is intended to support the development of enterprise architectures for systems of systems. 

## transaction

A unit of interaction with a computer system. Transactions are independent and atomic (they are not broken down into smaller units) and are a fundamental unit of recovery, consistency and concurrency. 

## transaction processing system

A system that ensures that transactions are processed in such a way so that they do not interfere with each other and so that individual transaction failure does not affect other transactions or the system’s data. 

## Unified Modeling Language (UML)

A graphical language used in object-oriented development that includes several types of system model that provide different views of a system. The UML has become a de facto standard for object-oriented modeling. 

## unit testing

The testing of individual program units by the software developer or development team. use case 

A specification of one type of interaction with a system. 

## use-case diagram

A UML diagram type that is used to identify use-cases and graphically depict the users involved. It must be supplemented with additional information to completely describe use-cases. 

## user interface design

The process of designing the way in which system users can access system functionality, and the way that information produced by the system is displayed. 

## user story

A natural language description of a situation that explains how a system or systems might be used and the interactions with the systems that might take place. 

## validation

The process of checking that a system meets the needs and expectations of the customer. verification 

The process of checking that a system meets its specification. 

## version control

The process of managing changes to a software system and its components so that it is possible to know which changes have been implemented in each version of the component/system, and also to recover/recreate previous versions of the component/system. 

## version control (VC) systems

Software tools that have been developed to support the processes of version control. These may be based on either centralized or distributed repositories. 

## waterfall model

A software process model that involves discrete development stages: specification, design, implementation, testing and maintenance. In principle, one stage must be complete before progress to the next stage is possible. In practice, there is significant iteration between stages. 

## web service

An independent software component that can be accessed through the Internet using standard protocols. It is completely self-contained without external dependencies. XML-based standards such as SOAP (Standard Object Access Protocol), for web service information exchange, and WSDL (Web Service Definition Language), for the definition of web service interfaces, have been developed. However, the REST approach may also be used for web service implementation. 

## white-box testing

An approach to program testing where the tests are based on knowledge of the structure of the program and its components. Access to source code is essential for white-box testing. 

## wicked problem

A problem that cannot be completely specified or understood because of the complexity of the interactions between the elements that contribute to the problem. 

## wilderness weather system

A system to collect data about the weather conditions in remote areas. Used as a case study in this book. 

## workflow

A detailed definition of a business process that is intended to accomplish a certain task. The workflow is usually expressed graphically and shows the individual process activities and the information that is produced and consumed by each activity. 

## WSDL

An XML-based notation for defining the interface of web services. 

## XML

Extended Markup Language. XML is a text markup language that supports the interchange of structured data. Each data field is delimited by tags that give information about that field. XML is now very widely used and has become the basis of protocols for web services. 

## XP

See Extreme Programming. 

## Z

A model-based, formal specification language developed at the University of Oxford in England. 

This page intentionally left blank 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/b7ae44704925a5e0a308d752c5993b60fce5fc5650fdff8958efc6f7d5dcadfe.jpg)


# Subject Index

## A

abstraction level (reuse), 213 acceptability, 22, 347–48 acceptance testing, 77, 82, 249, 250–51, 252 accidents (mishaps), 343–44, 347 ACM/IEEE-CS Joint Task Force on Software Engineering Ethics and Professional Practices, 29–30 acquisition (procurement), 473, 553–54, 566–70 activities (software engineering activities), 20, 23, 44, 47–48, 54–61, 142, 298, 643–44. See also development; evolution; specification; validation activity charts (planning), 678–80 activity diagrams (UML), 33–34, 47, 50, 56, 141, 143–44, 163 actuators, 218, 502, 613–14, 615 Ada programming language, 359 adaptors, 469, 482–83 additive composition, 481 Adobe Creative Suite, 27 aggregation, 153 agile methods, 45, 66, 72–100 architectural design and, 168, 175 change and, 76, 78, 91, 131–32 change management and, 97, 748, 750 configuration management (CM) for, 732, 742–43, 748, 750 critical systems and, 75, 92, 96 

continuous integration, 742–43 custom systems and, 90, 732 customer involvement and, 76, 77, 91, 748, 750 development team, 85, 90, 92–93 documentation and, 73–75, 86, 89–90, 92–93, 175 evolution and, 90, 261 extreme programming (XP), 73, 77–84 incremental development and, 45, 50, 73–74, 77 large system complexity and, 93–96 manifesto, 75–76, 77–78 model-driven architecture (MDA) and, 162 organizations and, 91, 97 pair programming, 78, 83–84 ‘people, not process’ and, 76, 77, 91 plan-driven approach v., 45, 74–75, 91–93, 98 principles of, 76 process improvement and, 66 project management and, 84–88, 643, 647, 661 project planning, 91–93, 670, 680–83, 696 quality management (QM), 714–16, 727 refactoring, 51, 80–81 risk management and, 647 scaling, 88–97, 98 simplicity of, 76, 78, 91 Scrum approach and, 73, 78, 85–88, 96 test first development, 59, 78, 81–83 user stories for, 681–82 user testing, 251 agile modeling, 50 Agile Scaling Model (ASM), 95 air traffic management (ATC) systems, 554–55, 569 

Airbus 340 flight control system, 321–22, 340 AJAX programming, 28, 445, 512 algorithm error, 351–52 algorithmic cost modeling, 683, 684–86 alpha testing, 249 analysis systems, 25 Android, 219 Apache web server, 219 aperiodic stimuli, 613 Apollo 13 mission resilience, 409, 411, 416 application assessment (legacy systems), 269 application data, 262 application frameworks, 442, 443–46, 460 application layer, 292 application-level protection, 393–394 application programming interfaces (APIs), 39, 595–96 application security, 374–375 application software, 262 application system, 53, 438, 453–60 COTS systems, 453 ERP systems, 454–457 reuse, 438, 442, 453–60 architectural description languages (ADLs), 175 architectural design, 57, 149, 167–195, 570–71, 595 599–606 block diagrams for, 170 Booch’s architecture catalog and, 170 decisions, 171–73, 192 4+1 view model, 173–74 levels of abstraction, 169 maintenance and, 172–73, 178 model-driven architecture (MDA), 159–62 non-functional requirements for, 169, 172–73 object-oriented systems, 201–02 patterns, 175–84, 192 refactoring and, 168 security and, 172, 388, 392–395 structural models for, 149 system development and, 570–71 systems of systems (SoS), 595, 599–606 views, 173–75, 192 architectural frameworks, 600–02 architectural patterns (styles), 172 client-server architecture, 180–82, 501, 503–06, 517 container systems, 603–05 data-feed systems, 602–03 

distributed component systems, 501, 506–09, 517 distributed systems, 175–84, 192, 501–12, 517 embedded software and, 620–26, 634 environmental control, 620, 623–25 layered architecture, 177–79 master-slave architecture, 501–02 model-view-controller (MVC), 176–77 multi-tier client-server architecture, 501, 505–06 observe and react, 620, 621–23 peer-to-peer (p2p) architecture, 501, 509–12, 517 pipe and filter architecture, 182–84 process pipeline, 620, 625–26 real-time software, 620–26, 634 repository architecture, 179–80 security and, 172, 388, 392–95 systems of systems (SoS), 602–606, 607 trading systems, 605–06 two-tier client-server architecture, 501, 503–05 Architecture Development Method (ADM), 601 architectures (software architectures) application, 184–91, 192 architecture in the large, 169 architecture in the small, 169 defined, 192 distributed, 171, 182 fault-tolerant, 318–25 industrial practice v., 170 pipe and filter compiler, 190–91 reference, 191 self-monitoring, 320–22 Ariane 5 explosion, 296, 479, 480 arithmetic error, 351 as low as reasonably practical (ALARP) risks, 347 aspect-oriented software development, 442 Assertion checking, 360 assessment hazards for safety requirements, 345, 346–349 security risk, 381–82 assets, 377, 378, 413, 414–415 assurance safety processes, 353–56 security testing and, 402–04 ATMs (automated teller machines), 186–87, 315–16 attacks, 377, 378–79, 389, 413, 414–15, 494–95 attributes of software, 20, 22, 40 authentication, 413, 414, 416 automated management, 423–24 automated testing, 78, 81–83, 233–34, 242, 252 automatic static analysis, 359–60 

availability security and, 374, 375, 413 system availability, 172, 288, 309–12 availability metric (AVAIL), 313–314 avoidance error discovery and, 300–01 fault, 308 hazard, 342, 351 strategies (risk management), 650 vulnerability, 378 

## B

B method, 49, 300, 301, 357 banking system, Internet, 505 baselines, 734, 735, 736 batch processing systems, 25 behavioral models, 154–59, 163 beta testing, 58, 60, 249–250 bidding (projects), 669, 671–72 bindings, 527–28 blackboard model, 180 block diagrams, 170, 199 Boehm’s spiral process model, 48 Booch’s software architecture catalog, 170 boundaries (system models), 141–42, 163, 199, 556–57 branching, 734, 739 broadcast (listener) models, 202 Brownfield systems, 94, 256 BSD (Berkeley Standard Distribution) license, 220 Bugzilla, 216 build system, 741–42 burglar alarm system, 614, 622, 629–31 business-critical system, 287 business process layer, 292 Business Process Modeling Notation (BPMN), 544–46 business process models, 544–46 businesses activity diagrams (UML) for processes, 143–44 interrelated 4 R’s approach, 426–27 legacy system evolution, 261–68 maintenance costs, 274–76, 279 

modeling workflow, 67–68 open-source software and, 221 policies (rules), 262 process maturity models, 67–68 process reengineering, 276–78 processes, 262 rapid software development and, 73–74 requirements changes, 131 resilience and, 426–27 security and, 380–382 services, 534, 541–47, 548 social change and, 24 software systems, 24, 27, 45, 68, 267–68 system construction by composition, 543–44 system values, 267–68, 280 web-based applications, 27 workflow, 542, 543, 544–46 

## C

C and C<sup>++</sup> programming languages, 197, 327, 330, 359, 360, 401, 444, 619 callbacks, 445 catalog interface design, 537–538 centralized systems, version management of, 735, 737 certification (software dependability), 294, 299, 302, 354, 355–56, 474, 477, 709–10 change, 61–65. See also process change agile methods and, 73–74, 78, 90–91, 97 business and social needs, 24 cost effectiveness of, 133 cultural (social), 24, 97 customers and, 748–49 effects on software engineering, 27–28 extreme programming (XP) and, 78 implementation, 134, 259–60, 280 incremental delivery, 62, 64–65 plan-driven process and, 73 problem analysis and, 133 prototyping, 62–63 rapid software development for, 73–74 requirements management for, 111, 130–34 reuse, 27–28 rework for, 61, 73 

change anticipation, 61 change control board (CCB), 748–49 change management, 97, 731, 745–50, 753 agile methods and, 97, 748, 750 change requests, 747–50 dependability and, 299 development environments and, 217 requirements and, 111, 130–34 change proposals, 90, 258–59 change request form (CRF), 747–48 change tolerance, 61 characteristic error checking, 359–60 check array bounds, 330 checking requirements, 317 checklists, 403, 713–714 checksums, 745 circular buffer, 616–17 class diagrams, 141, 149–51, 163 class identification, 202–04 Cleanroom process, 230, 332 client-server architecture, 180–82, 428, 501, 503–06, 517 client-server systems, 499–501, 517 clouds, 25, 27, 532 COBOL code, 263 COCOMO II modeling, 276, 476, 686–96 application composition model, 688–89 cost drivers, 692 early design model, 689–90 post-architectural level, 692–94 project duration and staffing, 694–96 reuse model, 690–92 code coverage, 243–44, 252 code inspection and review, 83, 715 Code of Ethics and Professional Practice (software engineering), 29–30 codelines, 734, 735, 736, 739 collaborative systems, 588 collective ownership, 78 COM platform, 466 Common Intermediate Language (CIL), 470–71 communication data management layer and, 292 message exchange, 496–97, 526–29, 537 stakeholder, 169 communication latency, 218 compartmentalization, 399 competence, 28 

completeness, 107, 129 complexity, 18, 93–96, 274–75, 278, 584–87, 606 governance, 586–87, 588–90, 606 large systems, 93–96 maintenance prediction and, 274–75 management, 585, 586–87, 587–90, 606 reductionism for systems, 590–93, 606 refactoring, 278 scaling agile methods and, 93–96 system releases, 751–52 systems of systems (SoS), 584–87, 606 technical, 585, 586–87, 590 compliance to software regulation, 294–95 component-based software engineering (CBSE), 442, 464–489 component certification, 474, 477 component management, 474, 476 development for reuse, 473, 474–77 development with reuse, 473, 477–80 middleware and, 465, 472–73 service-oriented software v., 466–67 component level (reuse), 214 components (software), 52–53, 188, 190, 295, 424, 465–73, 487, 526–29 architectural design and, 172 communications, 172, 218, 526–29 composition, 480–86, 487 defined, 465, 467, 487 deployment, 471, 472–73 design and selection of, 57, 424, 452 external, 330–31 implementation, 465, 466, 471–72, 475, 487 incompatibility, 481–83 interfaces, 208–209, 237–239, 465, 468–69 measurement (analysis), 722–23 models, 470–73, 487 open-source, 220–21 platforms for, 466–67 remote procedure calls (RPCs) for, 470, 471 reuse, 52–53, 212, 214, 221, 438–439, 452, 468, 487 services v., 521 service-oriented architectures (SOA), 526–29 testing, 59, 232, 237–239 timeouts, 330–31 timing errors, 238–239 components (system), procurement (acquisition) of, 567–68 

composition of components, 480–86, 487 service systems and, 541–47 computation independent model (CIM), 159–61 computer science, software engineering v., 20, 23 concept reuse, 439 conceptual system design, 553, 563–66, 577, 594 conceptual views, 174, 192 concurrency, 491 confidence levels (verification), 228–29 confidentiality, 28, 374, 413 configurable application systems, 442, 454–457 configuration management (CM), 213, 215–216, 222, 730–55. See also change management activities of, 215–16 agile methods and, 732, 742–43, 748, 750 architectural patterns, 175 change management, 731, 745–50, 753 design implementation and, 213, 215–16, 222 problem tracking, 216 release management, 216, 731, 750–53, 754 system building, 731, 740–45, 753 system integration and, 215–16 terminology for, 734 version management (VM), 215, 216, 731, 735–40, 753 configuration, software product lines, 451–52 ConOps document standard, 563 consistency, 107, 129, 652 constants, naming of, 331 construction phase (RUP), 46 consumer/producer processes (circular buffer), 616–17 container systems, 603–05 context models, 141–44, 163, 199–200 contingency plans, 650–51 continuous integration, 78, 742–43 control application frameworks and, 445 cybersecurity, 413–414 inversion of, 445 safety-critical systems, 341–42 security, 377, 378–79 visibility of information, 325–26 control metrics, 717 controlled systems, 319 cooperative interaction patterns, 175 coordination services, 534, 548 

CORBA (Common Object Request Broker Architecture), 466, 493, 507 cost/dependability curve, 290–91 cost drivers, 692 costs. See also estimation techniques change analysis and, 133 COCOMO II modeling, 686–96 dependability and, 290–91 distributed systems, 495 effort, 669 fault removal, 308–09 formal verification, 357 maintenance/development, 274–76, 279, 280 overhead, 669 project planning, 669 safety engineering and, 357, 362–63 software engineering, 20 software reuse and, 214, 439 system failure, 286 COTS (commercial-off-the-shelf) systems, 453. See also application system reuse critical systems, 287. See also safety-critical systems agile methods and, 75 dependable processes for, 297 documentation for, 92, 96 failure of, 287, 303 formal methods for dependability of, 302 redundancy and, 295 types of, 287, 424 verification and validation costs, 290 cultural change, 97 customer involvement (agile methods), 76, 77, 91, 748, 750 customer testing, 59 customization, 471, 732–33 cybersecurity, 376, 412–416, 432 

## D

damage limitation, 342, 351 data clumping, 279 data collection systems, 25, 202 data flow diagrams (DFD), 154–55 data reengineering, 277 database design, 57 

data-driven modeling, 154–55 data-feed systems, 602–03 data-mining system, 508 deadlines (real-time systems), 627 debugging, 58, 216, 232, 244 decentralized systems, 510–11, 517 Decorator pattern, 212 defect testing, 58, 227–28, 232 debugging v., 58, 232 performance, 248 release testing, 248 deltas (storage management), 740 denial-of-service attacks, 289–90, 389, 423 Department of Defense Architecture Framework (DODAF), 601 dependability (software dependability), 26, 285–305 activities for, 298 assurance, 353–56, 402–04 costs of, 290–91 critical systems, 287, 290, 297, 302 design considerations, 287, 295 formal methods and, 299–302, 303 functionality v., 286 properties, 288–91 redundancy and diversity, 295–97, 303 reliability and, 288–90, 297, 303 safety and, 288, 299 security and, 22, 26, 288, 376–79 sociotechnical systems, 291–95, 303 specification and, 300–02 system, 268, 286–91, 303 dependable programming guidelines, 325–31 deployment component model, 471, 472–73 design for, 399–400 service implementation and, 540–41 system development and, 570 systems of systems (SoS), 595, 597–99 UML diagrams, 149, 218 deployment-time configuration, 451–52 derivation history, 750 design (software design), 44, 56–58, 69, 78, 196–225. See also architectural design; system design activity model (diagram), 56 configuration management, 212, 215–16, 222 for deployment, 399–400 engineering programming and, 23, 44, 58 guidelines, 396–401, 405 

implementation and, 47, 56–58, 69, 196–225 interface, 57, 208–09, 222 life-cycle phase, 47 models, 123–208, 222 object-oriented, 198–209, 222 open-source development, 219–21, 222 patterns, 209–12 for recovery, 400–01 for resilience, 424–32 reuse and, 57, 212, 213–15 service interfaces, 533, 536–40 test-case, 234–37 UML documentation, 197, 198–209 user interface, 62 design-time configuration, 451–52 ‘desk’ testing, 428 development agile techniques, 77–84, 88, 732 customization stages, 732–33 configuration management (CM) phases, 732–33 engineering design and programming, 23, 44 evolution and, 23, 60–61, 256–57, 280 implementation stage, 56–58 maintenance costs, 274–76, 279 maintenance v., 60–61 pair programming, 83–84 plan-driven process, 59–60, 570 professional software, 19–28 refactoring, 51, 62, 80–81 regulators for safety, 353 reuse and, 52–54 reuse for (CBSE process), 473, 474–77 reuse with (CBSE process), 473, 477–80 safety cases, 362–63 safety-critical systems, 352–53 services and, 541–47, 548 sociotechnical systems, 291–295, 303 software dependability and, 290 spiral model for, 256–57 system processes, 554, 570–74 testing, 58–60, 81–83, 230–32 development team, 85, 90, 92–93 development testing, 231–42, 252 development view, 174, 192 digital art, 566 digital learning environment (iLearn), 38–39 application programming interface (API), 39 architecture (diagram), 38–39 

elicitation of requirements, 118–20 layered architecture of, 179 photo sharing story, 118–20 services, 38–39 Virtual Learning Environment (VLE), 38 directed systems, 588 distributed architectures, 171 distributed component systems, 501, 506–09, 517 distributed development (Scrum), 88 distributed systems (software engineering), 490–519 advantages of, 491, 517 architectural design of, 171–72, 182 architectural patterns for, 175–84, 501–12, 517 attack defense, 494–95 client-server architecture, 180–82, 501, 503–06, 517 client-server systems, 499–501, 517 CORBA (Common Object Request Broker Architecture), 493, 507 design issues, 492–96, 517 interaction models, 496–97 middleware, 498–99, 517 openness, 491, 492, 493 quality of service (QoS), 492, 495 scalability, 491, 492, 494, 514, 515–16 software as service (SaS), 512–16, 517 version management of, 735, 737–39 diversity (software diversity) application types, 24–25 dependability and, 295–97, 303 fault-tolerant architecture, 318, 322, 323–25 redundancy and, 318, 398 reliability and, 318, 322, 323–25, 336 risk reduction and, 398 software engineering, 24–27 documentation, 19, 40, 49, 56, 73–75, 92–93, 273 agile methods and, 73–75, 86, 89–90, 92–93, 126 architectural design and, 175 certification and, 294, 299, 302 change implementation, 260 maintenance and, 92, 273 organization of, 127–28 reader requirements, 103–04 safety cases, 361–67 software requirements (SRS), 126–29, 135 standards, 129, 706 system release, 741, 752–53 TDD and, 244 user requirements, 73, 126–27 

domain-specific application systems, 438, 441, 446 duplicate code, 279 dynamic metrics, 720–21 dynamic model, 199, 205, 206, 222 dynamic perspective (RUP), 46 dynamic systems development method (DSDM), 73 

## E

e-commerce systems, 188–89 early design model, 689–90 Eclipse environment, 32, 216, 218, 219 efficiency, 22, 422–23 effort cost, 669 effort distribution, 272 egoless programming, 83 elaboration phase (RUP), 46 elicit stakeholder requirements, 450 elicitation/analysis for requirements, 55, 112–20, 134 embedded software systems, 25, 32, 634. See also real-time systems architectural patterns and, 620–26, 634 design of, 217–18, 613–20 host-target development and, 217 real-time software engineering, 218, 610–37 simulators for, 217 stimulus/response model, 613–14, 634 timing analysis, 626–31 user testing, 251 emergency call log, 422–23 emergency repair process, 260–61 emergent properties, 558, 559–61, 577 encryption, 413 enduring requirements, 132 engineering, see software engineering; systems engineering Enterprise Java Beans (EJB), 446, 466, 470, 507 Enterprise systems, 422, 552. See also ERP systems entertainment systems, 25 environment assessment (legacy systems), 269 environmental adaptation, 271 environmental control pattern, 620, 623–25 environmental specialization (software product lines), 450 

environments. See also IDEs architectural patterns and, 176 business requirements changes, 131 context model for, 142–43 marketing, 229 software interaction and system failure, 293–94 work, 663 equipment layer, 292 equity trading system, 394–95 equivalence partitioning, 235–236 ERP (Enterprise Resource Planning) systems, 21, 184, 438, 442, 454–457 application frameworks, 446 architecture of, 455–456 configurable application reuse, 454–457 customer adaptation of, 438 system procurement and adaptation, 569 error-prone constructs, 308, 328–29 error tolerance, 289 errors algorithmic, 351–52 arithmetic, 351 avoidance and discovery, 300–01 checking, 359–61 correction, 48 failure and fault v., 308 human, 307, 351–52, 418–21 safety engineering and, 359–61 specification, 324–25 static analysis for, 359–61 system, 307–09 timing, 238–39 estimation techniques (project planning), 682–86, 696 algorithmic cost modeling, 683, 684–86 COCOMO II model, 686–96 experience-based techniques, 683–84 software productivity and, 686 ethical/professional responsibility, 28–31, 40 ethnography technique, 116–18 evaluation, prototype phase of, 63 event-driven modeling, 156–58 evolution (software evolution), 69, 255–82 activity model (diagram), 61 agile technique and, 261 business costs and, 274–76, 279 development v., 60, 256–57, 280 engineer activities for, 20, 23, 44 legacy systems, 261–70, 280 

life cycle, 257–58, 266 maintenance, 22, 60–61, 270–79, 280 processes, 258–61 program evolution dynamics, 271 refactoring and, 61, 78, 273, 278–79, 280 requirements changes, 131 servicing v., 257–58 software lifetime and, 256–57 software reengineering, 273, 276–78 spiral model of, 256–57 system evolution v., 575–76 exceptions CBSE for reuse, 476–77 handlers for, 327–28 Executable UML (xUML), 162 execution time (real-time systems), 627 experience-based estimation, 683–84 experience-based testing, 403 explicitly defined process, 297 exposure, 377, 378, 379 external components, 330–31 external requirements, 109 extreme programming (XP), 73, 77–84 acceptance testing and, 77, 82 agile methods and, 73, 77–79 continuous integration and, 78, 96 pair programming, 78, 83–84 release cycle in, 77 story cards, 79–80 test first development, 78, 81–83, 242 user requirements, 73, 99 

## F

façade pattern, 211 failure propagation, 560–61 failures, see also system failure definition v. judgment, 310 error and fault v., 308 hardware, 287 human errors and, 307, 351–52, 418–21 information loss, 286 operational, 287 safe state solutions to, 351–52 server safety v. privacy, 36 

software, 18, 22, 26, 287, 308, 310, 340–41, 351–52 system failure costs, 286 fault (system faults), 307–09 avoidance, 308 costs of removal, 308–09 detection and correction, 308 error and failure v., 308 repair, 271 tolerance, 308 fault-tolerant architectures, 318–25, 491 distributed systems, 491 diversity of software, 323–25 N-version programming, 322–23 protection systems, 319–20 self-monitoring, 320–22 fault tree analysis, 349–51 feasibility studies, 54, 104 Federal Aviation Administration, 92, 290 federated systems, 589 film library, client-server architecture for, 182 firewalls, 413–14 flight control software, 296, 321–22, 340, 341 floating-point numbers, 329 formal (mathematical) models, 139 formal methods (software development), 49, 139, 299–302, 303, 356–58 B method, 49 dependability and, 299–302, 303 error avoidance and discovery from, 300–01 mathematical approach, 300, 301 model-checking, 300, 358–59 safety engineering, 356–59 security testing, 404 system models and, 139, 299–301 verification and, 300, 356–58 formal specifications, 109, 300–02 Fortify tool, 404 4 Rs model, 410–11, 414–15, 432 4+1 view model, 173–74 frameworks, 443–46, 600–02, 708–10 Free Software Foundation, 219 frequency (real-time systems), 627 fuel delivery system, 618–19 functional requirements, 105–07, 134, 312, 317–18, 335, 344 functional specialization (software product lines), 450 functionality, 286 

## G

‘Gang of Four,’ 209–12 General Public License (GPL), 220 generalization of structural models, 152–53, 205 generator-based reuse, 443 Git system, 216, 737, 740 GitHub, 476, 478 ‘glue code,’ 466, 481, 487 GNU build system, 216 GNU General Public License (GPL), 220 Google Apps, 27 Google Code, 478 governance complexity, SoS, 586–87, 588–90, 606 graphical models, 140 graphical notations, 121 groups, see teamwork growth modeling, 334 guideline-based testing, 234 guidelines hiring, 661 dependable programming, 325–31 system security, 401–02, 405 

## H

handlers, exceptions, 327–28 hardware (system), 262 hardware failure, 287, 560–61 hazard-driven approaches, 342, 349–51, 368 hazards, 342, 343, 345–51 analysis of, 345, 349–51 assessment, 345, 346–49 avoidance, 342, 351 damage limitation, 342, 351 detection and removal, 342, 351 fault tree analysis, 349–51 identification of, 345–46 probability, 343 safety-critical system development, 342, 368 severity, 343 heterogeneity, software development and, 24 hierarchical composition, 480 hierarchical groups, 661–62 

high-availability systems, 172, 218 honesty (people management), 653 host-target development, 213, 216–18, 222 HTML5 programming, 28, 445 http and https protocols, 530–31 human error, 307, 351–52, 418–21 human needs hierarchy, 653–54 

## I

IDEs (Interactive Development Environments), 53, 217 ECLIPSE environment and, 218 general-purpose, 218 host-target development and, 216, 217–18, 222 repository architecture for, 180 iLearn, 38–39, 567. See also digital learning environment implementation (system implementation), 28, 47, 56–58, 69, 196–225 components, 465, 466, 471–72, 475, 487 configuration management, 212, 215–16 design and, 56–58, 69, 196–225 interface specification, 208–09 life-cycle phase, 47 host-target development, 213, 216–18 open-source development, 219–21 reuse and, 212, 213–215 service deployment and, 540–41 service-oriented software for, 28 UML documentation, 197, 198–209 unit testing and, 47 in-car information system, 522–24 inception phase (RUP), 46 inclusion (people management), 653, 657 incompatibility, component composition and, 481–83 incremental delivery, 46, 51, 62, 64–65, 76, 91 incremental development, 46, 50–51, 73–74, 77 incremental testing, 59, 242 incremental integration, 242 incremental planning, 78 information loss, 286 information systems, 32, 185–86, 187–89, 522–24 infrastructure security, 374, 375–76 

inheritance, 152, 204, 209, 233, 722. See also generalization input/output mapping, 310–11 inputs, validity checks of, 326–27, 399 inspections, 229–30, 239, 710–714. See also reviews insulin pump control system, 32–34 activity model of, 33, 155 data-flow model (DMD) for, 155 dependability properties for, 288–89 failure in, 316–17 functional reliability requirements, 317 hardware components (diagram), 33 hazards in, 346 natural language specification for, 122 non-functional reliability requirements, 316–17 permanent software failure, 316 risk classification for, 347–49 risk reduction for, 351–52 safety-critical system control, 341 safety requirements for, 346–349, 351–52 safe state, 351 sequence diagrams for, 155 software control of, 341 software failure solutions, 351–52 structured language specification for, 123–24 tabular specification for, 124 transient software failure, 316 issue-tracking systems, 746–47 integrated application systems, 442, 454 integration configuration and, 46, 52–54 continuous, 78, 742–43 system development and, 570 system testing and, 48 systems of systems (SoS), 595, 597–99 integrity, security and, 374, 413 intellectual property rights, 28 interacting workflows, 545–46 interaction models, 144–49, 163, 199–200, 496–97 distributed systems, 496–97 object-oriented design and, 199–200 sequence diagrams, 146–49, 163 use cases, 144–46, 163, 200 interactive applications, 25 interface design, 57, 208–09 interface misunderstanding, 238 interface misuse, 238 

interfaces application programming interfaces (APIs), 595–96 component, 208–09, 222, 237–239, 465, 468–69, 470–71 model specifications, 470–71 service design for, 533, 536–40, 596 specification, 208–09 systems of systems (SoS), 595–97 unified user interface (UI), 596–97 Internet banking system, 505 interviewing techniques, 115–16 intolerable risks, 347 inversion of control, 445 ISO 9001 standards framework, 708–10, 734 iteration planning, 680 iterative development/delivery, 65, 77, 98. See also agile methods Iterator pattern, 212 

## J

Java programming language, 82, 152, 161, 197, 208, 218, 219, 327, 330, 359, 444 embedded systems development and, 619–20 interfaces, 208 program testing, 243 real-time systems development and, 619 Java Virtual Machine, 217 JavaMail library, 214 Jenkins, 743 JSON (Javascript Object Notation), 531 J2EE platform, 161, 466 JUnit, 59, 82, 217, 233, 243 

## L

language processing systems, 186, 189–91, 192 large-scale systems, 556 layered architecture, 177–79, 187–88, 192 layers legacy systems, 262–64 sociotechnical systems, 292–93, 557–58 

legacy systems, 261–70, 280, 540, 576 assessments, 269 business value of, 267–68, 280 component integration, 567 elements of, 262–63 management, 266–70 maintenance of, 263–64, 280 reengineering and, 276, 278 refactoring and, 279 replacement problems, 264–65 system evolution of, 546 wrapping, 278, 442, 540 Lehman’s laws, 271 Lesser General Public License, GNU, 220 licensing, 220–21, 356 life cycles application system reuse problems, 459–60 project planning stages, 668 software evolution, 257–58, 266 software model process, 45, 47–49 lifetimes, system evolution and, 575–76 Linux, 219, 398 logging user actions, 398 logical view, 174, 192 long methods, 279 

## M

maintainability, 22, 104, 169, 173, 198, 230, 266, 274, 275, 289, 494 maintenance (software maintenance), 22, 270 agile methods and, 90, 92 architectural design and, 172–73, 178 costs, 274–76, 279 development v., 60–61 documentation and, 92, 273 legacy systems, 263–64 life-cycle phase, 48 prediction, 274–76 reengineering, 273, 276–78 refactoring, 278–79 software evolution and, 22, 263–64, 270–79 types of, 271, 280 

management (software management), 26, 66–68, 84–88. See also configuration management; process improvement; project management; project planning; quality management; version management agile methods, 84–88 automated, 423–24 CBSE process, 474, 476 coping with change, 63 planning, 132–33 process maturity method and, 66–68 real-time system processes, 632–34 requirements change, 130–34 resilience and, 421–24, 432 management complexity (SoS), 585, 586–87, 587–90, 606 manifesto, agile, 75–76, 77–78 marketing environment, 229 Mars exploration, 358 mathematical specifications, 121. See also formal methods mean time to failures (MTTF), 313, 314 measurement. See also metrics ambiguity in, 724–25 component analysis, 722–23 controller/predictor metrics, 717 quality management (QM) and, 716–26, 727 software analysis, 725–26, 727 software quality, 716–26, 727 mental health care system (Mentcare), 34–36 administrative reporting, 36 aggregation association in, 153 authentication procedures, 416 class diagrams for, 149–151 client-server architecture of, 428 context model of, 141–42 design risk assessment, 390–91 dose checking test case, 80 fail-secure approach, 397 functional requirements in, 106–07 generalization hierarchy and, 153 goals of, 35 individual care management, 35 key features of, 35–36 layered architecture pattern in, 179, 188 non-functional requirements in, 109–10 organization (diagram) of, 34 passwords, 400–101, 416 

patient monitoring, 35 privacy and, 36 process model of involuntary detention, 143 release testing, 246, 247 requirements-based testing and, 246 resilience of, 289, 428–30 safety and, 36 safety-critical system control, 342 scenario in, 124–25 scenario testing and, 247 security of, 289, 377, 400–01 sequence diagrams for, 146–49 sociotechnical system for, 562–63 story cards and, 79–80 success criteria for, 562–63 system boundaries, 141–42 task cards and, 79–80 use case modeling and, 145–46 use cases for, 125–26 merging, 734, 739 message exchange, 496–97, 526–29, 537 message passing interfaces, 238 metrics AVAIL, 243–314 control/predictor, 717 dynamic, 720–21 events, 717 non-functional requirements, 110 process measurement, 717–20 probability of failure on demand (POFOD), 313–14, 316 product, 720–22, 727 rate of occurrence of failures (ROCOF), 313–314 reliability, 313–14, 316 resource utilization, 717 software measurement and, 716–26, 727 static, 720–21 time, 717 Microsoft Office 360, 27 microwave oven scenario, 156–58 middleware, 217, 218, 446, 465, 472–73, 498–99 milestones (projects), 673, 674, 677–78, 696 minimization strategies (risk management), 650–51 mission-critical system, 287 MODAF, 600, 601 model checking, 300, 358–59, 368 model-driven architecture (MDA), 159–62 model-driven engineering (MDE), 158–59, 442 

modeling systems, 25, 138–66 models, 45–54, 138–66. See also spiral models; UML (Unified modeling Language) activity diagrams (UML) for, 33–34, 141, 143–44, 163 activity stages, 47–48, 142 agile approach and, 50, 162 algorithmic cost modeling, 683, 684–86 application architecture, 185 behavioral, 154–59, 163 class diagrams for, 149–50 COCOMO II, 276, 476, 686–96 component, 470–73, 487 context, 141–44, 163, 199–200 data-driven, 154–55 dynamic, 199, 205, 206, 222 event-driven, 156–57 formal (mathematical), 139, 300 generalization, 152–53, 205 incremental development, 46, 49–51 integration and configuration, 46, 52–54 interaction, 144–49, 163, 199–200, 496–97 ISO 9000 standards framework, 708–10, 734 object-oriented design, 199–200, 204–08 open-source licensing, 220–21 processes, 45–54, 68 project estimation, 682–96, 696 quality management (QM) and, 709–10, 719 real-time system design, 617–19 reliability growth, 334 RUP (Rational Unified Process), 46–47 reuse-based development, 52–54 sequence, 144, 146–49, 155, 163, 205, 206–07 spiral, 63, 256–57 state machine, 205, 207–08, 222, 617–18, 634 state-based, 156–158, 163 static, 205, 222 stimulus/response, 613–14, 634 structural, 149–54, 163, 199, 205 subsystem, 205–06 ‘Swiss cheese,’ 420–21 of testing process, 230–31 UML (Unified Modeling Language), 33–34, 139, 140–41, 144–49, 713 use case, 125–26, 141, 144–46, 163, 200–01 model-view-controller (MVC) pattern, 176–77, 179, 444 monitoring projects, 651–52, 673 

motivation (people management), 653–56 multi-tenancy, 514, 515, 516 multi-tier client-server architecture, 501, 505–06 MySQL, 219, 445 

## N

N-version programming, 322–23 namespaces, 528–29 natural language requirements, 121–22 nested technical and sociotechnical systems, 416–17 .NET framework, 161, 443, 446, 466, 470–71, 478, 507 non-deterministic properties, 561–62 non-functional requirements, 105, 107–11, 134, 169, 172–73, 312, 314–18, 547 

## O

object and function reuse, 438 object classes, 149–50, 202–04, 470 object constraint language (OCL), 208, 484–85 object level (reuse), 214 Object Management Group (OMG), 159 object-oriented metrics, 721–22 object-oriented systems architectural design and, 201–02 class diagrams for, 149–50 class identification, 202–04 design, 198–209, 222 frameworks in, 444 interface specification, 208–09 system (design) models, 204–08 Unified Modeling Language (UML) and, 140, 198–209 use case model, 200–01 Objectory method, 125 observe and react pattern, 620, 621–23 Observer pattern, 210–11 on-site customer, 78 openness, distributed software, 491, 492, 493 open-source development, 219–21, 222, 738–39 operating system layer, 292 operating systems (real-time), 631–34, 635 operation and maintenance, 48 operation incompatibility, 481 operation incompleteness, 481 operation stage (systems), 554 operational failure, 287 operational processes, 421–24, 432 operational profiles, 334–35 operational security, 374, 376 operator reliability, 287, 560–61 Oracle, 21, 219 organizational design patterns, 175 organizational layers, 292, 557 organizational requirements, 108–09 organizational systems, 589 organizations and security, 380–82 overhead costs, 669 overspecification of reliability, 315 

## P

packing robot control system, 168 pair programming, 78, 83–84, 715 parameter definition, 452 parameter incompatibility, 481 parameter interfaces, 237 partition testing, 234–36 partner company software systems, 49 password checker, 392 passwords, 400–01, 413, 414, 416 path testing, 237 patient records system (PRS), 148–49 patterns, 175–84, 209–12, 442, 444 application frameworks and, 444 architectural, 175–84 design, 209–12, 442 payment models, 547 peer-to-peer (p2p) architecture, 501, 509–12, 517 penetration testing, 403–04 People Capability Maturity Model (P-CMM), 656 people management, 652–56, 664 performance, 172, 248 periodic stimuli, 613 photo library, 483–85 

physical view, 174, 192 pipe and filter architecture, 182–84, 191 plan-driven process, 45, 47, 50, 73, 570 agile methods v., 45, 74–75, 91–93, 98 changing environment and, 73 incremental development and, 50 model processes, 47, 50 project planning and, 672–75, 696 scheduling and, 675–76 system development and, 570 testing (validation) phases, 59–60 waterfall model, 47–48 planning game, 681–82 planning. See also project planning incremental, 78 requirements management, 132–33 risk, 650–51 Scrum product backlog, 85, 86, 98 test, 231 platform-independent model (PIM), 159–61 platform-level protection, 393–394 platform services, 472 platform specialization (software product lines), 450 platform-specific models (PSM), 160–61 plug-in architecture, 218 pointers, 308, 329 post-architectural level, 692–94 power supply failure, 627–28 practice perspective (RUP), 46 prediction, maintenance and, 274–76 predictor metrics, 717 PRISM model checker, 358 probability of failure on demand (POFOD), 313–14, 316 probability values, hazards, 343 problem tracking, 216 procedural interfaces, 238 process (software processes), 23, 26, 43–71 activities, 40, 54–61 agile approach, 45, 66 analysis, 67, 112–20, 626–31 assurance, 353–56 design and implementation, 56–58 emergency repair, 260–61 engineer activities for, 20, 23, 44, 54–61 evolution, 44, 60–61, 258–61 improvement of, 65–68 life cycles, 45, 47–49 

management, 421–24, 432 maturity approach, 66–68 measurement, 66–67, 717–20 models, 45–54, 68 operational, 421–24, 432 plan-driven, 47–48 professional, 19–28, 45 prototype development, 62–63 quality (process-based), 65–68, 705 quality metrics, 717–20 review phases, 711–13 RUP (Rational Unified Process), 46–47 specification, 44, 54–56 standards, 45, 707, 708 validation, 44, 58–60 process change, 45, 69 agile manifesto and, 75–76 CBSE, 473–480 coping with, 61–65 evolution, 258–61 implementation, 259–60 for safety assurance, 353–56 software processes, 61–65, 67 urgent changes, 260 process improvement, 69 agile approach, 66 business values, 267–68 legacy system management, 266–70 process maturity approach, 66–68 reengineering, 276–78 refactoring, 278–79 software quality and, 65–68 software evolution and, 266–70, 276–79 process management, real-time systems, 632–34 process maturity approach, 66–68 process pipeline pattern, 620, 625–26 process requirements, 317 process specialization (software product lines), 450 process view, 174, 192 procurement (acquisition), 473, 553–54, 566–70, 577 producer/consumer pattern, 202 producer/consumer processes (circular buffer), 616–17 product instance development, 450 quality metrics, 720–22, 727 requirements, 108–09 software types, 20–21, 24–26 standards, 706, 707 

product architects (Scrum), 96 product backlog (Scrum), 85, 86 product owner (Scrum), 85 product risk management, 644–75, 646 professional software development, see development program evolution dynamics, 271 program generators, 442 program inspections, 229–30, 239, 713–14. See also reviews program libraries, 442 program modularization, 277 program structure improvement, 277 programmer/tester pairs, 231–32 programming. See also extreme programming dependable guidelines, 325–31 egoless, 83 engineering design and, 23, 44, 58 real-time systems, 619–20 secure system guidelines, 401–02 techniques/activities, 26, 54–56 project management, 84–88, 641–66 activities, 643–44 agile methods and, 84–88, 643, 647, 661 differences from engineering, 642–43, 664 motivation and, 653–56 relationships with people, 652–56, 664 risk management, 644–52, 664 teamwork, 656–64 project planning, 92–93, 667–99 agile methods and, 670, 680–83, 696 bidding, 669, 671–72 COCOMO II cost modeling, 686–96 development team effectiveness, 92–93 duration and staffing, 694–96 estimation techniques, 682–86, 696 life cycle stages of, 668 milestones, 673, 674, 677–78, 696 plan-driven development and, 672–75, 696 process, 673–75 project costs, 669, 696 scaling agile methods for, 91–93 scheduling and, 675–80, 696 software pricing for, 670–72, 696 supplements, 673 user stories for, 681–82 project risk management, 644–45 Promela, 358 

protection, 383 assets, 380, 384, 390 cybersecurity, 376, 414 fault-tolerant architecture, 319–20 layered architecture design, 393–95 systems, 319–20, 414 prototyping (system prototyping), 62–63, 69, 117, 130 Python, 190, 197, 198, 327, 444 

## Q

quality management (QM), 299, 700–29 agile development and, 714–16, 727 configuration management (CM) and, 733 documentation standards, 706 reviews and inspections, 710–14, 727 software development and, 701–02 software measurement/metrics and, 716–26, 727 software quality and, 703–05, 727 software standards and, 706–10, 727 quality of service (QoS), 492, 495 quantitative reliability specifications, 314–15 

## R

range checks, 326 rapid software development, 73–74 rate of occurrence of failure (ROCOF), 313–14 reactive systems, 612 realism checks, 129 real-time systems, 205, 218, 610–37 architectural patterns for, 620–26, 634 design, 205, 613–20 embedded systems, 218, 610–637 modeling, 617–19, 634 operating systems, 631–34, 635 process management, 632–34 programming, 619–20 responsiveness, 611–12 software engineering for, 610–37 stimulus/response model, 613–14, 634 timing analysis, 626–31, 635 reasonableness checks, 327 

recognition, 410, 411, 414–15, 432 record-level protection, 393–394 recovery database integrity checking and, 430 design for, 400–01 requirements, 317 resilience and, 411, 414–15, 430, 432 reductionism of complex systems, 590–93, 606 redundancy dependability and, 295–97, 303 diversity and, 318, 398 requirements, 317 reengineering (software reengineering), 273, 276–78, 280 refactoring, 51, 62, 78, 80–81, 83–84, 168, 278–79 agile methods, 51, 80–81 architectural design and, 168 extreme programming (XP) methods, 78 maintenance and, 278–79 pair programming, 83–84 software evolution, 273, 278–79, 280 reference architectures, 191 refinement-based development, 300 regression testing, 244 regulation and compliance (software), 294–95, 353 regulators, 294–95, 361, 362, 368 reinstatement, 411, 414–15, 432 release alignment (Scrum), 96 release management, 216, 731, 750–53, 754 release testing, 245–48 reliability, 309 availability and, 309–12 dependability and, 288–90, 297, 303, 336 diversity and, 318, 322, 323–25, 336 emergent properties, 560–61 failure and, 18, 307–12, 560–61 fault-tolerant architectures, 318–25 functional requirements, 312, 317–18, 335 growth modeling, 334 human error, 307 measurement of, 331–35 metrics, 312–13, 332, 335 non-functional requirements, 312, 314–18 operational profiles, 334–35 overspecification of, 315 programming guidelines, 325–31 requirements, 312–18, 335 safety and, 340–41 security and, 379 

sociotechnical systems, 560–61 software, 18, 560–61 specification, 314–18 system error, 307–09 system fault, 307–09 systems, 18, 19, 22, 288–90, 297, 303, 306–38 statistical testing, 332–33, 336 

remote method invocations (RMIs), 497 

remote procedure calls (RPCs), 470, 471, 497 

repairability, 289 

repeatable process, 297, 303 

replicated servers, 318 

repository architectural pattern, 179–80, 190 

repository cloning, 737–38 

representation checks, 327 

requirements, 102, 134 

agile methods and, 55, 131–32 

analysis and definition (life-cycle phase), 47 

availability, 218 

business changes, 131, 135 

classification and organization of, 113 

components, 218 

discovery and understanding, 113, 115–18 

documents (software specification), 103–04, 111, 114, 126–29, 135 

elicitation and analysis of, 55, 112–20, 134 

enduring, 132 

engineering understanding of, 20, 23, 26 

evolution, 131 

functional, 105–07, 134, 317–18 

hazard-based, 345 

identification, 132 

management, 132–134, 135 

non-functional, 105, 107–11, 134, 314–17 

notations for writing, 121 

prioritization and negotiation of, 113 

refinement, 53 

reliability and, 312–18 

reviews, 130 

risk-based, 344, 345 

safety, 344–52 

specification, 55, 69, 102–03, 106–07, 110, 120–29, 135, 314–18, 344, 345 

spiral model for, 572 

software process, 44, 54–56 

storage, 132 

system, 102–03, 120–21 

testing (requirements-based), 245–46 

traceability, 132, 133 

user, 102–03 validation, 55, 129–30, 135 volatile, 132 requirements engineering (RE), 69, 101–37 change management, 111, 130–34 documents for, 103–05 elicitation/analysis process, 112–20, 134 ethnography technique for, 116–18 feasibility studies, 54, 104 interviewing techniques for, 115–16 processes, 111–12, 134 software process activities, 44, 54–56 software documentation (SRS) for, 126–27 spiral model for, 112 system development and, 570 requirements partitioning, 571 research management systems, 448–49 resilience (system resilience), 288, 409, 408–34 activities, 410–11 automated management, 423–24 cybersecurity, 412–16, 432 dependability and, 288, 289 design for, 424–32 efficiency and, 422–23 engineering, 408–34 4 Rs model, 410–11, 414–15, 432 human error and, 418–21 interrelated business approach, 426–27 management, 421–24, 432 operational processes, 421–24, 432 security and, 288, 379 sociotechnical systems, 416–24 survivable systems analysis, 425–26 system failure and, 410–12 testing, 427–428 resistance, 410–11, 414–15, 432 resource management systems, 188–89, 192 resource sharing, 491 respect (people management), 652 restart capabilities, 329–330 restaurant interactions, 496–97 RESTful services, 524, 529–33, 544 reuse (software reuse), 26, 28, 46, 52–54, 169, 209–10, 212, 213–15, 222, 437–63, 474–480 application frameworks, 442, 443–46, 460 application system, 438, 453–60 approaches supporting, 441–43 

reuse (continued) architectural design and, 169 CBSE for, 473, 474–77 CBSE with, 473, 477–80 component selection and design, 57 components, 52–53, 212, 214, 221, 438–439, 452, 468, 487 costs of, 214, 439 design patterns, 209–10, 212, 442, 444 engineering applications of, 26, 28 generator-based, 443 implementation and, 212, 213–15 integration and configuration of, 52–54 integration problems, 459–60 landscape, 340–443 levels of, 213–14 object and function, 438 process model for, 52–53 software development tools, 53 software product lines, 442, 446–52 system features and, 46 reuse-based software engineering, 53–54, 438 reuse model, 690–92 reverse engineering, 277 reverse planning, 680 reviews, 130, 229, 239, 710–14 checklists, 713–14 code, 83, 715 hazard register for, 355 inspections and, 229, 710–14, 727 program inspections, 713–14 quality management (QM), 710–14, 727 requirements validation, 130 review process, 711–13 safety, 354, 355 verification and validation using, 229 rework, 49, 56, 61, 73, 75, 84, 129 risk acceptable, 347–48 accidents (mishaps) and, 343–44, 347 analysis, 362, 648–49 as low as reasonably practical (ALARP), 347 defined, 343 redundancy and diversion for, 398 indicators, 652 intolerable, 347 ranking types of, 649 reduction, 351–52, 398 

security assessment, 381–82, 405 triangle, 347–48 risk management, 644–52, 664 identification of risk, 647–48 planning process, 650–51 processes, 645–47 product risks, 644–45 project risks, 644–45 risk analysis and, 648–49 risk monitoring, 651–52 strategies for, 650–81 risk-based requirements specification, 344, 345 robot control system, 168 role replication (Scrum), 96 Ruby, 190, 444 RUP (Rational Unified Process), 46–47 

## S

safety, 339–72, 379 architectural design and, 172 assurance processes, 353–56 costs and, 357, 362–63 dependability and, 288, 299 engineering processes, 352–61 ethics and, 30–31 formal verification, 356–58 functional requirements, 344 hazard-driven requirements, 345, 368 hazards and, 342, 343, 345–351 model checking, 358–59, 368 regulation and compliance for, 294–95 regulators, 294–95, 361, 362 reliability and, 340–41 requirements, 344–52, 362 risks and, 343, 343–44, 347–48, 351–52 software certification, 355–56 static program analysis, 359–61, 368 terminology, 343 safety cases, 361–67, 368 development of, 362–63 organization of, 361–62 regulators for, 361, 362, 368 software safety arguments, 364–67 structured arguments, 363–364 

safety-critical systems, 287, 340–44, 368 certification of, 294, 302, 355–56 control systems, 341–42 dependability and, 294, 302 development process and, 352–53 error-prone constructs and, 329 hazard-driven techniques, 342 primary safety-critical software, 341 process assurance and, 355–56 regulation and compliance for, 294, 353 risk triangle for, 347–48 secondary safety-critical software, 341–42 system failure and, 340–41 safety reviews, 355 SAP, 21 Sarbanes Oxley accounting regulations, 51 scalability, 491, 492, 494, 514, 515–16 scale, software development and, 24 scaling agile methods, 88–97, 98 scenarios elicitation of requirements from, 118–20 testing, 246–47, 252 use cases, 125–26 scheduling, 675–80, 696 activity charts for, 678–80 project planning and, 675–80, 696 plan-driven projects, 675–76 presentation (visualizing), 676–80 Scrum, 73, 78, 85–88, 96, 98 secure systems, 561 security, 24, 26, 373–407 application, 374–375 architectural design and, 172, 388, 392–95 assurance, 402–04 availability, 374, 375, 379 checklist, 403 confidentiality, 374 controls, 377, 378–79 dependability and, 22, 26, 288, 376–79 design for, 374, 388–402, 405 engineering, 373–407 failure, 397 guidelines, 396–401, 404 infrastructure, 374, 375–76 logging user actions, 398 operational, 374, 376 organizations and, 380–82 policies, 396–97 

programming guidelines, 401–02 

protection, 380, 384, 390, 393–94, 395 

regulation and compliance for, 294–95 

reliability and, 379 

requirements, 382–88 

resilience and, 288, 379 

risk assessment, 381–82, 405 

safety and, 379 

system layers, 374–75 

terminology, 377–378 

testing, 402–04 

threats, 377, 378, 404 

trust and, 22, 24 

usability guideline, 397–98 

validation, 405 

vulnerability and, 377, 378, 391, 401 

self-monitoring architecture, 320–22 

SEMAT (software engineering methods and tools) initiative, 24 

semicentralized P2P architecture, 511, 512 

sensor-based data collection systems, 32 

separation of concerns, 486 

sequence diagrams, 141, 144, 146–49, 155, 163, 205, 206–07, 241 

sequential composition, 480 

server overload, 512–13 

service engineering, 533–41 candidate identification, 533–36 implementation and deployment, 540–41 interface design, 533, 536–40 legacy systems and, 540 

service information exchange (SOAP), 525–26, 531, 544 

service-oriented architectures (SOAs), 513–14, 520–50 

approach, 522, 524 

components, 526–29 

message exchange, 526–29 

service interface, 528 

service protocols, 525 

software as service (SaS) v., 513–14, 522 

standards, 525–26 

web applications, 524–29 

WSDL and, 526, 527–29 

service-oriented software engineering, see service engineering; service-oriented architectures (SOAs); services 

service-oriented systems, 442, 466–67, 526–33 service-to-service communication, see integrated services services, 521 business, 534, 541–47, 548 classification of, 534, 548 communication and, 524–29 components, 521, 526–29 composition (construction) of, 541–47 coordination, 534, 548 incremental delivery and, 64–65 operation and maintenance for, 48 process models for, 544–46 reusable Web components, 52, 526–29 reuse of, 542 software development and, 541–47, 548 testing, 543, 546–47 utility, 534, 548 web-based, 27–28, 521 RESTful approach, 524, 529–33, 544 service information exchange (SOAP), 525–26, 531, 544 workflow, 542, 543, 544–46, 548 servicing, evolution v., 257–58 shared memory interfaces, 238 signatures, 744–45 simple design, 78 simplicity (agile methods), 76, 78, 91 simulation systems, 25 simulators, 217 size checks, 327 SLAM model checker, 358 small releases, 78 social change, business and, 24 social layer, 292 sociotechnical systems, 552, 577 complexity of, 556, 558–59 defensive layers, 419–20 emergent properties 544, 559–61, 577 environment and software interaction, 293–94 failure propagation, 560–61 human error and, 418–21 layers of, 292–93, 557 management, 421–24, 432 nested technical systems, 416–17 non-deterministic properties, 561–62 operational processes, 421–24, 432 organizational elements, 557–58 

regulation and compliance, 294–95 resilience and, 416–24 success criteria, 562–63 systems engineering for, 556–59 software, 19, 20, 228 attributes, 20, 22 customized (bespoke), 21 efficiency, 22 engineering ethics, 28–3 failures, 18 generic products, 20–21 issues affecting, 24 lifetime, 256–57 product types, 20–21, 24–26 professional development, 19–28 regulation and compliance of, 294–95 system boundaries and characteristics, 26 software architecture catalog, Booch’s, 170 software as service (SaS), 512–16, 517 configuration of, 514–15 multi-tenancy, 514, 515, 516 scalability, 514, 515–16 server overload and, 512–13 service-oriented architectures (SOAs) v., 513–14, 522 ‘software crisis’, 19 Software Development Life Cycle (SDLC) model, 45 software development tools, 53 software diversity, 318, 322, 323–25, 336 software engineering, 19–23, 40, 92 activities for software process, 20, 23, 44 computer science v., 20, 23 diversity, 24–27 engineering discipline, 21–22 ethical responsibility and, 28–31, 40 formal verification, 356–58 fundamental notions in, 26, 40 Internet effect on, 20, 27–28 licensing for, 356 model checking, 358–59, 368 model-driven engineering (MDE), 158–59 product development and, 20–21 reuse-based, 53–54, 438 safety processes, 352–61 static program analysis, 359–61, 368 systems engineering v., 20, 23, 40, 554 web-based systems, 27–28 Software Engineering Institute (SEI), 67 

software measurement/metrics, 716–26, 72 software platform, 57 software pricing, 670–72, 696 software product lines, 442, 446–52 software quality attributes, 704 software requirements specification (SRS), 126–29 software safety arguments, 364–67 source code translation, 277 SourceForge, 476, 478 space shuttle (U.S.) system, 319 specialization, software product lines, 450 specifications (software specifications), 20, 54–56, 208–09, 300–02 availability, 313 engineering definition and constraints, 23 functional requirements, 106–07 graphical notations, 121 dependability and, 300–02 design interface, 208–09 errors, 324–25 formal techniques, 300–02 hazard-driven safety requirements, 345 management of, 26 natural language requirements, 121–22 non-functional requirements, 110 problem analysis and, 133 reliability metrics, 313–14 risk-based requirements, 344, 345 safety requirements and, 344–45 software process, 44, 54–56 SRS document, 126–29 structured natural language requirements, 121, 122–24 system failure and, 310 system requirements, 102–03, 120–29, 135 use cases, 125–26 user requirements, 102–03, 120, 135 speculative generosity, 279 SPIN model checker, 358 spiral models, 48, 112, 256–57, 572 sprint (Scrum), 85, 86–87 SQL (Structured Query Language), 218, 399, 401, 445, 505 stable domain abstractions, 475 staff allocation charts, 678, 680 stakeholders, 103–04, 107, 112–16 stand-alone applications, 25 

standards 

documentation, 706 

ISO 9000 standards framework, 708–10, 734 

process, 45, 707, 708, 734 

product, 706, 707 

quality management (QM) and, 706–10, 727 

software, 706–10, 727 

service-oriented architectures (SOAs), 524, 525–26 

value of, 707–08 

web service, 525–26 

state diagrams (UML), 141, 163, 205, 207–08 

state machine models, 205, 207–08, 222, 617–18 

state-based modeling, 156–58 

static analyzers, 217 

static metrics, 720–21 

static models, 143, 205, 222 

static perspective (RUP), 46 

static program analysis, 359–61, 368 

statistical testing, 332–33, 336 

stimulus/response (embedded systems) model, 613–14, 634 

storage management, 132, 740 

stories, elicitation of requirements from, 118–20 

story cards, 79–80, 99. See also user stories 

stress testing, 248 

structural models, 149–54, 163, 199, 205 

structured arguments, 363–64 

structured natural language requirements, 121, 122–24 

subsystem engineering, 571, 573 

subsystem faults, 573 

subsystem model, 205–06 

Subversion system, 216, 735 

support environment, 32 

support services, 472 

support software, 262 

survivable systems analysis, 425–26 

sustainable pace, 78 

‘Swiss cheese’ model, 420–21 

switch (case) statements, 279 

system availability, see availability 

system boundaries, 141–42, 163, 199, 556–57 

system building, 731, 740–45, 753 

system construction by composition, 543–44 

system design actuator control processes, 613–14, 615 embedded systems, 217–18, 613–20 

system design (continued) host-target development, 213, 216–18, 222 modeling, 617–19 producer/consumer processes, 616–17 programming, 619–20 real-time systems, 205, 613–20 risk assessment, 389–92 security systems, 388–402, 405 stimulus response model, 613–14 system error, 307–09 system failure, 307 acceptance of, 410 availability and, 309–12 costs of, 286 critical systems, 287, 290, 297, 302, 340–41 dependability and, 22, 268, 286–91, 303 error and fault v., 308 hardware failure and, 287 human errors and, 287, 351–52 nondeterminism and, 560–61 reliability and, 307–12, 560–61 reparability and, 289 resilience and, 410–12, 420–21 safety-critical systems, 340–41 security and, 22, 268, 397 sociotechnical, 560–61 software failures and, 287, 340–41 specifications and, 310 ‘Swiss cheese’ model of, 420–21 types of, 287 system fault, 307–09 system infrastructure frameworks, 446 system integration, 215–16 system level (reuse), 214 system modeling, see models system of system coalitions, 589 system output, 268 system requirements, 52, 102–03 system reuse, 438 system selection, 594–95 system testing, 48, 59, 231–32, 240–42 system versions, 323–325 system vision document, 565–66 systems (software systems). See also distributed systems; embedded software systems; systems of systems (SoS) activity models (diagram), 60, 61 agile methods for, 93–96 

analysis for architectural design, 169 case study types, 31–32 complexity of, 18, 93–96, 274–75, 278, 552–53, 558–59 cost effectiveness of, 22–23 dependability, 268, 286–91, 303 engineering fundamentals for, 26, 40 large-scale, 93–94, 556 modeling, 25, 138–166 sociotechnical, 291–95, 303, 556–63 software design and, 47 specification requirements, 120–29 state representation, 155 systems of systems (SoS) v., 581–82 types of, 18, 20–21, 24–26, 32, 40, 552 systems engineering, 20, 23, 40, 551–79 conceptual design, 553, 563–66, 577 development processes, 570–74, 577 enterprise systems, 552 lifetimes and, 575–76 range of disciplines, 554–55 sociotechnical systems, 552, 556–63, 577 software engineering v., 20, 23, 40, 554 spiral model for requirements, 572 stages of, 553–54 system evolution, 575–76 system procurement (acquisition), 453–54, 566–70, 577 technical computer-based systems, 552 systems of systems (SoS), 25, 256, 442, 556, 580–609 architectural design, 595, 599–606, 607 classification of systems, 587–90, 606 container systems, 603–05 data-feed systems, 602–03 deployment and integration of, 595, 597–99 engineering, 593–99 governance complexity, 586–87, 588–90, 606 interface development, 595–97 large-scale systems, 556 management complexity, 585, 586–87, 587–90, 606 reductionism, 590–93, 606 software systems, 582 system complexity, 584–87, 606 system v., 581–82 technical complexity, 585, 586–87, 590 trading systems, 605–106 

## T

tabular specification, 124 task cards, 79–80, 82. See also user stories teamwork, 656–64 development team, 85, 90, 92–93 group cohesion, 658 group communication, 662–64 group member selection, 659–60 group organization, 660–62 hierarchical groups, 661–62 hiring people, 661 physical work environment and, 663 technical complexity, SoS, 585, 586–87, 590 technical computer-based systems, 552 test cases, 130, 234–37, 252 test-driven development (TDD), 242–45 test-first development, 59, 78, 81–83, 252 test planning, 231 testing (software testing), 58–60, 226–54, 402–04, 427–28 acceptance, 77, 82, 249, 250–51, 252 agile methods for, 59, 78, 81–83, 251 alpha, 249 assurance and, 402–04 automated, 78, 81–83, 233–34, 242, 252 beta, 58, 60, 249–250 choosing test cases, 234–37, 252 component testing, 59, 232, 237–39 customer, 58, 59 debugging v., 58, 232, 244 defect, 58, 227–28, 232, 245, 248 development and, 59–60, 81–83, 570 development testing, 231–42, 252 goals of, 227 incremental approach, 59 inspections v., 229–30 model of, 230–31 penetration, 403–04 plan-driven phases, 59–60 process, 58–60 release testing, 245–48 reliability and, 332–33, 336 resilience, 427–428 security, 402–04 services, 543, 546–47 stages in, 59, 231 

statistical, 332–33, 336 system, 59, 232, 240–42 test-driven development (TDD), 242–45 tool-based analysis, 404 unit testing, 47, 232–37 user testing, 249–51 validation, 58–60, 227–29 threats, 377, 378, 404, 413, 414–15 timeouts, 330–31 timestamps, 744 timing analysis, 626–31, 635 timing errors, 238–39 TOGAF, 600, 601 tool-based analysis, 404 tool support, 132, 743, 744, 746 traceability (requirements), 132, 133 trading systems, 605–06 transaction-based applications, 25 transaction processing systems, 185, 186–87, 192 transition phase (RUP), 46–47 triple modular redundancy (TMR), 322 trust, security and, 22, 24 two-tier client-server architecture, 501, 503–05 

## U

UML (Unified Modeling Language), 140 activity diagrams, 33–34, 141, 143–44 architectural design and, 139, 175, 205 behavioral models, 155–57 business processes and, 143–44 class diagrams, 141, 149–50 component interface diagram, 469 deployment diagrams, 149, 218 diagram types, 139, 140–41, 205 event-driven, 156–57 executable (xUML), 162 generalization and, 152 interaction models, 144–49 object oriented metrics and, 721 object-oriented systems and, 140, 198–209 package symbol, 37 sequence diagrams, 141, 146–49, 155, 163, 205, 206–07 state diagrams, 141, 205, 207–08 

UML (continued) subsystem models, 205–06 system modeling using, 139, 140 use cases, 125–26, 141, 144–46, 163, 205 workflow models, 143–44, 544 unified user interface (UI), 596–97 Uniform Resource Locator (URL), 530–32, 539 unit testing, 47, 231, 232–37 Universal Description, Discovery, and Integration (UDDI), 526 Universal Resource Identifiers (URIs), 471, 527 Unix systems, 183, 401 urgent changes, 260 usability error tolerance, 289 patterns, 175 requirements, 109–10 security guideline, 397–98 usage, component models and, 471 use cases, 125–26, 141, 144–46 interaction models, 144–46, 163, 200–01 requirements specification and, 125–26 testing, 240–41 UML diagram models, 141 user access, 392 user actions, logging, 398 user-defined error checking, 360 user expectations, 228–29 user interface design, 62 user requirements, 55, 73–74, 102–03 user stories, 79–80, 82, 86, 247, 681–82 conceptual design and, 565–66 project planning (agile method) with, 681–82 task cards, 79–80 user testing, 249–51 utility services, 534, 548 

## V

V & V (verification and validation), 58, 227–29, 356. See also testing; validation V-model, 60 vacation package workflow, 542, 544–45 validation (software validation), 20, 69, 58–60 engineering activities for, 23, 44 requirements, 55, 129–30, 135 

testing, 58–60, 227–29 verification v., 227–29 validity checks, 129, 326–27, 399 vehicle dispatcher system, 448–49 velocity (Scrum), 85 verifiability, 129 verification (software verification) cost effectiveness of, 357 formal methods and, 300, 356–59 goal of, 228 levels of confidence, 228–29 model checking, 300, 358–59 safety engineering, 356–59 validation v., 227–29 version control (VC) systems, 731, 735, 753 version management (VM), 215, 216, 731, 735–40, 753 vertical software packages, 20 views, architectural, 173–175, 192 Virtual Learning Environment (VLE), 38 virtual systems, 588 visibility of information, 325–26 volatile requirements, 132 VOLERE requirements engineering method, 123–24 vulnerability, 377, 378, 391, 401, 402 

## W

waterfall model, 45, 47–49 weather information database, 531–32 weather stations, see wilderness weather stations web application frameworks (WAFs), 444 web-based systems, 27–28 web services, 27, 52, 521, 524–33. See also services; WSDL browser development, 27, 521 business process model and, 544–46, 548 business, 534, 541–47, 548 classification of, 534, 548 clouds, 27, 532 components for, 526–29 composition (construction) of, 541–47 coordination, 534, 548 defined, 27, 521 http and https protocols, 530–31 interactive transaction-based applications, 25 

interfaces, 28, 528 resource operations, 530 RESTful approach and, 529–33, 544 reusable components as, 52, 526–29, 542 service-oriented architecture (SOA) and, 524–29 SOA approach, 524 software development and, 541–47, 548 standards, 525–26 testing, 543, 546–47 utility, 534, 548 WSDL interface, 528 wicked’ problems, 130–31, 286, 301 wilderness weather stations, 36–38 architectural design of, 201–02 availability and reliability of, 289 ‘collect weather data’ sequence chart for, 241 context model for, 199 data collection (sequence diagram) in, 206 data collection system architecture in, 202 data management and archiving system, 36 environment of, 36–37 high-level architecture of, 201 interface specification, 208–09 object class identification, 202–04 object interface of, 233 objects, 203–04 sequence diagram for, 241 sociotechnical system of, 291–92 

state diagram, 207–08 station maintenance system, 37 system testing, 240–41 use case model for, 200–01 work environments, 663 work flow representation (UML), 143–44 workflow, 83, 452, 542, 543, 544–46, 548 wrapping, legacy system, 278, 442, 540 WS-BPEL, 525, 526, 544, 546 WSDL (Web Service Definition Language), 526, 527–29, 537, 540, 544 message exchange, 527–29, 537 model elements, 527–28 service deployment and, 540 web service interface, 528 

## X

XML, 470, 525, 527–529 language processing, 186, 189, 191, 470, 544 namespaces, 528–29 service descriptions, 528–29 web services and, 525 WS-BPEL workflow models, 544, 546 WSDL message exchange, 527–29 XML-based protocols, 521 

This page intentionally left blank 

![image](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/6788fbb9-1f8f-4069-9c39-2e4b1965f364/c1c4aa6133bd317f29c8472ab9e0f2c577fb0c6109a2d70323c2fbf956434a82.jpg)


# Author Index

## A

Abbott, R., 202, 224 

Abdelshafi, I., 87, 100 

Abrial, J. R., 49, 71, 300, 304, 357, 370 

Abts, C., 459, 460, 462, 594, 608, 684, 688, 691, 694, 699 

Addy, E., 476, 489 

Aiello, B., 731, 754, 755 

Alexander, C., 209, 224 

Alford, M., 552, 579 

Ali Babar, M., 169, 194 

Allen, R., 459, 460, 463 

Ambler, S. W., 89, 95, 98, 99, 140, 162, 165 

Ambrosio, A. M., 341, 372 

Amelot, A., 300, 304 

Anderson, E. A., 300, 305 

Anderson, R. J., 495 

Anderson, R., 376, 402, 405, 406 

Andrea, J., 244, 254 

Andres, C., 98, 680, 699 

Appleton, B., 175, 194, 754 

Arbon, J., 252 

Arisholm, E., 84, 99 

Armour, P., 696 

Arnold, S., 552, 579 

Ash, D., 275, 282 

Atlee, J. M., 135 

Avizienis, A. A., 286, 303, 304, 323, 338 

## B

Badeau, F., 300, 304 Balcer, M. J., 162, 165 Ball, T., 300, 305, 358, 361, 370 Bamford, R., 709, 729, 734, 755 Banker, R. D., 275, 282 Basili, V. R., 73, 100 Bass, B. M., 655, 666 Bass, L., 169, 170, 175, 192, 194 Baumer, D., 446, 462 Baxter, G., 559, 579 Bayersdorfer, M., 221, 224 Beck, K., 71, 77, 80, 98, 99, 100, 203, 224, 242, 254, 279, 282, 680, 699 Beedle, M., 71, 85, 100 Behm, P., 356, 371 Belady, L., 271 Bell, R., 347 Bellouiti, S., 87, 100 Bennett, K. H., 257, 282 Benoit, P., 356, 371 Bentley, R., 125, 137 Berczuk, S. P., 175, 194, 754 Bernstein, A. J., 186, 195 Bernstein, P. A., 498, 519 Berry, G., 612, 637 Bezier, B., 235, 254 Bicarregui, J., 300, 302, 303, 305 Bird, J., 280 

Bird, J., 90, 100 

Bishop, P., 361, 371 

Bjorke, P., 563, 579 

Blair, G., 491, 517, 519 

Bloomfield, R. E., 361, 371 

Bochot, T., 300, 305, 358, 371 

Boehm, B. W., 40, 45, 48, 71, 98, 227–28, 254, 459, 460, 462, 594, 608, 649, 666, 683, 684, 687, 688, 691, 694, 695, 697, 699 

Bollella, G., 619, 637 

Booch, G., 140, 165, 166, 170, 193, 194 

Bosch, J., 169, 173, 180, 194 

Bott, F., 31, 42 

Bounimova, E., 300, 305 

Brambilla, M., 139, 159, 163, 165 

Brant, J., 80, 100, 279, 282 

Brazendale, J., 347 

Brereton, P., 517 

Brilliant, S. S., 324, 338 

Brook, P., 552, 579 

Brooks, E. P., 665 

Brown, A. W., 98, 684, 688, 699 

Brown, L., 376, 405, 407 

Bruno, E. J., 619, 637 

Budgen, D., 517 

Burns, A., 619, 631, 634, 635, 637 

Buschmann, F., 175, 194, 195, 209, 224, 225 

Buse, R. P. L., 726, 729 

## C

Cabot, J., 139, 159, 163, 165, 488 Calinescu, R. C., 300, 305, 583, 592, 609 Carollo, J., 252 Cha, S. S., 349, 371 Chapman, C., 220, 225 Chapman, R., 300, 305, 404, 406 Chaudron, M. R. V., 175, 195 Checkland, P., 559, 579 Chen, L., 169, 194 Cheng, B. H. C., 135 Chidamber, S., 721, 729 Chrissis, M. B., 67, 71, 734, 755 Christerson, M., 125, 137, 144, 165 Chulani, S., 684, 688, 699 

Clark, B. K., 683, 684, 688, 691, 694, 699 Cleaveland, R., 371 Clements, P., 169, 170, 175, 192, 194 Cliff, D., 583, 592, 609 Cloutier, R., 563, 579 Cohn, M., 680, 697, 699 Coleman, D., 275, 282 Collins-Sussman, B., 216, 225, 735, 755 Connaughton, C., 727 Conradi, R., 69 Cook, B., 300, 305 Cooling, J., 627, 637 Coplien, J. O., 175, 194 Coulouris, G., 491, 517, 519 Councill, W. T., 467, 489 Crabtree, A., 117, 137 Cranor, L., 398, 406 Crnkovic, I., 487, 488 Cunningham, W., 84, 100, 203, 224 Curbera, F., 544, 550 Cusamano, M., 231, 254 

## D

Daigneau, R., 548 Dang, Y., 719, 726, 729 Datar, S. M., 275, 282 Davidsen, M. G., 272, 282 Davis, A. M., 102, 137 Deemer, P., 88, 100 Dehbonei, B., 356, 371 Deibler, W. J., 709, 729, 734, 755 Delmas, D., 356, 372 Delseny, H., 356, 357, 372 DeMarco, T., 665 den Haan, J., 159, 165 Devnani-Chulani, S., 688, 691, 694, 699 Dijkstra, E. W., 227, 254 Dipti, 282 Dollimore, J., 491, 517, 519 Douglass, B. P., 299, 305, 617, 620, 637 Duftler, M., 544, 550 Dunteman, G., 655, 666 Duquenoy, P., 31, 42 Dybä, T., 69, 84, 99 

## E

Ebert, C., 611, 635, 637 

Edwards, J., 507, 519 

El-Amam, K., 721, 729 

Ellison, R. J., 425, 432, 434 

Erickson, J., 140, 165 

Erl, T., 526, 534, 548, 550 

Erlikh, L., 256, 282 

## F

Fagan, M. E., 230, 254, 713, 729 

Fairley, R. E., 563, 579 

Faivre, A., 356, 371 

Fayad, M. E., 446, 462 

Fayoumi, A., 602, 609 

Feathers, M., 280 

Fielding, R., 530, 550 

Firesmith, D. G., 383, 406 

Fitzgerald, J., 300, 302, 303, 305, 735, 755 

Fitzpatrick, B., 216, 225 

Fogel, K., 222 

Fowler, M., 80, 100, 279, 282 

Fox, A., 517 

Frank, E., 726, 729 

Freeman, A., 28, 42 

## G

Gabriel, R. P., 581, 583, 607, 609 

Gagne, G., 616, 637 

Galin, D., 727 

Gallis, H., 84, 99 

Galvin, P. B., 616, 637 

Gamma, E., 175, 194, 209, 210, 222, 225, 444, 463 

Garfinkel, S., 398, 406 

Garlan, D., 172, 175, 191, 192, 195, 459, 460, 461, 463 

Gokhale, A., 443, 445, 463 

Gotterbarn, D., 29, 40, 42 

Graydon, P. J., 362, 371 

Gregory, G., 82, 100, 233, 243, 254 

Griss, M., 443, 463, 478, 489 

Gryczan, G., 446, 462 

## H

Hall, A., 300, 305, 404, 406 

Hall, E., 644, 666 

Hall, M. A., 726, 729 

Hamilton, S., 358, 371 

Han, S., 719, 726, 729 

Harel, D., 156, 165, 617, 637 

Harford, T., 726, 729 

Harkey, D., 507, 519 

Harrison, N. B., 175, 194 

Hatton, L., 325, 338 

Heimdahl, M. P. E., 300, 305 

Heineman, G. T., 467, 489 

Helm, R., 175, 194, 209, 210, 222, 225, 444, 463 

Henney, K., 175, 194, 209, 224 

Heslin, R., 663, 666 

Hitchins, D., 581, 608 

Hnich, B., 487 

Hofmeister, C., 174, 195 

Holdener, A. T., 28, 42, 445, 463, 512, 519 

Hollnagel, E., 409, 417–18, 434 

Holtzman, J., 552, 579 

Holzmann, G. J., 336, 358, 371 

Hopkins, R., 94, 100, 256, 282 

Horowitz, E., 683, 684, 688, 699 

Howard, M., 405 

Hudepohl, J. P., 360, 372 

Hull, R., 151, 165 

Humphrey, 67 

Humphrey, W., 702, 713, 729 

Hutchinson, J., 162, 165 

## I

Ince, D., 709, 729 

Jackson, K., 552, 579 Jacobson, I., 24, 41, 42, 125, 137, 140, 144, 165, 166, 443, 463, 478, 489 Jain, P., 175, 195, 209, 225 Jeffrey, R., 727 Jeffries, R., 81, 84, 100, 140, 165, 242, 254 Jenkins, K., 94, 100, 256, 282 Jenney, P., 404, 407 Jhala, R., 300, 305, 358, 371 Joannou, D., 602, 609 Johnson, D. G., 31, 42 Johnson, R., 175, 194, 209, 210, 222, 225, 444, 463 Jones, C., 280, 611, 635, 637 Jones, T. C., 256, 282 Jonsson, P., 125, 137, 144, 165, 443, 463, 478, 489 Jonsson, T., 487 

## K

Kaner, C., 246, 254 Kawalsky, R., 602, 609 Kazman, R., 169, 170, 175, 192, 194 Keen, J., 583, 592, 609 Kelly, T., 583, 592, 609 Kemerer, C. F., 275, 282, 721, 729 Kennedy, D. M., 563, 579 Kerievsky, J., 279, 282 Kessler, R. R., 84, 100 Khalaf, R., 544, 550 Kifer, M., 186, 195 Kilner, S., 90, 100 Kindberg, T., 491, 517, 519 King, R., 151, 165 Kircher, M., 175, 195, 209, 225 Kitchenham, B., 718, 727, 729 Kiziltan, Z., 487 Klein, M., 581, 583, 607, 609 Kleppe, A., 485, 489 Knight, J. C., 324, 338, 362, 371 Knoll, R., 446, 462 Koegel, M., 161, 165 

Konrad, M., 67, 71, 734, 755 Kopetz, H., 635 Korfiatis, P., 563, 579 Koskela, L., 59, 71 Koskinen, J., 275, 282 Kotonya, G., 473, 489 Kozlov, D., 275, 282 Krogstie, J., 272, 282 Krutchen, P., 46, 71, 173, 175, 195 Kuehl, S., 552, 579 Kumar, Y., 280 Kwiatkowska, M. Z., 300, 305, 358, 371, 583, 592, 609 

## L

Lamport, L., 495 Landwehr, C., 286, 303, 304 Lane, A., 392, 407 Lange, C. F. J., 175, 195 Laprie, J. C., 286, 303, 304, 409, 434 Larman, C., 73, 100, 222 Larsen, P.G., 300, 302, 303, 305 Lau, K-K., 466, 470, 487, 489 Laudon, K., 31, 42 LeBlanc, D., 405 Ledinot, E., 357, 371 Lee, E. A., 612, 637 Leffingwell, D., 95, 100 Lehman, M., 271 Leme, F., 82, 100, 233, 243, 254 Leveson, N. G., 324, 338, 368 Leveson, N. G., 349, 371 Levin, V., 300, 305, 358, 361, 370 Lewis, B., 521, 550 Lewis, P. M., 186, 195 Leymann, F., 532, 550 Lichtenberg, J., 300, 305 Lidman, S., 41, 42 Lientz, B. P., 256, 282 Lilienthal, C., 446, 462 Linger, R. C., 230, 254, 332, 338, 425, 432, 434 Lipson, H., 425, 434 Lister, T., 665 

Loeliger, J., 216, 225, 735, 755 Lomow, G., 524, 550 Longstaff, T., 425, 432, 434 Loope, J., 753, 755 Lopes, R., 359, 371 Lou, J-G., 719, 726, 729 Lovelock, C., 521, 550 Lowther, B., 275, 282 Lutz, R. R., 238, 254, 371 Lutz, R. R., 340, 371 Lyu, M. R., 336, 338 

Madeira, H., 341, 372 

Maier, M. W., 582, 583, 588, 589, 599–600, 607, 609 

Marciniak, J. J., 69 

Markkula, J., 275, 282 

Marshall, J. E., 663, 666 

Madachy, R., 683, 684, 688, 699 

Martin, R. C., 244, 254 

Maslow, A. A., 383, 666 

Martin, D., 117, 137, 175, 195 

Majumdar, R., 300, 305, 358, 371 

Massol, V., 82, 100, 233, 243, 254 

McCay, B., 552, 579 

## M

McComb, S. A., 563, 579 

McConnell, S., 713, 729 

McCullough, M., 216, 225, 735, 755 

McDermid, J., 583, 592, 609 

McDougall, P., 510, 519 

McGarvey, C., 300, 305 

McGraw, G., 333, 338, 396, 407 

McMahon, P. E., 41, 22 

Mead, N. R., 425, 434 

Mejia, F., 356, 371 

Mellor, S. J., 159, 162, 165 

Melnik, G., 81, 100, 242, 254 

Menzies, T., 719, 725, 726, 727, 729 

Meunier, R., 175, 194, 209, 225 

Meyer, B., 485, 489 

Meynadier, J-M., 356, 371 

Miers, D., 544, 550 

Mili, A., 476, 489 

Mili, H., 476, 489 Miller, K., 29, 40, 42 Miller, S. P., 300, 305 Mitchell, R. M., 263, 282 Monate, B., 357, 371 Monk, E., 455, 463 Moore, A., 425, 432, 434 Morisio, M., 453, 460, 461, 463 Mostashari, A., 563, 579 Moy, Y., 357, 371 Mulder, M., 87, 100 Musa, J. D., 334, 338 Muskens, J., 175, 195 

## N

Nagappan, N., 360, 372 Nascimento, L., 461 Natarajan, B., 443, 445, 463 Naur, P., 19, 42 Newcomer, E., 524, 550 Ng, P-W., 41, 42 Nii, H. P., 180, 195 Nord, R., 174, 195 Norman, G., 358, 371 Northrop, L., 581, 583, 607, 609 Nuseibeh, B., 169, 194 

## O

O’Hanlon, C., 274, 282 Ockerbloom, J., 459, 460, 463 Oliver, D., 552, 579 Oman, P., 275, 282 Ondrusek, B., 300, 305 Opdahl, A. L., 386, 407 Opdyke, W., 80, 100, 279, 282 Oram, A., 510, 517, 519 Orfali, R., 507, 519 Ould, M., 644, 666 Overgaard, G., 125, 137, 144, 165 Owens, D., 552, 579 

## P

Paige, R., 583, 592, 609 Paries, J., 432, 434 Parker, D., 358, 371 Parnas, D., 296, 302, 305 Patel, S., 162, 166 Patterson, D., 517 Pautasso, C., 532, 550 Perrow, C., 342, 343, 371 Pfleeger, C. P., 376, 377, 407 Pfleeger, S. L., 376, 377, 407 Pilato, C., 216, 225, 735, 755 Pooley, R., 126, 137, 163 Poore, J. H., 230, 254, 332, 338 Pope, A., 466, 489, 493, 519 Prowell, S. J., 230, 254, 332, 338 Pullum, L., 318, 336, 338 

## Q

Quinn, M. J., 40 

## R

Rajamani, S. K., 300, 305, 358, 361, 370 Rajlich, V. T., 257, 282 Randell, B., 19, 42, 286, 303, 304, 307, 338 Ray, A., 368 Rayhan, S., 727 Raymond, E. S., 219, 225 Reason, J., 418, 420–21, 434 Regan, P., 358, 371 Reifer, D., 684, 688, 699 Richardson, L., 531, 550 Riehle, D., 446, 462 Rittel, H., 130, 137, 562, 579, 592, 609 Ritter, G., 637 Roberts, D., 80, 100, 279, 282 Robertson, J., 123, 135, 137 Robertson, S., 123, 135, 137 Rodden, T., 125, 137 Rodriguez, A., 548 

Rogerson, S., 29, 40, 42 Rohnert, H., 175, 194, 195, 209, 225 Rosenberg, F., 544, 550 Rouncefield, M., 162, 165 Royce, W. W., 47, 71, 98, 687, 699 Rubin, K. S., 78, 85, 98, 100, 680, 699 Ruby, S., 531, 550 Rumbaugh, J., 140, 165, 166 Ryan, P., 754 

## S

Sachs, S., 731, 754, 755 Sakkinen, M., 275, 282 Sametinger, J., 470, 472, 489 Sami, M., 69 Sanderson, D., 516, 519 Sarris, S., 445, 463, 512, 519 Sawyer, P., 125, 137 Scacchi, W., 69 Schatz, B., 87, 100 Schmidt, D. C., 175, 194, 195, 209, 224, 225, 443, 445, 446, 462, 463, 581, 583, 607, 609 Schneider, S., 357, 371 Schneier, B., 384, 396, 407 Schoenfield, B., 392, 407 Schuh, P., 754 Schwaber, K., 71, 85, 100 Scott, J. E., 456, 463 Scott, K., 159, 165 Selby, R. W., 231, 254, 683, 699 Shaw, M., 172, 175, 191, 192, 195 Shimeall, T. J., 349, 371 Shou, P. K., 296, 305 Shrum, S., 67, 71, 734, 755 Siau, K., 140, 165 Silberschaltz, A., 616, 637 Sillitto, H., 578, 596, 600, 609 Silva, N., 341, 359, 371, 372 Sindre, G., 386, 407 Sjøberg, D. I. K., 69, 84, 99 Smart, J. F., 743, 755 Snipes, W., 360, 372 Sommerlad, P., 175, 194, 209, 225 Sommerville, I., 117, 135, 137, 175, 195, 461, 559, 579, 583, 592, 607, 609 Soni, D., 174, 195 

Souyris, J., 356, 372 Spafford, E., 399, 401, 407 Spence, I., 41, 42 St. Laurent, A., 220, 225 Stafford, J., 488 Stahl, T., 159, 166 Stal, M., 205, 209, 225 Stallings, W., 376, 405, 407, 616, 637 Stapleton, J., 71, 100 Steece, B., 684, 688, 699 Stevens, P., 126, 137, 163 Stevens, R., 552, 579, 583, 609 Stewart, J., 574, 579 Stoemmer, P., 697 Storey, N., 349, 372 Strunk, E. A., 362, 371 Suchman, L., 117, 137 Swanson, E. B., 256, 282 Swartz, A. J., 294, 305 Szyperski, C., 467, 474, 487, 488, 489 

## T

Tahchiev, P., 82, 100, 233, 243, 254 Tanenbaum, A. S., 491, 519 Tavani, H. T., 31, 42 Thayer, R. H., 552, 579 Thayer, R. H., 563, 579 Tian, Y., 602, 609 Torchiano, M., 453, 460, 461, 463 Torres-Pomales, W., 318, 338 Trammell, C. J., 230, 254, 332, 338 Trimble, J., 299, 305 Tully, C., 552, 579 Turner, M., 517 Turner, R., 45, 71 Twidale, M., 125, 137 

## U

Ulrich, W. M., 276, 282 Ulsund, T., 69 Ustuner, A., 300, 305 

## V

Valeridi, R., 697 van Schouwen, J., 296, 305 Van Steen, M., 491, 519 van Vliet, M., 87, 100 Vandermerwe, S., 521, 550 Veras, P. C., 341, 372 Vicente, D., 359, 371 Viega, J., 396, 405, 407 Vieira, M., 341, 372 Villani, E., 341, 372 Viller, S., 117, 137 Virelizier, P., 300, 305, 358, 371 Vlissides, J., 175, 194, 209, 210, 222, 225, 444, 463 Voas, J., 333, 338 Voelter, M., 159, 166 Vogel, L., 32, 42, 218, 225 Vouk, M. A., 360, 372 

## W

Waeselynck, H., 300, 305, 358, 371 Wagner, B., 455, 463 Wagner, L. G., 300, 305 Wallach, D. S., 512, 519 Wang, Z., 466, 470, 487, 489 Warmer, J., 485, 489 Warren, I., 266, 282 Webber, M., 130, 137, 562, 579, 592, 609 Weils, V., 356, 357, 358, 372 Weinberg, G., 83, 100 Weiner, L., 203, 225 Weinreich, R., 470, 472, 489 Weise, D., 159, 165 Wellings, A., 619, 631, 634, 635, 637 Westland, C., 683, 699 Whalen, M. W., 300, 305 Wheeler, D. A., 396, 407 Wheeler, W., 52, 71, 473, 489 White, J., 52, 71, 473, 489 White, S. A., 544, 550 White, S., 552, 579 Whittaker, J. A., 237, 242, 252, 254 

Whittle, J., 162, 165 Wiels, V., 300, 305, 371 Wilkerson, B., 203, 225 Willey, A., 552, 579 Williams, L., 84, 100, 360, 372 Williams, R., 574, 579 Wimmer, M., 139, 159, 163, 165 Wirfs-Brock, R., 203, 225 Witten, I. H., 726, 729 Woodcock, J., 300, 302, 303, 305 Woods, D., 432, 434 Wreathall, J., 432, 434 Wysocki, R. K., 665 

## X

Xie, T., 719, 726, 729 

## Y

Yacoub, S., 476, 489 Yamaura, T., 252 

## Z

Zelkowitz, M., 637 Zhang, D., 719, 726, 729 Zhang, H., 719, 726, 729 Zhang, Y., 162, 166 Zheng, J., 360, 372 Zimmermann, O., 532, 550 Zimmermann, T., 719, 725, 726, 727, 729 Zullighoven, H., 446, 462 Zweig, D., 275, 282 