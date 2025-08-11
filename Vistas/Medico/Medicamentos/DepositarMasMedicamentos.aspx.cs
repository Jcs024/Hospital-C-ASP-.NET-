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
    public partial class DepositarMasMedicamentos : System.Web.UI.Page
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
            string consulta = "SELECT * FROM Medicamentos WHERE Estado = 'true'";

            AccesoDatos dao = new AccesoDatos();
            DataTable dt = dao.ObtenerTabla("Medicamentos", consulta);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            string idMedicamento = tbIdMedicamento.Text;
            string Stock = tbStock.Text;

            DaoMedicos dao = new DaoMedicos();
            ENT_medicamentos mer = new ENT_medicamentos();
            mer.setIdMedicamento(Convert.ToInt32(idMedicamento));
            mer.setStock(Stock);

            int tam = dao.spCargarStockMedicamentos(mer);
            if (tam > 0)
            {
                ActualizarTabla();
            }
        }
    }
}