using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace StudentGradeSystem
{
    // --- YENİ CANLI VE KOYU TEMA ---
    public static class ModernTheme
    {
        // Ana Renkler (Cyber Dark Palette)
        public static Color BackgroundColor = Color.FromArgb(45, 52, 54);   // Koyu Arkaplan
        public static Color PanelColor = Color.FromArgb(63, 68, 73);        // Panel/Kart Rengi
        public static Color TextColor = Color.FromArgb(223, 230, 233);      // Açık Yazı Rengi

        // Canlı Vurgu Renkleri
        public static Color PrimaryColor = Color.FromArgb(0, 184, 148);     // Neon Yeşil (Ana Butonlar)
        public static Color SecondaryColor = Color.FromArgb(9, 132, 227);   // Parlak Mavi (Başlıklar)
        public static Color AccentColor = Color.FromArgb(253, 121, 168);    // Neon Pembe (Vurgular)
        public static Color DangerColor = Color.FromArgb(214, 48, 49);      // Kırmızı (Silme/F Notu)

        public static Font MainFont = new Font("Segoe UI", 10, FontStyle.Regular);
        public static Font HeaderFont = new Font("Segoe UI", 12, FontStyle.Bold);
    }

    public partial class MainForm : Form
    {
        private StudentManager studentManager;
        private List<Student> currentStudents;
        private DataGridView dgvStudents;
        private TextBox txtStats;
        private Panel pnlGradeBars;

        public MainForm()
        {
            studentManager = new StudentManager();
            currentStudents = studentManager.GetAllStudents();

            Application.EnableVisualStyles();
            InitializeForm();
            LoadStudentsToGrid();
            UpdateStatistics();
        }

        private void InitializeForm()
        {
            this.SuspendLayout();

            // Main Form Ayarları
            this.Text = "Öğrenci Not Yönetim Sistemi | Dark Mode";
            this.Size = new Size(1280, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ModernTheme.BackgroundColor; // Koyu arkaplan
            this.Font = ModernTheme.MainFont;
            this.ForeColor = ModernTheme.TextColor;

            // --- MENU STRIP ---
            MenuStrip menuStrip = new MenuStrip();
            menuStrip.BackColor = ModernTheme.PanelColor;
            menuStrip.ForeColor = ModernTheme.TextColor;
            menuStrip.Renderer = new ModernToolStripRenderer();

            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Dosya");
            ToolStripMenuItem newStudentMenu = new ToolStripMenuItem("Yeni Öğrenci Ekle");
            ToolStripMenuItem exitMenu = new ToolStripMenuItem("Çıkış");

            // Menü renk ayarları
            fileMenu.ForeColor = ModernTheme.TextColor;
            newStudentMenu.ForeColor = ModernTheme.TextColor;
            exitMenu.ForeColor = ModernTheme.TextColor;

            newStudentMenu.Click += (s, e) => ShowStudentForm();
            exitMenu.Click += (s, e) => this.Close();

            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { newStudentMenu, exitMenu });
            menuStrip.Items.Add(fileMenu);
            this.MainMenuStrip = menuStrip;

            // --- TOOLBAR ---
            ToolStrip toolStrip = new ToolStrip();
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.BackColor = ModernTheme.PanelColor; // Koyu panel
            toolStrip.Padding = new Padding(5);
            toolStrip.Renderer = new ModernToolStripRenderer();

            // Butonları oluştur
            ToolStripButton btnAdd = CreateModernToolStripButton("Yeni Öğrenci", ModernTheme.PrimaryColor);
            ToolStripButton btnEdit = CreateModernToolStripButton("Düzenle", ModernTheme.SecondaryColor);
            ToolStripButton btnDelete = CreateModernToolStripButton("Sil", ModernTheme.DangerColor);
            ToolStripSeparator separator = new ToolStripSeparator();
            ToolStripButton btnRefresh = CreateModernToolStripButton("Yenile", Color.LightGray);

            btnAdd.Click += (s, e) => ShowStudentForm();
            btnEdit.Click += (s, e) => EditSelectedStudent();
            btnDelete.Click += (s, e) => DeleteSelectedStudent();
            btnRefresh.Click += (s, e) => RefreshData();

            toolStrip.Items.AddRange(new ToolStripItem[] { btnAdd, btnEdit, btnDelete, separator, btnRefresh });
            toolStrip.Dock = DockStyle.Top;

            // --- TAB CONTROL ---
            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // Tab 1
            TabPage tabList = new TabPage("Öğrenci Listesi");
            InitializeListTab(tabList);
            tabControl.TabPages.Add(tabList);

            // Tab 2
            TabPage tabStats = new TabPage("İstatistikler ve Grafikler");
            InitializeStatsTab(tabStats);
            tabControl.TabPages.Add(tabStats);

            this.Controls.AddRange(new Control[] { tabControl, toolStrip, menuStrip });
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private ToolStripButton CreateModernToolStripButton(string text, Color color)
        {
            ToolStripButton btn = new ToolStripButton(text);
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.ForeColor = color; // İkon yerine renkli yazı
            btn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            return btn;
        }

        private void InitializeListTab(TabPage tab)
        {
            tab.BackColor = ModernTheme.BackgroundColor;
            tab.Padding = new Padding(20);

            // Arama Paneli
            Panel searchPanel = new Panel();
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Height = 70;
            searchPanel.BackColor = ModernTheme.PanelColor; // Koyu Panel
            searchPanel.Padding = new Padding(10);

            Panel borderPanel = new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = ModernTheme.SecondaryColor };
            searchPanel.Controls.Add(borderPanel);

            Label lblSearch = new Label();
            lblSearch.Text = "Öğrenci Ara:";
            lblSearch.Location = new Point(20, 25);
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSearch.ForeColor = ModernTheme.PrimaryColor; // Neon Yeşil yazı

            TextBox txtSearch = new TextBox();
            txtSearch.Location = new Point(120, 22);
            txtSearch.Size = new Size(250, 25);
            txtSearch.BackColor = ModernTheme.BackgroundColor; // Koyu input
            txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += (s, e) => SearchStudents(txtSearch.Text);

            Label lblFilter = new Label { Text = "Filtre:", Location = new Point(400, 25), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = ModernTheme.PrimaryColor };

            ComboBox cmbGradeFilter = new ComboBox();
            cmbGradeFilter.Location = new Point(450, 22);
            cmbGradeFilter.Size = new Size(120, 25);
            cmbGradeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGradeFilter.FlatStyle = FlatStyle.Flat;
            cmbGradeFilter.BackColor = ModernTheme.BackgroundColor;
            cmbGradeFilter.ForeColor = Color.White;
            cmbGradeFilter.Items.AddRange(new string[] { "Tümü", "A", "B", "C", "D", "F" });
            cmbGradeFilter.SelectedIndex = 0;
            cmbGradeFilter.SelectedIndexChanged += (s, e) => FilterByGrade(cmbGradeFilter.SelectedItem?.ToString() ?? "Tümü");

            Label lblStudentCount = new Label();
            lblStudentCount.Text = $"{studentManager.GetStudentCount()} Kayıt";
            lblStudentCount.Dock = DockStyle.Right;
            lblStudentCount.TextAlign = ContentAlignment.MiddleRight;
            lblStudentCount.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblStudentCount.ForeColor = ModernTheme.AccentColor; // Neon Pembe
            lblStudentCount.Padding = new Padding(0, 0, 20, 0);

            searchPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblFilter, cmbGradeFilter, lblStudentCount });

            // DataGridView (Koyu Mod)
            dgvStudents = new DataGridView();
            dgvStudents.Dock = DockStyle.Fill;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.MultiSelect = false;
            dgvStudents.AllowUserToResizeRows = false;

            // Grid Stilleri
            dgvStudents.BackgroundColor = ModernTheme.BackgroundColor;
            dgvStudents.BorderStyle = BorderStyle.None;
            dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStudents.GridColor = Color.Gray; // Çizgi rengi
            dgvStudents.EnableHeadersVisualStyles = false;

            // Başlık Stili
            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = ModernTheme.SecondaryColor; // Mavi Başlık
            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvStudents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvStudents.ColumnHeadersDefaultCellStyle.Padding = new Padding(10);
            dgvStudents.ColumnHeadersHeight = 40;

            // Satır Stili (Koyu)
            dgvStudents.DefaultCellStyle.BackColor = ModernTheme.PanelColor; // Koyu gri satır
            dgvStudents.DefaultCellStyle.ForeColor = Color.White; // Beyaz yazı
            dgvStudents.DefaultCellStyle.Padding = new Padding(8);
            dgvStudents.DefaultCellStyle.SelectionBackColor = ModernTheme.PrimaryColor; // Seçilince Yeşil
            dgvStudents.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvStudents.RowTemplate.Height = 35;

            // Kolonlar
            dgvStudents.Columns.Add("Id", "ID");
            dgvStudents.Columns.Add("StudentNumber", "No");
            dgvStudents.Columns.Add("FullName", "Ad Soyad");
            dgvStudents.Columns.Add("Hours", "Saat");
            dgvStudents.Columns.Add("Practice", "Pratik");
            dgvStudents.Columns.Add("TeamWork", "Takım");
            dgvStudents.Columns.Add("MidTerm", "Vize");
            dgvStudents.Columns.Add("FinalExam", "Final");
            dgvStudents.Columns.Add("Score", "Ort.");
            dgvStudents.Columns.Add("Grade", "Not");

            dgvStudents.Columns["Id"].Visible = false;
            dgvStudents.Columns["StudentNumber"].Width = 100;
            dgvStudents.Columns["Grade"].Width = 60;

            dgvStudents.CellDoubleClick += (s, e) => EditSelectedStudent();

            Panel gridPanel = new Panel();
            gridPanel.Dock = DockStyle.Fill;
            gridPanel.Padding = new Padding(0, 10, 0, 0);
            gridPanel.Controls.Add(dgvStudents);

            tab.Controls.AddRange(new Control[] { gridPanel, searchPanel });
        }

        private void InitializeStatsTab(TabPage tab)
        {
            tab.BackColor = ModernTheme.BackgroundColor;
            tab.Padding = new Padding(20);

            // İstatistik Kartı
            Panel statsPanel = new Panel();
            statsPanel.Dock = DockStyle.Top;
            statsPanel.Height = 140;
            statsPanel.BackColor = ModernTheme.PanelColor;
            statsPanel.Padding = new Padding(15);
            statsPanel.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, statsPanel.ClientRectangle, ModernTheme.PrimaryColor, ButtonBorderStyle.Solid);

            Label lblStats = new Label();
            lblStats.Text = "SINIF GENEL DURUMU";
            lblStats.Dock = DockStyle.Top;
            lblStats.Height = 30;
            lblStats.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblStats.ForeColor = ModernTheme.PrimaryColor;

            txtStats = new TextBox();
            txtStats.Dock = DockStyle.Fill;
            txtStats.Multiline = true;
            txtStats.ScrollBars = ScrollBars.Vertical;
            txtStats.ReadOnly = true;
            txtStats.BackColor = ModernTheme.PanelColor;
            txtStats.BorderStyle = BorderStyle.None;
            txtStats.Font = new Font("Consolas", 11);
            txtStats.ForeColor = Color.White; // Beyaz istatistik yazısı

            statsPanel.Controls.AddRange(new Control[] { txtStats, lblStats });

            // Grafik Paneli
            Panel distributionPanel = new Panel();
            distributionPanel.Dock = DockStyle.Fill;
            distributionPanel.BackColor = ModernTheme.PanelColor;
            distributionPanel.Padding = new Padding(10);

            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 20, BackColor = ModernTheme.BackgroundColor };

            Label lblDistribution = new Label();
            lblDistribution.Text = "BAŞARI GRAFİĞİ";
            lblDistribution.Dock = DockStyle.Top;
            lblDistribution.Height = 40;
            lblDistribution.TextAlign = ContentAlignment.MiddleCenter;
            lblDistribution.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblDistribution.ForeColor = ModernTheme.SecondaryColor;
            lblDistribution.BackColor = ModernTheme.PanelColor;

            pnlGradeBars = new Panel();
            pnlGradeBars.Dock = DockStyle.Fill;
            pnlGradeBars.BackColor = ModernTheme.PanelColor; // Koyu zemin
            pnlGradeBars.Paint += PnlGradeBars_Paint;

            distributionPanel.Controls.Add(pnlGradeBars);
            distributionPanel.Controls.Add(lblDistribution);

            tab.Controls.Add(distributionPanel);
            tab.Controls.Add(spacer);
            tab.Controls.Add(statsPanel);
        }

        private void PnlGradeBars_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            CreateGradeBars(e.Graphics);
        }

        private void LoadStudentsToGrid()
        {
            dgvStudents.Rows.Clear();

            foreach (var student in currentStudents)
            {
                dgvStudents.Rows.Add(
                    student.Id,
                    student.StudentNumber,
                    student.FullName,
                    student.Hours,
                    student.Practice,
                    student.TeamWork,
                    student.MidTerm,
                    student.FinalExam,
                    Math.Round(student.Score, 2),
                    student.Grade
                );
            }

            // Hücre Renklendirme - Yazılar koyu zemin üstünde parlasın
            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (row.Cells["Grade"].Value != null)
                {
                    string grade = row.Cells["Grade"].Value.ToString();
                    Color backColor = ModernTheme.PanelColor;
                    Color foreColor = Color.White;

                    if (grade == "A") foreColor = Color.FromArgb(0, 230, 118); // Neon Yeşil
                    else if (grade == "B") foreColor = Color.FromArgb(41, 182, 246); // Açık Mavi
                    else if (grade == "C") foreColor = Color.FromArgb(255, 238, 88); // Sarı
                    else if (grade == "D") foreColor = Color.FromArgb(255, 167, 38); // Turuncu
                    else if (grade == "F") foreColor = Color.FromArgb(239, 83, 80);  // Kırmızı

                    row.Cells["Grade"].Style.BackColor = backColor;
                    row.Cells["Grade"].Style.ForeColor = foreColor;
                    row.Cells["Grade"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    row.Cells["Grade"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        private void CreateGradeBars(Graphics g)
        {
            var stats = studentManager.GetGradeStatistics();
            var totalStudents = studentManager.GetStudentCount();

            if (stats.Count == 0) return;

            int width = pnlGradeBars.Width - 40;
            int height = pnlGradeBars.Height - 40;
            int barWidth = 80;
            int spacing = 40;

            int totalChartWidth = (stats.Count * barWidth) + ((stats.Count - 1) * spacing);
            int startX = (pnlGradeBars.Width - totalChartWidth) / 2;
            if (startX < 20) startX = 20;

            int baseY = height;

            var orderedStats = stats.OrderBy(s => s.Key).ToList();
            int maxCount = stats.Values.Any() ? stats.Values.Max() : 1;

            for (int i = 0; i < orderedStats.Count; i++)
            {
                var stat = orderedStats[i];
                double percentage = totalStudents > 0 ? (stat.Value * 100.0 / totalStudents) : 0;
                int barHeight = (int)(height * (stat.Value / (double)maxCount));
                if (barHeight < 5) barHeight = 5;

                // Neon Bar Renkleri
                Brush barBrush = new SolidBrush(Color.Gray);
                if (stat.Key == "A") barBrush = new SolidBrush(Color.FromArgb(0, 230, 118));
                else if (stat.Key == "B") barBrush = new SolidBrush(Color.FromArgb(41, 182, 246));
                else if (stat.Key == "C") barBrush = new SolidBrush(Color.FromArgb(255, 238, 88));
                else if (stat.Key == "D") barBrush = new SolidBrush(Color.FromArgb(255, 167, 38));
                else if (stat.Key == "F") barBrush = new SolidBrush(Color.FromArgb(239, 83, 80));

                Rectangle barRect = new Rectangle(startX + i * (barWidth + spacing),
                                                baseY - barHeight,
                                                barWidth,
                                                barHeight);

                g.FillRectangle(barBrush, barRect);
                // Çerçeve yok, flat görünüm

                string countLabel = $"{stat.Value}";
                string gradeLabel = $"{stat.Key}";
                string percLabel = $"%{percentage:F0}";

                Font fontBold = new Font("Segoe UI", 11, FontStyle.Bold);
                Font fontSmall = new Font("Segoe UI", 9);

                // Sayı (Barın üstünde, Beyaz)
                SizeF sizeCount = g.MeasureString(countLabel, fontBold);
                g.DrawString(countLabel, fontBold, Brushes.White,
                    barRect.X + (barWidth - sizeCount.Width) / 2,
                    barRect.Y - sizeCount.Height - 2);

                // Harf (Barın içinde, Siyah - kontrast için)
                SizeF sizeGrade = g.MeasureString(gradeLabel, fontBold);
                g.DrawString(gradeLabel, fontBold, Brushes.Black,
                    barRect.X + (barWidth - sizeGrade.Width) / 2,
                    barRect.Y + 5);

                // Yüzde (Barın altında, Gri)
                g.DrawString(percLabel, fontSmall, Brushes.LightGray,
                    barRect.X + (barWidth - g.MeasureString(percLabel, fontSmall).Width) / 2,
                    baseY + 5);
            }
        }

        // Diğer yardımcı metodlar değişmedi, sadece çağrılıyorlar
        private void SearchStudents(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                currentStudents = studentManager.GetAllStudents();
            else
                currentStudents = studentManager.SearchStudents(searchText);
            LoadStudentsToGrid();
        }

        private void FilterByGrade(string grade)
        {
            if (grade == "Tümü")
                currentStudents = studentManager.GetAllStudents();
            else
                currentStudents = studentManager.GetStudentsByGrade(grade);
            LoadStudentsToGrid();
        }

        private void UpdateStatistics()
        {
            var stats = studentManager.GetGradeStatistics();
            var totalStudents = studentManager.GetStudentCount();
            var allStudents = studentManager.GetAllStudents();
            var averageScore = allStudents.Any() ? allStudents.Average(s => s.Score) : 0;

            string statsText = $"  Toplam Öğrenci : {totalStudents}".PadRight(30) +
                             $"  Sınıf Ortalaması : {Math.Round(averageScore, 2)}\r\n\r\n";
            statsText += "  Detaylı Dağılım:\r\n  --------------------------------\r\n";

            foreach (var stat in stats.OrderBy(s => s.Key))
            {
                double percentage = totalStudents > 0 ? (stat.Value * 100.0 / totalStudents) : 0;
                string bar = new string('|', (int)percentage / 2);
                statsText += $"  {stat.Key} Notu : {stat.Value} Öğrenci (%{percentage:F1})  {bar}\r\n";
            }

            if (txtStats != null) txtStats.Text = statsText;
            if (pnlGradeBars != null) pnlGradeBars.Invalidate();
        }

        private void ShowStudentForm(Student student = null)
        {
            StudentForm studentForm = new StudentForm(student, studentManager);
            if (studentForm.ShowDialog() == DialogResult.OK) RefreshData();
        }

        private void EditSelectedStudent()
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                int studentId = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["Id"].Value);
                ShowStudentForm(studentManager.GetStudentById(studentId));
            }
        }

        private void DeleteSelectedStudent()
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                int studentId = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["Id"].Value);
                if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    studentManager.DeleteStudent(studentId);
                    RefreshData();
                }
            }
        }

        private void RefreshData()
        {
            currentStudents = studentManager.GetAllStudents();
            LoadStudentsToGrid();
            UpdateStatistics();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (pnlGradeBars != null) pnlGradeBars.Invalidate();
        }
    }

    // --- ÖZEL MENU RENDERER (KOYU MOD İÇİN) ---
    public class ModernToolStripRenderer : ToolStripProfessionalRenderer
    {
        public ModernToolStripRenderer() : base(new ModernColorTable()) { }
    }

    public class ModernColorTable : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin => ModernTheme.PanelColor;
        public override Color MenuStripGradientEnd => ModernTheme.PanelColor;
        public override Color MenuItemSelected => ModernTheme.BackgroundColor;
        public override Color MenuItemBorder => Color.Transparent;
        public override Color ToolStripDropDownBackground => ModernTheme.PanelColor;
        public override Color ImageMarginGradientBegin => ModernTheme.PanelColor;
        public override Color ImageMarginGradientMiddle => ModernTheme.PanelColor;
        public override Color ImageMarginGradientEnd => ModernTheme.PanelColor;
        public override Color ToolStripBorder => ModernTheme.PanelColor;
        // Yazı renklerini sistem otomatik ayarlar ama arkaplanları biz koyu yaptık
    }

    // --- ÖĞRENCİ FORM (KOYU MOD) ---
    public class StudentForm : Form
    {
        private Student student;
        private StudentManager studentManager;
        private TextBox txtFirstName, txtLastName, txtStudentNumber;
        private NumericUpDown numHours, numPractice, numTeamWork, numMidTerm, numFinal;
        private Label lblAverage, lblGrade;

        public StudentForm(Student existingStudent, StudentManager manager)
        {
            student = existingStudent;
            studentManager = manager;
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = student == null ? "Yeni Kayıt" : "Düzenle";
            this.Size = new Size(450, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ModernTheme.BackgroundColor; // Koyu zemin
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            TableLayoutPanel mainTable = new TableLayoutPanel();
            mainTable.Dock = DockStyle.Fill;
            mainTable.Padding = new Padding(25);
            mainTable.RowCount = 11;
            mainTable.ColumnCount = 2;
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

            Label headerLabel = new Label();
            headerLabel.Text = student == null ? "ÖĞRENCİ KAYDI" : "BİLGİ GÜNCELLE";
            headerLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            headerLabel.ForeColor = ModernTheme.PrimaryColor; // Neon Yeşil Başlık
            headerLabel.Dock = DockStyle.Top;
            headerLabel.TextAlign = ContentAlignment.MiddleCenter;
            headerLabel.Height = 40;

            CreateControls(mainTable);

            // Butonlar
            Panel pnlButtons = new Panel();
            pnlButtons.Height = 50;
            pnlButtons.Dock = DockStyle.Fill;

            Button btnSave = new Button();
            btnSave.Text = "KAYDET";
            btnSave.DialogResult = DialogResult.OK;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.BackColor = ModernTheme.PrimaryColor;
            btnSave.ForeColor = Color.Black; // Yeşil üstüne siyah daha iyi okunur
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Size = new Size(100, 35);
            btnSave.Location = new Point(0, 5);
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            Button btnCancel = new Button();
            btnCancel.Text = "İPTAL";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.BackColor = ModernTheme.PanelColor;
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Size = new Size(100, 35);
            btnCancel.Location = new Point(110, 5);

            btnSave.Click += (s, e) => SaveStudent();
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnCancel);

            mainTable.Controls.Add(pnlButtons, 1, 10);
            this.Controls.Add(mainTable);
            this.Controls.Add(headerLabel);
            UpdateCalculations();
        }

        private void CreateControls(TableLayoutPanel table)
        {
            AddRow(table, 0, "Öğrenci No:", ref txtStudentNumber);
            AddRow(table, 1, "Ad:", ref txtFirstName);
            AddRow(table, 2, "Soyad:", ref txtLastName);
            AddSeparator(table, 3);
            AddNumericRow(table, 4, "Çalışma Saati:", ref numHours);
            AddNumericRow(table, 5, "Pratik:", ref numPractice);
            AddNumericRow(table, 6, "Takım Çalışması:", ref numTeamWork);
            AddSeparator(table, 7);
            AddNumericRow(table, 8, "Vize (%40):", ref numMidTerm);
            AddNumericRow(table, 9, "Final (%60):", ref numFinal);

            Panel pnlResult = new Panel();
            pnlResult.Dock = DockStyle.Fill;
            pnlResult.BackColor = ModernTheme.PanelColor;
            pnlResult.Padding = new Padding(5);

            lblAverage = new Label { Text = "Ort: 0", Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true, Location = new Point(10, 10), ForeColor = Color.White };
            lblGrade = new Label { Text = "F", Font = new Font("Segoe UI", 14, FontStyle.Bold), AutoSize = true, Location = new Point(100, 5), ForeColor = ModernTheme.DangerColor };

            pnlResult.Controls.Add(lblAverage);
            pnlResult.Controls.Add(lblGrade);

            table.Controls.Add(new Label { Text = "DURUM:", TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.Silver }, 0, 10);
            table.Controls.Add(pnlResult, 1, 10);
        }

        private void AddRow(TableLayoutPanel table, int row, string labelText, ref TextBox textBox)
        {
            table.Controls.Add(new Label { Text = labelText, TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill, ForeColor = Color.Silver }, 0, row);
            textBox = new TextBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle, BackColor = ModernTheme.PanelColor, ForeColor = Color.White };
            table.Controls.Add(textBox, 1, row);
        }

        private void AddNumericRow(TableLayoutPanel table, int row, string labelText, ref NumericUpDown numeric)
        {
            table.Controls.Add(new Label { Text = labelText, TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill, ForeColor = Color.Silver }, 0, row);
            numeric = new NumericUpDown { Minimum = 0, Maximum = 100, DecimalPlaces = 1, Dock = DockStyle.Fill, BackColor = ModernTheme.PanelColor, ForeColor = Color.White };
            numeric.ValueChanged += (s, e) => UpdateCalculations();
            table.Controls.Add(numeric, 1, row);
        }

        private void AddSeparator(TableLayoutPanel table, int row)
        {
            table.Controls.Add(new Panel { Height = 1, BackColor = Color.Gray, Dock = DockStyle.Bottom, Margin = new Padding(0, 5, 0, 5) }, 0, row);
            table.SetColumnSpan(table.GetControlFromPosition(0, row), 2);
        }

        private void UpdateCalculations()
        {
            if (numMidTerm == null || numFinal == null) return;
            double average = ((double)numMidTerm.Value * 0.4) + ((double)numFinal.Value * 0.6);
            if (lblAverage != null) lblAverage.Text = $"Ort: {Math.Round(average, 2)}";

            string grade = average >= 90 ? "A" : average >= 80 ? "B" : average >= 70 ? "C" : average >= 60 ? "D" : "F";

            if (lblGrade != null)
            {
                lblGrade.Text = grade;
                if (grade == "A") lblGrade.ForeColor = Color.FromArgb(0, 230, 118);
                else if (grade == "F") lblGrade.ForeColor = ModernTheme.DangerColor;
                else lblGrade.ForeColor = Color.FromArgb(255, 238, 88);
            }
        }

        private void SaveStudent()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text)) return;
            Student newStudent = new Student
            {
                StudentNumber = txtStudentNumber.Text,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Hours = (double)numHours.Value,
                Practice = (double)numPractice.Value,
                TeamWork = (double)numTeamWork.Value,
                MidTerm = (double)numMidTerm.Value,
                FinalExam = (double)numFinal.Value
            };

            if (student == null) studentManager.AddStudent(newStudent);
            else { newStudent.Id = student.Id; studentManager.UpdateStudent(newStudent); }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}