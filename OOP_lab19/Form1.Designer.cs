namespace OOP_lab19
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
            this.buttCount = new System.Windows.Forms.Button();
            this.txtShow = new System.Windows.Forms.RichTextBox();
            this.lblChar = new System.Windows.Forms.Label();
            this.txtChar = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // buttCount
            // 
            this.buttCount.Location = new System.Drawing.Point(309, 358);
            this.buttCount.Name = "buttCount";
            this.buttCount.Size = new System.Drawing.Size(157, 62);
            this.buttCount.TabIndex = 0;
            this.buttCount.Text = "Підрахувати кільксть однакових символів";
            this.buttCount.UseVisualStyleBackColor = true;
            this.buttCount.Click += new System.EventHandler(this.buttCount_Click);
            // 
            // txtShow
            // 
            this.txtShow.Location = new System.Drawing.Point(100, 110);
            this.txtShow.Name = "txtShow";
            this.txtShow.Size = new System.Drawing.Size(573, 213);
            this.txtShow.TabIndex = 1;
            this.txtShow.Text = "";
            // 
            // lblChar
            // 
            this.lblChar.AutoSize = true;
            this.lblChar.Location = new System.Drawing.Point(50, 41);
            this.lblChar.Name = "lblChar";
            this.lblChar.Size = new System.Drawing.Size(227, 16);
            this.lblChar.TabIndex = 2;
            this.lblChar.Text = "Введіть рядок довільних символів";
            // 
            // txtChar
            // 
            this.txtChar.Location = new System.Drawing.Point(324, 41);
            this.txtChar.Name = "txtChar";
            this.txtChar.Size = new System.Drawing.Size(349, 22);
            this.txtChar.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtChar);
            this.Controls.Add(this.lblChar);
            this.Controls.Add(this.txtShow);
            this.Controls.Add(this.buttCount);
            this.Name = "Form1";
            this.Text = "Лабораторна робота 19, варіант 6";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttCount;
        private System.Windows.Forms.RichTextBox txtShow;
        private System.Windows.Forms.Label lblChar;
        private System.Windows.Forms.TextBox txtChar;
    }
}

