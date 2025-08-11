using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Dao
{
    public class DaoMedicos
    {
        AccesoDatos ds = new AccesoDatos();
        public Boolean existeConsulta(string Consulta)
        {
            String consulta = Consulta;
            return ds.existe(consulta);
        }
        public Boolean existeUsuarioyConstraseña(string Usuario, string Contrasenia)
        {
            String consulta = "SELECT usuario,contrasena FROM medicos WHERE usuario = '" + Usuario + "' AND contrasena = '" + Contrasenia + "'";
            return ds.existe(consulta);
        }
        public Boolean existeDNI(ENT_medicos dni)
        {
            String consulta = "Select * from medicos where dni=" + dni.getDni();
            return ds.existe(consulta);
        }

        public DataTable getTablaPorDNI(ENT_medicos dni)
        {
            string consulta = @"
            SELECT dni, nombre AS 'Nombre', apellido AS 'Apellido',
            sexo AS 'Sexo',nacionalidad AS 'Nacionalidad',fecha_nacimiento AS 'Fecha de Nacimiento',
            direccion AS 'Direccion',idLocalidad AS 'Localidad',idProvincia AS 'Provincia',
            correo_electronico AS 'Correo Electronico',telefono AS 'Telefono',usuario AS 'Usuario',
            contrasena AS 'Contrasena',idEspecialidad AS 'Especialidad'
            FROM medicos
            WHERE dni = " + dni.getDni();

            DataTable tabla = ds.ObtenerTabla("medicos", consulta);
            return tabla;
        }
        public DataTable getTablaMedicosCompleta()
        {
            DataTable tabla = ds.ObtenerTabla("medicos", "Select * from medicos");
            return tabla;
        }
        public int agregaMedicos(ENT_medicos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosTurnosAgregar(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarMedicos");
        }
        public int eliminarMedico(string dni)
        {
            SqlCommand comando = new SqlCommand();
            comando.Parameters.AddWithValue("@dni", dni);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spEliminarMedicos");
        }

        public DataTable obtenerHorarioInicioMedico(string legajo)
        { 
            DataTable tabla = ds.ObtenerTabla("Medicos", "SELECT HORARIO_INICIO, HORARIO_FIN FROM Medicos Where ESTADO=1 AND LEGAJO = " + legajo);
            return tabla;
        }


        public int agregarMedicamentos(ENT_medicamentos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosMedicamentosAgregar(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarMedicamentos");
        }

        public int darBajaTurnos(ENT_turnos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosMedicosDarBaja(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spDarBajaLogica_Turnos");
        }

        public int darBajaMedicamentos(ENT_medicamentos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosMedicamentosDarBaja(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spDarBajaLogica_Medicamento");
        }

        public int spCargarStockMedicamentos(ENT_medicamentos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosCargarStock(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spCargarStockMedicamentos");
        }

        public int darAltaMedicamentos(ENT_medicamentos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosMedicamentosDarAlta(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spDarAltaLogica_Medicamento");
        }
        public int darBajaAlta(ENT_turnos cat) //REFEREMCOA
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosTurnosDarAlta(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spDarAltaLogica_Turnos");
        }

        public DataTable getTablaTurnos(string atendido)
        {
            string consulta = @"SELECT * FROM turnos WHERE Atendido = '" + atendido + "'";

            DataTable tabla = ds.ObtenerTabla("Turnos", consulta);
            return tabla;
        }
        public DataTable getTablaTurnosporDNI(string dni, string atendido = "1")
        {
            string consulta = @"SELECT * FROM turnos  WHERE Atendido = '" + atendido + "' AND paciente_dni = '" + dni + "'";

            DataTable tabla = ds.ObtenerTabla("Turnos", consulta);
            return tabla;
        }

        public DataTable getTablaPorIDyLegajoyEspecialidadyPaciente(string id, string legajo, string especialidad, string DNIpaciente, string fechaInicio,
    string fechaFin, string atendido)
        {

            string consulta = @"SELECT * FROM Turnos ";

            

            consulta += " WHERE atendido = '" + atendido + "' ";


            if (id != "-1")
            {
                consulta += " AND idTurno = '" + id + "' ";
            }
            if (legajo != "-1")
            {
                consulta += " AND medico_legajo = '" + legajo + "' ";
            }
            if (especialidad != "-1")
            {
                consulta += " AND especialidad = '" + especialidad + "' ";
            }
            if (DNIpaciente != "-1")
            {
                consulta += " AND paciente_dni = '" + DNIpaciente + "' ";
            }

            
            if (!string.IsNullOrEmpty(fechaInicio) && !string.IsNullOrEmpty(fechaFin))
            {
                consulta += " AND dia BETWEEN '" + DateTime.Parse(fechaInicio).ToString("yyyy-MM-dd") +
                            "' AND '" + DateTime.Parse(fechaFin).ToString("yyyy-MM-dd") + "'";
            }
            else if (!string.IsNullOrEmpty(fechaInicio))
            {
                consulta += " AND dia = '" + DateTime.Parse(fechaInicio).ToString("yyyy-MM-dd") + "'";
            }

            
            DataTable tabla = ds.ObtenerTabla("Turnos", consulta);
            return tabla;
        }

        private void ArmarParametrosTurnosAgregar(ref SqlCommand Comando, ENT_medicos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@legajo", SqlDbType.Char, 4);
            SqlParametros.Value = cat.getLegajo();

            SqlParametros = Comando.Parameters.Add("@dni", SqlDbType.Char, 8);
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
            SqlParametros.Value = DateTime.Parse(cat.getFecha_nacimiento()); // Casteo de string a date

            SqlParametros = Comando.Parameters.Add("@direccion", SqlDbType.VarChar, 100);
            SqlParametros.Value = cat.getDireccion();

            SqlParametros = Comando.Parameters.Add("@idLocalidad", SqlDbType.Int);
            SqlParametros.Value = cat.getIdLocalidad();

            SqlParametros = Comando.Parameters.Add("@idProvincia", SqlDbType.Int);
            SqlParametros.Value = cat.getIdProvincia();

            SqlParametros = Comando.Parameters.Add("@correo_electronico", SqlDbType.VarChar, 100);
            SqlParametros.Value = cat.getCorreo_electronico();

            SqlParametros = Comando.Parameters.Add("@telefono", SqlDbType.VarChar, 15);
            SqlParametros.Value = cat.getTelefono();

            SqlParametros = Comando.Parameters.Add("@idEspecialidad", SqlDbType.Int);
            SqlParametros.Value = cat.getIdEspecialidad();

            SqlParametros = Comando.Parameters.Add("@dias_atencion", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getDias_atencion();

            SqlParametros = Comando.Parameters.Add("@horario_inicio", SqlDbType.Int);
            SqlParametros.Value = cat.getHorario_inicio();

            SqlParametros = Comando.Parameters.Add("@horario_fin", SqlDbType.Int);
            SqlParametros.Value = cat.getHorario_fin();

            SqlParametros = Comando.Parameters.Add("@usuario", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getUsuario();

            SqlParametros = Comando.Parameters.Add("@contrasena", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getContrasena();
        }

        private void ArmarParametrosMedicamentosAgregar(ref SqlCommand Comando, ENT_medicamentos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@nombre", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getNombre();

            SqlParametros = Comando.Parameters.Add("@precio", SqlDbType.Float);
            SqlParametros.Value = cat.getPrecio();

            SqlParametros = Comando.Parameters.Add("@stock", SqlDbType.Int);
            SqlParametros.Value = int.Parse(cat.getStock());
        }


        private void ArmarParametrosMedicosDarBaja(ref SqlCommand Comando, ENT_turnos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@idTurno", SqlDbType.Int);
            SqlParametros.Value = cat.getIdTurno();
        }

        private void ArmarParametrosMedicamentosDarBaja(ref SqlCommand Comando, ENT_medicamentos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@idMedicamento", SqlDbType.Int);
            SqlParametros.Value = cat.getIdMedicamento();
        }



        private void ArmarParametrosCargarStock(ref SqlCommand Comando, ENT_medicamentos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@idMedicamento", SqlDbType.Int);
            SqlParametros.Value = cat.getIdMedicamento();

            SqlParametros = Comando.Parameters.Add("@cantidad", SqlDbType.Int);
            SqlParametros.Value = cat.getStock();
        }

        private void ArmarParametrosMedicamentosDarAlta(ref SqlCommand Comando, ENT_medicamentos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@idMedicamento", SqlDbType.Int);
            SqlParametros.Value = cat.getIdMedicamento();
        }

        private void ArmarParametrosTurnosDarAlta(ref SqlCommand Comando, ENT_turnos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@idTurno", SqlDbType.Int);
            SqlParametros.Value = cat.getIdTurno();
        }

        public int modificarMedico(ENT_medicos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosMedicomodificar(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spmodificarMedico");
        }
        public void ArmarParametrosMedicomodificar(ref SqlCommand Comando, ENT_medicos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@idMedicos", SqlDbType.Int);
            SqlParametros.Value = cat.getIdMedicos();

            SqlParametros = Comando.Parameters.Add("@legajo", SqlDbType.VarChar, 4);
            SqlParametros.Value = cat.getLegajo();

            SqlParametros = Comando.Parameters.Add("@dni", SqlDbType.Char, 8);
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
            SqlParametros.Value = DateTime.Parse(cat.getFecha_nacimiento());

            SqlParametros = Comando.Parameters.Add("@direccion", SqlDbType.VarChar, 100);
            SqlParametros.Value = cat.getDireccion();

            SqlParametros = Comando.Parameters.Add("@idLocalidad", SqlDbType.Int);
            SqlParametros.Value = cat.getIdLocalidad();

            SqlParametros = Comando.Parameters.Add("@idProvincia", SqlDbType.Int);
            SqlParametros.Value = cat.getIdProvincia();

            SqlParametros = Comando.Parameters.Add("@correo_electronico", SqlDbType.NVarChar, 100);
            SqlParametros.Value = cat.getCorreo_electronico();

            SqlParametros = Comando.Parameters.Add("@telefono", SqlDbType.VarChar, 15);
            SqlParametros.Value = cat.getTelefono();

            SqlParametros = Comando.Parameters.Add("@idEspecialidad", SqlDbType.Int);
            SqlParametros.Value = cat.getIdEspecialidad();

            SqlParametros = Comando.Parameters.Add("@dias_atencion", SqlDbType.VarChar, 100);
            SqlParametros.Value = cat.getDias_atencion();

            SqlParametros = Comando.Parameters.Add("@horario_inicio", SqlDbType.Int);
            SqlParametros.Value = cat.getHorario_inicio();

            SqlParametros = Comando.Parameters.Add("@horario_fin", SqlDbType.Int);
            SqlParametros.Value = cat.getHorario_fin();

            SqlParametros = Comando.Parameters.Add("@usuario", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getUsuario();

            SqlParametros = Comando.Parameters.Add("@contrasena", SqlDbType.VarChar, 50);
            SqlParametros.Value = cat.getContrasena();

            SqlParametros = Comando.Parameters.Add("@estado", SqlDbType.Bit);
            SqlParametros.Value = cat.getEstado();
        }

        public string ObtenerNombreMedico(string usuario)
        {
            string query = "SELECT Nombre + ' ' + Apellido FROM Medicos WHERE Usuario = @Usuario";
            using (SqlConnection conn = new SqlConnection(ds.Getruta()))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                conn.Open();
                object resultado = cmd.ExecuteScalar();
                return resultado != null ? resultado.ToString() : "Médico no encontrado";
            }
        }

    }
}
/*
 
CREATE OR ALTER PROCEDURE [dbo].[spDarBajaLogica_Turnos]
(
	@idTurno INT
)
AS
BEGIN
    UPDATE turnos
    SET Atendido = 0
    WHERE idTurno = @idTurno;
END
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
CREATE OR ALTER PROCEDURE [dbo].[spAgregarMedicos]
(
	@legajo NVARCHAR(10),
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
    @horario_atencion NVARCHAR(50),
	@usuario NVARCHAR(50),
	@contrasena NVARCHAR(50)


)
AS
INSERT INTO medicos(legajo,dni,nombre,apellido,sexo,nacionalidad,fecha_nacimiento,direccion,idLocalidad,idProvincia,correo_electronico,telefono,idEspecialidad,dias_atencion,horario_atencion,usuario,contrasena) 
VALUES(@legajo,@dni,@nombre,@apellido,@sexo,@nacionalidad,@fecha_nacimiento,@direccion,@idLocalidad,@idProvincia,@correo_electronico,@telefono,@idEspecialidad,@dias_atencion,@horario_atencion,@usuario,@contrasena)
RETURN
GO



*/