using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioProvincia
    {
        DaoProvincia daoProvincia = new DaoProvincia();

        public List<ENT_provincias> ObtenerProvincias()
        {
            return daoProvincia.ObtenerTodasLasProvincias();
        }
    }
}
