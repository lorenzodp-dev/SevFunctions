namespace SevFunctions
{
    partial class MainForm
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
            lblName = new Label();
            btnClickCounter = new Button();
            btnCalc = new Button();
            btnTimer = new Button();
            lblIntro = new Label();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.Dock = DockStyle.Top;
            lblName.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(0, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(800, 53);
            lblName.TabIndex = 0;
            lblName.Text = "Welcome!";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClickCounter
            // 
            btnClickCounter.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClickCounter.Location = new Point(79, 109);
            btnClickCounter.Name = "btnClickCounter";
            btnClickCounter.Size = new Size(121, 68);
            btnClickCounter.TabIndex = 1;
            btnClickCounter.Text = "Click Counter";
            btnClickCounter.UseVisualStyleBackColor = true;
            btnClickCounter.Click += btnClickCounter_Click;
            // 
            // btnCalc
            // 
            btnCalc.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalc.Location = new Point(337, 109);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(121, 68);
            btnCalc.TabIndex = 2;
            btnCalc.Text = "Calculator";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnTimer
            // 
            btnTimer.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTimer.Location = new Point(587, 109);
            btnTimer.Name = "btnTimer";
            btnTimer.Size = new Size(121, 68);
            btnTimer.TabIndex = 3;
            btnTimer.Text = "Timer";
            btnTimer.UseVisualStyleBackColor = true;
            btnTimer.Click += btnTimer_Click;
            // 
            // lblIntro
            // 
            lblIntro.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIntro.Location = new Point(149, 306);
            lblIntro.Name = "lblIntro";
            lblIntro.Size = new Size(526, 69);
            lblIntro.TabIndex = 4;
            lblIntro.Text = "This is a basic app, created to study and improve programming logic and C# knowledge";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblIntro);
            Controls.Add(btnTimer);
            Controls.Add(btnCalc);
            Controls.Add(btnClickCounter);
            Controls.Add(lblName);
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Label lblName;
        private Button btnClickCounter;
        private Button btnCalc;
        private Button btnTimer;
        private Label lblIntro;
    }
}
