using System;

namespace Lab19_Variant6
{
    public class Uravnenie
    {
        private double a;
        private double b;
        private double c;
        private static int objectCount = 0;

        public double A
        {
            get { return a; }
            set { a = value; }
        }

        public double B
        {
            get { return b; }
            set { b = value; }
        }

        public double C
        {
            get { return c; }
            set { c = value; }
        }

        public static int ObjectCount
        {
            get { return objectCount; }
        }

        public Uravnenie() : this(1, 0, 0) { }

        public Uravnenie(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            objectCount++;
        }

        public void Print()
        {
            Console.WriteLine($"{a}x^2 + ({b})x + ({c}) = 0");
        }

        public static double[] Solve(Uravnenie eq)
        {
            if (eq.a == 0)
            {
                if (eq.b == 0)
                    return new double[0];
                return new double[] { -eq.c / eq.b };
            }

            double d = eq.b * eq.b - 4 * eq.a * eq.c;

            if (d < 0)
                return new double[0];

            if (d == 0)
                return new double[] { -eq.b / (2 * eq.a) };

            double x1 = (-eq.b + Math.Sqrt(d)) / (2 * eq.a);
            double x2 = (-eq.b - Math.Sqrt(d)) / (2 * eq.a);
            return new double[] { x1, x2 };
        }

        public double[] Solve()
        {
            return Solve(this);
        }

        public void PrintRoots()
        {
            double[] roots = Solve();
            if (roots.Length == 0)
                Console.WriteLine("Корней нет");
            else if (roots.Length == 1)
                Console.WriteLine($"x = {Math.Round(roots[0], 2)}");
            else
                Console.WriteLine($"x1 = {Math.Round(roots[0], 2)}; x2 = {Math.Round(roots[1], 2)}");
        }

        public static Uravnenie operator ++(Uravnenie eq)
        {
            return new Uravnenie(eq.a + 1, eq.b + 1, eq.c + 1);
        }

        public static Uravnenie operator --(Uravnenie eq)
        {
            return new Uravnenie(eq.a - 1, eq.b - 1, eq.c - 1);
        }

        public static implicit operator double(Uravnenie eq)
        {
            double[] roots = Solve(eq);
            if (roots.Length > 0)
                return roots[0];
            return 0;
        }

        public static explicit operator bool(Uravnenie eq)
        {
            double[] roots = Solve(eq);
            return roots.Length > 0;
        }

        public static bool operator ==(Uravnenie t1, Uravnenie t2)
        {
            if ((object)t1 == null && (object)t2 == null)
                return true;
            if ((object)t1 == null || (object)t2 == null)
                return false;
            return t1.a == t2.a && t1.b == t2.b && t1.c == t2.c;
        }

        public static bool operator !=(Uravnenie t1, Uravnenie t2)
        {
            return !(t1 == t2);
        }

        public override bool Equals(object obj)
        {
            Uravnenie other = obj as Uravnenie;
            if ((object)other == null)
                return false;
            return this == other;
        }

        public override int GetHashCode()
        {
            return a.GetHashCode() ^ b.GetHashCode() ^ c.GetHashCode();
        }
    }
}
