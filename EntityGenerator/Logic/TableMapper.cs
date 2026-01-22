using EntityGenerator.Exceptions;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace EntityGenerator.Logic
{
    public class TableMapper
    {
        private const string TABLE_NAME_PREFIX = "Table(\"";
        private const string PROPERTY_NAME_STRING = "propertyName";
        private const string COLUMN_NAME_STRING = "columnName";

        private readonly Regex MAPPING_EXPRESSION_REGEX = new Regex("(Map|Id)[(]", RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace);
        private readonly Regex PROPERTY_REGEX = new Regex($"(Map|Id)[(][a-zA-Z]+(\\s)*=>(\\s)*[a-zA-Z]+[.](?<{PROPERTY_NAME_STRING}>[a-zA-Z0-9]+)(,(\\s)*\"(?<{COLUMN_NAME_STRING}>[a-zA-Z0-9_]+)\")?[)]", RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace);
        private readonly Regex COLUMN_REGEX = new Regex($"Column[(](\\s)*\"(?<{COLUMN_NAME_STRING}>[a-zA-Z0-9_]+)\"[)]", RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace);

        private Dictionary<string, Dictionary<string, Dictionary<string, int>>> tablesMappings = new Dictionary<string, Dictionary<string, Dictionary<string, int>>>();

        public void RefreshTablesMappings(string currentProjectPath)
        {
            if (string.IsNullOrEmpty(currentProjectPath) || !Directory.Exists(currentProjectPath))
                throw new UserException("Nie określono ścieżki projektu lub ścieżka jest niepoprawna");

            var currentProjectDirectoryInfo = new DirectoryInfo(currentProjectPath);
            var mappingDirectories = currentProjectDirectoryInfo.Parent.GetDirectories("*Oracle", SearchOption.AllDirectories);
            var mappingFiles = mappingDirectories.Select(x => x.GetFiles()).SelectMany(x => x);
            foreach (var mappingFile in mappingFiles)
            {
                TryLoadTableMapping(mappingFile);
            }
        }

        public string GetMostUsedPropertyName(string tableName, string columnName)
        {
            if (tablesMappings.ContainsKey(tableName) && tablesMappings[tableName].ContainsKey(columnName))
            {
                var stats = tablesMappings[tableName];
                var maxCount = tablesMappings[tableName][columnName].Max(x => x.Value);
                return tablesMappings[tableName][columnName].First(x => x.Value == maxCount).Key;
            }

            return null;
        }

        private void TryLoadTableMapping(FileInfo mappingFile)
        {
            using (var reader = mappingFile.OpenText())
            {
                var text = reader.ReadToEnd();
                var tableNameIndex = text.IndexOf(TABLE_NAME_PREFIX);
                if (tableNameIndex == -1)
                {
                    return;
                }
                tableNameIndex += TABLE_NAME_PREFIX.Length;

                var tableName = text.Substring(tableNameIndex, text.IndexOf("\"", tableNameIndex) - tableNameIndex)?.ToUpper();
                if (string.IsNullOrEmpty(tableName))
                    return;

                List<string> mappingExpressions = new List<string>();
                var matches = MAPPING_EXPRESSION_REGEX.Matches(text).Cast<Match>();
                foreach (var match in matches)
                {
                    int? endSemicolonIndex = null;
                    var currentIndex = match.Index;
                    bool skipVerifying = false;
                    while (!endSemicolonIndex.HasValue && currentIndex < text.Length)
                    {
                        if (text[currentIndex] == '"' && !skipVerifying)
                            skipVerifying = true;
                        else if (skipVerifying && text[currentIndex] == '"' && text[currentIndex - 1] != '\\')
                            skipVerifying = false;

                        if (!skipVerifying && text[currentIndex] == ';' && text[currentIndex - 1] == ')')
                            endSemicolonIndex = currentIndex;

                        currentIndex++;
                    }
                    if (endSemicolonIndex.HasValue)
                    {
                        var mappingExpression = text.Substring(match.Index, endSemicolonIndex.Value - match.Index + 1);
                        mappingExpressions.Add(mappingExpression);
                    }
                }

                foreach (var mappingExpression in mappingExpressions)
                {
                    var res = PROPERTY_REGEX.Match(mappingExpression);
                    if (res.Success)
                    {
                        var propertyName = res.Groups[PROPERTY_NAME_STRING].Value;
                        string columnName;
                        if (!res.Groups[COLUMN_NAME_STRING].Success)
                        {
                            var columnMatch = COLUMN_REGEX.Match(mappingExpression);
                            columnName = columnMatch.Groups[COLUMN_NAME_STRING].Value;
                        }
                        else
                        {
                            columnName = res.Groups[COLUMN_NAME_STRING].Value;
                        }
                        columnName = columnName?.ToUpper();

                        if (!string.IsNullOrEmpty(propertyName) && !string.IsNullOrEmpty(columnName))
                        {
                            AddTableMappingInfo(tableName, propertyName, columnName);
                        }
                    }
                }
            }
        }

        private void AddTableMappingInfo(string tableName, string propertyName, string columnName)
        {
            var mappedPropertyName = propertyName;
            if (propertyName.ToLower() == "id")
            {
                mappedPropertyName = "Id";
            }

            if (!tablesMappings.ContainsKey(tableName))
            {
                tablesMappings.Add(tableName, new Dictionary<string, Dictionary<string, int>>());
            }
            if (!tablesMappings[tableName].ContainsKey(columnName))
            {
                tablesMappings[tableName].Add(columnName, new Dictionary<string, int>());
            }
            if (!tablesMappings[tableName][columnName].ContainsKey(mappedPropertyName))
            {
                tablesMappings[tableName][columnName].Add(mappedPropertyName, 0);
            }
            tablesMappings[tableName][columnName][mappedPropertyName]++;
        }
    }
}
