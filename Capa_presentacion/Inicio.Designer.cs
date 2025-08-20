
namespace Capa_presentacion
{
    partial class Inicio
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inicio));
            this.panel1 = new System.Windows.Forms.Panel();
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.CbCarrera = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.CbMotivo = new System.Windows.Forms.ComboBox();
            this.DtSalida = new Bunifu.Framework.UI.BunifuDatepicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.DtEntrada = new Bunifu.Framework.UI.BunifuDatepicker();
            this.CbAula = new System.Windows.Forms.ComboBox();
            this.TxtCorreo = new System.Windows.Forms.MaskedTextBox();
            this.CbEdificio = new System.Windows.Forms.ComboBox();
            this.TxtApellido = new System.Windows.Forms.TextBox();
            this.TxtNombre = new System.Windows.Forms.TextBox();
            this.bunifuGradientPanel2 = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.button4 = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.BtnSalir = new System.Windows.Forms.Button();
            this.bunifuGradientPanel1 = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.BtnAdmin = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.bunifuGradientPanel2.SuspendLayout();
            this.bunifuGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.BtnGuardar);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.CbCarrera);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.CbMotivo);
            this.panel1.Controls.Add(this.DtSalida);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.DtEntrada);
            this.panel1.Controls.Add(this.CbAula);
            this.panel1.Controls.Add(this.TxtCorreo);
            this.panel1.Controls.Add(this.CbEdificio);
            this.panel1.Controls.Add(this.TxtApellido);
            this.panel1.Controls.Add(this.TxtNombre);
            this.panel1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(220, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(571, 391);
            this.panel1.TabIndex = 0;
            // 
            // BtnGuardar
            // 
            this.BtnGuardar.BackColor = System.Drawing.Color.MidnightBlue;
            this.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGuardar.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnGuardar.ForeColor = System.Drawing.SystemColors.Control;
            this.BtnGuardar.Image = global::Capa_presentacion.Properties.Resources.icons8_documento_30__2_;
            this.BtnGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnGuardar.Location = new System.Drawing.Point(291, 306);
            this.BtnGuardar.Name = "BtnGuardar";
            this.BtnGuardar.Size = new System.Drawing.Size(181, 41);
            this.BtnGuardar.TabIndex = 22;
            this.BtnGuardar.Text = "Guardar";
            this.BtnGuardar.UseVisualStyleBackColor = false;
            this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(17, 295);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(70, 21);
            this.label9.TabIndex = 18;
            this.label9.Text = "Carrera";
            // 
            // CbCarrera
            // 
            this.CbCarrera.FormattingEnabled = true;
            this.CbCarrera.Items.AddRange(new object[] {
            "Desarrollo de Software",
            "Redes de Información",
            "Seguridad Informática",
            "Multimedia",
            "Sonido",
            "Mecatrónica",
            "Manufactura Automatizada",
            "Diseño Industrial",
            "Manufactura de Dispositivos Médicos",
            "Inteligencia Artificial",
            "Telecomunicaciones",
            "Analítica y Ciencia de los Datos",
            "Informática Forense",
            "Energías Renovables",
            "Simulaciones Interactivas y Videojuegos"});
            this.CbCarrera.Location = new System.Drawing.Point(17, 319);
            this.CbCarrera.Name = "CbCarrera";
            this.CbCarrera.Size = new System.Drawing.Size(145, 29);
            this.CbCarrera.TabIndex = 17;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(14, 226);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 21);
            this.label8.TabIndex = 16;
            this.label8.Text = "Motivo";
            // 
            // CbMotivo
            // 
            this.CbMotivo.FormattingEnabled = true;
            this.CbMotivo.Items.AddRange(new object[] {
            "Clases",
            "Baño",
            "Seguridad",
            "Otro"});
            this.CbMotivo.Location = new System.Drawing.Point(17, 250);
            this.CbMotivo.Name = "CbMotivo";
            this.CbMotivo.Size = new System.Drawing.Size(145, 29);
            this.CbMotivo.TabIndex = 15;
            // 
            // DtSalida
            // 
            this.DtSalida.BackColor = System.Drawing.Color.MidnightBlue;
            this.DtSalida.BorderRadius = 0;
            this.DtSalida.ForeColor = System.Drawing.Color.White;
            this.DtSalida.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.DtSalida.FormatCustom = null;
            this.DtSalida.Location = new System.Drawing.Point(228, 157);
            this.DtSalida.Margin = new System.Windows.Forms.Padding(2);
            this.DtSalida.Name = "DtSalida";
            this.DtSalida.Size = new System.Drawing.Size(303, 36);
            this.DtSalida.TabIndex = 14;
            this.DtSalida.Value = new System.DateTime(2024, 12, 3, 1, 5, 36, 521);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(14, 148);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 21);
            this.label7.TabIndex = 13;
            this.label7.Text = "Correo";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(226, 132);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 21);
            this.label6.TabIndex = 12;
            this.label6.Text = "Hora salida";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(17, 91);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 21);
            this.label5.TabIndex = 11;
            this.label5.Text = "Apellido";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(225, 226);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 21);
            this.label4.TabIndex = 10;
            this.label4.Text = "Edificio";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(407, 226);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 21);
            this.label3.TabIndex = 9;
            this.label3.Text = "Aula";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(226, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 21);
            this.label2.TabIndex = 8;
            this.label2.Text = "Hora entrada";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 21);
            this.label1.TabIndex = 7;
            this.label1.Text = "Nombre";
            // 
            // DtEntrada
            // 
            this.DtEntrada.BackColor = System.Drawing.Color.MidnightBlue;
            this.DtEntrada.BorderRadius = 0;
            this.DtEntrada.ForeColor = System.Drawing.Color.White;
            this.DtEntrada.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.DtEntrada.FormatCustom = null;
            this.DtEntrada.Location = new System.Drawing.Point(228, 61);
            this.DtEntrada.Margin = new System.Windows.Forms.Padding(2);
            this.DtEntrada.Name = "DtEntrada";
            this.DtEntrada.Size = new System.Drawing.Size(303, 36);
            this.DtEntrada.TabIndex = 6;
            this.DtEntrada.Value = new System.DateTime(2024, 12, 3, 1, 5, 36, 521);
            // 
            // CbAula
            // 
            this.CbAula.FormattingEnabled = true;
            this.CbAula.Items.AddRange(new object[] {
            "A1",
            "A2",
            "A3",
            "A4"});
            this.CbAula.Location = new System.Drawing.Point(411, 250);
            this.CbAula.Name = "CbAula";
            this.CbAula.Size = new System.Drawing.Size(121, 29);
            this.CbAula.TabIndex = 5;
            // 
            // TxtCorreo
            // 
            this.TxtCorreo.Location = new System.Drawing.Point(17, 172);
            this.TxtCorreo.Name = "TxtCorreo";
            this.TxtCorreo.Size = new System.Drawing.Size(145, 27);
            this.TxtCorreo.TabIndex = 4;
            // 
            // CbEdificio
            // 
            this.CbEdificio.FormattingEnabled = true;
            this.CbEdificio.Items.AddRange(new object[] {
            "E1",
            "E2",
            "E3",
            "E4"});
            this.CbEdificio.Location = new System.Drawing.Point(229, 250);
            this.CbEdificio.Name = "CbEdificio";
            this.CbEdificio.Size = new System.Drawing.Size(121, 29);
            this.CbEdificio.TabIndex = 3;
            this.CbEdificio.SelectedIndexChanged += new System.EventHandler(this.CbEdificio_SelectedIndexChanged);
            // 
            // TxtApellido
            // 
            this.TxtApellido.Location = new System.Drawing.Point(17, 114);
            this.TxtApellido.Name = "TxtApellido";
            this.TxtApellido.Size = new System.Drawing.Size(145, 27);
            this.TxtApellido.TabIndex = 1;
            // 
            // TxtNombre
            // 
            this.TxtNombre.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtNombre.Location = new System.Drawing.Point(17, 61);
            this.TxtNombre.Name = "TxtNombre";
            this.TxtNombre.Size = new System.Drawing.Size(145, 27);
            this.TxtNombre.TabIndex = 0;
            // 
            // bunifuGradientPanel2
            // 
            this.bunifuGradientPanel2.BackColor = System.Drawing.Color.DarkBlue;
            this.bunifuGradientPanel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel2.BackgroundImage")));
            this.bunifuGradientPanel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel2.Controls.Add(this.button4);
            this.bunifuGradientPanel2.Controls.Add(this.label10);
            this.bunifuGradientPanel2.Controls.Add(this.BtnSalir);
            this.bunifuGradientPanel2.GradientBottomLeft = System.Drawing.Color.White;
            this.bunifuGradientPanel2.GradientBottomRight = System.Drawing.Color.White;
            this.bunifuGradientPanel2.GradientTopLeft = System.Drawing.Color.White;
            this.bunifuGradientPanel2.GradientTopRight = System.Drawing.Color.White;
            this.bunifuGradientPanel2.Location = new System.Drawing.Point(-4, 0);
            this.bunifuGradientPanel2.Name = "bunifuGradientPanel2";
            this.bunifuGradientPanel2.Quality = 10;
            this.bunifuGradientPanel2.Size = new System.Drawing.Size(803, 41);
            this.bunifuGradientPanel2.TabIndex = 2;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.MidnightBlue;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.MidnightBlue;
            this.button4.Image = global::Capa_presentacion.Properties.Resources.clientes;
            this.button4.Location = new System.Drawing.Point(3, 1);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(45, 43);
            this.button4.TabIndex = 25;
            this.button4.UseVisualStyleBackColor = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.White;
            this.label10.Font = new System.Drawing.Font("Century Gothic", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(218, -3);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(354, 36);
            this.label10.TabIndex = 24;
            this.label10.Text = "Registre su entrada aquí";
            // 
            // BtnSalir
            // 
            this.BtnSalir.BackColor = System.Drawing.Color.MidnightBlue;
            this.BtnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSalir.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSalir.ForeColor = System.Drawing.Color.MidnightBlue;
            this.BtnSalir.Image = global::Capa_presentacion.Properties.Resources.Close;
            this.BtnSalir.Location = new System.Drawing.Point(758, 0);
            this.BtnSalir.Name = "BtnSalir";
            this.BtnSalir.Size = new System.Drawing.Size(45, 43);
            this.BtnSalir.TabIndex = 23;
            this.BtnSalir.UseVisualStyleBackColor = false;
            // 
            // bunifuGradientPanel1
            // 
            this.bunifuGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel1.BackgroundImage")));
            this.bunifuGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel1.Controls.Add(this.BtnAdmin);
            this.bunifuGradientPanel1.Controls.Add(this.pictureBox1);
            this.bunifuGradientPanel1.GradientBottomLeft = System.Drawing.Color.White;
            this.bunifuGradientPanel1.GradientBottomRight = System.Drawing.Color.White;
            this.bunifuGradientPanel1.GradientTopLeft = System.Drawing.Color.White;
            this.bunifuGradientPanel1.GradientTopRight = System.Drawing.Color.White;
            this.bunifuGradientPanel1.Location = new System.Drawing.Point(8, 50);
            this.bunifuGradientPanel1.Name = "bunifuGradientPanel1";
            this.bunifuGradientPanel1.Quality = 10;
            this.bunifuGradientPanel1.Size = new System.Drawing.Size(206, 391);
            this.bunifuGradientPanel1.TabIndex = 1;
            // 
            // BtnAdmin
            // 
            this.BtnAdmin.BackColor = System.Drawing.Color.Red;
            this.BtnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAdmin.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAdmin.ForeColor = System.Drawing.SystemColors.Control;
            this.BtnAdmin.Image = global::Capa_presentacion.Properties.Resources.empleados;
            this.BtnAdmin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnAdmin.Location = new System.Drawing.Point(13, 175);
            this.BtnAdmin.Name = "BtnAdmin";
            this.BtnAdmin.Size = new System.Drawing.Size(181, 41);
            this.BtnAdmin.TabIndex = 23;
            this.BtnAdmin.Text = "Admin";
            this.BtnAdmin.UseVisualStyleBackColor = false;
            this.BtnAdmin.Click += new System.EventHandler(this.BtnAdmin_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.ErrorImage")));
            this.pictureBox1.Image = global::Capa_presentacion.Properties.Resources.download;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(206, 182);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bunifuGradientPanel2);
            this.Controls.Add(this.bunifuGradientPanel1);
            this.Controls.Add(this.panel1);
            this.Name = "Inicio";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Inicio_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.bunifuGradientPanel2.ResumeLayout(false);
            this.bunifuGradientPanel2.PerformLayout();
            this.bunifuGradientPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.MaskedTextBox TxtCorreo;
        private System.Windows.Forms.ComboBox CbEdificio;
        private System.Windows.Forms.TextBox TxtApellido;
        private System.Windows.Forms.TextBox TxtNombre;
        private System.Windows.Forms.ComboBox CbAula;
        private Bunifu.Framework.UI.BunifuDatepicker DtEntrada;
        private Bunifu.Framework.UI.BunifuDatepicker DtSalida;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox CbCarrera;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox CbMotivo;
        private System.Windows.Forms.Button BtnGuardar;
        private Bunifu.Framework.UI.BunifuGradientPanel bunifuGradientPanel1;
        private Bunifu.Framework.UI.BunifuGradientPanel bunifuGradientPanel2;
        private System.Windows.Forms.Button BtnSalir;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button BtnAdmin;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button button4;
    }
}

