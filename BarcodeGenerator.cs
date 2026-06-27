using System.Drawing.Imaging;
using ZXing;
using ZXing.Common;

namespace BarcodeQrPrintTool;

internal static class BarcodeGenerator
{
    public static Bitmap Generate(BarcodeItem item)
    {
        Validate(item);

        var writer = new BarcodeWriterPixelData
        {
            Format = ToBarcodeFormat(item.Kind),
            Options = new EncodingOptions
            {
                Width = item.Width,
                Height = item.Height,
                Margin = item.Margin,
                PureBarcode = false
            }
        };

        var pixelData = writer.Write(item.Text);
        return ToBitmap(pixelData);
    }

    private static BarcodeFormat ToBarcodeFormat(BarcodeKind kind)
    {
        return kind switch
        {
            BarcodeKind.QrCode => BarcodeFormat.QR_CODE,
            BarcodeKind.Code128 => BarcodeFormat.CODE_128,
            BarcodeKind.Code39 => BarcodeFormat.CODE_39,
            BarcodeKind.Ean13 => BarcodeFormat.EAN_13,
            _ => BarcodeFormat.QR_CODE
        };
    }

    private static void Validate(BarcodeItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Text))
        {
            throw new InvalidOperationException("请输入要生成的文字。");
        }

        if (item.Kind == BarcodeKind.Ean13 && !IsValidEan13Input(item.Text))
        {
            throw new InvalidOperationException("EAN-13 只能输入 12 位或 13 位数字。");
        }

        if (item.Width < 80 || item.Height < 80)
        {
            throw new InvalidOperationException("图片宽高不能小于 80。");
        }
    }

    private static bool IsValidEan13Input(string value)
    {
        if (value.Length is not (12 or 13))
        {
            return false;
        }

        return value.All(char.IsDigit);
    }

    private static Bitmap ToBitmap(PixelData pixelData)
    {
        var bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppRgb);
        var bitmapData = bitmap.LockBits(
            new Rectangle(0, 0, pixelData.Width, pixelData.Height),
            ImageLockMode.WriteOnly,
            PixelFormat.Format32bppRgb);

        try
        {
            System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
        }
        finally
        {
            bitmap.UnlockBits(bitmapData);
        }

        return bitmap;
    }
}
