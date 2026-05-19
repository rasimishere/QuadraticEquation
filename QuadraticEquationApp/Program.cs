using System;

namespace QuadraticEquationApp
{
    public class QuadraticSolver
    {
        public static double[] Solve(double a, double b, double c)
        {
            double delta = b * b - 4 * a * c;

            if (delta < 0)
            {
                return Array.Empty<double>();
            }

            if (delta == 0)
            {
                double x = -b / (2 * a);
                return new double[] { x };
            }

            double sqrtDelta = Math.Sqrt(delta);

            double x1 = (-b - sqrtDelta) / (2 * a);
            double x2 = (-b + sqrtDelta) / (2 * a);

            return new double[] { x1, x2 };
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Quadratic Equation Solver");
        }
    }
}