namespace Реализация_продукции
    {
    partial class MainForm
        {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null))
                {
                components.Dispose();
                }
            base.Dispose(disposing);
            }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.IconLbl = new System.Windows.Forms.Label();
            this.IconImg = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.AuthBtn = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.ButtonGroup = new System.Windows.Forms.GroupBox();
            this.khlyustov_21_2026DataSet = new Реализация_продукции.Khlyustov_21_2026DataSet();
            this.заявкаBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.заявкаTableAdapter = new Реализация_продукции.Khlyustov_21_2026DataSetTableAdapters.ЗаявкаTableAdapter();
            this.партнерBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.партнерTableAdapter = new Реализация_продукции.Khlyustov_21_2026DataSetTableAdapters.ПартнерTableAdapter();
            this.составЗаявкиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.состав_ЗаявкиTableAdapter = new Реализация_продукции.Khlyustov_21_2026DataSetTableAdapters.Состав_ЗаявкиTableAdapter();
            this.партнерBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.типпартнераDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.наименованиепартнераDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.директорDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.электроннаяпочтапартнераDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.телефонпартнераDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.юридическийадреспартнераDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.иННDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.рейтингDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.ButtonGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.khlyustov_21_2026DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.заявкаBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.составЗаявкиBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // IconLbl
            // 
            this.IconLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 20F);
            this.IconLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.IconLbl.Location = new System.Drawing.Point(72, 23);
            this.IconLbl.Name = "IconLbl";
            this.IconLbl.Size = new System.Drawing.Size(128, 36);
            this.IconLbl.TabIndex = 6;
            this.IconLbl.Text = "Партнеры";
            // 
            // IconImg
            // 
            this.IconImg.Image = global::Реализация_продукции.Properties.Resources.Новые_технологии;
            this.IconImg.Location = new System.Drawing.Point(16, 16);
            this.IconImg.Name = "IconImg";
            this.IconImg.Size = new System.Drawing.Size(50, 50);
            this.IconImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.IconImg.TabIndex = 5;
            this.IconImg.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(250)))));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.типпартнераDataGridViewTextBoxColumn,
            this.наименованиепартнераDataGridViewTextBoxColumn,
            this.директорDataGridViewTextBoxColumn,
            this.электроннаяпочтапартнераDataGridViewTextBoxColumn,
            this.телефонпартнераDataGridViewTextBoxColumn,
            this.юридическийадреспартнераDataGridViewTextBoxColumn,
            this.иННDataGridViewTextBoxColumn,
            this.рейтингDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.партнерBindingSource1;
            this.dataGridView1.Location = new System.Drawing.Point(16, 80);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(944, 376);
            this.dataGridView1.TabIndex = 7;
            // 
            // AuthBtn
            // 
            this.AuthBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.AuthBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.AuthBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.AuthBtn.ForeColor = System.Drawing.Color.White;
            this.AuthBtn.Location = new System.Drawing.Point(8, 16);
            this.AuthBtn.Name = "AuthBtn";
            this.AuthBtn.Size = new System.Drawing.Size(200, 36);
            this.AuthBtn.TabIndex = 8;
            this.AuthBtn.Text = "Добавить";
            this.AuthBtn.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(8, 64);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 36);
            this.button1.TabIndex = 9;
            this.button1.Text = "Удалить";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(8, 160);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(200, 36);
            this.button2.TabIndex = 10;
            this.button2.Text = "Обновить";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(8, 112);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(200, 36);
            this.button3.TabIndex = 11;
            this.button3.Text = "Сохранить";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // ButtonGroup
            // 
            this.ButtonGroup.Controls.Add(this.AuthBtn);
            this.ButtonGroup.Controls.Add(this.button2);
            this.ButtonGroup.Controls.Add(this.button3);
            this.ButtonGroup.Controls.Add(this.button1);
            this.ButtonGroup.Location = new System.Drawing.Point(976, 72);
            this.ButtonGroup.Name = "ButtonGroup";
            this.ButtonGroup.Size = new System.Drawing.Size(216, 216);
            this.ButtonGroup.TabIndex = 12;
            this.ButtonGroup.TabStop = false;
            this.ButtonGroup.Text = "Действия";
            // 
            // khlyustov_21_2026DataSet
            // 
            this.khlyustov_21_2026DataSet.DataSetName = "Khlyustov_21_2026DataSet";
            this.khlyustov_21_2026DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // заявкаBindingSource
            // 
            this.заявкаBindingSource.DataMember = "Заявка";
            this.заявкаBindingSource.DataSource = this.khlyustov_21_2026DataSet;
            // 
            // заявкаTableAdapter
            // 
            this.заявкаTableAdapter.ClearBeforeFill = true;
            // 
            // партнерBindingSource
            // 
            this.партнерBindingSource.DataMember = "Партнер";
            this.партнерBindingSource.DataSource = this.khlyustov_21_2026DataSet;
            // 
            // партнерTableAdapter
            // 
            this.партнерTableAdapter.ClearBeforeFill = true;
            // 
            // составЗаявкиBindingSource
            // 
            this.составЗаявкиBindingSource.DataMember = "Состав_Заявки";
            this.составЗаявкиBindingSource.DataSource = this.khlyustov_21_2026DataSet;
            // 
            // состав_ЗаявкиTableAdapter
            // 
            this.состав_ЗаявкиTableAdapter.ClearBeforeFill = true;
            // 
            // партнерBindingSource1
            // 
            this.партнерBindingSource1.DataMember = "Партнер";
            this.партнерBindingSource1.DataSource = this.khlyustov_21_2026DataSet;
            // 
            // типпартнераDataGridViewTextBoxColumn
            // 
            this.типпартнераDataGridViewTextBoxColumn.DataPropertyName = "Тип_партнера";
            this.типпартнераDataGridViewTextBoxColumn.HeaderText = "Тип_партнера";
            this.типпартнераDataGridViewTextBoxColumn.Name = "типпартнераDataGridViewTextBoxColumn";
            // 
            // наименованиепартнераDataGridViewTextBoxColumn
            // 
            this.наименованиепартнераDataGridViewTextBoxColumn.DataPropertyName = "Наименование_партнера";
            this.наименованиепартнераDataGridViewTextBoxColumn.HeaderText = "Наименование_партнера";
            this.наименованиепартнераDataGridViewTextBoxColumn.Name = "наименованиепартнераDataGridViewTextBoxColumn";
            // 
            // директорDataGridViewTextBoxColumn
            // 
            this.директорDataGridViewTextBoxColumn.DataPropertyName = "Директор";
            this.директорDataGridViewTextBoxColumn.HeaderText = "Директор";
            this.директорDataGridViewTextBoxColumn.Name = "директорDataGridViewTextBoxColumn";
            // 
            // электроннаяпочтапартнераDataGridViewTextBoxColumn
            // 
            this.электроннаяпочтапартнераDataGridViewTextBoxColumn.DataPropertyName = "Электронная_почта_партнера";
            this.электроннаяпочтапартнераDataGridViewTextBoxColumn.HeaderText = "Электронная_почта_партнера";
            this.электроннаяпочтапартнераDataGridViewTextBoxColumn.Name = "электроннаяпочтапартнераDataGridViewTextBoxColumn";
            // 
            // телефонпартнераDataGridViewTextBoxColumn
            // 
            this.телефонпартнераDataGridViewTextBoxColumn.DataPropertyName = "Телефон_партнера";
            this.телефонпартнераDataGridViewTextBoxColumn.HeaderText = "Телефон_партнера";
            this.телефонпартнераDataGridViewTextBoxColumn.Name = "телефонпартнераDataGridViewTextBoxColumn";
            // 
            // юридическийадреспартнераDataGridViewTextBoxColumn
            // 
            this.юридическийадреспартнераDataGridViewTextBoxColumn.DataPropertyName = "Юридический_адрес_партнера";
            this.юридическийадреспартнераDataGridViewTextBoxColumn.HeaderText = "Юридический_адрес_партнера";
            this.юридическийадреспартнераDataGridViewTextBoxColumn.Name = "юридическийадреспартнераDataGridViewTextBoxColumn";
            // 
            // иННDataGridViewTextBoxColumn
            // 
            this.иННDataGridViewTextBoxColumn.DataPropertyName = "ИНН";
            this.иННDataGridViewTextBoxColumn.HeaderText = "ИНН";
            this.иННDataGridViewTextBoxColumn.Name = "иННDataGridViewTextBoxColumn";
            // 
            // рейтингDataGridViewTextBoxColumn
            // 
            this.рейтингDataGridViewTextBoxColumn.DataPropertyName = "Рейтинг";
            this.рейтингDataGridViewTextBoxColumn.HeaderText = "Рейтинг";
            this.рейтингDataGridViewTextBoxColumn.Name = "рейтингDataGridViewTextBoxColumn";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1208, 505);
            this.Controls.Add(this.ButtonGroup);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.IconLbl);
            this.Controls.Add(this.IconImg);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Новые технологии";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ButtonGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.khlyustov_21_2026DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.заявкаBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.составЗаявкиBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource1)).EndInit();
            this.ResumeLayout(false);

            }

        #endregion
        private System.Windows.Forms.Label IconLbl;
        private System.Windows.Forms.PictureBox IconImg;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button AuthBtn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.GroupBox ButtonGroup;
        private Khlyustov_21_2026DataSet khlyustov_21_2026DataSet;
        private System.Windows.Forms.BindingSource заявкаBindingSource;
        private Khlyustov_21_2026DataSetTableAdapters.ЗаявкаTableAdapter заявкаTableAdapter;
        private System.Windows.Forms.BindingSource партнерBindingSource;
        private Khlyustov_21_2026DataSetTableAdapters.ПартнерTableAdapter партнерTableAdapter;
        private System.Windows.Forms.BindingSource составЗаявкиBindingSource;
        private Khlyustov_21_2026DataSetTableAdapters.Состав_ЗаявкиTableAdapter состав_ЗаявкиTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn типпартнераDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn наименованиепартнераDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn директорDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn электроннаяпочтапартнераDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn телефонпартнераDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn юридическийадреспартнераDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn иННDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn рейтингDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource партнерBindingSource1;
        }
    }