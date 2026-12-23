using System;

namespace Lab19_Variant6
{
    public class UravnenieArray
    {
        private Uravnenie[] arr;
        private int size;

        public int Size
        {
            get { return size; }
        }

        public UravnenieArray()
        {
            size = 5;
            arr = new Uravnenie[size];
            for (int i = 0; i < size; i++)
            {
                arr[i] = new Uravnenie();
            }
        }

        public UravnenieArray(int n)
        {
            if (n < 0) n = 0;
            size = n;
            arr = new Uravnenie[size];
            Random rand = new Random();

            for (int i = 0; i < size; i++)
            {
                double a = rand.Next(-10, 11);
                if (a == 0) a = 1;
                double b = rand.Next(-15, 16);
                double c = rand.Next(-15, 16);
                arr[i] = new Uravnenie(a, b, c);
            }
        }

        public UravnenieArray(int n, bool isManual)
        {
            if (n < 0) n = 0;
            size = n;
            arr = new Uravnenie[size];

            if (!isManual)
            {
                for (int i = 0; i < size; i++)
                    arr[i] = new Uravnenie();
                return;
            }

            Console.WriteLine("Введите коэффициенты для уравнений (ax^2 + bx + c = 0):");
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Уравнение {i + 1}:");
                double a = ReadDouble("  a = ");
                double b = ReadDouble("  b = ");
                double c = ReadDouble("  c = ");
                arr[i] = new Uravnenie(a, b, c);
            }
        }

        private static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) &&
                    double.TryParse(input.Trim().Replace(',', '.'),
                        System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out double value))
                    return value;
                Console.WriteLine("Ошибка ввода! Введите вещественное число.");
            }
        }

        public Uravnenie this[int index]
        {
            get
            {
                if (index >= 0 && index < size)
                    return arr[index];

                Console.WriteLine($"Ошибка: индекс {index} выходит за пределы массива!");
                return null;
            }
            set
            {
                if (index >= 0 && index < size)
                    arr[index] = value;
                else
                    Console.WriteLine($"Ошибка: индекс {index} выходит за пределы массива!");
            }
        }

        public void PrintArray()
        {
            Console.WriteLine("Элементы массива уравнений:");
            for (int i = 0; i < size; i++)
            {
                double[] roots = arr[i].Solve();
                Console.WriteLine($"[{i}]: {arr[i]}  ->  {Uravnenie.FormatRoots(roots)}");
            }
        }

        public Uravnenie FindEquationWithMaxAbsRoot(out double maxAbsRoot, out int foundIndex)
        {
            Uravnenie bestEquation = null;
            maxAbsRoot = -1;
            foundIndex = -1;

            for (int i = 0; i < size; i++)
            {
                if (arr[i] == null || !(bool)arr[i])
                    continue;

                double[] roots = arr[i].Solve();
                double currentMaxAbs = 0;
                for (int j = 0; j < roots.Length; j++)
                {
                    double absRoot = Math.Abs(roots[j]);
                    if (absRoot > currentMaxAbs)
                        currentMaxAbs = absRoot;
                }

                if (bestEquation == null || currentMaxAbs > maxAbsRoot)
                {
                    maxAbsRoot = currentMaxAbs;
                    bestEquation = arr[i];
                    foundIndex = i;
                }
            }

            return bestEquation;
        }
    }
}
