namespace bproje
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
            radioA = new RadioButton();
            radioB = new RadioButton();
            radioC = new RadioButton();
            btnOyVer = new Button();
            progressA = new ProgressBar();
            progressB = new ProgressBar();
            progressC = new ProgressBar();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // radioA
            // 
            radioA.AutoSize = true;
            radioA.Location = new Point(184, 164);
            radioA.Name = "radioA";
            radioA.Size = new Size(51, 19);
            radioA.TabIndex = 0;
            radioA.TabStop = true;
            radioA.Text = "Mavi";
            radioA.UseVisualStyleBackColor = true;
            // 
            // radioB
            // 
            radioB.AutoSize = true;
            radioB.Location = new Point(365, 164);
            radioB.Name = "radioB";
            radioB.Size = new Size(61, 19);
            radioB.TabIndex = 1;
            radioB.TabStop = true;
            radioB.Text = "Kırmızı";
            radioB.UseVisualStyleBackColor = true;
            // 
            // radioC
            // 
            radioC.AutoSize = true;
            radioC.Location = new Point(530, 164);
            radioC.Name = "radioC";
            radioC.Size = new Size(48, 19);
            radioC.TabIndex = 2;
            radioC.TabStop = true;
            radioC.Text = "Yeşil";
            radioC.UseVisualStyleBackColor = true;
            // 
            // btnOyVer
            // 
            btnOyVer.Location = new Point(365, 232);
            btnOyVer.Name = "btnOyVer";
            btnOyVer.Size = new Size(75, 23);
            btnOyVer.TabIndex = 3;
            btnOyVer.Text = "Oy Ver";
            btnOyVer.UseVisualStyleBackColor = true;
            btnOyVer.Click += btnOyVer_Click;
            // 
            // progressA
            // 
            progressA.Location = new Point(136, 323);
            progressA.Name = "progressA";
            progressA.Size = new Size(100, 23);
            progressA.TabIndex = 4;
            // 
            // progressB
            // 
            progressB.Location = new Point(344, 323);
            progressB.Name = "progressB";
            progressB.Size = new Size(100, 23);
            progressB.TabIndex = 5;
            // 
            // progressC
            // 
            progressC.Location = new Point(564, 323);
            progressC.Name = "progressC";
            progressC.Size = new Size(100, 23);
            progressC.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(350, 54);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 7;
            label1.Text = "En Sevdiğin Renk ?";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(165, 298);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 8;
            label2.Text = "Mavi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(375, 298);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 9;
            label3.Text = "Kırmızı";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(597, 298);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 10;
            label4.Text = "Yeşil";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(progressC);
            Controls.Add(progressB);
            Controls.Add(progressA);
            Controls.Add(btnOyVer);
            Controls.Add(radioC);
            Controls.Add(radioB);
            Controls.Add(radioA);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton radioA;
        private RadioButton radioB;
        private RadioButton radioC;
        private Button btnOyVer;
        private ProgressBar progressA;
        private ProgressBar progressB;
        private ProgressBar progressC;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
