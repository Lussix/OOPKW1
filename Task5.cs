using System;

namespace OOPKW1
{
    internal class Task5
    {
        public static void Run()
        {
            Console.WriteLine("Завдання 5");

            ComplexNumber z1 = new ComplexNumber(1, 2); // 1 + 2i
            ComplexNumber z2 = new ComplexNumber(3, 4); // 3 + 4i

            Console.WriteLine($"z1 = {z1}");
            Console.WriteLine($"z2 = {z2}");
            Console.WriteLine($"z1 + z2 = {z1.Add(z2)}");      // 4 + 6i
            Console.WriteLine($"z1 - z2 = {z1.Sub(z2)}");      // -2 + -2i
            Console.WriteLine($"z1 * z2 = {z1.Mul(z2)}");      // -5 + 10i
            Console.WriteLine($"z1 / z2 = {z1.Div(z2)}");      // 0,44 + 0,08i
            Console.WriteLine($"|z2| = {z2.Abs()}");           // 5
            Console.WriteLine($"спряжене z1 = {z1.Conjugate()}"); // 1 + -2i
            Console.WriteLine($"e^(1+0i) = {new ComplexNumber(1, 0).Exp()}"); // 2,718... + 0i
        }
    }

    public struct ComplexNumber
    {
        private readonly double _real;
        private readonly double _imaginary;

        public ComplexNumber(double real, double imaginary)
        {
            _real = real;
            _imaginary = imaginary;
        }

        public double Real()
        {
            return _real;
        }

        public double Imaginary()
        {
            return _imaginary;
        }

        public ComplexNumber Mul(ComplexNumber other)
        {
            double a = _real, b = _imaginary;
            double c = other._real, d = other._imaginary;

            return new ComplexNumber(a * c - b * d, b * c + a * d);
        }

        public ComplexNumber Add(ComplexNumber other)
        {
            return new ComplexNumber(_real + other._real, _imaginary + other._imaginary);
        }

        public ComplexNumber Sub(ComplexNumber other)
        {
            return new ComplexNumber(_real - other._real, _imaginary - other._imaginary);
        }

        public ComplexNumber Div(ComplexNumber other)
        {
            double a = _real, b = _imaginary;
            double c = other._real, d = other._imaginary;

            double denominator = c * c + d * d;

            return new ComplexNumber(
                (a * c + b * d) / denominator,
                (b * c - a * d) / denominator);
        }

        public double Abs()
        {
            return Math.Sqrt(_real * _real + _imaginary * _imaginary);
        }

        public ComplexNumber Conjugate()
        {
            return new ComplexNumber(_real, -_imaginary);
        }

        public ComplexNumber Exp()
        {
            double factor = Math.Exp(_real);

            return new ComplexNumber(
                factor * Math.Cos(_imaginary),
                factor * Math.Sin(_imaginary));
        }

        // Щоб число гарно виводилось у Console.WriteLine
        public override string ToString()
        {
            return $"{_real} + {_imaginary}i";
        }
    }
}