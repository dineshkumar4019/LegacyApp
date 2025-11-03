Imports System
Imports LegacyMathLib

Module Program
    Sub Main()
        Console.WriteLine("=== LegacyApp using LegacyMathLib ===")
        Dim a As Integer = 15
        Dim b As Integer = 5
        Console.WriteLine(String.Format("Add({0}, {1}) = {2}", a, b, MathOperations.Add(a, b)))
        Console.WriteLine(String.Format("Multiply({0}, {1}) = {2}", a, b, MathOperations.Multiply(a, b)))
        Console.WriteLine()
        Console.WriteLine("Press ENTER to exit...")
        Console.ReadLine()
    End Sub
End Module
