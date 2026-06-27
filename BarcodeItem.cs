namespace BarcodeQrPrintTool;

internal sealed class BarcodeItem
{
    public BarcodeItem(BarcodeKind kind, string text, int width, int height, int margin)
    {
        Kind = kind;
        Text = text;
        Width = width;
        Height = height;
        Margin = margin;
    }

    public BarcodeKind Kind { get; }
    public string Text { get; }
    public int Width { get; }
    public int Height { get; }
    public int Margin { get; }
}
