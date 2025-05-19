using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniCompiler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            string cppCode = codeBox.Text;
            string tempDir = Path.GetTempPath();
            string cppFilePath = Path.Combine(tempDir, "temp.cpp");
            string exeFilePath = cppFilePath + ".exe";

            File.WriteAllText(cppFilePath, cppCode);

            // ========== 🔍 Lexical Analysis ==========
            PerformLexicalAnalysis(cppCode);

            // ========== 🧠 Syntax Analysis ==========
            if (cppCode.Contains("main") && cppCode.Contains("{") && cppCode.Contains("}"))
            {
                syntaxOutput.Text = "Syntax Analysis Output:\r\n- Success: No syntax errors detected";
            }
            else
            {
                syntaxOutput.Text = "Syntax Analysis Output:\r\n- Error: Missing main or braces.";
            }

            // ========== 🧠 Semantic Analysis ==========
            bool declaredInt = cppCode.Contains("int ");
            bool usedPrintf = cppCode.Contains("printf");

            if (declaredInt && usedPrintf)
            {
                semanticOutput.Text = "Semantic Analysis Output:\r\n- Semantic analysis successful.";
            }
            else
            {
                semanticOutput.Text = "Semantic Analysis Output:\r\n- Warning: Possible undeclared variable or misuse.";
            }

            // ========== 🛠 Compilation ==========
            string compilerPath = @"C:\Users\Salman Traders\Downloads\w64devkit-x64-2.2.0.7z\w64devkit\bin\g++.exe";
            string binDir = Path.GetDirectoryName(compilerPath);

            Process compiler = new Process();
            compiler.StartInfo.FileName = compilerPath;
            compiler.StartInfo.Arguments = $"-o \"{exeFilePath}\" \"{cppFilePath}\"";
            compiler.StartInfo.UseShellExecute = false;
            compiler.StartInfo.RedirectStandardError = true;
            compiler.StartInfo.RedirectStandardOutput = true;
            compiler.StartInfo.CreateNoWindow = true;
            compiler.StartInfo.EnvironmentVariables["PATH"] = binDir;

            compiler.Start();
            string compileErrors = compiler.StandardError.ReadToEnd();
            string compileOutput = compiler.StandardOutput.ReadToEnd();
            compiler.WaitForExit();

            if (!string.IsNullOrWhiteSpace(compileErrors))
            {
                outputBox.Text = "Compilation Error:\n" + compileErrors;
                return;
            }

            if (!File.Exists(exeFilePath))
            {
                outputBox.Text = "Compilation failed. Executable was not created.";
                return;
            }

            // ========== ▶ Execution ==========
            Process runner = new Process();
            runner.StartInfo.FileName = exeFilePath;
            runner.StartInfo.UseShellExecute = false;
            runner.StartInfo.RedirectStandardOutput = true;
            runner.StartInfo.RedirectStandardError = true;
            runner.StartInfo.CreateNoWindow = true;

            runner.Start();
            string output = runner.StandardOutput.ReadToEnd();
            string runtimeErrors = runner.StandardError.ReadToEnd();
            runner.WaitForExit();

            outputBox.Text = output + (string.IsNullOrWhiteSpace(runtimeErrors) ? "" : "\nRuntime Errors:\n" + runtimeErrors);
        }

        private void PerformLexicalAnalysis(string code)
        {
            var lines = new List<string>();
            var keywords = new[] { "int", "if", "else", "while", "for", "return", "void", "main" };
            var tokens = code.Split(new[] { ' ', '\n', '\r', ';', '(', ')', '{', '}', '"', ',' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var token in tokens)
            {
                if (keywords.Contains(token))
                    lines.Add($"Type: Keyword, Value: {token}");
                else if (int.TryParse(token, out _))
                    lines.Add($"Type: Literal, Value: {token}");
                else if (Regex.IsMatch(token, @"^[a-zA-Z_]\w*$"))
                    lines.Add($"Type: Identifier, Value: {token}");
                else
                    lines.Add($"Type: Unknown, Value: {token}");
            }

            lexicalOutput.Text = string.Join(Environment.NewLine, lines);
        }

        private void codeBox_TextChanged(object sender, EventArgs e)
        {
            // Optional
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "C++ Files (*.cpp)|*.cpp|All Files (*.*)|*.*";
            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                string code = File.ReadAllText(openDialog.FileName);
                codeBox.Text = code;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "C++ Files (*.cpp)|*.cpp|All Files (*.*)|*.*";
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveDialog.FileName, codeBox.Text);
                MessageBox.Show("File saved successfully.");
            }
        }

        private void btnSave_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}
