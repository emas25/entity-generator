using System.Collections.Generic;
using System.Windows.Forms;

namespace EntityGenerator
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.userNameTextBox = new System.Windows.Forms.TextBox();
            this.loginButton = new System.Windows.Forms.Button();
            this.tablesList = new System.Windows.Forms.ComboBox();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.ownerLabel = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.tableLabel = new System.Windows.Forms.Label();
            this.columnsGrid = new System.Windows.Forms.DataGridView();
            this.tableColumnBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.IsSelected = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.DbName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nullable = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.PropertyType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.panel1 = new System.Windows.Forms.Panel();
            this.selectProjectFolderImg = new System.Windows.Forms.PictureBox();
            this.projectFolderPathTextBox = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.generateButton = new System.Windows.Forms.Button();
            this.entityNameTextBox = new System.Windows.Forms.TextBox();
            this.projectDirPathLabel = new System.Windows.Forms.Label();
            this.entityNameLabel = new System.Windows.Forms.Label();
            this.codeTextBox = new System.Windows.Forms.TextBox();
            this.mappingsUpdaterWorker = new System.ComponentModel.BackgroundWorker();
            this.loginWorker = new System.ComponentModel.BackgroundWorker();
            this.isSelectedDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dbNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nullableDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.propertyTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewComboBoxColumn1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.isSelectedDataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dbNameDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataTypeDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataLengthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nullableDataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.propertyTypeDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PropertyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.columnsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableColumnBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.selectProjectFolderImg)).BeginInit();
            this.SuspendLayout();
            // 
            // userNameTextBox
            // 
            this.userNameTextBox.Location = new System.Drawing.Point(25, 23);
            this.userNameTextBox.Name = "userNameTextBox";
            this.userNameTextBox.Size = new System.Drawing.Size(135, 22);
            this.userNameTextBox.TabIndex = 0;
            this.userNameTextBox.Text = "ri_owner";
            // 
            // loginButton
            // 
            this.loginButton.Location = new System.Drawing.Point(122, 51);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(90, 23);
            this.loginButton.TabIndex = 2;
            this.loginButton.Text = "Login";
            this.loginButton.UseVisualStyleBackColor = true;
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // tablesList
            // 
            this.tablesList.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.tablesList.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.tablesList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tablesList.Enabled = false;
            this.tablesList.FormattingEnabled = true;
            this.tablesList.Location = new System.Drawing.Point(25, 92);
            this.tablesList.Name = "tablesList";
            this.tablesList.Size = new System.Drawing.Size(307, 24);
            this.tablesList.TabIndex = 3;
            this.tablesList.SelectionChangeCommitted += new System.EventHandler(this.tablesList_SelectionChangeCommitted);
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.Location = new System.Drawing.Point(184, 23);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.Size = new System.Drawing.Size(148, 22);
            this.passwordTextBox.TabIndex = 1;
            this.passwordTextBox.Text = "ri_test";
            // 
            // ownerLabel
            // 
            this.ownerLabel.AutoSize = true;
            this.ownerLabel.Location = new System.Drawing.Point(22, 4);
            this.ownerLabel.Name = "ownerLabel";
            this.ownerLabel.Size = new System.Drawing.Size(45, 16);
            this.ownerLabel.TabIndex = 4;
            this.ownerLabel.Text = "Owner";
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Location = new System.Drawing.Point(181, 4);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(67, 16);
            this.passwordLabel.TabIndex = 5;
            this.passwordLabel.Text = "Password";
            // 
            // tableLabel
            // 
            this.tableLabel.AutoSize = true;
            this.tableLabel.Location = new System.Drawing.Point(23, 73);
            this.tableLabel.Name = "tableLabel";
            this.tableLabel.Size = new System.Drawing.Size(43, 16);
            this.tableLabel.TabIndex = 6;
            this.tableLabel.Text = "Table";
            // 
            // columnsGrid
            // 
            this.columnsGrid.AllowUserToAddRows = false;
            this.columnsGrid.AllowUserToDeleteRows = false;
            this.columnsGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.columnsGrid.AutoGenerateColumns = false;
            this.columnsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.columnsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.columnsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.isSelectedDataGridViewCheckBoxColumn1,
            this.dbNameDataGridViewTextBoxColumn1,
            this.dataTypeDataGridViewTextBoxColumn1,
            this.dataLengthDataGridViewTextBoxColumn,
            this.nullableDataGridViewCheckBoxColumn1,
            this.propertyTypeDataGridViewTextBoxColumn1,
            this.PropertyName});
            this.columnsGrid.DataSource = this.tableColumnBindingSource;
            this.columnsGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.columnsGrid.Location = new System.Drawing.Point(26, 156);
            this.columnsGrid.Name = "columnsGrid";
            this.columnsGrid.RowHeadersWidth = 51;
            this.columnsGrid.RowTemplate.Height = 24;
            this.columnsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.columnsGrid.Size = new System.Drawing.Size(1144, 267);
            this.columnsGrid.TabIndex = 7;
            this.columnsGrid.DataSourceChanged += new System.EventHandler(this.columnsGrid_DataSourceChanged);
            this.columnsGrid.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.columnsGrid_DataError);
            this.columnsGrid.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.columnsGrid_EditingControlShowing);
            // 
            // tableColumnBindingSource
            // 
            this.tableColumnBindingSource.DataSource = typeof(EntityGenerator.DataModel.TableColumn);
            // 
            // IsSelected
            // 
            this.IsSelected.DataPropertyName = "IsSelected";
            this.IsSelected.HeaderText = "IsSelected";
            this.IsSelected.MinimumWidth = 6;
            this.IsSelected.Name = "IsSelected";
            this.IsSelected.Width = 125;
            // 
            // DbName
            // 
            this.DbName.DataPropertyName = "DbName";
            this.DbName.HeaderText = "DbName";
            this.DbName.MinimumWidth = 6;
            this.DbName.Name = "DbName";
            this.DbName.ReadOnly = true;
            this.DbName.Width = 125;
            // 
            // DataType
            // 
            this.DataType.DataPropertyName = "DataType";
            this.DataType.HeaderText = "DataType";
            this.DataType.MinimumWidth = 6;
            this.DataType.Name = "DataType";
            this.DataType.ReadOnly = true;
            this.DataType.Width = 125;
            // 
            // Nullable
            // 
            this.Nullable.DataPropertyName = "Nullable";
            this.Nullable.HeaderText = "Nullable";
            this.Nullable.MinimumWidth = 6;
            this.Nullable.Name = "Nullable";
            this.Nullable.ReadOnly = true;
            this.Nullable.Width = 125;
            // 
            // PropertyType
            // 
            this.PropertyType.DataPropertyName = "PropertyType";
            this.PropertyType.HeaderText = "PropertyType";
            this.PropertyType.MinimumWidth = 6;
            this.PropertyType.Name = "PropertyType";
            this.PropertyType.Width = 125;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.selectProjectFolderImg);
            this.panel1.Controls.Add(this.projectFolderPathTextBox);
            this.panel1.Location = new System.Drawing.Point(357, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(613, 31);
            this.panel1.TabIndex = 8;
            // 
            // selectProjectFolderImg
            // 
            this.selectProjectFolderImg.Cursor = System.Windows.Forms.Cursors.Hand;
            this.selectProjectFolderImg.Image = global::EntityGenerator.Properties.Resources.open_folder_icon;
            this.selectProjectFolderImg.Location = new System.Drawing.Point(582, 2);
            this.selectProjectFolderImg.Name = "selectProjectFolderImg";
            this.selectProjectFolderImg.Size = new System.Drawing.Size(26, 23);
            this.selectProjectFolderImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.selectProjectFolderImg.TabIndex = 1;
            this.selectProjectFolderImg.TabStop = false;
            this.selectProjectFolderImg.Click += new System.EventHandler(this.selectProjectFolderImg_Click);
            // 
            // projectFolderPathTextBox
            // 
            this.projectFolderPathTextBox.Location = new System.Drawing.Point(3, 3);
            this.projectFolderPathTextBox.Name = "projectFolderPathTextBox";
            this.projectFolderPathTextBox.Size = new System.Drawing.Size(582, 22);
            this.projectFolderPathTextBox.TabIndex = 0;
            this.projectFolderPathTextBox.Text = "C:\\Esk+\\backend\\src\\Nexus.Pulpit.Anamnesis.Persistence";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // generateButton
            // 
            this.generateButton.Location = new System.Drawing.Point(603, 113);
            this.generateButton.Name = "generateButton";
            this.generateButton.Size = new System.Drawing.Size(75, 23);
            this.generateButton.TabIndex = 9;
            this.generateButton.Text = "Generate";
            this.generateButton.UseVisualStyleBackColor = true;
            this.generateButton.Click += new System.EventHandler(this.generateButton_Click);
            // 
            // entityNameTextBox
            // 
            this.entityNameTextBox.Location = new System.Drawing.Point(357, 78);
            this.entityNameTextBox.Name = "entityNameTextBox";
            this.entityNameTextBox.Size = new System.Drawing.Size(318, 22);
            this.entityNameTextBox.TabIndex = 10;
            // 
            // projectDirPathLabel
            // 
            this.projectDirPathLabel.AutoSize = true;
            this.projectDirPathLabel.Location = new System.Drawing.Point(357, 4);
            this.projectDirPathLabel.Name = "projectDirPathLabel";
            this.projectDirPathLabel.Size = new System.Drawing.Size(127, 16);
            this.projectDirPathLabel.TabIndex = 11;
            this.projectDirPathLabel.Text = "Katalog Persistence";
            // 
            // entityNameLabel
            // 
            this.entityNameLabel.AutoSize = true;
            this.entityNameLabel.Location = new System.Drawing.Point(357, 59);
            this.entityNameLabel.Name = "entityNameLabel";
            this.entityNameLabel.Size = new System.Drawing.Size(79, 16);
            this.entityNameLabel.TabIndex = 12;
            this.entityNameLabel.Text = "Entity Name";
            // 
            // codeTextBox
            // 
            this.codeTextBox.Location = new System.Drawing.Point(740, 78);
            this.codeTextBox.Name = "codeTextBox";
            this.codeTextBox.Size = new System.Drawing.Size(187, 22);
            this.codeTextBox.TabIndex = 13;
            // 
            // mappingsUpdaterWorker
            // 
            this.mappingsUpdaterWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.mappingsUpdaterWorker_DoWork);
            // 
            // loginWorker
            // 
            this.loginWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.loginWorker_DoWork);
            this.loginWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.loginWorker_RunWorkerCompleted);
            // 
            // isSelectedDataGridViewCheckBoxColumn
            // 
            this.isSelectedDataGridViewCheckBoxColumn.DataPropertyName = "IsSelected";
            this.isSelectedDataGridViewCheckBoxColumn.HeaderText = "IsSelected";
            this.isSelectedDataGridViewCheckBoxColumn.MinimumWidth = 6;
            this.isSelectedDataGridViewCheckBoxColumn.Name = "isSelectedDataGridViewCheckBoxColumn";
            this.isSelectedDataGridViewCheckBoxColumn.Width = 218;
            // 
            // dbNameDataGridViewTextBoxColumn
            // 
            this.dbNameDataGridViewTextBoxColumn.DataPropertyName = "DbName";
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dbNameDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.dbNameDataGridViewTextBoxColumn.HeaderText = "DbName";
            this.dbNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dbNameDataGridViewTextBoxColumn.Name = "dbNameDataGridViewTextBoxColumn";
            this.dbNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.dbNameDataGridViewTextBoxColumn.Width = 218;
            // 
            // dataTypeDataGridViewTextBoxColumn
            // 
            this.dataTypeDataGridViewTextBoxColumn.DataPropertyName = "DataType";
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataTypeDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataTypeDataGridViewTextBoxColumn.HeaderText = "DataType";
            this.dataTypeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dataTypeDataGridViewTextBoxColumn.Name = "dataTypeDataGridViewTextBoxColumn";
            this.dataTypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.dataTypeDataGridViewTextBoxColumn.Width = 219;
            // 
            // nullableDataGridViewCheckBoxColumn
            // 
            this.nullableDataGridViewCheckBoxColumn.DataPropertyName = "Nullable";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle3.NullValue = false;
            this.nullableDataGridViewCheckBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.nullableDataGridViewCheckBoxColumn.HeaderText = "Nullable";
            this.nullableDataGridViewCheckBoxColumn.MinimumWidth = 6;
            this.nullableDataGridViewCheckBoxColumn.Name = "nullableDataGridViewCheckBoxColumn";
            this.nullableDataGridViewCheckBoxColumn.ReadOnly = true;
            this.nullableDataGridViewCheckBoxColumn.Width = 218;
            // 
            // propertyTypeDataGridViewTextBoxColumn
            // 
            this.propertyTypeDataGridViewTextBoxColumn.DataPropertyName = "PropertyType";
            this.propertyTypeDataGridViewTextBoxColumn.HeaderText = "PropertyType";
            this.propertyTypeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.propertyTypeDataGridViewTextBoxColumn.Name = "propertyTypeDataGridViewTextBoxColumn";
            this.propertyTypeDataGridViewTextBoxColumn.Width = 218;
            // 
            // dataGridViewComboBoxColumn1
            // 
            this.dataGridViewComboBoxColumn1.DataPropertyName = "PropertyName";
            this.dataGridViewComboBoxColumn1.HeaderText = "PropertyName";
            this.dataGridViewComboBoxColumn1.MinimumWidth = 6;
            this.dataGridViewComboBoxColumn1.Name = "dataGridViewComboBoxColumn1";
            this.dataGridViewComboBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewComboBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewComboBoxColumn1.Width = 1091;
            // 
            // isSelectedDataGridViewCheckBoxColumn1
            // 
            this.isSelectedDataGridViewCheckBoxColumn1.DataPropertyName = "IsSelected";
            this.isSelectedDataGridViewCheckBoxColumn1.HeaderText = "IsSelected";
            this.isSelectedDataGridViewCheckBoxColumn1.MinimumWidth = 6;
            this.isSelectedDataGridViewCheckBoxColumn1.Name = "isSelectedDataGridViewCheckBoxColumn1";
            // 
            // dbNameDataGridViewTextBoxColumn1
            // 
            this.dbNameDataGridViewTextBoxColumn1.DataPropertyName = "DbName";
            this.dbNameDataGridViewTextBoxColumn1.HeaderText = "DbName";
            this.dbNameDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dbNameDataGridViewTextBoxColumn1.Name = "dbNameDataGridViewTextBoxColumn1";
            // 
            // dataTypeDataGridViewTextBoxColumn1
            // 
            this.dataTypeDataGridViewTextBoxColumn1.DataPropertyName = "DataType";
            this.dataTypeDataGridViewTextBoxColumn1.HeaderText = "DataType";
            this.dataTypeDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataTypeDataGridViewTextBoxColumn1.Name = "dataTypeDataGridViewTextBoxColumn1";
            // 
            // dataLengthDataGridViewTextBoxColumn
            // 
            this.dataLengthDataGridViewTextBoxColumn.DataPropertyName = "DataLength";
            this.dataLengthDataGridViewTextBoxColumn.HeaderText = "DataLength";
            this.dataLengthDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dataLengthDataGridViewTextBoxColumn.Name = "dataLengthDataGridViewTextBoxColumn";
            // 
            // nullableDataGridViewCheckBoxColumn1
            // 
            this.nullableDataGridViewCheckBoxColumn1.DataPropertyName = "Nullable";
            this.nullableDataGridViewCheckBoxColumn1.HeaderText = "Nullable";
            this.nullableDataGridViewCheckBoxColumn1.MinimumWidth = 6;
            this.nullableDataGridViewCheckBoxColumn1.Name = "nullableDataGridViewCheckBoxColumn1";
            // 
            // propertyTypeDataGridViewTextBoxColumn1
            // 
            this.propertyTypeDataGridViewTextBoxColumn1.DataPropertyName = "PropertyType";
            this.propertyTypeDataGridViewTextBoxColumn1.HeaderText = "PropertyType";
            this.propertyTypeDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.propertyTypeDataGridViewTextBoxColumn1.Name = "propertyTypeDataGridViewTextBoxColumn1";
            // 
            // PropertyName
            // 
            this.PropertyName.DataPropertyName = "PropertyName";
            this.PropertyName.HeaderText = "PropertyName";
            this.PropertyName.MinimumWidth = 6;
            this.PropertyName.Name = "PropertyName";
            this.PropertyName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            var source = new AutoCompleteStringCollection();
            source.AddRange(new string[] { "Test1", "Test2" });
            //var combo = this.PropertyName.CellTemplate.;
            //combo.AutoCompleteCustomSource = source;
            //combo.AutoCompleteMode = AutoCompleteMode.Suggest;
            //combo.AutoCompleteSource = AutoCompleteSource.CustomSource;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 450);
            this.Controls.Add(this.codeTextBox);
            this.Controls.Add(this.entityNameLabel);
            this.Controls.Add(this.projectDirPathLabel);
            this.Controls.Add(this.entityNameTextBox);
            this.Controls.Add(this.generateButton);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.columnsGrid);
            this.Controls.Add(this.tableLabel);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.ownerLabel);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.tablesList);
            this.Controls.Add(this.loginButton);
            this.Controls.Add(this.userNameTextBox);
            this.MinimumSize = new System.Drawing.Size(1200, 497);
            this.Name = "Form1";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.columnsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableColumnBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.selectProjectFolderImg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox userNameTextBox;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.ComboBox tablesList;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.Label ownerLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.Label tableLabel;
        private System.Windows.Forms.DataGridView columnsGrid;
        private System.Windows.Forms.BindingSource tableColumnBindingSource;
        private System.Windows.Forms.DataGridViewCheckBoxColumn IsSelected;
        private System.Windows.Forms.DataGridViewTextBoxColumn DbName;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataType;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Nullable;
        private System.Windows.Forms.DataGridViewTextBoxColumn PropertyType;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox selectProjectFolderImg;
        private System.Windows.Forms.TextBox projectFolderPathTextBox;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button generateButton;
        private System.Windows.Forms.TextBox entityNameTextBox;
        private System.Windows.Forms.Label projectDirPathLabel;
        private System.Windows.Forms.Label entityNameLabel;
        private System.Windows.Forms.TextBox codeTextBox;
        private System.ComponentModel.BackgroundWorker mappingsUpdaterWorker;
        private System.ComponentModel.BackgroundWorker loginWorker;
        private System.Windows.Forms.DataGridViewCheckBoxColumn isSelectedDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dbNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn nullableDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn propertyTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn isSelectedDataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dbNameDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataTypeDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataLengthDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn nullableDataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn propertyTypeDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn PropertyName;
    }
}

