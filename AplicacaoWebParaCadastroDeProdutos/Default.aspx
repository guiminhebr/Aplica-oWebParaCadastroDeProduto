<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="AplicacaoWebParaCadastroDeProdutos._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        html, body {
            height: 100%;
            margin: 0;
            padding: 0;
        }

        body {
            background-color: white;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .form-container {
            width: 100%;
            max-width: 573px;
            background-color: deepskyblue;
            opacity: 0.95;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0px 4px 12px rgba(0,0,0,0.3);
            box-sizing: border-box;
            margin: 300px
        }

        .header {
            color: white;
            background-color: purple;
            font-size: xx-large;
            text-align: center;
            padding: 10px;
            border-radius: 5px;
            margin-bottom: 15px;
        }

        .form-title {
            text-align: center;
            font-size: 20px;
            font-weight: bold;
            margin-bottom: 15px;
            color: white;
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

    <div class="form-container" align="center">
        <div class="header">Login</div>
        <div class="form-title">Entre com sua conta</div>
        <div class="form-grid">
            <asp:TextBox ID="txtEmail" CssClass="txtbox full" placeholder="Insira o Email" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtSenha" CssClass="txtbox full" TextMode="Password" placeholder="Informe a Senha" runat="server"></asp:TextBox>
            <asp:Button ID="btnLogin" CssClass="btn btn-success full" runat="server" Text="Entrar" style="height: 46px; margin-bottom: 5" />
            <asp:Button ID="btnCadastro" CssClass="btn btn-cancel full" runat="server" Text="Cadastrar Usuário" />
        </div>
    </div>
</asp:Content>
