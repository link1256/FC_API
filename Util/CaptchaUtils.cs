using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Cadastral
{
    public class CaptchaUtils
    {
        /// <summary>
        /// 圖片寬度
        /// </summary>
        private const int ImageWidth = 140;

        /// <summary>
        /// 圖片高度
        /// </summary>
        private const int ImageHeight = 50;

        /// <summary>
        /// 數值越高越亮 越低越暗 0-255
        /// </summary>
        private const int TextColorDepth = 80;

        /// <summary>
        /// 數值越高越亮 越低越暗 0-255
        /// </summary>
        private const int InterferenceColorDepth = 200;

        private const int FontSizePx = 25;
        private const int MaxTextY = 45;
        private const int MinTextY = 5;

        /// <summary>
        /// 驗證碼會隨機產生的數字。
        /// </summary>
        private const string Chars = "0123456789";

        /// <summary>
        /// 亂數產生器
        /// </summary>
        private readonly Random random = new Random();

        /// <summary>
        /// 隨機每個驗證碼字元的字體列表
        /// </summary>
        private static readonly SKTypeface[] Typefaces = new string[] {
                        "Arial", "Arial Black", "Calibri", "Cambria", "Verdana",
                        "Trebuchet MS", "Palatino Linotype", "Georgia", "Constantia",
                        "Consolas", "Comic Sans MS", "Century Gothic", "Candara",
                        "Courier New", "Times New Roman"
                    }.Select(f => SKTypeface.FromFamilyName(f, SKFontStyle.BoldItalic)).ToArray();


        /// <summary>
        /// 產生驗證碼的圖片
        /// </summary>
        /// <param name="text">驗證碼</param>
        /// <returns>圖片</returns>
        public byte[] GenerateCaptchaImage(string text)
        {
            using var bmpOut = new SKBitmap(ImageWidth, ImageHeight);
            float orientationAngle = random.Next(0, 359);
            using var canvas = new SKCanvas(bmpOut);
            canvas.DrawColor(new SKColor(255, 255, 255));

            InterferenceText(canvas, text);
            InterferenceLines(canvas, text.Length * 2);

            ArraySegment<byte> bmpBytes;
            using var image = SKImage.FromBitmap(bmpOut);
            using var encoded = image.Encode(SKEncodedImageFormat.Png, 70);
            using (var ms = new MemoryStream())
            {
                encoded.SaveTo(ms);
                ms.TryGetBuffer(out bmpBytes);
                bmpOut.Dispose();
                ms.Dispose();
            }

            return bmpBytes.ToArray();
        }

        public string GenerateCaptchaImageDataUrl(string text)
        {
            return "data:image/gif;base64," + Convert.ToBase64String(GenerateCaptchaImage(text));
        }

        /// <summary>
        /// 隨機產生驗證碼
        /// </summary>
        /// <param name="textLength">要幾個字元</param>
        /// <returns>驗證碼</returns>
        public string GenerateRandomText(int textLength)
        {
            var result = new string(Enumerable.Repeat(Chars, textLength)
                  .Select(s => s[random.Next(s.Length)]).ToArray());
            return result.ToUpper();
        }

        /// <summary>
        /// 隨機劃出干擾線
        /// </summary>
        /// <param name="g">畫布</param>
        /// <param name="lines">干擾線數量</param>
        private void InterferenceLines(SKCanvas canvas, int lines)
        {
            for (var i = 0; i < lines; i++)
            {
                using var paint = new SKPaint()
                {
                    IsAntialias = true,
                    Color = GetRandomColor(InterferenceColorDepth),
                    IsStroke = true,
                };

                var points = Enumerable.Range(0, random.Next(2, maxValue: 5))
                    .Select((v) => new SKPoint(random.Next(0, ImageWidth), random.Next(0, ImageHeight)))
                    .ToArray();
                // 用多個點建立扭曲的弧線
                DrawCurve(canvas, points, paint);
            }
        }

        private static void DrawCurve(SKCanvas canvas, IList<SKPoint> points, SKPaint paint)
        {
            using var path = new SKPath();

            var currentPoint = points.FirstOrDefault();
            var pointsRemain = points.Skip(1);
            var direction = SKPathDirection.Clockwise;

            path.MoveTo(currentPoint);

            while (pointsRemain.Any())
            {
                // closest
                var next = pointsRemain.Count() == 1
                    ? pointsRemain.First()
                    : pointsRemain
                        .OrderBy(p => Math.Pow(p.X - currentPoint.X, 2) + Math.Pow(p.Y - currentPoint.Y, 2))
                        .FirstOrDefault();

                pointsRemain = pointsRemain.Where(p => p != next);

                var radius = new SKPoint
                {
                    X = (currentPoint.X + next.X) / 2 + 10f,
                    Y = (currentPoint.Y + next.Y) / 2 + 10f
                };

                path.ArcTo(radius, 0, SKPathArcSize.Small, direction, next);
                currentPoint = next;
                direction = direction == SKPathDirection.Clockwise
                    ? SKPathDirection.CounterClockwise
                    : SKPathDirection.Clockwise;
            }

            canvas.DrawPath(path, paint);
        }

        /// <summary>
        /// 隨機產生顏色
        /// </summary>
        /// <param name="depth">顏色深度</param>
        /// <returns>顏色</returns>
        private SKColor GetRandomColor(int depth)
        {
            byte red = (byte)random.Next(depth);
            byte green = (byte)random.Next(depth);
            byte blue = (byte)((red + green > 400) ? 0 : 400 - red - green);
            blue = (byte)((blue > depth) ? depth : blue);
            return new SKColor(red, green, blue);
        }

        private void InterferenceText(SKCanvas canvas, string text)
        {
            // 用迴圈目的為讓每一個字的顏色跟角度都不一樣
            for (int i = 0; i < text.Length; i++)
            {
                // 改變角度
                float tempRndAngle = (float)random.NextDouble();
                var typeface = Typefaces[random.Next(Typefaces.Length)];
                using var font = new SKFont(typeface, FontSizePx, 1f, tempRndAngle)
                {
                    Edging = SKFontEdging.Antialias
                };
                using var paint = new SKPaint
                {
                    IsAntialias = true,
                    Color = GetRandomColor(TextColorDepth / 2)
                };

                var point = new SKPoint
                {
                    X = (i + 1) * ImageWidth / (text.Length + 1) * 1f,
                    Y = random.Next(MinTextY + FontSizePx, MaxTextY)
                };
                canvas.DrawText(text[i].ToString(), point.X, point.Y, SKTextAlign.Left, font, paint);
            }
        }
    }
}
