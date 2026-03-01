namespace CurrencyConverterApp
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.amountInput = new System.Windows.Forms.TextBox();
            this.curFromInput = new System.Windows.Forms.ComboBox();
            this.curToInput = new System.Windows.Forms.ComboBox();
            this.convertedAmountDisplay = new System.Windows.Forms.Label();
            this.curToDisplay = new System.Windows.Forms.Label();
            this.curFromDisplay = new System.Windows.Forms.Label();
            this.amountDisplay = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.curToInput);
            this.groupBox1.Controls.Add(this.curFromInput);
            this.groupBox1.Controls.Add(this.amountInput);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(288, 182);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Input";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.convertedAmountDisplay);
            this.groupBox2.Controls.Add(this.curToDisplay);
            this.groupBox2.Controls.Add(this.curFromDisplay);
            this.groupBox2.Controls.Add(this.amountDisplay);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(12, 209);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(293, 168);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Output";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Amount: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "Currency From:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "Currency To: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 21);
            this.label4.TabIndex = 5;
            this.label4.Text = "Currency To: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 58);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(121, 21);
            this.label5.TabIndex = 4;
            this.label5.Text = "Currency From:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 21);
            this.label6.TabIndex = 3;
            this.label6.Text = "Amount: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 124);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(158, 21);
            this.label7.TabIndex = 6;
            this.label7.Text = "Converted Amount: ";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(10, 132);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(272, 35);
            this.button1.TabIndex = 3;
            this.button1.Text = "Convert";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // amountInput
            // 
            this.amountInput.Location = new System.Drawing.Point(143, 33);
            this.amountInput.Name = "amountInput";
            this.amountInput.Size = new System.Drawing.Size(139, 29);
            this.amountInput.TabIndex = 4;
            // 
            // curFromInput
            // 
            this.curFromInput.FormattingEnabled = true;
            this.curFromInput.Items.AddRange(new object[] {
            "PHP",
            "USD",
            "CAN",
            "EUR"});
            this.curFromInput.Location = new System.Drawing.Point(143, 65);
            this.curFromInput.Name = "curFromInput";
            this.curFromInput.Size = new System.Drawing.Size(139, 29);
            this.curFromInput.TabIndex = 5;
            this.curFromInput.SelectedIndexChanged += new System.EventHandler(this.curFromInput_SelectedIndexChanged);
            // 
            // curToInput
            // 
            this.curToInput.FormattingEnabled = true;
            this.curToInput.Location = new System.Drawing.Point(143, 97);
            this.curToInput.Name = "curToInput";
            this.curToInput.Size = new System.Drawing.Size(139, 29);
            this.curToInput.TabIndex = 6;
            this.curToInput.SelectedIndexChanged += new System.EventHandler(this.curToInput_SelectedIndexChanged);
            // 
            // convertedAmountDisplay
            // 
            this.convertedAmountDisplay.AutoSize = true;
            this.convertedAmountDisplay.Location = new System.Drawing.Point(170, 124);
            this.convertedAmountDisplay.Name = "convertedAmountDisplay";
            this.convertedAmountDisplay.Size = new System.Drawing.Size(0, 21);
            this.convertedAmountDisplay.TabIndex = 10;
            // 
            // curToDisplay
            // 
            this.curToDisplay.AutoSize = true;
            this.curToDisplay.Location = new System.Drawing.Point(170, 91);
            this.curToDisplay.Name = "curToDisplay";
            this.curToDisplay.Size = new System.Drawing.Size(0, 21);
            this.curToDisplay.TabIndex = 9;
            // 
            // curFromDisplay
            // 
            this.curFromDisplay.AutoSize = true;
            this.curFromDisplay.Location = new System.Drawing.Point(170, 58);
            this.curFromDisplay.Name = "curFromDisplay";
            this.curFromDisplay.Size = new System.Drawing.Size(0, 21);
            this.curFromDisplay.TabIndex = 8;
            // 
            // amountDisplay
            // 
            this.amountDisplay.AutoSize = true;
            this.amountDisplay.Location = new System.Drawing.Point(170, 25);
            this.amountDisplay.Name = "amountDisplay";
            this.amountDisplay.Size = new System.Drawing.Size(0, 21);
            this.amountDisplay.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(312, 389);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Simple Currency Converter App";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox curToInput;
        private System.Windows.Forms.ComboBox curFromInput;
        private System.Windows.Forms.TextBox amountInput;
        private System.Windows.Forms.Label convertedAmountDisplay;
        private System.Windows.Forms.Label curToDisplay;
        private System.Windows.Forms.Label curFromDisplay;
        private System.Windows.Forms.Label amountDisplay;
    }
}

