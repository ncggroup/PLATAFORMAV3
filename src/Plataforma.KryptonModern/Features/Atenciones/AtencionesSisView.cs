using Krypton.Toolkit;
using Plataforma.KryptonModern.Shared.UI;

namespace Plataforma.KryptonModern.Features.Atenciones;

public sealed class AtencionesSisView : UserControl
{
    private readonly Action<AtencionRecord> _openFua;
    private readonly IReadOnlyList<AtencionRecord> _items;
    private readonly DataGridView _grid = new();
    private readonly TextBox _searchBox = new();
    private readonly ComboBox _statusFilter = new();
    private readonly ComboBox _serviceFilter = new();
    private readonly Label _detailTitle = new();
    private readonly Label _detailBody = new();
    private readonly Label _totalLabel = new();

    public AtencionesSisView(Action<AtencionRecord> openFua)
    {
        _openFua = openFua;
        _items = CreateMockData();

        BackColor = Color.FromArgb(247, 250, 253);
        BuildLayout();
        ApplyFilters();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            RowCount = 4
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 146));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

        root.Controls.Add(BuildTitleBar(), 0, 0);
        root.Controls.Add(BuildTopArea(), 0, 1);
        root.Controls.Add(BuildGridArea(), 0, 2);
        root.Controls.Add(BuildBottomArea(), 0, 3);

        Controls.Add(root);
    }

    private static Control BuildTitleBar()
    {
        var panel = new Panel
        {
            BackColor = Color.FromArgb(0, 101, 171),
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 0, 12, 0)
        };

        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.White,
            Text = "Atenciones SIS",
            TextAlign = ContentAlignment.MiddleLeft
        });

        return panel;
    }

    private Control BuildTopArea()
    {
        var panel = new TableLayoutPanel
        {
            BackColor = Color.FromArgb(248, 251, 254),
            ColumnCount = 3,
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 0, 10, 8)
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 720));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        panel.Controls.Add(BuildCategoryRail(), 0, 0);
        panel.Controls.Add(BuildFiltersPanel(), 1, 0);
        panel.Controls.Add(BuildRightActionsPanel(), 2, 0);

        return panel;
    }

    private static Control BuildCategoryRail()
    {
        var rail = new TableLayoutPanel
        {
            BackColor = Color.White,
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            RowCount = 5
        };

        rail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        rail.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        rail.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        rail.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        rail.RowStyles.Add(new RowStyle(SizeType.Percent, 25));

        rail.Controls.Add(new Label
        {
            BackColor = Color.FromArgb(0, 101, 171),
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = Color.White,
            Text = "CATEGORIAS",
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        rail.Controls.Add(CreateCategoryButton("Fuas por Enviar", true), 0, 1);
        rail.Controls.Add(CreateCategoryButton("Mis FUAS", false), 0, 2);
        rail.Controls.Add(CreateCategoryButton("Observadas\nSOASIS", false), 0, 3);
        rail.Controls.Add(CreateCategoryButton("Mundo\nIpress", false), 0, 4);

        return rail;
    }

    private static Label CreateCategoryButton(string text, bool selected)
    {
        return new Label
        {
            BackColor = selected ? Color.FromArgb(112, 194, 241) : Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8F),
            ForeColor = AppColors.PrimaryText,
            Text = text,
            TextAlign = ContentAlignment.MiddleCenter
        };
    }

    private Control BuildFiltersPanel()
    {
        var outer = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(8, 12, 0, 0)
        };

        var box = new Panel
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Top,
            Height = 124,
            Width = 692
        };

        var header = new Label
        {
            BackColor = Color.FromArgb(82, 121, 197),
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(0, 0),
            Size = new Size(690, 20),
            Text = "FILTROS Y BUSQUEDA",
            TextAlign = ContentAlignment.MiddleLeft
        };
        box.Controls.Add(header);

        box.Controls.Add(CreateCheck("Cuenta", 20, 28, false));
        box.Controls.Add(CreateFixedFilter("0", 104, 26, 62));
        box.Controls.Add(CreateSmallLabel("Nuevo", 512, 26, 58, ContentAlignment.MiddleLeft));

        box.Controls.Add(CreateCheck("Fecha At", 20, 52, true));
        box.Controls.Add(CreateFixedFilter("29/06/2026", 104, 50, 88));
        box.Controls.Add(CreateSmallLabel("Hasta:", 202, 52, 42, ContentAlignment.MiddleRight));
        box.Controls.Add(CreateFixedFilter("29/06/2026", 250, 50, 88));

        _searchBox.Font = new Font("Segoe UI", 8.5F);
        _searchBox.Location = new Point(252, 76);
        _searchBox.PlaceholderText = "HC/DNI/Nombre/Servicio/Prestacion";
        _searchBox.Size = new Size(238, 23);
        _searchBox.TextChanged += (_, _) => ApplyFilters();
        box.Controls.Add(CreateRadio("HC/DNI/Nombre/Servicio/Prestacion", 20, 77, 226));
        box.Controls.Add(_searchBox);

        _statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _statusFilter.Font = new Font("Segoe UI", 8F);
        _statusFilter.Location = new Point(104, 98);
        _statusFilter.Size = new Size(116, 23);
        _statusFilter.DataSource = new[] { "Todos", "Pendiente", "Observado", "Validado", "Enviado" };
        _statusFilter.SelectionChangeCommitted += (_, _) => ApplyFilters();
        box.Controls.Add(CreateRadio("Estado", 20, 99, 78));
        box.Controls.Add(_statusFilter);

        _serviceFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _serviceFilter.Font = new Font("Segoe UI", 8F);
        _serviceFilter.Location = new Point(330, 98);
        _serviceFilter.Size = new Size(180, 23);
        _serviceFilter.DataSource = new[] { "Todos", "Emergencia", "Consulta Externa", "Hospitalizacion", "Farmacia" };
        _serviceFilter.SelectionChangeCommitted += (_, _) => ApplyFilters();
        box.Controls.Add(CreateRadio("Servicio", 252, 99, 78));
        box.Controls.Add(_serviceFilter);

        var searchButton = new KryptonButton
        {
            Location = new Point(560, 26),
            Size = new Size(108, 72),
            Values = { Text = "Buscar" }
        };
        searchButton.Click += (_, _) => ApplyFilters();
        box.Controls.Add(searchButton);

        outer.Controls.Add(box);
        return outer;
    }

    private static CheckBox CreateCheck(string text, int x, int y, bool isChecked)
    {
        return new CheckBox
        {
            Font = new Font("Segoe UI", 8F),
            Checked = isChecked,
            Location = new Point(x, y),
            Size = new Size(78, 20),
            Text = text
        };
    }

    private static RadioButton CreateRadio(string text, int x, int y, int width)
    {
        return new RadioButton
        {
            Font = new Font("Segoe UI", 8F),
            Location = new Point(x, y),
            Size = new Size(width, 20),
            Text = text
        };
    }

    private static TextBox CreateFixedFilter(string value, int x, int y, int width)
    {
        return new TextBox
        {
            Font = new Font("Segoe UI", 8F),
            Location = new Point(x, y),
            ReadOnly = true,
            Size = new Size(width, 23),
            Text = value
        };
    }

    private static Label CreateSmallLabel(string text, int x, int y, int width, ContentAlignment alignment)
    {
        return new Label
        {
            Font = new Font("Segoe UI", 8F),
            Location = new Point(x, y),
            Size = new Size(width, 20),
            Text = text,
            TextAlign = alignment
        };
    }

    private static Control BuildRightActionsPanel()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 82, 0, 0),
            WrapContents = false
        };

        panel.Controls.Add(CreateLargeAction("Iniciar\nAuditoria\nAutomatica", Color.FromArgb(255, 213, 0)));
        panel.Controls.Add(CreateLargeAction("Exportar Datos", Color.FromArgb(51, 190, 117)));

        return panel;
    }

    private static Label CreateLargeAction(string text, Color color)
    {
        return new Label
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = color,
            Margin = new Padding(8, 0, 0, 0),
            Size = new Size(132, 42),
            Text = text,
            TextAlign = ContentAlignment.MiddleCenter
        };
    }

    private Control BuildGridArea()
    {
        var panel = new Panel
        {
            BackColor = Color.FromArgb(238, 247, 253),
            Dock = DockStyle.Fill,
            Padding = new Padding(8, 8, 8, 0)
        };

        ConfigureGrid();
        panel.Controls.Add(_grid);
        return panel;
    }

    private void ConfigureGrid()
    {
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.FixedSingle;
        _grid.ColumnHeadersHeight = 24;
        _grid.Dock = DockStyle.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.Font = new Font("Segoe UI", 8F);
        _grid.MultiSelect = false;
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = true;
        _grid.RowTemplate.Height = 22;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(244, 244, 244);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = AppColors.PrimaryText;
        _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);

        AddColumn("Ver", "...", 30);
        AddColumn("Cuenta", "N° Cuenta", 78);
        AddColumn("Fua", "FUA", 96);
        AddColumn("Estado", "ESTADO", 86);
        AddColumn("Ra", "RA", 38);
        AddColumn("Rc", "RC", 38);
        AddColumn("Cm", "CM", 38);
        AddColumn("Vv", "VV", 38);
        AddColumn("Tv", "TV", 38);
        AddColumn("Fecha", "Fecha_Aten.", 86);
        AddColumn("Prestacion", "Prestacion", 82);
        AddColumn("Total", "TotalPagar", 88);
        AddColumn("TipoAtencion", "TipoAtencion", 112);
        AddColumn("Contrato", "Contrato", 116);
        AddColumn("Paciente", "Paciente", 210);
        AddColumn("Historia", "N°Historia", 96);
        AddColumn("FechaNaci", "FechaNaci.", 92);
        AddColumn("Documento", "Documento", 96);
        AddColumn("Servicio", "Servicio", 170);
        AddColumn("HoraEgreso", "HoraEgreso", 86);
        AddColumn("Observaciones", "Observaciones", 220);

        _grid.SelectionChanged += (_, _) => UpdateDetail();
        _grid.CellDoubleClick += (_, _) => OpenSelectedFua();
    }

    private void AddColumn(string name, string header, int width)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            Name = name,
            Width = width
        });
    }

    private Control BuildBottomArea()
    {
        var panel = new TableLayoutPanel
        {
            BackColor = Color.White,
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 6, 14, 8)
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380));

        var detail = new Panel { Dock = DockStyle.Fill };

        _detailTitle.Dock = DockStyle.Top;
        _detailTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _detailTitle.ForeColor = AppColors.PrimaryText;
        _detailTitle.Height = 18;

        _detailBody.Dock = DockStyle.Fill;
        _detailBody.Font = new Font("Segoe UI", 8F);
        _detailBody.ForeColor = AppColors.SecondaryText;

        _totalLabel.Dock = DockStyle.Bottom;
        _totalLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        _totalLabel.ForeColor = AppColors.PrimaryText;
        _totalLabel.Height = 18;

        detail.Controls.Add(_detailBody);
        detail.Controls.Add(_totalLabel);
        detail.Controls.Add(_detailTitle);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 8, 0, 0),
            WrapContents = false
        };

        actions.Controls.Add(CreateActionButton("Imprimir"));
        actions.Controls.Add(CreateActionButton("Enviar"));
        actions.Controls.Add(CreateActionButton("Validar"));

        var viewButton = CreateActionButton("Ver FUA");
        viewButton.Click += (_, _) => OpenSelectedFua();
        actions.Controls.Add(viewButton);

        panel.Controls.Add(detail, 0, 0);
        panel.Controls.Add(actions, 1, 0);

        return panel;
    }

    private static KryptonButton CreateActionButton(string text)
    {
        return new KryptonButton
        {
            Margin = new Padding(6, 0, 0, 0),
            Size = new Size(70, 28),
            Values = { Text = text }
        };
    }

    private void ApplyFilters()
    {
        var query = _searchBox.Text.Trim();
        var status = _statusFilter.SelectedItem?.ToString() ?? "Todos";
        var service = _serviceFilter.SelectedItem?.ToString() ?? "Todos";

        var filtered = _items.Where(item =>
            MatchesSearch(item, query) &&
            (status == "Todos" || item.Estado == status) &&
            (service == "Todos" || item.Servicio == service));

        _grid.Rows.Clear();

        foreach (var item in filtered)
        {
            var rowIndex = _grid.Rows.Add(
                "...",
                item.Cuenta,
                item.Fua,
                item.Estado.ToUpperInvariant(),
                "0",
                "0",
                "0",
                "0",
                "0",
                item.Fecha.ToString("dd/MM/yyyy"),
                item.Prestacion,
                item.TotalPagar.ToString("N2"),
                item.TipoAtencion,
                item.Contrato,
                item.Paciente,
                item.Historia,
                item.FechaNacimiento,
                item.Documento,
                item.Servicio,
                item.HoraEgreso,
                item.Observaciones);

            _grid.Rows[rowIndex].Tag = item;
            ApplyStateStyle(_grid.Rows[rowIndex], item.Estado);
        }

        _totalLabel.Text = $"Total de Registros: {_grid.Rows.Count}";

        if (_grid.Rows.Count > 0)
        {
            _grid.Rows[0].Selected = true;
        }

        UpdateDetail();
    }

    private static bool MatchesSearch(AtencionRecord item, string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return true;
        }

        return item.Cuenta.Contains(query, StringComparison.OrdinalIgnoreCase) ||
               item.Fua.Contains(query, StringComparison.OrdinalIgnoreCase) ||
               item.Paciente.Contains(query, StringComparison.OrdinalIgnoreCase) ||
               item.Documento.Contains(query, StringComparison.OrdinalIgnoreCase) ||
               item.Servicio.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    private static void ApplyStateStyle(DataGridViewRow row, string state)
    {
        if (state == "Pendiente")
        {
            row.Cells["Fua"].Style.BackColor = Color.FromArgb(255, 220, 225);
            row.Cells["Estado"].Style.ForeColor = Color.Crimson;
        }

        row.DefaultCellStyle.BackColor = state switch
        {
            "Observado" => Color.FromArgb(255, 247, 214),
            "Validado" => Color.FromArgb(225, 244, 232),
            "Enviado" => Color.FromArgb(226, 239, 255),
            _ => Color.White
        };
    }

    private void UpdateDetail()
    {
        var item = GetSelectedAtencion();
        if (item is null)
        {
            _detailTitle.Text = "Sin atencion seleccionada";
            _detailBody.Text = "Ajusta los filtros o selecciona una fila para ver el resumen.";
            return;
        }

        _detailTitle.Text = $"{item.Paciente} | Cuenta {item.Cuenta}";
        _detailBody.Text =
            $"FUA: {item.Fua}    Fecha: {item.Fecha:dd/MM/yyyy}    Servicio: {item.Servicio}    Estado: {item.Estado}{Environment.NewLine}" +
            $"Observaciones: {item.Observaciones}";
    }

    private AtencionRecord? GetSelectedAtencion()
    {
        if (_grid.SelectedRows.Count == 0)
        {
            return null;
        }

        return _grid.SelectedRows[0].Tag as AtencionRecord;
    }

    private void OpenSelectedFua()
    {
        var item = GetSelectedAtencion();
        if (item is not null)
        {
            _openFua(item);
        }
    }

    private static IReadOnlyList<AtencionRecord> CreateMockData()
    {
        return
        [
            new AtencionRecord("478709", "", "PASHANASI NAPO WALTER", new DateOnly(2026, 6, 29), "HOSPITALIZACION MEDICINA", "Pendiente", "Pendiente de validacion prestacional.", "2026-06", "065", 8384.18m, "Hospitalizacion", "350-2-48579128-", "48579128", "08/11/1950", "48579128", "10:26"),
            new AtencionRecord("480117", "7-26-00045675", "CHOTA PUA CELFITH", new DateOnly(2026, 6, 29), "HOSPITALIZACION GINECOLOGIA", "Pendiente", "Tiene observaciones por criterio medico.", "2026-06", "065", 910.61m, "Hospitalizacion", "350-2-81162386-", "81162386", "07/06/2008", "81162386", "11:46"),
            new AtencionRecord("480362", "", "BRAGA LACHUMA BELLA Nimia", new DateOnly(2026, 6, 29), "HOSPITALIZACION MEDICINA", "Pendiente", "Pendiente de cierre de auditoria.", "2026-06", "", 1532.86m, "Hospitalizacion", "350-2-80659271-", "80659271", "14/09/1960", "80659271", "10:09"),
            new AtencionRecord("480385", "7-26-00045651", "ALBERCA ALBERCA MARIN", new DateOnly(2026, 6, 29), "HOSPITALIZACION CIRUGIA", "Pendiente", "Sin observaciones criticas.", "2026-06", "067", 243.60m, "Hospitalizacion", "350-2-33561522-", "33561522", "25/07/1962", "33561522", "08:11"),
            new AtencionRecord("480688", "", "SALAS FASABI DE AMASIFUEN EVILA", new DateOnly(2026, 6, 29), "HOSPITALIZACION MEDICINA", "Pendiente", "Contrato pendiente de revision.", "2026-06", "", 1708.76m, "Hospitalizacion", "350-2-05629283-", "5629283", "04/05/1957", "05629283", "10:44"),
            new AtencionRecord("480991", "7-26-00045654", "CHIROQUE MENDOZA DEBORA Nicol", new DateOnly(2026, 6, 29), "HOSPITALIZACION PEDIATRIA", "Pendiente", "Pendiente de validacion FUA.", "2026-06", "065", 637.93m, "Hospitalizacion", "350-2-79824118-", "79824118", "27/08/2016", "79824118", "08:32"),
            new AtencionRecord("481506", "7-26-00045653", "CORAL SARMIENTO PAUL Gaston", new DateOnly(2026, 6, 29), "HOSPITALIZACION CIRUGIA", "Observado", "Observado por criterio de procedimiento.", "2026-06", "067", 151.67m, "Hospitalizacion", "350-2-76764297-", "76764297", "08/05/2002", "76764297", "08:38"),
            new AtencionRecord("481549", "7-26-00045658", "ALTAMIRANO TELLO VITALY Adonai", new DateOnly(2026, 6, 29), "ALOJAMIENTO CONJUNTO", "Validado", "Listo para envio.", "2026-06", "050", 101.52m, "Hospitalizacion", "350-1-11386698-", "11386698", "27/06/2026", "11386698", "13:00"),
            new AtencionRecord("481923", "7-26-00045693", "VASQUEZ PISCO JESUS", new DateOnly(2026, 6, 29), "TOPICO DE CIRUGIA", "Enviado", "Enviado en paquete demo.", "2026-06", "063", 58.89m, "Consultorios de Emergencia", "350-2-73992209-", "14299", "20/03/1957", "73992209", "12:02")
        ];
    }
}
