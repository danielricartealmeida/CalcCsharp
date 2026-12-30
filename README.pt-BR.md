<p align="center"><a href="README.md"><img src="assets/calccsharp/lang-en.svg" alt="English"></a> <a href="README.pt-BR.md"><img src="assets/calccsharp/lang-pt-active.svg" alt="Português"></a></p>

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/calccsharp/header-dark.svg">
    <img src="assets/calccsharp/header-light.svg" alt="CalcCSharp — C# · WPF · .NET 10" width="100%">
  </picture>
</p>

<p align="center"><strong>Calculadora para Windows desenvolvida em C# e WPF como projeto de aprendizado.</strong></p>
<p align="center">Começou no console e evoluiu para uma interface gráfica com interpretador de expressões e resolução passo a passo.</p>

<p align="center">
  <a href="https://github.com/danielricartealmeida/CalcCsharp/releases/latest"><img src="assets/calccsharp/download-pt.svg" alt="Baixar para Windows — v1.0 estável" width="275"></a>
</p>

Na página da release, abra **Assets**, baixe o executável publicado e abra-o.

<p align="center"><img src="assets/calccsharp/csharp.svg" alt="C#" height="28"> <img src="assets/calccsharp/dotnet.svg" alt=".NET" height="28"> <img src="assets/calccsharp/wpf.svg" alt="WPF" height="28"> <img src="assets/calccsharp/windows.svg" alt="Windows" height="28"></p>

## ✨ Funcionalidades

<table width="100%">
  <tr>
    <td width="50%" align="center" valign="middle"><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"><br><img src="assets/calccsharp/feature-arithmetic.svg" alt="" width="43"><br><strong>Aritmética</strong><br>Operações básicas, porcentagem, quadrado, raiz e inverso.<br><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"></td>
    <td width="50%" align="center" valign="middle"><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"><br><img src="assets/calccsharp/feature-expression.svg" alt="" width="43"><br><strong>Expressões matemáticas</strong><br>Parênteses, números negativos e decimais.<br><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"></td>
  </tr>
  <tr>
    <td width="50%" align="center" valign="middle"><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"><br><img src="assets/calccsharp/feature-steps.svg" alt="" width="43"><br><strong>Resolução passo a passo</strong><br>Painel integrado com as etapas do cálculo.<br><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"></td>
    <td width="50%" align="center" valign="middle"><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"><br><img src="assets/calccsharp/feature-interface.svg" alt="" width="43"><br><strong>Interface desktop</strong><br>Tema escuro, animações, menu lateral e opção de manter a janela no topo.<br><img src="assets/calccsharp/card-width.svg" alt="" width="400" height="1"></td>
  </tr>
</table>

## 🧮 Exemplo de cálculo

<p align="center">
  <code>5*(2+3)</code> &nbsp; → &nbsp; <code>5*5</code> &nbsp; → &nbsp; <strong><code>25</code></strong>
</p>

O painel integrado mostra as etapas da resolução. O exemplo ilustra a precedência das operações entre parênteses.

<details>
<summary><strong>🛠️ Executar a partir do código-fonte</strong></summary>

Requisitos — Windows e SDK .NET 10. Abra o terminal na pasta raiz do projeto e execute.

```powershell
dotnet run --project Interface/Calculadora.Visual.csproj
```

</details>

<details>
<summary><strong>🚧 Próximas etapas</strong></summary>

- Conversores de unidades.
- Calculadora científica.
- Outros modos do menu.

Esses recursos ainda não foram implementados.

</details>

---

Projeto pessoal de [Daniel Ricarte](https://github.com/danielricartealmeida), criado para praticar C#, interfaces gráficas e Git.

<p align="center"><em>Aprendendo na prática, um cálculo de cada vez.</em></p>