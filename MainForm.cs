using System.Drawing.Printing;
using System.Drawing.Imaging;

namespace BarcodeQrPrintTool;

public sealed class MainForm : Form
{
    private readonly TextBox inputTextBox = new();
    private readonly ComboBox typeComboBox = new();
    private readonly NumericUpDown widthBox = new();
    private readonly NumericUpDown heightBox = new();
    private readonly NumericUpDown marginBox = new();
    private readonly NumericUpDown copiesBox = new();
    private readonly PictureBox previewBox = new();
    private readonly Label statusLabel = new();
    private readonly PrintDocument printDocument = new();

    private Bitmap? currentImage;

    public MainForm()
    {
        Text = "条码二维码生成打印助手";
        MinimumSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Microsoft YaHei UI", 10F);

        BuildLayout();
        BindEvents();
        GeneratePreview();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            currentImage?.Dispose();
            printDocument.Dispose();
        }

        base.Dispose(disposing);
    }

    private void BuildLayout()
    {
        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(16),
        };
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360));
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(main);

        var left = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 12,
            Padding = new Padding(0, 0, 16, 0)
        };
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        main.Controls.Add(left, 0, 0);

        left.Controls.Add(MakeLabel("输入内容"), 0, 0);
        inputTextBox.Multiline = true;
        inputTextBox.ScrollBars = ScrollBars.Vertical;
        inputTextBox.Text = "https://example.com";
        inputTextBox.Dock = DockStyle.Fill;
        left.Controls.Add(inputTextBox, 0, 1);

        left.Controls.Add(MakeLabel("编码类型"), 0, 2);
        typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        typeComboBox.Items.AddRange(new object[]
        {
            "二维码 QR Code",
            "一维码 Code128",
            "一维码 Code39",
            "商品码 EAN-13"
        });
        typeComboBox.SelectedIndex = 0;
        typeComboBox.Dock = DockStyle.Fill;
        left.Controls.Add(typeComboBox, 0, 3);

        left.Controls.Add(MakeLabel("图片设置"), 0, 4);
        var sizePanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6 };
        sizePanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        sizePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        sizePanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        sizePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        sizePanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        sizePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        sizePanel.Controls.Add(new Label { Text = "宽", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        sizePanel.Controls.Add(widthBox, 1, 0);
        sizePanel.Controls.Add(new Label { Text = "高", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 0);
        sizePanel.Controls.Add(heightBox, 3, 0);
        sizePanel.Controls.Add(new Label { Text = "边距", AutoSize = true, Anchor = AnchorStyles.Left }, 4, 0);
        sizePanel.Controls.Add(marginBox, 5, 0);
        left.Controls.Add(sizePanel, 0, 5);

        ConfigureNumber(widthBox, 80, 2000, 360);
        ConfigureNumber(heightBox, 80, 2000, 360);
        ConfigureNumber(marginBox, 0, 20, 2);

        left.Controls.Add(MakeLabel("打印份数"), 0, 6);
        ConfigureNumber(copiesBox, 1, 999, 1);
        copiesBox.Dock = DockStyle.Left;
        copiesBox.Width = 120;
        left.Controls.Add(copiesBox, 0, 7);

        var generateButton = MakeButton("生成预览");
        generateButton.Click += (_, _) => GeneratePreview();
        left.Controls.Add(generateButton, 0, 8);

        var saveButton = MakeButton("保存图片");
        saveButton.Click += (_, _) => SaveImage();
        left.Controls.Add(saveButton, 0, 9);

        var printPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };
        var pageButton = MakeSmallButton("页面设置");
        var previewButton = MakeSmallButton("打印预览");
        var printButton = MakeSmallButton("打印");
        pageButton.Click += (_, _) => PageSetup();
        previewButton.Click += (_, _) => PreviewPrint();
        printButton.Click += (_, _) => Print();
        printPanel.Controls.Add(pageButton);
        printPanel.Controls.Add(previewButton);
        printPanel.Controls.Add(printButton);
        left.Controls.Add(printPanel, 0, 10);

        statusLabel.AutoSize = true;
        statusLabel.ForeColor = Color.FromArgb(80, 80, 80);
        statusLabel.Text = "准备就绪";
        left.Controls.Add(statusLabel, 0, 11);

        var previewPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(16)
        };
        previewBox.Dock = DockStyle.Fill;
        previewBox.SizeMode = PictureBoxSizeMode.Zoom;
        previewPanel.Controls.Add(previewBox);
        main.Controls.Add(previewPanel, 1, 0);
    }

    private void BindEvents()
    {
        inputTextBox.TextChanged += (_, _) => GeneratePreview();
        typeComboBox.SelectedIndexChanged += (_, _) =>
        {
            if (SelectedKind() == BarcodeKind.QrCode)
            {
                widthBox.Value = 360;
                heightBox.Value = 360;
            }
            else
            {
                widthBox.Value = 520;
                heightBox.Value = 180;
            }

            GeneratePreview();
        };
        widthBox.ValueChanged += (_, _) => GeneratePreview();
        heightBox.ValueChanged += (_, _) => GeneratePreview();
        marginBox.ValueChanged += (_, _) => GeneratePreview();
        printDocument.PrintPage += OnPrintPage;
    }

    private static Label MakeLabel(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
            Margin = new Padding(0, 8, 0, 6)
        };
    }

    private static Button MakeButton(string text)
    {
        return new Button
        {
            Text = text,
            Dock = DockStyle.Fill,
            Height = 40,
            UseVisualStyleBackColor = true
        };
    }

    private static Button MakeSmallButton(string text)
    {
        return new Button
        {
            Text = text,
            Width = 104,
            Height = 36,
            UseVisualStyleBackColor = true
        };
    }

    private static void ConfigureNumber(NumericUpDown box, int min, int max, int value)
    {
        box.Minimum = min;
        box.Maximum = max;
        box.Value = value;
        box.Dock = DockStyle.Fill;
    }

    private BarcodeItem CurrentItem()
    {
        return new BarcodeItem(
            SelectedKind(),
            inputTextBox.Text.Trim(),
            (int)widthBox.Value,
            (int)heightBox.Value,
            (int)marginBox.Value);
    }

    private BarcodeKind SelectedKind()
    {
        return typeComboBox.SelectedIndex switch
        {
            1 => BarcodeKind.Code128,
            2 => BarcodeKind.Code39,
            3 => BarcodeKind.Ean13,
            _ => BarcodeKind.QrCode
        };
    }

    private void GeneratePreview()
    {
        try
        {
            var image = BarcodeGenerator.Generate(CurrentItem());
            currentImage?.Dispose();
            currentImage = image;
            previewBox.Image = currentImage;
            statusLabel.Text = $"已生成：{DateTime.Now:HH:mm:ss}";
            statusLabel.ForeColor = Color.FromArgb(64, 96, 64);
        }
        catch (Exception ex)
        {
            previewBox.Image = null;
            statusLabel.Text = ex.Message;
            statusLabel.ForeColor = Color.Firebrick;
        }
    }

    private void SaveImage()
    {
        if (currentImage is null)
        {
            MessageBox.Show("请先生成预览。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "保存图片",
            Filter = "PNG 图片|*.png|JPEG 图片|*.jpg",
            FileName = $"barcode_{DateTime.Now:yyyyMMdd_HHmmss}.png"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var format = Path.GetExtension(dialog.FileName).Equals(".jpg", StringComparison.OrdinalIgnoreCase)
            ? ImageFormat.Jpeg
            : ImageFormat.Png;
        currentImage.Save(dialog.FileName, format);
        statusLabel.Text = "图片已保存";
    }

    private void PageSetup()
    {
        using var dialog = new PageSetupDialog
        {
            Document = printDocument,
            AllowMargins = true,
            AllowPaper = true,
            AllowPrinter = true
        };
        dialog.ShowDialog(this);
    }

    private void PreviewPrint()
    {
        if (!EnsureImage())
        {
            return;
        }

        using var dialog = new PrintPreviewDialog
        {
            Document = printDocument,
            Width = 1000,
            Height = 720
        };
        dialog.ShowDialog(this);
    }

    private void Print()
    {
        if (!EnsureImage())
        {
            return;
        }

        using var dialog = new PrintDialog
        {
            Document = printDocument,
            AllowSomePages = false,
            UseEXDialog = true
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            printDocument.PrinterSettings.Copies = (short)copiesBox.Value;
            printDocument.Print();
        }
    }

    private bool EnsureImage()
    {
        if (currentImage is not null)
        {
            return true;
        }

        MessageBox.Show("请先生成预览。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    private void OnPrintPage(object? sender, PrintPageEventArgs e)
    {
        if (currentImage is null || e.Graphics is null)
        {
            return;
        }

        var bounds = e.MarginBounds;
        var scale = Math.Min((float)bounds.Width / currentImage.Width, (float)bounds.Height / currentImage.Height);
        var width = (int)(currentImage.Width * scale);
        var height = (int)(currentImage.Height * scale);
        var x = bounds.Left + (bounds.Width - width) / 2;
        var y = bounds.Top + (bounds.Height - height) / 2;

        e.Graphics.DrawImage(currentImage, new Rectangle(x, y, width, height));
        e.HasMorePages = false;
    }
}
