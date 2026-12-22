using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Utilities;
using NetTopologySuite.IO.Esri;
using NetTopologySuite.IO.Esri.Dbf;
using NetTopologySuite.IO.Esri.Dbf.Fields;
using NetTopologySuite.IO.Esri.Shapefiles.Readers;
using NetTopologySuite.IO.Esri.Shapefiles.Writers;

namespace Cadastral.Util
{
    internal static class ShapefileIO
    {
        static ShapefileIO()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        public static Encoding Big5 => Encoding.GetEncoding(950);

        public static IEnumerable<Feature> ReadFeatures(string path, string dbfPath, int srid, Encoding encoding)
        {
            using var shp = File.OpenRead(path);
            using var dbf = File.OpenRead(dbfPath);
            using var reader = Shapefile.OpenRead(shp, dbf, new ShapefileReaderOptions
            {
                Factory = new GeometryFactory(new PrecisionModel(), srid),
                Encoding = encoding
            });
            while (reader.Read(out bool deleted, out Feature feature))
            {
                if (deleted) continue;

                // 舊匯入流程使用 DataRow，空值的 ToString() 會回傳空字串。
                var attributes = new AttributesTable();
                foreach (string name in feature.Attributes.GetNames())
                    attributes.Add(name, feature.Attributes[name] ?? DBNull.Value);
                yield return new Feature(feature.Geometry, attributes);
            }
        }

        public static Geometry[] ReadGeometries(string path, int srid, bool repairInvalidPolygons = false)
        {
            var options = new ShapefileReaderOptions
            {
                Factory = new GeometryFactory(new PrecisionModel(), srid)
            };

            try
            {
                return Shapefile.ReadAllGeometries(path, options);
            }
            catch (ShapefileException ex) when (repairInvalidPolygons)
            {
                // 保留讀入的環，避免讀取器的修復模式直接略過無效環。
                options.GeometryBuilderMode = GeometryBuilderMode.IgnoreInvalidShapes;
                var geometries = Shapefile.ReadAllGeometries(path, options);
                if (geometries.Length == 0)
                    throw new InvalidDataException("SHP 內沒有可修復的多邊形。", ex);

                for (int i = 0; i < geometries.Length; i++)
                {
                    var geometry = geometries[i];
                    if (geometry is not IPolygonal || geometry.IsEmpty)
                        throw new InvalidDataException($"SHP 讀取順序第 {i + 1} 筆圖徵無法還原成多邊形。", ex);

                    if (geometry.IsValid)
                        continue;

                    var fixedGeometry = new GeometryFixer(geometry) { KeepCollapsed = true }.GetResult();
                    if (fixedGeometry is not IPolygonal || fixedGeometry.IsEmpty || !fixedGeometry.IsValid)
                        throw new InvalidDataException($"SHP 讀取順序第 {i + 1} 筆多邊形修復後仍無法使用。", ex);

                    geometries[i] = fixedGeometry;
                }

                return geometries;
            }
        }

        public static (int Count, List<string> Names) ReadDbfSummary(string path, Encoding encoding)
        {
            using var reader = new DbfReader(path, encoding);
            var names = reader.Fields.Select(field => field.Name).ToList();
            int count = 0;
            while (reader.Read(out bool deleted))
                if (!deleted) count++;
            return (count, names);
        }

        public static void Write(string path, IReadOnlyList<IFeature> features)
        {
            if (features.Count == 0)
                throw new InvalidOperationException("沒有可匯出的 SHP 圖徵。");

            var options = new ShapefileWriterOptions(Shapefile.GetShapeType(features[0].Geometry))
            {
                Encoding = Encoding.UTF8
            };
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var attributes = new List<(string Name, DbfField Field)>();
            foreach (string name in features[0].Attributes.GetNames())
            {
                string dbfName = GetUniqueFieldName(name, names);
                object sample = features[0].Attributes[name];
                DbfField field = sample switch
                {
                    null or DBNull or string => options.AddCharacterField(dbfName, 254),
                    int => options.AddNumericInt32Field(dbfName),
                    long => options.AddNumericInt64Field(dbfName),
                    _ => options.AddField(dbfName, sample.GetType())
                };
                attributes.Add((name, field));
            }

            using var writer = Shapefile.OpenWrite(path + ".shp", options);
            foreach (var feature in features)
            {
                writer.Geometry = feature.Geometry;
                foreach (var attribute in attributes)
                {
                    object value = feature.Attributes[attribute.Name];
                    attribute.Field.Value = value is DBNull ? null : value;
                }
                writer.Write();
            }
        }

        private static string GetUniqueFieldName(string name, HashSet<string> names)
        {
            const int maxBytes = 10;
            string abbreviated = TruncateName(name, maxBytes);
            if (names.Add(abbreviated)) return abbreviated;

            for (int index = 2; ; index++)
            {
                string suffix = "_" + index.ToString(CultureInfo.InvariantCulture);
                string candidate = TruncateName(name, maxBytes - suffix.Length) + suffix;
                if (names.Add(candidate)) return candidate;
            }
        }

        private static string TruncateName(string name, int maxBytes)
        {
            int length = 0;
            foreach (var rune in name.EnumerateRunes())
            {
                if (rune.Utf8SequenceLength > maxBytes) break;
                maxBytes -= rune.Utf8SequenceLength;
                length += rune.Utf16SequenceLength;
            }
            return name[..length];
        }
    }
}
