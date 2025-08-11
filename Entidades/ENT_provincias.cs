using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ENT_provincias
    {
        private int idProvincia;
        private string Nombre_provincia;

        public ENT_provincias()
        {
            idProvincia = -1;
            Nombre_provincia = "";
        }
        //SETS
        public void setIdProvincia(int idProvincia) { this.idProvincia = idProvincia;}
        public void setNombreProvincia(string Nombre_provincia) { this.Nombre_provincia = Nombre_provincia;}

        //GETS
        public int getIdProvincia() {return idProvincia;}
        public string getNombreProvincia() {return Nombre_provincia;}
        
        public int IdProvincia
        {
            get { return getIdProvincia(); }
            set { setIdProvincia(value); }
        }

        public string NombreProvincia
        {
            get { return getNombreProvincia(); }
            set { setNombreProvincia(value); }
        }

    }
}
