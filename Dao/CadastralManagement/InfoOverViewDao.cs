using GeoAPI.CoordinateSystems;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Razor.Infrastructure;
using Microsoft.Data.SqlClient;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using NPOI.OpenXmlFormats.Vml;
using NPOI.POIFS.Storage;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using ProjNet.CoordinateSystems;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TestShapeFile;
using static Cadastral.InfoOverViewModel;

namespace Cadastral.Dao.InfoOverView
{
    public class InfoOverViewDao : _baseDao
    {
        _baseDao baseDao = new _baseDao();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public InfoOverViewDao(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public List<InfoOverViewModel.CountyData> GetCountyList()
        {
            List<InfoOverViewModel.CountyData> data = new List<InfoOverViewModel.CountyData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM [FC_C_COUNTY] ORDER BY [COUNTY]
                ");

                DataTable dt = baseDao.getDataTable(strSQL);

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.CountyData tmp = new InfoOverViewModel.CountyData();
                    tmp.Code = r["COUNTY"].ToString();
                    tmp.Name = r["COUNTY_C"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.TownData> GetTownList(InfoOverViewModel.PostQuery _postdata)
        {
            List<InfoOverViewModel.TownData> data = new List<InfoOverViewModel.TownData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM [FC_C_TOWN] WHERE [COUNTY]=@COUNTY AND [TOWN] <> '00' ORDER BY [TOWN_C]
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@COUNTY", _postdata.CountyCode));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.TownData tmp = new InfoOverViewModel.TownData();
                    tmp.Code = r["TOWN"].ToString();
                    tmp.Name = r["TOWN_C"].ToString();
                    tmp.County = r["COUNTY"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.LandData> GetLandList(InfoOverViewModel.PostQuery _postdata)
        {
            List<InfoOverViewModel.LandData> data = new List<InfoOverViewModel.LandData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM [FC_C_SEC_CODE] WHERE [COUNTY]=@COUNTY AND [UNIT] like '%' + @TOWN + '%' ORDER BY [SEC_C]
                ");
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@COUNTY", _postdata.CountyCode));
                p.Add(new SqlParameter("@TOWN", _postdata.TownCode));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.LandData tmp = new InfoOverViewModel.LandData();
                    tmp.Sec = r["SEC_C"].ToString();
                    tmp.Sec_sub = r["SEC_C_SUB"].ToString();
                    tmp.Sec_code = r["SEC"].ToString();
                    tmp.Unit = r["UNIT"].ToString();
                    tmp.County = r["COUNTY"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.QueryLandData> QueryLandList(InfoOverViewModel.PostQuery _postdata)
        {
            List<InfoOverViewModel.QueryLandData> data = new List<InfoOverViewModel.QueryLandData>();

            try
            {
                string strSQL = string.Empty;
                if (_postdata.SearchX != null && _postdata.SearchY != null)
                {
                    strSQL = string.Format(@"
                        DECLARE @point geometry = geometry::STGeomFromText('POINT ({0} {1})', 4326).MakeValid();
                        SELECT [SID], [TOWN_C], [PM_NO], [PC_NO], [SEC_C], [SEC_C_SUB], [LAND_CODE], [SHAPE84].STAsText() as WKT 
                        FROM [FC_NOW_LAND_TEMP_84] 
                    ", _postdata.SearchX, _postdata.SearchY);
                }
                else
                {
                    strSQL = string.Format(@"
                        SELECT [SID], [TOWN_C], [PM_NO], [PC_NO], [SEC_C], [SEC_C_SUB], [LAND_CODE], [SHAPE84].STAsText() as WKT 
                        FROM [FC_NOW_LAND_TEMP_84] 
                    ");
                }

                List<SqlParameter> p = new List<SqlParameter>();

                string where = "";
                if (_postdata.CountyCode != null)
                {
                    if (where == "") where += " WHERE ";

                    where += " [COUNTY_CODE]=@COUNTY ";
                    p.Add(new SqlParameter("@COUNTY", _postdata.CountyCode));
                }
                if (_postdata.TownCode != null)
                {
                    if (where == "") where += " WHERE ";
                    else where += " AND ";

                    where += " [TOWN_CODE]=@TOWN ";
                    p.Add(new SqlParameter("@TOWN", _postdata.TownCode));
                }
                if (_postdata.LandCode != null)
                {
                    if (where == "") where += " WHERE ";
                    else where += " AND ";

                    where += " [SC_NO]=@SC_NO";
                    p.Add(new SqlParameter("@SC_NO", _postdata.LandCode));
                }
                if (_postdata.PmNo != null)
                {
                    if (where == "") where += " WHERE ";
                    else where += " AND ";

                    where += " [PM_NO]=@PM_NO";

                    string pmno = _postdata.PmNo.PadLeft(4, '0');
                    p.Add(new SqlParameter("@PM_NO", pmno));
                }
                if (_postdata.PcNo != null)
                {
                    if (where == "") where += " WHERE ";
                    else where += " AND ";

                    where += " [PC_NO]=@PC_NO";

                    string pcno = _postdata.PcNo.PadLeft(4, '0');
                    p.Add(new SqlParameter("@PC_NO", pcno));
                }
                if (_postdata.LandNo != null)
                {
                    if (where == "") where += " WHERE ";
                    else where += " AND ";

                    where += " [LAND_CODE] like @LAND_NO + '%' ";
                    p.Add(new SqlParameter("@LAND_NO", _postdata.LandNo));
                }
                if (_postdata.MultiLandNo != null)
                {
                    if (where == "") where += " WHERE (";
                    else where += " AND (";

                    string[] lnumbers = _postdata.MultiLandNo.Split(',');

                    int cc = 0;
                    foreach (string s in lnumbers)
                    {
                        if (cc != 0) where += " OR ";

                        string[] lnos = s.Split('-');
                        string landno = "";

                        if (lnos.Length == 2)
                        {
                            lnos[0] = lnos[0].PadLeft(4, '0');
                            lnos[1] = lnos[1].PadLeft(4, '0');

                            landno = lnos[0] + lnos[1];
                        }
                        else if (lnos.Length == 1)
                        {
                            lnos[0] = lnos[0].PadLeft(4, '0');

                            landno = lnos[0] + "0000";
                        }

                        where += " [LAND_NUMBER]=@LAND_NUMBER_" + cc + " ";
                        p.Add(new SqlParameter("@LAND_NUMBER_" + cc, landno));

                        cc++;
                    }

                    where += ")";
                }
                if (_postdata.Manager != null)
                {
                    if (where == "") where += " WHERE ";
                    else where += " AND ";

                    where += " [MANAGER] like '%' + @MANAGER + '%' ";
                    p.Add(new SqlParameter("@MANAGER", _postdata.Manager));
                }
                if (_postdata.Zoning != null)
                {
                    if (where == "") where += " WHERE (";
                    else where += " AND (";

                    int cc = 0;
                    foreach (string s in _postdata.Zoning)
                    {
                        if (cc != 0) where += " OR ";

                        if (s == "ZZ")
                        {
                            where += " ([ZONING] is NULL AND [ZONING]='') ";
                        }
                        else
                        {
                            where += " [ZONING]=@ZONING_" + cc + " ";
                            p.Add(new SqlParameter("@ZONING_" + cc, s));
                        }

                        cc++;
                    }

                    where += ")";
                }
                if (_postdata.SearchX != null && _postdata.SearchY != null)
                {
                    if (where == "") where += " WHERE ";
                    else where += " AND ";

                    where += " @point.STIntersects([SHAPE84]) = 1 ";
                }

                if (where != "") strSQL += where;

                strSQL += " ORDER BY [LAND_CODE], [PM_NO], [PC_NO] ";

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());
                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.QueryLandData tmp = new InfoOverViewModel.QueryLandData();
                    tmp.Sid = r["SID"].ToString();
                    tmp.TownName = r["TOWN_C"].ToString();
                    tmp.Pm_pc = r["PM_NO"].ToString() + "-" + r["PC_NO"].ToString();
                    tmp.Wkt = r["WKT"].ToString();

                    string landname = "";
                    landname += r["SEC_C"].ToString() == "" ? "" : r["SEC_C"].ToString() + "段";
                    landname += r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段";

                    tmp.LandName = landname;

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public BatchImportResult QueryLandListFromFile(IFormFile[] files)
        {
            var rows = ReadBatchRows(files);
            var result = new BatchImportResult
            {
                dlist = new List<QueryLandData>(),
                ulist = rows
            };

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            var counties = ReadBatchCodes(connection,
                "SELECT DISTINCT [COUNTY] AS [Code], [COUNTY_C] AS [Name] FROM [FC_C_COUNTY]");
            var townsByCounty = new Dictionary<string, List<BatchCode>>();
            var sectionsByCounty = new Dictionary<string, List<BatchSection>>();

            foreach (var row in rows)
            {
                row.MatchDetail = MatchBatchRow(connection, row, counties, townsByCounty, sectionsByCounty, out var parcel);
                if (parcel == null)
                {
                    row.Status = "失敗";
                    result.ErrorCount++;
                    continue;
                }

                row.Status = "成功";
                result.dlist.Add(parcel);
                result.CorrectCount++;
            }
            return result;
        }

        private static List<BatchImportRow> ReadBatchRows(IFormFile[] files)
        {
            if (files == null || files.Length != 1 || files[0].Length == 0)
                throw new InvalidDataException("請選擇一份地籍查詢清單。");

            string extension = Path.GetExtension(files[0].FileName);
            if (!string.Equals(extension, ".xls", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(extension, ".xlsx", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("請上傳 .xls 或 .xlsx 的地籍查詢清單。");

            var rows = new List<BatchImportRow>();
            try
            {
                using var stream = files[0].OpenReadStream();
                using var workbook = WorkbookFactory.Create(stream);
                var sheet = workbook.GetSheetAt(0);
                var formatter = new DataFormatter(System.Globalization.CultureInfo.InvariantCulture)
                {
                    UseCachedValuesForFormulaCells = true
                };

                var header = sheet.GetRow(0);
                if (header == null || Enumerable.Range(0, 4).Any(column => ReadBatchCell(formatter, header, column).Length == 0) ||
                    header.Cells.Any(cell => cell.ColumnIndex >= 4 && formatter.FormatCellValue(cell).Trim().Length > 0))
                    throw new InvalidDataException("清單第一列須依序包含縣市、鄉鎮、地段、地號四個欄位。");

                for (int index = 1; index <= sheet.LastRowNum; index++)
                {
                    var row = sheet.GetRow(index);
                    if (row == null) continue;

                    var values = Enumerable.Range(0, 4).Select(column => ReadBatchCell(formatter, row, column)).ToArray();
                    if (values.All(string.IsNullOrWhiteSpace)) continue;

                    rows.Add(new BatchImportRow
                    {
                        ExcelRow = index + 1,
                        CountyName = values[0],
                        TownName = values[1],
                        LandName = values[2],
                        Pm_pc = values[3]
                    });
                }
            }
            catch (Exception ex) when (!(ex is InvalidDataException))
            {
                throw new InvalidDataException("無法讀取 Excel，請確認檔案可開啟並使用地籍查詢清單格式。", ex);
            }

            if (rows.Count == 0)
                throw new InvalidDataException("清單中沒有可比對的資料列。");

            return rows;
        }

        private static string ReadBatchCell(DataFormatter formatter, IRow row, int column)
        {
            var cell = row.GetCell(column);
            return cell == null ? "" : formatter.FormatCellValue(cell).Trim();
        }

        private static string MatchBatchRow(SqlConnection connection, BatchImportRow row, List<BatchCode> counties,
            Dictionary<string, List<BatchCode>> townsByCounty, Dictionary<string, List<BatchSection>> sectionsByCounty,
            out QueryLandData parcel)
        {
            parcel = null;
            if (row.CountyName.Length == 0) return "缺少必填欄位：縣市。";

            var countyMatches = Regex.IsMatch(row.CountyName, @"^[A-Za-z]+$")
                ? counties.Where(item => string.Equals(item.Code, row.CountyName, StringComparison.OrdinalIgnoreCase))
                    .Select(item => item.Code).Distinct().ToArray()
                : MatchBatchCodes(counties, row.CountyName);
            if (countyMatches.Length == 0) return "查無此縣市名稱或代碼。";
            if (countyMatches.Length > 1) return "縣市名稱對應多個代碼，請填寫縣市代碼。";

            string county = countyMatches[0];
            // 新竹市、嘉義市的批次精確比對原本允許不填鄉鎮。
            bool ignoreTown = county == "O" || county == "I";
            if (!ignoreTown && row.TownName.Length == 0) return "缺少必填欄位：鄉鎮市區。";

            string town = null;
            if (row.TownName.Length > 0)
            {
                if (!townsByCounty.TryGetValue(county, out var towns))
                {
                    towns = ReadBatchCodes(connection,
                        "SELECT DISTINCT [TOWN] AS [Code], [TOWN_C] AS [Name] FROM [FC_C_TOWN] WHERE [COUNTY]=@COUNTY",
                        CountyParameter(county));
                    townsByCounty.Add(county, towns);
                }
                var townMatches = Regex.IsMatch(row.TownName, @"^[0-9]+$")
                    ? towns.Where(item => item.Code == row.TownName.PadLeft(2, '0')).Select(item => item.Code).Distinct().ToArray()
                    : MatchBatchCodes(towns, row.TownName);
                if (!ignoreTown && townMatches.Length == 0) return "此縣市查無該鄉鎮市區名稱或代碼。";
                if (!ignoreTown && townMatches.Length > 1) return "鄉鎮市區名稱對應多個代碼，請填寫鄉鎮市區代碼。";
                if (townMatches.Length == 1) town = townMatches[0];
            }

            if (row.LandName.Length == 0) return "缺少必填欄位：地段。";
            if (!sectionsByCounty.TryGetValue(county, out var sections))
            {
                // 既有地籍關聯以 UNIT_CODE + TOWN_CODE 組成 UNIT，鄉鎮代碼位於末兩碼。
                sections = ReadBatchTable(connection, @"
                    SELECT [SEC], [SEC_C], [SEC_C_SUB], RIGHT(RTRIM([UNIT]), 2) AS [TOWN]
                    FROM [FC_C_SEC_CODE] WHERE [COUNTY]=@COUNTY", CountyParameter(county))
                    .AsEnumerable()
                    .Select(record => new BatchSection(record["SEC"].ToString().Trim(), record["TOWN"].ToString(),
                        FormatBatchSection(record["SEC_C"].ToString(), record["SEC_C_SUB"].ToString()),
                        !string.IsNullOrWhiteSpace(record["SEC_C_SUB"].ToString())))
                    .Distinct()
                    .OrderBy(item => item.Name, StringComparer.Ordinal)
                    .ThenBy(item => item.Code, StringComparer.Ordinal)
                    .ToList();
                sectionsByCounty.Add(county, sections);
            }

            var scopedSections = ignoreTown ? sections : sections.Where(item => item.Town == town).ToList();
            bool useCode = Regex.IsMatch(row.LandName, @"^[0-9]+$");
            string sectionInput = useCode ? row.LandName.PadLeft(4, '0') :
                row.LandName.EndsWith("段", StringComparison.Ordinal) ? row.LandName : row.LandName + "段";

            var sectionMatches = useCode
                ? scopedSections.Where(item => item.Code == sectionInput).ToArray()
                : MatchBatchNames(scopedSections.Where(item => item.Name.Length > 0), sectionInput, item => item.Name);
            var sectionCodes = sectionMatches.Select(item => item.Code).Distinct().ToArray();
            string area = ignoreTown ? "此縣市" : "此鄉鎮市區";
            if (sectionCodes.Length > 1)
                return "地段對應多個代碼，請確認：" + ListBatchSections(sectionMatches) + "。";

            (BatchSection Section, int Distance)[] candidates = Array.Empty<(BatchSection, int)>();
            if (sectionCodes.Length == 0)
            {
                if (!useCode)
                {
                    if (ignoreTown && town == null && row.TownName.Length > 0)
                        return "查無相符地段或小段，請確認鄉鎮市區名稱或代碼後再查詢候選。";

                    // 特例城市有可辨識的鄉鎮時，候選仍只取自該鄉鎮。
                    var suggestionScope = ignoreTown && town != null
                        ? scopedSections.Where(item => item.Town == town)
                        : scopedSections;
                    candidates = FindBatchSectionSuggestions(sectionInput, suggestionScope);
                }
                if (candidates.Length == 0)
                    return area + (useCode ? "查無該地段代碼。" : "查無該地段或小段。");
            }

            string candidateDetail = candidates.Length == 0 ? "" :
                "候選：" + ListBatchSections(candidates.Select(item => item.Section)) + "。";
            if (row.Pm_pc.Length == 0) return "缺少必填欄位：地號。" + candidateDetail;
            if (!Regex.IsMatch(row.Pm_pc, @"^[0-9]{1,4}(?:-[0-9]{1,4})?$"))
                return "地號格式有誤，請填寫母號或母號-子號，例如 123 或 123-4。" + candidateDetail;

            var parts = row.Pm_pc.Split('-');
            string landNumber = parts[0].PadLeft(4, '0') + (parts.Length == 2 ? parts[1].PadLeft(4, '0') : "0000");
            DataTable matchedParcels;
            BatchSection adopted = null;
            if (candidates.Length > 0)
            {
                matchedParcels = null;
                foreach (var candidate in candidates.TakeWhile(item => item.Distance == candidates[0].Distance))
                {
                    var section = candidate.Section;
                    var candidateParcels = ReadBatchParcels(connection, county,
                        string.IsNullOrEmpty(section.Town) ? null : section.Town, section.Code, landNumber);
                    if (candidateParcels.Rows.Count == 0) continue;

                    matchedParcels = candidateParcels;
                    adopted = section;
                    break;
                }
                if (adopted == null) return "差異最小的候選地段在目前地籍版本查無該地號。" + candidateDetail;
            }
            else
            {
                matchedParcels = ReadBatchParcels(connection, county, ignoreTown ? null : town, sectionCodes[0], landNumber);
                if (matchedParcels.Rows.Count == 0) return "此地段在目前地籍版本查無該地號。";
            }

            if (matchedParcels.AsEnumerable().Select(record => record["SID"]).Distinct().Skip(1).Any())
                return "地段與地號對應多筆地籍，請確認資料。" + candidateDetail;

            var record = matchedParcels.Rows[0];
            parcel = new QueryLandData
            {
                Sid = record["SID"].ToString(),
                CountyName = record["COUNTY_C"].ToString(),
                TownName = record["TOWN_C"].ToString(),
                LandName = FormatBatchSection(record["SEC_C"].ToString(), record["SEC_C_SUB"].ToString()),
                Pm_pc = record["PM_NO"].ToString() + "-" + record["PC_NO"].ToString(),
                Wkt = record["WKT"].ToString()
            };
            if (adopted != null)
                return $"採用：{adopted.Name}（{adopted.Code}）。" + candidateDetail;

            return !useCode && !sectionMatches.Any(item => item.Name == sectionInput)
                ? "地段依異體字命中：" + ListBatchSections(sectionMatches) + "。"
                : "";
        }

        private sealed record BatchCode(string Code, string Name);
        private sealed record BatchSection(string Code, string Town, string Name, bool HasSubsection);

        private static DataTable ReadBatchParcels(SqlConnection connection, string county, string town, string sectionCode, string landNumber)
        {
            return ReadBatchTable(connection, @"
                SELECT [SID], [COUNTY_C], [TOWN_C], [PM_NO], [PC_NO], [SEC_C], [SEC_C_SUB], [SHAPE84].STAsText() AS [WKT]
                FROM [FC_NOW_LAND_TEMP_84]
                WHERE [COUNTY_CODE]=@COUNTY AND [SC_NO]=@SC_NO AND [LAND_NUMBER]=@LAND_NUMBER
                    AND (@TOWN IS NULL OR [TOWN_CODE]=@TOWN)",
                CountyParameter(county),
                new SqlParameter("@SC_NO", SqlDbType.Char, 4) { Value = sectionCode },
                new SqlParameter("@LAND_NUMBER", SqlDbType.Char, 8) { Value = landNumber },
                new SqlParameter("@TOWN", SqlDbType.Char, 2) { Value = (object)town ?? DBNull.Value });
        }

        private static string FormatBatchSection(string section, string subsection)
        {
            section = section.Trim();
            subsection = subsection.Trim();
            return (section.Length == 0 ? "" : section + "段") + (subsection.Length == 0 ? "" : subsection + "小段");
        }

        private static string[] MatchBatchCodes(IEnumerable<BatchCode> codes, string input)
        {
            return MatchBatchNames(codes, input, item => item.Name).Select(item => item.Code).Distinct().ToArray();
        }

        private static T[] MatchBatchNames<T>(IEnumerable<T> items, string input, Func<T, string> getName)
        {
            var exact = items.Where(item => getName(item) == input).ToArray();
            if (exact.Length > 0) return exact;

            string normalizedInput = NormalizeBatchName(input);
            return items.Where(item => NormalizeBatchName(getName(item)) == normalizedInput).ToArray();
        }

        private static string NormalizeBatchName(string name)
        {
            return name.Trim().Replace('台', '臺');
        }

        private static (BatchSection Section, int Distance)[] FindBatchSectionSuggestions(string input, IEnumerable<BatchSection> sections)
        {
            const int maxEdits = 3;
            string normalized = NormalizeBatchName(input);
            bool hasSubsection = normalized.EndsWith("小段", StringComparison.Ordinal) && normalized[..^2].Contains('段');
            int suffixLength = hasSubsection ? 2 : 1;
            var inputName = normalized[..^suffixLength].EnumerateRunes().ToArray();
            if (inputName.Length < 2) return Array.Empty<(BatchSection, int)>();

            return sections.Where(item => item.HasSubsection == hasSubsection && item.Name.Length > suffixLength)
                .Select(item => (Section: item, Name: NormalizeBatchName(item.Name)[..^suffixLength].EnumerateRunes().ToArray()))
                .Where(item => Math.Abs(inputName.Length - item.Name.Length) <= maxEdits)
                .Select(item => (Section: item.Section, Distance: GetBatchEditDistance(inputName, item.Name)))
                .Where(item => item.Distance <= maxEdits)
                .OrderBy(item => item.Distance)
                .ThenBy(item => item.Section.Code, StringComparer.Ordinal)
                .ThenBy(item => item.Section.Town, StringComparer.Ordinal)
                .ThenBy(item => item.Section.Name, StringComparer.Ordinal)
                .ToArray();
        }

        private static int GetBatchEditDistance(Rune[] input, Rune[] candidate)
        {
            // 編輯距離以新增、刪除或替換一個 Unicode 字元各計一次。
            var previous = new int[candidate.Length + 1];
            var current = new int[previous.Length];
            for (int column = 0; column < previous.Length; column++)
                previous[column] = column;

            for (int row = 1; row <= input.Length; row++)
            {
                current[0] = row;
                for (int column = 1; column <= candidate.Length; column++)
                {
                    int replace = previous[column - 1] + (input[row - 1] == candidate[column - 1] ? 0 : 1);
                    int insertOrDelete = Math.Min(current[column - 1], previous[column]) + 1;
                    current[column] = Math.Min(replace, insertOrDelete);
                }
                (previous, current) = (current, previous);
            }
            return previous[candidate.Length];
        }

        private static string ListBatchSections(IEnumerable<BatchSection> sections)
        {
            const int limit = 5;
            var labels = sections.Select(item => $"{item.Name}（{item.Code}）").Distinct()
                .Take(limit + 1).ToArray();
            return string.Join("、", labels.Take(limit)) + (labels.Length > limit ? "等" : "");
        }

        private static SqlParameter CountyParameter(string county)
        {
            return new SqlParameter("@COUNTY", SqlDbType.Char, 1) { Value = county };
        }

        private static List<BatchCode> ReadBatchCodes(SqlConnection connection, string sql, params SqlParameter[] parameters)
        {
            return ReadBatchTable(connection, sql, parameters).AsEnumerable()
                .Select(record => new BatchCode(record["Code"].ToString().Trim(), record["Name"].ToString().Trim())).ToList();
        }

        private static DataTable ReadBatchTable(SqlConnection connection, string sql, params SqlParameter[] parameters)
        {
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(parameters);
            using var reader = command.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);
            return table;
        }
        public InfoOverViewModel.LandBaseInfo GetLandBaseInfoData(InfoOverViewModel.PostQuery _postdata)
        {
            InfoOverViewModel.LandBaseInfo data = new InfoOverViewModel.LandBaseInfo();

            try
            {
                string strSQL = string.Empty;
                
                strSQL = string.Format(@"
                    SELECT [LAND_CODE], [REG_AREA], [REG_DATE], [REG_C], [ZONING_C], [LC_LASS_C], [IS_URBAN], [URBAN_TYPE], [AL_VALUE], [AL_PRICE], [VER],
                            [O_VER], [COUNTY_C], [TOWN_C], [UNIT_C], [UNIT_CODE], [SC_NO], [PM_NO], [PC_NO]
                    FROM [FC_NOW_LAND_TEMP_84] 
                    WHERE [FC_NOW_LAND_TEMP_84].[SID]=@SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postdata.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    data.LandCode = dt.Rows[0]["LAND_CODE"].ToString();
                    data.Area_ha = dt.Rows[0]["REG_AREA"].ToString();
                    data.RegDate = dt.Rows[0]["REG_DATE"].ToString();
                    data.RegName = dt.Rows[0]["REG_C"].ToString();
                    data.ZoningName = dt.Rows[0]["ZONING_C"].ToString();
                    data.LcLassName = dt.Rows[0]["LC_LASS_C"].ToString();
                    data.IsUrban = dt.Rows[0]["IS_URBAN"].ToString();
                    data.UrbanType = dt.Rows[0]["URBAN_TYPE"].ToString();
                    data.AlValue = dt.Rows[0]["AL_VALUE"].ToString();
                    data.AlPrice = dt.Rows[0]["AL_PRICE"].ToString();
                    data.Ver = dt.Rows[0]["VER"].ToString();
                    data.OVer = dt.Rows[0]["O_VER"].ToString();

                    data.County = dt.Rows[0]["COUNTY_C"].ToString();
                    data.Town = dt.Rows[0]["TOWN_C"].ToString();
                    data.Unit = dt.Rows[0]["UNIT_C"].ToString();
                    data.UnitCode = dt.Rows[0]["UNIT_CODE"].ToString();
                    data.Sec = dt.Rows[0]["SC_NO"].ToString();
                    data.LandNo = dt.Rows[0]["PM_NO"].ToString() + dt.Rows[0]["PC_NO"].ToString();
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.OwnerInfo> GetOwnerInfoList(InfoOverViewModel.PostQuery _postdata)
        {
            List<InfoOverViewModel.OwnerInfo> data = new List<InfoOverViewModel.OwnerInfo>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [OWN], [O_NAME], [MANAGER], [SOURCE_NAME], [O_VER], [RATIO_M], [RATIO_S]
                    FROM [FC_NOW_LAND_TEMP_84] 
                    WHERE [FC_NOW_LAND_TEMP_84].[SID]=@SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postdata.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.OwnerInfo tmp = new InfoOverViewModel.OwnerInfo();
                    tmp.Own = r["OWN"].ToString();
                    tmp.OwnerName = r["O_NAME"].ToString();
                    tmp.Manager = r["MANAGER"].ToString();
                    tmp.SourceName = r["SOURCE_NAME"].ToString();
                    tmp.Ver = r["O_VER"].ToString();
                    tmp.Ratiom = r["RATIO_M"].ToString();
                    tmp.Ratios = r["RATIO_S"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.AssociateForestData> GetAssociateForestData(InfoOverViewModel.PostQuery _postdata)
        {
            List<InfoOverViewModel.AssociateForestData> data = new List<InfoOverViewModel.AssociateForestData>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FC_ID], [FM_ID], [DIST_NAME], [WKNG_NAME], [CMPT], [FC_RATIO]
                    FROM  [FM_FORESTRY_LIST]
                    WHERE [FC_ID]=@SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postdata.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                string gSQL = string.Empty;
                gSQL = string.Format(@"
                    SELECT [FM_ID], [SHAPE84].STAsText() as WKT 
                    FROM [FM_GEO_DATA]
                    WHERE [TYPE_ID] = 1 AND [FM_ID] = @FMID
                ");

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.AssociateForestData tmp = new InfoOverViewModel.AssociateForestData();
                    tmp.Sid = r["FM_ID"].ToString();
                    tmp.Cmpt = r["CMPT"].ToString();
                    tmp.DistName = r["DIST_NAME"].ToString();
                    tmp.WeildName = r["WKNG_NAME"].ToString();
                    tmp.HasNew = r["FC_ID"].ToString();

                    float ratio = 0;
                    bool tryratio = float.TryParse(r["FC_RATIO"].ToString(), out ratio);
                    if (tryratio == true)
                    {
                        tmp.Ratio = Math.Round((ratio * 100)) + "%";
                    }
                    else
                    {
                        tmp.Ratio = "-%";
                    }

                    // 取得圖層
                    List<SqlParameter> pp = new List<SqlParameter>();
                    pp.Add(new SqlParameter("@FMID", tmp.Sid));

                    DataTable dd = baseDao.getDataTable(gSQL, pp.ToArray());
                    if (dd.Rows.Count > 0)
                    {
                        tmp.Wkt = dd.Rows[0]["WKT"].ToString();
                    }

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.AssociateProtectionData> GetAssociateProtectionData(InfoOverViewModel.PostQuery _postdata)
        {
            List<InfoOverViewModel.AssociateProtectionData> data = new List<InfoOverViewModel.AssociateProtectionData>();

            try
            {
                string strSQL = string.Empty;

                strSQL = string.Format(@"
                    SELECT [FM_PROTECTION_DATA].[SID], [FM_PROTECTION_DATA].[PF_ID], [FM_C_DIST].[NAME] as DistName, [FM_C_PFTYPE].[NAME] as PftypeName, [FCM_CONNECTION].[FC_RATIO], [FCM_CONNECTION].[NEW_SID]
                    FROM [FM_PROTECTION_DATA]
                    LEFT JOIN [FM_C_DIST] on [FM_C_DIST].[DID]=[FM_PROTECTION_DATA].[DIST] 
                    LEFT JOIN [FM_PROTECTION_TYPE] on [FM_PROTECTION_TYPE].[FM_ID]=[FM_PROTECTION_DATA].[SID]
                    LEFT JOIN [FM_C_PFTYPE] on [FM_C_PFTYPE].[PID]=[FM_PROTECTION_TYPE].[PID] 
                    LEFT JOIN [FCM_CONNECTION] on [FCM_CONNECTION].[FC_ID]=@SID
                    WHERE [FM_PROTECTION_DATA].[SID] IN 
                    (SELECT
                    [FM_ID]
                    FROM [FCM_CONNECTION]
                    WHERE FC_ID=@SID
                    AND [FM_TYPE] = 2
                    AND ([REMOVED] <> 1 OR [REMOVED] is null))
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postdata.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                string gSQL = string.Empty;
                gSQL = string.Format(@"
                    SELECT [FM_ID], [SHAPE84].STAsText() as WKT 
                    FROM [FM_GEO_DATA]
                    WHERE [TYPE_ID] = 2 AND [FM_ID] = @FMID
                ");

                Dictionary<string, string> dis = new Dictionary<string, string>();
                foreach (DataRow r in dt.Rows)
                {
                    if (dis.ContainsKey(r["DistName"].ToString() + "_" + r["PftypeName"].ToString())) {
                        continue;
                    }
                    InfoOverViewModel.AssociateProtectionData tmp = new InfoOverViewModel.AssociateProtectionData();
                    tmp.Sid = r["SID"].ToString();
                    tmp.PfName = r["PftypeName"].ToString();
                    tmp.DistName = r["DistName"].ToString();
                    tmp.Pfid = r["PF_ID"].ToString();
                    tmp.HasNew = r["NEW_SID"].ToString();

                    float ratio = 0;
                    bool tryratio = float.TryParse(r["FC_RATIO"].ToString(), out ratio);
                    if (tryratio == true)
                    {
                        tmp.Ratio = Math.Round(ratio * 100) + "%";
                    }
                    else
                    {
                        tmp.Ratio = "-%";
                    }

                    // 取得圖層
                    List<SqlParameter> pp = new List<SqlParameter>();
                    pp.Add(new SqlParameter("@FMID", tmp.Sid));

                    DataTable dd = baseDao.getDataTable(gSQL, pp.ToArray());
                    if (dd.Rows.Count > 0)
                    {
                        tmp.Wkt = dd.Rows[0]["WKT"].ToString();
                    }

                    data.Add(tmp);

                    dis.Add(r["DistName"].ToString() + "_" + r["PftypeName"].ToString(), "1");
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.AssociateRecreationData> GetAssociateRecreationData(InfoOverViewModel.PostQuery _postdata)
        {
            List<InfoOverViewModel.AssociateRecreationData> data = new List<InfoOverViewModel.AssociateRecreationData>();

            try
            {
                string strSQL = string.Empty;

                strSQL = string.Format(@"
                    SELECT A.[SID], A.[NAME], A.[MANAGER], B.[FC_RATIO]
                    FROM
                    (
                    SELECT 
                         [SID] 
                         ,[NAME]
                         ,[MANAGER]
                    FROM [FM_OTHER_DATA]
                    WHERE [VALID_VER] IN(
                    SELECT  MAX([SID])
                    FROM [FM_OTHER_VALID]
                    WHERE TYPE = 8
                      ) )AS A JOIN 
                      (
                      SELECT * FROM [FCM_CONNECTION] WHERE FM_TYPE = 5
                      ) AS B ON A.SID = B.FM_ID 
                      WHERE B.[FC_ID] =@SID
                    ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postdata.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                string gSQL = string.Empty;
                gSQL = string.Format(@"
                    SELECT [FM_ID], [SHAPE84].STAsText() as WKT 
                    FROM [FM_GEO_DATA]
                    WHERE [TYPE_ID] = 5 AND [FM_ID] = @FMID
                ");

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.AssociateRecreationData tmp = new InfoOverViewModel.AssociateRecreationData();
                    tmp.Sid = r["SID"].ToString();
                    tmp.DistName = r["MANAGER"].ToString();
                    tmp.ReName = r["NAME"].ToString();
                    tmp.HasNew = "";

                    float ratio = 0;
                    bool tryratio = float.TryParse(r["FC_RATIO"].ToString(), out ratio);

                    if (tryratio == true)
                    {
                        tmp.Ratio = Math.Round(ratio * 100) + "%";
                    }
                    else
                    {
                        tmp.Ratio = "-%";
                    }

                    // 取得圖層
                    List<SqlParameter> pp = new List<SqlParameter>();
                    pp.Add(new SqlParameter("@FMID", tmp.Sid));

                    DataTable dd = baseDao.getDataTable(gSQL, pp.ToArray());
                    if (dd.Rows.Count > 0)
                    {
                        tmp.Wkt = dd.Rows[0]["WKT"].ToString();
                    }

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.AssociateResearchData> GetAssociateResearchData(InfoOverViewModel.PostQuery _postdata)
        {
            List<InfoOverViewModel.AssociateResearchData> data = new List<InfoOverViewModel.AssociateResearchData>();

            try
            {
                string strSQL = string.Empty;

                strSQL = string.Format(@"
                    SELECT M.[SID], T.[NAME] as TypeName, M.[NAME] as FTypeName, [MANAGER], C.[FC_RATIO]
                    FROM [FM_OTHER_DATA] AS M JOIN 
                    (SELECT A.[SID]
                        ,B.[NAME]
                    FROM (SELECT MAX([SID]) AS SID
                        ,[TYPE]
                    FROM [FM_OTHER_VALID]
                    GROUP BY [TYPE]) AS A JOIN [FM_C_OTHER_TYPE] AS B ON A.TYPE = B.SID
                    WHERE B.[SENSITIVE] = 1) AS T ON M.VALID_VER = T.SID JOIN 
                    (
                    SELECT * FROM [FCM_CONNECTION] WHERE FM_TYPE = 5
                    ) AS C ON M.SID = C.[FM_ID]
                    WHERE C.[FC_ID] =@SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postdata.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                string gSQL = string.Empty;
                gSQL = string.Format(@"
                    SELECT [FM_ID], [SHAPE84].STAsText() as WKT 
                    FROM [FM_GEO_DATA]
                    WHERE [TYPE_ID] = 5 AND [FM_ID] = @FMID
                ");

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.AssociateResearchData tmp = new InfoOverViewModel.AssociateResearchData();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["TypeName"].ToString();
                    tmp.FName = r["FTypeName"].ToString();
                    tmp.Manager = r["MANAGER"].ToString();
                    tmp.HasNew = "";

                    float ratio = 0;
                    bool tryratio = float.TryParse(r["FC_RATIO"].ToString(), out ratio);
                    if (tryratio == true)
                    {
                        tmp.Ratio = Math.Round(ratio * 100) + "%";
                    }
                    else
                    {
                        tmp.Ratio = "-%";
                    }

                    // 取得圖層
                    List<SqlParameter> pp = new List<SqlParameter>();
                    pp.Add(new SqlParameter("@FMID", tmp.Sid));

                    DataTable dd = baseDao.getDataTable(gSQL, pp.ToArray());
                    if (dd.Rows.Count > 0)
                    {
                        tmp.Wkt = dd.Rows[0]["WKT"].ToString();
                    }

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.AssociateGreenMeshBelt> GetAssociateGreenMeshBelt(InfoOverViewModel.PostQuery _postdata)
        {
            List<InfoOverViewModel.AssociateGreenMeshBelt> data = new List<InfoOverViewModel.AssociateGreenMeshBelt>();

            try
            {
                string strSQL = string.Empty;

                strSQL = string.Format(@"
                    SELECT A.[SID], O.[NAME] as TypeName, A.[NAME] as FTypeName, [SUB_NAME], B.[FC_RATIO], C.SHAPE84.STAsText() as WKT
                    FROM
                    (SELECT [SID]
                          ,[NAME]
	                      ,[SUB_NAME]
	                      ,[VALID_VER]
                      FROM [FM_OTHER_DATA]
                      WHERE [VALID_VER] IN (
                        SELECT SID FROM [FM_OTHER_VALID] 
                        WHERE NAME = (SELECT MAX(NAME) FROM [FM_OTHER_VALID] WHERE [TYPE] = 18)
                    )) AS A 
                    LEFT JOIN (SELECT * FROM [FCM_CONNECTION] WHERE FM_TYPE = 5) AS B ON A.SID = B.FM_ID 
                    LEFT JOIN [FM_GEO_DATA] AS C ON C.[FM_ID]=B.[FM_ID] AND C.[TYPE_ID]=5
                    LEFT JOIN [FM_OTHER_VALID] AS V ON V.[SID]=A.[VALID_VER]
                    LEFT JOIN [FM_C_OTHER_TYPE] AS O ON V.TYPE = O.SID and O.[SENSITIVE]=1
                    WHERE B.FC_ID = @SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postdata.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.AssociateGreenMeshBelt tmp = new InfoOverViewModel.AssociateGreenMeshBelt();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["TypeName"].ToString();
                    tmp.FName = r["FTypeName"].ToString();
                    tmp.Manager = r["SUB_NAME"].ToString();
                    tmp.HasNew = "";

                    float ratio = 0;
                    bool tryratio = float.TryParse(r["FC_RATIO"].ToString(), out ratio);
                    if (tryratio == true)
                    {
                        tmp.Ratio = Math.Round(ratio * 100) + "%";
                    }
                    else
                    {
                        tmp.Ratio = "-%";
                    }

                    tmp.Wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.AssociateGreenNetworkFocus> GetAssociateGreenNetworkFocus(InfoOverViewModel.PostQuery _postdata)
        {
            List<InfoOverViewModel.AssociateGreenNetworkFocus> data = new List<InfoOverViewModel.AssociateGreenNetworkFocus>();

            try
            {
                string strSQL = string.Empty;

                strSQL = string.Format(@"
                   SELECT A.[SID], O.[NAME] as TypeName, A.[NAME] as FTypeName, [SUB_NAME], B.[FC_RATIO], C.SHAPE84.STAsText() as WKT
                    FROM
                    (SELECT [SID]
                          ,[NAME]
	                      ,[SUB_NAME]
	                      ,[VALID_VER]
                      FROM [FM_OTHER_DATA]
                      WHERE [VALID_VER] IN (
                        SELECT SID FROM [FM_OTHER_VALID] 
                        WHERE NAME = (SELECT MAX(NAME) FROM [FM_OTHER_VALID] WHERE [TYPE] = 19)
                    )) AS A 
                    LEFT JOIN (SELECT * FROM [FCM_CONNECTION] WHERE FM_TYPE = 5) AS B ON A.SID = B.FM_ID 
                    LEFT JOIN [FM_GEO_DATA] AS C ON C.[FM_ID]=B.[FM_ID] AND C.[TYPE_ID]=5
                    LEFT JOIN [FM_OTHER_VALID] AS V ON V.[SID]=A.[VALID_VER]
                    LEFT JOIN [FM_C_OTHER_TYPE] AS O ON V.TYPE = O.SID and O.[SENSITIVE]=1
                    WHERE B.FC_ID = @SID
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@SID", _postdata.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.AssociateGreenNetworkFocus tmp = new InfoOverViewModel.AssociateGreenNetworkFocus();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Name = r["TypeName"].ToString();
                    tmp.FName = r["FTypeName"].ToString();
                    tmp.Manager = r["SUB_NAME"].ToString();
                    tmp.HasNew = "";

                    float ratio = 0;
                    bool tryratio = float.TryParse(r["FC_RATIO"].ToString(), out ratio);
                    if (tryratio == true)
                    {
                        tmp.Ratio = Math.Round(ratio * 100) + "%";
                    }
                    else
                    {
                        tmp.Ratio = "-%";
                    }

                    tmp.Wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public DataTable GetMergeAssociateLandMaps(InfoOverViewModel.PostQuery _postdata)
        {
            const string sql = @"
                SELECT geo.[SHAPE97].STAsText() AS WKT, forest.[WKNG], forest.[DIST],
                    wkng.[NAME] AS [WKNG_C], dist.[NAME] AS [DIST_C]
                FROM [FCM_CONNECTION] association
                INNER JOIN [FC_GEO_DATA] geo ON geo.[FC_ID]=association.[FC_ID]
                INNER JOIN [FM_FORESTRY_DATA] forest ON forest.[SID]=association.[FM_ID]
                LEFT JOIN [FM_C_WKNG] wkng ON wkng.[WID]=forest.[WKNG] AND wkng.[DIST]=forest.[DIST]
                LEFT JOIN [FM_C_DIST] dist ON dist.[DID]=forest.[DIST]
                WHERE association.[FM_TYPE]='1' AND forest.[WKNG]=@WKNG AND association.[FC_RATIO]>0.01
                    AND association.[FC_ID] IN (SELECT [SID] FROM [FC_VALID_LAND])";
            return baseDao.getDataTable(sql, new[] { new SqlParameter("@WKNG", _postdata.Wkng) });
        }

        public List<InfoOverViewModel.AssociateOption> GetAssociateOptionMaps(InfoOverViewModel.PostAssociateOption _postData)
        {
            List<InfoOverViewModel.AssociateOption> data = new List<InfoOverViewModel.AssociateOption>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FC_NOW_LAND_TEMP_97].[LAND_CODE], Convert(decimal(18,2),[REG_AREA]) as REG_AREA, [FC_NOW_LAND_TEMP_97].[REG_DATE], [FC_NOW_LAND_TEMP_97].[PM_NO], [FC_NOW_LAND_TEMP_97].[PC_NO],[FC_NOW_LAND_TEMP_97].[COUNTY_C] as CountyName, [FC_NOW_LAND_TEMP_97].[TOWN_C] as TownName, [FCM_CONNECTION].[FC_ID] as fcid, [FC_NOW_LAND_TEMP_97].[O_VER], [FC_NOW_LAND_TEMP_97].[VER],
                        [FC_NOW_LAND_TEMP_97].[LC_LASS_C] as LclassName, [FC_NOW_LAND_TEMP_97].[ZONING_C] as ZoningName, [FC_NOW_LAND_TEMP_97].[IS_URBAN], [FC_NOW_LAND_TEMP_97].[URBAN_TYPE], [FCM_CONNECTION].[UPDATETIME] as Updatetime, [FC_NOW_LAND_TEMP_97].[SEC_C], [FC_NOW_LAND_TEMP_97].[SEC_C_SUB], [FC_NOW_LAND_TEMP_97].[MANAGER] as owner_manage, [FC_NOW_LAND_TEMP_97].[OWN] as owner_type, [FC_NOW_LAND_TEMP_97].[SC_NO] as [SEC], [FC_NOW_LAND_TEMP_97].[UNIT_C], [FC_NOW_LAND_TEMP_97].[LAND_NUMBER], [FCM_CONNECTION].[FC_RATIO], [FCM_CONNECTION].[NEW_SID], [FC_NOW_LAND_TEMP_97].[SHAPE97].STAsText() as WKT
                    FROM [FCM_CONNECTION]
                    INNER JOIN [FC_NOW_LAND_TEMP_97] on [FCM_CONNECTION].[FC_ID] = [FC_NOW_LAND_TEMP_97].[SID] 
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                if (_postData.Find == null || _postData.Find == "fmid")
                {
                    strSQL += @"
                        WHERE [FCM_CONNECTION].[FM_TYPE]=@TYPE AND [FCM_CONNECTION].[FM_ID]=@FM_ID AND [FCM_CONNECTION].[FC_RATIO] > 0.01 AND ([FCM_CONNECTION].[REMOVED] <> '1' OR [FCM_CONNECTION].[REMOVED] is null)
                        ORDER BY [COUNTY_CODE], [TOWN_CODE], [SC_NO], [PM_NO], [PC_NO]
                    ";

                    p.Add(new SqlParameter("@TYPE", _postData.Type));
                    p.Add(new SqlParameter("@FM_ID", _postData.Fmid));
                }
                else if (_postData.Find == "dist")
                {
                    strSQL += @"
                        INNER JOIN [FM_PROTECTION_DATA] on [FM_PROTECTION_DATA].[SID]=[FCM_CONNECTION].[FM_ID]
                        INNER JOIN [FM_C_DIST] on [FM_C_DIST].[DID]=[FM_PROTECTION_DATA].[DIST]
                        WHERE [FCM_CONNECTION].[FM_TYPE]=@TYPE AND [FM_C_DIST].[NAME]=@FM_ID AND [FCM_CONNECTION].[FC_RATIO] > 0.01 AND ([FCM_CONNECTION].[REMOVED] <> '1' OR [FCM_CONNECTION].[REMOVED] is null)
                        ORDER BY [COUNTY_CODE], [TOWN_CODE], [SC_NO], [PM_NO], [PC_NO]
                    ";

                    p.Add(new SqlParameter("@TYPE", _postData.Type));
                    p.Add(new SqlParameter("@FM_ID", _postData.Fmid));
                }
                else if (_postData.Find == "allrange")
                {
                    strSQL += @"
                        INNER JOIN [FM_OTHER_DATA] on [FM_OTHER_DATA].[SID]=[FCM_CONNECTION].[FM_ID]
                        WHERE [FM_OTHER_DATA].[VALID_VER]=(SELECT [VALID_VER] FROM [FM_OTHER_DATA] WHERE [SID]=@FM_ID)
                        ORDER BY [COUNTY_CODE], [TOWN_CODE], [SC_NO], [PM_NO], [PC_NO]
                    ";

                    p.Add(new SqlParameter("@TYPE", _postData.Type));
                    p.Add(new SqlParameter("@FM_ID", _postData.Fmid));
                }

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.AssociateOption tmp = new InfoOverViewModel.AssociateOption();

                    tmp.Fcid = r["fcid"].ToString();
                    tmp.LandCode = r["LAND_CODE"].ToString();
                    tmp.CityName = r["CountyName"].ToString();
                    tmp.TownName = r["TownName"].ToString();
                    tmp.RegArea = r["REG_AREA"].ToString();
                    tmp.RegDate = r["REG_DATE"].ToString();
                    tmp.PmNo = r["PM_NO"].ToString();
                    tmp.PcNo = r["PC_NO"].ToString();
                    tmp.LandName = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.ZoningName = r["ZoningName"].ToString();
                    tmp.LclassName = r["LclassName"].ToString();
                    tmp.IsUrban = r["IS_URBAN"].ToString();
                    tmp.UrbanType = r["URBAN_TYPE"].ToString();
                    tmp.Own = r["owner_type"].ToString();
                    tmp.Manager = r["owner_manage"].ToString();
                    tmp.HasNew = r["NEW_SID"].ToString();
                    tmp.LandNo = r["LAND_NUMBER"].ToString();
                    tmp.Unit = r["UNIT_C"].ToString();
                    tmp.Sec = r["SEC"].ToString();
                    tmp.Wkt = r["WKT"].ToString();
                    tmp.Ratio = r["FC_RATIO"].ToString();
                    tmp.Version = r["VER"].ToString();
                    tmp.OVersion = r["O_VER"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        private const string ParcelShpSelect = @"
            SELECT [LAND_CODE], [COUNTY_C], [TOWN_C], [UNIT_C], [SEC_C], [SEC_C_SUB],
                CONVERT(decimal(18,2), [REG_AREA]) AS [REG_AREA], [REG_DATE], [ZONING_C], [LC_LASS_C],
                [IS_URBAN], [URBAN_TYPE], [VER], [O_VER], [MANAGER], [OWN], [PM_NO], [PC_NO],
                [SHAPE97].STAsText() AS [WKT]
            FROM [FC_NOW_LAND_TEMP_97]";

        private static ExportShpItem MapParcelShpItem(DataRow row)
        {
            return new ExportShpItem
            {
                LandCode = row["LAND_CODE"].ToString(),
                County = row["COUNTY_C"].ToString(),
                Town = row["TOWN_C"].ToString(),
                Unit = row["UNIT_C"].ToString(),
                LandName = FormatBatchSection(row["SEC_C"].ToString(), row["SEC_C_SUB"].ToString()),
                AreaHA = row["REG_AREA"].ToString(),
                RegDate = row["REG_DATE"].ToString(),
                ZoningName = row["ZONING_C"].ToString(),
                LclassName = row["LC_LASS_C"].ToString(),
                IsUrban = row["IS_URBAN"].ToString(),
                UrbanType = row["URBAN_TYPE"].ToString(),
                Version = row["VER"].ToString(),
                OVersion = row["O_VER"].ToString(),
                Manage = row["MANAGER"].ToString(),
                Own = row["OWN"].ToString(),
                PmNo = row["PM_NO"].ToString(),
                PcNo = row["PC_NO"].ToString(),
                Wkt = row["WKT"].ToString()
            };
        }

        public List<InfoOverViewModel.ExportShpItem> ExportSecShp(InfoOverViewModel.PostQuery _postData)
        {
            List<InfoOverViewModel.ExportShpItem> data = new List<InfoOverViewModel.ExportShpItem>();

            try
            {
                string strSQL = ParcelShpSelect + @"
                    WHERE [COUNTY_CODE]=(SELECT [COUNTY_CODE] FROM [FC_NOW_LAND_TEMP_97] WHERE [SID]=@SID) AND [TOWN_CODE]=(SELECT [TOWN_CODE] FROM [FC_NOW_LAND_TEMP_97] WHERE [SID]=@SID) 
                            AND [SC_CODE]=(SELECT [SC_CODE] FROM [FC_NOW_LAND_TEMP_97] WHERE [SID]=@SID)";

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow row in dt.Rows)
                    data.Add(MapParcelShpItem(row));
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.ExportShpItem> ExportSearchShp(InfoOverViewModel.PostQuery2 _postData)
        {
            List<InfoOverViewModel.ExportShpItem> data = new List<InfoOverViewModel.ExportShpItem>();
            var ids = (_postData?.Sid ?? Array.Empty<string>())
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Select(id => id.Trim())
                .Distinct()
                .ToArray();
            if (ids.Length == 0) return data;

            try
            {
                // SQL Server 每個命令最多 2100 個參數；分批讀取後合併成同一份 SHP。
                // 此處直接執行，讓任一批失敗時中止匯出，避免共用 getDataTable 吞掉例外後匯出部分結果。
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    foreach (var batch in ids.Chunk(1000))
                    {
                        using (SqlCommand command = conn.CreateCommand())
                        {
                            var names = batch.Select((id, index) => "@SID_" + index).ToArray();
                            command.CommandText = ParcelShpSelect + " WHERE [SID] IN (" + string.Join(",", names) + ")";
                            command.CommandTimeout = 60000;
                            for (int i = 0; i < batch.Length; i++)
                                command.Parameters.Add(new SqlParameter(names[i], batch[i]));

                            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                                adapter.Fill(dt);
                        }
                    }
                }

                foreach (DataRow row in dt.Rows)
                    data.Add(MapParcelShpItem(row));
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
                throw;
            }

            return data;
        }
        public string GetLastVersion()
        {
            string data = "";

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM [FC_VALID]
                    ORDER BY [SID] DESC
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    data = dt.Rows[0]["YEAR"].ToString() + "年" + dt.Rows[0]["MONTH"].ToString() + "月";
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.FcZoingItem> GetFcZoning()
        {
            List<InfoOverViewModel.FcZoingItem> data = new List<InfoOverViewModel.FcZoingItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT * FROM [FC_C_ZONING]
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.FcZoingItem tmp = new InfoOverViewModel.FcZoingItem();

                    tmp.Name = r["ZONING_C"].ToString();
                    tmp.Code = r["ZONING"].ToString();

                    data.Add(tmp);
                }

                InfoOverViewModel.FcZoingItem dtmp = new InfoOverViewModel.FcZoingItem();

                dtmp.Name = "未定義";
                dtmp.Code = "ZZ";

                data.Add(dtmp);
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public bool IsForestLand(InfoOverViewModel.PostQuery _postData)
        {
            bool data = false;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [SID] 
                    FROM [FC_FOREST_LAND]
                    WHERE [SID] = @SID;
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postData.Sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                if (dt.Rows.Count > 0)
                {
                    data = true;
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public InfoOverViewModel.FcNotificationList GetFcNotificationList(InfoOverViewModel.PostFcNotification _postdata)
        {
            InfoOverViewModel.FcNotificationList data = new InfoOverViewModel.FcNotificationList();
            data.List = new List<FcNotificationItem>();
            data.TotalCount = 0;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FC_NOTIFICATION_LIST].*, [US_ACCOUNT].[USER_NAME] 
                    FROM [FC_NOTIFICATION_LIST]
                    INNER JOIN [US_ACCOUNT] on [FC_NOTIFICATION_LIST].[USER_ID]=[US_ACCOUNT].[SID] 
                    WHERE [FC_ID] = @FC_ID;
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@FC_ID", _postdata.Fcid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                var user = baseDao.GetUser();
                foreach (DataRow r in dt.Rows)
                {
                    FcNotificationItem tmp = new FcNotificationItem();

                    tmp.Sid = r["SID"].ToString();
                    tmp.Fcid = r["FC_ID"].ToString();
                    tmp.Note = r["NOTE"].ToString();
                    tmp.UserName = r["USER_NAME"].ToString();

                    DateTime ctime = Convert.ToDateTime(r["CREATE_TIME"].ToString());
                    tmp.CreateTime = ctime.ToString("yyyy/MM/dd");

                    string userid = r["USER_ID"].ToString();
                    if (tmp.UserName == "系統管理者")
                    {
                        tmp.CanEdit = true;
                    }
                    else if (userid == user.Sid)
                    {
                        tmp.CanEdit = true;
                    }
                    else
                    {
                        tmp.CanEdit = false;
                    }

                    data.List.Add(tmp);
                }

                data.TotalCount = data.List.Count;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public String AddNewFcNotificationItem(InfoOverViewModel.FcNotificationItem _postdata)
        {
            String state = "ERROR";

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO [FC_NOTIFICATION_LIST]
                    (
                        [FC_ID], [LAND_CODE], [NOTE], [CREATE_TIME], [USER_ID]
                    )
                    VALUES
                    (
                        @FC_ID, @LAND_CODE, @NOTE, GETDATE(), @USER_ID
                    );
                ");

                var user = baseDao.GetUser();
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@FC_ID", _postdata.Fcid));
                p.Add(new SqlParameter("@LAND_CODE", _postdata.LandCode));
                p.Add(new SqlParameter("@NOTE", _postdata.Note));
                p.Add(new SqlParameter("@USER_ID", user.Sid));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());

                if (trans > 0) state = "OK";
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public String EditFcNotificationItem(InfoOverViewModel.FcNotificationItem _postdata)
        {
            String state = "ERROR";

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    UPDATE [FC_NOTIFICATION_LIST] 
                    SET [NOTE]=@NOTE 
                    WHERE [SID]=@SID;
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postdata.Sid));
                p.Add(new SqlParameter("@NOTE", _postdata.Note));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                if (trans > 0) state = "OK";
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public String DeleteFcNotificationItem(InfoOverViewModel.FcNotificationItem _postdata)
        {
            String state = "ERROR";

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    DELETE FROM [FC_NOTIFICATION_LIST] 
                    WHERE [SID]=@SID;
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", _postdata.Sid));

                int trans = baseDao.getExecuteNonQuery(strSQL, p.ToArray());
                if (trans > 0) state = "OK";
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public ExportShpItem GetDownloadQueryShp_Land(string sid)
        {
            var table = baseDao.getDataTable(ParcelShpSelect + " WHERE [SID]=@SID", new[] { new SqlParameter("@SID", sid) });
            return table.Rows.Count == 0 ? null : MapParcelShpItem(table.Rows[0]);
        }

        public DataTable GetDownloadQueryShp_ForForest(string sid)
        {
            DataTable dt = new DataTable();

            try
            {
                string strSQL = string.Empty;

                strSQL = string.Format(@"
                    SELECT [FM_GEO_DATA].[SHAPE97].STAsText() as WKT 
                    FROM [FM_FORESTRY_DATA]
                    INNER JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID]=1 AND [FM_ID]=[FM_FORESTRY_DATA].[SID]
                    WHERE [FM_FORESTRY_DATA].[SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", sid));

                dt = baseDao.getDataTable(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return dt;
        }
        public DataTable GetDownloadQueryShp_Project(string sid)
        {
            DataTable dt = new DataTable();

            try
            {
                string strSQL = string.Empty;

                strSQL = string.Format(@"
                    SELECT [FM_GEO_DATA].[SHAPE97].STAsText() as WKT 
                    FROM [FM_PROTECTION_DATA]
                    INNER JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID]=2 AND [FM_ID]=[FM_PROTECTION_DATA].[SID]
                    WHERE [FM_PROTECTION_DATA].[SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", sid));

                dt = baseDao.getDataTable(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return dt;
        }
        public DataTable GetDownloadQueryShp_Other(string sid)
        {
            DataTable dt = new DataTable();

            try
            {
                string strSQL = string.Empty;

                strSQL = string.Format(@"
                    SELECT [FM_GEO_DATA].[SHAPE97].STAsText() as WKT, [FM_C_OTHER_TYPE].[NAME] AS [TYPE_NAME]
                    FROM [FM_OTHER_DATA]
                    INNER JOIN [FM_GEO_DATA] on [FM_GEO_DATA].[TYPE_ID]=5 AND [FM_ID]=[FM_OTHER_DATA].[SID]
                    LEFT JOIN [FM_OTHER_VALID] ON [FM_OTHER_VALID].[SID]=[FM_OTHER_DATA].[VALID_VER]
                    LEFT JOIN [FM_C_OTHER_TYPE] ON [FM_C_OTHER_TYPE].[SID]=[FM_OTHER_VALID].[TYPE]
                    WHERE [FM_OTHER_DATA].[SID] = @SID 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@SID", sid));

                dt = baseDao.getDataTable(strSQL, p.ToArray());
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return dt;
        }
        public bool ClearFMLandTargetTest(InfoOverViewModel.PostUploadFMProtectionTest _postData)
        {
            bool state = false;

            try
            {
                // 刪除LAND
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [SID]
                    FROM [FM_AREA_SEARCH_GEO] 
                    WHERE [LIST_ID]=@listid;
                    DELETE FROM [FM_AREA_SEARCH_GEO] 
                    WHERE [LIST_ID]=@listid;
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@listid", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                String dSQL = @"
                    DELETE FROM [FM_AREA_SEARCH_LAND] 
                    WHERE [GEO_ID]=@gid;
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;
                foreach (DataRow r in dt.Rows)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    param.Add("@gid", r["SID"].ToString());

                    paramList.Add(param);

                    idx++;
                }

                long trans = baseDao.ExcuteByTransaction(dSQL, paramList.ToArray());

                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool UploadFMLandTarget(InfoOverViewModel.PostUploadFMProtectionTest _postData, String _path, Guid gid)
        {
            bool state = false;

            try
            {
                string out_path = _path;

                foreach (var file in _postData.files)
                {
                    if (file.Length > 0)
                    {
                        string ftype = Path.GetExtension(file.FileName);
                        if (ftype == ".shp" || ftype == ".prj" || ftype == ".dbf")
                        {
                            string in_path = $"Files\\Temp\\" + gid + "\\";
                            var path = Path.Combine(out_path, in_path);
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            string filename = file.FileName;
                            filename = Path.GetFileName(file.FileName);
                            string[] checkf = filename.Split('\\');

                            if (checkf.Length > 1)
                            {
                                filename = checkf[checkf.Length - 1];
                            }

                            string myUniqueFileName = string.Format(filename);

                            using (var stream = new FileStream(Path.Combine(path, myUniqueFileName), FileMode.Create))
                            {
                                file.CopyTo(stream);
                            };
                        }
                    }
                }

                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool ImportFMLandTestShp(string filename, InfoOverViewModel.PostUploadFMProtectionTest _postData)
        {
            bool state = false;
            if (!File.Exists(filename))
            {
                baseDao.WriteLog(filename + "找不到檔案");
                return false;
            }

            try
            {
                String prjFilename = Path.ChangeExtension(filename, ".prj");
                if (!File.Exists(prjFilename))
                {
                    baseDao.WriteLog(prjFilename + "找不到檔案");
                    return false;
                }

                Int32 nSRID = 4326;
                if (File.Exists(prjFilename))
                {
                    String strT = File.ReadAllText(prjFilename);
                    var csFact = new CoordinateSystemFactory();
                    ICoordinateSystem crs = csFact.CreateFromWkt(strT);
                    if (crs.Authority != null && crs.Authority.Equals("EPSG", StringComparison.OrdinalIgnoreCase))
                    {
                        nSRID = System.Convert.ToInt32(crs.AuthorityCode);
                    }
                    else
                    {
                        if (String.Compare("TWD_1997_TM_Taiwan", crs.Name, true) == 0)
                        {
                            nSRID = 3826;
                        }
                        else if (String.Compare("TWD_1997_TM_Penghu", crs.Name, true) == 0)
                        {
                            nSRID = 3825;
                        }
                        else if (crs.Name.StartsWith("TWD97", StringComparison.OrdinalIgnoreCase))
                        {
                            if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("121", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3826;
                            }
                            else if (crs.Name.Contains("TM2", StringComparison.OrdinalIgnoreCase) &&
                                crs.Name.Contains("119", StringComparison.OrdinalIgnoreCase))
                            {
                                nSRID = 3825;
                            }
                        }
                    }
                }

                // 由 NetTopologySuite 讀取 Shape
                GeometryFactory factory = new GeometryFactory();
                ShapefileDataReader shapeFileDataReader = new ShapefileDataReader(filename, factory);

                //Read through all records of the shapefile (geometry and attributes) into a feature collection 
                ArrayList features = new ArrayList();
                Int32 nCurrentIdx = 0;
                while (shapeFileDataReader.Read())
                {
                    Feature feature = new Feature();
                    Geometry geometry = shapeFileDataReader.Geometry;

                    geometry.SRID = nSRID;

                    feature.Geometry = geometry;
                    features.Add(feature);

                    nCurrentIdx++;
                }
                //Close and free up any resources
                shapeFileDataReader.Close();
                shapeFileDataReader.Dispose();

                // 清空 Source 用以等等暫存目標的資料
                string tSQL = string.Empty;
                tSQL = string.Format(@"
                    TRUNCATE TABLE RatioSource;
                ");

                List<Dictionary<String, Object>> pp = new List<Dictionary<String, Object>>();
                int trans = baseDao.getExecuteNonQuery(tSQL, pp.ToArray());

                String strSQL = @"
                    INSERT INTO [FM_AREA_SEARCH_GEO] 
                    (
                        [LIST_ID], [SHAPE84], [SHAPE97], [EPSG], [CREATETIME], [OBSOLETE], [XMIN84], [XMAX84], [YMIN84], [YMAX84], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        @sid, geometry::STGeomFromText(@SHAPE84, 4326).MakeValid(), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @EPSG, null, null, @XMIN84, @XMAX84, @YMIN84, @YMAX84, @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    );
                    INSERT INTO [RatioSource] 
                    (
                        [FC_ID], [SHAPE97], [XMIN97], [XMAX97], [YMIN97], [YMAX97]
                    )
                    VALUES
                    (
                        (SELECT MAX(SID) FROM [FM_AREA_SEARCH_GEO]), geometry::STGeomFromText(@SHAPE97, 3826).MakeValid(), @XMIN97, @XMAX97, @YMIN97, @YMAX97
                    );
                ";

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;

                foreach (Feature feature in features)
                {
                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    Geometry wgs84 = CoordinateTransform.ProjectGeometryToWGS84(feature.Geometry);
                    String strWKT = feature.Geometry.AsText(); // 由 AsText() 方法得到 WKT 字串
                    String strWGS84 = wgs84.AsText(); // 由 AsText() 方法得到 WKT 字串

                    param.Add("@sid", _postData.sid);
                    param.Add("@EPSG", feature.Geometry.SRID);
                    param.Add("@SHAPE84", strWGS84.Replace("Z", ""));

                    param.Add("@XMIN84", wgs84.EnvelopeInternal.MinX);
                    param.Add("@XMAX84", wgs84.EnvelopeInternal.MaxX);
                    param.Add("@YMIN84", wgs84.EnvelopeInternal.MinY);
                    param.Add("@YMAX84", wgs84.EnvelopeInternal.MaxY);

                    Geometry geometry97 = CoordinateTransform.ProjectGeomtryTo3826(wgs84);
                    String str97 = geometry97.AsText(); // 由 AsText() 方法得到 WKT 字串
                    param.Add("@SHAPE97", str97.Replace("Z", ""));

                    param.Add("@XMIN97", geometry97.EnvelopeInternal.MinX);
                    param.Add("@XMAX97", geometry97.EnvelopeInternal.MaxX);
                    param.Add("@YMIN97", geometry97.EnvelopeInternal.MinY);
                    param.Add("@YMAX97", geometry97.EnvelopeInternal.MaxY);

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == features.Count)
                    {
                        baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();

                        if (idx % 10000 == 0 || (idx + 1) == features.Count)
                            baseDao.WriteLog("處理" + (idx + 1).ToString() + "筆.");
                    }

                    idx++;
                }

                if (idx > 0) state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool CompareFMLandTestRatio(InfoOverViewModel.PostUploadFMProtectionTest _postData)
        {
            bool state = false;
            DateTime startTime = System.DateTime.Now;
            DateTime nowTime = System.DateTime.Now;

            try
            {
                String strSQL = $@"
                    SELECT T.FC_ID as targetid, S.FC_ID as sourceid,
                    T.SHAPE97.STBuffer(0.0000000001).STIntersection(S.SHAPE97).STArea() / T.SHAPE97.STArea() as RATIO 
                    FROM [FC_GEO_DATA] T, 
                    (
                      SELECT * FROM [RatioSource]
                    ) S
                    WHERE 
                    NOT
                       (
                          T.XMIN97 > S.XMAX97
                       OR T.XMAX97 < S.XMIN97
                       OR T.YMIN97 > S.YMAX97
                       OR T.YMAX97 < S.YMIN97
                       )
                    -- 兩者有相交
                    AND T.SHAPE97.STIntersects(S.SHAPE97) = 1
                ";

                List<Dictionary<String, Object>> sp = new List<Dictionary<String, Object>>();

                //取得交集
                DataTable dt = baseDao.getDataTable(strSQL);
                nowTime = System.DateTime.Now;
                TimeSpan tss = nowTime.Subtract(startTime);
                baseDao.WriteLog("取得交集" + tss.TotalSeconds + "秒");

                // 過濾並寫入FC_COMPARE_LIST
                // 使用者輸入的比例，預設為0.011
                double ratio = 0.011;
                if (_postData.checkratio != null)
                    ratio = Convert.ToDouble(_postData.checkratio) / 100;

                List<DataRow> drs = new List<DataRow>();
                RatioFilter(dt, drs, ratio);

                // 把資料寫進 FMT_PROTECTION_LAND
                int k = WriteToSearchLand(drs, _postData.fmid);

                nowTime = System.DateTime.Now;
                TimeSpan ts = nowTime.Subtract(startTime);
                baseDao.WriteLog("資料寫進 FM_AREA_SEARCH_GEO" + ts.TotalSeconds + "秒");
                state = true;
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return state;
        }
        public bool RatioFilter(DataTable dtFcmRatio, List<DataRow> drs, double ratio)
        {
            bool status = false;

            try
            {
                if (dtFcmRatio != null && dtFcmRatio.Rows != null && dtFcmRatio.Rows.Count > 0)
                {
                    Dictionary<String, String> dic = new Dictionary<String, String>(); // 建立 Dictionary 用以查詢是否重複
                    foreach (DataRow row in dtFcmRatio.Rows)
                    {
                        // 判斷是否重複
                        bool isContainsDic = dic.ContainsKey(row["targetid"].ToString() + "_" + row["sourceid"].ToString());
                        if (isContainsDic == true)
                        {
                            continue;
                        }

                        Double dRatio = Convert.ToDouble(row["RATIO"]);

                        //if (dRatio >= 0.011)
                        if (dRatio >= ratio)
                        {
                            drs.Add(row);
                            dic.Add(row["targetid"].ToString() + "_" + row["sourceid"].ToString(), "");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public List<ProjectManagementModel.FMProtectionTestHistroyItem> GetFMLandTargetTest(ProjectManagementModel.PostEditFMProtectionTest _postData, bool? exportwkt = false)
        {
            List<ProjectManagementModel.FMProtectionTestHistroyItem> data = new List<ProjectManagementModel.FMProtectionTestHistroyItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FM_AREA_SEARCH_LAND].[SID], [FM_AREA_SEARCH_LAND].[PARTIAL], [FM_AREA_SEARCH_LAND].[REMOVED], [FC_NOW_LAND_TEMP_84].[LAND_CODE], [FC_NOW_LAND_TEMP_84].[PM_NO], [FC_NOW_LAND_TEMP_84].[PC_NO], Convert(decimal(18,2),[FC_NOW_LAND_TEMP_84].[REG_AREA]) as REG_AREA,
                    [FC_NOW_LAND_TEMP_84].[SEC_C], [FC_NOW_LAND_TEMP_84].[SEC_C_SUB], [FM_AREA_SEARCH_LAND].[FC_RATIO], [FC_NOW_LAND_TEMP_84].[COUNTY_C] as CountyName, [FC_NOW_LAND_TEMP_84].[TOWN_C] as TownName, [FC_NOW_LAND_TEMP_84].[LC_LASS_C] as LclassName, [FC_NOW_LAND_TEMP_84].[ZONING_C] as ZoningName,
                    [FC_NOW_LAND_TEMP_84].[MANAGER] as owner_manage, [FC_NOW_LAND_TEMP_84].[OWN] as owner_type, [FMT_PROTECTION_LIST].[UPDATETIME] as Updatetime,
                    [FC_NOW_LAND_TEMP_84].[SHAPE84].STAsText() as WKT, [FC_NOW_LAND_TEMP_84].[SID] as fc_id, [FC_NOW_LAND_TEMP_84].[LAND_NUMBER], [FC_NOW_LAND_TEMP_84].[UNIT_CODE], [FC_NOW_LAND_TEMP_84].[SC_NO], [FC_NOW_LAND_TEMP_84].[EPSG]
                    FROM [FMT_PROTECTION_LIST]
                    INNER JOIN [FMT_PROTECTION_GEO] on [FMT_PROTECTION_GEO].[LIST_ID]=[FMT_PROTECTION_LIST].[SID] 
                    INNER JOIN [FM_AREA_SEARCH_LAND] on [FM_AREA_SEARCH_LAND].[GEO_ID]=[FMT_PROTECTION_GEO].[SID] 
                    INNER JOIN [FC_NOW_LAND_TEMP_84] on [FC_NOW_LAND_TEMP_84].[SID]=[FM_AREA_SEARCH_LAND].[FC_ID]
                    
                    WHERE [FMT_PROTECTION_LIST].[SID]=@sid
                ");

                List<SqlParameter> p = new List<SqlParameter>();

                p.Add(new SqlParameter("@sid", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                string lSQL = @"
                    SELECT [FC_ID]
                    FROM [FM_AREA_SEARCH_LAND]
                    WHERE [GEO_ID] IN (
                        SELECT [SID] FROM [FM_AREA_SEARCH_GEO]
                        WHERE [LIST_ID] = (SELECT MAX(SID) 
                        FROM [FM_AREA_SEARCH_LAND] 
                        WHERE [FM_ID] = @fmid AND [FINISHTIME] is not null)
                    ) AND ([REMOVED] IS NULL OR [REMOVED] <> 1)
                ";

                List<SqlParameter> p2 = new List<SqlParameter>();

                p2.Add(new SqlParameter("@fmid", _postData.fmid));

                DataTable dt2 = baseDao.getDataTable(lSQL, p2.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    ProjectManagementModel.FMProtectionTestHistroyItem tmp = new ProjectManagementModel.FMProtectionTestHistroyItem();

                    tmp.sid = r["SID"].ToString();
                    tmp.landcode = r["LAND_CODE"].ToString();
                    tmp.pm_no = r["PM_NO"].ToString();
                    tmp.pc_no = r["PC_NO"].ToString();
                    tmp.landname = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.ratio = r["FC_RATIO"].ToString();
                    tmp.cityname = r["CountyName"].ToString();
                    tmp.townname = r["TownName"].ToString();
                    tmp.zoingname = r["ZoningName"].ToString();
                    tmp.lclassname = r["LclassName"].ToString();
                    tmp.areaha = r["REG_AREA"].ToString();
                    tmp.updatetime = r["Updatetime"].ToString();
                    tmp.ownertype = r["owner_type"].ToString();
                    tmp.ownermanage = r["owner_manage"].ToString();
                    tmp.landno = r["LAND_NUMBER"].ToString();
                    tmp.unit = r["UNIT_CODE"].ToString();
                    tmp.sec = r["SC_NO"].ToString();
                    tmp.epsg = r["EPSG"].ToString();

                    bool alreadyhas = false;
                    foreach (DataRow r2 in dt2.Rows)
                    {
                        if (r2["FC_ID"].ToString() == r["fc_id"].ToString())
                        {
                            alreadyhas = true;
                        }
                    }
                    if (alreadyhas == true)
                    {
                        tmp.status = "存續";
                    }
                    else
                    {
                        tmp.status = "新增";
                    }


                    if (r["PARTIAL"].ToString() == "" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "整筆";
                    }
                    else if (r["PARTIAL"].ToString() == "True" && r["REMOVED"].ToString() == "")
                    {
                        tmp.attr = "之內";
                    }
                    else
                    {
                        tmp.attr = "排除";
                    }

                    if (exportwkt == true)
                        tmp.wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                baseDao.WriteLog(ex.ToString());
            }

            return data;
        }
        public int WriteToSearchLand(List<DataRow> drs, string fmid)
        {
            int status = -1;

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    INSERT INTO [FM_AREA_SEARCH_LAND] 
                    (
                        [GEO_ID], [FC_ID], [FM_TYPE], [FM_ID], [FC_RATIO], [PARTIAL], [REMOVED]
                    )
                    VALUES
                    (
                        @GEO_ID, @FC_ID, 2, @fmid, @FC_RATIO, @PARTIAL, @REMOVED
                    );
                ");

                List<Dictionary<String, Object>> paramList = new List<Dictionary<String, Object>>();
                int idx = 0;

                foreach (DataRow r in drs)
                {
                    if (r["targetid"].ToString() == r["sourceid"].ToString()) continue;

                    Dictionary<String, Object> param = new Dictionary<String, Object>();

                    param.Add("@FC_ID", r["targetid"].ToString());
                    param.Add("@GEO_ID", r["sourceid"].ToString());
                    param.Add("@FC_RATIO", r["RATIO"].ToString());
                    param.Add("@fmid", fmid);

                    Double ratio;
                    bool dparse = Double.TryParse(r["RATIO"].ToString(), out ratio);
                    if (dparse == true)
                    {
                        if (ratio >= 0.9) // 整筆
                        {
                            param.Add("@PARTIAL", DBNull.Value);
                            param.Add("@REMOVED", DBNull.Value);
                        }
                        else if (0.1 <= ratio && ratio < 0.9) //之內
                        {
                            param.Add("@PARTIAL", "1");
                            param.Add("@REMOVED", DBNull.Value);
                        }
                        else if (ratio < 0.1) //排除
                        {
                            param.Add("@PARTIAL", DBNull.Value);
                            param.Add("@REMOVED", "1");
                        }
                    }
                    else //排除
                    {
                        param.Add("@PARTIAL", DBNull.Value);
                        param.Add("@REMOVED", "1");
                    }

                    paramList.Add(param);

                    //每100筆處理一次
                    if ((idx != 0 && idx % 100 == 0) || (idx + 1) == drs.Count)
                    {
                        long t = baseDao.ExcuteByTransaction(strSQL, paramList.ToArray());
                        paramList = new List<Dictionary<String, Object>>();
                    }

                    idx++;
                }
                status = idx;
            }
            catch (Exception ex)
            {
                WriteLog(ex.StackTrace.ToString());
            }

            return status;
        }
        public List<InfoOverViewModel.FMLandAreaItem> GetFMLandArea(InfoOverViewModel.PostFMProtectionLand _postData)
        {
            List<InfoOverViewModel.FMLandAreaItem> data = new List<InfoOverViewModel.FMLandAreaItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT  [FM_AREA_SEARCH_LAND].[SID],  [FM_AREA_SEARCH_LAND].[PARTIAL],  [FM_AREA_SEARCH_LAND].[REMOVED], [FC_NOW_LAND_TEMP_84].[LAND_CODE], [FC_NOW_LAND_TEMP_84].[PM_NO], [FC_NOW_LAND_TEMP_84].[PC_NO],
                        [FC_NOW_LAND_TEMP_84].[SEC_C], [FC_NOW_LAND_TEMP_84].[SEC_C_SUB],  [FM_AREA_SEARCH_LAND].[FC_RATIO], [FC_NOW_LAND_TEMP_84].[COUNTY_C] as CountyName, [FC_NOW_LAND_TEMP_84].[TOWN_C] as TownName, [FC_NOW_LAND_TEMP_84].[LC_LASS_C] as LclassName, [FC_NOW_LAND_TEMP_84].[ZONING_C] as ZoningName,
                        [FC_NOW_LAND_TEMP_84].[MANAGER] as owner_manage, [FC_NOW_LAND_TEMP_84].[OWN] as owner_type, Convert(decimal(18,2),[FC_NOW_LAND_TEMP_84].[REG_AREA]) as REG_AREA, [FC_NOW_LAND_TEMP_84].[REG_DATE], [FC_NOW_LAND_TEMP_84].[O_VER], [FC_NOW_LAND_TEMP_84].[VER],
                        [FC_NOW_LAND_TEMP_84].[SHAPE84].STAsText() as WKT, [FC_NOW_LAND_TEMP_84].[LAND_NUMBER], [FC_NOW_LAND_TEMP_84].[UNIT_CODE], [FC_NOW_LAND_TEMP_84].[UNIT_C], [FC_NOW_LAND_TEMP_84].[IS_URBAN], [FC_NOW_LAND_TEMP_84].[URBAN_TYPE], [FC_NOW_LAND_TEMP_84].[SC_NO], [FC_NOW_LAND_TEMP_84].[EPSG], [FC_NOW_LAND_TEMP_84].[SID] as Nowid,
                        [FC_NOW_LAND_TEMP_97].[SHAPE97].STAsText() as WKT97
                    FROM [FM_AREA_SEARCH_GEO]
                    INNER JOIN [FM_AREA_SEARCH_LAND] on  [FM_AREA_SEARCH_LAND].[GEO_ID]=[FM_AREA_SEARCH_GEO].[SID] 
                    LEFT JOIN [FC_NOW_LAND_TEMP_84] on [FC_NOW_LAND_TEMP_84].[SID]= [FM_AREA_SEARCH_LAND].[FC_ID]
                    LEFT JOIN [FC_NOW_LAND_TEMP_97] on [FC_NOW_LAND_TEMP_97].[SID]= [FM_AREA_SEARCH_LAND].[FC_ID]

                    WHERE [FM_AREA_SEARCH_GEO].[LIST_ID]=@sid AND [FC_NOW_LAND_TEMP_84].[LAND_CODE] is not null
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@sid", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.FMLandAreaItem tmp = new InfoOverViewModel.FMLandAreaItem();

                    tmp.sid = r["SID"].ToString();
                    tmp.landcode = r["LAND_CODE"].ToString();
                    tmp.pm_no = r["PM_NO"].ToString();
                    tmp.pc_no = r["PC_NO"].ToString();
                    tmp.landname = r["SEC_C"].ToString() + "段" + (r["SEC_C_SUB"].ToString() == "" ? "" : r["SEC_C_SUB"].ToString() + "小段");
                    tmp.ratio = r["FC_RATIO"].ToString();
                    tmp.cityname = r["CountyName"].ToString();
                    tmp.townname = r["TownName"].ToString();
                    tmp.zoingname = r["ZoningName"].ToString();
                    tmp.lclassname = r["LclassName"].ToString();
                    tmp.areaha = r["REG_AREA"].ToString();
                    tmp.regdate = r["REG_DATE"].ToString();
                    tmp.ownertype = r["owner_type"].ToString();
                    tmp.ownermanage = r["owner_manage"].ToString();
                    tmp.landno = r["LAND_NUMBER"].ToString();
                    tmp.unit = r["UNIT_CODE"].ToString();
                    tmp.unitName = r["UNIT_C"].ToString();
                    tmp.isUrban = r["IS_URBAN"].ToString();
                    tmp.urbanType = r["URBAN_TYPE"].ToString();
                    tmp.sec = r["SC_NO"].ToString();
                    tmp.epsg = r["EPSG"].ToString();
                    tmp.ver = r["VER"].ToString();
                    tmp.over = r["O_VER"].ToString();

                    tmp.wkt = r["WKT"].ToString();
                    tmp.wkt97 = r["WKT97"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }
        public List<InfoOverViewModel.FMLandAreaItem> GetUploadFMLandArea(InfoOverViewModel.PostFMProtectionLand _postData)
        {
            List<InfoOverViewModel.FMLandAreaItem> data = new List<InfoOverViewModel.FMLandAreaItem>();

            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [FM_AREA_SEARCH_GEO].[SID], [FM_AREA_SEARCH_GEO].[SHAPE84].STAsText() as WKT
                    FROM [FM_AREA_SEARCH_GEO] 
                    WHERE  [FM_AREA_SEARCH_GEO].[LIST_ID]=@sid 
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@sid", _postData.sid));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());

                foreach (DataRow r in dt.Rows)
                {
                    InfoOverViewModel.FMLandAreaItem tmp = new InfoOverViewModel.FMLandAreaItem();

                    tmp.sid = r["SID"].ToString();
                    
                    tmp.wkt = r["WKT"].ToString();

                    data.Add(tmp);
                }
            }
            catch (Exception ex)
            {
                WriteLog(ex.StackTrace.ToString());
            }

            return data;
        }

        public string GetUnitCode(string unit)
        {
            string unitcode = string.Empty;
            try
            {
                string strSQL = string.Empty;
                strSQL = string.Format(@"
                    SELECT [SID], [UNIT_C], [UNIT]
                    FROM [FC_C_UNIT]
                    WHERE [UNIT_C] = @unit    
                ");

                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@unit", unit));

                DataTable dt = baseDao.getDataTable(strSQL, p.ToArray());
                
                if (dt.Rows.Count > 0)
                {
                    unitcode = dt.Rows[0]["UNIT"].ToString();
                }
            }
            catch (Exception ex)
            {
                WriteLog(ex.StackTrace.ToString());
            }

            return unitcode;
        }
    }
}
