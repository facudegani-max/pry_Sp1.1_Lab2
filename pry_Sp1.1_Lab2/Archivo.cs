using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pry_Sp1._1_Lab2
{
 
    public class Archivo
    {
        public string NombreArchivo { get; set; } = string.Empty;

        /// <summary>
        /// Graba un repuesto en modo append. Devuelve true si se grabó correctamente.
        /// </summary>
        public bool GrabarRepuesto(Repuesto repuesto)
        {
            if (string.IsNullOrEmpty(NombreArchivo))
                throw new InvalidOperationException("NombreArchivo no está configurado.");

            try
            {
                using (var sw = new StreamWriter(NombreArchivo, append: true))
                {
                    // Usar CultureInfo.InvariantCulture para el separador decimal
                    var line = string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3:F2},{4}",
                        repuesto.Codigo, repuesto.Nombre, repuesto.Marca, repuesto.Precio, repuesto.Origen);
                    sw.WriteLine(line);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Devuelve true si ya existe un repuesto con el código indicado.
        /// </summary>
        public bool BuscarCodigoRepuesto(string codigo)
        {
            if (string.IsNullOrEmpty(NombreArchivo) || !File.Exists(NombreArchivo))
                return false;

            try
            {
                using (var sr = new StreamReader(NombreArchivo))
                {
                    string? line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        var parts = line.Split(',');
                        if (parts.Length < 1)
                            continue;

                        if (parts[0].Equals(codigo, StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                }
            }
            catch
            {
                // En caso de error asumimos que no existe
            }

            return false;
        }

        /// <summary>
        /// Lee todos los repuestos del archivo y devuelve la lista.
        /// </summary>
        public List<Repuesto> ObtenerRepuestos()
        {
            var list = new List<Repuesto>();
            if (string.IsNullOrEmpty(NombreArchivo) || !File.Exists(NombreArchivo))
                return list;

            try
            {
                using (var sr = new StreamReader(NombreArchivo))
                {
                    string? line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        var parts = line.Split(',');
                        if (parts.Length < 5)
                            continue;

                        var codigo = parts[0];
                        var nombre = parts[1];
                        var marca = parts[2];
                        if (!decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out var precio))
                            continue;
                        var origen = parts[4];

                        list.Add(new Repuesto
                        {
                            Codigo = codigo,
                            Nombre = nombre,
                            Marca = marca,
                            Precio = precio,
                            Origen = origen
                        });
                    }
                }
            }
            catch
            {
                // Ignorar errores y devolver lo leido hasta el momento
            }

            return list;
        }

        /// <summary>
        /// Devuelve la lista ordenada por Nombre ascendente.
        /// </summary>
        public List<Repuesto> ObtenerRepuestosOrdenados()
        {
            var list = ObtenerRepuestos();
            // Usar OrderBy para simplicidad
            return list.OrderBy(r => r.Nombre, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }
}
