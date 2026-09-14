namespace HelloWorld.Math.Tests;

using NUnit.Framework;
[TestFixture]
public class MathTest
{
    [SetUp]
    public void Setup()
    {
        
    }

    
    [Test]
    public void TestAddZeroCase()
    {
        Assert.That(Math.Add(0,0), Is.EqualTo(0));
    }
    
    [Test]
    public void TestAddNormalCase()
    {
        Assert.That(Math.Add(1,1), Is.EqualTo(2));
    }
    
    [Test]
    public void TestAddMixedCase()
    {
        Assert.That(Math.Add(-5,1), Is.EqualTo(-3));
    }
    
    [Test]
    public void TestAddNegCase()
    {
        Assert.That(Math.Add(-5,-5), Is.EqualTo(-10));
    }
}