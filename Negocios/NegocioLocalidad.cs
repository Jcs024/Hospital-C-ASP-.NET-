using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioLocalidad
    {
        DaoLocalidad daoLocalidad = new DaoLocalidad();

        public List<ENT_Localidades> ObtenerLocalidades()
        {
            return daoLocalidad.ObtenerTodasLasLocalidades();
        }
    }
}
