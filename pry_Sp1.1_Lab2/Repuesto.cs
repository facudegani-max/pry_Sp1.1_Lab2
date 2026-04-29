using System;

namespace pry_Sp1._1_Lab2
{
    /// <summary>
    /// Representa un repuesto con sus propiedades básicas.
    /// </summary>
    public class Repuesto
    {
        // Código del repuesto (string según la consigna)
        public string Codigo { get; set; } = string.Empty;

        // Nombre del repuesto
        public string Nombre { get; set; } = string.Empty;

        // Marca (Marca A, Marca B, ...)
        public string Marca { get; set; } = string.Empty;

        // Precio decimal
        public decimal Precio { get; set; }

        // Origen: "Nacional" o "Importado"
        public string Origen { get; set; } = string.Empty;
    }
}
