using System;

namespace Lab19_Variant6
{
    public class UravnenieArray
    {
        private Uravnenie[] arr;
        private int size;

        public UravnenieArray()
        {
            size = 5;
            arr = new Uravnenie[size];
            for (int i = 0; i < size; i++)
                arr[i] = new Uravnenie();
        }

        public UravnenieArray(int n)
        {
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
            size = n;
            arr = new Uravnenie[size];
            Console.WriteLine("Введите коэффициенты уравнений:");
            for (int i = 0; i < size; i++)
            {
                Console.Write($"Уравнение {i + 1}, a = ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write($"Уравнение {i + 1}, b = ");
                double b = Convert.ToDouble(Console.ReadLine());
                Console.Write($"Уравнение {i + 1}, c = ");
                double c = Convert.ToDouble(Console.ReadLine());
                arr[i] = new Uravnenie(a, b, c);
            }
        }

        public Uravnenie this[int index]
        {
            get
            {
                if (index >= 0 && index < size)
                    return arr[index];
                else
                {
                    Console.WriteLine("Ошибка: индекс за пределами массива!");
                    return null;
                }
            }
            set
            {
                if (index >= 0 && index < size)
                    arr[index] = value;
            }
        }

        public void PrintArray()
        {
            Console.WriteLine("Элементы массива:");
            for (int i = 0; i < size; i++)
            {
                Console.Write($"[{i}]: ");
                arr[i].Print();
                Console.Write("     Корни: ");
                arr[i].PrintRoots();
            }
        }

        public Uravnenie FindEquationWithMaxAbsRoot()
        {
            Uravnenie best = null;
            double maxAbs = -1;

            for (int i = 0; i < size; i++)
            {
                double[] roots = arr[i].Solve();
                for (int j = 0; j < roots.Length; j++)
                {
                    if (Math.Abs(roots[j]) > maxAbs)
                    {
                        maxAbs = Math.Abs(roots[j]);
                        best = arr[i];
                    }
                }
            }

            return best;
        }
    }
}
