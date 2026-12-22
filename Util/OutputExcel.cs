using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace StandardAddress_API.Util
{
    public class OutputExcel
    {
        internal static SortedDictionary<int, object[]> ReadImportRows(FileStream stream)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            bool isOpenXml = stream.ReadByte() == 'P' && stream.ReadByte() == 'K';
            stream.Position = 0;

            // Preserve explicit XLSX rows and column positions. ExcelDataReader pads rows to the sheet's width.
            var widths = isOpenXml ? ReadOpenXmlRowWidths(stream.Name) : null;
            var rows = new SortedDictionary<int, object[]>();
            using var sheet = ExcelReaderFactory.CreateReader(stream, new ExcelReaderConfiguration { LeaveOpen = true });
            while (sheet.Read())
            {
                int index = sheet.Depth;
                int width;
                if (widths != null)
                {
                    if (!widths.TryGetValue(index, out width)) continue;
                }
                else
                {
                    width = sheet.FieldCount;
                    while (width > 0 && sheet.IsDBNull(width - 1)) width--;
                    if (width == 0) continue;
                }

                var values = new object[width];
                for (int column = 0; column < Math.Min(width, sheet.FieldCount); column++)
                    values[column] = sheet.GetValue(column);
                rows.Add(index, values);
            }
            return rows;
        }

        private static Dictionary<int, int> ReadOpenXmlRowWidths(string fileName)
        {
            using var document = SpreadsheetDocument.Open(fileName, false);
            var workbook = document.WorkbookPart;
            var worksheet = workbook?.Workbook.Sheets?.Elements<Sheet>()
                .Where(sheet => sheet.Id != null)
                .Select(sheet => workbook.GetPartById(sheet.Id.Value)).OfType<WorksheetPart>().FirstOrDefault();
            if (worksheet == null) throw new InvalidDataException("Excel 檔案沒有工作表。");

            using var reader = OpenXmlReader.Create(worksheet);
            var widths = new Dictionary<int, int>();
            int index = -1;
            while (reader.Read())
            {
                if (!reader.IsStartElement || reader.ElementType != typeof(Row)) continue;

                var row = (Row)reader.LoadCurrentElement();
                index = row.RowIndex == null ? index + 1 : checked((int)row.RowIndex.Value - 1);
                int column = 0;
                int width = 1;
                foreach (var cell in row.Elements<Cell>())
                {
                    column = cell.CellReference?.Value is string reference ? GetColumnNumber(reference) : column + 1;
                    width = Math.Max(width, column);
                }
                widths[index] = width;
            }
            return widths;
        }

        private static int GetColumnNumber(string reference)
        {
            int column = 0;
            foreach (char letter in reference.TakeWhile(char.IsAsciiLetterUpper))
            {
                column = column * 26 + letter - 'A' + 1;
                if (column > 16384) throw new InvalidDataException("Excel 欄位超出工作表範圍。");
            }
            return column;
        }

        internal static void Write(Stream stream, DataTable table, string sheetName)
        {
            using var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook);
            var workbook = document.AddWorkbookPart();
            workbook.Workbook = new Workbook();
            var worksheet = workbook.AddNewPart<WorksheetPart>();
            workbook.Workbook.AppendChild(new Sheets()).Append(new Sheet
            {
                Id = workbook.GetIdOfPart(worksheet),
                SheetId = 1U,
                Name = string.IsNullOrEmpty(sheetName) ? "Sheet0" : sheetName
            });

            using var writer = OpenXmlWriter.Create(worksheet);
            writer.WriteStartElement(new Worksheet());
            writer.WriteStartElement(new SheetData());
            writer.WriteElement(new Row(table.Columns.Cast<DataColumn>().Select(column => TextCell(column.ColumnName))));
            foreach (DataRow row in table.Rows)
                writer.WriteElement(new Row(row.ItemArray.Select(value => TextCell(Convert.ToString(value) ?? ""))));
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        private static Cell TextCell(string text)
        {
            // Preserve literal Excel escape sequences and encode controls that XML cannot represent.
            text = Regex.Replace(text, "_(?=x[0-9a-fA-F]{4}_)", "_x005F_");
            if (text.Any(character => !XmlConvert.IsXmlChar(character)))
            {
                var escaped = new StringBuilder(text.Length);
                foreach (var rune in text.EnumerateRunes())
                {
                    if (!rune.IsBmp || XmlConvert.IsXmlChar((char)rune.Value))
                        escaped.Append(rune);
                    else
                        escaped.Append($"_x{rune.Value:X4}_");
                }
                text = escaped.ToString();
            }
            return new Cell(new InlineString(new Text(text) { Space = SpaceProcessingModeValues.Preserve }))
            {
                DataType = CellValues.InlineString
            };
        }
    }
}
