namespace WinFormsApp
{
    partial class Form03DiaNacimiento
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
            txtDia = new TextBox();
            txtAño = new TextBox();
            txtMes = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnMostrarDia = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtDia
            // 
            txtDia.Location = new Point(86, 38);
            txtDia.Name = "txtDia";
            txtDia.Size = new Size(100, 23);
            txtDia.TabIndex = 0;
            // 
            // txtAño
            // 
            txtAño.Location = new Point(86, 126);
            txtAño.Name = "txtAño";
            txtAño.Size = new Size(100, 23);
            txtAño.TabIndex = 1;
            // 
            // txtMes
            // 
            txtMes.Location = new Point(86, 80);
            txtMes.Name = "txtMes";
            txtMes.Size = new Size(100, 23);
            txtMes.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 41);
            label1.Name = "label1";
            label1.Size = new Size(24, 15);
            label1.TabIndex = 3;
            label1.Text = "Dia";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 83);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 4;
            label2.Text = "Mes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 129);
            label3.Name = "label3";
            label3.Size = new Size(29, 15);
            label3.TabIndex = 5;
            label3.Text = "Año";
            // 
            // btnMostrarDia
            // 
            btnMostrarDia.Location = new Point(48, 173);
            btnMostrarDia.Name = "btnMostrarDia";
            btnMostrarDia.Size = new Size(95, 31);
            btnMostrarDia.TabIndex = 6;
            btnMostrarDia.Text = "Mostrar Dia";
            btnMostrarDia.UseVisualStyleBackColor = true;
            btnMostrarDia.Click += btnMostrarDia_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Blue;
            label4.Location = new Point(48, 232);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 7;
            // 
            // Form03DiaNacimiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(488, 403);
            Controls.Add(label4);
            Controls.Add(btnMostrarDia);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtMes);
            Controls.Add(txtAño);
            Controls.Add(txtDia);
            Name = "Form03DiaNacimiento";
            Text = "Form03DiaNacimiento";
            Load += Form03DiaNacimiento_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDia;
        private TextBox txtAño;
        private TextBox txtMes;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnMostrarDia;
        private Label label4;
    }
}