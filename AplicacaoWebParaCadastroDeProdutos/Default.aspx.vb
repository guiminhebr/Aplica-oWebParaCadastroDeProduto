
Imports System.Data.SqlClient
Imports System.Web
Imports System.Configuration
Public Class _Default
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim Connect As New SqlConnection(ConfigurationManager.ConnectionStrings("ConexaoSQLServer").ConnectionString)

        Dim Email As String = txtEmail.Text
        Dim Senha As String = txtSenha.Text
        '' validações
        If String.IsNullOrWhiteSpace(Email) OrElse String.IsNullOrWhiteSpace(Senha) Then
            MsgBox("Email e senha são obrigatórios!")
            Return
        End If
        '' verificação
        Connect.Open()
        Dim sql As String = "SELECT Senha FROM Usuarios WHERE Email=@Email"
        Dim Command As New SqlCommand(sql, Connect)
        Command.Parameters.AddWithValue("@Email", Email)

        Dim senhaHashBanco As Object = Command.ExecuteScalar()
        If senhaHashBanco Is Nothing Then
            MsgBox("Usuário não encontrado!")
            Return
        End If
        ' compara direto com bcrypt
        If BCrypt.Net.BCrypt.Verify(Senha, senhaHashBanco.ToString()) Then
            Session("UsuarioLogado") = Email
            Response.Redirect("~/CadastroProdutos.aspx")
        Else
            MsgBox("Senha incorreta!")
        End If
        Connect.Close()



    End Sub

    Protected Sub btnCadastro_Click(sender As Object, e As EventArgs) Handles btnCadastro.Click
        Response.Redirect("Cadastro.aspx")
    End Sub
    Private Function ValidarUsuario(username As String, password As String) As Boolean
        ' Exemplo de validação simples
        Dim valido As Boolean = False

        Using conn As New SqlConnection("SuaStringDeConexao")
            Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Usuarios WHERE Username=@user AND Password=@pass", conn)
            cmd.Parameters.AddWithValue("@user", username)
            cmd.Parameters.AddWithValue("@pass", password)
            conn.Open()
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If count > 0 Then valido = True
        End Using

        Return valido
    End Function
    Private Sub LimparCampos()

        txtEmail.Text = ""
        txtSenha.Text = ""

    End Sub



End Class