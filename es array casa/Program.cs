namespace es_array_casa
{
    internal class Program
    {
        static void Main(string[] args)
        {//primo esercizio con array
            int[] num = { 1, 2, 3, 4, 5 };

            for (int i = num.Length - 1; i >= 0; i--)
            {

                Console.WriteLine(num[i]);
            }
            Console.WriteLine("--------------");
            //secondo esercizio con array
            int[] num2 = { 1,2,3,4,5, };

            for (int i = 0; i < num2.Length; i++ )
            {
                if (num2[i] % 2 == 0)
                {
                    Console.WriteLine(num2[i]);
                }
               
            }
            Console.WriteLine("--------------");
            //terzo esercizio con array
            int[] num3 = { 1, 2, 3, 4, 5, };

            for (int i = 0; i < num3.Length; i++)
            {
                if (num3[i] % 2 != 0)
                {
                    Console.WriteLine(num3[i]);
                }

            }
        }
    }
}