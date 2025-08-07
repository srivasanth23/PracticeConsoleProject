
namespace PracticeConsoleProject
{
    internal class Loops
    {
        public Loops() { }

        // From n to 1
        public void WhileLoop(int a)
        {
            while (a > 0)
            {
                Console.WriteLine(a);
                a--;
            }

        }

        // From 1 to n
        public void ForLoop(int a)
        {
            for(int i = 0; i < a+1; i++)
            {
                Console.WriteLine(i);
            }
        }
    }
}
