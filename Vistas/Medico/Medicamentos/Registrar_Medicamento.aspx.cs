using Dao;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Medico.Medicamentos
{
    public partial class Registrar_Medicamento : System.Web.UI.Page
    {
        public Validaciones objV = new Validaciones();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Medico en linea: " + Session["NombreCompleto"].ToString();
            }
            objV.validaciones();
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            ENT_medicamentos Me = new ENT_medicamentos();
            Me.setNombre(tbNombre.Text);
            Me.setStock(tbStock.Text);
            Me.setPrecio(Convert.ToInt32(tbPrecio.Text));

            DaoMedicos dao = new DaoMedicos();
            int tam = dao.agregarMedicamentos(Me);

            if (tam > 0)
            {
                LabelError.Text = "Registrado Correctamente";
            }
            else
            {
                LabelError.Text = "Error al registrar";
            }
        }
    }
}