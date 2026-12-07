using MockTesting;
using Moq;

namespace MockTestingTests;

public class UnitTest1
{
    [Test]
    public void GetGreeting_Morning_ReturnsGoodMorning()
    {
        var clock = new Mock<IClock>();
        clock.SetupGet(c => c.Now).Returns(new DateTime(2026, 1, 1, 9, 0, 0)); // DateTime(Year, Month, Day, Hour, Minute, Second)

        var service = new GreetingService(clock.Object);

        Assert.That(service.GetGreeting(), Is.EqualTo("Good morning!"));
        clock.VerifyGet(c => c.Now, Times.Once());
    }
    
    // Exercise 1: write these two test cases with moq following the morning example.
    [Test]
    public void GetGreeting_Afternoon_ReturnsGoodAfternoon()
    {
        var clock = new Mock<IClock>();
        clock.SetupGet(c => c.Now).Returns(new DateTime(2026, 1, 1, 16, 0, 0)); // DateTime(Year, Month, Day, Hour, Minute, Second)

        var service = new GreetingService(clock.Object);
        
        Assert.That(service.GetGreeting(), Is.EqualTo("Good afternoon!"));
        clock.VerifyGet(c => c.Now, Times.Once());
    }
    [Test]
    public void GetGreeting_Evening_ReturnsGoodEvening()
    {
        var clock = new Mock<IClock>();
        clock.SetupGet(c => c.Now).Returns(new DateTime(2026, 1, 1, 18, 0, 0)); // DateTime(Year, Month, Day, Hour, Minute, Second)

        var service = new GreetingService(clock.Object);
        
        Assert.That(service.GetGreeting(), Is.EqualTo("Good evening!"));
        clock.VerifyGet(c => c.Now, Times.Once());
    }
    
    //Exercise 2: Write a hand-written stub instead of a moq mock.
    private sealed class FixedClock : IClock
    {
        private readonly DateTime _time;
        
        public FixedClock(DateTime time)
        {
            _time = time;
        }
        
        public DateTime Now => _time;
    }

    [TestCase(11, "Good morning!")]
    [TestCase(12, "Good afternoon!")]
    [TestCase(17, "Good afternoon!")]
    [TestCase(18, "Good evening!")]
    public void GetGreeting_BoundaryHour_ReturnsExpectedGreeting(int hour, string expected)
    {
        var clock = new FixedClock(new DateTime(2026, 1, 1, hour, 0, 0));

        var service = new GreetingService(clock);
        
        Assert.That(service.GetGreeting(), Is.EqualTo(expected));
    }

}