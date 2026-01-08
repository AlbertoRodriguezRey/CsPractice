namespace WinFormsApp
{
    partial class Form14Metodos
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
            label1 = new Label();
            lblResultado = new Label();
            btnDobleValor = new Button();
            btnDobleRef = new Button();
            btnObjetoRef = new Button();
            txtNumero = new TextBox();
            lblRaton = new Label();
            txtSoloNumeros = new Label();
            txtSoloLetras = new Label();
            txtNumeros = new TextBox();
            txtLetras = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 39);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 0;
            label1.Text = "Numero";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(31, 112);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(12, 20);
            lblResultado.TabIndex = 1;
            lblResultado.Text = ".";
            // 
            // btnDobleValor
            // 
            btnDobleValor.Location = new Point(31, 163);
            btnDobleValor.Name = "btnDobleValor";
            btnDobleValor.Size = new Size(99, 46);
            btnDobleValor.TabIndex = 2;
            btnDobleValor.Text = "Doble Valor";
            btnDobleValor.UseVisualStyleBackColor = true;
            btnDobleValor.Click += btnDobleValor_Click;
            // 
            // btnDobleRef
            // 
            btnDobleRef.Location = new Point(31, 215);
            btnDobleRef.Name = "btnDobleRef";
            btnDobleRef.Size = new Size(99, 63);
            btnDobleRef.TabIndex = 3;
            btnDobleRef.Text = "Doble Referencia";
            btnDobleRef.UseVisualStyleBackColor = true;
            btnDobleRef.Click += btnDobleRef_Click;
            // 
            // btnObjetoRef
            // 
            btnObjetoRef.Location = new Point(31, 284);
            btnObjetoRef.Name = "btnObjetoRef";
            btnObjetoRef.Size = new Size(99, 55);
            btnObjetoRef.TabIndex = 4;
            btnObjetoRef.Text = "Objeto Referencia";
            btnObjetoRef.UseVisualStyleBackColor = true;
            btnObjetoRef.Click += btnObjetoRef_Click;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(31, 62);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(100, 27);
            txtNumero.TabIndex = 5;
            // 
            // lblRaton
            // 
            lblRaton.BackColor = Color.FromArgb(128, 255, 128);
            lblRaton.Location = new Point(151, 163);
            lblRaton.Name = "lblRaton";
            lblRaton.Size = new Size(247, 176);
            lblRaton.TabIndex = 6;
            lblRaton.Text = "lblRaton";
            lblRaton.TextAlign = ContentAlignment.MiddleCenter;
            lblRaton.MouseMove += lblRaton_MouseMove;
            // 
            // txtSoloNumeros
            // 
            txtSoloNumeros.AutoSize = true;
            txtSoloNumeros.Location = new Point(207, 24);
            txtSoloNumeros.Name = "txtSoloNumeros";
            txtSoloNumeros.Size = new Size(100, 20);
            txtSoloNumeros.TabIndex = 7;
            txtSoloNumeros.Text = "Solo numeros";
            // 
            // txtSoloLetras
            // 
            txtSoloLetras.AutoSize = true;
            txtSoloLetras.Location = new Point(207, 79);
            txtSoloLetras.Name = "txtSoloLetras";
            txtSoloLetras.Size = new Size(79, 20);
            txtSoloLetras.TabIndex = 8;
            txtSoloLetras.Text = "Solo letras";
            // 
            // txtNumeros
            // 
            txtNumeros.Location = new Point(350, 21);
            txtNumeros.Name = "txtNumeros";
            txtNumeros.Size = new Size(100, 27);
            txtNumeros.TabIndex = 9;
            txtNumeros.KeyPress += txtNumeros_KeyPress;
            // 
            // txtLetras
            // 
            txtLetras.Location = new Point(350, 76);
            txtLetras.Name = "txtLetras";
            txtLetras.Size = new Size(100, 27);
            txtLetras.TabIndex = 10;
            txtLetras.KeyPress += txtLetras_KeyPress;
            // 
            // Form14Metodos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(547, 371);
            Controls.Add(txtLetras);
            Controls.Add(txtNumeros);
            Controls.Add(txtSoloLetras);
            Controls.Add(txtSoloNumeros);
            Controls.Add(lblRaton);
            Controls.Add(txtNumero);
            Controls.Add(btnObjetoRef);
            Controls.Add(btnDobleRef);
            Controls.Add(btnDobleValor);
            Controls.Add(lblResultado);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form14Metodos";
            Text = "Form14Metodos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblResultado;
        private Button btnDobleValor;
        private Button btnDobleRef;
        private Button btnObjetoRef;
        private TextBox txtNumero;
        private Label lblRaton;
        private Label txtSoloNumeros;
        private Label txtSoloLetras;
        private TextBox txtNumeros;
        private TextBox txtLetras;
    }
}