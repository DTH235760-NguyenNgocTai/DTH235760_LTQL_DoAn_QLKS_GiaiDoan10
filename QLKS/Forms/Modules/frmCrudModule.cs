using Guna.UI2.WinForms;

using QLKS.Helpes;

namespace QLKS.Forms.Modules
{
    public sealed class ModuleActionDefinition<TItem>
    {
        public ModuleActionDefinition(string text, Func<IWin32Window, TItem?, bool> handler)
        {
            Text = text;
            Handler = handler;
        }

        public string Text { get; }
        public Func<IWin32Window, TItem?, bool> Handler { get; }
        public bool RequireSelection { get; init; } = true;
        public Color? FillColor { get; init; }
    }

    public class frmCrudModule<TItem> : Form where TItem : class
    {
        private readonly string badge;
        private readonly string title;
        private readonly string description;
        private readonly Color accent;
        private readonly IReadOnlyList<ModuleFeatureItem> features;
        private readonly Func<List<TItem>> dataLoader;
        private readonly Func<List<TItem>, IReadOnlyList<ModuleStatItem>> statsBuilder;
        private readonly Func<TItem, string> searchSelector;
        private readonly Func<IWin32Window, bool>? addHandler;
        private readonly Func<IWin32Window, TItem, bool>? editHandler;
        private readonly Func<IWin32Window, TItem, bool>? deleteHandler;
        private readonly IReadOnlyList<ModuleActionDefinition<TItem>> extraActions;
        private readonly string itemName;

        private readonly BindingSource bindingSource = new BindingSource();
        private readonly List<Guna2Button> actionButtons = new List<Guna2Button>();

        private Guna2DataGridView gridDuLieu = null!;
        private FlowLayoutPanel flpThongKe = null!;
        private Label lbTrangThai = null!;
        private Guna2TextBox txtTimKiem = null!;

        private List<TItem> allItems = new List<TItem>();

        public frmCrudModule(
            string badge,
            string title,
            string description,
            string itemName,
            Color accent,
            IReadOnlyList<ModuleFeatureItem> features,
            Func<List<TItem>> dataLoader,
            Func<List<TItem>, IReadOnlyList<ModuleStatItem>> statsBuilder,
            Func<TItem, string> searchSelector,
            Func<IWin32Window, bool>? addHandler = null,
            Func<IWin32Window, TItem, bool>? editHandler = null,
            Func<IWin32Window, TItem, bool>? deleteHandler = null,
            IReadOnlyList<ModuleActionDefinition<TItem>>? extraActions = null)
        {
            this.badge = badge;
            this.title = title;
            this.description = description;
            this.itemName = itemName;
            this.accent = accent;
            this.features = features;
            this.dataLoader = dataLoader;
            this.statsBuilder = statsBuilder;
            this.searchSelector = searchSelector;
            this.addHandler = addHandler;
            this.editHandler = editHandler;
            this.deleteHandler = deleteHandler;
            this.extraActions = extraActions ?? Array.Empty<ModuleActionDefinition<TItem>>();

            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            BackColor = Color.FromArgb(241, 245, 249);
            Padding = new Padding(24);

            KhoiTaoGiaoDien();
            VietnameseTextNormalizer.NormalizeControlTree(this);
            Load += frmCrudModule_Load;
        }

        private void frmCrudModule_Load(object? sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void KhoiTaoGiaoDien()
        {
            Controls.Add(TaoCardBangDuLieu());
        }

        private Control TaoCardBangDuLieu()
        {
            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 88
            };

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Height = 34,
                Text = $"Danh s\u00E1ch {itemName.ToLowerInvariant()}"
            };

            Panel actionBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 54
            };

            txtTimKiem = new Guna2TextBox
            {
                BorderColor = Color.FromArgb(203, 213, 225),
                BorderRadius = 14,
                Font = new Font("Segoe UI", 9.5F),
                PlaceholderText = $"T\u00ECm {itemName.ToLowerInvariant()}...",
                Location = new Point(0, 6),
                Size = new Size(250, 40)
            };
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            actionBar.Controls.Add(txtTimKiem);

            int left = 264;
            if (addHandler != null)
            {
                actionBar.Controls.Add(TaoActionButton("Thêm", accent, left, (_, _) => ThucThiThem()));
                left += 110;
            }

            if (editHandler != null)
            {
                actionBar.Controls.Add(TaoActionButton("Sửa", Color.FromArgb(59, 130, 246), left, (_, _) => ThucThiSua()));
                left += 110;
            }

            if (deleteHandler != null)
            {
                actionBar.Controls.Add(TaoActionButton("Xóa", Color.FromArgb(239, 68, 68), left, (_, _) => ThucThiXoa()));
                left += 110;
            }

            foreach (ModuleActionDefinition<TItem> action in extraActions)
            {
                actionBar.Controls.Add(TaoActionButton(action.Text, action.FillColor ?? accent, left, (_, _) => ThucThiAction(action)));
                left += 126;
            }

            actionBar.Controls.Add(TaoActionButton("L\u00E0m m\u1EDBi", Color.FromArgb(30, 41, 59), left, (_, _) => TaiDuLieu()));

            lbTrangThai = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Height = 28,
                Text = "Đang tải dữ liệu..."
            };

            gridDuLieu = ModuleUiFactory.CreateGrid();
            gridDuLieu.DataSource = bindingSource;
            gridDuLieu.SelectionChanged += gridDuLieu_SelectionChanged;

            topBar.Controls.Add(actionBar);
            topBar.Controls.Add(lblTitle);

            card.Controls.Add(gridDuLieu);
            card.Controls.Add(lbTrangThai);
            card.Controls.Add(topBar);
            return card;
        }

        private Guna2Button TaoActionButton(string text, Color fillColor, int left, EventHandler clickHandler)
        {
            Guna2Button button = new Guna2Button
            {
                Animated = true,
                BorderRadius = 12,
                FillColor = fillColor,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(left, 6),
                Size = new Size(text == "L\u00E0m m\u1EDBi" ? 120 : 102, 40),
                Text = text
            };
            button.Click += clickHandler;
            actionButtons.Add(button);
            return button;
        }

        private Control TaoCardTinhNang()
        {
            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Height = 40,
                Text = "G\u1EE3i \u00FD nghi\u1EC7p v\u1EE5"
            };

            FlowLayoutPanel flpFeatures = ModuleUiFactory.CreateFlowPanel(true);
            foreach (ModuleFeatureItem feature in features)
            {
                flpFeatures.Controls.Add(ModuleUiFactory.CreateFeatureCard(feature, accent));
            }

            card.Controls.Add(flpFeatures);
            card.Controls.Add(lblTitle);
            return card;
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e)
        {
            ApDungLoc();
        }

        private void gridDuLieu_SelectionChanged(object? sender, EventArgs e)
        {
            bool hasSelection = LayDongDangChon() != null;

            foreach (ModuleActionDefinition<TItem> action in extraActions)
            {
                Guna2Button? button = actionButtons.FirstOrDefault(x => x.Text == action.Text);
                if (button != null)
                {
                    button.Enabled = !action.RequireSelection || hasSelection;
                }
            }

            Guna2Button? suaButton = actionButtons.FirstOrDefault(x => x.Text == "Sửa");
            if (suaButton != null)
            {
                suaButton.Enabled = hasSelection;
            }

            Guna2Button? xoaButton = actionButtons.FirstOrDefault(x => x.Text == "Xóa");
            if (xoaButton != null)
            {
                xoaButton.Enabled = hasSelection;
            }
        }

        private void TaiDuLieu()
        {
            try
            {
                allItems = dataLoader();
                CapNhatThongKe(allItems);
                ApDungLoc();
            }
            catch (Exception ex)
            {
                allItems = new List<TItem>();
                bindingSource.DataSource = allItems;
                CapNhatThongKe(allItems);
                lbTrangThai.Text = $"Không thể tải dữ liệu: {ex.Message}";
            }
        }

        private void CapNhatThongKe(List<TItem> items)
        {
            if (flpThongKe == null)
            {
                return;
            }

            flpThongKe.Controls.Clear();

            foreach (ModuleStatItem stat in statsBuilder(items))
            {
                flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(stat, accent));
            }
        }

        private void ApDungLoc()
        {
            string keyword = txtTimKiem.Text.Trim();
            IEnumerable<TItem> filtered = allItems;

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filtered = filtered.Where(x => searchSelector(x).Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

            List<TItem> result = filtered.ToList();
            bindingSource.DataSource = result;
            lbTrangThai.Text = $"Đang hiển thị {result.Count}/{allItems.Count} {itemName.ToLowerInvariant()}.";
            DinhDangLuoi();
            gridDuLieu_SelectionChanged(null, EventArgs.Empty);
        }

        private void DinhDangLuoi()
        {
            ModuleUiFactory.ApplyGridMetadata(gridDuLieu);
        }

        private TItem? LayDongDangChon()
        {
            return gridDuLieu.CurrentRow?.DataBoundItem as TItem;
        }

        private void ThucThiThem()
        {
            if (addHandler != null && addHandler(this))
            {
                TaiDuLieu();
            }
        }

        private void ThucThiSua()
        {
            TItem? item = LayDongDangChon();
            if (item == null)
            {
                MessageBox.Show("Vui l\u00F2ng ch\u1ECDn d\u1EEF li\u1EC7u c\u1EA7n s\u1EEDa.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (editHandler != null && editHandler(this, item))
            {
                TaiDuLieu();
            }
        }

        private void ThucThiXoa()
        {
            TItem? item = LayDongDangChon();
            if (item == null)
            {
                MessageBox.Show("Vui l\u00F2ng ch\u1ECDn d\u1EEF li\u1EC7u c\u1EA7n x\u00F3a.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (deleteHandler != null && deleteHandler(this, item))
            {
                TaiDuLieu();
            }
        }

        private void ThucThiAction(ModuleActionDefinition<TItem> action)
        {
            TItem? selected = action.RequireSelection ? LayDongDangChon() : null;
            if (action.RequireSelection && selected == null)
            {
                MessageBox.Show($"Vui l\u00F2ng ch\u1ECDn {itemName.ToLowerInvariant()} tr\u01B0\u1EDBc khi thao t\u00E1c.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (action.Handler(this, selected))
            {
                TaiDuLieu();
            }
        }
    }
}



