namespace SIRAT
{
    partial class FrmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenu));
            this.pnlAreaTrabajo = new System.Windows.Forms.Panel();
            this.pnlBienvenida = new System.Windows.Forms.Panel();
            this.lblAreaTrabajo = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnInicio = new System.Windows.Forms.Button();
            this.btnDenunciante = new System.Windows.Forms.Button();
            this.btnMenorDesaparecido = new System.Windows.Forms.Button();
            this.btnCaso = new System.Windows.Forms.Button();
            this.btnPersonal = new System.Windows.Forms.Button();
            this.btnUsuario = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.pnlAreaTrabajo.SuspendLayout();
            this.pnlBienvenida.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlAreaTrabajo
            // 
            this.pnlAreaTrabajo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(246)))));
            this.pnlAreaTrabajo.Controls.Add(this.pnlBienvenida);
            this.pnlAreaTrabajo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAreaTrabajo.Location = new System.Drawing.Point(290, 0);
            this.pnlAreaTrabajo.Name = "pnlAreaTrabajo";
            this.pnlAreaTrabajo.Size = new System.Drawing.Size(1076, 749);
            this.pnlAreaTrabajo.TabIndex = 0;
            // 
            // pnlBienvenida
            // 
            this.pnlBienvenida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(246)))));
            this.pnlBienvenida.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlBienvenida.BackgroundImage")));
            this.pnlBienvenida.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlBienvenida.Controls.Add(this.lblAreaTrabajo);
            this.pnlBienvenida.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBienvenida.Location = new System.Drawing.Point(0, 0);
            this.pnlBienvenida.Name = "pnlBienvenida";
            this.pnlBienvenida.Size = new System.Drawing.Size(1076, 749);
            this.pnlBienvenida.TabIndex = 0;
            this.pnlBienvenida.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBienvenida_Paint);
            // 
            // lblAreaTrabajo
            // 
            this.lblAreaTrabajo.AutoSize = true;
            this.lblAreaTrabajo.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAreaTrabajo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.lblAreaTrabajo.Location = new System.Drawing.Point(465, 14);
            this.lblAreaTrabajo.Name = "lblAreaTrabajo";
            this.lblAreaTrabajo.Size = new System.Drawing.Size(288, 45);
            this.lblAreaTrabajo.TabIndex = 1;
            this.lblAreaTrabajo.Text = "MENU PRINCIPAL";
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(79)))), ((int)(((byte)(107)))));
            this.pnlMenu.Controls.Add(this.flpMenu);
            this.pnlMenu.Controls.Add(this.pnlEncabezado);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(290, 749);
            this.pnlMenu.TabIndex = 1;
            // 
            // flpMenu
            // 
            this.flpMenu.AutoScroll = true;
            this.flpMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(40)))), ((int)(((byte)(61)))));
            this.flpMenu.Controls.Add(this.btnInicio);
            this.flpMenu.Controls.Add(this.btnDenunciante);
            this.flpMenu.Controls.Add(this.btnMenorDesaparecido);
            this.flpMenu.Controls.Add(this.btnCaso);
            this.flpMenu.Controls.Add(this.btnPersonal);
            this.flpMenu.Controls.Add(this.btnUsuario);
            this.flpMenu.Controls.Add(this.button2);
            this.flpMenu.Controls.Add(this.button1);
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Location = new System.Drawing.Point(0, 203);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(15, 16, 0, 0);
            this.flpMenu.Size = new System.Drawing.Size(290, 546);
            this.flpMenu.TabIndex = 0;
            this.flpMenu.WrapContents = false;
            // 
            // btnInicio
            // 
            this.btnInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(59)))), ((int)(((byte)(80)))));
            this.btnInicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInicio.FlatAppearance.BorderSize = 0;
            this.btnInicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(122)))), ((int)(((byte)(162)))));
            this.btnInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInicio.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInicio.ForeColor = System.Drawing.Color.White;
            this.btnInicio.Location = new System.Drawing.Point(15, 16);
            this.btnInicio.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnInicio.Name = "btnInicio";
            this.btnInicio.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnInicio.Size = new System.Drawing.Size(258, 52);
            this.btnInicio.TabIndex = 0;
            this.btnInicio.Text = "INICIO";
            this.btnInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInicio.UseVisualStyleBackColor = false;
            this.btnInicio.Click += new System.EventHandler(this.btnInicio_Click);
            // 
            // btnDenunciante
            // 
            this.btnDenunciante.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(59)))), ((int)(((byte)(80)))));
            this.btnDenunciante.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDenunciante.FlatAppearance.BorderSize = 0;
            this.btnDenunciante.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(122)))), ((int)(((byte)(162)))));
            this.btnDenunciante.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDenunciante.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDenunciante.ForeColor = System.Drawing.Color.White;
            this.btnDenunciante.Location = new System.Drawing.Point(15, 78);
            this.btnDenunciante.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnDenunciante.Name = "btnDenunciante";
            this.btnDenunciante.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnDenunciante.Size = new System.Drawing.Size(258, 52);
            this.btnDenunciante.TabIndex = 1;
            this.btnDenunciante.Text = "DENUNCIANTE";
            this.btnDenunciante.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDenunciante.UseVisualStyleBackColor = false;
            this.btnDenunciante.Click += new System.EventHandler(this.btnDenunciante_Click);
            // 
            // btnMenorDesaparecido
            // 
            this.btnMenorDesaparecido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(59)))), ((int)(((byte)(80)))));
            this.btnMenorDesaparecido.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenorDesaparecido.FlatAppearance.BorderSize = 0;
            this.btnMenorDesaparecido.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(122)))), ((int)(((byte)(162)))));
            this.btnMenorDesaparecido.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenorDesaparecido.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenorDesaparecido.ForeColor = System.Drawing.Color.White;
            this.btnMenorDesaparecido.Location = new System.Drawing.Point(15, 140);
            this.btnMenorDesaparecido.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnMenorDesaparecido.Name = "btnMenorDesaparecido";
            this.btnMenorDesaparecido.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnMenorDesaparecido.Size = new System.Drawing.Size(258, 52);
            this.btnMenorDesaparecido.TabIndex = 2;
            this.btnMenorDesaparecido.Text = "MENOR DESAPARECIDO   ▾";
            this.btnMenorDesaparecido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenorDesaparecido.UseVisualStyleBackColor = false;
            this.btnMenorDesaparecido.Click += new System.EventHandler(this.btnMenorDesaparecido_Click);
            // 
            // btnCaso
            // 
            this.btnCaso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(59)))), ((int)(((byte)(80)))));
            this.btnCaso.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCaso.FlatAppearance.BorderSize = 0;
            this.btnCaso.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(122)))), ((int)(((byte)(162)))));
            this.btnCaso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCaso.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCaso.ForeColor = System.Drawing.Color.White;
            this.btnCaso.Location = new System.Drawing.Point(15, 202);
            this.btnCaso.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnCaso.Name = "btnCaso";
            this.btnCaso.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnCaso.Size = new System.Drawing.Size(258, 52);
            this.btnCaso.TabIndex = 4;
            this.btnCaso.Text = "CASO";
            this.btnCaso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCaso.UseVisualStyleBackColor = false;
            this.btnCaso.Click += new System.EventHandler(this.btnCaso_Click);
            // 
            // btnPersonal
            // 
            this.btnPersonal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(59)))), ((int)(((byte)(80)))));
            this.btnPersonal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPersonal.FlatAppearance.BorderSize = 0;
            this.btnPersonal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(122)))), ((int)(((byte)(162)))));
            this.btnPersonal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPersonal.ForeColor = System.Drawing.Color.White;
            this.btnPersonal.Location = new System.Drawing.Point(15, 264);
            this.btnPersonal.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnPersonal.Name = "btnPersonal";
            this.btnPersonal.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnPersonal.Size = new System.Drawing.Size(258, 52);
            this.btnPersonal.TabIndex = 5;
            this.btnPersonal.Text = "PERSONAL";
            this.btnPersonal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPersonal.UseVisualStyleBackColor = false;
            this.btnPersonal.Click += new System.EventHandler(this.btnPersonal_Click);
            // 
            // btnUsuario
            // 
            this.btnUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(59)))), ((int)(((byte)(80)))));
            this.btnUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsuario.FlatAppearance.BorderSize = 0;
            this.btnUsuario.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(122)))), ((int)(((byte)(162)))));
            this.btnUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsuario.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsuario.ForeColor = System.Drawing.Color.White;
            this.btnUsuario.Location = new System.Drawing.Point(15, 326);
            this.btnUsuario.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnUsuario.Name = "btnUsuario";
            this.btnUsuario.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnUsuario.Size = new System.Drawing.Size(258, 52);
            this.btnUsuario.TabIndex = 6;
            this.btnUsuario.Text = "USUARIO (ROL)";
            this.btnUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsuario.UseVisualStyleBackColor = false;
            this.btnUsuario.Click += new System.EventHandler(this.btnUsuario_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(59)))), ((int)(((byte)(80)))));
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(122)))), ((int)(((byte)(162)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(15, 388);
            this.button2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.button2.Size = new System.Drawing.Size(258, 52);
            this.button2.TabIndex = 9;
            this.button2.Text = "REPORTES ";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(59)))), ((int)(((byte)(80)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(122)))), ((int)(((byte)(162)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(15, 450);
            this.button1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.button1.Size = new System.Drawing.Size(258, 52);
            this.button1.TabIndex = 8;
            this.button1.Text = "CERRAR SESION";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.pnlEncabezado.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlEncabezado.BackgroundImage")));
            this.pnlEncabezado.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(290, 203);
            this.pnlEncabezado.TabIndex = 1;
            // 
            // FrmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1366, 749);
            this.Controls.Add(this.pnlAreaTrabajo);
            this.Controls.Add(this.pnlMenu);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "FrmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SIRAT - Sistema de Registro y Alerta Temprana";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlAreaTrabajo.ResumeLayout(false);
            this.pnlBienvenida.ResumeLayout(false);
            this.pnlBienvenida.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            this.flpMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlAreaTrabajo;
        private System.Windows.Forms.Panel pnlBienvenida;
        private System.Windows.Forms.Label lblAreaTrabajo;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.Button btnDenunciante;
        private System.Windows.Forms.Button btnMenorDesaparecido;
        private System.Windows.Forms.Button btnCaso;
        private System.Windows.Forms.Button btnPersonal;
        private System.Windows.Forms.Button btnUsuario;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}
