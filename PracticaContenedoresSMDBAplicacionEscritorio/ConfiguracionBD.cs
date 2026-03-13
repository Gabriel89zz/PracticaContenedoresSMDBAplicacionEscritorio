using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaContenedoresSMDBAplicacionEscritorio
{
    public static class ConfiguracionBD
    {
        // Cadena de conexión para el contenedor de SQL Server (Metal)
        public static string CadenaSQL = "Server=localhost,1434;Database=MusicaDB;User Id=sa;Password=SqlPassword123!;TrustServerCertificate=True;";

        // Cadena de conexión para el contenedor de MariaDB (Shoegaze)
        public static string CadenaMariaDB = "Server=localhost;Port=3307;Database=MusicaDB;Uid=devuser;Pwd=Bankai123!;";
    }
}
