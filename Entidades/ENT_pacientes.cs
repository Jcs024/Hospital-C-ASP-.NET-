using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ENT_pacientes
    {
        private string dni;
        private string nombre;
        private string apellido;
        private string sexo;
        private string nacionalidad;
        private string fecha_nacimiento;
        private string direccion;
        private int idLocalidad;
        private int idProvincia;
        private string correo_electronico;
        private string telefono;
        private string usuario;
        private string contrasena;
        private bool Estado;
        private int idEnfermedad;

        public ENT_pacientes()
        {
            dni = "";
            nombre = "";
            apellido = "";
            sexo = "";
            nacionalidad = "";
            fecha_nacimiento = "";
            direccion = "";
            idLocalidad = -1;
            idProvincia = -1;
            correo_electronico = "";
            telefono = "";
            idEnfermedad = -1;
        }

        public string getDni() { return dni; }
        public void setDni(string dni) { this.dni = dni; }
        public string getNombre() { return nombre; }
        public void setNombre(string nombre) { this.nombre = nombre; }
        public string getApellido() { return apellido; }
        public void setApellido(string apellido) { this.apellido = apellido; }
        public string getSexo() { return sexo; }
        public void setSexo(string sexo) { this.sexo = sexo; }
        public string getNacionalidad() { return nacionalidad; }
        public void setNacionalidad(string nacionalidad) { this.nacionalidad = nacionalidad; }
        public string getFechaNacimiento() { return fecha_nacimiento; }
        public void setFechaNacimiento(string fecha_nacimiento) { this.fecha_nacimiento = fecha_nacimiento; }
        public string getDireccion() { return direccion; }
        public void setDireccion(string direccion) { this.direccion = direccion; }
        public int getIdLocalidad() { return idLocalidad; }
        public void setIdLocalidad(int idLocalidad) { this.idLocalidad = idLocalidad; }
        public int getIdProvincia() { return idProvincia; }
        public void setIdProvincia(int idProvincia) { this.idProvincia = idProvincia; }
        public string getCorreoElectronico() { return correo_electronico; }
        public void setCorreoElectronico(string correo_electronico) { this.correo_electronico = correo_electronico; }
        public string getTelefono() { return telefono; }
        public void setTelefono(string telefono) { this.telefono = telefono; }
        public string getUsuario() { return usuario; }
        public void setUsuario(string usuario) { this.usuario = usuario; }
        public string getContrasena() { return contrasena; }
        public void setContrasena(string contrasena) { this.contrasena = contrasena; }
        public bool getEstado() { return Estado; }
        public void setEstado(bool estado) { this.Estado = estado; }

        public int getIdEnfermedad() { return idEnfermedad; }
        public void setIdEnfermedad(int idEnfermedad) { this.idEnfermedad = idEnfermedad; }

    }
}



