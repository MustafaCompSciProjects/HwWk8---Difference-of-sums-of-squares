Imports System

Module Program
    Sub Main(args As String())
        Console.WriteLine("Hello World!")

        Dim ListOfNums As New List(Of Integer)
        Console.WriteLine("Enter the numbr you want to find the difference of")
        Dim NumCount As Integer = Console.ReadLine

        For i As Integer = 1 To NumCount
            ListOfNums.Add(i)
        Next

        Dim SumOfSquares As Integer = SumsOfSquares(ListOfNums)

        Dim SquareOfSums As Integer = SquareOfSum(ListOfNums)

        Console.WriteLine("The difference of squares is " & SquareOfSums - SumOfSquares)


    End Sub

    Function SumsOfSquares(ListOfNums As List(Of Integer))
        Dim Total As Integer = 0

        For i As Integer = 0 To ListOfNums.Count
            Total += i ^ 2
        Next
        Return Total
    End Function

    Function SquareOfSum(ListOfNums As List(Of Integer))
        Dim Total As Integer = 0

        For i As Integer = 0 To ListOfNums.Count
            Total += i
        Next
        Return Total ^ 2
    End Function
End Module
