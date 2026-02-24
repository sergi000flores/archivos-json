using System.IO;
using System.Text.Json;
using System.Data;

namespace archivos_json
{
    public class Pago
    {
        public string Fecha { get; set; }
        public string FormaPago { get; set; }
        public string Moneda { get; set; }
        public string Monto { get; set; }
        public string RFC { get; set; }
        public string IdDocumento { get; set; }
        public string MontoPagado { get; set; }
    }
    public partial class Form1 : Form
    {
        DataTable tabla;
        string rutaActual = "";
        List<Pago> lista = new List<Pago>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tabla = new DataTable();

            tabla.Columns.Add("Fecha");
            tabla.Columns.Add("FormaPago");
            tabla.Columns.Add("Moneda");
            tabla.Columns.Add("Monto");
            tabla.Columns.Add("RFC");
            tabla.Columns.Add("IdDocumento");
            tabla.Columns.Add("MontoPagado");

            dataGridView1.DataSource = tabla;
        }
        private void BtnCrearjson_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "JSON (*.json)|*.json";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            rutaActual = sfd.FileName;

            File.WriteAllText(rutaActual, "[]");

            MessageBox.Show("JSON creado");
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (rutaActual == "") return;

            if (File.Exists(rutaActual))
            {
                string json = File.ReadAllText(rutaActual);
                lista = JsonSerializer.Deserialize<List<Pago>>(json) ?? new List<Pago>();
            }

            Pago p = new Pago()
            {
                Fecha = txtboxfecha.Text,
                FormaPago = txtboxformapago.Text,
                Moneda = txtboxMoneda.Text,
                Monto = txtboxmonto.Text,
                RFC = txtboxRFC.Text,
                IdDocumento = txtbodID.Text,
                MontoPagado = txtboxmontopagado.Text
            };

            lista.Add(p);

            string nuevoJson = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaActual, nuevoJson);

            CargarJSON();
        }

        void CargarJSON()
        {
            if (rutaActual == "") return;

            tabla.Rows.Clear();

            string json = File.ReadAllText(rutaActual);
            lista = JsonSerializer.Deserialize<List<Pago>>(json) ?? new List<Pago>();

            foreach (var p in lista)
            {
                tabla.Rows.Add(p.Fecha, p.FormaPago, p.Moneda, p.Monto, p.RFC, p.IdDocumento, p.MontoPagado);
            }
        }

        private void btnCargarJSON_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "JSON (*.json)|*.json";

            if (ofd.ShowDialog() != DialogResult.OK) return;

            rutaActual = ofd.FileName;
            CargarJSON();
        }
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int i = dataGridView1.CurrentRow.Index;

            lista[i].Fecha = txtboxfecha.Text;
            lista[i].FormaPago = txtboxformapago.Text;
            lista[i].Moneda = txtboxMoneda.Text;
            lista[i].Monto = txtboxmonto.Text;
            lista[i].RFC = txtboxRFC.Text;
            lista[i].IdDocumento = txtbodID.Text;
            lista[i].MontoPagado = txtboxmontopagado.Text;

            GuardarJSON();
            CargarJSON();
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            lista.RemoveAt(dataGridView1.CurrentRow.Index);

            GuardarJSON();
            CargarJSON();
        }
        void GuardarJSON()
        {
            string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaActual, json);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (!fila.IsNewRow && fila.Cells[0].Value != null)
                {
                    if (fila.Cells[0].Value.ToString().ToLower().Contains(txtboxbuscar.Text.ToLower()))
                    {
                        fila.Selected = true;
                        dataGridView1.CurrentCell = fila.Cells[0];
                        return;
                    }
                }
            }

            MessageBox.Show("No encontrado");
        }








    }
}
