Namespace [Shared].UI
    Public NotInheritable Class AppStatusBar
        Inherits StatusStrip

        Private ReadOnly _station As New ToolStripStatusLabel()
        Private ReadOnly _spring As New ToolStripStatusLabel()
        Private ReadOnly _version As New ToolStripStatusLabel()
        Private ReadOnly _environment As New ToolStripStatusLabel()

        Public Sub New()
            SizingGrip = False
            BackColor = Color.FromArgb(248, 250, 252)
            _spring.Spring = True
            Items.Add(_station)
            Items.Add(_spring)
            Items.Add(_version)
            Items.Add(_environment)
        End Sub

        Public Sub SetStatus(station As String, version As String, environmentName As String)
            _station.Text = $"Estacion: {station}"
            _version.Text = $"Version: {version}"
            _environment.Text = $"Ambiente: {environmentName}"
        End Sub
    End Class
End Namespace
