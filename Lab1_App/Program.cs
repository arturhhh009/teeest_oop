using Lab1_App;
using System.Text;

class Program
{
    static short[,] GenerateArray(int row, int col, short min,  short max,Random rand)
    {
        short[,] arr = new short[row, col];
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                arr[i, j] = (short)rand.Next(min, max + 1);
            }
        }

        return arr;
    }

    // Для введення чисел Int
    static int ReadInt(string message)
    {
        int result;
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (int.TryParse(input, out result) && result > 0)
            {
                return result;
            }
            Console.WriteLine("Помилка! Будь ласка, введіть коректне ціле число більше 0.");
        }
    }

    // Для введення чисел Short
    static short ReadShort(string message)
    {
        short result;
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (short.TryParse(input, out result))
            {
                return result;
            }
            Console.WriteLine($"Помилка! Введіть число у діапазоні від {short.MinValue} до {short.MaxValue}.");
        }
    }
    static string ArrayToString(short[,] arr)
    {
        StringBuilder sb = new StringBuilder();
        int row = arr.GetLength(0);
        int col = arr.GetLength(1);

        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                sb.AppendFormat("{0,6}", arr[i, j]);
            }
            sb.Append("\n");
        }
        return sb.ToString();
    }

    static void Main()
    {
        Console.OutputEncoding = UTF8Encoding.UTF8;

        int variant = 2;
        short min_short, max_short;
        Random rand = new Random();

        Console.WriteLine($"Варіант: {variant}");
        Console.WriteLine($"C5 =  {variant % 5}, C7 = {variant % 7}, C11 = {variant % 11}\n");

        int row = ReadInt("Кількість рядків у матрицях: ");
        int col = ReadInt("Кількість стовпців у матрицях: ");

        while (true)
        {
            min_short = ReadShort("Мінімальне значення матриць: ");
            max_short = ReadShort("Максимальне значення матриць: ");

            if (max_short >= min_short)
            {
                break;
            }
            Console.WriteLine("Помилка! Максимальне значення не може бути меншим за мінімальне.");
        }

        short[,] A = GenerateArray(row, col, min_short, max_short, rand);
        short[,] B = GenerateArray(row, col, min_short, max_short, rand);
        ClassMatrix C = new ClassMatrix(row, col);
        C.FillMatrix(A, B);

        Console.WriteLine("\nМатриця A:");
        Console.WriteLine(ArrayToString(A));

        Console.WriteLine("\nМатриця B:");
        Console.WriteLine(ArrayToString(B));

        Console.WriteLine("\nМатриця C:");
        Console.WriteLine(ArrayToString(C.GetMatrix));

        Console.WriteLine($"\nСума найбільших елементів кожного стовпця матриці C: {C.GetSumMaxCol()}");
    }
}




