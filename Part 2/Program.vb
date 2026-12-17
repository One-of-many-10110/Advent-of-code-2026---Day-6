Imports System

Module Program
    Sub Main(Args As String())
        Dim Occurrances as Dictionary(Of String, List(Of String)) = BuildDict(GetInput()), Grid as String(,) = MakeGrid(Occurrances)
    End Sub
    
    Function MakeGrid(Occurrances as Dictionary(Of String, List(Of String))) as String(,)
        Dim Edges as Integer
        For each Occurrance in Occurrances
            If Occurrance.Value.Count = 3
                Edges += 1
            End If
        Next
        Edges \= 4
        Edges += 2
        Dim Grid(Edges, Edges) as String
        Grid(30, 47) = "1" ' Grid(Y,X)
        Grid(59, 29) = "2"
        Grid(35, 56) = "3"
        Return Grid
    End Function
    
    Function BuildDict(Inp as String()) as Dictionary(Of String, List(Of String))
        Dim SplitLine as String(), Connections as String(), Occurrances as new Dictionary(Of String, List(Of String))
        For each Line as string in Inp
            Try
                SplitLine = Line.Split("-")
                Connections = SplitLine(1).Split(",")
                If Not Occurrances.Keys.Contains(SplitLine(0))
                    Occurrances.Add(SplitLine(0), New List(Of String))
                End If
                For each Connection in Connections
                    Occurrances(SplitLine(0)).Add(Connection)
                    If Not Occurrances.Keys.Contains(Connection)
                        Occurrances.Add(Connection, New List(Of String))
                    End If
                    If Not Occurrances(Connection).Contains(SplitLine(0))
                        Occurrances(Connection).Add(SplitLine(0))
                    End If
                Next
            Catch Ex as Exception
            End Try
        Next
        Return Occurrances
    End Function

    Function GetInput() as String()
        Return Io.File.ReadAllText(AppDomain.CurrentDomain.BaseDirectory + "../../../" + "Input.txt").Split(Environment.NewLine)
    End Function
End Module