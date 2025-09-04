Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text
Imports BCrypt.Net.BCrypt
Imports System.Configuration
Public Class Cadastro
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Response.Redirect("Default.aspx")
    End Sub

    Protected Sub btnSignIn_Click(sender As Object, e As EventArgs) Handles btnSignIn.Click
        ' variaveis de conexão
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("ConexaoSQLServer").ConnectionString)

        ' pegando os inputs do usuario e colocando em variaveis.
        Dim Nome As String = txtNome.Text
        Dim Sobrenome As String = txtSobrenome.Text
        Dim Telefone As String = txtTelefone.Text
        Dim Email As String = txtEmail.Text
        Dim Senha As String = txtSenha.Text
        Dim Genero As String = lstGenero.SelectedValue
        Dim ConfirmarSenha As String = txtConfirmarSenha.Text
        '' validações
        If String.IsNullOrWhiteSpace(Nome) OrElse
       String.IsNullOrWhiteSpace(Email) OrElse
       String.IsNullOrWhiteSpace(Senha) OrElse
       String.IsNullOrWhiteSpace(ConfirmarSenha) Then
            MsgBox("Os campos: Nome, Email, Senha e Confirmar Senha são obrigatórios.")
            Return
        End If

        If Not Email.Contains("@") Then
            MsgBox("Digite um email válido.")
            Return
        End If
        If Senha.Length < 8 Then
            MsgBox("A senha deve ter pelo menos 8 caracteres.")
            Return
        End If

        If Senha <> ConfirmarSenha Then
            MsgBox("As senhas não conferem.")
            Return
        End If

        '' gravar
        Try
            Connect.Open()
            Dim sql As String = "INSERT INTO Usuarios (PrimeiroNome, Sobrenome, Telefone, Email, Senha, Genero) VALUES(@nome,@sobrenome,@telefone,@email,@senha,@genero)"
            Dim Command As New SqlCommand(sql, Connect)

            Command.Parameters.AddWithValue("@nome", Nome)
            Command.Parameters.AddWithValue("@sobrenome", Sobrenome)
            Command.Parameters.AddWithValue("@telefone", Telefone)
            Command.Parameters.AddWithValue("@email", Email)

            ' Criptografar a senha
            Dim senhaHash As String = BCrypt.Net.BCrypt.HashPassword(Senha)
            Command.Parameters.AddWithValue("@senha", senhaHash)
            Command.Parameters.AddWithValue("@genero", Genero)
            Command.ExecuteNonQuery()
            MsgBox("Cadastro realizado com sucesso!")
            LimparCampos()
        Catch ex As Exception
            MsgBox("Erro: " & ex.Message)
        Finally
            Connect.Close()
        End Try

    End Sub
    Private Sub LimparCampos()
        txtNome.Text = ""
        txtTelefone.Text = ""
        txtSobrenome.Text = ""
        txtEmail.Text = ""

    End Sub
End Class