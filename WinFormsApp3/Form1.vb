Imports System.Numerics

Public Class Form1
    Dim numbers(2) As Integer
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        If TextBox1.Text <> "" Then
            numbers(0) = Val(TextBox1.Text)
        Else
            numbers(0) = 0
        End If
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
        If TextBox2.Text <> "" Then
            numbers(1) = Val(TextBox2.Text)
        Else
            numbers(1) = 0
        End If
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged
        If TextBox3.Text <> "" Then
            numbers(2) = Val(TextBox3.Text)
        Else
            numbers(2) = 0
        End If
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Total = 0
        For i = 0 To 2
            Total = Total + numbers(i)
        Next
        Dim Average = Total / 3
        Label1.Text = Average

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        Label1.Text = ""
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Close()
    End Sub
End Class
