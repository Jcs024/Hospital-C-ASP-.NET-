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
    public partial class Modificar_Medicamento : System.Web.UI.Page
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

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            ActualizarTabla();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {

            string IdMedicamento = ((Label)GridView1.Rows[e.RowIndex].FindControl("lb_it_ed_IdMedicamento")).Text;
            string Nombre = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_Nombre")).Text;
            string Precio = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_Precio")).Text;
            string Stock = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_Stock")).Text;
            ENT_medicamentos objM = new ENT_medicamentos();

            objM.setIdMedicamento(int.Parse(IdMedicamento));
            objM.setNombre(Nombre);
            objM.setPrecio(Convert.ToSingle(Precio));
            objM.setStock(Stock);

            Daopacientes dao = new Daopacientes();
            int tam = dao.modificarMedicamento(objM);
            if (tam > 0)
            {
                GridView1.EditIndex = -1;
                ActualizarTabla();
            }
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            ActualizarTabla();
        }
    }
}