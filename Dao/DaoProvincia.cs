using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace Dao
{
    
    public class DaoProvincia
    {
        AccesoDatos ds = new AccesoDatos();
        public List<ENT_provincias> ObtenerTodasLasProvincias()
        {
            List<ENT_provincias> lista = new List<ENT_provincias>();
            string consultaSql = "SELECT * FROM Provincias"; 
            DataTable tabla = ds.ObtenerTabla("Provincias", consultaSql);

            foreach (DataRow row in tabla.Rows)
            {
                ENT_provincias provincia = new ENT_provincias();
                provincia.setIdProvincia(Convert.ToInt32(row["idProvincia"]));
                provincia.setNombreProvincia(row["Nombre_provincia"].ToString());

                lista.Add(provincia);
            }

            return lista;
        }


    }
}
