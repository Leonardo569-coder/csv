using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace csv
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "CSV files|*.csv|All files|*.*";
            if (ofd.ShowDialog() != DialogResult.OK) return;
            try
            {
                lblStatus.Text = "Cargando...";
                var delim = cmbDelimiter.SelectedItem?.ToString() ?? ",";
                var dt = CsvProcessor.ReadToDataTable(ofd.FileName, Encoding.UTF8, delim[0], '"', chkHeader.Checked);
                dgv.DataSource = dt;
                var types = CsvProcessor.InferColumnTypes(dt);
                lblStatus.Text = $"Filas: {dt.Rows.Count}, columnas: {dt.Columns.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Error";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!(dgv.DataSource is DataTable dt))
            {
                MessageBox.Show("No hay datos para guardar.");
                return;
            }
            using var sfd = new SaveFileDialog();
            sfd.Filter = "CSV files|*.csv|All files|*.*";
            if (sfd.ShowDialog() != DialogResult.OK) return;
            var delim = cmbDelimiter.SelectedItem?.ToString() ?? ",";
            using var sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8);
            CsvProcessor.WriteCsv(sw, dt, delim[0]);
            lblStatus.Text = "Guardado";
        }

        private void btnDetect_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "CSV files|*.csv|All files|*.*";
            if (ofd.ShowDialog() != DialogResult.OK) return;
            try
            {
                var d = CsvProcessor.DetectDelimiter(ofd.FileName, Encoding.UTF8);
                MessageBox.Show($"Delimitador detectado: '{d}'", "Detectado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbDelimiter.SelectedItem = d;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            var dt = new DataTable();
            dt.Columns.Add("Id");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Fecha");
            for (int i = 1; i <= 10; i++) dt.Rows.Add(i, "Elemento " + i, DateTime.Today.AddDays(i).ToString("o"));
            dgv.DataSource = dt;
            lblStatus.Text = "Ejemplo generado";
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "CSV files|*.csv|All files|*.*";
            if (ofd.ShowDialog() != DialogResult.OK) return;
            var delim = cmbDelimiter.SelectedItem?.ToString() ?? ",";
            var errors = CsvProcessor.ValidateCsv(ofd.FileName, Encoding.UTF8, delim[0]);
            if (errors.Count == 0) MessageBox.Show("Archivo válido", "Validación");
            else MessageBox.Show(string.Join("\n", errors), "Errores");
        }

        private async void btnParseAsync_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "CSV files|*.csv|All files|*.*";
            if (ofd.ShowDialog() != DialogResult.OK) return;
            var delim = cmbDelimiter.SelectedItem?.ToString() ?? ",";
            var progress = new Progress<int>(v => { lblStatus.Text = $"Leídas: {v}"; });
            try
            {
                var dt = await CsvProcessor.ReadToDataTableAsync(ofd.FileName, Encoding.UTF8, delim[0], '"', chkHeader.Checked, progress);
                dgv.DataSource = dt;
                lblStatus.Text = $"Cargado async: {dt.Rows.Count} filas";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                lblStatus.Text = "Error async";
            }
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (dgv.DataSource is DataTable dt)
            {
                var row = dt.NewRow();
                dt.Rows.Add(row);
            }
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow != null && dgv.DataSource is DataTable dt)
            {
                dt.Rows.RemoveAt(dgv.CurrentRow.Index);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!(dgv.DataSource is DataTable dt)) return;
            // Export selected columns (example: first two)
            var cols = dt.Columns.Cast<DataColumn>().Take(2).ToArray();
            using var sfd = new SaveFileDialog();
            sfd.Filter = "CSV files|*.csv|All files|*.*";
            if (sfd.ShowDialog() != DialogResult.OK) return;
            using var sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8);
            // header
            sw.WriteLine(string.Join(',', cols.Select(c => c.ColumnName)));
            foreach (DataRow r in dt.Rows)
            {
                sw.WriteLine(string.Join(',', cols.Select(c => CsvProcessor.QuoteIfNeeded(Convert.ToString(r[c]) ?? string.Empty, ',', '"'))));
            }
            lblStatus.Text = "Exportado";
        }
    }
}
