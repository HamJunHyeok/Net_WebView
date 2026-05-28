Imports System.Runtime.InteropServices

<ClassInterface(ClassInterfaceType.AutoDual)>
<ComVisible(True)>
Public Class clsWebBridge

    'xfrmWebViewer 에서 결과 수신 시 실행할 콜백
    Public Event OnAddressSelected(data As clsAddressData)

    ''' <summary>
    ''' 주소검색 기존방식에서 사용함
    ''' 웹페이지 JS가 직접 함수(lfn_WEB_Cshap_Script2)를 호출하는 방식
    ''' 기존 lfn_WEB_Cshap_Script2 와 파라미터 동일
    ''' JS: window.ocsbridge.lfn_WEB_Cshap_Script2(zonecode, address, ...)
    ''' WebView2에서는 ObjectForScripting 이 없어서 AddHostObjectToScript 로 대체
    ''' </summary>
    Public Sub lfn_WEB_Cshap_Script2(
        oZonecode As String, oAddress As String, oAddressEnglish As String,
        oAddressType As String, ouserSelectedType As String,
        oNoSelected As String, oUserLanguageType As String,
        oRoadAddress As String, oRoadAddressEnglish As String,
        oJibunAddress As String, oJibunAddressEnglish As String,
        oAutoRoadAddress As String, oAutoRoadAddressEnglish As String,
        oAutoJbunAddress As String, oAutoJibunAddressEnglish As String,
        oBuildingCode As String, oBuildingName As String,
        oapartment As String, osido As String, oSigungu As String,
        oSigunguCode As String, oRoadnameCode As String,
        oBcode As String, oRoadname As String, oBname As String,
        oBname1 As String, oBname2 As String, oHname As String,
        oQuery As String, oPostcode As String,
        oPostcode1 As String, oPostcode2 As String, oPostcodeSeq As String)

        Dim data As New clsAddressData()
        data.선택언어 = oUserLanguageType
        data.선택주소타입 = ouserSelectedType
        data.우편번호 = oZonecode
        data.시도 = osido
        data.시군구 = oSigungu
        data.읍면동 = oBname
        If Not oBname1 = "" Then data.읍면동 = oBname1 & " " & oBname2
        data.도로명 = oRoadname
        data.건물명 = oBuildingName
        data.시군구코드 = oSigunguCode
        data.도로명코드 = oRoadnameCode
        data.건물코드 = oBuildingCode
        data.관리번호 = oBcode
        data.도로명주소 = oRoadAddress
        data.지번주소 = oJibunAddress
        data.도로명영문주소 = oRoadAddressEnglish
        data.지번영문주소 = oJibunAddressEnglish
        data.부가주소 = ""

        '부가주소 조합 
        If ouserSelectedType = "R" Then
            Dim strL_Temp As String = oBname
            If strL_Temp <> "" Then
                Dim lastChar As String = strL_Temp.Substring(strL_Temp.Length - 1, 1)
                If lastChar = "동" OrElse lastChar = "로" OrElse lastChar = "가" Then
                    data.부가주소 = oBname
                End If
            End If
            If oBuildingName <> "" Then
                If data.부가주소 <> "" Then data.부가주소 &= ", "
                data.부가주소 &= oBuildingName
            End If
            If data.부가주소 <> "" Then data.부가주소 = "(" & data.부가주소 & ")"
        End If

        RaiseEvent OnAddressSelected(data)
    End Sub

End Class

'주소 데이터 전달용
Public Class clsAddressData
    Public Property 선택언어 As String = ""
    Public Property 선택주소타입 As String = ""
    Public Property 우편번호 As String = ""
    Public Property 시도 As String = ""
    Public Property 시군구 As String = ""
    Public Property 읍면동 As String = ""
    Public Property 도로명 As String = ""
    Public Property 건물명 As String = ""
    Public Property 건물번호 As String = ""
    Public Property 시군구코드 As String = ""
    Public Property 도로명코드 As String = ""
    Public Property 건물코드 As String = ""
    Public Property 관리번호 As String = ""
    Public Property 도로명주소 As String = ""
    Public Property 지번주소 As String = ""
    Public Property 도로명영문주소 As String = ""
    Public Property 지번영문주소 As String = ""
    Public Property 부가주소 As String = ""
End Class