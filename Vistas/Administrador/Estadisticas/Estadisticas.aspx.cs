using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dao;

namespace Vistas.Administrador.Estadisticas
{
    public partial class Estadisticas : System.Web.UI.Page
    {
        Validaciones objV = new Validaciones();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
            objV.validaciones();
        }

        protected void btnAceptar1_Click(object sender, EventArgs e)
        {
            AccesoDatos dao = new AccesoDatos();
            
            DateTime Entre = DateTime.Now;
            DateTime Hasta = DateTime.Now;

            DateTime fechaEntre = DateTime.Parse(tbPacienteEdadEntre.Text);
            DateTime fechaHasta = DateTime.Parse(tbPacienteEdadHasta.Text);
            if (tbPacienteEdadEntre.Text != "" && tbPacienteEdadHasta.Text != "")
            {
                Entre =fechaEntre;
                Hasta = fechaHasta;
            }
            DataTable tabla = dao.ObtenerTabla("pacientes", "SELECT * FROM pacientes WHERE fecha_nacimiento BETWEEN '" + Entre + "' AND '" + Hasta + "'");
            GridView1.DataSource = tabla;
            GridView1.DataBind();
        }

        protected void btnAceptar7_Click(object sender, EventArgs e)
        {
            AccesoDatos dao = new AccesoDatos();
            DataTable tabla = dao.ObtenerTabla("pacientes", "SELECT * FROM pacientes AS p WHERE p.apellido = '-1'");
            GridView1.DataSource = tabla;
            GridView1.DataBind();
        }

        protected void btnAceptar3_Click(object sender, EventArgs e)
        {
            Label1.Text = "";

            string total = "";
            string atendido = "";

            AccesoDatos dao = new AccesoDatos();
            DataTable tabla = dao.ObtenerTabla("TotalPacientesAtendidos", "SELECT COUNT(*) AS TotalPacientesAtendidos FROM turnos WHERE Atendido = 1");
            atendido = tabla.Rows[0]["TotalPacientesAtendidos"].ToString();

            tabla = dao.ObtenerTabla("TotalPacientesAtendidos", "SELECT COUNT(*) AS TotalPacientesAtendidos FROM turnos WHERE Atendido = 1 OR Atendido = 0");
            total = tabla.Rows[0]["TotalPacientesAtendidos"].ToString();

            // Calcula el porcentaje
            float porcentaje = (float.Parse(atendido) / float.Parse(total)) * 100;

            // Redondea el porcentaje a un decimal
            float porcentajeRedondeado = (float)Math.Round(porcentaje, 2);

            // Asigna el resultado al label
            Label1.Text = porcentajeRedondeado.ToString() + "%";
        }


        protected void btnAceptar4_Click(object sender, EventArgs e)
        {
            Label2.Text = "";

            string total = "";
            string Noatendido = "";

            AccesoDatos dao = new AccesoDatos();
            DataTable tabla = dao.ObtenerTabla("TotalPacientesAtendidos", "SELECT COUNT(*) AS TotalPacientesAtendidos FROM turnos WHERE Atendido = 0");
            Noatendido = tabla.Rows[0]["TotalPacientesAtendidos"].ToString();

            tabla = dao.ObtenerTabla("TotalPacientesAtendidos", "SELECT COUNT(*) AS TotalPacientesAtendidos FROM turnos WHERE Atendido = 1 OR Atendido = 0");
            total = tabla.Rows[0]["TotalPacientesAtendidos"].ToString();

            // Calcula el porcentaje
            float porcentaje = (float.Parse(Noatendido) / float.Parse(total)) * 100;

            // Redondea el porcentaje a un decimal
            float porcentajeRedondeado = (float)Math.Round(porcentaje, 2);

            // Asigna el resultado al label
            Label2.Text = porcentajeRedondeado.ToString() + "%";
        }

        protected void btnAceptar6_Click(object sender, EventArgs e)
        {
            AccesoDatos dao = new AccesoDatos();
            string Entre = "";
            string Hasta = "";
            if (tbFechaTrabajadaEntre.Text != "" && tbFechaTrabajadaHasta.Text != "")
            {
                Entre = tbFechaTrabajadaEntre.Text;
                Hasta = tbFechaTrabajadaHasta.Text;
            }
            DataTable tabla = new DataTable();
            string total = "";
            tabla = dao.ObtenerTabla("pacientes", "SELECT COUNT(*) FROM pacientes WHERE Estado = 1 OR Estado = 0");
            total = tabla.Rows[0][0].ToString();

            string cuantosSon = "";
            tabla = dao.ObtenerTabla("pacientes", "SELECT COUNT(*) FROM pacientes WHERE fecha_nacimiento BETWEEN '" + Entre + "' AND '" + Hasta + "' AND Estado = 1 OR Estado = 0");
            cuantosSon = tabla.Rows[0][0].ToString();

            float porcentaje = (float.Parse(cuantosSon) / float.Parse(total)) * 100;
            float porcentajeRedondeado = (float)Math.Round(porcentaje, 2);
            Label3.Text = porcentajeRedondeado.ToString() + "%";
        }

        protected void btnAceptar5_Click(object sender, EventArgs e)
        {
            AccesoDatos dao = new AccesoDatos();
            string Entre = "";
            string Hasta = "";
            if (tbMedicosEdadEntre.Text != "" && tbMedicosEdadHasta.Text != "")
            {
                Entre = tbMedicosEdadEntre.Text;
                Hasta = tbMedicosEdadHasta.Text;
            }
            DataTable tabla = dao.ObtenerTabla("medicos", "SELECT * FROM medicos WHERE fecha_nacimiento BETWEEN '" + Entre + "' AND '" + Hasta + "'");
            GridView1.DataSource = tabla;
            GridView1.DataBind();
        }

        protected void btnAceptar8_Click(object sender, EventArgs e)
        {

            if (tbAñoTrabajadaEntre.Text == "" || tbAñoTrabajadaHasta.Text == "")
            {
                LabelError.Text = "Ingrese un año valido";
                return;
            }

            int va1 = Convert.ToInt32(tbAñoTrabajadaEntre.Text);
            int va2 = Convert.ToInt32(tbAñoTrabajadaHasta.Text);

            if ((va1 < 0) | (va2 < 0))
            {
                LabelError.Text = "Ingrese un año valido";
                return;
            }

            LabelError.Text = "";

            string Desde = "";
            string Hasta = "";

            Desde = tbAñoTrabajadaEntre.Text;
            tbAñoTrabajadaEntre.Text = "";

            Hasta = tbAñoTrabajadaHasta.Text;
            tbAñoTrabajadaHasta.Text = "";

            DataTable tabla = new DataTable();
            AccesoDatos dao = new AccesoDatos();

            string total = "";
            tabla = dao.ObtenerTabla("pacientes", "SELECT COUNT(*) FROM pacientes WHERE Estado = 1 OR Estado = 0");
            total = tabla.Rows[0][0].ToString();

            string cuantosSon = "";
            tabla = dao.ObtenerTabla("pacientes", "SELECT COUNT(*) FROM pacientes WHERE YEAR(fecha_nacimiento) BETWEEN '" + Desde + "' AND '" + Hasta + "' AND Estado = 1 OR Estado = 0");
            cuantosSon = tabla.Rows[0][0].ToString();

            float porcentaje = (float.Parse(cuantosSon) / float.Parse(total)) * 100;
            float porcentajeRedondeado = (float)Math.Round(porcentaje, 2);
            Label4.Text = porcentajeRedondeado.ToString() + "%";

        }
    }
}