namespace Homework_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();

            // ЗАДАНИЕ 1 (Легкое): Сумма отрицательных элементов
            Console.WriteLine("--- Задание 1 ---");
            int[] array1 = new int[10];
            Console.Write("Массив: ");
            for (int i = 0; i < array1.Length; i++)
            {
                array1[i] = rand.Next(-15, 15);
                Console.Write($"{array1[i]} ");
            }
            Console.WriteLine();

            int sumNegative = 0;
            for (int i = 0; i < array1.Length; i++)
            {
                if (array1[i] < 0)
                {
                    sumNegative += array1[i];
                }
            }
            Console.WriteLine($"Сумма отрицательных элементов = {sumNegative}\n");

            // ЗАДАНИЕ 2 (Среднее): Наименьший четный элемент
            Console.WriteLine("--- Задание 2 ---");
            int[] array2 = new int[8];
            Console.Write("Массив: ");
            for (int i = 0; i < array2.Length; i++)
            {
                array2[i] = rand.Next(1, 20);
                Console.Write($"{array2[i]} ");
            }
            Console.WriteLine();

            int minEven = int.MaxValue;
            bool hasEven = false;

            for (int i = 0; i < array2.Length; i++)
            {
                if (array2[i] % 2 == 0)
                {
                    if (!hasEven || array2[i] < minEven)
                    {
                        minEven = array2[i];
                        hasEven = true;
                    }
                }
            }

            if (hasEven)
            {
                Console.WriteLine($"Наименьший четный элемент = {minEven}\n");
            }
            else
            {
                Console.WriteLine("Четных элементов нет.");
                Console.WriteLine($"Первый элемент массива = {array2[0]}\n");
            }

            // ЗАДАНИЕ 3 (Сложное): Мин/макс элементы и сумма их индексов
            Console.WriteLine("--- Задание 3 ---");
            int[] array3 = new int[7];
            Console.Write("Массив: ");
            for (int i = 0; i < array3.Length; i++)
            {
                array3[i] = rand.Next(-10, 30);
                Console.Write($"{array3[i]} ");
            }
            Console.WriteLine();

            int minVal = array3[0];
            int minIndex = 0;
            int maxVal = array3[0];
            int maxIndex = 0;

            for (int i = 1; i < array3.Length; i++)
            {
                if (array3[i] < minVal)
                {
                    minVal = array3[i];
                    minIndex = i;
                }
                if (array3[i] > maxVal)
                {
                    maxVal = array3[i];
                    maxIndex = i;
                }
            }

            int sumIndexes = minIndex + maxIndex;

            Console.WriteLine($"Минимальный элемент = {minVal}, номер = {minIndex}");
            Console.WriteLine($"Максимальный элемент = {maxVal}, номер = {maxIndex}");
            Console.WriteLine($"Сумма номеров = {sumIndexes}");
        }
    }
}
