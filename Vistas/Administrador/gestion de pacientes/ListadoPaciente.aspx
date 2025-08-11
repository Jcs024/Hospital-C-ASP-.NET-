<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListadoPaciente.aspx.cs" Inherits="Vistas.Administrador.gestion_de_pacientes.ListadoPaciente" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">

        .auto-style1 {
            width: 100%;
        }
        .auto-style15 {
            height: 22px;
            width: 144px;
        }
        .auto-style18 {
            height: 22px;
            width: 152px;
        }
        .auto-style9 {
            width: 100%;
            height: 35px;
            margin-bottom: 0px;
        }
        .auto-style8 {
            width: 196px;
        }
        .auto-style10 {
            width: 333px;
        }
        .auto-style12 {
            width: 45px;
        }
        .auto-style11 {
            width: 59px;
        }
        .auto-style13 {
            width: 37px;
        }
        .auto-style14 {
            width: 214px;
        }
        </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table class="auto-style1">
                <tr>
                    <td class="auto-style15"></td>
                    <td class="auto-style18">
                        <asp:HyperLink ID="hlMenuGestionPacientes" runat="server" NavigateUrl="~/Administrador/gestion de pacientes/MenuGestionPacientes.aspx">Menu de Gestión de pacientes</asp:HyperLink>
                    </td>
                </tr>
            </table>
            <p>
                <strong>
                <asp:Label ID="Label1" runat="server" Font-Size="X-Large"></asp:Label>
                </strong>
            </p>
            <table class="auto-style9">
                <tr>
                    <td class="auto-style8">Búsqueda ingrese DNI del Paciente:</td>
                    <td class="auto-style10">
                        <asp:TextBox ID="tbBuscarDNIPaciente" runat="server" Width="258px"></asp:TextBox>
                    </td>
                    <td class="auto-style12">&nbsp;</td>
                    <td class="auto-style11">
                        <asp:Button ID="btnFiltrar" runat="server" OnClick="btnFiltrar_Click" Text="Filtrar" />
                    </td>
                    <td class="auto-style13">&nbsp;</td>
                    <td class="auto-style14">
                        <asp:Button ID="btnMostrarTodos" runat="server" OnClick="btnMostrarTodos_Click" Text="Mostrar Todos" Width="143px" />
                    </td>
                    <td>&nbsp;</td>
                </tr>
            </table>
            <p>
                <asp:GridView ID="gvTabla" runat="server">
                </asp:GridView>
            </p>
            <p>
                <asp:Label ID="labelError" runat="server" ForeColor="#D70000"></asp:Label>
                <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
            </p>
        </div>
    </form>
</body>
</html>
