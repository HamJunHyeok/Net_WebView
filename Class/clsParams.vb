Public Class clsParams

    Public Property Program As enProgram
    Public Property Url As String
    Public Property Title As String = "WebViewer" '창 제목
    Public Property ReturnFile As String = "C:\Sense\Resource\WebView\" '결과값 저장할 JSON파일 경로임
    Public Property Mode As enMode '어떤걸 실행시킬건지.. 주소검색, 예방접종 등등
    Public Property Width As Integer = 1024
    Public Property Height As Integer = 768
    Public Property maximize As Boolean = False '최대화여부


    '예방접종 전용 파라미터 
    'vb6의 sUData (피접종자 정보, "|" 구분 문자열) >    ex) --userdata="홍길동|19900101|M|..."
    Public Property UserData As String = String.Empty
    'vb6의 sVData (백신 정보, "|" 구분 문자열) >    ex) --vaccinedata="백신명|로트번호|..."
    Public Property VaccineData As String = String.Empty


End Class
