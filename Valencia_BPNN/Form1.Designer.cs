namespace Valencia_BPNN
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
            this.input1 = new System.Windows.Forms.TextBox();
            this.input2 = new System.Windows.Forms.TextBox();
            this.output = new System.Windows.Forms.TextBox();
            this.createBPNN_btn = new System.Windows.Forms.Button();
            this.train_btn = new System.Windows.Forms.Button();
            this.test_btn = new System.Windows.Forms.Button();
            this.input3 = new System.Windows.Forms.TextBox();
            this.input4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // input1
            // 
            this.input1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.input1.Location = new System.Drawing.Point(96, 137);
            this.input1.Name = "input1";
            this.input1.Size = new System.Drawing.Size(308, 31);
            this.input1.TabIndex = 0;
            // 
            // input2
            // 
            this.input2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.input2.Location = new System.Drawing.Point(96, 208);
            this.input2.Name = "input2";
            this.input2.Size = new System.Drawing.Size(308, 31);
            this.input2.TabIndex = 1;
            // 
            // output
            // 
            this.output.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.output.Location = new System.Drawing.Point(478, 229);
            this.output.Name = "output";
            this.output.Size = new System.Drawing.Size(308, 38);
            this.output.TabIndex = 2;
            // 
            // createBPNN_btn
            // 
            this.createBPNN_btn.Location = new System.Drawing.Point(187, 466);
            this.createBPNN_btn.Name = "createBPNN_btn";
            this.createBPNN_btn.Size = new System.Drawing.Size(118, 52);
            this.createBPNN_btn.TabIndex = 3;
            this.createBPNN_btn.Text = "create BPNN";
            this.createBPNN_btn.UseVisualStyleBackColor = true;
            this.createBPNN_btn.Click += new System.EventHandler(this.createBPNN_btn_Click);
            // 
            // train_btn
            // 
            this.train_btn.Location = new System.Drawing.Point(386, 466);
            this.train_btn.Name = "train_btn";
            this.train_btn.Size = new System.Drawing.Size(118, 52);
            this.train_btn.TabIndex = 4;
            this.train_btn.Text = "train the Neural Net";
            this.train_btn.UseVisualStyleBackColor = true;
            this.train_btn.Click += new System.EventHandler(this.train_btn_Click);
            // 
            // test_btn
            // 
            this.test_btn.Location = new System.Drawing.Point(577, 466);
            this.test_btn.Name = "test_btn";
            this.test_btn.Size = new System.Drawing.Size(118, 52);
            this.test_btn.TabIndex = 5;
            this.test_btn.Text = "Test";
            this.test_btn.UseVisualStyleBackColor = true;
            this.test_btn.Click += new System.EventHandler(this.test_btn_Click);
            // 
            // input3
            // 
            this.input3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.input3.Location = new System.Drawing.Point(96, 276);
            this.input3.Name = "input3";
            this.input3.Size = new System.Drawing.Size(308, 31);
            this.input3.TabIndex = 6;
            // 
            // input4
            // 
            this.input4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.input4.Location = new System.Drawing.Point(96, 343);
            this.input4.Name = "input4";
            this.input4.Size = new System.Drawing.Size(308, 31);
            this.input4.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(934, 566);
            this.Controls.Add(this.input4);
            this.Controls.Add(this.input3);
            this.Controls.Add(this.test_btn);
            this.Controls.Add(this.train_btn);
            this.Controls.Add(this.createBPNN_btn);
            this.Controls.Add(this.output);
            this.Controls.Add(this.input2);
            this.Controls.Add(this.input1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox input1;
        private System.Windows.Forms.TextBox input2;
        private System.Windows.Forms.TextBox output;
        private System.Windows.Forms.Button createBPNN_btn;
        private System.Windows.Forms.Button train_btn;
        private System.Windows.Forms.Button test_btn;
        private System.Windows.Forms.TextBox input3;
        private System.Windows.Forms.TextBox input4;
    }
}

