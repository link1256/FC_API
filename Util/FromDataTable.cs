using Cadastral.Enums;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace StandardAddress_API.Util
{
    public class FromDataTable
    {
        internal static Int32 CreateTableDefinition(DataTable table, String tableName, List<String> columns)
        {
            Int32 nRc = 0;
            table.TableName = tableName ?? "table";
            if (columns != null && columns.Count > 0)
            {
                foreach (String name in columns)
                {
                    table.Columns.Add(name, typeof(String));
                }
                nRc = table.Columns.Count;
            }
            return nRc;
        }

        /// <summary>
        /// 如果是 .xls 檔, 請先將資料筆數限制在 65000 筆以下, 以免當掉.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="fileType"></param>
        /// <param name="sheetName"></param>
        /// <returns></returns>
        internal static byte[] Export(DataTable data, FileTypeEnum fileType, string sheetName)
        {
            byte[] rc = null;
            if (fileType == FileTypeEnum.ods)
            {
                OdsReaderWriter writer = new OdsReaderWriter();
                rc = writer.WriteOdsFormat(data);
                writer = null;
            }
            else
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    if (fileType == FileTypeEnum.csv || fileType == FileTypeEnum.txt)
                    {
                        using (TextWriter writer = new StreamWriter(stream))
                        {
                            OutputText.Create(writer, data, null);
                            writer.Flush();
                        }
                    }
                    else if (fileType == FileTypeEnum.xlsx || fileType == FileTypeEnum.xls)
                    {
                        IWorkbook workbook = null;
                        if (fileType == FileTypeEnum.xlsx)
                        {
                            workbook = new XSSFWorkbook();
                        }
                        else
                        {
                            workbook = new HSSFWorkbook();
                        }
                        OutputExcel.CreateNewSheet(workbook, data, null, sheetName);

                        workbook.Write(stream);
                        stream.Flush();
                        workbook = null;
                    }
                    rc = stream.ToArray();
                }
            }
            return rc;
        }
    }
}
