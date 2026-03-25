using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Реализация_продукции
    {
    public partial class MainForm : Form
        {
        public MainForm() {
            InitializeComponent();
            }

        private void MainForm_Load(object sender, EventArgs e) {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "khlyustov_21_2026DataSet.Состав_Заявки". При необходимости она может быть перемещена или удалена.
            this.состав_ЗаявкиTableAdapter.Fill(this.khlyustov_21_2026DataSet.Состав_Заявки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "khlyustov_21_2026DataSet.Партнер". При необходимости она может быть перемещена или удалена.
            this.партнерTableAdapter.Fill(this.khlyustov_21_2026DataSet.Партнер);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "khlyustov_21_2026DataSet.Заявка". При необходимости она может быть перемещена или удалена.
            this.заявкаTableAdapter.Fill(this.khlyustov_21_2026DataSet.Заявка);

            }
        }
    }
