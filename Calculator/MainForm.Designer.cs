namespace Calculator
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            lblResult = new Label();
            btnPlus = new Button();
            btnMinus = new Button();
            btnMultiply = new Button();
            btnDivide = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // txtNum1
            // 
            txtNum1.Font = new Font("Segoe UI", 14F);
            txtNum1.Location = new Point(50, 40);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(150, 32);
            txtNum1.TabIndex = 0;
            txtNum1.TextChanged += txtNum1_TextChanged;
            // 
            // txtNum2
            // 
            txtNum2.Font = new Font("Segoe UI", 14F);
            txtNum2.Location = new Point(250, 40);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(150, 32);
            txtNum2.TabIndex = 1;
            // 
            // lblResult
            // 
            lblResult.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblResult.Location = new Point(420, 40);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(200, 32);
            lblResult.TabIndex = 2;
            lblResult.Text = "Результат:";
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPlus
            // 
            btnPlus.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnPlus.Location = new Point(50, 120);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(80, 50);
            btnPlus.TabIndex = 3;
            btnPlus.Text = "+";
            btnPlus.Click += btnPlus_Click;
            // 
            // btnMinus
            // 
            btnMinus.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnMinus.Location = new Point(150, 120);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(80, 50);
            btnMinus.TabIndex = 4;
            btnMinus.Text = "-";
            btnMinus.Click += btnMinus_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnMultiply.Location = new Point(250, 120);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(80, 50);
            btnMultiply.TabIndex = 5;
            btnMultiply.Text = "*";
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btnDivide
            // 
            btnDivide.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDivide.Location = new Point(350, 120);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(80, 50);
            btnDivide.TabIndex = 6;
            btnDivide.Text = "/";
            btnDivide.Click += btnDivide_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClear.Location = new Point(450, 120);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 50);
            btnClear.TabIndex = 7;
            btnClear.Text = "C";
            btnClear.Click += btnClear_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 250);
            Controls.Add(txtNum1);
            Controls.Add(txtNum2);
            Controls.Add(lblResult);
            Controls.Add(btnPlus);
            Controls.Add(btnMinus);
            Controls.Add(btnMultiply);
            Controls.Add(btnDivide);
            Controls.Add(btnClear);
            Name = "MainForm";
            Text = "Калькулятор";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNum1;
        private TextBox txtNum2;
        private Label lblResult;
        private Button btnPlus;
        private Button btnMinus;
        private Button btnMultiply;
        private Button btnDivide;
        private Button btnClear;
    }
}
