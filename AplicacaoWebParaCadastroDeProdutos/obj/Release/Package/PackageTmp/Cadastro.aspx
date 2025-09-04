<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Cadastro.aspx.vb" Inherits="AplicacaoWebParaCadastroDeProdutos.Cadastro" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<title>Cadastro</title>
<style>
    body {  
        background-color: white;
        background-size: cover;
        display: flex;
        justify-content: center;
        align-items: center;
        height: 100vh; 
        margin: 0;
    }

    #form1 {
        width: 573px;
        background-color: deepskyblue;
        opacity: 0.9;
        padding: 20px;
        border-radius: 10px;
        box-shadow: 0px 4px 12px rgba(0,0,0,0.3);
    }

    .form-title {
        text-align: center;
        font-size: 20px;
        font-weight: bold;
        margin-bottom: 15px;
    }

    .form-grid {
        display: grid;
        grid-template-columns: 1fr 1fr; 
        gap: 10px;
    }

    .form-grid .full {
        grid-column: 1 / span 2; 
    }

    .txtbox {
        border: 1px solid black;
        border-radius: 5px;
        font-size: 15px;
        padding: 5px;
        width: 100%;
        box-sizing: border-box;
    }

    .btn {
        border: 1px solid black;
        border-radius: 5px;
        padding: 10px;
        font-size: 16px;
        cursor: pointer;
    }

    .btn-success {
        background-color: lightgreen;
    }

    .btn-cancel {
        background-color: lightgray;
    }
</style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-title" style="color:white; background-color: purple; font-size:xx-large">Cadastro</div>
        <div class="form-grid">
            <asp:TextBox ID="txtNome" CssClass="txtbox" placeholder="Insira seu primeiro nome" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtSobrenome" CssClass="txtbox" placeholder="Insira seu sobrenome" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtTelefone" CssClass="txtbox" placeholder="Digite o número de telefone" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtEmail" CssClass="txtbox" placeholder="Insira o Email" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtSenha" CssClass="txtbox full" TextMode="Password" placeholder="Informe a Senha" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtConfirmarSenha" CssClass="txtbox full" TextMode="Password" placeholder="Confirme a Senha" runat="server"></asp:TextBox>
            <asp:DropDownList ID="lstGenero" CssClass="txtbox full" runat="server">
                <asp:ListItem>Masculino</asp:ListItem>
                <asp:ListItem>Feminino</asp:ListItem>
            </asp:DropDownList>
            <asp:Button ID="btnSignIn" CssClass="btn btn-success full" runat="server" Text="Cadastrar" />
            <asp:Button ID="btnCancel" CssClass="btn btn-cancel full" runat="server" Text="Retornar" />
        </div>
    </form>
</body>
</html>