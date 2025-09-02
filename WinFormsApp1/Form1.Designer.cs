namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ButtonRock = new Button();
            ButtonScissors = new Button();
            buttonPaper = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // ButtonRock
            // 
            ButtonRock.BackColor = Color.FromArgb(255, 192, 192);
            ButtonRock.Location = new Point(200, 280);
            ButtonRock.Name = "ButtonRock";
            ButtonRock.Size = new Size(75, 23);
            ButtonRock.TabIndex = 0;
            ButtonRock.Text = "button1";
            ButtonRock.UseVisualStyleBackColor = false;
            ButtonRock.Click += button1_Click;
            // 
            // ButtonScissors
            // 
            ButtonScissors.BackColor = Color.FromArgb(192, 255, 192);
            ButtonScissors.Location = new Point(324, 280);
            ButtonScissors.Name = "ButtonScissors";
            ButtonScissors.Size = new Size(75, 23);
            ButtonScissors.TabIndex = 1;
            ButtonScissors.Text = "button2";
            ButtonScissors.UseVisualStyleBackColor = false;
            ButtonScissors.Click += button2_Click;
            // 
            // buttonPaper
            // 
            buttonPaper.BackColor = Color.FromArgb(192, 255, 255);
            buttonPaper.Location = new Point(457, 280);
            buttonPaper.Name = "buttonPaper";
            buttonPaper.Size = new Size(75, 23);
            buttonPaper.TabIndex = 2;
            buttonPaper.Text = "button3";
            buttonPaper.UseVisualStyleBackColor = false;
            buttonPaper.Click += button3_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(122, 48);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(582, 23);
            textBox1.TabIndex = 3;
            textBox1.TextAlign = HorizontalAlignment.Center;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox1);
            Controls.Add(buttonPaper);
            Controls.Add(ButtonScissors);
            Controls.Add(ButtonRock);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ButtonRock;
        private Button ButtonScissors;
        private Button buttonPaper;
        private TextBox textBox1;
    }
}
