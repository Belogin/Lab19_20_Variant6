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

        public Uravnenie(Uravnenie other) : this(other.a, other.b, other.c) { }

        public void Print()
        {
            Console.WriteLine(this.ToString());
        }

        public override string ToString()
        {
            string bSign = b >= 0 ? "+" : "-";
            string cSign = c >= 0 ? "+" : "-";
            return $"{a:0.##}x^2 {bSign} {Math.Abs(b):0.##}x {cSign} {Math.Abs(c):0.##} = 0";
        }

        public static double[] Solve(Uravnenie eq)
        {
            if (eq == null)
                return Array.Empty<double>();

            const double eps = 1e-12;

            if (Math.Abs(eq.a) < eps)
            {
                if (Math.Abs(eq.b) < eps)
                {
                    return Array.Empty<double>();
                }
                double x = -eq.c / eq.b;
                return new double[] { NormalizeZero(x) };
            }

            double d = eq.b * eq.b - 4 * eq.a * eq.c;

            if (d < -eps)
            {
                return Array.Empty<double>();
            }
            else if (Math.Abs(d) <= eps)
            {
                double x = -eq.b / (2 * eq.a);
                return new double[] { NormalizeZero(x) };
            }
            else
            {
                double sqrtD = Math.Sqrt(d);
                double x1 = (-eq.b + sqrtD) / (2 * eq.a);
                double x2 = (-eq.b - sqrtD) / (2 * eq.a);
                return new double[] { NormalizeZero(x1), NormalizeZero(x2) };
            }
        }

        public double[] Solve()
        {
            return Solve(this);
        }

        private static double NormalizeZero(double value)
        {
            return Math.Abs(value) < 1e-12 ? 0.0 : value;
        }

        public static string FormatRoots(double[] roots)
        {
            if (roots == null || roots.Length == 0)
                return "действительных корней нет";
            if (roots.Length == 1)
                return $"x = {roots[0]:0.###}";
            return $"x1 = {roots[0]:0.###}; x2 = {roots[1]:0.###}";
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
            return roots.Length > 0 ? roots[0] : 0.0;
        }

        public static explicit operator bool(Uravnenie eq)
        {
            return Solve(eq).Length > 0;
        }

        public static bool operator ==(Uravnenie t1, Uravnenie t2)
        {
            if (ReferenceEquals(t1, t2))
                return true;
            if (ReferenceEquals(t1, null) || ReferenceEquals(t2, null))
                return false;

            const double eps = 1e-9;
            return Math.Abs(t1.a - t2.a) < eps
                && Math.Abs(t1.b - t2.b) < eps
                && Math.Abs(t1.c - t2.c) < eps;
        }

        public static bool operator !=(Uravnenie t1, Uravnenie t2)
        {
            return !(t1 == t2);
        }

        public override bool Equals(object obj)
        {
            return obj is Uravnenie other && this == other;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(a, b, c);
        }
    }
}
