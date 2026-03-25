namespace Реализация_продукции
    {
    partial class ZayavkiForm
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
            this.IconLbl = new System.Windows.Forms.Label();
            this.IconImg = new System.Windows.Forms.PictureBox();
            this.ZayavkiTable = new System.Windows.Forms.DataGridView();
            this.khlyustov_21_2026DataSet = new Реализация_продукции.Khlyustov_21_2026DataSet();
            this.заявкаBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.заявкаTableAdapter = new Реализация_продукции.Khlyustov_21_2026DataSetTableAdapters.ЗаявкаTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ZayavkiTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.khlyustov_21_2026DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.заявкаBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // IconLbl
            // 
            this.IconLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 20F);
            this.IconLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.IconLbl.Location = new System.Drawing.Point(72, 23);
            this.IconLbl.Name = "IconLbl";
            this.IconLbl.Size = new System.Drawing.Size(216, 36);
            this.IconLbl.TabIndex = 8;
            this.IconLbl.Text = "Заявки партнеров";
            // 
            // IconImg
            // 
            this.IconImg.Image = global::Реализация_продукции.Properties.Resources.Новые_технологии;
            this.IconImg.Location = new System.Drawing.Point(16, 16);
            this.IconImg.Name = "IconImg";
            this.IconImg.Size = new System.Drawing.Size(50, 50);
            this.IconImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.IconImg.TabIndex = 7;
            this.IconImg.TabStop = false;
            // 
            // ZayavkiTable
            // 
            this.ZayavkiTable.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(250)))));
            this.ZayavkiTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ZayavkiTable.Location = new System.Drawing.Point(16, 80);
            this.ZayavkiTable.Name = "ZayavkiTable";
            this.ZayavkiTable.Size = new System.Drawing.Size(944, 376);
            this.ZayavkiTable.TabIndex = 9;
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
            // ZayavkiForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1076, 593);
            this.Controls.Add(this.ZayavkiTable);
            this.Controls.Add(this.IconLbl);
            this.Controls.Add(this.IconImg);
            this.Name = "ZayavkiForm";
            this.Text = "ZayavkiForm";
            this.Load += new System.EventHandler(this.ZayavkiForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ZayavkiTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.khlyustov_21_2026DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.заявкаBindingSource)).EndInit();
            this.ResumeLayout(false);

            }

        #endregion
        private System.Windows.Forms.Label IconLbl;
        private System.Windows.Forms.PictureBox IconImg;
        private System.Windows.Forms.DataGridView ZayavkiTable;
        private Khlyustov_21_2026DataSet khlyustov_21_2026DataSet;
        private System.Windows.Forms.BindingSource заявкаBindingSource;
        private Khlyustov_21_2026DataSetTableAdapters.ЗаявкаTableAdapter заявкаTableAdapter;
        }
    }