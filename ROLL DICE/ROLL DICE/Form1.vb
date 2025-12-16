Public Class Form1
    Dim rand As New Random()
    Dim dice1 As Integer
    Dim dice2 As Integer
    Dim player1Score As Integer
    Dim player2Score As Integer
    Dim turn As Integer = 1
    Dim rolled1 As Boolean = False
    Dim rolled2 As Boolean = False
    Dim registered As Boolean = False

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label3.Text = "Please register to start the game."
        Label4.Text = ""
        Label5.Text = ""
        Timer1.Enabled = False
    End Sub


    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Then
            MessageBox.Show("Both player names are required!", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            registered = False
            Exit Sub
        End If

        registered = True
        Label3.Text = "Registration successful! Turn: " & TextBox1.Text
        MessageBox.Show("Players registered successfully!" & vbCrLf &
                        "Player 1: " & TextBox1.Text & vbCrLf &
                        "Player 2: " & TextBox2.Text,
                        "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not registered Then
            MessageBox.Show("You must register first!", "Not Registered", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If turn = 1 AndAlso Not rolled1 Then
            Timer1.Start()
            Label3.Text = TextBox1.Text & " is rolling..."
        ElseIf turn = 2 AndAlso Not rolled2 Then
            Timer1.Start()
            Label3.Text = TextBox2.Text & " is rolling..."
        Else
            MessageBox.Show("Invalid roll! Either already rolled or game finished.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Timer1.Enabled = False Then
            MessageBox.Show("No rolling in progress!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Timer1.Stop()

        If turn = 1 AndAlso Not rolled1 Then
            player1Score = dice1 + dice2
            Label6.Text = TextBox1.Text & " Score: " & player1Score
            rolled1 = True
            turn = 2
            Label3.Text = "Turn: " & TextBox2.Text & " please roll."
        ElseIf turn = 2 AndAlso Not rolled2 Then
            player2Score = dice1 + dice2
            Label7.Text = TextBox2.Text & " Score: " & player2Score
            rolled2 = True
            CheckWinner()
        End If
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to exit the game?",
                                 "Exit Confirmation",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        dice1 = rand.Next(1, 7)
        dice2 = rand.Next(1, 7)

        Label4.Text = dice1.ToString()
        Label5.Text = dice2.ToString()

        PictureBox1.Image = Image.FromFile("C:\Users\acer\OneDrive - kh8CV\Pictures\DICES\Dice" & dice1 & ".png")
        PictureBox2.Image = Image.FromFile("C:\Users\acer\OneDrive - kh8CV\Pictures\DICES\Dice" & dice2 & ".png")
    End Sub


    Private Sub CheckWinner()
        Dim winner As String = ""
        If player1Score > player2Score Then
            winner = TextBox1.Text & " Wins!"
        ElseIf player2Score > player1Score Then
            winner = TextBox2.Text & " Wins!"
        Else
            winner = "It's a Tie!"
        End If

        MessageBox.Show("Game Over!" & vbCrLf & winner, "Result", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Label3.Text = winner
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub
End Class
