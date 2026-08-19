using System;
using System.Globalization;

namespace Math_Solver
{
    public enum AngleMode { Radians, Degrees }

    /// <summary>
    /// Recursive-descent parser and evaluator for arithmetic expressions,
    /// plus small numeric routines (root finding, derivative, integral)
    /// built on top of it. All functions in this class are stateless with
    /// respect to input except the global <see cref="AngleMode"/> setting,
    /// which mirrors a physical calculator's DEG/RAD switch.
    /// </summary>
    public static class ExpressionEvaluator
    {
        public static AngleMode AngleMode { get; set; } = AngleMode.Radians;

        public static Cplx Evaluate(string expression, double? x = null)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new ArgumentException("Enter an expression.");

            var parser = new Parser(expression, x);
            return parser.Parse();
        }

        public static double EvaluateReal(string expression, double x)
        {
            Cplx value = Evaluate(expression, x);
            if (!value.IsReal)
                throw new ArgumentException("Expression produced a complex value.");
            return value.Real;
        }

        /// <summary>
        /// Solves an equation (or an expression implicitly set to zero) for x.
        /// Tries an exact quadratic solution first, falls back to Newton's
        /// method from several seeds, and finally does a bracketed bisection
        /// scan across [-1000, 1000] as a last resort.
        /// </summary>
        public static double SolveForX(string equation, double guess = 0, int maxIterations = 100, double tolerance = 1e-10)
        {
            if (string.IsNullOrWhiteSpace(equation))
                throw new ArgumentException("Enter an equation such as 2*x+3=9.");

            int equalsIndex = FindTopLevelEquals(equation);
            string left = equalsIndex >= 0 ? equation.Substring(0, equalsIndex) : equation;
            string right = equalsIndex >= 0 ? equation.Substring(equalsIndex + 1) : "0";
            Func<double, double> f = v => EvaluateReal(left, v) - EvaluateReal(right, v);

            if (TryFitQuadratic(left + "-(" + right + ")", out double a, out double b, out double c) && Math.Abs(a) > 1e-14)
            {
                double discriminant = b * b - 4 * a * c;
                if (discriminant >= -1e-12)
                {
                    if (discriminant < 0) discriminant = 0;
                    double r1 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                    double r2 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                    return Math.Abs(r1 - guess) <= Math.Abs(r2 - guess) ? r1 : r2;
                }
            }

            double[] seeds = { guess, 0, 1, -1, 2, -2, 10, -10 };
            foreach (double seed in seeds)
            {
                double x = seed;
                for (int i = 0; i < maxIterations; i++)
                {
                    double fx = f(x);
                    if (double.IsNaN(fx) || double.IsInfinity(fx)) break;
                    if (Math.Abs(fx) < tolerance) return x;

                    double h = 1e-5 * Math.Max(1, Math.Abs(x));
                    double derivative = (f(x + h) - f(x - h)) / (2 * h);
                    if (Math.Abs(derivative) < 1e-13) break;

                    double next = x - fx / derivative;
                    if (double.IsNaN(next) || double.IsInfinity(next) || Math.Abs(next) > 1e12) break;
                    if (Math.Abs(next - x) < tolerance) return next;
                    x = next;
                }
            }

            const double min = -1000, max = 1000, step = 0.5;
            double prevX = min;
            double prevF;
            try { prevF = f(prevX); } catch { prevF = double.NaN; }

            for (double q = min + step; q <= max; q += step)
            {
                double fq;
                try { fq = f(q); }
                catch { prevX = q; prevF = double.NaN; continue; }

                if (Math.Abs(fq) < tolerance) return q;

                if (!double.IsNaN(prevF) && !double.IsNaN(fq) && prevF * fq < 0)
                {
                    double lo = prevX, hi = q, flo = prevF;
                    for (int i = 0; i < 200; i++)
                    {
                        double mid = (lo + hi) / 2, fm = f(mid);
                        if (Math.Abs(fm) < tolerance || Math.Abs(hi - lo) < tolerance) return mid;
                        if (flo * fm <= 0) hi = mid; else { lo = mid; flo = fm; }
                    }
                    return (lo + hi) / 2;
                }
                prevX = q; prevF = fq;
            }

            return double.NaN;
        }

        /// <summary>Central-difference numerical derivative at a point.</summary>
        public static double Derivative(string expression, double x)
        {
            double h = 1e-5 * Math.Max(1, Math.Abs(x));
            return (EvaluateReal(expression, x + h) - EvaluateReal(expression, x - h)) / (2 * h);
        }

        /// <summary>Composite Simpson's rule numerical integral over [a, b].</summary>
        public static double Integral(string expression, double a, double b)
        {
            if (a == b) return 0;

            int n = 2000;
            if (n % 2 == 1) n++;

            double h = (b - a) / n;
            double sum = EvaluateReal(expression, a) + EvaluateReal(expression, b);
            for (int i = 1; i < n; i++)
                sum += (i % 2 == 0 ? 2 : 4) * EvaluateReal(expression, a + i * h);

            return sum * h / 3.0;
        }

        private static int FindTopLevelEquals(string s)
        {
            int depth = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '(') depth++;
                else if (s[i] == ')') depth--;
                else if (s[i] == '=' && depth == 0) return i;
            }
            return -1;
        }

        /// <summary>
        /// Attempts to recover quadratic coefficients a, b, c for an
        /// expression in x by sampling four points and checking that a
        /// quadratic model actually reproduces them (Lagrange-style fit
        /// with a consistency check), so non-quadratic expressions are
        /// correctly rejected rather than mis-solved.
        /// </summary>
        private static bool TryFitQuadratic(string expr, out double a, out double b, out double c)
        {
            a = b = c = 0;
            try
            {
                double y0 = EvaluateReal(expr, 0), y1 = EvaluateReal(expr, 1), yMinus1 = EvaluateReal(expr, -1);
                c = y0;
                b = (y1 - yMinus1) / 2;
                a = (y1 + yMinus1 - 2 * y0) / 2;

                double y2 = EvaluateReal(expr, 2);
                double predicted = 4 * a + 2 * b + c;
                if (Math.Abs(predicted - y2) > 1e-7 * Math.Max(1, Math.Abs(y2))) return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        private sealed class Parser
        {
            private readonly string s;
            private readonly double? x;
            private int pos;

            public Parser(string text, double? variable)
            {
                s = text;
                x = variable;
                pos = 0;
            }

            public Cplx Parse()
            {
                Cplx value = ParseAddSub();
                SkipWhitespace();
                if (pos < s.Length) throw Error("Unexpected '" + s[pos] + "'.");
                return value;
            }

            private Cplx ParseAddSub()
            {
                Cplx value = ParseMulDiv();
                while (true)
                {
                    SkipWhitespace();
                    if (Match('+')) value += ParseMulDiv();
                    else if (Match('-')) value -= ParseMulDiv();
                    else return value;
                }
            }

            private Cplx ParseMulDiv()
            {
                Cplx value = ParsePower();
                while (true)
                {
                    SkipWhitespace();
                    if (Match('*')) value *= ParsePower();
                    else if (Match('/')) value /= ParsePower();
                    else if (CanStartImplicitMultiplication()) value *= ParsePower();
                    else return value;
                }
            }

            private Cplx ParsePower()
            {
                Cplx value = ParseUnary();
                SkipWhitespace();
                if (Match('^')) value = Cplx.Pow(value, ParsePower()); // right-associative
                return value;
            }

            private Cplx ParseUnary()
            {
                SkipWhitespace();
                if (Match('+')) return ParseUnary();
                if (Match('-')) return -ParseUnary();
                return ParsePostfix();
            }

            private Cplx ParsePostfix()
            {
                Cplx value = ParsePrimary();
                while (true)
                {
                    SkipWhitespace();
                    if (Match('!')) value = Factorial(value);
                    else if (Match('%')) value *= 0.01;
                    else break;
                }
                return value;
            }

            private Cplx ParsePrimary()
            {
                SkipWhitespace();

                if (Match('('))
                {
                    Cplx value = ParseAddSub();
                    SkipWhitespace();
                    Expect(')');
                    return value;
                }

                if (pos < s.Length && (char.IsDigit(s[pos]) || s[pos] == '.'))
                    return ParseNumber();

                string name = ParseName();
                if (name != null)
                {
                    string n = name.ToLowerInvariant();
                    switch (n)
                    {
                        case "x":
                            if (!x.HasValue) throw Error("Variable x needs a value.");
                            return Cplx.FromReal(x.Value);
                        case "pi":
                        case "π":
                            return Cplx.FromReal(Math.PI);
                        case "e":
                            return Cplx.FromReal(Math.E);
                        case "phi":
                            return Cplx.FromReal((1 + Math.Sqrt(5)) / 2);
                        case "i":
                            return Cplx.ImaginaryUnit;
                    }

                    SkipWhitespace();
                    if (!Match('(')) throw Error("Function '" + name + "' requires parentheses.");
                    Cplx arg = ParseAddSub();
                    SkipWhitespace();
                    Expect(')');
                    return ApplyFunction(n, arg);
                }

                throw Error("Expected a number, variable, function or '(' at position " + pos + ".");
            }

            private Cplx ParseNumber()
            {
                int start = pos;
                bool sawDecimalPoint = false;
                while (pos < s.Length)
                {
                    char ch = s[pos];
                    if (char.IsDigit(ch)) pos++;
                    else if (ch == '.' && !sawDecimalPoint) { sawDecimalPoint = true; pos++; }
                    else break;
                }

                if (pos < s.Length && (s[pos] == 'e' || s[pos] == 'E'))
                {
                    int save = pos++;
                    if (pos < s.Length && (s[pos] == '+' || s[pos] == '-')) pos++;
                    int digitsStart = pos;
                    while (pos < s.Length && char.IsDigit(s[pos])) pos++;
                    if (digitsStart == pos) pos = save; // not actually an exponent, e.g. "3e" as "3" then name "e"
                }

                string token = s.Substring(start, pos - start);
                if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double n))
                    throw Error("Invalid number '" + token + "'.");

                return Cplx.FromReal(n);
            }

            private string ParseName()
            {
                SkipWhitespace();
                if (pos >= s.Length || !(char.IsLetter(s[pos]) || s[pos] == 'π' || s[pos] == '_')) return null;

                int start = pos++;
                while (pos < s.Length && (char.IsLetterOrDigit(s[pos]) || s[pos] == '_' || s[pos] == 'π')) pos++;
                return s.Substring(start, pos - start);
            }

            private Cplx ApplyFunction(string n, Cplx z)
            {
                bool useDegrees = AngleMode == AngleMode.Degrees;
                double toRadians = Math.PI / 180;
                double toDegrees = 180 / Math.PI;

                switch (n)
                {
                    case "sin": return Cplx.Sin(useDegrees ? Cplx.FromReal(z.Real * toRadians) : z);
                    case "cos": return Cplx.Cos(useDegrees ? Cplx.FromReal(z.Real * toRadians) : z);
                    case "tan": return Cplx.Tan(useDegrees ? Cplx.FromReal(z.Real * toRadians) : z);
                    case "asin": return Cplx.Asin(z) * (useDegrees ? toDegrees : 1);
                    case "acos": return Cplx.Acos(z) * (useDegrees ? toDegrees : 1);
                    case "atan": return Cplx.Atan(z) * (useDegrees ? toDegrees : 1);
                    case "sqrt": return Cplx.Sqrt(z);
                    case "abs": return Cplx.FromReal(z.Magnitude);
                    case "exp": return Cplx.Exp(z);
                    case "ln": return Cplx.Log(z);          // natural logarithm (base e)
                    case "log": return Cplx.Log10(z);       // common logarithm (base 10)
                    case "real": return Cplx.FromReal(z.Real);
                    case "imag": return Cplx.FromReal(z.Imaginary);
                    case "conj": return Cplx.Conjugate(z);
                    case "arg": return Cplx.FromReal(Math.Atan2(z.Imaginary, z.Real) * (useDegrees ? toDegrees : 1));
                    case "sinh": return new Cplx(Math.Sinh(z.Real) * Math.Cos(z.Imaginary), Math.Cosh(z.Real) * Math.Sin(z.Imaginary));
                    case "cosh": return new Cplx(Math.Cosh(z.Real) * Math.Cos(z.Imaginary), Math.Sinh(z.Real) * Math.Sin(z.Imaginary));
                    case "tanh":
                        Cplx ez = Cplx.Exp(z), eNegZ = Cplx.Exp(-z);
                        return (ez - eNegZ) / (ez + eNegZ);
                    default:
                        throw Error("Unknown function '" + n + "'.");
                }
            }

            private Cplx Factorial(Cplx z)
            {
                if (!z.IsReal || z.Real < 0 || Math.Abs(z.Real - Math.Round(z.Real)) > 1e-10 || z.Real > 170)
                    throw Error("Factorial requires an integer from 0 to 170.");

                double result = 1;
                for (int i = 2; i <= (int)Math.Round(z.Real); i++) result *= i;
                return Cplx.FromReal(result);
            }

            private bool CanStartImplicitMultiplication()
            {
                if (pos >= s.Length) return false;
                char c = s[pos];
                return c == '(' || c == '.' || char.IsDigit(c) || char.IsLetter(c) || c == 'π';
            }

            private bool Match(char c)
            {
                if (pos < s.Length && s[pos] == c) { pos++; return true; }
                return false;
            }

            private void Expect(char c)
            {
                if (!Match(c)) throw Error("Expected '" + c + "'.");
            }

            private void SkipWhitespace()
            {
                while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
            }

            private Exception Error(string message) => new ArgumentException(message);
        }
    }
}
