<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="Vistas.Inicio" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8">
    <title></title>
    <%--<style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f5f5f5;
            margin: 0;
            padding: 0;
        }
        .header {
            background-color: #007bff;
            color: white;
            text-align: center;
            padding: 15px 0;
            font-size: 24px;
            font-weight: bold;
        }
        table {
            width: 100%;
            margin: 20px auto;
            border-collapse: collapse;
            background-color: white;
            border-radius: 10px;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
        }
        td {
            padding: 10px;
            vertical-align: middle;
        }
        .button-control {
            background-color: #007bff;
            color: white;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            padding: 10px 20px;
        }
        .button-control:hover {
            background-color: #000782;
        }
        .auto-style2 {
            border-style: none;
            border-color: inherit;
            border-width: medium;
            background-color: #007bff;
            color: white;
            border-radius: 5px;
            cursor: pointer;
            padding: 10px 20px;
            margin-left: 47px;
        }
        .auto-style3 {
            width: 296px;
        }
        .auto-style4 {
            width: 184px;
        }
    </style>--%>
    <link rel="stylesheet" type="text/css" href="StyleSheet1.css" />
    <link href='https://unpkg.com/boxicons@2.1.4/css/boxicons.min.css' rel='stylesheet'>
</head>
<body>

    <form id="form1" runat="server">
        

        <div class="log-in">

            <h1>Login</h1>

            <div class="input-txtbox">
                    <asp:TextBox ID="tbUsuario" placeholder="Usuario" class="txt" runat="server"></asp:TextBox>
                    <i class='bx bxs-user'></i>
             </div>

             <div class="input-txtbox">
                    <asp:TextBox ID="tbContraseña" placeholder="Contraseña" class="txt" runat="server" TextMode="Password"></asp:TextBox>
                    <i class='bx bxs-lock-alt' ></i>
            </div>
                
            <div class="ddl-list">
                    <asp:DropDownList ID="ddlUsuario" runat="server" class="ddl">
                        <asp:ListItem Text="-- Seleccione tipo de Usuario --" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Administrador" Value="Admin"></asp:ListItem>
                        <asp:ListItem Text="Medico" Value="Medico"></asp:ListItem>
                    </asp:DropDownList>
            </div>

            <div class="remember-forgot">

                    <asp:CheckBox ID="chkRecordar" runat="server" class="input" Text="Recordar usuario" />
                    <a href="#">Olvido su contraseña?</a>
            </div>  
                
                    <asp:Button ID="btnAcceder" runat="server" Text="ACCEDER" class="button-control" OnClick="btnAcceder_Click" />

            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>

                    
            </div>
    </form>
</body>
</html>
