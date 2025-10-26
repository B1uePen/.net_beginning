using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotnet_lab1.lab1
{
    internal class Class1
    {
        public double[,] xy = new double[1000, 2];
        public int n = 0;

        private double f1(double x)
        {
            return Math.Abs(Math.Cbrt((2 * x + 5) / (Math.Pow(x, 3) + 2)));
        }
        private double f2(double x)
        {
            return Math.Sqrt(Math.Sin(Math.Pow(x, 2) + 3) + 4) / (Math.Pow(x, 2) + 2);
        }
        private double f3(double x)
        {
            return Math.Pow(Math.Sin(x + 2), 3) / Math.Pow(Math.Sin(x + 2), 3);
        }

        public void tab(double xn = 2.1, double xk = 16.5, double h = 0.2, double a = 13)
        {
            double x = xn, y;
            int i = 0;
            while (x <= xk)
            {
                if (x < 5)
                {
                    y = f1(x);
                }
                else
                {
                    if ((x >= 5) && (x < a))
                    {
                        y = f2(x);
                    }
                    else
                    {
                        y = f3(x);
                    }
                }
                xy[i, 0] = x;
                xy[i, 1] = y;
                x = x + h;
                i++;
            }
            n = i;
        }
    }
}
