using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace pry_Sp1._1_Lab2
{
    /// <summary>
    /// Formulario de consulta de repuestos.
    /// </summary>
    public partial class frmConsulta : Form
    {
        private readonly string PATH_ARCHIVO;
        private readonly Archivo archivo = new Archivo();

        public frmConsulta(string pathArchivo)
        {
            InitializeComponent();
            PATH_ARCHIVO = pathArchivo;
        }

        private void Form2_Load(object? sender, EventArgs e)
        {
            // Configurar archivo
            archivo.NombreArchivo = PATH_ARCHIVO;

            // Cargar marcas
            cmbMarca.Items.Clear();
            cmbMarca.Items.Add("Marca A");
            cmbMarca.Items.Add("Marca B");
            cmbMarca.Items.Add("Marca C");
            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarca.SelectedIndex = 0;

            // Origen por defecto Ambos
            optAmbos.Checked = true;

            // Preparar grilla
            dgvRepuestos.Columns.Clear();
            dgvRepuestos.ReadOnly = true;
            dgvRepuestos.AllowUserToAddRows = false;
            dgvRepuestos.AllowUserToDeleteRows = false;
            dgvRepuestos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRepuestos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvRepuestos.Columns.Add("Codigo", "Código");
            dgvRepuestos.Columns.Add("Nombre", "Nombre");
            dgvRepuestos.Columns.Add("Marca", "Marca");
            dgvRepuestos.Columns.Add("Origen", "Origen");
            dgvRepuestos.Columns.Add("Precio", "Precio");
        }

        private void btnConsultar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(PATH_ARCHIVO) || !File.Exists(PATH_ARCHIVO))
            {
                MessageBox.Show("No hay datos para mostrar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var list = archivo.ObtenerRepuestosOrdenados();

            // Filtrar por marca seleccionada
            var marca = cmbMarca.SelectedItem?.ToString() ?? string.Empty;
            if (!string.IsNullOrEmpty(marca))
                list = list.Where(r => r.Marca.Equals(marca, StringComparison.OrdinalIgnoreCase)).ToList();

            // Filtrar por origen
            if (optNacional.Checked)
                list = list.Where(r => r.Origen.Equals("Nacional", StringComparison.OrdinalIgnoreCase)).ToList();
            else if (optImportado.Checked)
                list = list.Where(r => r.Origen.Equals("Importado", StringComparison.OrdinalIgnoreCase)).ToList();
            // else optAmbos -> sin filtro adicional

            // Cargar en la grilla
            dgvRepuestos.Rows.Clear();
            foreach (var r in list)
            {
                dgvRepuestos.Rows.Add(r.Codigo, r.Nombre, r.Marca, r.Origen, r.Precio.ToString("F2", CultureInfo.InvariantCulture));
            }
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvRepuestos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
