using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ENT_Localidades
    {
        private int idLocalidad;
        private string Nombre_Localidad;
        private int idProvincia;

        public ENT_Localidades()
        {
            idLocalidad = -1;
            Nombre_Localidad = "";
            idProvincia = -1;
        }

        //SETS
        public void setIdLocalidad(int idLocalidad) {this.idLocalidad = idLocalidad;}
        public void setNombreLocalidad(string Nombre_Localidad) {this.Nombre_Localidad = Nombre_Localidad;}
        public void setIdProvincia(int idProvincia) { this.idProvincia = idProvincia; }
       
        //GETS
        public int getIdLocalidad() { return idLocalidad; }
        public string getNombreLocalidad() {return Nombre_Localidad;}
        public int getIdProvincia() {return idProvincia;}

        public int IdLocalidad
        {
            get { return getIdLocalidad(); }
            set { setIdLocalidad(value); }
        }

        public string NombreLocalidad
        {
            get { return getNombreLocalidad(); }
            set { setNombreLocalidad(value); }
        }

    }
}
