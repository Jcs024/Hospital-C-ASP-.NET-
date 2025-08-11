<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Registrar_Medicamento.aspx.cs" Inherits="Vistas.Medico.Medicamentos.Registrar_Medicamento" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">

        .auto-style1 {
            background-color: azure;
            height: 51px;
            width: 15%;
            float: left;
            text-align: center; /* Alinea el texto a la derecha */;
            padding-right: 10px; /* Espacio entre el texto y el borde derecho */
        }
        .auto-style2 {
            background-color: darkgray;
            height: 51px;
            width: 80%;
            float: left;
            text-align: center; /* Alinea el texto a la derecha */;
        }
        .label {
            background-color: azure; 
            height: 33px; 
            width: 15%; 
            float: left; 
            text-align: right; /* Alinea el texto a la derecha */
            padding-right: 10px; /* Espacio entre el texto y el borde derecho */
        }
        .auto-style4 {
            background-color: darkgray;
            height: 33px;
            width: 80%;
            float: left;
            text-align: left;
        }
        .input {
            background-color: darkgray; 
            height: 33px; 
            width: 80%; 
            float: left;
        }
        .auto-style5 {
            width: 100%;
        }
        </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="auto-style1">
            </div>
            <div class="auto-style2">
                <br />
            <asp:HyperLink ID="HyperLink5" runat="server" NavigateUrl="~/Medico/Medicamentos/Medicamentos.aspx">Volver a <strong>Medicamentos</strong></asp:HyperLink>
            </div>
            <div class="label">
                <strong>Nombre</strong> del Medicamento :
            </div>
            <div class="auto-style4">
                <asp:TextBox ID="tbNombre" runat="server"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;&nbsp; <strong>
                <asp:RequiredFieldValidator ID="rfvIngresarNombre" runat="server" ControlToValidate="tbNombre" CssClass="auto-style3" style="color: #FF0000">Ingrese Nombre</asp:RequiredFieldValidator>
                </strong>
            </div>
            <div class="label">
                <strong>Precio</strong> :
            </div>
            <div class="auto-style4">
                <asp:TextBox ID="tbPrecio" runat="server"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;&nbsp; <strong>
                <asp:RequiredFieldValidator ID="rfvIngresarPrecio" runat="server" ControlToValidate="tbPrecio" CssClass="auto-style3" style="color: #FF0000">Ingrese Apellido</asp:RequiredFieldValidator>
                </strong>
            </div>
            <div class="label">
                <strong>Stock</strong> :
            </div>
            <div class="auto-style4">
                <asp:TextBox ID="tbStock" runat="server" MinValue="0" TextMode="Number"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;&nbsp; <strong>
                <asp:RequiredFieldValidator ID="rfvIngresarStock" runat="server" ControlToValidate="tbStock" CssClass="auto-style3" style="color: #FF0000">Ingrese Stock</asp:RequiredFieldValidator>
                </strong>
            </div>
            <div class="label">
            </div>
            <div class="input">
                <asp:Button ID="btnAceptar0" runat="server" OnClick="btnAceptar_Click" Text="Aceptar" />
            </div>
            <br />
            <br />
            <table class="auto-style5">
                <tr>
                    <td>
                        <asp:Label ID="LabelError" runat="server" CssClass="auto-style3"></asp:Label>
                    </td>
                </tr>
            </table>
            <br />
            <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
            <br />
            <br />
        </div>
    </form>
</body>
</html>
