using System;
using System.Linq;
using NetTopologySuite.Features;

namespace Cadastral.Util
{
    internal static class ScopeShpAttributes
    {
        public static AttributesTable Protection(string year, string pfid, string type, string dist,
            string distName, string area, string edition, string id)
        {
            var attributes = new AttributesTable();
            attributes.Add("Year", year ?? "");
            attributes.Add("PFID", pfid ?? "");
            var types = (type ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            attributes.Add("PF_C", string.Join(",", types.Distinct().OrderBy(value => value, StringComparer.Ordinal)));
            attributes.Add("DIST", dist ?? "");
            attributes.Add("DIST_C", distName ?? "");
            attributes.Add("Area_ha", area ?? "");
            attributes.Add("Edition", edition ?? "");
            attributes.Add("FM_ID", id ?? "");
            return attributes;
        }

        public static AttributesTable Forest(string wkng, string compartment, string dist, string wkngName,
            string distName, string area, string edition, string id)
        {
            var attributes = new AttributesTable();
            attributes.Add("WKNG", wkng ?? "");
            attributes.Add("CMPT", compartment ?? "");
            attributes.Add("DIST", dist ?? "");
            attributes.Add("WKNG_C", wkngName ?? "");
            attributes.Add("DIST_C", distName ?? "");
            attributes.Add("Area_ha", area ?? "");
            attributes.Add("Edition", edition ?? "");
            attributes.Add("FM_ID", id ?? "");
            return attributes;
        }

        public static AttributesTable Other(string manager, string name, string subName, string note,
            string area, string edition, string announce, string typeName, string id)
        {
            var attributes = new AttributesTable();
            attributes.Add("MANAGER", manager ?? "");
            attributes.Add("NAME", name ?? "");
            attributes.Add("SUB_NAME", subName ?? "");
            attributes.Add("NOTE", note ?? "");
            attributes.Add("Area_ha", area ?? "");
            attributes.Add("Edition", edition ?? "");
            attributes.Add("Announce", announce ?? "");
            attributes.Add("TYPE_NAME", typeName ?? "");
            attributes.Add("FM_ID", id ?? "");
            return attributes;
        }
    }
}
