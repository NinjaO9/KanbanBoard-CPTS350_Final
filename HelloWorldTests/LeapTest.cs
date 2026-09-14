namespace HelloWorld.Date.Tests;

using NUnit.Framework;

[TestFixture]
public class LeapTest
{
    [SetUp]
    public void Setup()
    {

    }


    [Test]
    public void TestLeapIsDivFour()
    {
        Assert.That(Date.IsLeap(48), Is.EqualTo(true));
    }
    
    [Test]
    public void TestLeapIsNotDivFour()
    {
        Assert.That(actual: Date.IsLeap(49), Is.EqualTo(false));
    }
    
    [Test]
    public void TestLeapCenturyIsDivFour()
    {
        Assert.That(actual: Date.IsLeap(800),Is.EqualTo(false));
    }
    
    [Test]
    public void TestLeapCenturyIsNotDivFour()
    {
        Assert.That(actual: Date.IsLeap(900),Is.EqualTo(true));
    }
}