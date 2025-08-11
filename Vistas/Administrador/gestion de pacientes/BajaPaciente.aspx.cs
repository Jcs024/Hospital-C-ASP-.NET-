using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador.gestion_de_pacientes
{
    public partial class BajaPaciente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
        }

        protected void btonEliminar_Click(object sender, EventArgs e)
        {
            string dni = tbDni.Text.Trim();
            if (dni != "")
            {
                NegocioPaciente negocioPaciente = new NegocioPaciente();
                bool eliminado = negocioPaciente.EliminarPaciente(dni);
                if (eliminado)
                {
                    lblError.ForeColor = System.Drawing.Color.Green;
                    lblError.Text = "Paciente eliminado con éxito.";
                }
                else
                {
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "No se encontró el paciente o hubo un error al eliminar.";
                }
            }
            else
            {
                lblError.Text = "Por favor ingrese un dni";
            }

        }

        protected void btnAtras_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de pacientes/MenuGestionPacientes.aspx");
        }
    }
}