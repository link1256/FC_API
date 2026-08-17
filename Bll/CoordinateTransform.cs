using GeoAPI.CoordinateSystems.Transformations;
using NetTopologySuite.Geometries;
using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;
using System;

namespace TestShapeFile
{
    public class CoordinateTransform
    {
        private static String _WKT3825 = "PROJCS[\"TWD_1997_TM_Penghu\",GEOGCS[\"GCS_TWD_1997\",DATUM[\"D_TWD_1997\",SPHEROID[\"GRS_1980\",6378137,298.257222101]],PRIMEM[\"Greenwich\",0],UNIT[\"Degree\",0.0174532925199433],AUTHORITY[\"EPSG\",\"3824\"]],PROJECTION[\"Transverse_Mercator\",AUTHORITY[\"SG\",\"1\"]],PARAMETER[\"Latitude_Of_Origin\",0],PARAMETER[\"Central_Meridian\",119],PARAMETER[\"Scale_Factor\",0.9999],PARAMETER[\"False_Easting\",250000],PARAMETER[\"False_Northing\",0],UNIT[\"Meter\",1],AUTHORITY[\"EPSG\",\"3825\"]]";
        private static String _WKT3826 = "PROJCS[\"TWD_1997_TM_Taiwan\",GEOGCS[\"GCS_TWD_1997\",DATUM[\"D_TWD_1997\",SPHEROID[\"GRS_1980\",6378137,298.257222101]],PRIMEM[\"Greenwich\",0],UNIT[\"Degree\",0.0174532925199433],AUTHORITY[\"EPSG\",\"3824\"]],PROJECTION[\"Transverse_Mercator\",AUTHORITY[\"SG\",\"1\"]],PARAMETER[\"Latitude_Of_Origin\",0],PARAMETER[\"Central_Meridian\",121],PARAMETER[\"Scale_Factor\",0.9999],PARAMETER[\"False_Easting\",250000],PARAMETER[\"False_Northing\",0],UNIT[\"Meter\",1],AUTHORITY[\"EPSG\",\"3826\"]]";

        private static ICoordinateTransformation _TransFrom3825 = null;
        private static ICoordinateTransformation _TransFrom3826 = null;
        private static ICoordinateTransformation _TransForm4326_3825 = null;
        private static ICoordinateTransformation _TransForm4326_3826 = null;
        private static ICoordinateTransformation _TransFrom3857_4326 = null;

        public enum EnumEPSG
        {
            NONE = 0,
            EPSG3857 = 3857,
            EPSG4326 = 4326,
            EPSG3825 = 3825,
            EPSG3826 = 3826,
        }

        static CoordinateTransform()
        {
            Init();
        }

        private static void Init()
        {
            if (_TransFrom3825 == null && _TransFrom3826 == null)
            {
                var csFact = new CoordinateSystemFactory();
                var ctFact = new CoordinateTransformationFactory();

                var cs3825 = csFact.CreateFromWkt(_WKT3825);
                var cs3826 = csFact.CreateFromWkt(_WKT3826);
                var cs4326 =GeographicCoordinateSystem.WGS84;
                var cs3857 = ProjNet.CoordinateSystems.ProjectedCoordinateSystem.WebMercator;

                // Transformation
                _TransFrom3825 = ctFact.CreateFromCoordinateSystems(cs3825, cs4326);
                _TransFrom3826 = ctFact.CreateFromCoordinateSystems(cs3826, cs4326);
                _TransForm4326_3825 = ctFact.CreateFromCoordinateSystems(cs4326, cs3825);
                _TransForm4326_3826 = ctFact.CreateFromCoordinateSystems(cs4326, cs3826);
                _TransFrom3857_4326 = ctFact.CreateFromCoordinateSystems(cs3857, cs4326);
            }
        }

        public static Geometry ProjectGeometryToWGS84(Geometry geom)
        {
            Geometry geomProjected = null;
            if (geom.SRID == 3826)
            {
                geomProjected = Transform(geom, _TransFrom3826);
            }
            else if (geom.SRID == 3825)
            {
                geomProjected = Transform(geom, _TransFrom3825);
            }
            else if (geom.SRID == 3857)
            {
                geomProjected = Transform(geom, _TransFrom3857_4326);
            }
            return geomProjected;
        }

        public static Geometry ProjectGeomtryTo3826(Geometry geom)
        {
            Geometry geomProjected = null;
            geomProjected = Transform(geom, _TransForm4326_3826);

            return geomProjected;
        }

        public static Geometry ProjectGeomtryTo3825(Geometry geom)
        {
            Geometry geomProjected = null;
            geomProjected = Transform(geom, _TransForm4326_3825);

            return geomProjected;
        }

        static Geometry Transform(Geometry geom, ICoordinateTransformation transform)
        {
            geom = geom.Copy();
            geom.Apply(new MTF(transform));
            return geom;
        }

        sealed class MTF :ICoordinateSequenceFilter
        {
            private readonly ICoordinateTransformation _mathTransform;

            public MTF(ICoordinateTransformation mathTransform) => _mathTransform = mathTransform;

            public bool Done => false;
            public bool GeometryChanged => true;
            public void Filter(CoordinateSequence seq, int i)
            {
                double x = seq.GetX(i);
                double y = seq.GetY(i);
                double z = seq.GetZ(i);
                double[] xyz = { x, y, z };
                double[] ret = _mathTransform.MathTransform.Transform(xyz);
                seq.SetX(i, ret[0]);
                seq.SetY(i, ret[1]);
                seq.SetZ(i, ret[2]);
            }
        }
    }
}
