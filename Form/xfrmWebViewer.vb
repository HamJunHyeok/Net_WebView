Imports System.IO
Imports System.Windows.Forms
Imports Microsoft.Web.WebView2.Core
Imports Microsoft.Web.WebView2.WinForms

''' <summary>
''' 26/05/26 준혁 프로젝트 추가
''' 
''' WebView2 기반 공용 웹브라우저 폼임
''' vb6, vb.net 프로젝트에서 실행파일 호출해서 사용함
''' 호출 예시 (VB6): Shell "Net_WebView.exe --url=""https://www.naver.com"" --mode=""address"" --returnfile=""C:\Sense\result"""
''' 호출 예시 (VB.NET): Process.Start("Net_WebView.exe", "--url=""https://www.naver.com"" --mode=""address""")
'''
''' 결과 반환:
'''   웹페이지에서 window.chrome.webview.postMessage(JSON) 호출 시
'''   ReturnFile 경로에 result.json 저장 후 폼 종료
''' ------------------------------------------------------------------------------------------------------------------------------
''' ※ 결과 JSON 구조
'''
''' 주소검색:
'''   { "mode":"address", "우편번호":"12345", "도로명주소":"서울시...",
'''     "지번주소":"...", "도로명영문주소":"...", "도로명코드":"...",
'''     "관리번호":"...", "시도":"...", "시군구":"...", "읍면동":"...",
'''     "도로명":"...", "건물명":"..." }
'''
''' 예방접종:
'''   { "mode":"vaccine", "변경사항":"저장",
'''     "피접종자정보":"값0|값1|값2|...",
'''     "백신정보":"I|값1|값2|값3|값4|값5코드|값6차수|값7일자YYYYMMDD|...|값17접종방법|값18접종부위|...|값24예진의사|..." }
'''
''' ※ 백신정보 인덱스는 기존 VB6의 sVaccineInf(N) 과 동일
''' </summary>
Public Class xfrmWebViewer

    Private clsD_Bridge As clsWebBridge
    Private ReadOnly clsD_params As clsParams
    Private isWebViewReady As Boolean = False
    Private strD_lastVcnInf As String = ""  '예방접종에서 마지막으로 처리한 백신정보 > 중복수신 방지용

    Public Sub New(params As clsParams)
        clsD_params = params
        InitializeComponent()
        sP_ApplyParams()
    End Sub

    '파라미터값 폼에 반영 (타이틀, 사이즈, 최대화여부)
    Private Sub sP_ApplyParams()
        Me.Text = clsD_params.Title
        Me.ClientSize = New System.Drawing.Size(clsD_params.Width, clsD_params.Height)
        If clsD_params.maximize Then
            Me.WindowState = FormWindowState.Maximized
        End If
    End Sub

    '비동기로 실행함
    '기존 WebBrowser 컨트롤에 있는 DocumentComplete 역할 한다고 생각하면 됨
    'EnsureCoreWebView2Async 완료 후 OnWebViewInitialized 에서 처리
    Private Async Sub xfrmWebViewer_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Await wv.EnsureCoreWebView2Async(Nothing)
        Catch ex As Exception
            MessageBox.Show("WebView2 초기화 실패: " & ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error)
            sG_WriteLog("xfrmWebViewer/xfrmWebViewer_Load", "초기화 실패 / Err : " & ex.Message)
            Me.Close()
        End Try
    End Sub


    'WebView2 초기화 완료 이벤트
    '기존 WebBrowser 컨트롤의 DocumentComplete 이벤트 역할:
    '  > 초기화 완료 시점에 URL 네비게이션 + 이벤트 핸들러 등록
    Private Sub OnWebViewInitialized(sender As Object, e As CoreWebView2InitializationCompletedEventArgs) Handles wv.CoreWebView2InitializationCompleted
        If Not e.IsSuccess Then
            MessageBox.Show("WebView2 초기화 오류: " & e.InitializationException.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error)
            sG_WriteLog("xfrmWebViewer/OnWebViewInitialized", "초기화 오류 / Err : " & e.InitializationException.Message)
            Me.Close()
            Return
        End If

        isWebViewReady = True

        '웹페이지 > 앱 메시지 수신 등록
        '기존 CommandStateChange / DocumentComplete 에서 hidden 필드 폴링하던 것을 postMessage 단일 이벤트로 대체
        AddHandler wv.CoreWebView2.WebMessageReceived, AddressOf OnWebMessageReceived
        AddHandler wv.CoreWebView2.NavigationCompleted, AddressOf OnNavigationCompleted '내비게이션 완료 이벤트 등록 > 기존 DocumentComplete 이벤트라고 생각하면 됨

        If clsD_params.Mode = enMode.주소검색 Then
            clsD_Bridge = New clsWebBridge()
            AddHandler clsD_Bridge.OnAddressSelected, AddressOf OnBridgeAddressSelected
            wv.CoreWebView2.AddHostObjectToScript("ocsbridge", clsD_Bridge)
        End If

        '모드별 초기 설정 후 URL 로드 ㄱㄱ
        sP_ConfigureByMode()
        wv.CoreWebView2.Navigate(clsD_params.Url)
    End Sub


    Private Sub OnBridgeAddressSelected(data As clsAddressData)

        If Me.InvokeRequired Then
            Me.Invoke(Sub() OnBridgeAddressSelected(data))
            Return
        End If

        'clsAddressData → JSON 변환 후 파일 저장
        Dim json As String =
            "{" &
            """mode"":""address""," &
            """우편번호"":""" & data.우편번호 & """," &
            """도로명주소"":""" & data.도로명주소 & """," &
            """지번주소"":""" & data.지번주소 & """," &
            """도로명영문주소"":""" & data.도로명영문주소 & """," &
            """도로명코드"":""" & data.도로명코드 & """," &
            """관리번호"":""" & data.관리번호 & """," &
            """시도"":""" & data.시도 & """," &
            """시군구"":""" & data.시군구 & """," &
            """읍면동"":""" & data.읍면동 & """," &
            """도로명"":""" & data.도로명 & """," &
            """건물명"":""" & data.건물명 & """," &
            """건물번호"":""" & data.건물번호 & """," &
            """부가주소"":""" & data.부가주소 & """," &
            """선택주소타입"":""" & data.선택주소타입 & """" &
            "}"

        sP_SaveResult(json)
        Me.Close()

    End Sub

    '내비게이션 완료 이벤트
    '기존 WebBrowser DocumentComplete 이벤트  > 페이지 로드 완료 시점
    Private Async Sub OnNavigationCompleted(sender As Object,
                                            e As CoreWebView2NavigationCompletedEventArgs)
        If Not e.IsSuccess Then
            MessageBox.Show("페이지 로드 실패" & vbNewLine & "오류 코드: " & e.WebErrorStatus.ToString(), clsD_params.Title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            sG_WriteLog("xfrmWebViewer/OnNavigationCompleted", "페이지 로드 실패 / Err : " & e.WebErrorStatus.ToString())
            Return
        End If

        '페이지 로드 완료 후 모드별 JS 처리
        '기존 DocumentComplete 에서 JS_fSetLogInf, DoJavaScript 호출하던 부분임
        Select Case clsD_params.Mode
            Case enMode.예방접종
                Await sP_OnVaccineNavigationCompleted()
            Case enMode.주소검색
                Await sP_InjectAddressBridge()
            Case enMode.주소검색v2
                Await sP_InjectAddressBridge_V2()
        End Select
    End Sub

    Private Async Function sP_InjectAddressBridge() As Threading.Tasks.Task
        Try
            'window.external 을 WebView2 hostObject 로 오버라이드
            '웹페이지가 window.external.lfn_WEB_Cshap_Script2(...) 호출 시
            'hostObjects.sync.ocsbridge.lfn_WEB_Cshap_Script2(...) 로 연결됨
            Dim script As String =
            "(function() {" &
            "  if (window.__ocsBridgeActive) return;" &
            "  window.__ocsBridgeActive = true;" &
            "  try {" &
            "    var bridge = window.chrome.webview.hostObjects.sync.ocsbridge;" &
            "    window.external = bridge;" &
            "  } catch(e) {" &
            "    console.error('ocsbridge 연결 실패: ' + e);" &
            "  }" &
            "})();"

            Await wv.CoreWebView2.ExecuteScriptAsync(script)
        Catch ex As Exception
        End Try
    End Function

    '기존 .net webbrowser는 CommandStateChange 는 상태변화마다 hidden필드 체크함
    '웹뷰에서는 스크립트로 0.3초마다 폴링으로 대체
    Private Async Function sP_InjectAddressBridge_V2() As Threading.Tasks.Task
        Try
            Dim script As String =
                "(function() {" &
                "  if (window.__addrBridgeActive) return;" &
                "  window.__addrBridgeActive = true;" &
                "  setInterval(function() {" &
                "    try {" &
                "      var zip = document.getElementById('hid_selZipCode');" &
                "      if (!zip || zip.value === '') return;" &
                "      var data = {" &
                "        mode: 'address'," &
                "        우편번호: zip.value," &
                "        도로명주소: (document.getElementById('hid_selDoro1').value + document.getElementById('hid_selDoro2').value).trimStart()," &
                "        지번주소: document.getElementById('hid_selJibun').value," &
                "        도로명영문주소: document.getElementById('hid_selEng').value," &
                "        도로명코드: document.getElementById('hid_selDoroCode').value," &
                "        관리번호: document.getElementById('hid_selMngCode').value," &
                "        시도: document.getElementById('hid_sido').value," &
                "        시군구: document.getElementById('hid_gngu').value," &
                "        읍면동: document.getElementById('hid_dong').value," &
                "        도로명: document.getElementById('hid_doroNm').value," &
                "        건물명: document.getElementById('hid_buildNum').value" &
                "      };" &
                "      zip.value = '';" &  '중복 전송 방지 - 읽은 후 즉시 초기화
                "      window.chrome.webview.postMessage(JSON.stringify(data));" &
                "    } catch(e) {}" &
                "  }, 300);" & '요기가 폴링속도 300ms
                "})();"

            Await wv.CoreWebView2.ExecuteScriptAsync(script)
        Catch ex As Exception
        End Try
    End Function

    '호출한 종류에따라 웹뷰컨트롤 설정해주기
    Private Sub sP_ConfigureByMode()

        Select Case clsD_params.Mode
            Case enMode.주소검색
                wv.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = True '팝업허용

            Case enMode.예방접종
                wv.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = True
        End Select

        '아래는 공통설정들
        wv.CoreWebView2.Settings.AreDefaultContextMenusEnabled = False '1. 우클릭 메뉴 비활성화 
        If Debugger.IsAttached = True Then '개발자도구
            wv.CoreWebView2.Settings.AreDevToolsEnabled = True
        Else
            wv.CoreWebView2.Settings.AreDevToolsEnabled = False
        End If


    End Sub


    ' VB6 DocumentComplete 두 가지 분기
    '
    '1. 로그인 페이지 (ocs.jsp 또는 index_ocs.jsp) 로드 완료
    '    > JS로 피접종자/백신 데이터 주입 후 fOcsLoad() 호출
    '    > 기존소스 : JS_fSetLogInf(Web, "inUsrInf", sUData)
    '                JS_fSetLogInf(Web, "inVcnInf", sVData)
    '                DoJavaScript(Web, "fOcsLoad()")
    '
    '2. 결과 페이지 (blank.jsp) 로드 완료
    '    > otStat/otVcnInf/otUsrInf hidden 필드
    '    > 값 변경 감지 시 postMessage로 전송
    '    > 기존: iFlag = otStat.Value > Case 1 > otVcnInf, otUsrInf 읽기
    '─────────────────────────────────────────────────────────────────────────
    Private Async Function sP_OnVaccineNavigationCompleted() As Threading.Tasks.Task
        Try
            ' 현재 URL 확인
            Dim currentUrl As String = wv.CoreWebView2.Source.ToLower()

            If currentUrl.Contains("ocs.jsp") OrElse currentUrl.Contains("index_ocs.jsp") Then
                '로그인 페이지 데이터 주입
                Await sP_InjectVaccineLoginData()

            ElseIf currentUrl.Contains("blank.jsp") Then
                '결과 페이지 결과 감시 브릿지 주입
                Await sP_InjectVaccineResultBridge()
            End If

        Catch ex As Exception
            ' URL 확인 실패는 무시
        End Try
    End Function


    '기존 vb6에서 아래 부분임
    'JS_fSetLogInf Me.Web, "inUsrInf", sUData -> document.getElementById("inUsrInf").value = sUData
    'JS_fSetLogInf Me.Web, "inVcnInf", sVData -> document.getElementById("inVcnInf").value = sVData
    'DoJavaScript Me.Web, "fOcsLoad()" -> fOcsLoad() 함수 실행
    '─────────────────────────────────────────────────────────────────────────
    Private Async Function sP_InjectVaccineLoginData() As Threading.Tasks.Task
        Try
            Dim strL_UserData As String = clsD_params.UserData.Replace("\", "\\").Replace("""", "\""")
            Dim strL_VaccineData As String = clsD_params.VaccineData.Replace("\", "\\").Replace("""", "\""")

            Dim script As String =
                "(function() {" &
                "  try {" &
                "    var elUsr = document.getElementById('inUsrInf');" &
                "    var elVcn = document.getElementById('inVcnInf');" &
                "    if (elUsr) elUsr.value = """ & strL_UserData & """;" &
                "    if (elVcn) elVcn.value = """ & strL_VaccineData & """;" &
                "    if (typeof fOcsLoad === 'function') fOcsLoad();" &
                "  } catch(e) {}" &
                "})();"

            Await wv.CoreWebView2.ExecuteScriptAsync(script)

        Catch ex As Exception
            ' JS 주입 실패 무시
        End Try
    End Function



    ' 기존 VB6 DocumentComplete(blank.jsp) 부분
    'iFlag = otStat.Value          > Case 0: 로그인, Case 1: 등록완료
    'strVcnInf = otVcnInf.Value    > 백신정보 ("|" 구분)
    'strUsrInf = otUsrInf.Value    > 피접종자정보 ("|" 구분)
    'left(strVcnInf, 1)            > "I"=저장, "U"=수정, "D"=삭제
    Private Async Function sP_InjectVaccineResultBridge() As Threading.Tasks.Task
        Try
            Dim bridgeScript As String =
                "(function() {" &
                "  if (window.__wvBridgeActive) return;" &
                "  window.__wvBridgeActive = true;" &
                "  var _lastVcn = '';" &
                "  setInterval(function() {" &
                "    try {" &
                "      var elStat  = document.getElementById('otStat');" &
                "      var elVcn   = document.getElementById('otVcnInf');" &
                "      var elUsr   = document.getElementById('otUsrinf');" &
                "      if (!elStat || !elVcn || !elUsr) return;" &
                "      var stat = parseInt(elStat.value, 10);" &
                "      var vcn  = elVcn.value;" &
                "      var usr  = elUsr.value;" &
                "      if (stat === 1 && vcn !== '' && vcn !== _lastVcn) {" &
                "        _lastVcn = vcn;" &
                "        var flag = vcn.charAt(0);" &
                "        var 변경사항 = flag === 'I' ? '저장' : flag === 'U' ? '수정' : flag === 'D' ? '삭제' : '';" &
                "        window.chrome.webview.postMessage(JSON.stringify({" &
                "          mode: 'vaccine'," &
                "          변경사항: 변경사항," &
                "          피접종자정보: usr," &
                "          백신정보: vcn" &
                "        }));" &
                "      }" &
                "    } catch(e) {}" &
                "  }, 500);" &
                "})();"

            Await wv.CoreWebView2.ExecuteScriptAsync(bridgeScript)

        Catch ex As Exception

        End Try
    End Function


    '웹페이지 메시지 수신
    '모드에 따라 처리되는부분 분기 나눠줘야됨
    Private Sub OnWebMessageReceived(sender As Object, e As CoreWebView2WebMessageReceivedEventArgs)
        Try
            Dim jsonMessage As String = e.TryGetWebMessageAsString()
            If String.IsNullOrEmpty(jsonMessage) Then Return

            '주소검색, 예방접종 외 추가시 아래 case문 추가할것
            Select Case clsD_params.Mode
                Case enMode.주소검색
                    sP_ProcessAddress(jsonMessage)
                Case enMode.예방접종
                    sP_ProcessVaccine(jsonMessage)
                Case Else
                    sP_SaveResult(jsonMessage)
                    Me.Close()
            End Select

        Catch ex As Exception
            MessageBox.Show("메시지 처리 오류: " & ex.Message, clsD_params.Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    '주소검색 결과 처리
    '
    ' 기존 VB.NET CommandStateChange 
    '   getElementById("hid_selZipCode") 등 hidden 필드를 직접 읽던 방식
    '   > 웹페이지에서 postMessage(JSON)으로 전송하면 여기서 수신
    '
    '우편번호가 있는 경우만 저장 후 폼 종료
    ' - 기존: If Len(선택주소.우편번호) > 0 Then ... Me.Close())
    Private Sub sP_ProcessAddress(jsonMessage As String)
        ' 우편번호 값이 있는지 확인 (빈 값이면 무시)
        If Not jsonMessage.Contains("""우편번호""") Then Return

        ' "우편번호":"" 또는 "우편번호": "" 이면 빈 값 > 무시
        If jsonMessage.Contains("""우편번호"":""""") OrElse
           jsonMessage.Contains("""우편번호"": """"") Then Return

        sP_SaveResult(jsonMessage)
        Me.Close()
    End Sub


    '예방접종 결과 처리
    '
    ' 기존 VB6 DocumentComplete(blank.jsp, Case 1) 대응:
    '   strVcnInf = otVcnInf.Value
    '   strUsrInf = otUsrInf.Value
    '   left(strVcnInf, 1) > "I"=저장 / "U"=수정 / "D"=삭제
    '   sVaccineInf = Split(strVcnInf, "|")
    '   sUserInf    = Split(strUsrInf, "|")
    '
    ' ※ 백신정보/피접종자정보는 기존 "|" 구분 문자열 그대로 JSON에 보존
    '    > 호출측(VB6)에서 JSON 파싱 후 Split("|") 그대로 사용 가능
    '    > sVaccineInf(5)=접종코드, (6)=차수, (7)=접종일자(YYYYMMDD),
    '       (10)=로트번호, (13)=백신명, (17)=접종방법, (18)=접종부위,
    '       (19)=?, (24)=예진의사 (기존 VB6 인덱스와 동일)
    '─────────────────────────────────────────────────────────────────────────
    Private Sub sP_ProcessVaccine(jsonMessage As String)
        ' 백신정보 없으면 무시
        If Not jsonMessage.Contains("""백신정보""") Then Return
        If jsonMessage.Contains("""백신정보"":""""") OrElse
           jsonMessage.Contains("""백신정보"": """"") Then Return

        ' 중복 수신 방지 (브릿지 JS의 _lastVcn 과 별도로 앱 단에서도 체크)
        If jsonMessage = strD_lastVcnInf Then Return
        strD_lastVcnInf = jsonMessage

        ' 삭제(D)는 저장 없이 폼 종료
        ' 기존 VB6: strD_변경사항 = "삭제" 인 경우 별도 저장 처리 없음
        If jsonMessage.Contains("""변경사항"":""삭제""") OrElse
           jsonMessage.Contains("""변경사항"": ""삭제""") Then
            Me.Close()
            Return
        End If

        ' 저장(I) 또는 수정(U): JSON 파일 저장 후 폼 유지
        ' 기존 VB6: tmrUnload.Enabled = True (타이머로 잠시 후 종료)
        ' > Net_WebView는 저장 완료 후 바로 종료
        ' > 필요 시 Me.Close() 제거하고 예방접종이나 데스크에서 파일 감시 후 재호출하면 됨
        sP_SaveResult(jsonMessage)
        Me.Close()
    End Sub


    '결과 JSON 파일 저장
    Private Sub sP_SaveResult(json As String)
        Try
            Dim savePath As String = clsD_params.ReturnFile

            If Not savePath.EndsWith(".json", StringComparison.OrdinalIgnoreCase) Then
                savePath = Path.Combine(savePath, "result.json")
            End If

            Dim dir As String = Path.GetDirectoryName(savePath)
            If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If

            File.WriteAllText(savePath, json, System.Text.Encoding.UTF8)

        Catch ex As Exception
            MessageBox.Show("결과 저장 실패: " & ex.Message,
                            clsD_params.Title, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    '폼 종료 시 리소스 해제
    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        MyBase.OnFormClosed(e)
        If wv IsNot Nothing Then
            RemoveHandler wv.CoreWebView2InitializationCompleted, AddressOf OnWebViewInitialized
            If wv.CoreWebView2 IsNot Nothing Then
                RemoveHandler wv.CoreWebView2.WebMessageReceived, AddressOf OnWebMessageReceived
                RemoveHandler wv.CoreWebView2.NavigationCompleted, AddressOf OnNavigationCompleted
            End If
            wv.Dispose()
        End If
    End Sub

End Class