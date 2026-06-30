Imports Krypton.Toolkit
Imports Plataforma.KryptonModern.App

Namespace Features.Auth
    Public NotInheritable Class LoginForm
        Inherits KryptonForm

        Private ReadOnly _userBox As New TextBox()
        Private ReadOnly _passwordBox As New TextBox()
        Private ReadOnly _messageLabel As New Label()

        Public Property Session As AppSession

        Public Sub New()
            Text = "PLATAFORMAV3 - Login"
            StartPosition = FormStartPosition.CenterScreen
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ClientSize = New Size(420, 250)
            BuildLayout()
        End Sub

        Private Sub BuildLayout()
            Dim title = New Label With {
                .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
                .Location = New Point(28, 24),
                .Size = New Size(360, 30),
                .Text = "PLATAFORMA V3",
                .TextAlign = ContentAlignment.MiddleLeft
            }

            Dim subtitle = New Label With {
                .Font = New Font("Segoe UI", 9.0F),
                .ForeColor = Color.FromArgb(92, 105, 117),
                .Location = New Point(30, 58),
                .Size = New Size(360, 22),
                .Text = "Ingreso mock para prototipo Krypton VB"
            }

            Controls.Add(title)
            Controls.Add(subtitle)
            Controls.Add(CreateLabel("Usuario", 34, 102))
            Controls.Add(CreateLabel("Clave", 34, 140))

            _userBox.Location = New Point(116, 99)
            _userBox.Size = New Size(240, 23)
            _userBox.Text = "admin"

            _passwordBox.Location = New Point(116, 137)
            _passwordBox.PasswordChar = "*"c
            _passwordBox.Size = New Size(240, 23)
            _passwordBox.Text = "admin"

            _messageLabel.ForeColor = Color.Crimson
            _messageLabel.Location = New Point(116, 166)
            _messageLabel.Size = New Size(240, 20)

            Dim enterButton = New KryptonButton With {
                .Location = New Point(238, 194),
                .Size = New Size(118, 32)
            }
            enterButton.Values.Text = "Ingresar"
            AddHandler enterButton.Click, Sub(sender, args) ValidateLogin()

            AcceptButton = enterButton
            Controls.Add(_userBox)
            Controls.Add(_passwordBox)
            Controls.Add(_messageLabel)
            Controls.Add(enterButton)
        End Sub

        Private Shared Function CreateLabel(text As String, x As Integer, y As Integer) As Label
            Return New Label With {
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
                .Location = New Point(x, y),
                .Size = New Size(76, 22),
                .Text = text,
                .TextAlign = ContentAlignment.MiddleLeft
            }
        End Function

        Private Sub ValidateLogin()
            Dim authenticatedSession As AppSession = Nothing

            If MockAuthService.TryLogin(_userBox.Text, _passwordBox.Text, authenticatedSession) Then
                Session = authenticatedSession
                DialogResult = DialogResult.OK
                Close()
                Return
            End If

            _messageLabel.Text = "Credenciales mock invalidas."
            _passwordBox.SelectAll()
            _passwordBox.Focus()
        End Sub
    End Class
End Namespace
