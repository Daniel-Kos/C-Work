using System;

class Program
{
    static double[] Basis(double[] xs, double x)
    {
        int n = xs.Length;
        double[] li = new double[n];
        for (int i = 0; i < n; i++)
        {
            li[i] = 1.0;
            for (int j = 0; j < n; j++)
            {
                if (j != i)
                {
                    li[i] *= (x - xs[j]) / (xs[i] - xs[j]);
                }
            }
        }
        return li;
    }

    static double Lagrange(double[] xs, double[] ys, double x)
    {
        double[] li = Basis(xs, x);
        double p = 0;
        for (int i = 0; i < xs.Length; i++)
        {
            p += ys[i] * li[i];
        }
        return p;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Part 1.1
        double[] xs1 = { 1, 2, 4 };
        double[] ys1 = { 3.5, 4.6, 6.7 };
        
        Console.WriteLine("--- 1.1 Basis at x=3 ---");
        double[] basisAt3 = Basis(xs1, 3);
        double sum = 0;
        foreach (var b in basisAt3) 
        { 
            Console.Write($"{b:F6} "); 
            sum += b; 
        }
        Console.WriteLine($"\nSum: {sum:F6}");
        Console.WriteLine($"P(3) = {Lagrange(xs1, ys1, 3):F4}");

        // Part 1.2
        Console.WriteLine("\n--- 1.2 Check nodes ---");
        for (int i = 0; i < xs1.Length; i++)
        {
            Console.WriteLine($"P({xs1[i]}) - y = {Lagrange(xs1, ys1, xs1[i]) - ys1[i]:E2}");
        }

        // Part 1.3
        double[] xs2 = { 2, 3, 5 };
        double[] ys2 = { 4, 9, 25 };
        Console.WriteLine("\n--- 1.3 Parabola ---");
        Console.WriteLine($"P(2.5) = {Lagrange(xs2, ys2, 2.5):F6}");
        Console.WriteLine($"P(3.8) = {Lagrange(xs2, ys2, 3.8):F6}");
        Console.WriteLine($"P(4.4) = {Lagrange(xs2, ys2, 4.4):F6}");

        // Part 2.1
        Console.WriteLine("\n--- 2.1 4th point ---");
        double[] xs3 = { 1, 2, 4, 6 };
        double[] ys3 = { 3.5, 4.6, 6.7, 9.8 };
        double[] testX = { 1.5, 2.5, 3, 3.5, 5 };
        
        foreach (var x in testX)
        {
            double p3 = Lagrange(xs1, ys1, x);
            double p4 = Lagrange(xs3, ys3, x);
            Console.WriteLine($"x={x}: 3 nodes = {p3:F4}, 4 nodes = {p4:F4}");
        }
        // Comment: At x=5, the shift is large (7.7000 to 8.0400) because x=5 is extrapolation for 3 nodes and interpolation for 4 nodes.

        // Part 2.2 & 2.3
        Console.WriteLine("\n--- 2.2 & 2.3 sin(x) errors ---");
        double[] xsSin3 = { 0, 0.5, 1.0 };
        double[] ysSin3 = { Math.Sin(0), Math.Sin(0.5), Math.Sin(1.0) };
        double[] xsSin4 = { 0, 0.5, 1.0, 1.5 };
        double[] ysSin4 = { Math.Sin(0), Math.Sin(0.5), Math.Sin(1.0), Math.Sin(1.5) };

        Console.WriteLine("x\t|P-sin| 3\t|P-sin| 4");
        for (double x = 0.1; x <= 1.0001; x += 0.1)
        {
            double p3 = Lagrange(xsSin3, ysSin3, x);
            double p4 = Lagrange(xsSin4, ysSin4, x);
            Console.WriteLine($"{x:F1}\t{Math.Abs(p3 - Math.Sin(x)):F5}\t\t{Math.Abs(p4 - Math.Sin(x)):F5}");
        }
        
        // Check x = 1.4
        double p3_14 = Lagrange(xsSin3, ysSin3, 1.4);
        double p4_14 = Lagrange(xsSin4, ysSin4, 1.4);
        Console.WriteLine($"1.4\t{Math.Abs(p3_14 - Math.Sin(1.4)):F5}\t\t{Math.Abs(p4_14 - Math.Sin(1.4)):F5}");
    }
}