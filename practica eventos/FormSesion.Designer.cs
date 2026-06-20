namespace practica_eventos
{
    partial class FormINICIO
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
            label1 = new Label();
            label2 = new Label();
            textuser = new TextBox();
            textcontra = new TextBox();
            Botoningresar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold);
            label1.Location = new Point(145, 68);
            label1.Name = "label1";
            label1.Size = new Size(156, 50);
            label1.TabIndex = 0;
            label1.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold);
            label2.Location = new Point(145, 178);
            label2.Name = "label2";
            label2.Size = new Size(217, 50);
            label2.TabIndex = 1;
            label2.Text = "Contraseña";
            // 
            // textuser
            // 
            textuser.Font = new Font("Segoe UI", 20F);
            textuser.Location = new Point(405, 66);
            textuser.Name = "textuser";
            textuser.Size = new Size(208, 52);
            textuser.TabIndex = 2;
            // 
            // textcontra
            // 
            textcontra.Font = new Font("Segoe UI", 20F);
            textcontra.HideSelection = false;
            textcontra.Location = new Point(405, 179);
            textcontra.Name = "textcontra";
            textcontra.PasswordChar = '*';
            textcontra.Size = new Size(208, 52);
            textcontra.TabIndex = 3;
            // 
            // Botoningresar
            // 
            Botoningresar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Botoningresar.Location = new Point(362, 291);
            Botoningresar.Name = "Botoningresar";
            Botoningresar.Size = new Size(127, 57);
            Botoningresar.TabIndex = 4;
            Botoningresar.Text = "Ingresar";
            Botoningresar.UseVisualStyleBackColor = true;
            Botoningresar.Click += Botoningresar_Click;
            // 
            // FormINICIO
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(800, 445);
            Controls.Add(Botoningresar);
            Controls.Add(textcontra);
            Controls.Add(textuser);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormINICIO";
            Text = "Inicio de sesión";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textuser;
        private TextBox textcontra;
        private Button Botoningresar;
    }
}
