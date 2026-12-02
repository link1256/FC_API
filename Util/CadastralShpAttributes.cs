using NetTopologySuite.Features;

namespace Cadastral.Util
{
    internal static class CadastralShpAttributes
    {
        public static AttributesTable Create(InfoOverViewModel.ExportShpItem land)
        {
            string main = (land.PmNo ?? "").Trim();
            string sub = (land.PcNo ?? "").Trim();
            string simpleMain = main.TrimStart('0');
            string simpleSub = sub.TrimStart('0');
            string landNumber = main.Length == 0 && sub.Length == 0
                ? ""
                : main.PadLeft(4, '0') + "-" + sub.PadLeft(4, '0');
            string simpleNumber = simpleSub.Length == 0 ? simpleMain : simpleMain + "-" + simpleSub;

            var attributes = new AttributesTable();
            attributes.Add("地籍編", land.LandCode ?? "");
            attributes.Add("縣市", land.County ?? "");
            attributes.Add("鄉鎮", land.Town ?? "");
            attributes.Add("地段", land.LandName ?? "");
            attributes.Add("地號", landNumber);
            attributes.Add("地號簡", simpleNumber);
            attributes.Add("登記面", land.AreaHA ?? "");
            attributes.Add("登記日", land.RegDate ?? "");
            attributes.Add("使用分", land.ZoningName ?? "");
            attributes.Add("使用類", land.LclassName ?? "");
            attributes.Add("計畫區", land.IsUrban ?? "");
            attributes.Add("計畫類", land.UrbanType ?? "");
            attributes.Add("事務所", land.Unit ?? "");
            attributes.Add("地版本", land.Version ?? "");
            attributes.Add("管理單", land.Manage ?? "");
            attributes.Add("權屬類", land.Own ?? "");
            attributes.Add("權版本", land.OVersion ?? "");
            return attributes;
        }
    }
}
