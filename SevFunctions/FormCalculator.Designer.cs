namespace SevFunctions
{
    partial class FormCalculator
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
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            toolStripTextBox1 = new ToolStripTextBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            lblOp = new Label();
            lblResult = new Label();
            lblTitleCalc = new Label();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { toolStripTextBox1 });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(161, 29);
            // 
            // toolStripTextBox1
            // 
            toolStripTextBox1.Name = "toolStripTextBox1";
            toolStripTextBox1.Size = new Size(100, 23);
            // 
            // textBox1
            // 
            textBox1.Location = new Point(137, 128);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(155, 23);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(484, 128);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(167, 23);
            textBox2.TabIndex = 2;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(362, 128);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(56, 23);
            comboBox1.TabIndex = 3;
            // 
            // lblOp
            // 
            lblOp.AutoSize = true;
            lblOp.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOp.Location = new Point(351, 88);
            lblOp.Name = "lblOp";
            lblOp.Size = new Size(76, 20);
            lblOp.TabIndex = 5;
            lblOp.Text = "Operation";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(376, 265);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(29, 40);
            lblResult.TabIndex = 6;
            lblResult.Text = "-";
            // 
            // lblTitleCalc
            // 
            lblTitleCalc.Dock = DockStyle.Top;
            lblTitleCalc.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitleCalc.Location = new Point(0, 0);
            lblTitleCalc.Name = "lblTitleCalc";
            lblTitleCalc.Size = new Size(800, 88);
            lblTitleCalc.TabIndex = 7;
            lblTitleCalc.Text = "Calculator";
            lblTitleCalc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormCalculator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTitleCalc);
            Controls.Add(lblResult);
            Controls.Add(lblOp);
            Controls.Add(comboBox1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "FormCalculator";
            Text = "FormCalculator";
            contextMenuStrip1.ResumeLayout(false);
            contextMenuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private ToolStripTextBox toolStripTextBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private ComboBox comboBox1;
        private Label lblOp;
        private Label lblResult;
        private Label lblTitleCalc;
    }
}