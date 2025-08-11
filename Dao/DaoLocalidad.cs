using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dao
{
    public class DaoLocalidad
    {
        AccesoDatos ds = new AccesoDatos();

        public List<ENT_Localidades> ObtenerTodasLasLocalidades()
        {
            List<ENT_Localidades> lista = new List<ENT_Localidades>();
            string consultaSql = "SELECT * FROM Localidades"; 

            DataTable tabla = ds.ObtenerTabla("Localidades", consultaSql);

            foreach (DataRow row in tabla.Rows)
            {
                ENT_Localidades localidad = new ENT_Localidades();
                localidad.setIdLocalidad(Convert.ToInt32(row["idLocalidad"]));
                localidad.setNombreLocalidad(row["Nombre_Localidad"].ToString());
                localidad.setIdProvincia(Convert.ToInt32(row["idProvincia"]));

                lista.Add(localidad);
            }

            return lista;
        }
    }
}
