using System;
using System.Globalization;
using System.Windows.Forms;

namespace pry_Sp1._1_Lab2
{
    /// <summary>
    /// Formulario principal para cargar repuestos.
    /// </summary>
    public partial class frmCarga : Form
    {
        // Nombre del archivo usado por la aplicación
        private string PATH_ARCHIVO = "Repuestos.txt";

        private readonly Archivo archivo = new Archivo();

        public frmCarga()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Configurar archivo
            archivo.NombreArchivo = PATH_ARCHIVO;

            //Limpiar archivo al iniciar la aplicación
            if (System.IO.File.Exists(PATH_ARCHIVO))
            {
                System.IO.File.Delete(PATH_ARCHIVO);
            }

            // Cargar marcas
            cmbMarca.Items.Clear();
            cmbMarca.Items.Add("Marca A");
            cmbMarca.Items.Add("Marca B");
            cmbMarca.Items.Add("Marca C");
            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarca.SelectedIndex = 0;

            // Seleccionar origen por defecto
            optNacional.Checked = true;

            LimpiarFormulario();
        }

        /// <summary>
        /// Limpia los controles del formulario y deja el foco en txtCodigo.
        /// </summary>
        private void LimpiarFormulario()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            cmbMarca.SelectedIndex = 0;
            optNacional.Checked = true;
            txtCodigo.Focus();
        }

        private void btnAceptar_Click(object? sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Código obligatorio", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Nombre obligatorio", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                !decimal.TryParse(txtPrecio.Text, System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out var precio))
            {
                MessageBox.Show("Precio obligatorio y debe ser un número válido (usar punto como separador decimal)", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return;
            }

            // Verificar código repetido
            if (archivo.BuscarCodigoRepuesto(txtCodigo.Text))
            {
                MessageBox.Show("Ya existe un repuesto con ese código", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            // Crear objeto Repuesto y grabar
            var rep = new Repuesto
            {
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Marca = cmbMarca.SelectedItem?.ToString() ?? string.Empty,
                Precio = precio,
                Origen = optNacional.Checked ? "Nacional" : "Importado"
            };

            var ok = archivo.GrabarRepuesto(rep);
            if (ok)
            {
                MessageBox.Show("Repuesto grabado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error al grabar el repuesto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnConsultar_Click(object? sender, EventArgs e)
        {
            // Abrir formulario de consulta y pasar la ruta del archivo
            var f2 = new frmConsulta(PATH_ARCHIVO);
            f2.ShowDialog();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
