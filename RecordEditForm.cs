using System;
using System.Drawing;
using System.Windows.Forms;

namespace DutyJournal
{
    public class RecordEditForm : Form
    {
        private TextBox txtDate, txtClass, txtZone, txtResp, txtNotes;
        private ComboBox cmbDone;
        public DutyRecord Record { get; private set; }

        public RecordEditForm() : this(null) { }

        public RecordEditForm(DutyRecord existing)
        {
            this.Text = existing == null ? "Добавить запись о дежурстве" : "Редактировать запись";
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int y = 20;
            txtDate = AddField("Дата (дд.мм.гггг):", ref y, 150, 220, existing?.Date);
            txtClass = AddField("Класс (например, 7А):", ref y, 150, 220, existing?.ClassName);
            txtZone = AddField("Зона дежурства:", ref y, 150, 220, existing?.DutyZone);
            txtResp = AddField("Ответственный:", ref y, 150, 220, existing?.Responsible);

            // Выпадающий список для отметки о выполнении
            var lblDone = new Label { Text = "Выполнено:", Location = new Point(10, y + 3), AutoSize = true };
            cmbDone = new ComboBox
            {
                Location = new Point(165, y),
                Size = new Size(220, 20),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDone.Items.AddRange(new object[] { "Да", "Нет", "Частично" });
            cmbDone.SelectedItem = existing?.IsCompleted ?? "Нет";
            this.Controls.Add(lblDone);
            this.Controls.Add(cmbDone);
            y += 35;

            txtNotes = AddField("Примечания:", ref y, 150, 220, existing?.Notes);

            var btnOk = new Button { Text = "ОК", DialogResult = DialogResult.None, Location = new Point(120, y + 10), Size = new Size(80, 30) };
            var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Location = new Point(220, y + 10), Size = new Size(80, 30) };
            btnOk.Click += BtnOk_Click;

            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
            this.CancelButton = btnCancel;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                MessageBox.Show("Дата дежурства обязательна для заполнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDate.Focus();
                return;
            }

            DateTime parsedDate;
            if (!DateTime.TryParse(txtDate.Text.Trim(), out parsedDate))
            {
                MessageBox.Show("Некорректный формат даты. Используйте формат дд.мм.гггг.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDate.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClass.Text))
            {
                MessageBox.Show("Класс обязателен для заполнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClass.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtZone.Text))
            {
                MessageBox.Show("Зона дежурства обязательна для заполнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtZone.Focus();
                return;
            }

            Record = new DutyRecord
            {
                Date = parsedDate.ToString("dd.MM.yyyy"),
                ClassName = txtClass.Text.Trim(),
                DutyZone = txtZone.Text.Trim(),
                Responsible = txtResp.Text.Trim(),
                IsCompleted = cmbDone.SelectedItem?.ToString() ?? "Нет",
                Notes = txtNotes.Text.Trim()
            };
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private TextBox AddField(string label, ref int y, int labelWidth, int inputWidth, string value)
        {
            var lbl = new Label { Text = label, Location = new Point(10, y + 3), AutoSize = true };
            var txt = new TextBox { Location = new Point(labelWidth + 15, y), Size = new Size(inputWidth, 20), Text = value ?? "" };
            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            y += 35;
            return txt;
        }
    }
}