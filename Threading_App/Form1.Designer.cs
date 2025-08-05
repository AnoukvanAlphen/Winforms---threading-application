namespace Threading_App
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
            this.lblCount = new System.Windows.Forms.Label();
            this.btnCount = new System.Windows.Forms.Button();
            this.btnAlphabet = new System.Windows.Forms.Button();
            this.lblAlphabet = new System.Windows.Forms.Label();
            this.btnCount2 = new System.Windows.Forms.Button();
            this.lblCount2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(177, 169);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 20);
            this.lblCount.TabIndex = 0;
            // 
            // btnCount
            // 
            this.btnCount.Location = new System.Drawing.Point(153, 92);
            this.btnCount.Name = "btnCount";
            this.btnCount.Size = new System.Drawing.Size(133, 54);
            this.btnCount.TabIndex = 1;
            this.btnCount.Text = "Click to count";
            this.btnCount.UseVisualStyleBackColor = true;
            this.btnCount.Click += new System.EventHandler(this.btnCount_Click);
            // 
            // btnAlphabet
            // 
            this.btnAlphabet.Location = new System.Drawing.Point(447, 92);
            this.btnAlphabet.Name = "btnAlphabet";
            this.btnAlphabet.Size = new System.Drawing.Size(134, 54);
            this.btnAlphabet.TabIndex = 2;
            this.btnAlphabet.Text = "click to show alphabet";
            this.btnAlphabet.UseVisualStyleBackColor = true;
            this.btnAlphabet.Click += new System.EventHandler(this.btnAlphabet_Click);
            // 
            // lblAlphabet
            // 
            this.lblAlphabet.AutoSize = true;
            this.lblAlphabet.Location = new System.Drawing.Point(443, 179);
            this.lblAlphabet.Name = "lblAlphabet";
            this.lblAlphabet.Size = new System.Drawing.Size(0, 20);
            this.lblAlphabet.TabIndex = 3;
            // 
            // btnCount2
            // 
            this.btnCount2.Location = new System.Drawing.Point(162, 257);
            this.btnCount2.Name = "btnCount2";
            this.btnCount2.Size = new System.Drawing.Size(83, 35);
            this.btnCount2.TabIndex = 4;
            this.btnCount2.Text = "Click to count";
            this.btnCount2.UseVisualStyleBackColor = true;
            this.btnCount2.Click += new System.EventHandler(this.btnCount2_Click);
            // 
            // lblCount2
            // 
            this.lblCount2.AutoSize = true;
            this.lblCount2.Location = new System.Drawing.Point(162, 322);
            this.lblCount2.Name = "lblCount2";
            this.lblCount2.Size = new System.Drawing.Size(0, 20);
            this.lblCount2.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblCount2);
            this.Controls.Add(this.btnCount2);
            this.Controls.Add(this.lblAlphabet);
            this.Controls.Add(this.btnAlphabet);
            this.Controls.Add(this.btnCount);
            this.Controls.Add(this.lblCount);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnCount;
        private System.Windows.Forms.Button btnAlphabet;
        private System.Windows.Forms.Label lblAlphabet;
        private System.Windows.Forms.Button btnCount2;
        private System.Windows.Forms.Label lblCount2;
    }
}

