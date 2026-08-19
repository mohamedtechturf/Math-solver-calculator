using System;
using System.Globalization;

namespace Math_Solver
{
    /// <summary>
    /// An immutable complex number with the arithmetic and transcendental
    /// functions needed by <see cref="ExpressionEvaluator"/>. All results
    /// are computed with real doubles so that purely real expressions never
    /// pay for complex overhead in the output formatting.
    /// </summary>
    public readonly struct Cplx : IEquatable<Cplx>
    {
        public double Real { get; }
        public double Imaginary { get; }

        public static readonly Cplx Zero = new Cplx(0, 0);
        public static readonly Cplx One = new Cplx(1, 0);
        public static readonly Cplx ImaginaryUnit = new Cplx(0, 1);

        public Cplx(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public double Magnitude => Math.Sqrt(Real * Real + Imaginary * Imaginary);

        public bool IsReal => Math.Abs(Imaginary) < 1e-12;

        public static Cplx FromReal(double x) => new Cplx(x, 0);

        public static Cplx Conjugate(Cplx a) => new Cplx(a.Real, -a.Imaginary);

        public static Cplx operator +(Cplx a, Cplx b) => new Cplx(a.Real + b.Real, a.Imaginary + b.Imaginary);
        public static Cplx operator -(Cplx a, Cplx b) => new Cplx(a.Real - b.Real, a.Imaginary - b.Imaginary);
        public static Cplx operator -(Cplx a) => new Cplx(-a.Real, -a.Imaginary);
        public static Cplx operator *(Cplx a, double b) => new Cplx(a.Real * b, a.Imaginary * b);
        public static Cplx operator *(double b, Cplx a) => a * b;
        public static Cplx operator /(Cplx a, double b) => new Cplx(a.Real / b, a.Imaginary / b);

        public static Cplx operator *(Cplx a, Cplx b) => new Cplx(
            a.Real * b.Real - a.Imaginary * b.Imaginary,
            a.Real * b.Imaginary + a.Imaginary * b.Real);

        public static Cplx operator /(Cplx a, Cplx b)
        {
            double denom = b.Real * b.Real + b.Imaginary * b.Imaginary;
            if (denom < 1e-300)
                throw new DivideByZeroException("Division by zero.");

            return new Cplx(
                (a.Real * b.Real + a.Imaginary * b.Imaginary) / denom,
                (a.Imaginary * b.Real - a.Real * b.Imaginary) / denom);
        }

        public static Cplx Exp(Cplx a)
        {
            double magnitude = Math.Exp(a.Real);
            return new Cplx(magnitude * Math.Cos(a.Imaginary), magnitude * Math.Sin(a.Imaginary));
        }

        /// <summary>Principal natural logarithm (base e).</summary>
        public static Cplx Log(Cplx a)
        {
            if (a.Real == 0 && a.Imaginary == 0)
                throw new DivideByZeroException("Logarithm of zero is undefined.");

            return new Cplx(Math.Log(a.Magnitude), Math.Atan2(a.Imaginary, a.Real));
        }

        /// <summary>Base-10 logarithm, derived from the natural logarithm.</summary>
        public static Cplx Log10(Cplx a) => Log(a) / Math.Log(10);

        public static Cplx Sqrt(Cplx a)
        {
            double magnitude = a.Magnitude;
            if (magnitude == 0) return Zero;

            double re = Math.Sqrt(Math.Max(0, (magnitude + a.Real) / 2));
            double im = Math.Sqrt(Math.Max(0, (magnitude - a.Real) / 2));
            if (a.Imaginary < 0) im = -im;
            return new Cplx(re, im);
        }

        public static Cplx Pow(Cplx a, Cplx b)
        {
            if (a.Real == 0 && a.Imaginary == 0)
            {
                if (b.Real == 0 && b.Imaginary == 0) return One; // 0^0 by convention
                return b.Real > 0 ? Zero : throw new DivideByZeroException("Zero raised to a non-positive power is undefined.");
            }
            return Exp(b * Log(a));
        }

        public static Cplx Pow(Cplx a, double b) => Pow(a, new Cplx(b, 0));

        public static Cplx Sin(Cplx a) => new Cplx(Math.Sin(a.Real) * Math.Cosh(a.Imaginary), Math.Cos(a.Real) * Math.Sinh(a.Imaginary));
        public static Cplx Cos(Cplx a) => new Cplx(Math.Cos(a.Real) * Math.Cosh(a.Imaginary), -Math.Sin(a.Real) * Math.Sinh(a.Imaginary));

        public static Cplx Tan(Cplx a)
        {
            Cplx cos = Cos(a);
            if (cos.Magnitude < 1e-14) throw new DivideByZeroException("Tangent is undefined at this point.");
            return Sin(a) / cos;
        }

        public static Cplx Asin(Cplx z) => new Cplx(0, -1) * Log(ImaginaryUnit * z + Sqrt(One - z * z));
        public static Cplx Acos(Cplx z) => new Cplx(Math.PI / 2, 0) - Asin(z);

        public static Cplx Atan(Cplx z)
        {
            Cplx denomCheck = One - ImaginaryUnit * z;
            if (denomCheck.Magnitude < 1e-14) throw new DivideByZeroException("Arctangent is undefined at this point.");
            return new Cplx(0, 0.5) * (Log(One - ImaginaryUnit * z) - Log(One + ImaginaryUnit * z));
        }

        public bool Equals(Cplx other) => Real.Equals(other.Real) && Imaginary.Equals(other.Imaginary);
        public override bool Equals(object obj) => obj is Cplx other && Equals(other);
        public override int GetHashCode() => Real.GetHashCode() ^ (Imaginary.GetHashCode() << 1);

        public override string ToString()
        {
            if (IsReal) return Real.ToString("G17", CultureInfo.InvariantCulture);
            if (Math.Abs(Real) < 1e-12) return Imaginary.ToString("G17", CultureInfo.InvariantCulture) + "i";
            return Real.ToString("G17", CultureInfo.InvariantCulture)
                 + (Imaginary >= 0 ? " + " : " - ")
                 + Math.Abs(Imaginary).ToString("G17", CultureInfo.InvariantCulture) + "i";
        }
    }
}
