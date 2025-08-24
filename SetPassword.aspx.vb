Imports System.Data
Imports System.Text
Imports DbUtility
Imports System.Data.OracleClient
Imports System.IO
Imports System.IO.Path
Imports System.Reflection.Emit
Imports System.Data.SqlClient



Public Class SetPassword
    Inherits System.Web.UI.Page
    'Inherits System.Web.UI.Page
    Private changesetID As String = ""
    Dim strRole As String = ""
    Dim strUserName As String = ""
    Dim objDatatable As DataTable
    Dim dtv As New DataObjectClass
    Dim objDataRow As DataRow
    Dim obj1 As New DbUtility.DataObjectClass
    Dim objdt1 As DataRow
    Dim StrQry As String = ""
    Dim VMT_roles As String() = {"ADMIN", "MANAGER", "VMT"}
    Public Function ValidateUser(ByVal strUserId As String, ByVal strPassword As String, ByRef strRole As String, ByRef strUserName As String) As Boolean

        Dim objdata As New DataObjectClass
        Dim bolFlag As Boolean
        Try
            Dim objArrInputParam As OracleParameter() = {New OracleParameter("i_USER_ID", OracleType.VarChar),
                                                        New OracleParameter("i_USER_PASSWORD", OracleType.VarChar),
                                                        New OracleParameter("o_USER_VALIDATE_FLAG", OracleType.VarChar, 10),
                                                        New OracleParameter("o_USER_ROLE", OracleType.VarChar, 10),
                                                        New OracleParameter("o_USER_NAME", OracleType.VarChar, 100),
                                                            New OracleParameter("o_OUT_MSG", OracleType.VarChar, 100)}
            objArrInputParam(0).Value = strUserId
            objArrInputParam(1).Value = strPassword
            objArrInputParam(2).Direction = ParameterDirection.Output
            objArrInputParam(3).Direction = ParameterDirection.Output
            objArrInputParam(4).Direction = ParameterDirection.Output
            objArrInputParam(5).Direction = ParameterDirection.Output
            Dim objArrayOut As ArrayList = objdata.getProcArrayList("DEP.DEP_PROC_USER_VALIDATE", objArrInputParam)
            If Not objArrayOut Is Nothing Then
                bolFlag = Boolean.Parse(IIf(IsDBNull(objArrayOut(0)), "False", objArrayOut(0)))
                strRole = IIf(IsDBNull(objArrayOut(1)), "", objArrayOut(1))
                strUserName = IIf(IsDBNull(objArrayOut(2)), "", objArrayOut(2))
            Else
                bolFlag = False
            End If
        Catch ex As Exception
            bolFlag = False
        End Try
        Return bolFlag
    End Function

    Protected Sub btnsp_click(sender As Object, e As EventArgs) Handles btnsp.Click
        Dim title As String = "Change Passkey"
        Dim body As String = "The passkey was successfully updated!"

        Dim username As String = TryCast(Session("UserName"), String)
        If txtUserName.Text.Trim.ToUpper() = username.ToUpper() Then

            If ValidateUser(txtUserName.Text.Trim.ToUpper, txtPassword.Text, strRole, strUserName) Then
                'TextBox2.Text = "Hi"
                'Anthony and Marigouda
                Dim str As String = "select password_up from dep.uat_passkey_update"
                objdt1 = obj1.getSQLDataRow(str)
                If Not IsNothing(objdt1) Then
                    TextBox2.Text = objdt1(0).ToString()
                End If
                'Anthony an Marigouda 22/01/25 "
                Dim str1 As String = "select DATE_SYS from dep.uat_passkey_update"
                objdt1 = obj1.getSQLDataRow(str1)
                If btnsp.Text = "Hide UAT Passkey" Then
                    btnsp.Text = "Access UAT Passkey"
                    'Anthony
                    TextBox2.Visible = False
                    'TextBox4.Visible = False
                    abc.Visible = False
                    xyz.Visible = True
                Else
                    abc.Text = "System PassKey last changed on  : " & objdt1(0).ToString()
                    btnsp.Text = "Hide UAT Passkey"
                    TextBox2.Visible = True
                    xyz.Visible = True
                    abc.Visible = True
                End If
                If VMT_roles.Contains((strRole.ToUpper)) Then
                    Button1.Visible = True
                    TextBox1.Visible = True
                    TextBox1.BackColor = Drawing.Color.FromArgb(255, 191, 0)
                    TextBox1.ForeColor = Drawing.Color.FromArgb(22, 22, 22)
                    TextBox1.Text = TextBox2.Text
                End If
            End If


        End If
        If txtUserName.Text.Trim.ToUpper() <> username.ToUpper() Then
            Response.Write("<script language=""javascript"">alert('The username you entered and the login you enterd does not match');</script>")
        End If
    End Sub
    Protected Sub Button1_click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            'Anthony 21/01/25
            'Dim str As String = " update dep.uat_passkey_update SET user_id ='" & txtUserName.Text.Trim.ToUpper & "' ,password_up ='" & TextBox1.Text & "' , ip = '" & GetIPAddress() & "', date_sys = sysdate;"
            Dim str As String = "update dep.uat_passkey_update SET user_id ='" & txtUserName.Text.Trim.ToUpper & "' ,password_up ='" & TextBox1.Text & "', ip = '" & GetIPAddress() & "', date_sys = sysdate"
            dtv.ExecuteSQL(str)
            TextBox1.Text = TextBox2.Text
            If dtv.ErrorMessage = "" Then
                dtv.CommitTransaction()
            Else
                dtv.RollBackTransaction()
                ShowPopup("Error while updating the Passkey", dtv.ErrorMessage)
            End If
        Catch ex As Exception
            ShowPopup("Error while updating the Passkey", ex.Message)
        Finally
            dtv.Dispose()
        End Try

    End Sub
    Public Function GetIPAddress() As String
        Try
            If HttpContext.Current.Request.ServerVariables("HTTP_CLIENT_IP") IsNot Nothing Then
                Return HttpContext.Current.Request.ServerVariables("HTTP_CLIENT_IP").ToString().Trim()
            ElseIf HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR") IsNot Nothing Then
                Dim sIPAddress As [String] = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR").ToString().Trim()
                Dim ipArray As String() = sIPAddress.Split(","c)
                Return ipArray(0)
            Else
                Return HttpContext.Current.Request.ServerVariables("REMOTE_ADDR").ToString().Trim()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Me.IsPostBack Then
            abc.Visible = False
            'TextBox1.Visible = False
            Button1.Visible = False
            btnsp.Text = "Access UAT Passkey"
            Dim username As String = TryCast(Session("UserName"), String)
            Label1.Text = ("Welcome" & " " & username)
        End If

    End Sub
    Public Function ShowPopup(ByVal title As String, ByVal body As String)
        'Dim title As String = "Greetings"
        'Dim body As String = "Welcome to ASPSnippets.com"
        ClientScript.RegisterStartupScript(Me.GetType(), "Popup", "ShowPopup('" & title & "', '" & body & "');", True)
        Return True
    End Function
    Public Function ShowPopup1(ByVal title As String, ByVal body As String)
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Popup", "ShowPopup1('{title}', '{body}');", True)
        Return True
    End Function



    Protected Sub BUTTON_CLICK(sender As Object, e As EventArgs) Handles B1.Click
            'Server.Transfer("~/Login.aspx")
            Response.Redirect("Login.aspx")
            'Server.Transfer("~/WebForm2.aspx")
            'server.exit()
            'response.redirect("~/WebForm2.aspx")
            'Context.ApplicationInstance.CompleteRequest()   
    End Sub

    'End Function
End Class