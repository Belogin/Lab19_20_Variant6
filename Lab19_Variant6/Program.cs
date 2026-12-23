using System;

namespace Lab19_Variant6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Практическая работа №19. Вариант 6 (Часть 1) ===\n");

            Uravnenie eq1 = new Uravnenie(1, -5, 6);
            Uravnenie eq2 = new Uravnenie(1, -4, 4);
            Uravnenie eq3 = new Uravnenie(1, 2, 5);
            Uravnenie eqDefault = new Uravnenie();

            Console.WriteLine("1. Создание объектов:");
            Console.Write("eq1: "); eq1.Print();
            Console.Write("eq2: "); eq2.Print();
            Console.Write("eq3: "); eq3.Print();
            Console.Write("eqDefault: "); eqDefault.Print();

            Console.WriteLine("\n2. Вычисление корней (статический метод):");
            Console.WriteLine($"eq1 -> {Uravnenie.FormatRoots(Uravnenie.Solve(eq1))}");
            Console.WriteLine($"eq2 -> {Uravnenie.FormatRoots(Uravnenie.Solve(eq2))}");
            Console.WriteLine($"eq3 -> {Uravnenie.FormatRoots(Uravnenie.Solve(eq3))}");

            Console.WriteLine("\n3. Вычисление корней (метод класса):");
            Console.WriteLine($"eq1 -> {Uravnenie.FormatRoots(eq1.Solve())}");
            Console.WriteLine($"eq2 -> {Uravnenie.FormatRoots(eq2.Solve())}");
            Console.WriteLine($"eq3 -> {Uravnenie.FormatRoots(eq3.Solve())}");

            Console.WriteLine($"\n4. Количество созданных объектов Uravnenie: {Uravnenie.ObjectCount}");

            Console.WriteLine("\n=== Часть 2. Перегрузка операций ===\n");

            Uravnenie eqTest = new Uravnenie(1, -3, 2);
            Console.Write("Исходное уравнение eqTest: "); eqTest.Print();

            Uravnenie eqInc = ++eqTest;
            Console.Write("После ++eqTest: "); eqInc.Print();

            Uravnenie eqDec = --eqTest;
            Console.Write("После --eqTest: "); eqDec.Print();

            double rootFromEqTest = eqTest;
            bool hasRootsEqTest = (bool)eqTest;

            double rootFromEq3 = eq3;
            bool hasRootsEq3 = (bool)eq3;

            Console.WriteLine($"\nНеявное приведение eqTest к double (один из корней): {rootFromEqTest:0.###}");
            Console.WriteLine($"Явное приведение eqTest к bool (существуют ли корни): {hasRootsEqTest}");
            Console.WriteLine($"Неявное приведение eq3 (без корней) к double: {rootFromEq3:0.###}");
            Console.WriteLine($"Явное приведение eq3 (без корней) к bool: {hasRootsEq3}");

            Uravnenie eqCopy = new Uravnenie(1, -5, 6);
            Console.WriteLine($"\neq1 == eqCopy (одинаковые коэффициенты): {eq1 == eqCopy}");
            Console.WriteLine($"eq1 != eqCopy: {eq1 != eqCopy}");
            Console.WriteLine($"eq1 == eq2 (разные коэффициенты): {eq1 == eq2}");
            Console.WriteLine($"eq1 != eq2: {eq1 != eq2}");

            Console.WriteLine("\n=== Часть 3. Массив уравнений ===\n");

            Console.WriteLine("1) Массив, созданный конструктором без параметров:");
            UravnenieArray defaultArr = new UravnenieArray();
            defaultArr.PrintArray();

            Console.WriteLine("\n2) Массив, заполненный случайными значениями (5 элементов):");
            UravnenieArray randomArr = new UravnenieArray(5);
            randomArr.PrintArray();

            Console.WriteLine("\n3) Демонстрация индексатора:");
            Console.Write("Элемент randomArr[0]: ");
            randomArr[0].Print();
            Console.WriteLine("Попытка обращения к randomArr[10]:");
            _ = randomArr[10];

            Uravnenie maxRootEq = randomArr.FindEquationWithMaxAbsRoot(out double maxAbsRoot, out int foundIndex);
            if (maxRootEq != null)
            {
                Console.WriteLine($"\nУравнение с самым большим по модулю корнем (индекс {foundIndex}):");
                Console.Write("  "); maxRootEq.Print();
                Console.WriteLine($"  Корни: {Uravnenie.FormatRoots(maxRootEq.Solve())}");
                Console.WriteLine($"  Максимальный корень по абсолютному значению: {maxAbsRoot:0.###}");
            }
            else
            {
                Console.WriteLine("\nВ случайном массиве нет уравнений с действительными корнями.");
            }

            Console.Write("\nХотите создать массив вручную с клавиатуры? (y/n): ");
            string answer = Console.ReadLine();
            if (!string.IsNullOrEmpty(answer) && (answer.Trim().ToLower() == "y" || answer.Trim().ToLower() == "д"))
            {
                Console.Write("Введите размер массива: ");
                if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
                {
                    UravnenieArray manualArr = new UravnenieArray(n, true);
                    manualArr.PrintArray();

                    Uravnenie manualBest = manualArr.FindEquationWithMaxAbsRoot(out double manualMaxAbs, out int manualIdx);
                    if (manualBest != null)
                    {
                        Console.WriteLine($"\nУравнение с самым большим по модулю корнем (индекс {manualIdx}): {manualBest}");
                        Console.WriteLine($"Максимальный корень по модулю: {manualMaxAbs:0.###}");
                    }
                    else
                    {
                        Console.WriteLine("\nСреди введённых уравнений нет уравнений с действительными корнями.");
                    }
                }
            }

            Console.WriteLine($"\nВсего создано объектов Uravnenie за работу программы: {Uravnenie.ObjectCount}");
        }
    }
}
