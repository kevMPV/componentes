namespace Componentes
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
            gbxBotones = new GroupBox();
            btnAccion4 = new Button();
            btnAccioon3 = new Button();
            btnAccion2 = new Button();
            btnAccion1 = new Button();
            groupBox1 = new GroupBox();
            btnAcder = new Button();
            xtContrasena = new TextBox();
            label2 = new Label();
            txtUsuario = new TextBox();
            label1 = new Label();
            gbxBotones.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // gbxBotones
            // 
            gbxBotones.Controls.Add(btnAccion4);
            gbxBotones.Controls.Add(btnAccioon3);
            gbxBotones.Controls.Add(btnAccion2);
            gbxBotones.Controls.Add(btnAccion1);
            gbxBotones.Location = new Point(12, 12);
            gbxBotones.Name = "gbxBotones";
            gbxBotones.Size = new Size(419, 287);
            gbxBotones.TabIndex = 0;
            gbxBotones.TabStop = false;
            gbxBotones.Text = "Botones";
            // 
            // btnAccion4
            // 
            btnAccion4.Location = new Point(229, 159);
            btnAccion4.Name = "btnAccion4";
            btnAccion4.Size = new Size(195, 99);
            btnAccion4.TabIndex = 3;
            btnAccion4.Text = "Accion4";
            btnAccion4.UseVisualStyleBackColor = true;
            // 
            // btnAccioon3
            // 
            btnAccioon3.Location = new Point(25, 159);
            btnAccioon3.Name = "btnAccioon3";
            btnAccioon3.Size = new Size(185, 99);
            btnAccioon3.TabIndex = 2;
            btnAccioon3.Text = "Accion3";
            btnAccioon3.UseVisualStyleBackColor = true;
            // 
            // btnAccion2
            // 
            btnAccion2.Location = new Point(229, 38);
            btnAccion2.Name = "btnAccion2";
            btnAccion2.Size = new Size(195, 93);
            btnAccion2.TabIndex = 1;
            btnAccion2.Text = "Accion2";
            btnAccion2.UseVisualStyleBackColor = true;
            btnAccion2.Click += btnAccion2_Click;
            // 
            // btnAccion1
            // 
            btnAccion1.Location = new Point(25, 35);
            btnAccion1.Name = "btnAccion1";
            btnAccion1.Size = new Size(185, 96);
            btnAccion1.TabIndex = 0;
            btnAccion1.Text = "Accion1";
            btnAccion1.UseVisualStyleBackColor = true;
            btnAccion1.Click += btnAccion1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAcder);
            groupBox1.Controls.Add(xtContrasena);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtUsuario);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(509, 115);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 140);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Usuario";
            // 
            // btnAcder
            // 
            btnAcder.Location = new Point(15, 94);
            btnAcder.Name = "btnAcder";
            btnAcder.Size = new Size(95, 23);
            btnAcder.TabIndex = 4;
            btnAcder.Text = "Iniciar sesion";
            btnAcder.UseVisualStyleBackColor = true;
            btnAcder.Click += btnAcder_Click;
            // 
            // xtContrasena
            // 
            xtContrasena.Location = new Point(81, 59);
            xtContrasena.Name = "xtContrasena";
            xtContrasena.Size = new Size(100, 23);
            xtContrasena.TabIndex = 3;
            xtContrasena.TextChanged += xtContrasena_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 56);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 2;
            label2.Text = "contrasena";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(81, 27);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(100, 23);
            txtUsuario.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 24);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 0;
            label1.Text = "Usuario";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(gbxBotones);
            Name = "Form1";
            Text = "Form1";
            gbxBotones.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbxBotones;
        private Button btnAccion4;
        private Button btnAccioon3;
        private Button btnAccion2;
        private Button btnAccion1;
        private GroupBox groupBox1;
        private Label label1;
        private Button btnAcder;
        private TextBox xtContrasena;
        private Label label2;
        private TextBox txtUsuario;
    }
}
