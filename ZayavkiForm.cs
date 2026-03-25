using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Реализация_продукции
    {
    public partial class ZayavkiForm : Form
        {
        public ZayavkiForm() {
            InitializeComponent();
            LoadData();
            }

        private void ZayavkiForm_Load(object sender, EventArgs e) {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "khlyustov_21_2026DataSet.Заявка". При необходимости она может быть перемещена или удалена.
            this.заявкаTableAdapter.Fill(this.khlyustov_21_2026DataSet.Заявка);

            }
        public void LoadData() {
            string connectionString = "Data Source=0-206-21\\SQLEXPRESS;Initial Catalog=Khlyustov_21_2026;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
            string query = @"SELECT p.Наименование_партнера AS [Партнер], pr.Наименование_продукции AS [Продукция], sz.Количество_продукции AS [Количество] From Заявка z Join Партнер p ON z.ID_партнера = p.ID_партнера Join Состав_Заявки sz on z.ID_заявки = sz.ID_заявки Join Продукция pr ON sz.ID_продукции = pr.ID_продукции";
            using (SqlConnection connection = new SqlConnection(connectionString))
                {
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);
                ZayavkiTable.DataSource = table;
                }
            }
        }
    }
