<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="CadastroProdutos.aspx.vb" Inherits="AplicacaoWebParaCadastroDeProdutos.CadastroProdutos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style>
        .box {
            border: 5px solid black
        }
        .titulo {
            background-color: purple;
            color: white;
            font-size: xx-large;
        }

        .auto-style1 {
            height: 181px;
        }
        .auto-style2 {
            width: 100%;
        }
        .auto-style3 {
            height: 23px;
        }

        .auto-style4 {
            height: 179px;
        }

        .auto-style5 {
            height: 1px;
        }

        .auto-style6 {
            margin-left: 0px;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="box">
            <div class="titulo" align="center">
                Cadastro de Produtos
            </div>
            <div class="auto-style1">


                <table class="auto-style2">
                    <tr>
                        <td align="center" class="auto-style5">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Id&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;<asp:TextBox ID="txtId" runat="server" CssClass="auto-style6"></asp:TextBox>
                            <asp:Button ID="txtProcurar" runat="server" Text="Procurar por Id" />
                        </td>
                    </tr>
                    <tr>
                        <td align="center" class="auto-style3">Nome&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:TextBox ID="txtNome" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" >Descrição&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:TextBox ID="txtDescricao" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr align="center" >
                        <td>Preço&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:TextBox ID="txtPreco" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr align="center" >
                        <td>Quantidade&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:TextBox ID="txtQuantidade" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                </table>


                <asp:Button ID="btnLogout" runat="server" Text="Sair" />


            </div>
            <div align="center">


                <asp:Button ID="btnGravar" runat="server" Text="Gravar" Height="33px" />


                <asp:Button ID="btnAtualizar" runat="server" Text="Atualizar" Height="33px" />


                <asp:Button ID="btnDeletar" runat="server" Text="Deletar" Height="33px" />


                <asp:Button ID="btnListarTodos" runat="server" Text="Listar Todos Os Produtos" Height="33px" />


                <asp:Button ID="btnLimpar" runat="server" Text="Limpar Campos" Height="33px" />


            </div>
            <div align="center" class="auto-style4">


                <asp:GridView ID="GridView1" runat="server">
                </asp:GridView>


            </div>

        </div>
    </form>
</body>
</html>
