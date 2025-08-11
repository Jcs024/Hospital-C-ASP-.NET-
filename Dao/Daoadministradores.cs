using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace Dao
{
    public class Daoadministradores
    {
        AccesoDatos ds = new AccesoDatos();
        public Boolean existeConsulta(string Consulta)
        {
            String consulta = Consulta;
            return ds.existe(consulta);
        }
        public Boolean existeUsuarioyConstraseña(string Usuario, string Contrasenia)
        {
        
            String consulta = "SELECT usuario,contrasena FROM administradores WHERE usuario = '" + Usuario + "' AND contrasena = '" + Contrasenia + "'";
            return ds.existe(consulta);
        }

        public int agregarAdministrador(ENT_administradores cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosAdministradorAgregar(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarAdministrador");
        }


        private void ArmarParametrosAdministradorAgregar(ref SqlCommand Comando, ENT_administradores cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@dni", SqlDbType.Int);
            SqlParametros.Value = cat.getDni();

            SqlParametros = Comando.Parameters.Add("@nombre", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getNombre();

            SqlParametros = Comando.Parameters.Add("@apellido", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getApellido();

            SqlParametros = Comando.Parameters.Add("@sexo", SqlDbType.Char, 1);
            SqlParametros.Value = cat.getSexo();

            SqlParametros = Comando.Parameters.Add("@nacionalidad", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getNacionalidad();

            SqlParametros = Comando.Parameters.Add("@fecha_nacimiento", SqlDbType.Date);
            SqlParametros.Value = DateTime.Parse(cat.getFechaNacimiento()); //casteo de string a date

            SqlParametros = Comando.Parameters.Add("@direccion", SqlDbType.VarChar, 100);
            SqlParametros.Value = cat.getDireccion();

            SqlParametros = Comando.Parameters.Add("@idLocalidad", SqlDbType.Int);
            SqlParametros.Value = cat.getIdLocalidad();

            SqlParametros = Comando.Parameters.Add("@idProvincia", SqlDbType.Int);
            SqlParametros.Value = cat.getIdProvincia();

            SqlParametros = Comando.Parameters.Add("@correo_electronico", SqlDbType.VarChar, 100);
            SqlParametros.Value = cat.getCorreoElectronico();

            SqlParametros = Comando.Parameters.Add("@telefono", SqlDbType.VarChar, 15);
            SqlParametros.Value = cat.getTelefono();

            SqlParametros = Comando.Parameters.Add("@usuario", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getUsuario();

            SqlParametros = Comando.Parameters.Add("@contrasena", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getContrasena();

        }

        public int modificarAdministrador(ENT_administradores cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosAdministradormodificar(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spmodificarAdministrador");
        }


        public void ArmarParametrosAdministradormodificar(ref SqlCommand Comando, ENT_administradores cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@dni", SqlDbType.NVarChar, 15);
            SqlParametros.Value = cat.getDni();

            SqlParametros = Comando.Parameters.Add("@nombre", SqlDbType.NVarChar, 50);
            SqlParametros.Value = cat.getNombre();

            SqlParametros = Comando.Parameters.Add("@apellido", SqlDbType.NVarChar, 50);
            SqlParametros.Value = cat.getApellido();

            SqlParametros = Comando.Parameters.Add("@sexo", SqlDbType.Char, 1);
            SqlParametros.Value = cat.getSexo();

            SqlParametros = Comando.Parameters.Add("@nacionalidad", SqlDbType.NVarChar, 50);
            SqlParametros.Value = cat.getNacionalidad();

            SqlParametros = Comando.Parameters.Add("@fecha_nacimiento", SqlDbType.Date);
            SqlParametros.Value = DateTime.Parse(cat.getFechaNacimiento());

            SqlParametros = Comando.Parameters.Add("@direccion", SqlDbType.NVarChar, 100);
            SqlParametros.Value = cat.getDireccion();

            SqlParametros = Comando.Parameters.Add("@idLocalidad", SqlDbType.Int);
            SqlParametros.Value = cat.getIdLocalidad();

            SqlParametros = Comando.Parameters.Add("@idProvincia", SqlDbType.Int);
            SqlParametros.Value = cat.getIdProvincia();

            SqlParametros = Comando.Parameters.Add("@correo_electronico", SqlDbType.NVarChar, 100);
            SqlParametros.Value = cat.getCorreoElectronico();

            SqlParametros = Comando.Parameters.Add("@telefono", SqlDbType.NVarChar, 15);
            SqlParametros.Value = cat.getTelefono();

            SqlParametros = Comando.Parameters.Add("@usuario", SqlDbType.NVarChar, 50);
            SqlParametros.Value = cat.getUsuario();

            SqlParametros = Comando.Parameters.Add("@contrasena", SqlDbType.NVarChar, 50);
            SqlParametros.Value = cat.getContrasena();

            SqlParametros = Comando.Parameters.Add("@estado", SqlDbType.Bit);
            SqlParametros.Value = cat.getEstado();
        }

        public string ObtenerNombreAdmin(string usuario)
        {
            string query = "SELECT Nombre + ' ' + Apellido FROM Administradores WHERE Usuario = @Usuario";
            using (SqlConnection conn = new SqlConnection(ds.Getruta()))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                conn.Open();
                object resultado = cmd.ExecuteScalar();
                return resultado != null ? resultado.ToString() : "Administrador no encontrado";
            }
        }

        /*
            USE Grupo11
            GO

            CREATE OR ALTER PROCEDURE[dbo].[spEliminarAdministrador]
            (
            @dni INT
            )
            AS
		    DELETE administradores WHERE dni = @dni
            RETURN
            GO



            USE Grupo11
            GO
            CREATE OR ALTER PROCEDURE[dbo].[spAgregarAdministrador]
            (
            @dni NVARCHAR(15),
            @nombre NVARCHAR(50),
            @apellido NVARCHAR(50),
            @sexo CHAR(1),
            @nacionalidad NVARCHAR(50),
            @fecha_nacimiento DATE,
            @direccion NVARCHAR(100),
            @idLocalidad INT,
            @idProvincia INT,
            @correo_electronico NVARCHAR(100),
            @telefono NVARCHAR(15),
            @usuario NVARCHAR(50),
            @contrasena NVARCHAR(50)
            )
            AS
            INSERT INTO administradores(dni,nombre,apellido,sexo,nacionalidad,fecha_nacimiento,direccion,idLocalidad,idProvincia,correo_electronico,telefono,usuario,contrasena) VALUES(@dni,@nombre,@apellido,@sexo,@nacionalidad,@fecha_nacimiento,@direccion,@idLocalidad,@idProvincia,@correo_electronico,@telefono,@usuario,@contrasena)
            RETURN
            GO
         */

    }
}
