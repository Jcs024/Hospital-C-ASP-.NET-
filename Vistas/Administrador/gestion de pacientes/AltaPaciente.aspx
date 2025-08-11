<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AltaPaciente.aspx.cs" Inherits="Vistas.Administrador.gestion_de_pacientes.AltaPaciente" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">

        .auto-style1 {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table class="auto-style1">
                <tr>
                    <td>Ingrese los datos</td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>Nombre:<asp:TextBox ID="tbNombre" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Apellido:<asp:TextBox ID="tbApellido" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Dni:<asp:TextBox ID="tbDni" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Sexo:<asp:DropDownList ID="ddlSexo" runat="server">
                        <asp:ListItem Value="0">----Seleccionar----</asp:ListItem>
                        <asp:ListItem Value="F">F</asp:ListItem>
                        <asp:ListItem Value="M">M</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>Nacionalidad:<asp:TextBox ID="tbNacionalidad" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Fecha de nacimiento:<asp:TextBox ID="tbNacimiento" runat="server" TextMode="Date"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Direccion:<asp:TextBox ID="tbDireccion" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Localidad:<asp:DropDownList ID="ddlLocalidad" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>Provincia:<asp:DropDownList ID="ddlProvincia" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>Mail:<asp:TextBox ID="tbMail" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Telefono:<asp:TextBox ID="tbTel" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Usuario:<asp:TextBox ID="tbUsuario" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>Contraseña:<asp:TextBox ID="tbContraseña" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnAgregar" runat="server" OnClick="btnAgregar_Click" Text="Agregar" />
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        <asp:Button ID="btnAtras" runat="server" OnClick="btnAtras_Click" Text="Volver" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblError" runat="server" ForeColor="#FF3300"></asp:Label>
                        <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
