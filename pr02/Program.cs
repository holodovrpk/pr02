namespace pr02
{
    internal class Program
    {

        // =====================================================
        // МЕТОД: Вывод двумерного массива оценок на экран
        // =====================================================
        static void PrintAirs(int[,] air)
        {
            Console.Write("Улица\t");
            for (int i = 0;  i< air.GetLength(1); i++)
                Console.Write($"\t№{i+1}");
            Console.WriteLine();

            // Проходим по строкам (студенты)
            for (int i = 0; i < air.GetLength(0); i++)
            {
                Console.Write($"Район №{i+1}\t");
                // Проходим по столбцам (работы)
                for (int j = 0; j < air.GetLength(1); j++)
                {
                    // Вывод оценки с табуляцией для красивого вида
                    Console.Write($"{air[i, j]}\t");
                }

                // Переход на новую строку после каждого студента
                Console.WriteLine();
            }
        }



        static void GenAir(int[,] air)
        {
            Random random = new Random();

            // Заполняем каждую ячейку массива оценками от 1 до 5
            for (int i = 0; i < air.GetLength(0); i++)
            {
                for (int j = 0; j < air.GetLength(1); j++)
                {
                    air[i, j] = random.Next(0, 101);
                }
            }
        }



        static void Main(string[] args)
        {
            int rows = 5, cols = 7;

            int[,] air = new int[rows, cols];

            GenAir(air);

            Console.WriteLine("Загрязненность воздуха в городе: ");
            PrintAirs(air);


            Console.WriteLine("\nСуммарный уровень загрязнения по районам: ");


            int max_air = air[0, 0];
            int r = 0;
            int s = 0;

            for (int i = 0; i < air.GetLength(0); i++)
            {
                int summa = 0;

                for (int j = 0; j < air.GetLength(1); j++)
                {
                    summa += air[i, j];

                    if (air[i, j] > max_air)
                    {
                        max_air = air[i, j];
                        r = i;
                        s = j;
                    }
                }
                Console.WriteLine($"  Район №{i + 1}: {summa}");
            }

            Console.WriteLine($"Самый грязное место: район - {r + 1}, " +
                $"улица - {s + 1}, " +
                $"загрязненность {max_air}");


           




        }
    }
}
