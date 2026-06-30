Imports Krypton.Toolkit
Imports Plataforma.KryptonModern.[Shared].UI

Namespace Features.Atenciones
    Public NotInheritable Class AtencionesSisView
        Inherits UserControl

        Private ReadOnly _openFua As Action(Of AtencionRecord)
        Private ReadOnly _items As IReadOnlyList(Of AtencionRecord)
        Private ReadOnly _grid As New DataGridView()
        Private ReadOnly _searchBox As New TextBox()
        Private ReadOnly _statusFilter As New ComboBox()
        Private ReadOnly _serviceFilter As New ComboBox()
        Private ReadOnly _detailTitle As New Label()
        Private ReadOnly _detailBody As New Label()
        Private ReadOnly _totalLabel As New Label()

        Public Sub New(openFua As Action(Of AtencionRecord))
            _openFua = openFua
            _items = CreateMockData()
            BackColor = Color.FromArgb(247, 250, 253)
            BuildLayout()
            ApplyFilters()
        End Sub

        Private Sub BuildLayout()
            Dim root = New TableLayoutPanel With {
                .ColumnCount = 1,
                .Dock = DockStyle.Fill,
                .RowCount = 4
            }
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 28))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 146))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 46))

            root.Controls.Add(BuildTitleBar(), 0, 0)
            root.Controls.Add(BuildTopArea(), 0, 1)
            root.Controls.Add(BuildGridArea(), 0, 2)
            root.Controls.Add(BuildBottomArea(), 0, 3)
            Controls.Add(root)
        End Sub

        Private Shared Function BuildTitleBar() As Control
            Dim panel = New Panel With {
                .BackColor = Color.FromArgb(0, 101, 171),
                .Dock = DockStyle.Fill,
                .Padding = New Padding(12, 0, 12, 0)
            }
            panel.Controls.Add(New Label With {
                .Dock = DockStyle.Fill,
                .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold),
                .ForeColor = Color.White,
                .Text = "Atenciones SIS",
                .TextAlign = ContentAlignment.MiddleLeft
            })
            Return panel
        End Function

        Private Function BuildTopArea() As Control
            Dim panel = New TableLayoutPanel With {
                .BackColor = Color.FromArgb(248, 251, 254),
                .ColumnCount = 3,
                .Dock = DockStyle.Fill,
                .Padding = New Padding(0, 0, 10, 8)
            }
            panel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 108))
            panel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 720))
            panel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            panel.Controls.Add(BuildCategoryRail(), 0, 0)
            panel.Controls.Add(BuildFiltersPanel(), 1, 0)
            panel.Controls.Add(BuildRightActionsPanel(), 2, 0)
            Return panel
        End Function

        Private Shared Function BuildCategoryRail() As Control
            Dim rail = New TableLayoutPanel With {
                .BackColor = Color.White,
                .ColumnCount = 1,
                .Dock = DockStyle.Fill,
                .RowCount = 5
            }
            rail.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
            For i = 1 To 4
                rail.RowStyles.Add(New RowStyle(SizeType.Percent, 25))
            Next
            rail.Controls.Add(New Label With {
                .BackColor = Color.FromArgb(0, 101, 171),
                .Dock = DockStyle.Fill,
                .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
                .ForeColor = Color.White,
                .Text = "CATEGORIAS",
                .TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0)
            rail.Controls.Add(CreateCategoryButton("Fuas por Enviar", True), 0, 1)
            rail.Controls.Add(CreateCategoryButton("Mis FUAS", False), 0, 2)
            rail.Controls.Add(CreateCategoryButton("Observadas" & Environment.NewLine & "SOASIS", False), 0, 3)
            rail.Controls.Add(CreateCategoryButton("Mundo" & Environment.NewLine & "Ipress", False), 0, 4)
            Return rail
        End Function

        Private Shared Function CreateCategoryButton(text As String, selected As Boolean) As Label
            Return New Label With {
                .BackColor = If(selected, Color.FromArgb(112, 194, 241), Color.White),
                .BorderStyle = BorderStyle.FixedSingle,
                .Dock = DockStyle.Fill,
                .Font = New Font("Segoe UI", 8.0F),
                .ForeColor = AppColors.PrimaryText,
                .Text = text,
                .TextAlign = ContentAlignment.MiddleCenter
            }
        End Function

        Private Function BuildFiltersPanel() As Control
            Dim outer = New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(8, 12, 0, 0)}
            Dim box = New Panel With {.BackColor = Color.White, .BorderStyle = BorderStyle.FixedSingle, .Dock = DockStyle.Top, .Height = 124, .Width = 692}
            box.Controls.Add(New Label With {.BackColor = Color.FromArgb(82, 121, 197), .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold), .ForeColor = Color.White, .Location = New Point(0, 0), .Size = New Size(690, 20), .Text = "FILTROS Y BUSQUEDA", .TextAlign = ContentAlignment.MiddleLeft})
            box.Controls.Add(CreateCheck("Cuenta", 20, 28, False))
            box.Controls.Add(CreateFixedFilter("0", 104, 26, 62))
            box.Controls.Add(CreateSmallLabel("Nuevo", 512, 26, 58, ContentAlignment.MiddleLeft))
            box.Controls.Add(CreateCheck("Fecha At", 20, 52, True))
            box.Controls.Add(CreateFixedFilter("29/06/2026", 104, 50, 88))
            box.Controls.Add(CreateSmallLabel("Hasta:", 202, 52, 42, ContentAlignment.MiddleRight))
            box.Controls.Add(CreateFixedFilter("29/06/2026", 250, 50, 88))

            _searchBox.Font = New Font("Segoe UI", 8.5F)
            _searchBox.Location = New Point(252, 76)
            _searchBox.PlaceholderText = "HC/DNI/Nombre/Servicio/Prestacion"
            _searchBox.Size = New Size(238, 23)
            AddHandler _searchBox.TextChanged, Sub(sender, args) ApplyFilters()
            box.Controls.Add(CreateRadio("HC/DNI/Nombre/Servicio/Prestacion", 20, 77, 226))
            box.Controls.Add(_searchBox)

            _statusFilter.DropDownStyle = ComboBoxStyle.DropDownList
            _statusFilter.Font = New Font("Segoe UI", 8.0F)
            _statusFilter.Location = New Point(104, 98)
            _statusFilter.Size = New Size(116, 23)
            _statusFilter.DataSource = New String() {"Todos", "Pendiente", "Observado", "Validado", "Enviado"}
            AddHandler _statusFilter.SelectionChangeCommitted, Sub(sender, args) ApplyFilters()
            box.Controls.Add(CreateRadio("Estado", 20, 99, 78))
            box.Controls.Add(_statusFilter)

            _serviceFilter.DropDownStyle = ComboBoxStyle.DropDownList
            _serviceFilter.Font = New Font("Segoe UI", 8.0F)
            _serviceFilter.Location = New Point(330, 98)
            _serviceFilter.Size = New Size(180, 23)
            _serviceFilter.DataSource = New String() {"Todos", "Emergencia", "Consulta Externa", "Hospitalizacion", "Farmacia"}
            AddHandler _serviceFilter.SelectionChangeCommitted, Sub(sender, args) ApplyFilters()
            box.Controls.Add(CreateRadio("Servicio", 252, 99, 78))
            box.Controls.Add(_serviceFilter)

            Dim searchButton = New KryptonButton With {.Location = New Point(560, 26), .Size = New Size(108, 72)}
            searchButton.Values.Text = "Buscar"
            AddHandler searchButton.Click, Sub(sender, args) ApplyFilters()
            box.Controls.Add(searchButton)
            outer.Controls.Add(box)
            Return outer
        End Function

        Private Shared Function CreateCheck(text As String, x As Integer, y As Integer, isChecked As Boolean) As CheckBox
            Return New CheckBox With {.Font = New Font("Segoe UI", 8.0F), .Checked = isChecked, .Location = New Point(x, y), .Size = New Size(78, 20), .Text = text}
        End Function

        Private Shared Function CreateRadio(text As String, x As Integer, y As Integer, width As Integer) As RadioButton
            Return New RadioButton With {.Font = New Font("Segoe UI", 8.0F), .Location = New Point(x, y), .Size = New Size(width, 20), .Text = text}
        End Function

        Private Shared Function CreateFixedFilter(value As String, x As Integer, y As Integer, width As Integer) As TextBox
            Return New TextBox With {.Font = New Font("Segoe UI", 8.0F), .Location = New Point(x, y), .ReadOnly = True, .Size = New Size(width, 23), .Text = value}
        End Function

        Private Shared Function CreateSmallLabel(text As String, x As Integer, y As Integer, width As Integer, alignment As ContentAlignment) As Label
            Return New Label With {.Font = New Font("Segoe UI", 8.0F), .Location = New Point(x, y), .Size = New Size(width, 20), .Text = text, .TextAlign = alignment}
        End Function

        Private Shared Function BuildRightActionsPanel() As Control
            Dim panel = New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(0, 82, 0, 0), .WrapContents = False}
            panel.Controls.Add(CreateLargeAction("Iniciar" & Environment.NewLine & "Auditoria", Color.FromArgb(255, 213, 0)))
            panel.Controls.Add(CreateLargeAction("Exportar", Color.FromArgb(51, 190, 117)))
            Return panel
        End Function

        Private Shared Function CreateLargeAction(text As String, color As Color) As Label
            Return New Label With {.BackColor = Color.White, .BorderStyle = BorderStyle.FixedSingle, .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold), .ForeColor = color, .Margin = New Padding(8, 0, 0, 0), .Size = New Size(132, 42), .Text = text, .TextAlign = ContentAlignment.MiddleCenter}
        End Function

        Private Function BuildGridArea() As Control
            Dim panel = New Panel With {.BackColor = Color.FromArgb(238, 247, 253), .Dock = DockStyle.Fill, .Padding = New Padding(8, 8, 8, 0)}
            ConfigureGrid()
            panel.Controls.Add(_grid)
            Return panel
        End Function

        Private Sub ConfigureGrid()
            _grid.AllowUserToAddRows = False
            _grid.AllowUserToDeleteRows = False
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            _grid.BackgroundColor = Color.White
            _grid.BorderStyle = BorderStyle.FixedSingle
            _grid.ColumnHeadersHeight = 24
            _grid.Dock = DockStyle.Fill
            _grid.EnableHeadersVisualStyles = False
            _grid.Font = New Font("Segoe UI", 8.0F)
            _grid.MultiSelect = False
            _grid.ReadOnly = True
            _grid.RowHeadersVisible = True
            _grid.RowTemplate.Height = 22
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 244, 244)
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = AppColors.PrimaryText
            _grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)

            AddColumn("Ver", "...", 30)
            AddColumn("Cuenta", "N Cuenta", 78)
            AddColumn("Fua", "FUA", 96)
            AddColumn("Estado", "ESTADO", 86)
            AddColumn("Fecha", "Fecha_Aten.", 86)
            AddColumn("Prestacion", "Prestacion", 82)
            AddColumn("Total", "TotalPagar", 88)
            AddColumn("TipoAtencion", "TipoAtencion", 112)
            AddColumn("Contrato", "Contrato", 116)
            AddColumn("Paciente", "Paciente", 210)
            AddColumn("Historia", "N Historia", 96)
            AddColumn("Documento", "Documento", 96)
            AddColumn("Servicio", "Servicio", 170)
            AddColumn("HoraEgreso", "HoraEgreso", 86)
            AddColumn("Observaciones", "Observaciones", 220)

            AddHandler _grid.SelectionChanged, Sub(sender, args) UpdateDetail()
            AddHandler _grid.CellDoubleClick, Sub(sender, args) OpenSelectedFua()
        End Sub

        Private Sub AddColumn(name As String, header As String, width As Integer)
            _grid.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = header, .Name = name, .Width = width})
        End Sub

        Private Function BuildBottomArea() As Control
            Dim panel = New TableLayoutPanel With {.BackColor = Color.White, .ColumnCount = 2, .Dock = DockStyle.Fill, .Padding = New Padding(14, 6, 14, 8)}
            panel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            panel.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 380))

            Dim detail = New Panel With {.Dock = DockStyle.Fill}
            _detailTitle.Dock = DockStyle.Top
            _detailTitle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            _detailTitle.ForeColor = AppColors.PrimaryText
            _detailTitle.Height = 18
            _detailBody.Dock = DockStyle.Fill
            _detailBody.Font = New Font("Segoe UI", 8.0F)
            _detailBody.ForeColor = AppColors.SecondaryText
            _totalLabel.Dock = DockStyle.Bottom
            _totalLabel.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
            _totalLabel.Height = 18
            detail.Controls.Add(_detailBody)
            detail.Controls.Add(_totalLabel)
            detail.Controls.Add(_detailTitle)

            Dim actions = New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(0, 8, 0, 0), .WrapContents = False}
            actions.Controls.Add(CreateActionButton("Imprimir"))
            actions.Controls.Add(CreateActionButton("Enviar"))
            actions.Controls.Add(CreateActionButton("Validar"))
            Dim viewButton = CreateActionButton("Ver FUA")
            AddHandler viewButton.Click, Sub(sender, args) OpenSelectedFua()
            actions.Controls.Add(viewButton)
            panel.Controls.Add(detail, 0, 0)
            panel.Controls.Add(actions, 1, 0)
            Return panel
        End Function

        Private Shared Function CreateActionButton(text As String) As KryptonButton
            Dim button = New KryptonButton With {.Margin = New Padding(6, 0, 0, 0), .Size = New Size(70, 28)}
            button.Values.Text = text
            Return button
        End Function

        Private Sub ApplyFilters()
            Dim query = _searchBox.Text.Trim()
            Dim status = If(TryCast(_statusFilter.SelectedItem, String), "Todos")
            Dim service = If(TryCast(_serviceFilter.SelectedItem, String), "Todos")
            Dim filtered = _items.Where(Function(item) MatchesSearch(item, query) AndAlso (status = "Todos" OrElse item.Estado = status) AndAlso (service = "Todos" OrElse item.Servicio = service))

            _grid.Rows.Clear()
            For Each item In filtered
                Dim rowIndex = _grid.Rows.Add("...", item.Cuenta, item.Fua, item.Estado.ToUpperInvariant(), item.Fecha.ToString("dd/MM/yyyy"), item.Prestacion, item.TotalPagar.ToString("N2"), item.TipoAtencion, item.Contrato, item.Paciente, item.Historia, item.Documento, item.Servicio, item.HoraEgreso, item.Observaciones)
                _grid.Rows(rowIndex).Tag = item
                ApplyStateStyle(_grid.Rows(rowIndex), item.Estado)
            Next

            _totalLabel.Text = $"Total de Registros: {_grid.Rows.Count}"
            If _grid.Rows.Count > 0 Then _grid.Rows(0).Selected = True
            UpdateDetail()
        End Sub

        Private Shared Function MatchesSearch(item As AtencionRecord, query As String) As Boolean
            If String.IsNullOrWhiteSpace(query) Then Return True
            Return item.Cuenta.Contains(query, StringComparison.OrdinalIgnoreCase) OrElse
                   item.Fua.Contains(query, StringComparison.OrdinalIgnoreCase) OrElse
                   item.Paciente.Contains(query, StringComparison.OrdinalIgnoreCase) OrElse
                   item.Documento.Contains(query, StringComparison.OrdinalIgnoreCase) OrElse
                   item.Servicio.Contains(query, StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Sub ApplyStateStyle(row As DataGridViewRow, state As String)
            If state = "Pendiente" Then
                row.Cells("Fua").Style.BackColor = Color.FromArgb(255, 220, 225)
                row.Cells("Estado").Style.ForeColor = Color.Crimson
            End If

            Select Case state
                Case "Observado"
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 247, 214)
                Case "Validado"
                    row.DefaultCellStyle.BackColor = Color.FromArgb(225, 244, 232)
                Case "Enviado"
                    row.DefaultCellStyle.BackColor = Color.FromArgb(226, 239, 255)
                Case Else
                    row.DefaultCellStyle.BackColor = Color.White
            End Select
        End Sub

        Private Sub UpdateDetail()
            Dim item = GetSelectedAtencion()
            If item Is Nothing Then
                _detailTitle.Text = "Sin atencion seleccionada"
                _detailBody.Text = "Ajusta los filtros o selecciona una fila para ver el resumen."
                Return
            End If

            _detailTitle.Text = $"{item.Paciente} | Cuenta {item.Cuenta}"
            _detailBody.Text = $"FUA: {item.Fua}    Fecha: {item.Fecha:dd/MM/yyyy}    Servicio: {item.Servicio}    Estado: {item.Estado}"
        End Sub

        Private Function GetSelectedAtencion() As AtencionRecord
            If _grid.SelectedRows.Count = 0 Then Return Nothing
            Return TryCast(_grid.SelectedRows(0).Tag, AtencionRecord)
        End Function

        Private Sub OpenSelectedFua()
            Dim item = GetSelectedAtencion()
            If item IsNot Nothing Then _openFua(item)
        End Sub

        Private Shared Function CreateMockData() As IReadOnlyList(Of AtencionRecord)
            Return New List(Of AtencionRecord) From {
                New AtencionRecord("478709", "", "PASHANASI NAPO WALTER", New DateOnly(2026, 6, 29), "HOSPITALIZACION MEDICINA", "Pendiente", "Pendiente de validacion prestacional.", "2026-06", "065", 8384.18D, "Hospitalizacion", "350-2-48579128-", "48579128", "08/11/1950", "48579128", "10:26"),
                New AtencionRecord("480117", "7-26-00045675", "CHOTA PUA CELFITH", New DateOnly(2026, 6, 29), "HOSPITALIZACION GINECOLOGIA", "Pendiente", "Tiene observaciones por criterio medico.", "2026-06", "065", 910.61D, "Hospitalizacion", "350-2-81162386-", "81162386", "07/06/2008", "81162386", "11:46"),
                New AtencionRecord("480362", "", "BRAGA LACHUMA BELLA Nimia", New DateOnly(2026, 6, 29), "HOSPITALIZACION MEDICINA", "Pendiente", "Pendiente de cierre de auditoria.", "2026-06", "", 1532.86D, "Hospitalizacion", "350-2-80659271-", "80659271", "14/09/1960", "80659271", "10:09"),
                New AtencionRecord("481506", "7-26-00045653", "CORAL SARMIENTO PAUL Gaston", New DateOnly(2026, 6, 29), "HOSPITALIZACION CIRUGIA", "Observado", "Observado por criterio de procedimiento.", "2026-06", "067", 151.67D, "Hospitalizacion", "350-2-76764297-", "76764297", "08/05/2002", "76764297", "08:38"),
                New AtencionRecord("481549", "7-26-00045658", "ALTAMIRANO TELLO VITALY Adonai", New DateOnly(2026, 6, 29), "ALOJAMIENTO CONJUNTO", "Validado", "Listo para envio.", "2026-06", "050", 101.52D, "Hospitalizacion", "350-1-11386698-", "11386698", "27/06/2026", "11386698", "13:00"),
                New AtencionRecord("481923", "7-26-00045693", "VASQUEZ PISCO JESUS", New DateOnly(2026, 6, 29), "TOPICO DE CIRUGIA", "Enviado", "Enviado en paquete demo.", "2026-06", "063", 58.89D, "Consultorios de Emergencia", "350-2-73992209-", "14299", "20/03/1957", "73992209", "12:02")
            }
        End Function
    End Class
End Namespace
