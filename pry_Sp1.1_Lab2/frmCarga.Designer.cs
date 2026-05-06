using System;
using System.Windows.Forms;

namespace pry_Sp1._1_Lab2
{
    partial class frmCarga
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpRepuesto;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblMarca;
        private ComboBox cmbMarca;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private GroupBox grpOrigen;
        private RadioButton optNacional;
        private RadioButton optImportado;
        private Button btnAceptar;
        private Button btnCancelar;
        private Button btnConsultar;
        private Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCarga));
            grpRepuesto = new GroupBox();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblMarca = new Label();
            cmbMarca = new ComboBox();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            grpOrigen = new GroupBox();
            optNacional = new RadioButton();
            optImportado = new RadioButton();
            btnAceptar = new Button();
            btnCancelar = new Button();
            btnConsultar = new Button();
            btnSalir = new Button();
            grpRepuesto.SuspendLayout();
            grpOrigen.SuspendLayout();
            SuspendLayout();
            // 
            // grpRepuesto
            // 
            grpRepuesto.Controls.Add(lblCodigo);
            grpRepuesto.Controls.Add(txtCodigo);
            grpRepuesto.Controls.Add(lblNombre);
            grpRepuesto.Controls.Add(txtNombre);
            grpRepuesto.Controls.Add(lblMarca);
            grpRepuesto.Controls.Add(cmbMarca);
            grpRepuesto.Controls.Add(lblPrecio);
            grpRepuesto.Controls.Add(txtPrecio);
            grpRepuesto.Location = new Point(12, 12);
            grpRepuesto.Name = "grpRepuesto";
            grpRepuesto.Size = new Size(460, 120);
            grpRepuesto.TabIndex = 0;
            grpRepuesto.TabStop = false;
            grpRepuesto.Text = "Repuesto";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(12, 25);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(46, 15);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(70, 22);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(120, 23);
            txtCodigo.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(12, 54);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(70, 51);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(360, 23);
            txtNombre.TabIndex = 3;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(12, 83);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(40, 15);
            lblMarca.TabIndex = 4;
            lblMarca.Text = "Marca";
            // 
            // cmbMarca
            // 
            cmbMarca.Location = new Point(70, 80);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(160, 23);
            cmbMarca.TabIndex = 5;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(250, 83);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 6;
            lblPrecio.Text = "Precio";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(300, 80);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(130, 23);
            txtPrecio.TabIndex = 7;
            // 
            // grpOrigen
            // 
            grpOrigen.Controls.Add(optNacional);
            grpOrigen.Controls.Add(optImportado);
            grpOrigen.Location = new Point(490, 12);
            grpOrigen.Name = "grpOrigen";
            grpOrigen.Size = new Size(200, 70);
            grpOrigen.TabIndex = 1;
            grpOrigen.TabStop = false;
            grpOrigen.Text = "Origen";
            // 
            // optNacional
            // 
            optNacional.AutoSize = true;
            optNacional.Location = new Point(15, 22);
            optNacional.Name = "optNacional";
            optNacional.Size = new Size(72, 19);
            optNacional.TabIndex = 0;
            optNacional.Text = "Nacional";
            optNacional.UseVisualStyleBackColor = true;
            // 
            // optImportado
            // 
            optImportado.AutoSize = true;
            optImportado.Location = new Point(15, 45);
            optImportado.Name = "optImportado";
            optImportado.Size = new Size(81, 19);
            optImportado.TabIndex = 1;
            optImportado.Text = "Importado";
            optImportado.UseVisualStyleBackColor = true;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(490, 100);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 25);
            btnAceptar.TabIndex = 2;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(575, 100);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 25);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(655, 100);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(75, 25);
            btnConsultar.TabIndex = 4;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(735, 100);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 25);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // frmCarga
            // 
            ClientSize = new Size(824, 151);
            Controls.Add(grpRepuesto);
            Controls.Add(grpOrigen);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(btnConsultar);
            Controls.Add(btnSalir);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmCarga";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AUTOCOR - Repuestos";
            Load += Form1_Load;
            grpRepuesto.ResumeLayout(false);
            grpRepuesto.PerformLayout();
            grpOrigen.ResumeLayout(false);
            grpOrigen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}
