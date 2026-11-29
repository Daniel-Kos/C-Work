using System;

class Program
{
    static double[] JacobiStep(double[,] A, double[] b, double[] x)
    {
        int n = b.Length;
        double[] next = new double[n];
        for (int i = 0; i < n; i++)
        {
            double s = 0;
            for (int j = 0; j < n; j++)
                if (j != i) s += A[i, j] * x[j]; // read strictly old values
            next[i] = (b[i] - s) / A[i, i];
        }
        return next;
    }

    static (double[] x, int steps) Jacobi(double[,] A, double[] b, double eps, int maxSteps = 100)
    {
        double[] x = new double[b.Length]; // start (0; 0; 0)
        for (int k = 1; k <= maxSteps; k++)
        {
            double[] next = JacobiStep(A, b, x);
            double d = 0;
            for (int i = 0; i < x.Length; i++)
                d = Math.Max(d, Math.Abs(next[i] - x[i]));
            x = next;
            Console.WriteLine($"{k,2} {x[0],10:F5} {x[1],10:F5} {x[2],10:F5} d = {d:E1}");
            if (d < eps) return (x, k);
        }
        return (x, -1); // did not converge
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

        Console.WriteLine("=== Working system (eps = 1e-6) ===");
        var (sol, steps) = Jacobi(A, b, 1e-6);
        Console.WriteLine($"Solution: ({sol[0]:F5}; {sol[1]:F5}; {sol[2]:F5}), steps: {steps}");

        // Cost of accuracy
        Console.WriteLine("\n=== Cost of accuracy ===");
        foreach (double eps in new[] { 1e-2, 1e-4, 1e-6 })
        {
            var (_, s) = Jacobi(A, b, eps);
            Console.WriteLine($"eps = {eps:E0}: {s} steps");
        }

        // Divergence (rearranged system)
        Console.WriteLine("\n=== Divergence (rearranged system) ===");
        double[,] A_div = {
            { 1, 3, 0 },
            { 5, 1, 0 },
            { 0, 0, 1 }
        };
        double[] b_div = { 14, 14, 1 };
        var (sol_div, steps_div) = Jacobi(A_div, b_div, 1e-6, 10);
        Console.WriteLine($"Steps: {steps_div} (diverged)");

        // Custom system
        Console.WriteLine("\n=== Custom system ===");
        double[,] A_custom = {
            { 5, 1, 1 },
            { 1, 6, 1 },
            { 1, 1, 7 }
        };
        double[] b_custom = { 7, 8, 9 };
        var (sol_c, steps_c) = Jacobi(A_custom, b_custom, 1e-6);
        Console.WriteLine($"Solution: ({sol_c[0]:F5}; {sol_c[1]:F5}; {sol_c[2]:F5}), steps: {steps_c}");
    }
}