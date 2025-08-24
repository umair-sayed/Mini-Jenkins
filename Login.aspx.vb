Imports System.IO
Imports DbUtility
Imports System.Data.OracleClient
Imports System
Imports System.Data
Imports System.Globalization
'txtUserName
Imports System.Drawing
Imports System.Data.DataTable

Public Class login

    Inherits System.Web.UI.Page
    Dim body As String

    Private Property urlstring As String
    'Dim part As String
    '    'If CheckBox3.Checked = False Then
    '    Dim message As String = "Kindly check any component to add in the package folder"
    '    DirMake()
    '    Dim script As String = "window.onload = function(){ alert('"
    '    script &= message
    '    script &= "')};"
    '    ClientScript.RegisterStartupScript(Me.GetType(), "SuccessMessage", script, True)

    ' End If


    Sub DirMake()
        ' The file system path we need to split.
        Dim s As String = "C:\Users\Sam\Documents\Perls\Main"

        ' Split the string on the backslash character.
        Dim parts As String() = s.Split(New Char() {"\"c})

        ' Loop through result strings with For Each.

        For Each part In parts

            ' BTNCLICK()
        Next
    End Sub
    Sub btn(ByVal strDeploymentNumber As String)
        Dim y As String = "GC_Deployment_Phase_3.3_UAT_Drop_"
        Dim z As String = "_R3.3_2.3.3."
        Try
            'Dim yy As String = strDeploymentNumber & "." & 
            'Dim zz As String = y & strDeploymentNumber & z & yy
            Dim umi As String = "C:\Deployments\"
            'Dim path As String = umi & zz
            '  Dim di As DirectoryInfo = New DirectoryInfo(path)
            'If Not di.Exists Then
            '    di.Create()
            'End If
            Dim datarow As String
            Dim constr As String

            constr = ConfigurationManager.AppSettings("con")
            Application("con") = constr
            Dim obj3 As New DbUtility.DataObjectClass(constr)
            Dim SqlStr As String
            Dim ObjDt As DataTable
            Dim i As Integer
            SqlStr = "select distinct(dep_path) from internal_deployment_details u where U.INTERNAL_DEPLOYMENT_ID='ID00016942' AND substr(DEP_COMPONENT_NAME, -4, 4) in ('aspx','.dll')"
            ' datarow = obj3.getSQLDataRow(SqlStr)
            ObjDt = obj3.getSQLDataTable(SqlStr)
            If Not ObjDt Is Nothing Then
                For i = 0 To obj3.getSQLDataTable(SqlStr).Rows.Count - 1
                    datarow = obj3.getSQLDataTable(SqlStr).Rows(i).ItemArray(0).ToString
                    ' Dim final As DirectoryInfo = New DirectoryInfo(path & "\" & datarow)
                    'If Not final.Exists Then
                    '    final.Create()
                    'End If

                Next
                ' str = IIf(IsDBNull(ObjDt.Rows(0).ItemArray(0)), "NA", ObjDt.Rows(0).ItemArray(0))
            End If
            i = 0
            ObjDt = Nothing
            SqlStr = ""
            'ObjLVDataTable = GenericHelper.getDataTable(str)
            'If Not datarow Is Nothing Then
            '    If Not IsDBNull(ObjDR1.Item(0)) Then
            '    End If
            'End If
        Catch ex As Exception
            Dim script As String = "window.onload = function(){ alert('"
            script &= ex.Message
            script &= "')};"
            ClientScript.RegisterStartupScript(Me.GetType(), "SuccessMessage", script, True)
        End Try
    End Sub


    'Protected Sub DropDownList1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownList1.SelectedIndexChanged
    '    Dim deployment As String
    '    If DropDownList1.Text = 29 Then
    '        deployment = "29"
    '    Else
    '        deployment = "31"
    '    End If
    '    BTNCLICK(deployment)
    'End Sub

    'Protected Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
    '    If TextBox Then
    'End Sub
    Protected Sub Button3_click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim constr As String

        constr = ConfigurationManager.AppSettings("con")
        Application("con") = constr

        Dim obj3 As New DbUtility.DataObjectClass(constr)
        Dim obj30 As New DbUtility.DataObjectClass(constr)
        Dim SqlStr As String
        Dim objCVDataRow As DataRow
        'Dim obj2 As DataRow
        SqlStr = "select d.user_id,user_role from dep_user_master d where d.user_id = upper('" & txtUserName.Text & "')"
        objCVDataRow = obj30.getSQLDataRow(SqlStr)
        objCVDataRow = obj3.getSQLDataRow(SqlStr)
        If Not objCVDataRow Is Nothing Then
            'btn(objCVDataRow(0).ToString)
            Session("UserName") = Server.HtmlEncode(objCVDataRow(0).ToString)
            If (objCVDataRow(0).ToString.ToUpper) = "MANAGER" OrElse (objCVDataRow(0).ToString.ToUpper) = "ADMIN" Then

            End If
            'Server.Transfer("~/FolderStructure/WebApplication1/Webform2.aspx")
            Try
                Response.Redirect("BuildStatus.aspx")
                'Server.Transfer("~/WebForm2.aspx")
                'server.exit()
                'response.redirect("~/WebForm2.aspx")
                'Context.ApplicationInstance.CompleteRequest()
            Catch ex As Exception
                ShowPopup("Error", ex.Message)
            End Try
            '~/WebForm2.aspx")
            'Response.Redirect("Webform2.aspx")
        Else
            'Try
            'Response.Redirect("Buildform.aspx")
            '    'Server.Transfer("~/WebForm2.aspx")
            '    'server.exit()
            '    'response.redirect("~/WebForm2.aspx")
            '    'Context.ApplicationInstance.CompleteRequest()
            'Catch ex As Exception
            '    ShowPopup("Error", ex.Message)
            'End Try
            'Dim message As String = "Please Login using Your IDT credentials"
            'Helper.GetErrorMessageAlert(message)
            'hi(Nothing, System.EventArgs.Empty)
            'Dim title As String = "Greetings"
            Dim body As String = "Kindly enter valid IDT credentials"

            ShowPopup("Error", body)
            Exit Sub
        End If
        Try
        Catch ex As Exception
            Dim script As String = "window.onload = function(){ alert('"
            script &= ex.Message
            script &= "')};"
            ClientScript.RegisterStartupScript(Me.GetType(), "SuccessMessage", script, True)
        End Try
        'LoginButton(deployment)
        ' End If
    End Sub
    Public Shared Function SentenceCase(ByVal Input As String) As String
        Dim SentenceBreakers As String = System.Text.RegularExpressions.Regex.Escape(".!?_" & vbCrLf)
        Dim Pattern As String = "((?<=^[^" & SentenceBreakers & "\w]{0,})[a-z]|(?<![" & SentenceBreakers & "])(?<=[" & SentenceBreakers & "][^" & SentenceBreakers & "\w]{0,})[a-z])"
        Return System.Text.RegularExpressions.Regex.Replace(Input, Pattern, Function(m) m.Value(0).ToString().ToUpper() & m.Value.Substring(1))

    End Function
    Protected Sub Button4_click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            Dim constr As String

            constr = ConfigurationManager.AppSettings("con")
            Application("con") = constr
            Dim obj3 As New DbUtility.DataObjectClass(constr)
            Dim SqlStr As String
            Dim objCVDataRow As DataRow
            SqlStr = "select d.user_id,user_role from dep_user_master d where d.user_id = upper('" & txtUserName.Text & "')"
            ' datarow = obj3.getSQLDataRow(SqlStr)
            objCVDataRow = obj3.getSQLDataRow(SqlStr)
            If Not objCVDataRow Is Nothing Then
                'btn(objCVDataRow(0).ToString)
                Session("UserName") = Server.HtmlEncode(SentenceCase(objCVDataRow(0).ToString))
                Server.Transfer("~/SetPassword.aspx")
                Server.Transfer("~/BuildForm.aspx")
                Server.Transfer("~/BuildStatus.aspx")
                'Response.Redirect("~/SetPassword.aspx")'
                'Server.exit()'
                'urlstring = Page.ResolveUrl("SetPassword.aspx", False)'
                'Session("UserName") = Server.HtmlEncode(txtUserName.Text)
            Else
                body = "Kindly enter valid IDT credentials"

                ShowPopup("Error", body)
            End If

            'Server.Transfer("~/WebForm2.aspx")
            'server.exit()
            'response.redirect("~/WebForm2.aspx")
            'Context.ApplicationInstance.CompleteRequest()
        Catch ex As Exception
            ShowPopup("Error", ex.Message)
        End Try
    End Sub
    Protected Sub LoginButton_click(sender As Object, e As EventArgs) Handles loginButton.Click
        ' MsgBox()
        Dim constr As String

        constr = ConfigurationManager.AppSettings("con")
        Application("con") = constr

        Dim obj3 As New DbUtility.DataObjectClass(constr)
        Dim obj30 As New DbUtility.DataObjectClass(constr)
        Dim SqlStr As String
        Dim objCVDataRow As DataRow
        'Dim obj2 As DataRow
        SqlStr = "select d.user_id,user_role from dep_user_master d where d.user_id = upper('" & txtUserName.Text & "')"
        objCVDataRow = obj30.getSQLDataRow(SqlStr)
        objCVDataRow = obj3.getSQLDataRow(SqlStr)
        If Not objCVDataRow Is Nothing Then
            'btn(objCVDataRow(0).ToString)
            Session("UserName") = Server.HtmlEncode(objCVDataRow(0).ToString)
            If (objCVDataRow(0).ToString.ToUpper) = "MANAGER" OrElse (objCVDataRow(0).ToString.ToUpper) = "ADMIN" Then

            End If
            'Server.Transfer("~/FolderStructure/WebApplication1/Webform2.aspx")
            Try
                Response.Redirect("Buildform.aspx")
                'Server.Transfer("~/WebForm2.aspx")
                'server.exit()
                'response.redirect("~/WebForm2.aspx")
                'Context.ApplicationInstance.CompleteRequest()
            Catch ex As Exception
                ShowPopup("Error", ex.Message)
            End Try
            '~/WebForm2.aspx")
            'Response.Redirect("Webform2.aspx")
        Else
            'Try
            'Response.Redirect("Buildform.aspx")
            '    'Server.Transfer("~/WebForm2.aspx")
            '    'server.exit()
            '    'response.redirect("~/WebForm2.aspx")
            '    'Context.ApplicationInstance.CompleteRequest()
            'Catch ex As Exception
            '    ShowPopup("Error", ex.Message)
            'End Try
            'Dim message As String = "Please Login using Your IDT credentials"
            'Helper.GetErrorMessageAlert(message)
            'hi(Nothing, System.EventArgs.Empty)
            'Dim title As String = "Greetings"
            Dim body As String = "Kindly enter valid IDT credentials"

            ShowPopup("Error", body)
            Exit Sub
        End If
        Try
        Catch ex As Exception
            Dim script As String = "window.onload = function(){ alert('"
            script &= ex.Message
            script &= "')};"
            ClientScript.RegisterStartupScript(Me.GetType(), "SuccessMessage", script, True)
        End Try
        'LoginButton(deployment)
        ' End If
    End Sub
    Public Function hi()

        Dim url As String = "/MrPackager/Webform2.aspx"

        ''Response.Redirect(url); // Old way
        'Dim uu As String = server.htmlencode("<script>window.location.href='/Webform2.aspx';</script>")
        Response.Redirect(url)
        'Response.End()
    End Function
    Public Function ShowPopup(ByVal title As String, ByVal body As String)
        'Dim title As String = "Greetings"
        'Dim body As String = "Welcome to ASPSnippets.com"
        ClientScript.RegisterStartupScript(Me.GetType(), "Popup", "ShowPopup('" & title & "', '" & body & "');", True)
        Return True
    End Function

    Private Sub login_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Private Sub Page_PreLoad(sender As Object, e As EventArgs) Handles Me.PreLoad

    End Sub
    'Protected Sub ShowPopup(ByVal sender As Object, ByVal e As EventArgs)
    '    'Dim title As String = "Greetings"
    '    'Dim body As String = "Welcome to ASPSnippets.com"
    '    'ClientScript.RegisterStartupScript(Me.GetType(), "Popup", "ShowPopup('" & title & "', '" & body & "');", True)
    'End Sub

    Private Sub Page_PreRender(sender As Object, e As EventArgs) Handles Me.PreRender

    End Sub
End Class