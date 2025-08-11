using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ENT_medicos
    {
        private int idMedicos;
        private string legajo;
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
        private int idEspecialidad;
        private string dias_atencion;
        private int horario_inicio;
        private int horario_fin;
        private string usuario;
        private string contrasena;
        private bool Estado;

        public ENT_medicos()
        {
            legajo = "";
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
            idEspecialidad = -1;
            dias_atencion = "";
            horario_inicio = -1; 
            horario_fin = -1; 
            usuario = "";
            contrasena = "";
        }

        public string getIdMedicos() { return idMedicos.ToString(); }
        public string getLegajo() { return legajo; }
        public string getDni() { return dni; }
        public string getNombre() { return nombre; }
        public string getApellido() { return apellido; }
        public string getSexo() { return sexo; }
        public string getNacionalidad() { return nacionalidad; }
        public string getFecha_nacimiento() { return fecha_nacimiento; }
        public string getDireccion() { return direccion; }
        public int getIdLocalidad() { return idLocalidad; }
        public int getIdProvincia() { return idProvincia; }
        public string getCorreo_electronico() { return correo_electronico; }
        public string getTelefono() { return telefono; }
        public int getIdEspecialidad() { return idEspecialidad; }
        public string getDias_atencion() { return dias_atencion; }
        public int getHorario_inicio() { return horario_inicio; }
        public int getHorario_fin() { return horario_fin; }
        public string getUsuario() { return usuario; }
        public string getContrasena() { return contrasena; }
        public bool getEstado() { return Estado; }



        public void setIdMedicos(int idMedicos) { this.idMedicos = idMedicos; }
        public void setLegajo(string legajo) { this.legajo = legajo; }
        public void setDni(string dni) { this.dni = dni; }
        public void setNombre(string nombre) { this.nombre = nombre; }
        public void setApellido(string apellido) { this.apellido = apellido; }
        public void setSexo(string sexo) { this.sexo = sexo; }
        public void setNacionalidad(string nacionalidad) { this.nacionalidad = nacionalidad; }
        public void setFecha_nacimiento(string fecha_nacimiento) { this.fecha_nacimiento = fecha_nacimiento; }
        public void setDireccion(string direccion) { this.direccion = direccion; }
        public void setIdLocalidad(int idLocalidad) { this.idLocalidad = idLocalidad; }
        public void setIdProvincia(int idProvincia) { this.idProvincia = idProvincia; }
        public void setCorreo_electronico(string correo_electronico) { this.correo_electronico = correo_electronico; }
        public void setTelefono(string telefono) { this.telefono = telefono; }
        public void setIdEspecialidad(int idEspecialidad) { this.idEspecialidad = idEspecialidad; }
        public void setDias_atencion(string dias_atencion) { this.dias_atencion = dias_atencion; }
        public void setHorario_inicio(int horario_inicio) { this.horario_inicio = horario_inicio; }
        public void setHorario_fin(int horario_fin) { this.horario_fin = horario_fin; }
        public void setUsuario(string usuario) { this.usuario = usuario; }
        public void setContrasena(string contrasena) { this.contrasena = contrasena; }
        public void setEstado(bool estado) { this.Estado = estado; }
    }
}


