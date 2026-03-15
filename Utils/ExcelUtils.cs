using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace dnevnik.Utils
{
	public static class ExcelUtils
	{
		public static void ExportDataTableToExcelXml(DataTable table, string filePath, string worksheetName = "Sheet1")
		{
			Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
			var sb = new StringBuilder();
			sb.Append("<?xml version=\"1.0\"?>");
			sb.Append("<?mso-application progid=\"Excel.Sheet\"?>");
			sb.Append("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:html=\"http://www.w3.org/TR/REC-html40\">");
			sb.Append($"<Worksheet ss:Name=\"{EscapeXml(worksheetName)}\"><Table>");

			// Header
			sb.Append("<Row>");
			foreach (DataColumn col in table.Columns)
			{
				sb.Append($"<Cell><Data ss:Type=\"String\">{EscapeXml(col.ColumnName)}</Data></Cell>");
			}
			sb.Append("</Row>");

			// Rows
			foreach (DataRow row in table.Rows)
			{
				sb.Append("<Row>");
				foreach (DataColumn col in table.Columns)
				{
					var val = row[col];
					if (val == DBNull.Value)
					{
						sb.Append("<Cell><Data ss:Type=\"String\"></Data></Cell>");
					}
					else if (val is DateTime dt)
					{
						sb.Append($"<Cell><Data ss:Type=\"DateTime\">{dt:yyyy-MM-ddTHH:mm:ss}</Data></Cell>");
					}
					else if (IsNumeric(val))
					{
						sb.Append($"<Cell><Data ss:Type=\"Number\">{Convert.ToString(val, System.Globalization.CultureInfo.InvariantCulture)}</Data></Cell>");
					}
					else
					{
						sb.Append($"<Cell><Data ss:Type=\"String\">{EscapeXml(Convert.ToString(val) ?? string.Empty)}</Data></Cell>");
					}
				}
				sb.Append("</Row>");
			}

			sb.Append("</Table></Worksheet></Workbook>");
			File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
		}

		private static bool IsNumeric(object val)
		{
			return val is sbyte || val is byte || val is short || val is ushort || val is int || val is uint || val is long || val is ulong || val is float || val is double || val is decimal;
		}

		private static string EscapeXml(string s)
		{
			return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;");
		}
	}
}


