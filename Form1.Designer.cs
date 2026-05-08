namespace ImageLoader;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Button buttonLoad;
    private System.Windows.Forms.Button buttonReset;
    private System.Windows.Forms.PictureBox pictureBoxImage;
    private System.Windows.Forms.NumericUpDown numericUpDownPixelSize;
    private System.Windows.Forms.Label labelPixelSize;
    private System.Windows.Forms.Label labelStatus;
    private System.Windows.Forms.TextBox textBoxUnit;
    private System.Windows.Forms.Label labelUnit;
    private System.Windows.Forms.ListBox listBoxMeasurements;
    private System.Windows.Forms.Label labelListHeader;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        buttonLoad = new System.Windows.Forms.Button();
        buttonReset = new System.Windows.Forms.Button();
        pictureBoxImage = new System.Windows.Forms.PictureBox();
        numericUpDownPixelSize = new System.Windows.Forms.NumericUpDown();
        labelPixelSize = new System.Windows.Forms.Label();
        labelStatus = new System.Windows.Forms.Label();
        textBoxUnit = new System.Windows.Forms.TextBox();
        labelUnit = new System.Windows.Forms.Label();
        listBoxMeasurements = new System.Windows.Forms.ListBox();
        labelListHeader = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)pictureBoxImage).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDownPixelSize).BeginInit();
        SuspendLayout();

        buttonLoad.Location = new System.Drawing.Point(12, 12);
        buttonLoad.Name = "buttonLoad";
        buttonLoad.Size = new System.Drawing.Size(100, 30);
        buttonLoad.TabIndex = 0;
        buttonLoad.Text = "Load Image";
        buttonLoad.UseVisualStyleBackColor = true;
        buttonLoad.Click += buttonLoad_Click;

        buttonReset.Location = new System.Drawing.Point(118, 12);
        buttonReset.Name = "buttonReset";
        buttonReset.Size = new System.Drawing.Size(80, 30);
        buttonReset.TabIndex = 1;
        buttonReset.Text = "Reset All";
        buttonReset.UseVisualStyleBackColor = true;
        buttonReset.Click += buttonReset_Click;

        labelPixelSize.AutoSize = true;
        labelPixelSize.Location = new System.Drawing.Point(210, 18);
        labelPixelSize.Name = "labelPixelSize";
        labelPixelSize.TabIndex = 2;
        labelPixelSize.Text = "Real size / px:";

        numericUpDownPixelSize.DecimalPlaces = 4;
        numericUpDownPixelSize.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
        numericUpDownPixelSize.Location = new System.Drawing.Point(310, 14);
        numericUpDownPixelSize.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        numericUpDownPixelSize.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        numericUpDownPixelSize.Name = "numericUpDownPixelSize";
        numericUpDownPixelSize.Size = new System.Drawing.Size(90, 27);
        numericUpDownPixelSize.TabIndex = 3;
        numericUpDownPixelSize.Value = new decimal(new int[] { 1, 0, 0, 0 });
        numericUpDownPixelSize.ValueChanged += numericUpDownPixelSize_ValueChanged;

        labelUnit.AutoSize = true;
        labelUnit.Location = new System.Drawing.Point(410, 18);
        labelUnit.Name = "labelUnit";
        labelUnit.TabIndex = 4;
        labelUnit.Text = "Unit:";

        textBoxUnit.Location = new System.Drawing.Point(450, 15);
        textBoxUnit.Name = "textBoxUnit";
        textBoxUnit.Size = new System.Drawing.Size(70, 27);
        textBoxUnit.TabIndex = 5;
        textBoxUnit.Text = "mm";
        textBoxUnit.TextChanged += textBoxUnit_TextChanged;

        labelStatus.Anchor = System.Windows.Forms.AnchorStyles.Top
                           | System.Windows.Forms.AnchorStyles.Left
                           | System.Windows.Forms.AnchorStyles.Right;
        labelStatus.Location = new System.Drawing.Point(530, 10);
        labelStatus.Name = "labelStatus";
        labelStatus.Size = new System.Drawing.Size(430, 36);
        labelStatus.TabIndex = 6;
        labelStatus.Text = "Ready.";

        pictureBoxImage.Anchor = System.Windows.Forms.AnchorStyles.Top
                               | System.Windows.Forms.AnchorStyles.Bottom
                               | System.Windows.Forms.AnchorStyles.Left
                               | System.Windows.Forms.AnchorStyles.Right;
        pictureBoxImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pictureBoxImage.Location = new System.Drawing.Point(12, 55);
        pictureBoxImage.Name = "pictureBoxImage";
        pictureBoxImage.Size = new System.Drawing.Size(750, 435);
        pictureBoxImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureBoxImage.TabIndex = 7;
        pictureBoxImage.TabStop = false;
        pictureBoxImage.Paint += pictureBoxImage_Paint;

        labelListHeader.Anchor = System.Windows.Forms.AnchorStyles.Top
                               | System.Windows.Forms.AnchorStyles.Right;
        labelListHeader.Location = new System.Drawing.Point(770, 55);
        labelListHeader.Name = "labelListHeader";
        labelListHeader.Size = new System.Drawing.Size(202, 20);
        labelListHeader.Text = "Measurements  [Del to remove]";
        labelListHeader.Font = new System.Drawing.Font(
            System.Drawing.SystemFonts.DefaultFont.FontFamily,
            System.Drawing.SystemFonts.DefaultFont.SizeInPoints,
            System.Drawing.FontStyle.Bold);

        listBoxMeasurements.Anchor = System.Windows.Forms.AnchorStyles.Top
                                   | System.Windows.Forms.AnchorStyles.Bottom
                                   | System.Windows.Forms.AnchorStyles.Right;
        listBoxMeasurements.FormattingEnabled = true;
        listBoxMeasurements.Location = new System.Drawing.Point(770, 78);
        listBoxMeasurements.Name = "listBoxMeasurements";
        listBoxMeasurements.Size = new System.Drawing.Size(202, 412);
        listBoxMeasurements.TabIndex = 8;
        listBoxMeasurements.SelectedIndexChanged += listBoxMeasurements_SelectedIndexChanged;

        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(984, 502);
        MinimumSize = new System.Drawing.Size(700, 400);
        Controls.Add(listBoxMeasurements);
        Controls.Add(labelListHeader);
        Controls.Add(pictureBoxImage);
        Controls.Add(labelStatus);
        Controls.Add(textBoxUnit);
        Controls.Add(labelUnit);
        Controls.Add(numericUpDownPixelSize);
        Controls.Add(labelPixelSize);
        Controls.Add(buttonReset);
        Controls.Add(buttonLoad);
        Name = "Form1";
        Text = "Image Loader & Measurement";
        ((System.ComponentModel.ISupportInitialize)pictureBoxImage).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDownPixelSize).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
