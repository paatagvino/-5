namespace დავალება1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array1 = { 1, 2, 3 };
            int[] array2 = { 4, 5, 6 };
            int[] resultArray = new int[6];

            for (int i = 0; i < 3; i++)
            {

                resultArray[i] = array1[i];

            }

            for (int i = 0; i < 3; i++)

            {
                resultArray[i + 3] = array2[i];

            }
            Console.Write("resultArray = [");
            

            for (int i = 0; i < 6; i++)

            { 
                Console.Write(resultArray[i] );
               
                Console.Write(", ");
            }

            Console.WriteLine("]");


        }

    }
}
