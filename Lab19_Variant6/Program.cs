using System;

namespace Lab19_Variant6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("--- Лабораторная работа №19. Вариант 6 (Часть 1) ---\n");

            Uravnenie eq1 = new Uravnenie(1, -5, 6);
            Uravnenie eq2 = new Uravnenie(1, -4, 4);
            Uravnenie eq3 = new Uravnenie(1, 2, 5);

            Console.WriteLine("1. Создание объектов:");
            Console.Write("eq1: "); eq1.Print();
            Console.Write("eq2: "); eq2.Print();
            Console.Write("eq3: "); eq3.Print();
            Console.WriteLine();

            Console.WriteLine("2. Вычисление корней (статический метод):");
            double[] r1 = Uravnenie.Solve(eq1);
            Console.WriteLine($"eq1 -> x1 = {r1[0]}; x2 = {r1[1]}");

            Console.WriteLine("\n3. Вычисление корней (метод объекта):");
            Console.Write("eq2 -> "); eq2.PrintRoots();
            Console.Write("eq3 -> "); eq3.PrintRoots();

            Console.WriteLine($"\n4. Всего создано объектов: {Uravnenie.ObjectCount}");

            Console.WriteLine("\n--- Часть 2. Перегрузка операций ---");

            Uravnenie eqTest = new Uravnenie(1, -3, 2);
            Console.Write("eqTest: "); eqTest.Print();

            eqTest++;
            Console.Write("После ++: "); eqTest.Print();

            eqTest--;
            Console.Write("После --: "); eqTest.Print();

            double root = eqTest;
            bool hasRoots = (bool)eqTest;
            Console.WriteLine($"Неявное double (один из корней): {root}");
            Console.WriteLine($"Явное bool (есть ли корни): {hasRoots}");

            double noRoot = eq3;
            bool noHasRoots = (bool)eq3;
            Console.WriteLine($"eq3 (без корней) -> double: {noRoot}, bool: {noHasRoots}");

            Uravnenie eqCopy = new Uravnenie(1, -5, 6);
            Console.WriteLine($"eq1 == eqCopy: {eq1 == eqCopy}");
            Console.WriteLine($"eq1 != eq2: {eq1 != eq2}");

            Console.WriteLine("\n--- Часть 3. Массив уравнений ---");

            UravnenieArray arr = new UravnenieArray(4);
            arr.PrintArray();

            Uravnenie maxEq = arr.FindEquationWithMaxAbsRoot();
            if (maxEq != null)
            {
                Console.Write("\nУравнение с самым большим по модулю корнем: ");
                maxEq.Print();
                Console.Write("Корни: ");
                maxEq.PrintRoots();
            }
            else
            {
                Console.WriteLine("\nВ массиве нет уравнений с действительными корнями.");
            }

            Console.WriteLine($"\nВсего создано объектов: {Uravnenie.ObjectCount}");
        }
    }
}
