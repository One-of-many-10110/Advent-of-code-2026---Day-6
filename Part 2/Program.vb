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
    
    Sub TryHorizontal(Byref Grid as String(,), Occurrances as Dictionary(Of String, List(Of string)))
        
    End Sub
    
    Function GetCommonNeighbor(Occurrances as Dictionary(Of String, List(Of String)), A as String, B as string, Isnt as string) as String
        Dim AdjacentsA as List(Of String) = Occurrances(A)
        For each AdjacentB as string in Occurrances(B)
            If AdjacentsA.Contains(AdjacentB) and AdjacentB <> Isnt
                Return AdjacentB
            End If
        Next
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