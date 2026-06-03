<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebApplication3.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Iniciar Sesión - Salón Nova</title>
</head>
<body style="background-color: #f4f6f9; font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; display: flex; justify-content: center; align-items: center; height: 95vh; margin: 0;">

    <form id="form1" runat="server" style="background: #ffffff; width: 100%; max-width: 380px; padding: 40px; border-radius: 10px; box-shadow: 0 4px 12px rgba(0,0,0,0.1); border: 1px solid #e1e4e8;">
        
        <h2 style="text-align: center; color: #333; margin-top: 0; margin-bottom: 5px;">Salón de Eventos "Nova"</h2>
        <p style="text-align: center; color: #666; font-size: 14px; margin-bottom: 30px;">Inicie sesión para continuar</p>

        <div style="margin-bottom: 20px;">
            <label style="display: block; margin-bottom: 8px; color: #444; font-weight: bold; font-size: 14px;">Correo Electrónico:</label>
            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" style="width: 100%; padding: 10px; border: 1px solid #ccc; border-radius: 5px; box-sizing: border-box;" placeholder="ejemplo@correo.com"></asp:TextBox>
        </div>

        <div style="margin-bottom: 25px;">
            <label style="display: block; margin-bottom: 8px; color: #444; font-weight: bold; font-size: 14px;">Contraseña:</label>
            <asp:TextBox ID="txtContrasena" runat="server" TextMode="Password" style="width: 100%; padding: 10px; border: 1px solid #ccc; border-radius: 5px; box-sizing: border-box;" placeholder="••••••••"></asp:TextBox>
        </div>

        <asp:Button ID="btnIngresar" runat="server" Text="Ingresar al Sistema" OnClick="btnIngresar_Click" style="width: 100%; padding: 12px; background-color: #007bff; color: white; border: none; border-radius: 5px; font-size: 16px; font-weight: bold; cursor: pointer; transition: background 0.2s;" />

        <div style="margin-top: 20px; text-align: center;">
            <asp:Label ID="lblMensajeError" runat="server" ForeColor="Red" Font-Size="14px" Visible="false"></asp:Label>
        </div>
    </form>

</body>
</html>