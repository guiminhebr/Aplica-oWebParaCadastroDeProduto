Imports System.Data.SqlClient
Imports System.Web
Imports System.Configuration
Public Class CadastroProdutos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Verificar se tem sessão
        If Session("UsuarioLogado") Is Nothing Then
            Response.Redirect("Default.aspx")
            Return
        End If

        If Not IsPostBack Then
            List()
        End If


    End Sub

    Protected Sub btnGravar_Click(sender As Object, e As EventArgs) Handles btnGravar.Click
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("ConexaoSQLServer").ConnectionString)
        Dim Nome As String = txtNome.Text
        Dim Descricao As String = txtDescricao.Text
        Dim Preco As String = txtPreco.Text
        Dim Quantidade As String = txtQuantidade.Text

        Try
            Connect.Open()
            Dim sql As String = "INSERT INTO Produtos (Nome, Descricao, Preco, Quantidade) VALUES (@nome,@descricao,@preco,@quantidade) SELECT SCOPE_IDENTITY(); "
            Dim Command As New SqlCommand(sql, Connect)
            Command.Parameters.AddWithValue("@nome", Nome)
            Command.Parameters.AddWithValue("@descricao", Descricao)
            Command.Parameters.AddWithValue("@preco", Preco)
            Command.Parameters.AddWithValue("@quantidade", Quantidade)
            'colocar o id no textbox
            Dim novoId As Integer = Convert.ToInt32(Command.ExecuteScalar())

            ' mostra o ID no formulário
            txtId.Text = novoId.ToString()
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Produto Cadastrado com Sucesso');", True)
            List()

        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Erro!');", True)
        Finally
            Connect.Close()

        End Try

    End Sub

    Protected Sub List()
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("ConexaoSQLServer").ConnectionString)
        ' se conecta com sqlconnection
        Dim command As New SqlCommand("select * from produtos", Connect) 'executa o comando com os dois parametros ai
        Dim sd As New SqlDataAdapter(command) 'pega os resultados da consulta
        Dim dt As New DataTable 'cria tabela
        sd.Fill(dt) 'insere os dados da consulta na tabela
        GridView1.DataSource = dt 'define a origem de dados do gridview
        GridView1.DataBind()    'exibe os resultados

    End Sub

    Protected Sub btnAtualizar_Click(sender As Object, e As EventArgs) Handles btnAtualizar.Click
        'Inicia a conexão
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("ConexaoSQLServer").ConnectionString)

        'pega os inputs e coloca em variaveis

        Dim NomeAtualizado As String = txtNome.Text
        Dim DescricacaoAtualizado As String = txtDescricao.Text
        Dim PrecoAtualizado As String = txtPreco.Text
        Dim QuantidadeAtualizado As String = txtQuantidade.Text
        Dim id As Integer
        If Not Integer.TryParse(txtId.Text, id) Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('ID inválido!');", True)
            Exit Sub
        End If

        Connect.Open()
        Dim sql As String = "UPDATE Produtos SET Nome=@nome, Descricao=@descricao,Preco=@preco,Quantidade=@quantidade WHERE id = @id"
        Dim Command As New SqlCommand(sql, Connect)
        Command.Parameters.AddWithValue("@nome", NomeAtualizado)
        Command.Parameters.AddWithValue("@descricao", DescricacaoAtualizado)
        Command.Parameters.AddWithValue("@preco", PrecoAtualizado)
        Command.Parameters.AddWithValue("@quantidade", QuantidadeAtualizado)
        Command.Parameters.AddWithValue("@id", id)
        Command.ExecuteNonQuery()
        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Produto Atualizado com Sucesso!');", True)

        Connect.Close()
        List()





    End Sub


    Public Sub ShowId()

    End Sub

    Protected Sub btnDeletar_Click(sender As Object, e As EventArgs) Handles btnDeletar.Click
        'Inicia a conexão
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("ConexaoSQLServer").ConnectionString)

        'pega o input e coloca em variavel
        Dim id As Integer
        If Not Integer.TryParse(txtId.Text, id) Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('ID inválido!');", True)
            Exit Sub
        End If
        Connect.Open()
        Dim sql As String = "DELETE FROM Produtos WHERE id=@id"
        Dim Command As New SqlCommand(sql, Connect)
        Command.Parameters.AddWithValue("@id", id)
        Command.ExecuteNonQuery()
        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Produto Deletado Com Sucesso!');", True)
        Connect.Close()
        List()
    End Sub

    Protected Sub txtProcurar_Click(sender As Object, e As EventArgs) Handles txtProcurar.Click
        'Inicia a conexão
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("ConexaoSQLServer").ConnectionString)

        ' pega o input e coloca em variavel
        Dim id As Integer = Convert.ToInt32(txtId.Text)
        If Not Integer.TryParse(txtId.Text, id) Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Id Inválido!');", True)
            Exit Sub
        End If
        Connect.Open()
        Dim sql As String = "SELECT * FROM Produtos WHERE Id = @id"
        Dim command As New SqlCommand(sql, Connect)
        command.Parameters.AddWithValue("@id", id)
        Dim sd As New SqlDataAdapter(command)
        Dim dt As New DataTable

        sd.Fill(dt) 'insere os dados da consulta na tabela
        GridView1.DataSource = dt 'define a origem de dados do gridview
        GridView1.DataBind()    'exibe os resultados
        Connect.Close()
    End Sub

    Protected Sub btnListarTodos_Click(sender As Object, e As EventArgs) Handles btnListarTodos.Click
        List()
    End Sub

    Protected Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Session.Abandon()
        Response.Redirect("Default.aspx")
    End Sub

    Protected Sub btnLimpar_Click(sender As Object, e As EventArgs) Handles btnLimpar.Click
        txtId.Text = ""
        txtNome.Text = ""
        txtPreco.Text = ""
        txtQuantidade.Text = ""
        txtDescricao.Text = ""
    End Sub
End Class