Imports System
Imports System.Windows.Forms
Imports Microsoft.Web.WebView2.Core

Module mdl메인

    Sub Main(args As String())

        sG_WriteLog("mdl메인/Main", "프로그램 실행")
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        If Debugger.IsAttached = True Then
            args = New String() {
            "--program=6 ",
            "--mode=0 ",
            "--url=http://post2.neochart.co.kr/v2/index.html ",
            "--returnfile=C:\Sense\Resource\WebView\Address.json ",
            "--title=주소 검색 ",
            "--width=435 ",
            "--height=500 "
        }
        End If

        'webview2 런타임 설치되어있는지 확인한번 해야함
        '기존에 예방접종 프로젝트에서 MicrosoftEdgeWebview2Setup.exe 설치해주는 부분이 있긴했지만 한번 더 체크함
        sG_WriteLog("mdl메인/Main", "WebView2 Runtime Check")
        If Not sP_CheckWebView2Runtime() Then
            Exit Sub
        End If


        sG_WriteLog("mdl메인/Main", "Get Params")
        Dim params As clsParams
        Try
            params = ParseArguments(args)
        Catch ex As Exception
            MessageBox.Show("파라미터 오류: " & ex.Message, "WebViewer", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        If String.IsNullOrEmpty(params.Url) Then
            '파라미터 url 없으면 종료
            Exit Sub
        End If

        sG_WriteLog("mdl메인/Main", "WebViewer 실행!! / 요청 URL : " & params.Url)

        Application.Run(New xfrmWebViewer(params))
    End Sub


    Private Function sP_CheckWebView2Runtime() As Boolean
        Try
            CoreWebView2Environment.GetAvailableBrowserVersionString()
            Return True
        Catch ex As Exception
            '센스, 센플, 메디는 기존 예방접종때문에 배포됐던거 파일 있나 체크
            Dim strL_FilePath As String = "C:\Sense\Resource\VccModule\MicrosoftEdgeWebview2Setup.exe"
            Dim strL_FilePath2 As String = "C:\Medichart\Resource\VccModule\MicrosoftEdgeWebview2Setup.exe"
            Dim blnL_UseFile As Boolean = False
            Dim strL_Msg As String = "
"
            If Dir(strL_FilePath, FileAttribute.Normal) <> "" Or Dir(strL_FilePath2, FileAttribute.Normal) <> "" Then
                strL_Msg = "WebView2 런타임이 설치되어 있지 않습니다." & vbNewLine & vbNewLine &
                "Microsoft Edge WebView2 런타임을 설치해야 프로그램을 사용할 수 있습니다." & vbNewLine & vbNewLine &
                "설치를 진행하시겠습니까?"
                blnL_UseFile = True
            Else
                strL_Msg = "WebView2 런타임이 설치되어 있지 않습니다." & vbNewLine & vbNewLine &
                "Microsoft Edge WebView2 런타임을 설치해야 이 프로그램을 사용할 수 있습니다." & vbNewLine & vbNewLine &
                "지금 다운로드 페이지를 여시겠습니까?"
            End If

            If MessageBox.Show(strL_Msg, "런타임 필요", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                If blnL_UseFile = True Then
                    If Dir(strL_FilePath, FileAttribute.Normal) = "" Then
                        Process.Start(strL_FilePath2)
                    Else
                        Process.Start(strL_FilePath)
                    End If
                Else
                    Process.Start("https://developer.microsoft.com/en-us/microsoft-edge/webview2/")
                End If
            End If

            Return False
        End Try
    End Function

    ''' <summary>
    ''' 커맨드라인 인수 파싱
    '''   --program="0"              프로그램 enum값
    '''   --url="https://..."        열 URL (필수)
    '''   --title="제목"              창 제목 (선택, 기본: WebViewer)
    '''   --returnfile="C:\Sense"    결과 저장 경로 (선택)
    '''   --mode="address"           동작 모드 (선택: address / vaccine)
    '''   --width=1024               창 너비 px (선택)
    '''   --height=768               창 높이 px (선택)
    '''   --maximize                 최대화 (선택)
    '''   --userdata="값1|값2|..."    예방접종 피접종자 정보 (예방접종전용)
    '''   --vaccinedata="값1|값2|..." 예방접종 백신 정보 (예방접종전용)
    ''' </summary>
    Public Function ParseArguments(args As String()) As clsParams

        Dim p As New clsParams()

        For Each arg As String In args
            Dim lower As String = arg.ToLower()

            If lower.StartsWith("--program=") Then
                p.Program = ParseProgram(GetParamValue(arg))
            ElseIf lower.StartsWith("--url=") Then
                p.Url = GetParamValue(arg)
            ElseIf lower.StartsWith("--title=") Then
                p.Title = GetParamValue(arg)
            ElseIf lower.StartsWith("--returnfile=") Then
                p.ReturnFile = GetParamValue(arg)
            ElseIf lower.StartsWith("--mode=") Then
                p.Mode = ParseMode(GetParamValue(arg))
            ElseIf lower.StartsWith("--width=") Then
                Dim w As Integer
                If Integer.TryParse(GetParamValue(arg), w) AndAlso w > 0 Then p.Width = w
            ElseIf lower.StartsWith("--height=") Then
                Dim h As Integer
                If Integer.TryParse(GetParamValue(arg), h) AndAlso h > 0 Then p.Height = h
            ElseIf lower = "--maximize" Then
                p.maximize = True
            ElseIf lower.StartsWith("--userdata=") Then
                p.UserData = GetParamValue(arg)
            ElseIf lower.StartsWith("--vaccinedata=") Then
                p.VaccineData = GetParamValue(arg)
            End If
        Next

        Return p
    End Function

    '--key="value" 또는 --key=value 에서 값 부분 추출
    Private Function GetParamValue(arg As String) As String
        Dim idx As Integer = arg.IndexOf("="c)
        If idx < 0 Then Return String.Empty
        Return arg.Substring(idx + 1).Trim(""""c)
    End Function

End Module
