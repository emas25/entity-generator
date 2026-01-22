using EntityGenerator.DataModel;
using EntityGenerator.Exceptions;
using EntityGenerator.Logic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CSharp;
using Oracle.ManagedDataAccess.Client;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EntityGenerator
{
    public partial class Form1 : Form
    {
        private const string TABLE_NAME_PREFIX = "Table(\"";
        private const string PROPERTY_NAME_STRING = "propertyName";
        private const string COLUMN_NAME_STRING = "columnName";

        private Database database;
        private TableMapper tableMapper;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tableMapper = new TableMapper();
            if (!string.IsNullOrEmpty(Properties.Settings.Default.PersistencePath))
            {
                projectFolderPathTextBox.Text = Properties.Settings.Default.PersistencePath;
                mappingsUpdaterWorker.RunWorkerAsync(projectFolderPathTextBox.Text);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            OnFinish();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            string userName = this.userNameTextBox.Text;
            string password = this.passwordTextBox.Text;

            loginWorker.RunWorkerAsync(new UserCredentials()
            {
                UserName = userName,
                Password = password
            });
        }

        private void OnFinish()
        {
            if (database != null)
            {
                database.Dispose();
            }
            if (!string.IsNullOrEmpty(projectFolderPathTextBox.Text))
            {
                Properties.Settings.Default.PersistencePath = projectFolderPathTextBox.Text;
                Properties.Settings.Default.Save();
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void tablesList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var tableName = tablesList.SelectedValue.ToString();
            if (string.IsNullOrEmpty(tableName))
            {
                columnsGrid.DataSource = null;
                return;
            }

            using (var cmd = database.connection.CreateCommand())
            {
                cmd.CommandText = "select COLUMN_NAME, DATA_TYPE, DATA_LENGTH, DATA_PRECISION, DATA_SCALE, NULLABLE from USER_TAB_COLS where TABLE_NAME = :tableName order by COLUMN_NAME";
                cmd.Parameters.Add("tableName", tableName);
                var reader = cmd.ExecuteReader();
                reader.SuppressGetDecimalInvalidCastException = true;
                if (reader.HasRows)
                {
                    List<TableColumn> columns = new List<TableColumn>();
                    while (reader.Read())
                    {
                        TableColumn column = new TableColumn();

                        column.DbName = (string)reader["COLUMN_NAME"];
                        column.PropertyName = tableMapper.GetMostUsedPropertyName(tableName, column.DbName) ?? column.DbName;

                        var dataType = (string)reader["DATA_TYPE"];
                        var dataLength = reader.IsDBNull(2) ? (decimal?)null : (decimal?)reader["DATA_LENGTH"];
                        column.DataLength = dataLength;

                        var dataPrecision = reader.IsDBNull(3) ? (decimal?)null : (decimal?)reader["DATA_PRECISION"];
                        var dataScale = reader.IsDBNull(4) ? (decimal?)null : (decimal?)reader["DATA_SCALE"];
                        column.Nullable = (string)reader["NULLABLE"] == "Y";

                        switch (dataType)
                        {
                            case "VARCHAR2":
                            case "CHAR":
                                column.DataType = $"{dataType}({dataLength})";
                                column.PropertyType = "string";
                                break;
                            case "NUMBER":
                                column.DataType = dataPrecision.HasValue || dataScale.HasValue ? $"{dataType}({dataPrecision},{dataScale})" : dataType;
                                if (!dataPrecision.HasValue && !dataScale.HasValue || (dataScale ?? 0) != 0)
                                {
                                    column.PropertyType = "decimal";
                                }
                                else if ((dataPrecision ?? 10) >= 10)
                                {
                                    column.PropertyType = "long";
                                }
                                else
                                {
                                    column.PropertyType = "int";
                                }
                                column.PropertyType = column.Nullable ? $"{column.PropertyType}?" : column.PropertyType;
                                break;
                            case "DATE":
                                column.DataType = dataType;
                                column.PropertyType = column.Nullable ? "DateTimeOffset?" : "DateTimeOffset";
                                break;
                            default:
                                column.DataType = dataType;
                                column.PropertyType = "string";
                                break;
                        }

                        columns.Add(column);
                    }

                    columnsGrid.DataSource = columns;
                }
            }
        }

        private void selectProjectFolderImg_Click(object sender, EventArgs e)
        {
            folderBrowserDialog.RootFolder = Environment.SpecialFolder.MyComputer;
            if (!string.IsNullOrEmpty(projectFolderPathTextBox.Text) && Directory.Exists(projectFolderPathTextBox.Text))
            {
                folderBrowserDialog.SelectedPath = projectFolderPathTextBox.Text;
            }
            var result = folderBrowserDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                projectFolderPathTextBox.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void generateButton_Click(object sender, EventArgs e)
        {
            var selectedColumnsIndexes = columnsGrid.SelectedRows.Cast<DataGridViewRow>().Select(x => x.Index);
            if (!selectedColumnsIndexes.Any())
            {
                ShowError("Nie wybrano kolumn do zmapowania");
                return;
            }
            if (string.IsNullOrEmpty(entityNameTextBox.Text))
            {
                ShowError("Nie określono nazwy entity");
                return;
            }
            if (!Directory.Exists(projectFolderPathTextBox.Text))
            {
                ShowError($"Nie istnieje katalog \"{projectFolderPathTextBox.Text}\"");
                return;
            }

            var subDirecotries = Directory.GetDirectories(projectFolderPathTextBox.Text, "*", SearchOption.TopDirectoryOnly)
                .Select(path => path.Substring(path.LastIndexOf('\\') + 1)).ToList();
            var entitiesDirName = subDirecotries.FirstOrDefault(dirName => dirName.StartsWith("Entit"));
            var mappingsDirName = subDirecotries.FirstOrDefault(dirName => dirName.StartsWith("Oracle"));
            if (string.IsNullOrEmpty(entitiesDirName))
            {
                ShowError("Nie udało się określić katalogu entities");
                return;
            }
            if (string.IsNullOrEmpty(mappingsDirName))
            {
                ShowError("Nie udało się określić katalogu mapowań");
                return;
            }

            var entityName = entityNameTextBox.Text;
            var entityNameSpace = $"{projectFolderPathTextBox.Text.Substring(projectFolderPathTextBox.Text.LastIndexOf("\\") + 1)}.{entitiesDirName}";
            var mappingNameSpace = $"{projectFolderPathTextBox.Text.Substring(projectFolderPathTextBox.Text.LastIndexOf("\\") + 1)}.{mappingsDirName}";

            var selectedColumns = selectedColumnsIndexes.Select(index => (TableColumn)columnsGrid.Rows[index].DataBoundItem);

            using (StreamWriter entityWriter = File.CreateText($"{projectFolderPathTextBox.Text}\\{entitiesDirName}\\{entityName}.cs"))
            {
                using (StreamWriter mappingWriter = File.CreateText($"{projectFolderPathTextBox.Text}\\{mappingsDirName}\\{entityName}Mapping.cs"))
                {
                    int tabLevel = 0;
                    WriteLine("using System;", tabLevel, entityWriter);
                    WriteLine("", tabLevel, entityWriter);
                    WriteLine($"namespace {entityNameSpace}", tabLevel, entityWriter);
                    WriteLine("{", tabLevel, entityWriter);

                    WriteLine("using FluentNHibernate.Mapping;", tabLevel, mappingWriter);
                    WriteLine($"using {entityNameSpace};", tabLevel, mappingWriter);
                    WriteLine("", tabLevel, mappingWriter);
                    WriteLine($"namespace {mappingNameSpace}", tabLevel, mappingWriter);
                    WriteLine("{", tabLevel, mappingWriter);

                    tabLevel++;
                    WriteComment($"TABLE: {tablesList.SelectedValue.ToString()}", tabLevel, entityWriter);
                    WriteLine($"public class {entityName}", tabLevel, entityWriter);
                    WriteLine("{", tabLevel, entityWriter);

                    WriteLine($"public class {entityName}Mapping : ClassMap<{entityName}>", tabLevel, mappingWriter);
                    WriteLine("{", tabLevel, mappingWriter);

                    tabLevel++;
                    bool isFirstColumn = true;
                    foreach (var column in selectedColumns)
                    {
                        WriteProperty(column, isFirstColumn, tabLevel, entityWriter);
                        isFirstColumn = false;
                    }

                    WriteLine($"public {entityName}Mapping()", tabLevel, mappingWriter);
                    WriteLine("{", tabLevel, mappingWriter);

                    tabLevel++;
                    WriteLine($"Table(\"{tablesList.SelectedValue.ToString()}\");", tabLevel, mappingWriter);
                    WriteLine("", tabLevel, mappingWriter);

                    isFirstColumn = true;
                    foreach (var column in selectedColumns)
                    {
                        WritePropertyMapping(column, isFirstColumn, tabLevel, mappingWriter);
                        isFirstColumn = false;
                    }

                    tabLevel--;
                    WriteLine("}", tabLevel, mappingWriter);

                    tabLevel--;
                    WriteLine("}", tabLevel, entityWriter);
                    WriteLine("}", tabLevel, mappingWriter);

                    tabLevel--;
                    WriteLine("}", tabLevel, entityWriter);
                    WriteLine("}", tabLevel, mappingWriter);
                }
            }

            /*using (var reader = File.OpenText($"{projectFolderPathTextBox.Text}\\{mappingsDirName}\\{entityName}Mapping.cs"))
            {
                var text = reader.ReadToEnd();
                CompilerParameters parameters = new CompilerParameters()
                {
                    GenerateExecutable = false,
                    GenerateInMemory = true
                };

                var provider = new CSharpCodeProvider();
                CompilerResults results = provider.CompileAssemblyFromSource(parameters, text);

                if (results.Errors.HasErrors)
                {
                    foreach (var error in results.Errors)
                        ShowError(error.ToString());
                    return;
                }

                var assembly = results.CompiledAssembly;
                var types = assembly.GetTypes();

                foreach (Type type in types)
                {
                    var name = type.Name;
                    var properties = type.GetProperties();
                }
            }*/
        }

        public string FormatCode(string csCode)
        {
            var tree = CSharpSyntaxTree.ParseText(csCode);
            var root = tree.GetRoot().NormalizeWhitespace("\t", false);
            var ret = root.ToFullString();
            return ret;
        }

        public void WriteLine(string value, int tabLevel, StreamWriter sw)
        {
            sw.WriteLine($"{string.Empty.PadLeft(tabLevel, '\t')}{value}");
        }

        public void WriteProperty(TableColumn column, bool firstProperty, int tabLevel, StreamWriter sw)
        {
            if (!firstProperty)
                sw.WriteLine();
            WriteComment($"{column.DbName} {column.DataType}{(!column.Nullable ? " NOT NULL" : string.Empty)}", tabLevel, sw);
            WriteLine($"public virtual {column.PropertyType} {column.PropertyName} {{ get; set; }}", tabLevel, sw);
        }

        public void WritePropertyMapping(TableColumn column, bool firstProperty, int tabLevel, StreamWriter sw)
        {
            if (!firstProperty) 
                sw.WriteLine();
            WriteLine($"Map(x => x.{column.PropertyName}, \"{column.DbName}\")", tabLevel, sw);
            WriteLine($"{(!column.Nullable ? ".Not" : string.Empty)}.Nullable()", tabLevel + 1, sw);
            if (column.PropertyType.ToLower().Equals("string") && column.DataLength.HasValue)
            {
                WriteLine($".Length({column.DataLength});", tabLevel + 1, sw);
            }
            else
            {
                sw.Write(";");
            }
        }

        public void WriteComment(string comment, int commentLevel, StreamWriter sw)
        {
            sw.WriteLine($"{string.Empty.PadLeft(commentLevel, '\t')}/// <summary>");
            sw.WriteLine($"{string.Empty.PadLeft(commentLevel, '\t')}/// {comment}");
            sw.WriteLine($"{string.Empty.PadLeft(commentLevel, '\t')}/// </summary>");
        }

        public static string[] SplitWithoutValueInQuotationMarks(string text, string separator)
        {
            Regex regx = new Regex($"{separator}(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

            return regx.Split(text);
        }

        private void mappingsUpdaterWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            tableMapper.RefreshTablesMappings((string)e.Argument);
        }

        private void columnsGrid_DataSourceChanged(object sender, EventArgs e)
        {
            var rows = columnsGrid.Rows;
            for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
            {
                //var col = rows[rowIndex];
                //DataGridViewComboBoxCell cell = (DataGridViewComboBoxCell)col.Cells[6];
                //cell.DataSource = new List<object>() { new { Text = "Tesst" } };

                //cell.ValueMember = "Text";
                //cell.DisplayMember = "Text";
                //var col = rows[rowIndex];
                //DataGridViewTextBoxCell cell = (DataGridViewTextBoxCell)col.Cells[6];

            }
        }

        private void loginWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                database = new Database();
                database.Connect((UserCredentials)e.Argument);

                var tables = database.LoadTables();
                e.Result = tables;
            }
            catch (UserException ex)
            {
                ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                ShowError("Wystąpił błąd podczas połączenia i pobrania listy dostępnych tabel");
                ShowError(ex.Message);
            }
        }

        private void loginWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            userNameTextBox.Enabled = false;
            passwordTextBox.Enabled = false;
            loginButton.Enabled = false;

            tablesList.DataSource = e.Result;

            tablesList.Enabled = true;
        }

        private void columnsGrid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            /*if (columnsGrid.CurrentCell.ColumnIndex == 6)
            {
                ComboBox combo = e.Control as ComboBox;

                

                if (combo == null)
                    return;

                combo.DropDownStyle = ComboBoxStyle.DropDown;
                object nulla = new{ Text = "" };
                //combo.AutoCompleteMode = AutoCompleteMode.Suggest;
                
                //combo.DataBindings.Add(new Binding("Text", nulla, "Text"));
                
                

                combo.SelectedIndexChanged -=
            new EventHandler(ComboBox_SelectedIndexChanged);

                // Add the event handler. 
                combo.SelectedIndexChanged +=
                    new EventHandler(ComboBox_SelectedIndexChanged);
            }*/
            if (columnsGrid.CurrentCell.ColumnIndex == 6)
            {
                TextBox combo = e.Control as TextBox;



                if (combo == null)
                    return;

                var source = new AutoCompleteStringCollection();
                source.AddRange(new string[] { "Test1", "Test2" });
                combo.AutoCompleteCustomSource = source;
                combo.AutoCompleteMode = AutoCompleteMode.Suggest;
                combo.AutoCompleteSource = AutoCompleteSource.CustomSource;
            }
        }
        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //((ComboBox)sender).BackColor = (Color)((ComboBox)sender).SelectedItem;
        }

        private void columnsGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            var message = e.Exception.Message;
            var val = columnsGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            var t = 5;
            if (message.Contains("DataGridViewComboBoxCell"))
            {
                e.ThrowException = false;
            }
        }
    }
}
