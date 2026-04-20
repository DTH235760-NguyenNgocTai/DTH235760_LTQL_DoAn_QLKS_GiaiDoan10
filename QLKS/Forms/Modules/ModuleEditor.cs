using Guna.UI2.WinForms;

using QLKS.Helpes;

namespace QLKS.Forms.Modules
{
    internal enum ModuleEditorFieldType
    {
        Text,
        Password,
        MultilineText,
        Integer,
        Decimal,
        DateTime,
        OptionalDateTime,
        Boolean,
        Option
    }

    internal sealed class ModuleEditorOption
    {
        public ModuleEditorOption(object value, string text)
        {
            Value = value;
            Text = text;
        }

        public object Value { get; }
        public string Text { get; }

        public override string ToString()
        {
            return Text;
        }
    }

    internal sealed class ModuleEditorField
    {
        public ModuleEditorField(string key, string label, ModuleEditorFieldType fieldType)
        {
            Key = key;
            Label = label;
            FieldType = fieldType;
        }

        public string Key { get; }
        public string Label { get; }
        public ModuleEditorFieldType FieldType { get; }
        public bool Required { get; init; }
        public object? Value { get; init; }
        public string? Placeholder { get; init; }
        public IReadOnlyList<ModuleEditorOption>? Options { get; init; }
        public decimal Minimum { get; init; } = 0;
        public decimal Maximum { get; init; } = 1_000_000_000;
        public decimal Increment { get; init; } = 1;
        public int DecimalPlaces { get; init; }
        public int Height { get; init; } = 44;
        public bool ReadOnly { get; init; }
    }

    internal sealed class frmModuleEditor : Form
    {
        private readonly IReadOnlyList<ModuleEditorField> fields;
        private readonly Dictionary<string, Control> inputMap = new Dictionary<string, Control>();
        private readonly Label lbThongBao = new Label();

        public frmModuleEditor()
            : this(
                "Biên tập dữ liệu",
                "Hộp thoại mẫu để bạn căn chỉnh giao diện thêm, sửa dữ liệu trong Designer.",
                ModuleUiFactory.GetAccentColor("home"),
                new List<ModuleEditorField>
                {
                    new("TenMuc", "Tên mục", ModuleEditorFieldType.Text) { Required = true, Value = "Phòng Deluxe" },
                    new("GiaTri", "Giá trị", ModuleEditorFieldType.Decimal) { Required = true, Value = 750000M, Maximum = 999999999 },
                    new("MoTa", "Mô tả", ModuleEditorFieldType.MultilineText) { Value = "Dữ liệu mẫu để xem giao diện." }
                })
        {
        }

        public frmModuleEditor(string title, string description, Color accent, IReadOnlyList<ModuleEditorField> fields)
        {
            this.fields = fields;

            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(560, 700);

            Guna2Panel root = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24)
            };

            Guna2Panel header = ModuleUiFactory.CreateCardPanel(22);
            header.Dock = DockStyle.Top;
            header.Height = 120;
            header.Padding = new Padding(20, 18, 20, 18);

            Label lbTieuDe = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Height = 38,
                Text = title
            };

            Label lbMoTa = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Height = 48,
                Text = description
            };

            Guna2Panel accentLine = new Guna2Panel
            {
                Dock = DockStyle.Left,
                Width = 6,
                BorderRadius = 3,
                FillColor = accent
            };

            header.Controls.Add(lbMoTa);
            header.Controls.Add(lbTieuDe);
            header.Controls.Add(accentLine);

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 72
            };

            Guna2Button btnHuy = new Guna2Button
            {
                BorderRadius = 14,
                FillColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(284, 16),
                Size = new Size(112, 42),
                Text = "Hủy"
            };
            btnHuy.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Guna2Button btnLuu = new Guna2Button
            {
                BorderRadius = 14,
                FillColor = accent,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(408, 16),
                Size = new Size(112, 42),
                Text = "Lưu"
            };
            btnLuu.Click += btnLuu_Click;

            lbThongBao.AutoSize = false;
            lbThongBao.Font = new Font("Segoe UI", 9F);
            lbThongBao.ForeColor = Color.FromArgb(220, 38, 38);
            lbThongBao.Location = new Point(0, 24);
            lbThongBao.Size = new Size(260, 24);

            footer.Controls.Add(lbThongBao);
            footer.Controls.Add(btnHuy);
            footer.Controls.Add(btnLuu);

            Panel contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 16, 0, 0)
            };

            FlowLayoutPanel flpFields = new FlowLayoutPanel
            {
                AutoScroll = true,
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(2)
            };

            foreach (ModuleEditorField field in fields)
            {
                flpFields.Controls.Add(TaoFieldControl(field));
            }

            contentHost.Controls.Add(flpFields);

            root.Controls.Add(contentHost);
            root.Controls.Add(footer);
            root.Controls.Add(header);
            Controls.Add(root);
            VietnameseTextNormalizer.NormalizeControlTree(this);
        }

        public IReadOnlyDictionary<string, object?> Values { get; private set; } = new Dictionary<string, object?>();

        private Control TaoFieldControl(ModuleEditorField field)
        {
            Panel panel = new Panel
            {
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 14),
                Size = new Size(500, field.FieldType == ModuleEditorFieldType.MultilineText ? 132 : 90)
            };

            Label lb = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Height = 24,
                Dock = DockStyle.Top,
                Text = field.Required ? $"{field.Label} *" : field.Label
            };

            Control input = TaoInputControl(field);
            input.Dock = DockStyle.Bottom;
            input.Height = field.FieldType == ModuleEditorFieldType.MultilineText ? 88 : field.Height;

            panel.Controls.Add(input);
            panel.Controls.Add(lb);
            return panel;
        }

        private Control TaoInputControl(ModuleEditorField field)
        {
            Control input;

            switch (field.FieldType)
            {
                case ModuleEditorFieldType.MultilineText:
                    {
                        Guna2TextBox textBox = TaoTextBox(field);
                        textBox.Multiline = true;
                        textBox.ScrollBars = ScrollBars.Vertical;
                        input = textBox;
                        break;
                    }
                case ModuleEditorFieldType.Password:
                    {
                        Guna2TextBox textBox = TaoTextBox(field);
                        textBox.UseSystemPasswordChar = true;
                        input = textBox;
                        break;
                    }
                case ModuleEditorFieldType.Integer:
                case ModuleEditorFieldType.Decimal:
                    {
                        NumericUpDown numeric = new NumericUpDown
                        {
                            BackColor = Color.White,
                            BorderStyle = BorderStyle.FixedSingle,
                            DecimalPlaces = field.DecimalPlaces,
                            Font = new Font("Segoe UI", 10F),
                            Minimum = field.Minimum,
                            Maximum = field.Maximum,
                            Increment = field.Increment,
                            TextAlign = HorizontalAlignment.Right,
                            Value = ChuyenSangDecimal(field.Value, field.Minimum)
                        };
                        input = numeric;
                        break;
                    }
                case ModuleEditorFieldType.DateTime:
                    {
                        DateTimePicker picker = new DateTimePicker
                        {
                            CalendarFont = new Font("Segoe UI", 10F),
                            Font = new Font("Segoe UI", 10F),
                            Format = DateTimePickerFormat.Custom,
                            CustomFormat = "dd/MM/yyyy HH:mm",
                            Value = field.Value is DateTime value && value > DateTimePicker.MinimumDateTime
                                ? value
                                : DateTime.Now
                        };
                        input = picker;
                        break;
                    }
                case ModuleEditorFieldType.OptionalDateTime:
                    {
                        DateTimePicker picker = new DateTimePicker
                        {
                            CalendarFont = new Font("Segoe UI", 10F),
                            Checked = field.Value is DateTime,
                            Font = new Font("Segoe UI", 10F),
                            Format = DateTimePickerFormat.Custom,
                            CustomFormat = "dd/MM/yyyy",
                            ShowCheckBox = true,
                            Value = field.Value is DateTime value && value > DateTimePicker.MinimumDateTime
                                ? value
                                : DateTime.Now
                        };
                        input = picker;
                        break;
                    }
                case ModuleEditorFieldType.Boolean:
                    {
                        CheckBox checkBox = new CheckBox
                        {
                            AutoSize = false,
                            Font = new Font("Segoe UI", 10F),
                            Text = field.Placeholder ?? "Bật",
                            Checked = field.Value is bool selected && selected
                        };
                        input = checkBox;
                        break;
                    }
                case ModuleEditorFieldType.Option:
                    {
                        ComboBox comboBox = new ComboBox
                        {
                            DropDownStyle = ComboBoxStyle.DropDownList,
                            Font = new Font("Segoe UI", 10F),
                            FormattingEnabled = true
                        };

                        List<ModuleEditorOption> options = field.Options?.ToList() ?? new List<ModuleEditorOption>();
                        comboBox.DataSource = options;
                        comboBox.DisplayMember = nameof(ModuleEditorOption.Text);

                        if (field.Value != null)
                        {
                            ModuleEditorOption? matched = options.FirstOrDefault(x => Equals(x.Value, field.Value));
                            if (matched != null)
                            {
                                comboBox.SelectedItem = matched;
                            }
                        }

                        if (comboBox.SelectedIndex < 0 && comboBox.Items.Count > 0)
                        {
                            comboBox.SelectedIndex = 0;
                        }

                        input = comboBox;
                        break;
                    }
                default:
                    input = TaoTextBox(field);
                    break;
            }

            ApDungCheDoChiDoc(field, input);
            inputMap[field.Key] = input;
            return input;
        }

        private static void ApDungCheDoChiDoc(ModuleEditorField field, Control input)
        {
            if (!field.ReadOnly)
            {
                return;
            }

            input.TabStop = false;

            if (input is Guna2TextBox textBox)
            {
                textBox.ReadOnly = true;
                textBox.FillColor = Color.FromArgb(241, 245, 249);
                return;
            }

            input.Enabled = false;
        }

        private static Guna2TextBox TaoTextBox(ModuleEditorField field)
        {
            return new Guna2TextBox
            {
                BorderColor = Color.FromArgb(203, 213, 225),
                BorderRadius = 12,
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = field.Placeholder ?? string.Empty,
                Text = field.Value?.ToString() ?? string.Empty
            };
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            Dictionary<string, object?> values = new Dictionary<string, object?>();

            foreach (ModuleEditorField field in fields)
            {
                object? value = LayGiaTri(field);
                if (field.Required)
                {
                    bool hopLe = value switch
                    {
                        null => false,
                        string text => !string.IsNullOrWhiteSpace(text),
                        _ => true
                    };

                    if (!hopLe)
                    {
                        lbThongBao.Text = $"Vui lòng nhập {field.Label.ToLowerInvariant()}.";
                        inputMap[field.Key].Focus();
                        return;
                    }
                }

                values[field.Key] = value;
            }

            Values = values;
            DialogResult = DialogResult.OK;
            Close();
        }

        private object? LayGiaTri(ModuleEditorField field)
        {
            Control control = inputMap[field.Key];

            return field.FieldType switch
            {
                ModuleEditorFieldType.Text or ModuleEditorFieldType.Password or ModuleEditorFieldType.MultilineText => control.Text.Trim(),
                ModuleEditorFieldType.Integer => Convert.ToInt32(((NumericUpDown)control).Value),
                ModuleEditorFieldType.Decimal => ((NumericUpDown)control).Value,
                ModuleEditorFieldType.DateTime => ((DateTimePicker)control).Value,
                ModuleEditorFieldType.OptionalDateTime => ((DateTimePicker)control).Checked ? ((DateTimePicker)control).Value.Date : null,
                ModuleEditorFieldType.Boolean => ((CheckBox)control).Checked,
                ModuleEditorFieldType.Option => (control as ComboBox)?.SelectedItem is ModuleEditorOption option ? option.Value : null,
                _ => control.Text.Trim()
            };
        }

        private static decimal ChuyenSangDecimal(object? value, decimal defaultValue)
        {
            try
            {
                return value == null ? defaultValue : Convert.ToDecimal(value);
            }
            catch
            {
                return defaultValue;
            }
        }
    }
}




