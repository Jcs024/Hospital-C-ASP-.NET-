using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Medico.Medicamentos
{
    public partial class DarAltaLogica_Medicamento : System.Web.UI.Page
    {
        public Validaciones objV = new Validaciones();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Medico en linea: " + Session["NombreCompleto"].ToString();
            }
            objV.validaciones();
            if (!IsPostBack)
            {
                ActualizarTabla();
            }
        }

        public void ActualizarTabla()
        {
            string consulta = "SELECT * FROM Medicamentos WHERE Estado = 'false'";

            AccesoDatos dao = new AccesoDatos();
            DataTable dt = dao.ObtenerTabla("Medicamentos", consulta);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            DaoMedicos dao = new DaoMedicos();
            string id = ((Label)GridView1.Rows[e.NewSelectedIndex].FindControl("lb_it_IdMedicamento")).Text;
            ENT_medicamentos mer = new ENT_medicamentos();
            mer.setIdMedicamento(Convert.ToInt32(id));

            int tam = dao.darAltaMedicamentos(mer);
            if (tam > 0)
            {
                ActualizarTabla();
            }
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            string medicamento = tbNombreMedicamento.Text;

            string consulta = "";
            if (medicamento != "")
            {
                consulta = "SELECT * FROM Medicamentos WHERE Estado = 'false' AND nombre = '" + medicamento + "'";
            }
            else
            {
                consulta = "SELECT * FROM Medicamentos WHERE Estado = 'false'";
            }


            AccesoDatos dao = new AccesoDatos();
            DataTable dt = dao.ObtenerTabla("Medicamentos", consulta);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }
}