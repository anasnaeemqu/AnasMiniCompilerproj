namespace MiniCompiler
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.codeBox = new System.Windows.Forms.RichTextBox();
            this.outputBox = new System.Windows.Forms.TextBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.btnOpen = new System.Windows.Forms.OpenFileDialog();
            this.btnSave = new System.Windows.Forms.SaveFileDialog();
            this.lexicalOutput = new System.Windows.Forms.RichTextBox();
            this.syntaxOutput = new System.Windows.Forms.RichTextBox();
            this.semanticOutput = new System.Windows.Forms.RichTextBox();
            this.label = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // codeBox
            // 
            this.codeBox.BackColor = System.Drawing.SystemColors.Info;
            this.codeBox.ForeColor = System.Drawing.SystemColors.InfoText;
            this.codeBox.Location = new System.Drawing.Point(30, 53);
            this.codeBox.Name = "codeBox";
            this.codeBox.Size = new System.Drawing.Size(366, 470);
            this.codeBox.TabIndex = 0;
            this.codeBox.Text = "";
            this.codeBox.TextChanged += new System.EventHandler(this.codeBox_TextChanged);
            // 
            // outputBox
            // 
            this.outputBox.BackColor = System.Drawing.SystemColors.Desktop;
            this.outputBox.ForeColor = System.Drawing.SystemColors.Info;
            this.outputBox.Location = new System.Drawing.Point(869, 27);
            this.outputBox.Multiline = true;
            this.outputBox.Name = "outputBox";
            this.outputBox.ReadOnly = true;
            this.outputBox.Size = new System.Drawing.Size(363, 216);
            this.outputBox.TabIndex = 1;
            this.outputBox.Text = "Output";
            // 
            // btnRun
            // 
            this.btnRun.Location = new System.Drawing.Point(512, 53);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(133, 36);
            this.btnRun.TabIndex = 2;
            this.btnRun.Text = "Compile";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1263, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // btnOpen
            // 
            this.btnOpen.FileName = "Openfile";
            // 
            // btnSave
            // 
            this.btnSave.FileOk += new System.ComponentModel.CancelEventHandler(this.btnSave_FileOk);
            // 
            // lexicalOutput
            // 
            this.lexicalOutput.Location = new System.Drawing.Point(422, 310);
            this.lexicalOutput.Name = "lexicalOutput";
            this.lexicalOutput.ReadOnly = true;
            this.lexicalOutput.Size = new System.Drawing.Size(223, 219);
            this.lexicalOutput.TabIndex = 4;
            this.lexicalOutput.Text = "";
            // 
            // syntaxOutput
            // 
            this.syntaxOutput.Location = new System.Drawing.Point(703, 310);
            this.syntaxOutput.Name = "syntaxOutput";
            this.syntaxOutput.ReadOnly = true;
            this.syntaxOutput.Size = new System.Drawing.Size(230, 219);
            this.syntaxOutput.TabIndex = 5;
            this.syntaxOutput.Text = "";
            // 
            // semanticOutput
            // 
            this.semanticOutput.Location = new System.Drawing.Point(996, 310);
            this.semanticOutput.Name = "semanticOutput";
            this.semanticOutput.ReadOnly = true;
            this.semanticOutput.Size = new System.Drawing.Size(236, 219);
            this.semanticOutput.TabIndex = 6;
            this.semanticOutput.Text = "";
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(418, 270);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(118, 20);
            this.label.TabIndex = 7;
            this.label.Text = "LexicalAnalyzer";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(699, 270);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "SyntaxAnalyzer";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(992, 270);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "SemanticAnalyzer";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "Input";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1263, 541);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label);
            this.Controls.Add(this.semanticOutput);
            this.Controls.Add(this.syntaxOutput);
            this.Controls.Add(this.lexicalOutput);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.outputBox);
            this.Controls.Add(this.codeBox);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox codeBox;
        private System.Windows.Forms.TextBox outputBox;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.OpenFileDialog btnOpen;
        private System.Windows.Forms.SaveFileDialog btnSave;
        private System.Windows.Forms.RichTextBox lexicalOutput;
        private System.Windows.Forms.RichTextBox syntaxOutput;
        private System.Windows.Forms.RichTextBox semanticOutput;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

