using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Math_Solver
{
    /// <summary>
    /// Main application window: expression/equation input, a scientific
    /// keypad, calculus tools (solve / derivative / integral), a result
    /// panel and a recent-expression history list.
    /// </summary>
    public sealed class Form1 : Form
    {
        private const string IconResourceName = "Math_Solver.icon.ico";
        private const string IconFileName = "icons8-calculator-96.ico";

        private TextBox expressionBox;
        private TextBox resultBox;
        private TextBox xValueBox;
        private TextBox integralFromBox;
        private TextBox integralToBox;
        private ListBox historyList;
        private Label statusLabel;
        private Button angleModeButton;
        private ToolTip toolTip;

        public Form1()
        {
            InitializeWindow();
            LoadApplicationIcon();
            BuildLayout();
        }

        private void InitializeWindow()
        {
            Text = "Math Solver";
            ClientSize = new Size(1040, 730);

            // Fixed, non-resizable window: no maximize, no resize handles.
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;

            BackColor = UiTheme.Background;
            ForeColor = UiTheme.TextPrimary;
            Font = UiTheme.FontLabel;

            toolTip = new ToolTip { InitialDelay = 300, ReshowDelay = 100, AutoPopDelay = 8000 };
        }

        /// <summary>
        /// Loads the window icon from an embedded resource first (so the
        /// app looks right no matter where the .exe is copied), falling
        /// back to a loose file next to the executable for compatibility
        /// with older build layouts.
        /// </summary>
        private void LoadApplicationIcon()
        {
            try
            {
                using (Stream resourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(IconResourceName))
                {
                    if (resourceStream != null)
                    {
                        Icon = new Icon(resourceStream);
                        return;
                    }
                }

                string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, IconFileName);
                if (File.Exists(iconPath))
                    Icon = new Icon(iconPath);
            }
            catch (Exception ex)
            {
                // Never let a cosmetic failure stop the app from starting.
                Console.WriteLine($"Could not load application icon: {ex.Message}");
            }
        }

        private void BuildLayout()
        {
            BuildHeader();
            BuildExpressionBar();
            BuildKeypadCard();
            BuildHistoryCard();
            BuildSolverCard();
            BuildStatusBar();
        }

        // Header ------------------------------------------------------------

        private void BuildHeader()
        {
            var title = new Label
            {
                Text = "Math Solver",
                UseMnemonic = false,
                Left = 24,
                Top = 14,
                Width = 500,
                Height = 30,
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextPrimary
            };
            var subtitle = new Label
            {
                Text = "Scientific expression evaluator, equation solver & calculus toolkit",
                UseMnemonic = false,
                Left = 26,
                Top = 46,
                Width = 700,
                Height = 20,
                Font = UiTheme.FontSubtitle,
                ForeColor = UiTheme.TextSecondary
            };
            Controls.Add(title);
            Controls.Add(subtitle);
        }

        // Expression bar ------------------------------------------------------

        private void BuildExpressionBar()
        {
            var card = UiTheme.CreateCard(24, 84, 992, 90);
            Controls.Add(card);

            var label = UiTheme.CreateSectionHeader("Expression / Equation", 16, 8, 300);
            card.Controls.Add(label);

            expressionBox = UiTheme.CreateTextBox(16, 34, 676, 40);
            expressionBox.Font = UiTheme.FontInput;
            expressionBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Evaluate(); }
            };
            card.Controls.Add(expressionBox);

            var evaluateButton = UiTheme.CreateAccentButton("Evaluate", 702, 34, 130, 40, (s, e) => Evaluate());
            var clearButton = UiTheme.CreateGhostButton("Clear", 842, 34, 134, 40, (s, e) =>
            {
                expressionBox.Clear();
                resultBox.Clear();
                expressionBox.Focus();
            });
            card.Controls.Add(evaluateButton);
            card.Controls.Add(clearButton);
        }

        // Calculator keypad ---------------------------------------------------

        private static readonly string[] KeypadKeys =
        {
            "7", "8", "9", "/", "sin(",
            "4", "5", "6", "*", "cos(",
            "1", "2", "3", "-", "tan(",
            "0", ".", "(", ")", "+",
            "sqrt(", "pi", "^", "!", "%",
            "ln(", "log(", "asin(", "acos(", "atan(",
            "abs(", "exp(", "x", "i", "="
        };

        private void BuildKeypadCard()
        {
            var card = UiTheme.CreateCard(24, 190, 460, 330);
            Controls.Add(card);

            var header = UiTheme.CreateSectionHeader("Calculator", 16, 10, 300);
            card.Controls.Add(header);

            var grid = new TableLayoutPanel
            {
                Left = 16,
                Top = 36,
                Width = 428,
                Height = 246,
                ColumnCount = 5,
                RowCount = 7,
                BackColor = Color.Transparent
            };
            for (int c = 0; c < grid.ColumnCount; c++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            for (int r = 0; r < grid.RowCount; r++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / grid.RowCount));

            foreach (string key in KeypadKeys)
            {
                string keyCopy = key; // capture correctly for the closure
                var button = UiTheme.CreateKeyButton(key, (s, e) => InsertIntoExpression(keyCopy));
                grid.Controls.Add(button);
            }
            card.Controls.Add(grid);

            angleModeButton = UiTheme.CreateGhostButton("DEG / RAD: RAD", 16, 290, 206, 28, (s, e) => ToggleAngleMode());
            var backspaceButton = UiTheme.CreateGhostButton("⌫ Backspace", 232, 290, 212, 28, (s, e) => Backspace());
            toolTip.SetToolTip(angleModeButton, "Switch trig functions between radians and degrees.");
            toolTip.SetToolTip(backspaceButton, "Delete the last character.");
            card.Controls.Add(angleModeButton);
            card.Controls.Add(backspaceButton);
        }

        // History ---------------------------------------------------------------

        private void BuildHistoryCard()
        {
            var card = UiTheme.CreateCard(24, 530, 460, 156);
            Controls.Add(card);

            var header = UiTheme.CreateSectionHeader("History", 16, 10, 300);
            card.Controls.Add(header);

            historyList = new ListBox
            {
                Left = 16,
                Top = 36,
                Width = 428,
                Height = 104,
                BackColor = UiTheme.SurfaceAlt,
                ForeColor = UiTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = UiTheme.FontLabel
            };
            historyList.DoubleClick += (s, e) =>
            {
                if (historyList.SelectedItem == null) return;
                expressionBox.Text = historyList.SelectedItem.ToString();
                expressionBox.Focus();
                expressionBox.SelectionStart = expressionBox.TextLength;
            };
            toolTip.SetToolTip(historyList, "Double-click an entry to reuse it.");
            card.Controls.Add(historyList);
        }

        // Solver & result -----------------------------------------------------

        private void BuildSolverCard()
        {
            var card = UiTheme.CreateCard(500, 190, 516, 496);
            Controls.Add(card);

            var header = UiTheme.CreateSectionHeader("Solver & Calculus", 16, 10, 300);
            card.Controls.Add(header);

            card.Controls.Add(UiTheme.CreateLabel("x value", 16, 42, 60));
            xValueBox = UiTheme.CreateTextBox(80, 38, 90);
            xValueBox.Text = "0";
            card.Controls.Add(xValueBox);
            var solveButton = UiTheme.CreateAccentButton("Solve for x", 182, 37, 130, 32, (s, e) => Solve());
            toolTip.SetToolTip(solveButton, "Finds x for an equation, e.g. 2*x+3=9, using x value as the initial guess.");
            card.Controls.Add(solveButton);

            var derivativeButton = UiTheme.CreateAccentButton("Derivative at x", 324, 37, 176, 32, (s, e) => Derivative());
            toolTip.SetToolTip(derivativeButton, "Numerically differentiates the expression at x value.");
            card.Controls.Add(derivativeButton);

            card.Controls.Add(UiTheme.CreateLabel("Integrate from", 16, 84, 100));
            integralFromBox = UiTheme.CreateTextBox(112, 80, 70);
            integralFromBox.Text = "0";
            card.Controls.Add(integralFromBox);
            card.Controls.Add(UiTheme.CreateLabel("to", 190, 84, 20));
            integralToBox = UiTheme.CreateTextBox(212, 80, 70);
            integralToBox.Text = "1";
            card.Controls.Add(integralToBox);
            var integrateButton = UiTheme.CreateAccentButton("Integrate", 292, 79, 130, 32, (s, e) => Integrate());
            toolTip.SetToolTip(integrateButton, "Numerically integrates the expression from a to b (Simpson's rule).");
            card.Controls.Add(integrateButton);

            var resultHeader = UiTheme.CreateSectionHeader("Result & Steps", 16, 128, 300);
            card.Controls.Add(resultHeader);

            resultBox = new TextBox
            {
                Left = 16,
                Top = 154,
                Width = 484,
                Height = 326,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = UiTheme.SurfaceAlt,
                ForeColor = UiTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = UiTheme.FontResult
            };
            card.Controls.Add(resultBox);
        }

        // Status bar ------------------------------------------------------------

        private void BuildStatusBar()
        {
            statusLabel = new Label
            {
                Left = 24,
                Top = 698,
                Width = 992,
                Height = 22,
                Font = UiTheme.FontStatus,
                ForeColor = UiTheme.Success,
                Text = "Ready — angle mode: Radians"
            };
            Controls.Add(statusLabel);
        }

        // Actions -----------------------------------------------------------------

        private void InsertIntoExpression(string token)
        {
            expressionBox.Focus();
            int caret = expressionBox.SelectionStart;
            expressionBox.Text = expressionBox.Text.Insert(caret, token);
            expressionBox.SelectionStart = caret + token.Length;
        }

        private void Backspace()
        {
            if (expressionBox.TextLength == 0) return;
            int caret = expressionBox.SelectionStart;
            if (caret == 0) return;
            expressionBox.Text = expressionBox.Text.Remove(caret - 1, 1);
            expressionBox.SelectionStart = caret - 1;
            expressionBox.Focus();
        }

        private void ToggleAngleMode()
        {
            ExpressionEvaluator.AngleMode = ExpressionEvaluator.AngleMode == AngleMode.Radians
                ? AngleMode.Degrees
                : AngleMode.Radians;

            angleModeButton.Text = "DEG / RAD: " + (ExpressionEvaluator.AngleMode == AngleMode.Degrees ? "DEG" : "RAD");
            ShowStatus("Angle mode set to " + ExpressionEvaluator.AngleMode + ".", UiTheme.Success);
        }

        private void Evaluate() => SafeRun(() =>
        {
            string expression = expressionBox.Text.Trim();
            if (expression.Length == 0) return;

            Cplx value = ExpressionEvaluator.Evaluate(expression);
            resultBox.Text = "Expression:\r\n  " + expression + "\r\n\r\nResult:\r\n  " + FormatComplex(value);
            AddToHistory(expression);
            ShowStatus("Evaluated successfully.", UiTheme.Success);
        });

        private void Solve() => SafeRun(() =>
        {
            string equation = expressionBox.Text.Trim();
            if (equation.Length == 0) throw new ArgumentException("Enter an equation such as 2*x+3=9.");

            double initialGuess = ParseDouble(xValueBox.Text, "x value");
            double root = ExpressionEvaluator.SolveForX(equation, initialGuess);
            if (double.IsNaN(root) || double.IsInfinity(root))
                throw new InvalidOperationException("No real root was found. Try a different initial x, or write an equation such as 2*x+3=9.");

            double residual;
            int equalsIndex = equation.IndexOf('=');
            residual = equalsIndex >= 0
                ? Math.Abs(ExpressionEvaluator.EvaluateReal(equation.Substring(0, equalsIndex), root) - ExpressionEvaluator.EvaluateReal(equation.Substring(equalsIndex + 1), root))
                : Math.Abs(ExpressionEvaluator.EvaluateReal(equation, root));

            resultBox.Text = "Equation:\r\n  " + equation
                + "\r\n\r\nSolution:\r\n  x = " + root.ToString("G17", CultureInfo.InvariantCulture)
                + "\r\n\r\nResidual:\r\n  " + residual.ToString("G6", CultureInfo.InvariantCulture);
            AddToHistory(equation + "   →   x = " + root.ToString("G10", CultureInfo.InvariantCulture));
            ShowStatus("Solved for x.", UiTheme.Success);
        });

        private void Derivative() => SafeRun(() =>
        {
            string expression = expressionBox.Text.Trim();
            if (expression.Length == 0) throw new ArgumentException("Enter an expression in terms of x.");

            double x = ParseDouble(xValueBox.Text, "x value");
            double derivative = ExpressionEvaluator.Derivative(expression, x);
            resultBox.Text = "f(x) = " + expression
                + "\r\nx = " + x.ToString("G10", CultureInfo.InvariantCulture)
                + "\r\n\r\nf'(x) ≈ " + derivative.ToString("G17", CultureInfo.InvariantCulture);
            ShowStatus("Derivative computed.", UiTheme.Success);
        });

        private void Integrate() => SafeRun(() =>
        {
            string expression = expressionBox.Text.Trim();
            if (expression.Length == 0) throw new ArgumentException("Enter an expression in terms of x.");

            double a = ParseDouble(integralFromBox.Text, "lower bound");
            double b = ParseDouble(integralToBox.Text, "upper bound");
            double value = ExpressionEvaluator.Integral(expression, a, b);
            resultBox.Text = "∫[" + a.ToString("G10", CultureInfo.InvariantCulture) + " → " + b.ToString("G10", CultureInfo.InvariantCulture) + "]  " + expression + "  dx"
                + "\r\n\r\nNumerical result ≈ " + value.ToString("G17", CultureInfo.InvariantCulture);
            ShowStatus("Integral computed.", UiTheme.Success);
        });

        private void AddToHistory(string entry)
        {
            historyList.Items.Insert(0, entry);
            const int maxHistory = 100;
            while (historyList.Items.Count > maxHistory)
                historyList.Items.RemoveAt(historyList.Items.Count - 1);
        }

        /// <summary>Runs an action and routes any failure to the status bar and result panel consistently.</summary>
        private void SafeRun(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                resultBox.Text = "Error:\r\n  " + ex.Message;
                ShowStatus("Error: " + ex.Message, UiTheme.Danger);
            }
        }

        private void ShowStatus(string message, Color color)
        {
            statusLabel.Text = message;
            statusLabel.ForeColor = color;
        }

        private static double ParseDouble(string text, string fieldName)
        {
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                throw new ArgumentException($"Enter a valid number for {fieldName}.");
            return value;
        }

        private static string FormatComplex(Cplx value)
        {
            if (value.IsReal) return value.Real.ToString("G17", CultureInfo.InvariantCulture);
            return value.Real.ToString("G12", CultureInfo.InvariantCulture)
                + (value.Imaginary >= 0 ? " + " : " - ")
                + Math.Abs(value.Imaginary).ToString("G12", CultureInfo.InvariantCulture) + "i";
        }
    }
}
