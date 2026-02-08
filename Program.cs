namespace UniqueElements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input the number of elements to be stored in the array");

            int arraynum = int.Parse(Console.ReadLine());


            int[] array = new int[arraynum];

            //inputting values into the array
            for (int i = 0; i < arraynum; i++)
            {
                Console.WriteLine($"Input the number for element {i + 1}");
                array[i] = int.Parse(Console.ReadLine());
            }
            //finding unique elements
            List<int> uniquenums = [];

            for (int i = 0; i < arraynum; i++)
            {
                int index = array.Count(array[i]);
                if (index <= 1)
                {
                    uniquenums.Add(array[i]);
                }

            }
            Console.WriteLine("Unique elements in the array:");
            foreach (int i in uniquenums)
            {
                Console.Write($"{i} ");
            }


        }
    }
}
