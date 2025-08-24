Imports System.IO
Imports System.Data
Imports System.Text
Imports DbUtility
Imports System.Data.OracleClient
Imports System.Configuration

Public Class SetFileAndKey
    Inherits System.Web.UI.Page

    Private changesetID As String = ""
    Dim strRole As String = ""
    Dim strUserName As String = ""
    Dim objDatatable As DataTable
    Dim dtv As New DataObjectClass
    Dim objDataRow As DataRow
    Dim obj1 As New DbUtility.DataObjectClass
    Dim objdt1 As DataRow
    Dim StrQry As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not Me.IsPostBack Then
            ' Initialize or load anything on page load if required.
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If String.IsNullOrEmpty(txtSSHKey.Text) Then
            ShowAlert("Please Enter a Valid Key value!")
            Return
        End If
        'If txtSSHKey.Text.Length <> 0 Then
        '    ShowAlert(" Please put only one entry")
        '    Return
        'End If
        'If txtSSHKey.Text.Length = 0 Then
        '    ShowAlert(" Please put value in the entry")
        '    Return
        'End If

        If search.Text.Length = 0 Then

        End If

        

        Dim branchname As String
        Dim dateinsertdat As String
        Dim checkedinfile As String
        Dim buildflag As String
        Dim status As String
        Dim buildlog As String
        Dim dtTable As New DataTable
        Dim constring As String
        constring = ConfigurationManager.AppSettings("DBServer")
        Dim sshKey As String = txtSSHKey.Text.Trim()
        Dim searchPattern As String = search.Text.Trim()

        'If String.IsNullOrEmpty(sshKey) Or String.IsNullOrEmpty(searchPattern) Then
        '    ShowAlert("Both fields are required. Please fill in all fields.")
        '    Return
        'End If

        Try
            ' Search files in the Downloads directory
            'Dim foundFiles As List(Of String) = SearchFilesInDownloadsDirectory(searchPattern)

            '' Display found files
            'If foundFiles.Count > 0 Then
            '    Dim sbFiles As New StringBuilder()
            '    sbFiles.Append("Found Files:")
            '    sbFiles.Append("<ul>")
            '    For Each file As String In foundFiles
            '        sbFiles.Append("<li>" & file & "</li>")
            '    Next
            '    sbFiles.Append("</ul>")
            '    ltFiles.Text = sbFiles.ToString()
            'Else
            '    ltFiles.Text = "<p>No files found matching the search pattern.</p>"
            'End If

            ' Existing code to process the SSH key and display the table
            Dim objdata As New DataObjectClass
            Dim ArrParams As OracleParameter() = {
                New OracleParameter("i_TXTSHAKEY", OracleType.VarChar, 100),
                New OracleParameter("o_cursor", OracleType.Cursor)
            }

            ArrParams(0).Value = sshKey
            ArrParams(1).Direction = ParameterDirection.Output
            dtTable = objdata.getProcDataTable("SSH_SEARCH_KEY", ArrParams)

            Dim dt As New DataTable
            dt.Columns.AddRange(New DataColumn() {
                New DataColumn("STATUS", GetType(System.String)),
                New DataColumn("BRANCHNAME", GetType(System.String)),
                New DataColumn("DATEINSERTDAT", GetType(System.String)),
                New DataColumn("BUILDFLAG", GetType(System.String)),
                New DataColumn("CHECKEDINFILE", GetType(System.String)),
                New DataColumn("Logs", GetType(System.String))
            })

            For Each objDataRow1 As DataRow In dtTable.Rows
                status = objDataRow1(0).ToString()
                branchname = objDataRow1(1).ToString()
                dateinsertdat = objDataRow1(2).ToString()
                buildflag = objDataRow1(3).ToString()
                checkedinfile = objDataRow1(4).ToString()
                buildlog = objDataRow1(5).ToString()
                dt.Rows.Add(status, branchname, dateinsertdat, buildflag, checkedinfile, buildlog)
            Next

            'Download logs Section
            Dim sb As New StringBuilder()
            sb.Append("<h3>Search Results:</h3>")
            sb.Append("<table cellpadding='5' cellspacing='0' style='border: 1px solid #ccc;font-size: 9pt;font-family:Arial'>")
            sb.Append("<tr>")
            For Each column As DataColumn In dt.Columns
                If column.ColumnName <> "Logs" Then
                    sb.Append("<th style='background-color: #B8DBFD;border: 1px solid #ccc'>" & column.ColumnName & "</th>")
                End If
            Next
            sb.Append("<th style='background-color: #B8DBFD;border: 1px solid #ccc'>Logs</th>")
            sb.Append("</tr>")
            Dim rowindex As Integer = 0
            For Each row As DataRow In dt.Rows
                sb.Append("<tr>")
                For Each column As DataColumn In dt.Columns
                    If column.ColumnName <> "Logs" Then
                        sb.Append("<td style='width:100px;border: 1px solid #ccc'>" & row(column.ColumnName).ToString() & "</td>")
                    End If
                Next
                ' Add a button to download logs
                sb.Append("<td style='width:100px;border: 1px solid #ccc'>")
                sb.Append("<input type='hidden' id='clob1_" & rowindex & "' value='" & row(5).ToString() & "' />")
                sb.Append("<button id ='btn' class='button-27' onclick='DownloadLogs(" & rowindex & ")'>Download</button>")
                sb.Append("</td>")
                sb.Append("</tr>")
                rowindex += 1
            Next
            sb.Append("</table>")

            ltTable.Text = sb.ToString()

        Catch ex As Exception
            ShowAlert("An error occurred while processing the data. Please try again.")
        End Try
    End Sub
    Protected Sub btnSearchFiles_Click(sender As Object, e As EventArgs) Handles btnSearchFiles.Click
        If String.IsNullOrEmpty(search.Text) Then
            ShowAlert("Please Enter file name!")
            Return
        End If
        
        Try
            Dim hosted_bin_path As String = ConfigurationManager.AppSettings("HostedBinPath")
            Dim searchTerm As String = search.Text.Trim()
            Dim downloadsPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), hosted_bin_path)

            If Not Directory.Exists(downloadsPath) Then
                ShowAlert("Downloads directory not found.")
                Return
            End If

            ' Search for files containing the search term
            Dim files As String() = Directory.GetFiles(downloadsPath, "*" & searchTerm & "*.dll")

            ' Date and Time Section
            Dim sb As New StringBuilder()
            sb.Append("<table cellpadding='5' cellspacing='0' style='border: 1px solid #ccc; font-size: 9pt; font-family: Arial'>")
            sb.Append("<tr>")
            sb.Append("<th style='background-color: #B8DBFD; border: 1px solid #ccc'>File Name</th>")
            sb.Append("<th style='background-color: #B8DBFD; border: 1px solid #ccc'>Date Modified</th>")
            sb.Append("<th style='background-color: #B8DBFD; border: 1px solid #ccc'>Size (KB)</th>")
            sb.Append("</tr>")

            For Each file As String In files
                Dim fileInfo As New FileInfo(file)
                sb.Append("<tr>")
                sb.AppendFormat("<td style='width: 100px; border: 1px solid #ccc'>{0}</td>", fileInfo.Name)
                sb.AppendFormat("<td style='width: 100px; border: 1px solid #ccc'>{0}</td>",
                                fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"))
                Dim sizeKB As Long = If(fileInfo.Length > 0, fileInfo.Length \ 1024, 0)
                sb.AppendFormat("<td style='width: 100px; border: 1px solid #ccc'>{0} KB</td>", sizeKB.ToString())
                sb.Append("</tr>")
            Next

            'sb.Append("</table>")
            sb.Append("</table>")
            ltFileResults.Text = sb.ToString()

        Catch ex As DirectoryNotFoundException
            ShowAlert("Downloads directory not found.")
        Catch ex As UnauthorizedAccessException
            ShowAlert("Access to the directory is denied.")
        Catch ex As Exception
            ShowAlert("An error occurred while searching for files: " & ex.Message)
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        'If Then
        '    ShowAlert("Logged Out Successfully")
        'End If
        Server.Transfer("Login.aspx")
        txtSSHKey.Text = ""
        search.Text = ""
        ltFiles.Text = ""
        ltTable.Text = ""
        search.Text = ""
        ltFileResults.Text = ""
    End Sub

    Private Sub ShowAlert(ByVal message As String)
        ClientScript.RegisterStartupScript(Me.GetType(), "Alert", "alert('" & message & "');", True)
    End Sub

    Private Function SearchFilesInDownloadsDirectory(searchPattern As String) As List(Of String)
        Dim downloadsPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")
        Dim foundFiles As New List(Of String)

        If Directory.Exists(downloadsPath) Then
            Dim files As String() = Directory.GetFiles(downloadsPath, searchPattern, SearchOption.TopDirectoryOnly)
            foundFiles.AddRange(files)
        Else
            ShowAlert("Downloads directory does not exist.")
        End If

        Return foundFiles
    End Function

    'Buttons 27 and 146
End Class