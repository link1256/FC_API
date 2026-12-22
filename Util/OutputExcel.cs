using Cadastral.Enums;
using NewLife.Office.Excel;
using NPOI.HSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace StandardAddress_API.Util
{
    public class OutputExcel
    {
        internal static SortedDictionary<int, object[]> ReadOpenXmlRows(Stream stream)
        {
            using var reader = new ExcelReader(stream, Encoding.UTF8);
            var sheet = reader.ReadExcel().Worksheets.First();
            var rows = new SortedDictionary<int, object[]>();
            for (int index = 0; index < sheet.Rows.Count; index++)
                rows.Add(sheet.ActualRowNumbers?[index] ?? index, sheet.Rows[index]);
            return rows;
        }

        internal static void Write(Stream stream, DataTable table, FileTypeEnum fileType, string sheetName)
        {
            sheetName = string.IsNullOrEmpty(sheetName) ? "Sheet0" : sheetName;
            var headers = table.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            var rows = table.Rows.Cast<DataRow>()
                .Select(row => row.ItemArray.Select(value => (object)(Convert.ToString(value) ?? "")).ToArray());

            if (fileType == FileTypeEnum.xls)
            {
                using var legacyWorkbook = new HSSFWorkbook();
                var sheet = legacyWorkbook.CreateSheet(sheetName);
                int rowNumber = 0;
                foreach (var values in rows.Prepend(headers.Cast<object>().ToArray()))
                {
                    var row = sheet.CreateRow(rowNumber++);
                    for (int column = 0; column < values.Length; column++)
                        row.CreateCell(column).SetCellValue((string)values[column]);
                }
                legacyWorkbook.Write(stream, leaveOpen: true);
                return;
            }

            using var workbook = new ExcelWriter(stream);
            workbook.WriteHeader(sheetName, headers);
            workbook.WriteRows(sheetName, rows);
            workbook.Save();
        }
    }
}
