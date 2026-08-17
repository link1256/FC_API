using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace StandardAddress_API.Util
{
    public class OutputExcel
    {

        public static void CreateNewSheet(IWorkbook workbook, DataTable dataTable, List<String> headers = null, string sheetName = null)
        {
            ISheet sheet;
            if (string.IsNullOrEmpty(sheetName))
                sheet = workbook.CreateSheet();
            else
                sheet = workbook.CreateSheet(sheetName);

            if (headers == null)
            {
                headers = new List<String>();
                foreach (DataColumn c in dataTable.Columns)
                {
                    headers.Add(c.ColumnName);
                }
            }
            //sheet.DefaultRowHeight = 3;
            //sheet.DefaultRowHeightInPoints = 200;
            IRow DataRow = sheet.CreateRow(0);
            SetData(headers, DataRow);

            DataRowCollection rows = dataTable.Rows;
            if (rows.Count > 0)
            {
                for (int i = 0; i < rows.Count; i++)
                {
                    DataRow = sheet.CreateRow(i + 1);
                    SetData(rows[i], DataRow);
                }
            }
        }

        private static void SetData(List<String> headers, IRow row)
        {
            for (int i = 0; i < headers.Count; i++)
            {
                ICell cell = row.CreateCell(i);
                cell.SetCellType(CellType.String);
                cell.SetCellValue(headers[i]);
            }
        }

        private static void SetData(DataRow dataRow, IRow row)
        {
            object[] cols = dataRow.ItemArray;
            for (int i = 0; i < cols.Length; i++)
            {
                ICell cell = row.CreateCell(i);
                cell.SetCellType(CellType.String);
                String strVal = Convert.ToString(cols[i]);
                if (string.IsNullOrEmpty(strVal))
                    cell.SetCellValue("");
                else
                {
                    //if (data[i].Length > 250)
                    //{
                    //    cell.SetCellValue(data[i].Substring(0, 250) + "...");
                    //}
                    //else
                    {
                        cell.SetCellValue(strVal);
                    }

                }
            }
        }
    }
}
