using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PACRIGIS.Services
{
    public static class DominiosPACRIGIS
    {
        // === Identificación ===
        public static List<string> CondicionJuridica => new List<string>
        {
            "Ocupante (Tercera disposición)",
            "Comunero",
            "Poseedor",
            "Propietario",
            "Posesionaro"
        };

        public static List<string> NaturalezaTitular => new List<string>
        {
            "Natural",
            "Jurídica"
        };

        public static List<string> TipoPredio => new List<string>
        {
            "Rural",
            "Urbano"
        };

        public static List<string> LadoCarretera => new List<string>
        {
            "Derecho",
            "Izquierdo",
            "Derecho / Izquierdo"
        };

        public static List<string> SituacionPredio => new List<string>
        {
            "Liberado",
            "No liberado"
        };

        public static List<string> EstadoPredio => new List<string>
        {
            "Sin expediente",
            "En elaboración de expediente",
            "Con expediente",
            "En tasación"
        };

        public static List<string> DocumentoPropiedad => new List<string>
        {
            "Declaración Jurada",
            "Constancia de Comunero",
            "Partida Registral",
            "Constancia de Posesión"
        };

        public static List<string> TipoAdquisicion => new List<string>
        {
            "Trato Directo",
            "Expropiación",
            "Mejoras",
            "Transferencia / Inmatriculación"
        };

        // === Ejemplo futuros (Tasación, Pago, Saneamiento) ===
        public static List<string> TipoMoneda => new List<string>
        {
            "Soles",
            "Dólares"
        };

        public static List<string> EstadoPago => new List<string>
        {
            "Pendiente",
            "Cancelado",
            "En proceso"
        };
    }
}
