using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PACRIGIS.Services
{
    public static class ListasPACRIGIS
    {
        public static List<string> CondicionJuridica => new() 
        { 
            "Propietario",
            "Posesionario",
            "Ocupante"
        };

        public static List<string> NaturalezaTitular => new() 
        { 
            "Persona Natural",
            "Persona Jurídica",
            "Entidad Pública"
        };

        public static List<string> TipoPredio => new() 
        { 
            "Rural",
            "Urbano"
        };

        public static List<string> LadoCarretera => new() 
        { 
            "Derecho",
            "Izquierdo"
        };

        public static List<string> SituacionPredio => new() 
        { 
            "Liberado",
            "En Trámite",
            "Pendiente"
        };

        public static List<string> EstadoPredio => new() 
        { 
            "Sin Expediente",
            "En Proceso",
            "Concluido"
        };

        public static List<string> DocumentoPropiedad => new() 
        { 
            "Título de Propiedad",
            "Escritura Pública",
            "Declaración Jurada",
            "Ninguno"
        };

        public static List<string> TipoAdquisicion => new() 
        { 
            "Trato Directo",
            "Expropiación"
        };
    }
}
