
Public Module mdlConst

    Public Enum enProgram
        ocsProgram0센스 = 0
        ocsProgram1메디챠트 = 1
        ocsProgram2이플러스 = 2
        ocsProgram3이챠트 = 3
        ocsProgram4한의맥프로 = 4
        ocsProgram5기타 = 5
        ocsProgram6센스플러스 = 6
    End Enum

    Public Enum enMode
        주소검색v2 = 0 'https://post2.neochart.co.kr/
        주소검색 = 1 'http://post2.neochart.co.kr/v2/index.html
        예방접종 = 2
    End Enum

    Public Enum ocsEnumLogKind
        LogProcess = 0
        LogError = 1
        LogQuery = 2
    End Enum



    '커멘드라인 enum 변환용
    Public Function ParseMode(value As String) As enMode
        Select Case value.ToLower().Trim()
            Case "address", "주소검색", "0"
                Return enMode.주소검색
            Case "address2", "주소검색2", "1"
                Return enMode.주소검색v2
            Case "vaccine", "예방접종", "2"
                Return enMode.예방접종
            Case Else
                Return enMode.주소검색   '기본값을 줘야되나..
        End Select
    End Function

    Public Function ParseProgram(value As String) As enProgram
        Select Case value.ToLower().Trim()
            Case "센스", "sense", "0"
                Return enProgram.ocsProgram0센스
            Case "메디", "medi", "medichart", "1"
                Return enProgram.ocsProgram1메디챠트
            Case "이플러스", "eplus", "2"
                Return enProgram.ocsProgram2이플러스
            Case "이챠트", "echart", "3"
                Return enProgram.ocsProgram3이챠트
            Case "한의맥", "hanimac", "4"
                Return enProgram.ocsProgram4한의맥프로
            Case "센스플러스", "senseplus", "6"
                Return enProgram.ocsProgram6센스플러스
            Case Else
                Return enProgram.ocsProgram5기타
        End Select
    End Function


    ''' enMod0 > 커맨드라인 문자열 변환 디버그용
    Public Function ModeToString(mode As enMode) As String
        Select Case mode
            Case enMode.주소검색 : Return "주소검색"
            Case enMode.주소검색v2 : Return "주소검색v2"
            Case enMode.예방접종 : Return "예방접종"
            Case Else
                Return "Mode 미지정"
        End Select
    End Function

End Module
