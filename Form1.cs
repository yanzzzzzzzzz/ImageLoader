using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ImageLoader;

/// <summary>Represents a single two-point measurement in image-pixel coordinates.</summary>
public sealed class Measurement
{
    public PointF Start { get; set; }
    public PointF End { get; set; }
    public bool IsPreview { get; set; }   // dragging not yet finished
}

public partial class Form1 : Form
{
    private Bitmap? loadedImage;
    private readonly List<Measurement> measurements = new();
    private Measurement? preview;          // currently being dragged (new line)
    private Measurement? selected;         // selected by click
    private Measurement? draggedMeasurement; // existing line being dragged
    private PointF dragStart;              // image coords where drag started
    private bool draggingStartPoint;       // true if dragging Start, false if dragging End, null if dragging whole line
    private bool draggingWholeLine;        // true if dragging the whole line (translate)
    private double pixelSizeValue = 1.0;
    private string measurementUnit = "mm";
    // hit-test tolerance in display pixels
    private const float HitRadius = 8f;
    private const float EndpointRadius = 6f;
    // Zoom and pan
    private float zoomFactor = 1.0f;
    private PointF panOffset = PointF.Empty;
    private bool draggingPan = false;  // true when right-mouse dragging for pan
    private Point panDragStart;

    public Form1()
    {
        InitializeComponent();
        numericUpDownPixelSize.Value = 1.0m;
        textBoxUnit.Text = measurementUnit;
        labelStatus.Text = "Load an image, then drag to measure.";
        // Allow keyboard events to reach the form for Delete key
        pictureBoxImage.MouseDown += pictureBoxImage_MouseDown;
        pictureBoxImage.MouseMove += pictureBoxImage_MouseMove;
        pictureBoxImage.MouseUp += pictureBoxImage_MouseUp;
        pictureBoxImage.MouseWheel += pictureBoxImage_MouseWheel;
        this.KeyPreview = true;
        this.KeyDown += Form1_KeyDown;
    }

    // ─────────────────────────── toolbar events ───────────────────────────

    private void buttonLoad_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new()
        {
            Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*",
            Title = "Load image"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        LoadImage(dialog.FileName);
    }

    private void buttonReset_Click(object? sender, EventArgs e)
    {
        measurements.Clear();
        selected = null;
        preview = null;
        draggedMeasurement = null;
        draggingStartPoint = false;
        draggingWholeLine = false;
        draggingPan = false;
        zoomFactor = 1.0f;
        panOffset = PointF.Empty;
        RefreshAll();
    }

    private void numericUpDownPixelSize_ValueChanged(object? sender, EventArgs e)
    {
        pixelSizeValue = (double)numericUpDownPixelSize.Value;
        RefreshAll();
    }

    private void textBoxUnit_TextChanged(object? sender, EventArgs e)
    {
        measurementUnit = string.IsNullOrWhiteSpace(textBoxUnit.Text) ? "unit" : textBoxUnit.Text.Trim();
        RefreshAll();
    }

    // ─────────────────────────── mouse drag / select ───────────────────────

    private void pictureBoxImage_MouseDown(object? sender, MouseEventArgs e)
    {
        if (loadedImage is null)
            return;

        // Right-button: start pan drag
        if (e.Button == MouseButtons.Right)
        {
            draggingPan = true;
            panDragStart = e.Location;
            return;
        }

        if (e.Button != MouseButtons.Left)
            return;

        PointF imgPt = TranslateMouseToImage(e.Location);
        if (!IsInsideImage(imgPt))
            return;

        dragStart = imgPt;
        draggedMeasurement = null;
        draggingStartPoint = false;
        draggingWholeLine = false;
        preview = null;

        // Try to hit-test an endpoint first
        (Measurement? hitLine, bool isStart) = HitTestEndpoint(e.Location);
        if (hitLine is not null)
        {
            draggedMeasurement = hitLine;
            draggingStartPoint = isStart;
            selected = hitLine;
            SyncListSelection();
            pictureBoxImage.Invalidate();
            return;
        }

        // Try to hit-test the line segment
        Measurement? hit = HitTest(e.Location);
        if (hit is not null)
        {
            draggedMeasurement = hit;
            draggingWholeLine = true;
            selected = hit;
            SyncListSelection();
            pictureBoxImage.Invalidate();
            return;
        }

        // Start a new preview measurement
        selected = null;
        preview = new Measurement { Start = imgPt, End = imgPt, IsPreview = true };
        pictureBoxImage.Invalidate();
    }

    private void pictureBoxImage_MouseMove(object? sender, MouseEventArgs e)
    {
        // Handle right-mouse pan
        if (draggingPan)
        {
            Point delta = new(e.Location.X - panDragStart.X, e.Location.Y - panDragStart.Y);
            panOffset = new PointF(panOffset.X + delta.X, panOffset.Y + delta.Y);
            panDragStart = e.Location;
            pictureBoxImage.Invalidate();
            return;
        }

        PointF imgPt = TranslateMouseToImage(e.Location);
        if (loadedImage is not null)
        {
            imgPt = new PointF(
                Math.Clamp(imgPt.X, 0, loadedImage.Width),
                Math.Clamp(imgPt.Y, 0, loadedImage.Height));
        }

        // Handle new preview measurement
        if (preview is not null)
        {
            preview.End = imgPt;
            pictureBoxImage.Invalidate();
            return;
        }

        // Handle dragging endpoint
        if (draggedMeasurement is not null && !draggingWholeLine)
        {
            if (draggingStartPoint)
                draggedMeasurement.Start = imgPt;
            else
                draggedMeasurement.End = imgPt;
            pictureBoxImage.Invalidate();
            return;
        }

        // Handle dragging whole line (translation)
        if (draggedMeasurement is not null && draggingWholeLine)
        {
            PointF delta = new(imgPt.X - dragStart.X, imgPt.Y - dragStart.Y);
            draggedMeasurement.Start = new PointF(draggedMeasurement.Start.X + delta.X, draggedMeasurement.Start.Y + delta.Y);
            draggedMeasurement.End = new PointF(draggedMeasurement.End.X + delta.X, draggedMeasurement.End.Y + delta.Y);
            dragStart = imgPt; // Update drag start for next move
            pictureBoxImage.Invalidate();
            return;
        }
    }

    private void pictureBoxImage_MouseUp(object? sender, MouseEventArgs e)
    {
        // End right-mouse pan
        if (e.Button == MouseButtons.Right)
        {
            draggingPan = false;
            return;
        }

        if (e.Button != MouseButtons.Left)
            return;

        // Complete new preview measurement
        if (preview is not null)
        {
            PointF imgPt = TranslateMouseToImage(e.Location);
            if (loadedImage is not null)
            {
                imgPt = new PointF(
                    Math.Clamp(imgPt.X, 0, loadedImage.Width),
                    Math.Clamp(imgPt.Y, 0, loadedImage.Height));
            }
            preview.End = imgPt;
            preview.IsPreview = false;

            // Only add if the line is longer than a click-threshold
            double px = Distance(preview.Start, preview.End);
            if (px > 2.0)
            {
                measurements.Add(preview);
                selected = preview;
            }

            preview = null;
            RefreshAll();
            return;
        }

        // Complete dragging of existing measurement
        if (draggedMeasurement is not null)
        {
            draggedMeasurement = null;
            RefreshAll();
            return;
        }
    }

    // ─────────────────────────── mouse wheel / zoom ─────────────────────────

    private void pictureBoxImage_MouseWheel(object? sender, MouseEventArgs e)
    {
        if (loadedImage is null)
            return;

        // Get mouse position in image coordinates BEFORE zoom
        PointF mousePosInImageBefore = TranslateMouseToImage(e.Location);

        // Update zoom factor
        zoomFactor *= (e.Delta > 0 ? 1.1f : 0.9f);
        zoomFactor = Math.Clamp(zoomFactor, 0.1f, 50.0f);

        // Calculate new image rectangle with updated zoom
        Rectangle imageRectAfter = GetImageRectangle();
        
        // Where should the mouse be in display coordinates if we maintain the image point?
        PointF mousePosInDisplayDesired = ImageToDisplayPoint(imageRectAfter, mousePosInImageBefore);
        
        // Adjust pan so mouse stays at the same display position
        panOffset = new PointF(
            panOffset.X + (e.Location.X - mousePosInDisplayDesired.X),
            panOffset.Y + (e.Location.Y - mousePosInDisplayDesired.Y)
        );

        ClampPanOffset();
        pictureBoxImage.Invalidate();
    }

    // ─────────────────────────── keyboard ──────────────────────────────────

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete && selected is not null)
        {
            measurements.Remove(selected);
            selected = null;
            RefreshAll();
            e.Handled = true;
        }
    }

    // ─────────────────────────── list box ──────────────────────────────────

    private void listBoxMeasurements_SelectedIndexChanged(object? sender, EventArgs e)
    {
        int idx = listBoxMeasurements.SelectedIndex;
        if (idx < 0 || idx >= measurements.Count)
        {
            selected = null;
        }
        else
        {
            selected = measurements[idx];
        }
        pictureBoxImage.Invalidate();
    }

    // ─────────────────────────── painting ──────────────────────────────────

    private void pictureBoxImage_Paint(object? sender, PaintEventArgs e)
    {
        if (loadedImage is null)
            return;

        // Draw the image with zoom and pan
        Rectangle imageRect = GetImageRectangle();
        e.Graphics.DrawImage(loadedImage, imageRect);

        // Draw measurements
        using Font font = new(FontFamily.GenericSansSerif, 9, FontStyle.Bold);
        using Brush textBrush = new SolidBrush(Color.White);
        using Brush backBrush = new SolidBrush(Color.FromArgb(180, 0, 0, 0));

        // Draw committed measurements
        for (int i = 0; i < measurements.Count; i++)
        {
            bool isSel = measurements[i] == selected;
            DrawMeasurement(e.Graphics, imageRect, measurements[i], i + 1, isSel, font, textBrush, backBrush);
        }

        // Draw preview (in-progress drag)
        if (preview is not null)
        {
            DrawMeasurement(e.Graphics, imageRect, preview, 0, false, font, textBrush, backBrush);
        }

        // Draw zoom level in top-left corner
        string zoomText = $"Zoom: {zoomFactor * 100:F0}%";
        SizeF zoomTextSize = e.Graphics.MeasureString(zoomText, font);
        PointF zoomPos = new(10, 10);
        e.Graphics.FillRectangle(backBrush, zoomPos.X - 2, zoomPos.Y - 2, zoomTextSize.Width + 4, zoomTextSize.Height + 4);
        e.Graphics.DrawString(zoomText, font, textBrush, zoomPos);
    }

    private void DrawMeasurement(Graphics g, Rectangle imageRect, Measurement m, int index,
        bool selected, Font font, Brush textBrush, Brush backBrush)
    {
        PointF start = ImageToDisplayPoint(imageRect, m.Start);
        PointF end = ImageToDisplayPoint(imageRect, m.End);

        Color lineColor = selected ? Color.Lime : (m.IsPreview ? Color.Cyan : Color.Red);
        using Pen linePen = new(lineColor, selected ? 2.5f : 2f);
        g.DrawLine(linePen, start, end);

        Color dotColor = selected ? Color.Lime : Color.Yellow;
        using Brush dotBrush = new SolidBrush(dotColor);
        DrawDot(g, start, dotBrush);
        DrawDot(g, end, dotBrush);

        // Label
        if (!m.IsPreview)
        {
            double px = Distance(m.Start, m.End);
            double real = px * pixelSizeValue;
            string label = $"#{index}: {px:F1}px = {real:F3} {measurementUnit}";
            SizeF textSize = g.MeasureString(label, font);
            PointF labelPos = new(
                (start.X + end.X) / 2 - textSize.Width / 2,
                (start.Y + end.Y) / 2 - textSize.Height - 6);
            if (labelPos.X < 1) labelPos.X = 1;
            if (labelPos.Y < 1) labelPos.Y = 1;
            g.FillRectangle(backBrush, labelPos.X - 2, labelPos.Y - 2, textSize.Width + 4, textSize.Height + 4);
            g.DrawString(label, font, textBrush, labelPos);
        }
    }

    private static void DrawDot(Graphics g, PointF centre, Brush brush)
    {
        const float r = 5f;
        g.FillEllipse(brush, centre.X - r, centre.Y - r, r * 2, r * 2);
        g.DrawEllipse(Pens.Black, centre.X - r, centre.Y - r, r * 2, r * 2);
    }

    // ─────────────────────────── helpers ───────────────────────────────────

    private void LoadImage(string path)
    {
        try
        {
            using Bitmap temp = new(path);
            loadedImage?.Dispose();
            loadedImage = new Bitmap(temp);
            pictureBoxImage.Image = null;  // We'll draw manually in Paint
            pictureBoxImage.BackColor = Color.DarkGray;
            measurements.Clear();
            selected = null;
            preview = null;
            draggedMeasurement = null;
            draggingStartPoint = false;
            draggingWholeLine = false;
            draggingPan = false;
            zoomFactor = 1.0f;
            panOffset = PointF.Empty;
            RefreshAll();
            labelStatus.Text = "Image loaded. Drag to create a measurement.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Cannot load image: {ex.Message}", "Load error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshAll()
    {
        // Rebuild list box
        listBoxMeasurements.SelectedIndexChanged -= listBoxMeasurements_SelectedIndexChanged;
        listBoxMeasurements.BeginUpdate();
        listBoxMeasurements.Items.Clear();
        for (int i = 0; i < measurements.Count; i++)
        {
            double px = Distance(measurements[i].Start, measurements[i].End);
            double real = px * pixelSizeValue;
            listBoxMeasurements.Items.Add($"#{i + 1}  {px:F1} px = {real:F3} {measurementUnit}");
        }
        listBoxMeasurements.EndUpdate();
        listBoxMeasurements.SelectedIndexChanged += listBoxMeasurements_SelectedIndexChanged;
        SyncListSelection();

        // Update status
        if (selected is not null)
        {
            int idx = measurements.IndexOf(selected);
            double px = Distance(selected.Start, selected.End);
            double real = px * pixelSizeValue;
            labelStatus.Text = $"Selected #{idx + 1}: {px:F1} px = {real:F3} {measurementUnit}  [Del to remove]";
        }
        else
        {
            labelStatus.Text = measurements.Count == 0
                ? "Drag on image to measure."
                : $"{measurements.Count} measurement(s). Click a line to select.";
        }

        pictureBoxImage.Invalidate();
    }

    private void SyncListSelection()
    {
        listBoxMeasurements.SelectedIndexChanged -= listBoxMeasurements_SelectedIndexChanged;
        int idx = selected is not null ? measurements.IndexOf(selected) : -1;
        listBoxMeasurements.SelectedIndex = idx;
        listBoxMeasurements.SelectedIndexChanged += listBoxMeasurements_SelectedIndexChanged;
    }

    /// <summary>Returns the measurement whose line segment is within HitRadius display pixels of pt.</summary>
    private Measurement? HitTest(Point displayPt)
    {
        Rectangle imageRect = GetImageRectangle();
        // Iterate in reverse so topmost (last drawn) wins
        for (int i = measurements.Count - 1; i >= 0; i--)
        {
            PointF s = ImageToDisplayPoint(imageRect, measurements[i].Start);
            PointF e = ImageToDisplayPoint(imageRect, measurements[i].End);
            if (DistanceToSegment(displayPt, s, e) <= HitRadius)
                return measurements[i];
        }
        return null;
    }

    /// <summary>
    /// Hit-test endpoints. Returns (measurement, isStart) if an endpoint is hit, 
    /// otherwise (null, false). Checks in reverse order so topmost wins.
    /// </summary>
    private (Measurement?, bool) HitTestEndpoint(Point displayPt)
    {
        Rectangle imageRect = GetImageRectangle();
        for (int i = measurements.Count - 1; i >= 0; i--)
        {
            PointF s = ImageToDisplayPoint(imageRect, measurements[i].Start);
            PointF e = ImageToDisplayPoint(imageRect, measurements[i].End);
            
            // Check start point
            if (Distance(displayPt, s) <= EndpointRadius)
                return (measurements[i], true);
            
            // Check end point
            if (Distance(displayPt, e) <= EndpointRadius)
                return (measurements[i], false);
        }
        return (null, false);
    }

    private static float DistanceToSegment(PointF p, PointF a, PointF b)
    {
        float dx = b.X - a.X, dy = b.Y - a.Y;
        float lenSq = dx * dx + dy * dy;
        if (lenSq < 0.0001f)
            return (float)Math.Sqrt((p.X - a.X) * (p.X - a.X) + (p.Y - a.Y) * (p.Y - a.Y));
        float t = Math.Clamp(((p.X - a.X) * dx + (p.Y - a.Y) * dy) / lenSq, 0f, 1f);
        float cx = a.X + t * dx, cy = a.Y + t * dy;
        return (float)Math.Sqrt((p.X - cx) * (p.X - cx) + (p.Y - cy) * (p.Y - cy));
    }

    private static double Distance(PointF a, PointF b)
    {
        double dx = b.X - a.X, dy = b.Y - a.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    private static double Distance(Point a, PointF b)
    {
        double dx = b.X - a.X, dy = b.Y - a.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    private bool IsInsideImage(PointF imgPt)
    {
        if (loadedImage is null) return false;
        return imgPt.X >= 0 && imgPt.Y >= 0 && imgPt.X <= loadedImage.Width && imgPt.Y <= loadedImage.Height;
    }

    private PointF TranslateMouseToImage(Point mouseLocation)
    {
        Rectangle imageRect = GetImageRectangle();
        if (imageRect.Width <= 0 || imageRect.Height <= 0 || loadedImage is null)
            return PointF.Empty;

        float scaleX = loadedImage.Width / (float)imageRect.Width;
        float scaleY = loadedImage.Height / (float)imageRect.Height;
        return new PointF(
            (mouseLocation.X - imageRect.X) * scaleX,
            (mouseLocation.Y - imageRect.Y) * scaleY);
    }

    private Rectangle GetImageRectangle()
    {
        if (loadedImage is null)
            return Rectangle.Empty;

        // Calculate base size to fit in picture box
        float ratio = Math.Min((float)pictureBoxImage.Width / loadedImage.Width, (float)pictureBoxImage.Height / loadedImage.Height);
        int baseWidth = (int)(loadedImage.Width * ratio);
        int baseHeight = (int)(loadedImage.Height * ratio);

        // Apply zoom
        float zoomedWidth = baseWidth * zoomFactor;
        float zoomedHeight = baseHeight * zoomFactor;

        // Center position without pan
        int centerX = (pictureBoxImage.Width - (int)zoomedWidth) / 2;
        int centerY = (pictureBoxImage.Height - (int)zoomedHeight) / 2;

        // Apply pan offset
        int offsetX = (int)(centerX + panOffset.X);
        int offsetY = (int)(centerY + panOffset.Y);

        return new Rectangle(offsetX, offsetY, (int)zoomedWidth, (int)zoomedHeight);
    }

    private void ClampPanOffset()
    {
        if (loadedImage is null)
            return;

        Rectangle rect = GetImageRectangle();
        // Clamp so image doesn't move too far off screen
        float maxPanX = rect.Width * 0.5f;
        float maxPanY = rect.Height * 0.5f;
        panOffset = new PointF(
            Math.Clamp(panOffset.X, -maxPanX, maxPanX),
            Math.Clamp(panOffset.Y, -maxPanY, maxPanY)
        );
    }

    private PointF ImageToDisplayPoint(Rectangle imageRect, PointF imagePoint)
    {
        if (loadedImage is null || imageRect.Width <= 0 || imageRect.Height <= 0)
            return PointF.Empty;

        return new PointF(
            imageRect.X + imagePoint.X * imageRect.Width / loadedImage.Width,
            imageRect.Y + imagePoint.Y * imageRect.Height / loadedImage.Height);
    }
}
