<p align="center"><a href="README.md"><img src="assets/calccsharp/lang-en-active.svg" alt="English"></a> <a href="README.pt-BR.md"><img src="assets/calccsharp/lang-pt.svg" alt="Português"></a></p>

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/calccsharp/header-dark.svg">
    <img src="assets/calccsharp/header-light.svg" alt="CalcCSharp — C# · WPF · .NET 10" width="100%">
  </picture>
</p>

<p align="center"><strong>A Windows calculator built with C# and WPF as a hands-on learning project.</strong></p>
<p align="center">It started as a console application and evolved into a graphical interface with a mathematical expression parser and step-by-step solving.</p>

<p align="center">
  <a href="https://github.com/danielricartealmeida/CalcCsharp/releases/latest"><img src="assets/calccsharp/download-en.svg" alt="Download for Windows — v1.0 stable" width="275"></a>
</p>

On the release page, open **Assets**, download the published executable and launch it.

<p align="center"><img src="assets/calccsharp/csharp.svg" alt="C#" height="28"> <img src="assets/calccsharp/dotnet.svg" alt=".NET" height="28"> <img src="assets/calccsharp/wpf.svg" alt="WPF" height="28"> <img src="assets/calccsharp/windows.svg" alt="Windows" height="28"></p>

## ✨ Features

<table width="100%">
  <tr>
    <td width="50%" align="center" valign="middle"><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"><br><img src="assets/calccsharp/feature-arithmetic.svg" alt="" width="43"><br><strong>Arithmetic</strong><br>Basic operations, percentages, squares, roots and reciprocals.<br><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"></td>
    <td width="50%" align="center" valign="middle"><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"><br><img src="assets/calccsharp/feature-expression.svg" alt="" width="43"><br><strong>Mathematical expressions</strong><br>Parentheses, negative numbers and decimals.<br><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"></td>
  </tr>
  <tr>
    <td width="50%" align="center" valign="middle"><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"><br><img src="assets/calccsharp/feature-steps.svg" alt="" width="43"><br><strong>Step-by-step solving</strong><br>An integrated panel shows the calculation steps.<br><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"></td>
    <td width="50%" align="center" valign="middle"><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"><br><img src="assets/calccsharp/feature-interface.svg" alt="" width="43"><br><strong>Desktop interface</strong><br>Dark theme, animations, side menu and always-on-top mode.<br><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"></td>
  </tr>
</table>

## 🧮 Example calculation

<p align="center">
  <code>5*(2+3)</code> &nbsp; → &nbsp; <code>5*5</code> &nbsp; → &nbsp; <strong><code>25</code></strong>
</p>

The integrated panel shows the solution steps. This example illustrates the precedence of operations inside parentheses.

<details>
<summary><strong>🛠️ Run from source</strong></summary>

Requirements — Windows and .NET 10 SDK. Open a terminal in the repository root and run the following command.

```powershell
dotnet run --project Interface/Calculadora.Visual.csproj
```

</details>

<details>
<summary><strong>🚧 Roadmap</strong></summary>

- Unit converters.
- Scientific calculator.
- Other modes available in the side menu.

These features have not yet been implemented.

</details>

---

A personal project by [Daniel Ricarte](https://github.com/danielricartealmeida), created to practice C#, graphical interfaces and Git.

<p align="center"><em>Learning through practice, one calculation at a time.</em></p>
