namespace WinFormsApp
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
            btnCambiarColor = new Button();
            txtRojo = new TextBox();
            txtVerde = new TextBox();
            txtAzul = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnCambiarPosicion = new Button();
            label4 = new Label();
            label5 = new Label();
            txtX = new TextBox();
            txtY = new TextBox();
            SuspendLayout();
            // 
            // btnCambiarColor
            // 
            btnCambiarColor.Location = new Point(46, 245);
            btnCambiarColor.Name = "btnCambiarColor";
            btnCambiarColor.Size = new Size(117, 44);
            btnCambiarColor.TabIndex = 0;
            btnCambiarColor.Text = "Cambiar Fondo";
            btnCambiarColor.UseVisualStyleBackColor = true;
            btnCambiarColor.Click += btnCambiarColor_Click;
            // 
            // txtRojo
            // 
            txtRojo.Location = new Point(112, 70);
            txtRojo.Name = "txtRojo";
            txtRojo.Size = new Size(100, 23);
            txtRojo.TabIndex = 1;
            // 
            // txtVerde
            // 
            txtVerde.Location = new Point(112, 124);
            txtVerde.Name = "txtVerde";
            txtVerde.Size = new Size(100, 23);
            txtVerde.TabIndex = 2;
            // 
            // txtAzul
            // 
            txtAzul.Location = new Point(112, 184);
            txtAzul.Name = "txtAzul";
            txtAzul.Size = new Size(100, 23);
            txtAzul.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 73);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 4;
            label1.Text = "Rojo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 127);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 5;
            label2.Text = "Verde";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 187);
            label3.Name = "label3";
            label3.Size = new Size(30, 15);
            label3.TabIndex = 6;
            label3.Text = "Azul";
            // 
            // btnCambiarPosicion
            // 
            btnCambiarPosicion.Location = new Point(374, 187);
            btnCambiarPosicion.Name = "btnCambiarPosicion";
            btnCambiarPosicion.Size = new Size(117, 44);
            btnCambiarPosicion.TabIndex = 7;
            btnCambiarPosicion.Text = "Cambiar posicion";
            btnCambiarPosicion.UseVisualStyleBackColor = true;
            btnCambiarPosicion.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(374, 68);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 8;
            label4.Text = "Posicion X";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(374, 124);
            label5.Name = "label5";
            label5.Size = new Size(62, 15);
            label5.TabIndex = 9;
            label5.Text = "Posicion Y";
            // 
            // txtX
            // 
            txtX.Location = new Point(374, 86);
            txtX.Name = "txtX";
            txtX.Size = new Size(117, 23);
            txtX.TabIndex = 10;
            // 
            // txtY
            // 
            txtY.Location = new Point(374, 142);
            txtY.Name = "txtY";
            txtY.Size = new Size(117, 23);
            txtY.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(536, 416);
            Controls.Add(txtY);
            Controls.Add(txtX);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnCambiarPosicion);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAzul);
            Controls.Add(txtVerde);
            Controls.Add(txtRojo);
            Controls.Add(btnCambiarColor);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCambiarColor;
        private TextBox txtRojo;
        private TextBox txtVerde;
        private TextBox txtAzul;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnCambiarPosicion;
        private Label label4;
        private Label label5;
        private TextBox txtX;
        private TextBox txtY;
    }
}
