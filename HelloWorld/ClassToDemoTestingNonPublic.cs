using System.Threading;

namespace ConsoleApplication1
{
    public class ClassToDemoTestingNonPublic
    {
        private int privateInstanceMethod(int aNumber)
        {
            return aNumber;
        }

        internal static int TripleThis(int aNumber)
        {
            return aNumber * 3;
        }
    }
}