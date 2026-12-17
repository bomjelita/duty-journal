using System;
using System.Drawing;
using System.Windows.Forms;

namespace DutyJournal
{
    public partial class MainForm : Form
    {
        private DataGridView dataGridView;
        private Button btnAdd, btnEdit, btnDelete, btnSearch, btnRefresh;
        private TextBox txtSearch;

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
            LoadData();
        }

        private void MainForm_Load(object sender, EventArgs e) { }

        private void SetupUI()
        {
            this.Text = "Журнал дежурств — МКОУ Зубковская СОШ";
            this.Size = new Size(1050, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            dataGridView = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(1010, 450),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoGenerateColumns = false
            };

            // Настройка колонок
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Дата", DataPropertyName = "Date" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { Name = "colClass", HeaderText = "Класс", DataPropertyName = "ClassName" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { Name = "colZone", HeaderText = "Зона дежурства", DataPropertyName = "DutyZone" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { Name = "colResp", HeaderText = "Ответственный", DataPropertyName = "Responsible" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDone", HeaderText = "Выполнено", DataPropertyName = "IsCompleted" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNotes", HeaderText = "Примечания", DataPropertyName = "Notes" });

            btnAdd = new Button { Text = "Добавить", Location = new Point(10, 10), Size = new Size(110, 30) };
            btnEdit = new Button { Text = "Редактировать", Location = new Point(130, 10), Size = new Size(120, 30) };
            btnDelete = new Button { Text = "Удалить", Location = new Point(260, 10), Size = new Size(100, 30) };
            btnRefresh = new Button { Text = "Обновить", Location = new Point(370, 10), Size = new Size(100, 30) };

            txtSearch = new TextBox { Location = new Point(480, 13), Size = new Size(350, 20) };
            btnSearch = new Button { Text = "Поиск", Location = new Point(840, 10), Size = new Size(100, 30) };

            // Настройка якорей (Anchor)
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // События
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();
            btnSearch.Click += BtnSearch_Click;

            this.Controls.Add(dataGridView);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
        }

        private void LoadData()
        {
            var records = DutyLogic.GetAllRecords();
            dataGridView.DataSource = null;
            dataGridView.DataSource = records;

            if (records.Count == 0)
            {
                MessageBox.Show("Журнал пуст. Добавьте первую запись о дежурстве, нажав кнопку 'Добавить'.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new RecordEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DutyLogic.AddRecord(form.Record);
                        LoadData();
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            int index = dataGridView.CurrentRow.Index;
            var records = DutyLogic.GetAllRecords();
            if (index < 0 || index >= records.Count) return;

            using (var form = new RecordEditForm(records[index]))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DutyLogic.UpdateRecord(index, form.Record);
                        LoadData();
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DutyLogic.DeleteRecord(dataGridView.CurrentRow.Index);
                LoadData();
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(query)) { LoadData(); return; }

            dataGridView.DataSource = null;
            dataGridView.DataSource = DutyLogic.SearchRecords(query);
        }
    }
}