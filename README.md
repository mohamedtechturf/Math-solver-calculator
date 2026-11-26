# Math Solver

A modern, single-window Windows desktop calculator for evaluating scientific
expressions, solving equations, and running basic calculus — built with
C# and Windows Forms (.NET Framework 4.8).

![Platform](https://img.shields.io/badge/platform-Windows-0078D6)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)
![License](https://img.shields.io/badge/license-MIT-informational)

## Features

- **Expression evaluator** — arithmetic, trigonometric, hyperbolic, exponential,
  and logarithmic functions, with correct `log` (base 10) vs. `ln` (base e)
  semantics, implicit multiplication (`2(3+4)`, `2pi`), factorials, and
  percentages.
- **Complex number support** — `sqrt(-4)`, `i`, and any expression that
  produces a complex result is evaluated and displayed correctly (e.g.
  `2 + 3i`) instead of failing.
- **Equation solver** — solves `f(x) = g(x)` (or `f(x) = 0`) for `x`.
  Quadratics are solved exactly; everything else falls back to Newton's
  method from several seeds, then a bracketed bisection scan, so it finds
  roots even from a poor initial guess.
- **Numerical calculus** — derivative at a point (central difference) and
  definite integral over `[a, b]` (composite Simpson's rule).
- **Degrees / radians toggle** — switch the angle mode for all trig
  functions with one click.
- **Expression history** — every evaluation/solve is logged; double-click
  an entry to reuse it.
- **Modern, fixed-size UI** — dark theme, card-based layout, a full
  scientific keypad, and a live status bar. The window is intentionally
  non-resizable so the layout always looks right.

## Getting started

### Requirements

- Windows with **.NET Framework 4.8** (included in modern Windows 10/11)
- **Visual Studio 2019+** (or `msbuild`) to build from source

### Build & run

1. Open `Math Solver.sln` in Visual Studio.
2. Set the build configuration to `Release` (or `Debug`).
3. Build (`Ctrl+Shift+B`) and run (`F5`).

Or from the command line with `msbuild`:

```bash
msbuild "Math Solver.sln" /p:Configuration=Release
```

The compiled executable is written to `Math Solver\bin\Release\Math Solver.exe`
and can be copied and run on its own — the application icon is embedded in
the assembly, so no extra files need to travel with it.

## Using it

| Action | How |
|---|---|
| Evaluate an expression | Type it into the expression bar and click **Evaluate** or press **Enter** |
| Use the keypad | Click any key to insert it at the cursor position |
| Solve an equation | Type e.g. `2*x+3=9`, set an initial **x value** as a guess, click **Solve for x** |
| Differentiate | Type `f(x)` in the expression bar, set **x value**, click **Derivative at x** |
| Integrate | Type `f(x)`, set **Integrate from / to**, click **Integrate** |
| Switch angle units | Click **DEG / RAD** |
| Reuse a past entry | Double-click it in **History** |

### Supported syntax

```
+  -  *  /  ^  !  %  ( )        arithmetic, factorial, percent, grouping
sin cos tan  asin acos atan     trigonometric (respects DEG/RAD mode)
sinh cosh tanh                  hyperbolic
sqrt  exp  ln  log               square root, e^x, natural log, base-10 log
abs  real  imag  conj  arg       complex-number utilities
pi  e  phi  i                    constants (π, e, golden ratio, imaginary unit)
x                                the solver/calculus variable
```

Equations for the solver may include a single `=`, e.g. `x^2 - 4 = 0` or
`2*x + 3 = 9`; an expression with no `=` is solved as `expression = 0`.

## Project structure

```
Math Solver/
├── Cplx.cs                 Complex-number arithmetic (immutable struct)
├── ExpressionEvaluator.cs  Recursive-descent parser + solver/derivative/integral
├── UiTheme.cs               Color palette, fonts, and reusable control factories
├── Form1.cs                 Main window: layout and UI event handling
├── Program.cs                Entry point + global exception handling
└── Properties/
    └── AssemblyInfo.cs
```

The math engine (`Cplx.cs` + `ExpressionEvaluator.cs`) has no dependency on
Windows Forms and can be reused or unit-tested independently of the UI.

## Notes on numerical methods

- **Root finding**: an exact quadratic fit is attempted first by sampling
  the function at `x = -1, 0, 1, 2` and checking the fit is consistent;
  if that fails, Newton's method runs from eight different seed points,
  and a final bisection sweep across `[-1000, 1000]` catches anything
  those seeds miss.
- **Derivative**: central difference with a step size scaled to `x`,
  which balances truncation and floating-point rounding error.
- **Integral**: composite Simpson's rule with 2000 subintervals, which is
  accurate to machine precision for smooth functions.

These are numerical approximations, not symbolic computation — results
for derivatives and integrals are estimates, and the residual shown after
solving an equation tells you how close the returned `x` actually is to a
true root.


## Screenshot

<img width="1042" height="762" alt="image" src="https://github.com/user-attachments/assets/4ea91e5f-2025-4383-9f8a-d40f960f1e98" />

## Youtube Video

[Watch the video on YouTube](https://youtu.be)

## License

This project is licensed under the MIT License [LICENSE](LICENSE) - do whatever you'd like with it.
