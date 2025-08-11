using Dao;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Medico.Medicamentos
{
    public partial class TodosMisMedicamento : System.Web.UI.Page
    {
        public Validaciones objV = new Validaciones();
        protected void Page_Load(object sender, EventArgs e)
        {
            objV.validaciones();
            if (!IsPostBack)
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
                consulta = "SELECT * FROM Medicamentos WHERE Estado = 'true' AND nombre = '" + medicamento + "'";
            }
            else
            {
                consulta = "SELECT * FROM Medicamentos WHERE Estado = 'true'";
            }


            AccesoDatos dao = new AccesoDatos();
            DataTable dt = dao.ObtenerTabla("Medicamentos", consulta);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        public void ActualizarTabla()
        {
            string consulta = "SELECT * FROM Medicamentos WHERE Estado = 'true'";

            AccesoDatos dao = new AccesoDatos();
            DataTable dt = dao.ObtenerTabla("Medicamentos", consulta);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }
}