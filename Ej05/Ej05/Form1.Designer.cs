namespace Ej05
{
    partial class Form1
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
            this.lblCliente = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnMostrar = new System.Windows.Forms.Button();
            this.btnAtender = new System.Windows.Forms.Button();
            this.lstCola = new System.Windows.Forms.ListBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.cmbMotivo = new System.Windows.Forms.ComboBox();
            this.btnOrdenAZ = new System.Windows.Forms.Button();
            this.btnOrdenPrioridad = new System.Windows.Forms.Button();
            this.btnMostrarPorMotivo = new System.Windows.Forms.Button();
            this.cmbFiltroMotivo = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(15, 42);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(140, 20);
            this.lblCliente.TabIndex = 0;
            this.lblCliente.Text = "Nombre del cliente";
            // 
            // txtCliente
            // 
            this.txtCliente.Location = new System.Drawing.Point(182, 42);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.Size = new System.Drawing.Size(610, 26);
            this.txtCliente.TabIndex = 1;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(1107, 152);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(167, 30);
            this.btnRegistrar.TabIndex = 2;
            this.btnRegistrar.Text = "Registrar cliente";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnMostrar
            // 
            this.btnMostrar.Location = new System.Drawing.Point(659, 36);
            this.btnMostrar.Name = "btnMostrar";
            this.btnMostrar.Size = new System.Drawing.Size(163, 41);
            this.btnMostrar.TabIndex = 3;
            this.btnMostrar.Text = "Mostrar cola";
            this.btnMostrar.UseVisualStyleBackColor = true;
            this.btnMostrar.Click += new System.EventHandler(this.btnMostrar_Click);
            // 
            // btnAtender
            // 
            this.btnAtender.Location = new System.Drawing.Point(98, 36);
            this.btnAtender.Name = "btnAtender";
            this.btnAtender.Size = new System.Drawing.Size(147, 41);
            this.btnAtender.TabIndex = 4;
            this.btnAtender.Text = "Atender cliente";
            this.btnAtender.UseVisualStyleBackColor = true;
            this.btnAtender.Click += new System.EventHandler(this.btnAtender_Click);
            // 
            // lstCola
            // 
            this.lstCola.FormattingEnabled = true;
            this.lstCola.ItemHeight = 20;
            this.lstCola.Location = new System.Drawing.Point(36, 42);
            this.lstCola.Name = "lstCola";
            this.lstCola.Size = new System.Drawing.Size(1238, 184);
            this.lstCola.TabIndex = 5;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblEstado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEstado.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblEstado.Location = new System.Drawing.Point(395, 677);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(2, 22);
            this.lblEstado.TabIndex = 6;
            // 
            // cmbTipo
            // 
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(182, 96);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(159, 28);
            this.cmbTipo.TabIndex = 7;
            // 
            // cmbMotivo
            // 
            this.cmbMotivo.FormattingEnabled = true;
            this.cmbMotivo.Location = new System.Drawing.Point(182, 152);
            this.cmbMotivo.Name = "cmbMotivo";
            this.cmbMotivo.Size = new System.Drawing.Size(159, 28);
            this.cmbMotivo.TabIndex = 8;
            // 
            // btnOrdenAZ
            // 
            this.btnOrdenAZ.Location = new System.Drawing.Point(939, 36);
            this.btnOrdenAZ.Name = "btnOrdenAZ";
            this.btnOrdenAZ.Size = new System.Drawing.Size(246, 41);
            this.btnOrdenAZ.TabIndex = 10;
            this.btnOrdenAZ.Text = "Ordenar Lista Alfabéticamente";
            this.btnOrdenAZ.UseVisualStyleBackColor = true;
            // 
            // btnOrdenPrioridad
            // 
            this.btnOrdenPrioridad.Location = new System.Drawing.Point(347, 36);
            this.btnOrdenPrioridad.Name = "btnOrdenPrioridad";
            this.btnOrdenPrioridad.Size = new System.Drawing.Size(192, 41);
            this.btnOrdenPrioridad.TabIndex = 11;
            this.btnOrdenPrioridad.Text = "Mostrar orden";
            this.btnOrdenPrioridad.UseVisualStyleBackColor = true;
            // 
            // btnMostrarPorMotivo
            // 
            this.btnMostrarPorMotivo.Location = new System.Drawing.Point(1104, 38);
            this.btnMostrarPorMotivo.Name = "btnMostrarPorMotivo";
            this.btnMostrarPorMotivo.Size = new System.Drawing.Size(170, 41);
            this.btnMostrarPorMotivo.TabIndex = 12;
            this.btnMostrarPorMotivo.Text = "Mostrar filtradado";
            this.btnMostrarPorMotivo.UseVisualStyleBackColor = true;
            // 
            // cmbFiltroMotivo
            // 
            this.cmbFiltroMotivo.FormattingEnabled = true;
            this.cmbFiltroMotivo.Location = new System.Drawing.Point(274, 45);
            this.cmbFiltroMotivo.Name = "cmbFiltroMotivo";
            this.cmbFiltroMotivo.Size = new System.Drawing.Size(326, 28);
            this.cmbFiltroMotivo.TabIndex = 9;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnRegistrar);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.lblCliente);
            this.groupBox1.Controls.Add(this.txtCliente);
            this.groupBox1.Controls.Add(this.cmbTipo);
            this.groupBox1.Controls.Add(this.cmbMotivo);
            this.groupBox1.Location = new System.Drawing.Point(104, 86);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1300, 197);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos del Cliente";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.cmbFiltroMotivo);
            this.groupBox2.Controls.Add(this.btnMostrarPorMotivo);
            this.groupBox2.Location = new System.Drawing.Point(104, 452);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(1300, 100);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filtros";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Tipo de persona";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(35, 155);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Motivo de Visita ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(111, 48);
            this.label3.Name = "label3";
            this.label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label3.Size = new System.Drawing.Size(145, 20);
            this.label3.TabIndex = 13;
            this.label3.Text = "Opción a consultar:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnAtender);
            this.groupBox3.Controls.Add(this.btnOrdenPrioridad);
            this.groupBox3.Controls.Add(this.btnMostrar);
            this.groupBox3.Controls.Add(this.btnOrdenAZ);
            this.groupBox3.Location = new System.Drawing.Point(104, 311);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1300, 100);
            this.groupBox3.TabIndex = 15;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Comandos";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.lstCola);
            this.groupBox4.Location = new System.Drawing.Point(104, 585);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(1300, 263);
            this.groupBox4.TabIndex = 16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "MOSTRAR";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(569, 29);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(357, 43);
            this.label4.TabIndex = 17;
            this.label4.Text = "BANCO MILAGRO";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1501, 899);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblEstado);
            this.Name = "Form1";
            this.Text = "Bank";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnMostrar;
        private System.Windows.Forms.Button btnAtender;
        private System.Windows.Forms.ListBox lstCola;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.ComboBox cmbMotivo;
        private System.Windows.Forms.Button btnOrdenAZ;
        private System.Windows.Forms.Button btnOrdenPrioridad;
        private System.Windows.Forms.Button btnMostrarPorMotivo;
        private System.Windows.Forms.ComboBox cmbFiltroMotivo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label4;
    }
}

