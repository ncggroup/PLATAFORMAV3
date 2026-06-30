Imports Krypton.Toolkit
Imports Plataforma.KryptonModern.App
Imports Plataforma.KryptonModern.[Shared].UI

Namespace Shell
    Public NotInheritable Class MainShellForm
        Inherits KryptonForm

        Private ReadOnly _session As AppSession
        Private ReadOnly _modules As IReadOnlyList(Of ModuleDefinition)
        Private ReadOnly _rootLayout As New TableLayoutPanel()
        Private ReadOnly _appBarPanel As New Panel()
        Private ReadOnly _ribbonPanel As New Panel()
        Private ReadOnly _menuTabsPanel As New FlowLayoutPanel()
        Private ReadOnly _navigationPanel As New FlowLayoutPanel()
        Private ReadOnly _workspaceTabs As New TabControl()
        Private ReadOnly _statusBar As New AppStatusBar()
        Private ReadOnly _hospitalLabel As New Label()
        Private ReadOnly _userLabel As New Label()
        Private _workspace As WorkspaceService
        Private _activeRibbonTab As String = "Auditoria Prestacional"

        Public Sub New(session As AppSession)
            _session = session
            _modules = ModuleRegistry.CreateModules()
            InitializeShell()
            ConfigureInitialState()
        End Sub

        Private Sub InitializeShell()
            Text = "PLATAFORMAV3 Modern VB"
            WindowState = FormWindowState.Maximized
            MinimumSize = New Size(1180, 720)
            BackColor = AppColors.Surface

            _rootLayout.ColumnCount = 1
            _rootLayout.RowCount = 4
            _rootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            _rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 27.0F))
            _rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 76.0F))
            _rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            _rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
            _rootLayout.Dock = DockStyle.Fill

            BuildAppBar()
            BuildRibbonContainer()

            _workspaceTabs.Dock = DockStyle.Fill
            _workspaceTabs.Font = New Font("Segoe UI", 9.0F)
            _workspaceTabs.Padding = New Point(14, 5)
            _statusBar.Dock = DockStyle.Fill

            _rootLayout.Controls.Add(_appBarPanel, 0, 0)
            _rootLayout.Controls.Add(_ribbonPanel, 0, 1)
            _rootLayout.Controls.Add(_workspaceTabs, 0, 2)
            _rootLayout.Controls.Add(_statusBar, 0, 3)
            Controls.Add(_rootLayout)
        End Sub

        Private Sub BuildAppBar()
            _appBarPanel.BackColor = Color.White
            _appBarPanel.BorderStyle = BorderStyle.FixedSingle
            _appBarPanel.Dock = DockStyle.Fill

            _menuTabsPanel.Dock = DockStyle.Left
            _menuTabsPanel.FlowDirection = FlowDirection.LeftToRight
            _menuTabsPanel.Width = 560
            _menuTabsPanel.WrapContents = False

            _hospitalLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            _hospitalLabel.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
            _hospitalLabel.ForeColor = AppColors.PrimaryText
            _hospitalLabel.Location = New Point(654, 4)
            _hospitalLabel.Size = New Size(250, 18)
            _hospitalLabel.TextAlign = ContentAlignment.MiddleRight

            _userLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            _userLabel.Font = New Font("Segoe UI", 8.0F)
            _userLabel.ForeColor = AppColors.SecondaryText
            _userLabel.Location = New Point(910, 4)
            _userLabel.Size = New Size(250, 18)
            _userLabel.TextAlign = ContentAlignment.MiddleRight

            _appBarPanel.Controls.Add(_menuTabsPanel)
            _appBarPanel.Controls.Add(_hospitalLabel)
            _appBarPanel.Controls.Add(_userLabel)
        End Sub

        Private Sub BuildRibbonContainer()
            _ribbonPanel.BackColor = Color.White
            _ribbonPanel.BorderStyle = BorderStyle.FixedSingle
            _ribbonPanel.Dock = DockStyle.Fill

            _navigationPanel.BackColor = Color.White
            _navigationPanel.Dock = DockStyle.Top
            _navigationPanel.Height = 74
            _navigationPanel.Padding = New Padding(10, 3, 8, 2)
            _navigationPanel.WrapContents = False

            _ribbonPanel.Controls.Add(_navigationPanel)
        End Sub

        Private Sub ConfigureInitialState()
            _hospitalLabel.Text = _session.HospitalName
            _userLabel.Text = $"{_session.UserName} - {_session.UserRole}"
            _statusBar.SetStatus(_session.Workstation, _session.Version, _session.EnvironmentName)

            _workspace = New WorkspaceService(_workspaceTabs)
            BuildRibbonTabs()
            BuildNavigation()
            OpenInitialModule()
        End Sub

        Private Sub BuildRibbonTabs()
            _menuTabsPanel.Controls.Clear()
            _menuTabsPanel.Controls.Add(CreateMenuTab("File", True, Nothing))
            _menuTabsPanel.Controls.Add(CreateMenuTab("Auditoria Prestacional", _activeRibbonTab = "Auditoria Prestacional", "Auditoria Prestacional"))
            _menuTabsPanel.Controls.Add(CreateMenuTab("Envio", _activeRibbonTab = "Envio", "Envio"))
            _menuTabsPanel.Controls.Add(CreateMenuTab("Mantenimiento y Seguridad", _activeRibbonTab = "Mantenimiento y Seguridad", "Mantenimiento y Seguridad"))
        End Sub

        Private Function CreateMenuTab(text As String, selected As Boolean, tabKey As String) As Label
            Dim isFile = text = "File"
            Dim label = New Label With {
                .AutoSize = False,
                .BackColor = If(isFile, Color.FromArgb(0, 122, 204), Color.White),
                .BorderStyle = If(selected AndAlso Not isFile, BorderStyle.FixedSingle, BorderStyle.None),
                .Font = New Font("Segoe UI", 8.25F),
                .ForeColor = If(isFile, Color.White, If(selected, AppColors.PrimaryText, AppColors.SecondaryText)),
                .Height = 25,
                .Margin = New Padding(0),
                .Padding = New Padding(8, 0, 8, 0),
                .Text = text,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Width = If(isFile, 66, TextRenderer.MeasureText(text, New Font("Segoe UI", 8.25F)).Width + 26)
            }

            If tabKey IsNot Nothing Then
                label.Cursor = Cursors.Hand
                AddHandler label.Click,
                    Sub(sender, args)
                        _activeRibbonTab = tabKey
                        BuildRibbonTabs()
                        BuildNavigation()
                    End Sub
            End If

            Return label
        End Function

        Private Sub BuildNavigation()
            _navigationPanel.Controls.Clear()

            Select Case _activeRibbonTab
                Case "Envio"
                    BuildEnvioRibbon()
                Case "Mantenimiento y Seguridad"
                    BuildMantenimientoRibbon()
                Case Else
                    BuildAuditoriaRibbon()
            End Select
        End Sub

        Private Sub BuildAuditoriaRibbon()
            AddRibbonCommand("atenciones-sis", Nothing)
            AddRibbonCommand("fua", Nothing)
            AddDisabledRibbonCommand("quimioterapia", "Quimioterapia")
            AddRibbonSeparator()
            AddDisabledRibbonCommand("cuenta", "Cuenta")
            AddDisabledRibbonCommand("firma", "Firma" & Environment.NewLine & "Atenciones")
            AddRibbonCommand("envio-paquetes", "Reportes" & Environment.NewLine & "Envios")
            AddRibbonCommand("criterios-medicos", "Lista de" & Environment.NewLine & "Atenciones")
            AddDisabledRibbonCommand("atenciones-soat", "Atenciones" & Environment.NewLine & "SOAT")
        End Sub

        Private Sub BuildEnvioRibbon()
            AddRibbonCommand("envio-paquetes", "Envio" & Environment.NewLine & "Transferencias")
            AddDisabledRibbonCommand("periodo", "Periodo")
            AddDisabledRibbonCommand("mundo-ipress", "Mundo" & Environment.NewLine & "IPRESS")
            AddDisabledRibbonCommand("data-preliminar", "Data" & Environment.NewLine & "Preliminar")
            AddDisabledRibbonCommand("data-valorizada", "Data" & Environment.NewLine & "Valorizada")
            AddDisabledRibbonCommand("precio-farmacia", "Precio" & Environment.NewLine & "Farmacia")
        End Sub

        Private Sub BuildMantenimientoRibbon()
            AddRibbonCommand("usuarios", Nothing)
            AddDisabledRibbonCommand("estaciones", "Estaciones" & Environment.NewLine & "Trabajo")
            AddDisabledRibbonCommand("reporte", "Reporte")
            AddDisabledRibbonCommand("catalogos", "Catalogos")
            AddRibbonSeparator()
            AddRibbonCommand("criterios-medicos", "Criterios" & Environment.NewLine & "Medicos")
        End Sub

        Private Sub AddRibbonCommand(moduleKey As String, titleOverride As String)
            Dim [module] = _modules.FirstOrDefault(Function(item) item.Key = moduleKey AndAlso IsAllowedForCurrentProfile(item))

            If [module] IsNot Nothing Then
                _navigationPanel.Controls.Add(CreateRibbonCommand([module].Key, If(titleOverride, GetRibbonTitle([module])), Sub() _workspace.Open([module]), True))
            End If
        End Sub

        Private Sub AddDisabledRibbonCommand(key As String, title As String)
            _navigationPanel.Controls.Add(CreateRibbonCommand(key, title, Nothing, False))
        End Sub

        Private Sub AddRibbonSeparator()
            _navigationPanel.Controls.Add(New Panel With {
                .BackColor = Color.FromArgb(224, 229, 235),
                .Margin = New Padding(7, 4, 7, 6),
                .Size = New Size(1, 64)
            })
        End Sub

        Private Shared Function CreateRibbonCommand(key As String, title As String, action As Action, enabled As Boolean) As Control
            Dim button = New Panel With {
                .BackColor = Color.White,
                .Cursor = If(enabled, Cursors.Hand, Cursors.Default),
                .Margin = New Padding(1, 0, 3, 0),
                .Size = New Size(88, 70),
                .Tag = key
            }

            Dim icon = New PictureBox With {
                .BackColor = Color.Transparent,
                .Image = CreateRibbonIcon(key, enabled),
                .Location = New Point(24, 2),
                .Size = New Size(40, 39),
                .SizeMode = PictureBoxSizeMode.CenterImage
            }

            Dim label = New Label With {
                .AutoEllipsis = False,
                .BackColor = Color.Transparent,
                .Font = New Font("Segoe UI", 7.6F),
                .ForeColor = If(enabled, AppColors.PrimaryText, Color.FromArgb(160, 166, 173)),
                .Location = New Point(1, 39),
                .Size = New Size(86, 31),
                .Text = title,
                .TextAlign = ContentAlignment.TopCenter
            }

            button.Controls.Add(icon)
            button.Controls.Add(label)

            If enabled AndAlso action IsNot Nothing Then
                AddHandler button.Click, Sub(sender, args) action()
                AddHandler icon.Click, Sub(sender, args) action()
                AddHandler label.Click, Sub(sender, args) action()
                AddHandler button.MouseEnter, Sub(sender, args) button.BackColor = Color.FromArgb(229, 241, 251)
                AddHandler button.MouseLeave, Sub(sender, args) button.BackColor = Color.White
            End If

            Return button
        End Function

        Private Shared Function GetRibbonTitle([module] As ModuleDefinition) As String
            Select Case [module].Key
                Case "atenciones-sis"
                    Return "Atenciones" & Environment.NewLine & "SIS"
                Case "envio-paquetes"
                    Return "Reportes" & Environment.NewLine & "Envios"
                Case "criterios-medicos"
                    Return "Lista de" & Environment.NewLine & "Atenciones"
                Case Else
                    Return [module].Title
            End Select
        End Function

        Private Shared Function CreateRibbonIcon(key As String, enabled As Boolean) As Bitmap
            Dim bitmap = New Bitmap(38, 38)
            Using g = Graphics.FromImage(bitmap)
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                g.Clear(Color.Transparent)

                Select Case key
                    Case "atenciones-sis"
                        DrawCircleIcon(g, Color.FromArgb(95, 190, 229))
                    Case "fua", "criterios-medicos"
                        DrawDocumentIcon(g)
                    Case "envio-paquetes"
                        DrawChartIcon(g)
                    Case "usuarios"
                        DrawCircleIcon(g, Color.FromArgb(76, 144, 196))
                    Case "cuenta"
                        DrawCircleIcon(g, Color.FromArgb(115, 180, 103))
                    Case Else
                        DrawCircleIcon(g, Color.FromArgb(190, 197, 205))
                End Select

                If Not enabled Then
                    Using overlay = New SolidBrush(Color.FromArgb(135, Color.White))
                        g.FillRectangle(overlay, 0, 0, 38, 38)
                    End Using
                End If
            End Using

            Return bitmap
        End Function

        Private Shared Sub DrawCircleIcon(g As Graphics, color As Color)
            Using fill = New SolidBrush(color)
                g.FillEllipse(fill, 6, 5, 26, 26)
            End Using
        End Sub

        Private Shared Sub DrawDocumentIcon(g As Graphics)
            Using paper = New SolidBrush(Color.White), border = New Pen(Color.FromArgb(82, 132, 176), 2), blue = New SolidBrush(Color.FromArgb(95, 190, 229))
                g.FillRectangle(paper, 9, 5, 20, 27)
                g.DrawRectangle(border, 9, 5, 20, 27)
                g.FillRectangle(blue, 13, 12, 12, 3)
                g.FillRectangle(blue, 13, 18, 12, 3)
                g.FillRectangle(blue, 13, 24, 8, 3)
            End Using
        End Sub

        Private Shared Sub DrawChartIcon(g As Graphics)
            Using blue = New SolidBrush(Color.FromArgb(51, 167, 210)), darkBlue = New SolidBrush(Color.FromArgb(35, 116, 184))
                g.FillRectangle(blue, 7, 23, 5, 9)
                g.FillRectangle(blue, 16, 17, 5, 15)
                g.FillRectangle(blue, 25, 10, 5, 22)
                g.FillPolygon(darkBlue, {New Point(7, 14), New Point(16, 14), New Point(16, 7), New Point(30, 7), New Point(30, 14), New Point(21, 14), New Point(21, 22), New Point(7, 22)})
            End Using
        End Sub

        Private Sub OpenInitialModule()
            Dim initialModule = _modules.First(Function([module]) [module].Key = "atenciones-sis")
            _workspace.Open(initialModule)
        End Sub

        Private Function IsAllowedForCurrentProfile([module] As ModuleDefinition) As Boolean
            Return [module].AllowedProfiles.Contains(_session.UserRole)
        End Function
    End Class
End Namespace
