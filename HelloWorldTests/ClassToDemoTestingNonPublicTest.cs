using System.Reflection;
using ConsoleApplication1;

namespace HelloWorldTests;


[TestFixture]
public class ClassToDemoTestingNonPublicTest
{
    private ClassToDemoTestingNonPublic _objectUnderTest = new ClassToDemoTestingNonPublic();

    private MethodInfo? GetMethod(string methodName)
    {
        if (string.IsNullOrWhiteSpace(methodName)) Assert.Fail("methodName cannot be null or whitespace");
        
        var method = this._objectUnderTest.GetType().GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
        
        if (method == null) Assert.Fail($" {methodName} method not found");
        
        return method;
    }

    [Test]
    [TestCase("privateInstanceMethod", 3, 3)]
    [TestCase("Mdwaiowad")]
    [TestCase("privateInstanceMethod", 2, 2)]
    [TestCase("privateNotRealMethod", 9, 9)]
    [TestCase("privateInstanceMethod", 3, 3)]
    [TestCase("privateInstanceMethod", 3, 3)]
    public void TestPrivateInstanceMethod(string methodName, int input = 0, int? expectedResult = 0)
    {
        MethodInfo? methodInfo = this.GetMethod(methodName);
        if (expectedResult == null)
        {
            Assert.That(methodInfo, Is.Null);
            return;
        }
        
        
        Assert.That(methodInfo?.Invoke(_objectUnderTest, new object[] {input}), Is.EqualTo(expectedResult));
    }

    [Test]
    [TestCase(3, 9)]
    public void TestInternalInstanceMethod(int input = 0, int expectedResult = 0)
    {
        Assert.That(ClassToDemoTestingNonPublic.TripleThis(input), Is.EqualTo(expectedResult));
    }
}