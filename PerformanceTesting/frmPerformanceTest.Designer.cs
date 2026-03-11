namespace PerformanceTesting
{
    partial class frmPerformanceTest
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
            txtArraySize = new TextBox();
            btnRunTest = new Button();
            lblFillTime = new Label();
            lblSortTime = new Label();
            lblStatus = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtArraySize
            // 
            txtArraySize.Location = new Point(292, 87);
            txtArraySize.Name = "txtArraySize";
            txtArraySize.Size = new Size(150, 31);
            txtArraySize.TabIndex = 0;
            // 
            // btnRunTest
            // 
            btnRunTest.Location = new Point(147, 172);
            btnRunTest.Name = "btnRunTest";
            btnRunTest.Size = new Size(206, 34);
            btnRunTest.TabIndex = 1;
            btnRunTest.Text = "Run Performance Test";
            btnRunTest.UseVisualStyleBackColor = true;
            btnRunTest.Click += btnRunTest_Click;
            // 
            // lblFillTime
            // 
            lblFillTime.AutoSize = true;
            lblFillTime.Location = new Point(147, 237);
            lblFillTime.Name = "lblFillTime";
            lblFillTime.Size = new Size(80, 25);
            lblFillTime.TabIndex = 2;
            lblFillTime.Text = "Fill Time:";
            // 
            // lblSortTime
            // 
            lblSortTime.AutoSize = true;
            lblSortTime.Location = new Point(147, 295);
            lblSortTime.Name = "lblSortTime";
            lblSortTime.Size = new Size(92, 25);
            lblSortTime.TabIndex = 3;
            lblSortTime.Text = "Sort Time:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(147, 351);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(64, 25);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(147, 93);
            label1.Name = "label1";
            label1.Size = new Size(139, 25);
            label1.TabIndex = 5;
            label1.Text = "Enter Array Size:";
            // 
            // frmPerformanceTest
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(lblStatus);
            Controls.Add(lblSortTime);
            Controls.Add(lblFillTime);
            Controls.Add(btnRunTest);
            Controls.Add(txtArraySize);
            Name = "frmPerformanceTest";
            Text = "Array Performance Tester";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtArraySize;
        private Button btnRunTest;
        private Label lblFillTime;
        private Label lblSortTime;
        private Label lblStatus;
        private Label label1;
    }
}
