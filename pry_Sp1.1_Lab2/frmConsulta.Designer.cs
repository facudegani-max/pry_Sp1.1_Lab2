using System;
using System.Windows.Forms;

namespace pry_Sp1._1_Lab2
{
    partial class frmConsulta
    {
        private System.ComponentModel.IContainer components = null;

        private Label label1;
        private ComboBox cmbMarca;
        private GroupBox grpOrigen;
        private RadioButton optNacional;
        private RadioButton optImportado;
        private RadioButton optAmbos;
        private Button btnConsultar;
        private Button btnSalir;
        private DataGridView dgvRepuestos;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConsulta));
            label1 = new Label();
            cmbMarca = new ComboBox();
            grpOrigen = new GroupBox();
            optNacional = new RadioButton();
            optImportado = new RadioButton();
            optAmbos = new RadioButton();
            btnConsultar = new Button();
            btnSalir = new Button();
            dgvRepuestos = new DataGridView();
            grpOrigen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRepuestos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 0;
            label1.Text = "Marca";
            // 
            // cmbMarca
            // 
            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Location = new Point(60, 12);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(200, 23);
            cmbMarca.TabIndex = 1;
            // 
            // grpOrigen
            // 
            grpOrigen.Controls.Add(optNacional);
            grpOrigen.Controls.Add(optImportado);
            grpOrigen.Controls.Add(optAmbos);
            grpOrigen.Location = new Point(280, 3);
            grpOrigen.Name = "grpOrigen";
            grpOrigen.Size = new Size(265, 50);
            grpOrigen.TabIndex = 2;
            grpOrigen.TabStop = false;
            grpOrigen.Text = "Origen";
            // 
            // optNacional
            // 
            optNacional.AutoSize = true;
            optNacional.Location = new Point(31, 22);
            optNacional.Name = "optNacional";
            optNacional.Size = new Size(72, 19);
            optNacional.TabIndex = 0;
            optNacional.Text = "Nacional";
            optNacional.UseVisualStyleBackColor = true;
            // 
            // optImportado
            // 
            optImportado.AutoSize = true;
            optImportado.Location = new Point(109, 22);
            optImportado.Name = "optImportado";
            optImportado.Size = new Size(81, 19);
            optImportado.TabIndex = 1;
            optImportado.Text = "Importado";
            optImportado.UseVisualStyleBackColor = true;
            // 
            // optAmbos
            // 
            optAmbos.AutoSize = true;
            optAmbos.Location = new Point(196, 22);
            optAmbos.Name = "optAmbos";
            optAmbos.Size = new Size(63, 19);
            optAmbos.TabIndex = 2;
            optAmbos.Text = "Ambos";
            optAmbos.UseVisualStyleBackColor = true;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(580, 19);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(93, 34);
            btnConsultar.TabIndex = 3;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(679, 19);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(93, 34);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // dgvRepuestos
            // 
            dgvRepuestos.AllowUserToAddRows = false;
            dgvRepuestos.AllowUserToDeleteRows = false;
            dgvRepuestos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRepuestos.Location = new Point(12, 65);
            dgvRepuestos.Name = "dgvRepuestos";
            dgvRepuestos.ReadOnly = true;
            dgvRepuestos.Size = new Size(760, 380);
            dgvRepuestos.TabIndex = 5;
            dgvRepuestos.CellContentClick += dgvRepuestos_CellContentClick;
            // 
            // frmConsulta
            // 
            ClientSize = new Size(784, 461);
            Controls.Add(label1);
            Controls.Add(cmbMarca);
            Controls.Add(grpOrigen);
            Controls.Add(btnConsultar);
            Controls.Add(btnSalir);
            Controls.Add(dgvRepuestos);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmConsulta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AUTOCOR - Consulta";
            Load += Form2_Load;
            grpOrigen.ResumeLayout(false);
            grpOrigen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRepuestos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
