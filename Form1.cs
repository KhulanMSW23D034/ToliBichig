namespace ToliBichig;

public class Form1 : Form
{
    readonly TextBox txtSearch = new() { PlaceholderText = "Хайх үг...", Dock = DockStyle.Fill };
    readonly ComboBox cmbLang = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    readonly DataGridView gridWords = new();
    readonly DataGridView gridSaved = new();
    readonly TextBox txtEn = new() { Dock = DockStyle.Fill };
    readonly TextBox txtMn = new() { Dock = DockStyle.Fill };
    readonly TextBox txtRu = new() { Dock = DockStyle.Fill };
    readonly Label lblStatus = new() { AutoSize = true, ForeColor = Color.DimGray };

    public Form1()
    {
        Text = "Гурван хэлний толь бичиг";
        Font = new Font("Segoe UI", 10F);
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(900, 580);
        MinimumSize = new Size(760, 500);
        StartPosition = FormStartPosition.CenterScreen;

        BuildLayout();

        Database.Initialize();
        LoadWords();
        LoadSaved();
    }

    // ---------------- Дэлгэцийн зохион байгуулалт ----------------
    void BuildLayout()
    {
        var root = Table(1, 5);
        root.Padding = new Padding(10);
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // 1) Хайлт
        var search = Table(4, 1);
        search.AutoSize = true;
        search.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        search.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        search.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        search.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        cmbLang.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
        cmbLang.SelectedIndex = 0;
        search.Controls.Add(Caption("Хайх:"), 0, 0);
        search.Controls.Add(txtSearch, 1, 0);
        search.Controls.Add(Caption("Хэл:"), 2, 0);
        search.Controls.Add(cmbLang, 3, 0);
        txtSearch.TextChanged += (s, e) => LoadWords();
        cmbLang.SelectedIndexChanged += (s, e) => LoadWords();

        // 2) Хоёр хүснэгт
        var tables = Table(2, 2);
        tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67));
        tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        tables.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tables.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        SetupGrid(gridWords);
        AddColumn(gridWords, "no", "№", 15);
        AddColumn(gridWords, "en", "Англи", 30);
        AddColumn(gridWords, "mn", "Монгол", 30);
        AddColumn(gridWords, "ru", "Орос", 30);
        gridWords.CellClick += (s, e) => ShowSelected();

        SetupGrid(gridSaved);
        AddColumn(gridSaved, "word", "Санасан үгс", 100);
        gridSaved.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(198, 224, 190);
        gridSaved.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkGreen;
        gridSaved.KeyDown += SavedKeyDown;

        tables.Controls.Add(Caption("toli.db · words"), 0, 0);
        tables.Controls.Add(Caption("saved.db · saved_words"), 1, 0);
        tables.Controls.Add(gridWords, 0, 1);
        tables.Controls.Add(gridSaved, 1, 1);

        // 3) Оруулах талбарууд
        var inputs = Table(6, 1);
        inputs.AutoSize = true;
        for (int i = 0; i < 3; i++)
        {
            inputs.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
        }
        inputs.Controls.Add(Caption("Англи"), 0, 0);
        inputs.Controls.Add(txtEn, 1, 0);
        inputs.Controls.Add(Caption("Монгол"), 2, 0);
        inputs.Controls.Add(txtMn, 3, 0);
        inputs.Controls.Add(Caption("Орос"), 4, 0);
        inputs.Controls.Add(txtRu, 5, 0);

        // 4) Товчнууд
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        var btnSave = MakeButton("💾 Санах", SaveClick);
        btnSave.ForeColor = Color.DarkGreen;
        btnSave.FlatAppearance.BorderColor = Color.ForestGreen;
        buttons.Controls.AddRange(new Control[]
        {
            MakeButton("＋ Нэмэх", AddClick),
            MakeButton("✎ Засах", EditClick),
            MakeButton("🗑 Устгах", DeleteClick),
            MakeButton("⟳ Цэвэрлэх", (s, e) => ClearAll()),
            btnSave
        });

        root.Controls.Add(search, 0, 0);
        root.Controls.Add(tables, 0, 1);
        root.Controls.Add(inputs, 0, 2);
        root.Controls.Add(buttons, 0, 3);
        root.Controls.Add(lblStatus, 0, 4);
        Controls.Add(root);
    }

    static TableLayoutPanel Table(int cols, int rows) =>
        new() { ColumnCount = cols, RowCount = rows, Dock = DockStyle.Fill };

    static Label Caption(string text) =>
        new() { Text = text, AutoSize = true, Anchor = AnchorStyles.Left };

    static Button MakeButton(string text, EventHandler click)
    {
        var b = new Button
        {
            Text = text, AutoSize = true, FlatStyle = FlatStyle.Flat,
            Padding = new Padding(8, 3, 8, 3)
        };
        b.FlatAppearance.BorderColor = Color.Silver;
        b.Click += click;
        return b;
    }

    static void SetupGrid(DataGridView g)
    {
        g.Dock = DockStyle.Fill;
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.RowHeadersVisible = false;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.BackgroundColor = SystemColors.Control;
        g.BorderStyle = BorderStyle.None;
        g.EnableHeadersVisualStyles = false;
    }

    static void AddColumn(DataGridView g, string name, string title, float weight) =>
        g.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = name, HeaderText = title, FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });

    // ---------------- Өгөгдөл харуулах ----------------
    void LoadWords()
    {
        string key = txtSearch.Text.Trim();
        int lang = cmbLang.SelectedIndex;
        bool Has(string s) => s.Contains(key, StringComparison.CurrentCultureIgnoreCase);

        gridWords.Rows.Clear();
        var all = Database.GetWords();
        for (int i = 0; i < all.Count; i++)
        {
            Word w = all[i];
            bool match = key.Length == 0 || lang switch
            {
                1 => Has(w.English),
                2 => Has(w.Mongolian),
                3 => Has(w.Russian),
                _ => Has(w.English) || Has(w.Mongolian) || Has(w.Russian)
            };
            if (!match) continue;

            int row = gridWords.Rows.Add(i + 1, w.English, w.Mongolian, w.Russian);
            gridWords.Rows[row].Tag = w;
        }
        gridWords.ClearSelection();
        gridWords.CurrentCell = null;
        UpdateStatus();
    }

    void LoadSaved()
    {
        gridSaved.Rows.Clear();
        foreach (Word w in Database.GetSaved())
        {
            int row = gridSaved.Rows.Add($"{w.English} - {w.Mongolian} - {w.Russian}");
            gridSaved.Rows[row].Tag = w;
        }
        gridSaved.ClearSelection();
        UpdateStatus();
    }

    void UpdateStatus() =>
        lblStatus.Text = $"Нийт: {Database.GetWords().Count} үг · Санасан: {Database.GetSaved().Count}";

    Word? Selected =>
        gridWords.SelectedRows.Count > 0 ? gridWords.SelectedRows[0].Tag as Word : null;

    void ShowSelected()
    {
        if (Selected is not Word w) return;
        txtEn.Text = w.English;
        txtMn.Text = w.Mongolian;
        txtRu.Text = w.Russian;
    }

    // ---------------- Товчны үйлдлүүд ----------------
    bool InputsFilled()
    {
        if (!string.IsNullOrWhiteSpace(txtEn.Text) &&
            !string.IsNullOrWhiteSpace(txtMn.Text) &&
            !string.IsNullOrWhiteSpace(txtRu.Text)) return true;

        Info("Гурван хэлний талбарыг бүгдийг нь бөглөнө үү.");
        return false;
    }

    void AddClick(object? sender, EventArgs e)
    {
        if (!InputsFilled()) return;
        Database.Add(txtEn.Text.Trim(), txtMn.Text.Trim(), txtRu.Text.Trim());
        ClearAll();
    }

    void EditClick(object? sender, EventArgs e)
    {
        if (Selected is not Word w) { Info("Засах үгээ хүснэгтээс сонгоно уу."); return; }
        if (!InputsFilled()) return;
        Database.Update(w.Id, txtEn.Text.Trim(), txtMn.Text.Trim(), txtRu.Text.Trim());
        ClearAll();
    }

    void DeleteClick(object? sender, EventArgs e)
    {
        if (Selected is not Word w) { Info("Устгах үгээ хүснэгтээс сонгоно уу."); return; }
        if (!Confirm($"\"{w.English}\" үгийг устгах уу?")) return;
        Database.Delete(w.Id);
        ClearAll();
    }

    void SaveClick(object? sender, EventArgs e)
    {
        if (Selected is not Word w) { Info("Санах үгээ хүснэгтээс сонгоно уу."); return; }
        if (Database.Save(w)) LoadSaved();
        else Info("Энэ үгийг аль хэдийн санасан байна.");
    }

    // Санасан үгийг Delete товчоор хасна
    void SavedKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Delete || gridSaved.SelectedRows.Count == 0) return;
        if (gridSaved.SelectedRows[0].Tag is Word w && Confirm($"\"{w.English}\" үгийг санасан жагсаалтаас хасах уу?"))
        {
            Database.RemoveSaved(w.Id);
            LoadSaved();
        }
    }

    void ClearAll()
    {
        txtEn.Clear();
        txtMn.Clear();
        txtRu.Clear();
        txtSearch.Clear();
        cmbLang.SelectedIndex = 0;
        LoadWords();
    }

    static void Info(string msg) =>
        MessageBox.Show(msg, "Толь бичиг", MessageBoxButtons.OK, MessageBoxIcon.Information);

    static bool Confirm(string msg) =>
        MessageBox.Show(msg, "Толь бичиг", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
