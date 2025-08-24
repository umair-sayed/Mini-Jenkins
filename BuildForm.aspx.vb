'BuildForm.aspx.vb

Imports System.Drawing
Imports DbUtility
Imports System.IO
Imports System.Data
Imports System.Text
Imports System.Data.OracleClient
Imports System.Configuration

Public Class BuildForm
    Inherits System.Web.UI.Page
    Private changesetID As String = ""
    Dim objDatatable As DataTable
    Dim objDataRow As DataRow
    Dim objectRow As DataRow
    Dim str As String = ""
    Dim str2 As String = ""
    Dim StrQry As String = ""


    Private Sub ShowAlert(ByVal message As String)
        ClientScript.RegisterStartupScript(Me.GetType(), "Alert", "alert('" & message & "');", True)
    End Sub
    
    Private Sub AppendStatus(message As String)
        AppendTextWithColor(message, Color.Green)
    End Sub

    Private Sub AppendTextWithColor(text As String, color As Color)
        txtOutput.Text = txtOutput.Text & text
        txtOutput.Text = txtOutput.Text & vbCrLf
    End Sub

    Protected Sub btnSyncAndBuild_Click(sender As Object, e As EventArgs) Handles btnSyncAndBuild.Click

        If String.IsNullOrEmpty(txtChangesetID.Text) Then
            ShowAlert("Please Enter a Value!")
            Return
        End If

        changesetID = txtChangesetID.Text.Trim()
        txtOutput.Text = ""
        Dim script As String = ""
        If String.IsNullOrEmpty(changesetID) Or changesetID.Length < 10 Then
            'AppendStatus("Please enter a valid Git changeset ID.")
            ShowAlert("Minimum value should be of length 10")
            btnSyncAndBuild.Enabled = True
            Return
        Else
            Dim objLVDOC As New DataObjectClass
            StrQry = "select count(*) from GitSyncAndBuild ww where ww.txtshakey='" & changesetID & "'"
            objDataRow = objLVDOC.getSQLDataRow(StrQry)
            If Not IsNothing(objDataRow) AndAlso objDataRow.Item(0) >= 1 Then
                If objDataRow.Item(0) = 0 Then
                    ShowAlert("Data inserted successfully")
                    Return
                Else
                    StrQry = "select BUILDLOG,DATEINSERTDAT,STATUS from GitSyncAndBuild ww where ww.TxtShaKey='" & changesetID & "' and rownum=1"
                    Dim objDataRow2 As DataRow = objLVDOC.getSQLDataRow(StrQry)
                    AppendStatus("Build Already Initiated At " & objDataRow2.Item(1) & " Below Are The Logs ....." & vbCrLf & "" & objDataRow2.Item(0))
                    Try
                        If objDataRow2.Item(2) = "Success" Then
                            txtOutput.CssClass = "build-success"
                        ElseIf objDataRow2.Item(2) = "Partial" Then
                            txtOutput.CssClass = "build-Partialsuccess"
                        ElseIf objDataRow2.Item(2) = "Failure" Then
                            txtOutput.CssClass = "build-failure"
                        Else
                            txtOutput.CssClass = "bad-dev"
                        End If
                    Catch ex As Exception

                    End Try

                    btnSyncAndBuild.Enabled = True
                    'script = "setTimeout(function() { window.location.reload(); }, 5000);"
                    'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "refreshPage", script, True)
                    Exit Sub
                End If
            Else
                StrQry = "Insert into GitSyncAndBuild (txtshakey,BuildFlag,DATEINSERTDAT,BranchName) values ( '" & txtChangesetID.Text.Trim() & "','Initiating Build', sysdate,'" & ddlBranch.SelectedItem.Value & "') "
                objLVDOC.ExecuteSQL(StrQry)
                If objLVDOC.ErrorMessage <> "" Then
                    AppendStatus("Error Inserting the data in DB " & objLVDOC.ErrorMessage)
                Else
                    objLVDOC.CommitTransaction()
                End If
            End If
            objLVDOC.Dispose()
            objLVDOC = Nothing
        End If

        'Dim objectRow2 As DataRow
        'Dim object1 As New DataObjectClass
        'str = "select count(*) from GitSyncAndBuild ww where ww.txtshakey='" & changesetID & "'"
        'objectRow2 = object1.getSQLDataRow(str)
        'If (objectRow2.Item(0)) <> 0 Then
        '    ShowAlert("Data successfully inserted")
        'End If
    End Sub
End Class