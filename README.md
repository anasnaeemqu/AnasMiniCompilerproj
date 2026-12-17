# Anas Mini Compiler

A small C-to-intermediate-code translator with a Windows Forms front end, written in C#. Paste C code into the left box, press **Compile**, and the right box shows the generated intermediate code (three-address style, with temporaries and labels).

Built as the Complex Engineering Problem for **CS4301 – Compiler Construction** (KIET). The target program is a C bubble sort.

![Main window](docs/ui-main-window.jpg)

## What it does

- Takes C source from a text box (`txtCode`) and processes it line by line
- Tracks declared variables in a symbol table (`int a, b;` registers each name, initialized to `0`)
- Translates `a = b + c;` into a temporary plus an assignment (`t1 = b + c`, then `a = t1`)
- Translates `while` loops into labels and conditional jumps (`if ... goto`, `goto`)
- Translates `return x;`
- Writes the result to the output box (`txtOutput`)

## Not supported yet

This is a line-based translator, not a full C compiler. It does not yet properly handle:

- `for` and `do { } while` loops
- `if` statements and nested blocks
- Arrays and array indexing (`c[i-1] > c[i]`)
- `printf` and preprocessor lines
- Expressions with more than one operator
- A real tokenizer or parser (it uses string splitting)

See the roadmap below.

## Screenshots

| Start of the program | Middle of the program | End of the program |
|---|---|---|
| ![](docs/ui-main-window.jpg) | ![](docs/ui-middle-of-program.jpg) | ![](docs/ui-end-of-program.jpg) |

## How the code is organized

| File | Responsibility |
|------|----------------|
| `Program.cs` | Entry point, launches `Form1` |
| `Form1.cs` | UI, `btnCompile_Click`, statement processing, label/temp generation |

Key pieces in `Form1.cs`:

- `symbolTable` (`Dictionary<string, string>`): declared variables
- `tempCount` / `labelCount`: counters for `t1, t2, ...` and `L1, L2, ...`
- `loopLabels` (`Stack<int>`): start labels of open loops
- `btnCompile_Click`: splits input into lines and dispatches on declarations, `return`, and `while`
- `ProcessStatement`: handles assignments, with or without a `+` operation

| Compile handler | While-loop handling | Statement processing |
|---|---|---|
| ![](docs/code-btncompile-click.jpg) | ![](docs/code-while-loop-handling.jpg) | ![](docs/code-process-statement.jpg) |

## Getting started

**Requirements:** Windows, Visual Studio 2022 with the *.NET desktop development* workload.

```bash
git clone https://github.com/anasnaeemqu/anasminicompilerproj.git
```

Open the `.sln` file in Visual Studio and press `F5`. Paste a C program into the left box and click **Compile**.

## Roadmap

- [ ] Handle `for`, `do-while`, and `if`
- [ ] Support arrays and multi-operator expressions
- [ ] Replace string splitting with a lexer and recursive-descent parser
- [ ] Split `Form1.cs` into `Lexer`, `Parser`, and `CodeGenerator` classes
- [ ] Add line and column numbers to error messages

## Author

**Muhammad Anas Naeem**, Software Engineering, PAF-KIET
GitHub: [@anasnaeemqu](https://github.com/anasnaeemqu)
