Public Module mdl함수

    Public Sub sG_WriteLog(ByVal strModule As String, ByVal strMsg As String, ByVal Optional LogKind As ocsEnumLogKind = ocsEnumLogKind.LogProcess, Optional blnWriteFile As Boolean = True)

        Dim strL_Msg As String = ""
        strL_Msg = strMsg
        strMsg = "[" & Format(Now, "yyyyMMdd") & " " & Format(Now, "hh:mm:ss:fff tt") & "] - " & strModule & " : " & strMsg

        If Debugger.IsAttached Then
            Debug.Print(strMsg)
            Return
        End If

        If blnWriteFile = True Then
            Dim strL_LogKind As String = ""
            Select Case LogKind
                Case ocsEnumLogKind.LogProcess : strL_LogKind = "Process"
                Case ocsEnumLogKind.LogError : strL_LogKind = "Error"
                Case ocsEnumLogKind.LogQuery : strL_LogKind = "Query"
            End Select
            Dim strL_FileName As String
            Dim strL_Path As String = "C:\Sense\Resource\Log"

            strL_FileName = strL_Path & strL_LogKind & "_WebView_" & Format(Now, "yyyyMMdd") & ".txt"

            sG_WriteTextFile(strL_FileName, strMsg)

        End If
    End Sub

    Public Sub sG_WriteTextFile(ByVal strTxtFileName As String, ByVal strMsg As String)
        Try
            Dim objL_StreamWrite As System.IO.StreamWriter
            objL_StreamWrite = New System.IO.StreamWriter(strTxtFileName, True)

            objL_StreamWrite.WriteLine(strMsg)
            objL_StreamWrite.Close()
            objL_StreamWrite.Dispose()

        Catch ex As Exception

        End Try

    End Sub

End Module
