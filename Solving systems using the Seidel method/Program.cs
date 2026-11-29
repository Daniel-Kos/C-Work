using System;

class Program
{
    static (double[] x, int steps) Jacobi(double[,] A, double[] b, double eps, int maxSteps = 100)
    {
        int n = b.Length;
        double[] x = new double[n];
        for (int k = 1; k <= maxSteps; k++)
        {
            double[] next = new double[n];
            for (int i = 0; i < n; i++)
            {
                double s = 0;
                for (int j = 0; j < n; j++)
                    if (j != i) s += A[i, j] * x[j]; // read strictly old values
                next[i] = (b[i] - s) / A[i, i];
            }
            double d = 0;
            for (int i = 0; i < n; i++)
                d = Math.Max(d, Math.Abs(next[i] - x[i]));
            x = next;
            Console.WriteLine($"{k,2} {x[0],10:F5} {x[1],10:F5} {x[2],10:F5} d = {d:E1}");
            if (d < eps) return (x, k);
        }
        return (x, -1);
    }

    static (double[] x, int steps) Seidel(double[,] A, double[] b, double eps, int maxSteps = 100)
    {
        int n = b.Length;
        double[] x = new double[n];
        for (int k = 1; k <= maxSteps; k++)
        {
            double d = 0;
            for (int i = 0; i < n; i++)
            {
                double old = x[i];
                double s = 0;
                for (int j = 0; j < n; j++)
                    if (j != i) s += A[i, j] * x[j]; // x[j] already fresh when j < i
                x[i] = (b[i] - s) / A[i, i];
                d = Math.Max(d, Math.Abs(x[i] - old));
            }
            Console.WriteLine($"{k,2} {x[0],10:F5} {x[1],10:F5} {x[2],10:F5} d = {d:E1}");
            if (d < eps) return (x, k);
        }
        return (x, -1);
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Working system
        double[,] A = {
            { 10, 1, 2 },
            { 2, 10, 1 },
            { 1, 2, 10 }
        };
        double[] b = { 18, 25, 35 };

        Console.WriteLine("=== Working system (Seidel, eps = 1e-6) ===");
        var (sol, steps) = Seidel(A, b, 1e-6);
        Console.WriteLine($"Solution: ({sol[0]:F5}; {sol[1]:F5}; {sol[2]:F5}), steps: {steps}");

        // Comparison of two methods
        Console.WriteLine("\n=== Comparison ===");
        double[,] A2 = {
            { 3, 1, 1 },
            { 1, 3, 1 },
            { 1, 1, 3 }
        };
        double[] b2 = { 8, 10, 12 };

        double[,] A3 = {
            { 3, 1, 0 },
            { 1, 4, 0 },
            { 0, 0, 1 }
        };
        double[] b3 = { 5, 9, 1 };

        Console.WriteLine("System 1 (10/10/10):");
        var (_, j1) = Jacobi(A, b, 1e-6);
        var (_, s1) = Seidel(A, b, 1e-6);
        Console.WriteLine($"Jacobi: {j1} steps, Seidel: {s1} steps");

        Console.WriteLine("System 2 (3/3/3):");
        var (_, j2) = Jacobi(A2, b2, 1e-6);
        var (_, s2) = Seidel(A2, b2, 1e-6);
        Console.WriteLine($"Jacobi: {j2} steps, Seidel: {s2} steps");

        Console.WriteLine("System 3 (3/4):");
        var (_, j3) = Jacobi(A3, b3, 1e-6);
        var (_, s3) = Seidel(A3, b3, 1e-6);
        Console.WriteLine($"Jacobi: {j3} steps, Seidel: {s3} steps");

        // Divergence (rearranged system)
        Console.WriteLine("\n=== Divergence (rearranged system) ===");
        double[,] A_div = {
            { 2, 10, 1 },
            { 10, 1, 2 },
            { 1, 2, 10 }
        };
        double[] b_div = { 25, 18, 35 };
        var (sol_div, steps_div) = Seidel(A_div, b_div, 1e-6, 10);
        Console.WriteLine($"Steps: {steps_div} (diverged)");

        // Cost of accuracy
        Console.WriteLine("\n=== Cost of accuracy (Seidel) ===");
        foreach (double eps in new[] { 1e-2, 1e-4, 1e-6 })
        {
            var (_, s) = Seidel(A, b, eps);
            Console.WriteLine($"eps = {eps:E0}: {s} steps");
        }
    }
}