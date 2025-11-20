using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Artify
{

    public partial class Form1 : Form
    {
        private string currentTool = "Не е избран инструмент";
        private Color penColor = Color.Black;
        private Color fillColor = Color.Transparent;
        private int penWidth = 2;
        private bool isFilling = false;

        private Point startPoint;
        private bool isDrawing = false;
        private Point previewEndPoint;


        private List<Shape> shapes = new List<Shape>();
        public class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                this.DoubleBuffered = true;
                this.ResizeRedraw = true;
                this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
                this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
                this.SetStyle(ControlStyles.UserPaint, true);
                this.UpdateStyles();
            }
        }
        public Form1()
        {
            InitializeComponent();
            panelCanvas.GetType().GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)
            .SetValue(panelCanvas, true, null);

        }

        // ==================== Изчертаване ====================

        private void DrawPreview(Graphics g, Point p1, Point p2)
        {
            using (Pen pen = new Pen(penColor, penWidth))
            {
                Rectangle rect = GetRectangle(p1, p2);

                switch (currentTool)
                {
                    case "Линия":
                        g.DrawLine(pen, p1, p2);
                        break;
                    case "Правоъгълник":
                        g.DrawRectangle(pen, rect);
                        break;
                    case "Кръг":
                        g.DrawEllipse(pen, rect);
                        break;
                    case "Триъгълник":
                        Point[] triangle = GetTrianglePoints(p1, p2);
                        g.DrawPolygon(pen, triangle);
                        break;
                }
            }
        }

        private Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p1.X - p2.X),
                Math.Abs(p1.Y - p2.Y));
        }

        private Point[] GetTrianglePoints(Point p1, Point p2)
        {
            int x1 = Math.Min(p1.X, p2.X);
            int y1 = Math.Min(p1.Y, p2.Y);
            int x2 = Math.Max(p1.X, p2.X);
            int y2 = Math.Max(p1.Y, p2.Y);

            // триъгълник с връх нагоре
            Point top = new Point((x1 + x2) / 2, y1);
            Point left = new Point(x1, y2);
            Point right = new Point(x2, y2);
            return new Point[] { top, left, right };
        }

        // ==================== Бутони и контроли ====================

        private void btnLine_Click(object sender, EventArgs e)
        {
            currentTool = "Линия";
            statusLabel.Text = "Избран инструмент: Линия";
        }

        private void btnRectangle_Click(object sender, EventArgs e)
        {
            currentTool = "Правоъгълник";
            statusLabel.Text = "Избран инструмент: Правоъгълник";
        }

        private void btnEllipse_Click(object sender, EventArgs e)
        {
            currentTool = "Кръг";
            statusLabel.Text = "Избран инструмент: Кръг";
        }
        private void btnTriangle_Click(object sender, EventArgs e)
        {
            currentTool = "Триъгълник";

            statusLabel.Text = "Избран инструмент: Триъгълник";
        }

        private void panelCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawing = false;
            Shape shape = new Shape
            {
                Tool = currentTool,
                Start = startPoint,
                End = e.Location,
                PenColor = penColor,
                FillColor = isFilling ? fillColor : Color.Transparent,
                PenWidth = penWidth
            };
            shapes.Add(shape);
            panelCanvas.Invalidate();
            statusLabel.Text = $"Добавена фигура: {currentTool}";
        }

        private void panelCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                previewEndPoint = e.Location;
                panelCanvas.Invalidate(); // redraw everything INCLUDING preview
            }

            statusLabel.Text = $"Инструмент: {currentTool} | X:{e.X} Y:{e.Y}";
        }

        private void panelCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            startPoint = e.Location;
            statusLabel.Text = $"Рисуване: {currentTool}";
        }

        private void panelCanvas_Paint(object sender, PaintEventArgs e)
        {
            // draw all finished shapes
            foreach (var shape in shapes)
                shape.Draw(e.Graphics);

            // draw the live preview
            if (isDrawing)
                DrawPreview(e.Graphics, startPoint, previewEndPoint);
        }

        private void chkFill_CheckedChanged_1(object sender, EventArgs e)
        {
            isFilling = chkFill.Checked;
            if (isFilling)
            {
                using (ColorDialog cd = new ColorDialog())
                {
                    if (cd.ShowDialog() == DialogResult.OK)
                        fillColor = cd.Color;
                }
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                    penColor = cd.Color;
            }
        }

        private void numWidth_ValueChanged(object sender, EventArgs e)
        {
            penWidth = (int)numWidth.Value;
            lblWidth.Text = $"Дебелина: ";
        }

        // ==================== Клас Shape ====================
        public class Shape
        {
            public string Tool { get; set; }
            public Point Start { get; set; }
            public Point End { get; set; }
            public Color PenColor { get; set; }
            public Color FillColor { get; set; }
            public int PenWidth { get; set; }

            public void Draw(Graphics g)
            {
                using (Pen pen = new Pen(PenColor, PenWidth))
                using (Brush brush = new SolidBrush(FillColor))
                {
                    Rectangle rect = new Rectangle(
                        Math.Min(Start.X, End.X),
                        Math.Min(Start.Y, End.Y),
                        Math.Abs(Start.X - End.X),
                        Math.Abs(Start.Y - End.Y));

                    switch (Tool)
                    {
                        case "Линия":
                            g.DrawLine(pen, Start, End);
                            break;

                        case "Правоъгълник":
                            if (FillColor != Color.Transparent)
                                g.FillRectangle(brush, rect);
                            g.DrawRectangle(pen, rect);
                            break;

                        case "Кръг":
                            if (FillColor != Color.Transparent)
                                g.FillEllipse(brush, rect);
                            g.DrawEllipse(pen, rect);
                            break;

                        case "Триъгълник":
                            Point[] tri = GetTrianglePoints(Start, End);
                            if (FillColor != Color.Transparent)
                                g.FillPolygon(brush, tri);
                            g.DrawPolygon(pen, tri);
                            break;
                    }
                }
            }
            private Point[] GetTrianglePoints(Point p1, Point p2)
            {
                int x1 = Math.Min(p1.X, p2.X);
                int y1 = Math.Min(p1.Y, p2.Y);
                int x2 = Math.Max(p1.X, p2.X);
                int y2 = Math.Max(p1.Y, p2.Y);

                Point top = new Point((x1 + x2) / 2, y1);
                Point left = new Point(x1, y2);
                Point right = new Point(x2, y2);
                return new Point[] { top, left, right };
            }
        }

        //====================== Чистене ==============================
        private void btnClear_Click(object sender, EventArgs e)
        {
            shapes.Clear();
            panelCanvas.Invalidate();
            statusLabel.Text = "Платното е изчистено.";
        }
        //====================== Запазване и отваряне ==========================
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png";
                sfd.Title = "Save your drawing";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap bmp = new Bitmap(panelCanvas.Width, panelCanvas.Height);
                    panelCanvas.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                    bmp.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);

                    statusLabel.Text = "Изображението е запазено!";
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "PNG Image|*.png";
                ofd.Title = "Open a drawing";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Image img = Image.FromFile(ofd.FileName);

                    // set the canvas background
                    panelCanvas.BackgroundImage = img;
                    panelCanvas.BackgroundImageLayout = ImageLayout.None;

                    statusLabel.Text = "Изображението е заредено.";
                    panelCanvas.Invalidate();
                }
            }
        }
        //=========================================================================
    }
}
