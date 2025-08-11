using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace Dao
{
    public class Daopacientes
    {
        AccesoDatos ds = new AccesoDatos();

        public Boolean existeConsulta(string Consulta)
        {
            String consulta = Consulta;
            return ds.existe(consulta);
        }

        public Boolean existeUsuarioyConstraseña(string Usuario, string Contrasenia)
        {
            String consulta = "SELECT usuario,contrasena FROM pacientes WHERE usuario = '" + Usuario + "' AND contrasena = '" + Contrasenia + "'";
            return ds.existe(consulta);
        }

        public int eliminarPaciente(string dni)
        {
            SqlCommand comando = new SqlCommand();
            comando.Parameters.AddWithValue("@dni", dni);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spEliminarPacientes");
        }

        private void ArmarParametrosPacienteAgregar(ref SqlCommand Comando, ENT_pacientes cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@dni", SqlDbType.VarChar, 15);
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

        public int agregarPaciente(ENT_pacientes cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosPacienteAgregar(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarPacientes");
        }

        public int modificarPaciente(ENT_pacientes cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosAdministradormodificar(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spModificarPaciente");
        }

        public void ArmarParametrosAdministradormodificar(ref SqlCommand Comando, ENT_pacientes cat)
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

        public DataTable obtenerPacientePorDni(string dni)
        {
            DataTable tabla = ds.ObtenerTabla("Pacientes", "SELECT * FROM Pacientes Where Estado=1 AND dni = " + dni);

            return tabla;
        }

        public ENT_pacientes GetPaciente(ENT_pacientes cat)
        {
            DataTable tabla = ds.ObtenerTabla("pacientes", "Select * from pacientes where dni=" + cat.getDni());
            cat.setDni(tabla.Rows[0][0].ToString());
            cat.setNombre(tabla.Rows[0][1].ToString());
            cat.setApellido(tabla.Rows[0][2].ToString());
            cat.setSexo(tabla.Rows[0][4].ToString());
            cat.setNacionalidad(tabla.Rows[0][5].ToString());
            cat.setFechaNacimiento(tabla.Rows[0][6].ToString());
            cat.setDireccion(tabla.Rows[0][7].ToString());
            cat.setIdLocalidad(Convert.ToInt32(tabla.Rows[0][8].ToString()));
            cat.setIdProvincia(Convert.ToInt32(tabla.Rows[0][9].ToString()));
            cat.setCorreoElectronico(tabla.Rows[0][10].ToString());
            cat.setTelefono(tabla.Rows[0][11].ToString());
            cat.setUsuario(tabla.Rows[0][12].ToString());
            cat.setContrasena(tabla.Rows[0][13].ToString());
            
            return cat;
        }


        public Boolean existeDNI(ENT_pacientes dni)
        {
            String consulta = "Select * from pacientes where dni=" + dni.getDni();
            return ds.existe(consulta);
        }
        public DataTable getTablaPorDNI(ENT_pacientes dni)
        {
            string consulta = @"
            SELECT dni, nombre AS 'Nombre', apellido AS 'Apellido',
            sexo AS 'Sexo',nacionalidad AS 'Nacionalidad',fecha_nacimiento AS 'Fecha de Nacimiento',
            direccion AS 'Direccion',idLocalidad AS 'Localidad',idProvincia AS 'Provincia',
            correo_electronico AS 'Correo Electronico',telefono AS 'Telefono',usuario AS 'Usuario',
            contrasena AS 'Contrasena'
            FROM pacientes
            WHERE dni = " + dni.getDni();

            DataTable tabla = ds.ObtenerTabla("pacientes", consulta);
            return tabla;
        }

        

        public DataTable getTablaPacientesCompleta()
        {
            DataTable tabla = ds.ObtenerTabla("pacientes", "Select * from pacientes");
            return tabla;
        }


        public DataTable getTablaPorIDyLegajoyEspecialidadyPaciente(string id, string legajo, string especialidad, string DNIpaciente, string atendido = "0")
        {

            string consulta = @"SELECT * FROM Turnos ";

            int cont = 0;

            if (id != "-1")
            {
                if (cont == 0)
                {
                    consulta += " WHERE idTurno = '" + id + "' ";
                    cont++;
                }
                else
                {
                    consulta += " AND idTurno = '" + id + "' ";
                }
            }
            if (legajo != "-1")
            {
                if (cont == 0)
                {
                    consulta += " WHERE medico_legajo = '" + legajo + "' ";
                    cont++;
                }
                else
                {
                    consulta += " AND medico_legajo = '" + legajo + "' ";
                }
            }
            if (especialidad != "-1")
            {
                if (cont == 0)
                {
                    consulta += " WHERE especialidad = '" + especialidad + "' ";
                    cont++;
                }
                else
                {
                    consulta += " AND especialidad = '" + especialidad + "' ";
                }
            }
            if (DNIpaciente != "-1")
            {
                if (cont == 0)
                {
                    consulta += " WHERE paciente_dni = '" + DNIpaciente + "' ";
                    cont++;
                }
                else
                {
                    consulta += " AND paciente_dni = '" + DNIpaciente + "' ";
                }
            }

            if (cont == 0)
            {
                consulta += " WHERE Atendido = 1";
            }
            else
            {
                consulta += " AND Atendido = " + atendido;
            }


            DataTable tabla = ds.ObtenerTabla("Turnos", consulta);
            return tabla;
        }

        public int darBajaTurnos(ENT_turnos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosMedicosDarBaja(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spDarBajaLogica_Turnos");
        }
        private void ArmarParametrosMedicosDarBaja(ref SqlCommand Comando, ENT_turnos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@idTurno", SqlDbType.Int);
            SqlParametros.Value = cat.getIdTurno();
        }

        public int modificarTurno(ENT_turnos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosPacientesmodificar(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spmodificarTurnoPacienteDiayHorario");
        }

        public void ArmarParametrosPacientesmodificar(ref SqlCommand Comando, ENT_turnos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@idTurno", SqlDbType.Int);
            SqlParametros.Value = cat.getIdTurno();

            SqlParametros = Comando.Parameters.Add("@dia", SqlDbType.Date);
            SqlParametros.Value = cat.getDia();

            SqlParametros = Comando.Parameters.Add("@horario", SqlDbType.Time);
            SqlParametros.Value = cat.getHorario();
        }

        public int modificarMedicamento(ENT_medicamentos cat)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosMedicamentosmodificar(ref comando, cat);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spmodificarMedicamentos");
        }

        public void ArmarParametrosMedicamentosmodificar(ref SqlCommand Comando, ENT_medicamentos cat)
        {
            SqlParameter SqlParametros = new SqlParameter();

            SqlParametros = Comando.Parameters.Add("@idMedicamento", SqlDbType.Int);
            SqlParametros.Value = cat.getIdMedicamento();

            SqlParametros = Comando.Parameters.Add("@nombre", SqlDbType.NVarChar, 50);
            SqlParametros.Value = cat.getNombre();

            SqlParametros = Comando.Parameters.Add("@precio", SqlDbType.Float);
            SqlParametros.Value = cat.getPrecio();


            SqlParametros = Comando.Parameters.Add("@stock", SqlDbType.Int);
            SqlParametros.Value = int.Parse(cat.getStock());
        }
    }
}
