using Dao;
using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador.gestion_de_pacientes
{
    public partial class ModificacionPaciente : System.Web.UI.Page
    {
        NegocioPaciente negocioPaciente = new NegocioPaciente();

        public Validaciones objV = new Validaciones();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
            objV.validaciones();
            if (!IsPostBack)
            {
                ActualizarTabla();
            }
        }

        public void ActualizarTabla()
        {
            DataTable dt = negocioPaciente.TablaCompleta();
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            ActualizarTabla();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            ActualizarTabla();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string dni = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_DNI")).Text;
            string nombre = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_nombre")).Text;
            string apellido = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_apellido")).Text;
            string sexo = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_sexo")).Text;
            string nacionalidad = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_nacionalidad")).Text;
            string fecha_nacimiento = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_fecha_nacimiento")).Text;
            string direccion = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_direccion")).Text;
            string idLocalidad = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_idLocalidad")).Text;
            string idProvincia = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_idProvincia")).Text;
            string correo_electronico = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_correo_electronico")).Text;
            string telefono = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_telefono")).Text;
            string usuario = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_usuario")).Text;
            string contrasena = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("tb_it_ed_contrasena")).Text;
            bool estado = ((CheckBox)GridView1.Rows[e.RowIndex].FindControl("cbEstado")).Checked;

            ENT_pacientes objA = new ENT_pacientes();
            objA.setDni(dni);
            objA.setNombre(nombre);
            objA.setApellido(apellido);
            objA.setSexo(sexo);
            objA.setNacionalidad(nacionalidad);
            objA.setFechaNacimiento(fecha_nacimiento);
            objA.setDireccion(direccion);
            objA.setIdLocalidad(int.Parse(idLocalidad));
            objA.setIdProvincia(int.Parse(idProvincia));
            objA.setCorreoElectronico(correo_electronico);
            objA.setTelefono(telefono);
            objA.setUsuario(usuario);
            objA.setContrasena(contrasena);

            objA.setEstado(estado);
           
            bool tam = negocioPaciente.ModificarPaciente(objA);
            if (tam)
            {
                GridView1.EditIndex = -1;
                ActualizarTabla();
            }
        }

    }
}