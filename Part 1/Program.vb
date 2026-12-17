Imports System

Module Program
    Sub Main(Args As String())
        Dim Occurrances as Dictionary(Of String, List(Of String)) = BuildDict(GetInput())
        Console.WriteLine($"The middle light is {GetMiddle(Occurrances, GetMiddleEdge(Occurrances, GetCorner(Occurrances)))}.")
    End Sub

    Function GetMiddle(Occurrances as Dictionary(Of String, List(Of String)), EdgeMiddle as String()) as string
        Dim Done as List(Of String) = MiddleLoop(Occurrances, EdgeMiddle)
        Return Done((Done.Count - 1) \ 2)
    End Function

    Function MiddleLoop(Occurrances as Dictionary(Of String, List(Of String)), EdgeMiddle as String()) as List(Of String)
        Dim Sides as String() = {EdgeMiddle(0), EdgeMiddle(2)}, Middle = EdgeMiddle(1), Done as new List(Of String)({Middle})
        Do
            Try
                Middle = NextMiddle(Occurrances, Middle, Sides, Done)
                Done.Add(Middle)
                Sides = FindCommonNeighbors(Occurrances, Middle, Sides, Done)
            Catch Ex as Exception
                Return Done
            End Try
        Loop
    End Function

    Function NextMiddle(Occurrances as Dictionary(Of String, List(Of String)), CurrentMiddle as String, Neighbors as String(), Done as List(Of String)) as string
        Dim CurrentNeighbors as List(Of String) = Occurrances(CurrentMiddle)
        For each Neighbor in CurrentNeighbors
            If Not Neighbors.Contains(neighbor) and Not Done.Contains(Neighbor)
                Return Neighbor
            End If
        Next
    End Function

    Function FindCommonNeighbors(Occurrances as Dictionary(Of String, List(Of string)), Middle as String, Neighbors as String(), Done as List(Of String)) as String()
        Dim NeighborNeighbors as List(Of String), MiddleNeighbors as List(Of String) = Occurrances(Middle), FinalNeighbors(1) as String, Match as string
        For N as integer = 0 to 1
            NeighborNeighbors = Occurrances(Neighbors(N))
            For each NeighborNeighbor as string in NeighborNeighbors
                If MiddleNeighbors.Contains(NeighborNeighbor) and Not Done.Contains(NeighborNeighbor)
                    Match = NeighborNeighbor
                End If
            Next
            FinalNeighbors(N) = Match
        Next
        Return FinalNeighbors
    End Function

    Function GetMiddleEdge(Occurrances as Dictionary(Of String, List(Of String)), Corner as KeyValuePair(Of String, List(Of String))) as String()
        Dim Done as new List(Of String)({Corner.Key}), Current as String = Corner.Key, Pasta as string = Corner.Key, Temp as string
        Do
            Temp = Current
            Current = ChooseEdge(Occurrances, Occurrances(Current), Pasta)
            Pasta = Temp
            Done.Add(Current)
        Loop Until Occurrances(Current).Count < 3
        Dim DoneCount as integer = (Done.Count - 1) \ 2
        Return {Done(DoneCount - 1), Done(DoneCount), Done(DoneCount + 1)}
    End Function

    Function ChooseEdge(Occurrances as Dictionary(Of String,List(Of String)), From as List(Of string), Prev as string) as String
        For each Possible as String in From
            If Occurrances(Possible).Count < 4 and Prev <> Possible
                Return Possible
            End If
        Next
        Return ""
    End Function


    Function GetCorner(Occurrances) as KeyValuePair(Of String, List(Of String))
        For Each Occurance as KeyValuePair(Of String, List(Of String)) In Occurrances
            If Occurance.Value.Count = 2
                Return Occurance
            End If
        Next
        Return New KeyValuePair(Of String, List(Of String))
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
