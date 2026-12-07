using System;
using MockTesting;

var service = new GreetingService(new SystemClock());
Console.WriteLine(service.GetGreeting());