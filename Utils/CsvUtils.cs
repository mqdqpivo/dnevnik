using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace dnevnik.Utils
{
    public static class CsvUtils
    {
        public static void ExportDataTableToCsv(DataTable table, string filePath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                // Header
                var headers = table.Columns.Cast<DataColumn>().Select(c => Escape(c.ColumnName));
                writer.WriteLine(string.Join(",", headers));

                // Rows
                foreach (DataRow row in table.Rows)
                {
                    var cells = table.Columns.Cast<DataColumn>()
                        .Select(c => Escape(row[c] == DBNull.Value ? string.Empty : Convert.ToString(row[c]) ?? string.Empty));
                    writer.WriteLine(string.Join(",", cells));
                }
            }
        }

        public static DataTable ImportCsvToDataTable(string filePath)
        {
            var table = new DataTable();
            using (var reader = new StreamReader(filePath, Encoding.UTF8))
            {
                if (reader.EndOfStream) return table;
                var headerLine = reader.ReadLine() ?? string.Empty;
                var headers = ParseCsvLine(headerLine);
                foreach (var h in headers)
                {
                    table.Columns.Add(h);
                }

                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    if (line == null) break;
                    var values = ParseCsvLine(line);
                    var row = table.NewRow();
                    for (int i = 0; i < headers.Length && i < values.Length; i++)
                    {
                        row[i] = values[i];
                    }
                    table.Rows.Add(row);
                }
            }
            return table;
        }

        private static string Escape(string value)
        {
            if (value.Contains('"')) value = value.Replace("\"", "\"\"");
            if (value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
            {
                value = "\"" + value + "\"";
            }
            return value;
        }

        private static string[] ParseCsvLine(string line)
        {
            var result = new System.Collections.Generic.List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            sb.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
                else
                {
                    if (c == ',')
                    {
                        result.Add(sb.ToString());
                        sb.Clear();
                    }
                    else if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
            }
            result.Add(sb.ToString());
            return result.ToArray();
        }
    }
}




