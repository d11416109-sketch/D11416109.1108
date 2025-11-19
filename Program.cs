namespace D11416109
{
    internal class Program
    {
        static void Main(string[] args)
        {


            int i;

            for (i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
                Console.ReadLine();
            }
            Console.WriteLine("結束時出值為" + i);

            for (int i = 100; i >= 90; i--)
            {
                Console.WriteLine(i);
                Console.ReadLine();
            }

            bool continueLoop = true;


            while (continueLoop)
            {
                Console.WriteLine("輸入true繼續迴圈;輸入false中斷迴圈");
                continueLoop = Convert.ToBoolean(Console.ReadLine());
            }


            bool continueLoop = false;

            do
            {
                Console.WriteLine("輸入true繼續迴圈;輸入false中斷迴圈");
                continueLoop = Convert.ToBoolean(Console.ReadLine());
            } while (continueLoop);

        }
    }
}
