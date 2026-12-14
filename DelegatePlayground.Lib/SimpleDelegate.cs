namespace DelegatePlayground.Lib
{
    public class SimpleDelegate
    {

        delegate int Calculate(int x, int y);

        public void RunWithInvoke()
        {
            Calculate add = new Calculate(Add);
            int resultAdd = add.Invoke(10, 5);
            Calculate subtract = new Calculate(Subtract);
            int resultSubtract = subtract.Invoke(10, 5);
            Console.WriteLine($"Add: {resultAdd}");
            Console.WriteLine($"Subtract: {resultSubtract}");

        }

        public void RunWithoutInvoke()
        {
            Calculate add = new Calculate(Add);
            int resultAdd = add(10, 5);
            Calculate subtract = new Calculate(Subtract);
            int resultSubtract = subtract(10, 5);
            Console.WriteLine($"Add: {resultAdd}");
            Console.WriteLine($"Subtract: {resultSubtract}");
        }
        int Add(int x, int y)
        {
            return x + y;
        }

        int Subtract(int x, int y)
        {
            return x - y;
        }


    }
}
