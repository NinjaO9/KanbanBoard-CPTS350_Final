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
    public void TestAddNormalCase()
    {
        Assert.That(Math.Add(1,1), Is.EqualTo(2));
    }
}