using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dao
{
    public class AccesoDatos
    {
        private string ruta;

        public string Getruta() { return ruta; }
        public void SetEdad(string value) { ruta = value; }

        public AccesoDatos()
        {
            ruta = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Grupo11;Integrated Security=True";
        }

        public SqlConnection ObtenerConexion()
        {
            SqlConnection cn = new SqlConnection(ruta);
            try
            {
                cn.Open();
                return cn;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        private SqlDataAdapter ObtenerAdaptador(String consultaSql, SqlConnection cn)
        {
            SqlDataAdapter adaptador;
            try
            {
                adaptador = new SqlDataAdapter(consultaSql, cn);
                return adaptador;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public DataTable ObtenerTabla(String NombreTabla, String Sql)
        {
            DataSet ds = new DataSet();
            SqlConnection Conexion = ObtenerConexion();
            SqlDataAdapter adp = ObtenerAdaptador(Sql, Conexion);
            adp.Fill(ds, NombreTabla);
            Conexion.Close();
            return ds.Tables[NombreTabla];
        }

        public int EjecutarProcedimientoAlmacenado(SqlCommand Comando, String NombreSP)
        {
            int FilasCambiadas;
            SqlConnection Conexion = ObtenerConexion();
            SqlCommand cmd = new SqlCommand();
            cmd = Comando;
            cmd.Connection = Conexion;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = NombreSP;
            FilasCambiadas = cmd.ExecuteNonQuery();
            Conexion.Close();
            return FilasCambiadas;
        }

        public Boolean existe(String consulta)
        {
            Boolean estado = false;
            SqlConnection Conexion = ObtenerConexion();
            SqlCommand cmd = new SqlCommand(consulta, Conexion);
            SqlDataReader datos = cmd.ExecuteReader();
            if (datos.Read())
            {                
                estado = true;
            }
            return estado;
        }

        public int ObtenerMaximo(String consulta)
        {
            int max = 0;
            SqlConnection Conexion = ObtenerConexion();
            SqlCommand cmd = new SqlCommand(consulta, Conexion);
            SqlDataReader datos = cmd.ExecuteReader();
            if (datos.Read())
            {
                max = Convert.ToInt32(datos[0].ToString());
            }
            return max;
        }

        public DataTable CargarConsulta(string consultaSQL)
        {
            DataTable resultado = new DataTable();
            SqlConnection conexion = ObtenerConexion();

            if (conexion != null)
            {
                try
                {
                    SqlDataAdapter adaptador = ObtenerAdaptador(consultaSQL, conexion);
                    if (adaptador != null)
                    {
                        adaptador.Fill(resultado);
                    }
                }
                catch (Exception ex)
                {
                    // Manejo de errores: podrías registrar el error aquí
                    Console.WriteLine($"Error al cargar la consulta: {ex.Message}");
                }
                finally
                {
                    conexion.Close(); // Asegúrate de cerrar la conexión
                }
            }

            return resultado;
        }

    }
}

/*
 
-- Procedimientos almacenados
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

USE Grupo11
GO
CREATE OR ALTER PROCEDURE [dbo].[spEliminarPacientes]
(
    @dni INT
)
AS
DELETE FROM pacientes WHERE dni = @dni
RETURN
GO

USE Grupo11
GO
CREATE OR ALTER PROCEDURE [dbo].[spEliminarMedicos]
(
    @dni INT
)
AS
DELETE FROM medicos WHERE dni = @dni
RETURN
GO

USE Grupo11
GO
CREATE OR ALTER PROCEDURE [dbo].[spAgregarPacientes]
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
    @telefono NVARCHAR(15)
)
AS
INSERT INTO pacientes(dni, nombre, apellido, sexo, nacionalidad, fecha_nacimiento, direccion, idLocalidad, idProvincia, correo_electronico, telefono) 
VALUES(@dni, @nombre, @apellido, @sexo, @nacionalidad, @fecha_nacimiento, @direccion, @idLocalidad, @idProvincia, @correo_electronico, @telefono)
RETURN
GO

USE Grupo11
GO
CREATE OR ALTER PROCEDURE [dbo].[spAgregarMedicos]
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
    @idEspecialidad INT,
    @dias_atencion NVARCHAR(50),
    @horario_atencion NVARCHAR(50)
)
AS
INSERT INTO medicos(dni, nombre, apellido, sexo, nacionalidad, fecha_nacimiento, direccion, idLocalidad, idProvincia, correo_electronico, telefono, idEspecialidad, dias_atencion, horario_atencion) 
VALUES(@dni, @nombre, @apellido, @sexo, @nacionalidad, @fecha_nacimiento, @direccion, @idLocalidad, @idProvincia, @correo_electronico, @telefono, @idEspecialidad, @dias_atencion, @horario_atencion)
RETURN
GO
 
 */