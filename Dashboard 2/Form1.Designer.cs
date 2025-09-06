namespace Dashboard_2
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
            Pizza = new LiveCharts.WinForms.PieChart();
            Cartesiano = new LiveCharts.WinForms.CartesianChart();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            SuspendLayout();
            // 
            // Pizza
            // 
            Pizza.Location = new Point(814, 152);
            Pizza.Name = "Pizza";
            Pizza.Size = new Size(493, 413);
            Pizza.TabIndex = 0;
            Pizza.Text = "pieChart1";
            // 
            // Cartesiano
            // 
            Cartesiano.Location = new Point(1, 12);
            Cartesiano.Name = "Cartesiano";
            Cartesiano.Size = new Size(773, 553);
            Cartesiano.TabIndex = 1;
            Cartesiano.Text = "cartesianChart1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(143, 586);
            label1.Name = "label1";
            label1.Size = new Size(151, 15);
            label1.TabIndex = 2;
            label1.Text = "Cidade com maior volume:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(292, 586);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 3;
            label2.Text = "Porto Velho";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(143, 601);
            label3.Name = "label3";
            label3.Size = new Size(136, 15);
            label3.TabIndex = 4;
            label3.Text = "Consumo total em 2025:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(285, 601);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 5;
            label4.Text = "4.630";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(949, 586);
            label5.Name = "label5";
            label5.Size = new Size(121, 15);
            label5.TabIndex = 6;
            label5.Text = "Sorvete mais popular:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1079, 586);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 7;
            label6.Text = "Chocolate";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(949, 601);
            label7.Name = "label7";
            label7.Size = new Size(168, 15);
            label7.TabIndex = 8;
            label7.Text = "Total de pessoas entrevistadas:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(1123, 601);
            label8.Name = "label8";
            label8.Size = new Size(31, 15);
            label8.TabIndex = 9;
            label8.Text = "1000";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(783, 62);
            label9.Name = "label9";
            label9.Size = new Size(524, 21);
            label9.TabIndex = 10;
            label9.Text = " Preferência de Sabores de Sorvete entre Jovens de Ji-Paraná (2025)";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1342, 650);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Cartesiano);
            Controls.Add(Pizza);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LiveCharts.WinForms.PieChart Pizza;
        private LiveCharts.WinForms.CartesianChart Cartesiano;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
    }
}
