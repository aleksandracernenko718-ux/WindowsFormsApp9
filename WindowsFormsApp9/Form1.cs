using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SimplePaintApp
{
    public partial class Form1 : Form
    {
        //створення фону
        Bitmap canvas;          
        Graphics gCanvas;
        //додавання фото
        Bitmap imageLayer;      
        Graphics gImage;

        Rectangle imageRect = Rectangle.Empty;
        bool movingImage = false;
        Point imageOffset;

        bool drawing = false; //малювання інструментами 
        Point startPoint, lastPoint;

        Pen pen;
        Color currentColor = Color.Black; //вибір кольору 

        enum Tool { Pen, Eraser, Line, Rectangle, Circle, Fill } //перелік інструментів 
        Tool currentTool = Tool.Pen;

        Stack<Bitmap> undoStack = new Stack<Bitmap>(); // скасування дій 
        Stack<Bitmap> redoStack = new Stack<Bitmap>();

        public Form1()
        {
            InitializeComponent();

            //створення конструктора канвас для роботи 
            canvas = new Bitmap(2000, 2000);
            gCanvas = Graphics.FromImage(canvas);
            gCanvas.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            gCanvas.Clear(Color.White);

            //початкове перо
            pen = new Pen(currentColor, 3)
            {
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round
            };

            try
            {
                if (penSize != null) pen.Width = (float)penSize.Value;
            }
            catch { }

            this.DoubleBuffered = true;
        }

        private void UpdatePen()
        {
            if (pen == null) return;
            pen.Color = currentColor;

            if (penSize != null)
                pen.Width = (float)penSize.Value;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e) 
        {
            //переміщення картинки
            if (imageLayer != null && imageRect.Contains(e.Location) && e.Button == MouseButtons.Right)
            {
                movingImage = true;
                imageOffset = new Point(e.X - imageRect.X, e.Y - imageRect.Y);
                return;
            }

            drawing = true;
            startPoint = lastPoint = e.Location;

            //робота заливки 
            if (currentTool == Tool.Fill)
            {
                if (IsOnImage(e.Location))
                {
                    int ix = e.X - imageRect.X;
                    int iy = e.Y - imageRect.Y;
                    if (ix >= 0 && iy >= 0 && ix < imageLayer.Width && iy < imageLayer.Height)
                        FloodFill(imageLayer, ix, iy, currentColor);
                }
                else
                {
                    if (e.X >= 0 && e.Y >= 0 && e.X < canvas.Width && e.Y < canvas.Height)
                        FloodFill(canvas, e.X, e.Y, currentColor);
                }

                SaveState();
                drawing = false;
                Invalidate();
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e) //переміщення картинки 
        {
            if (movingImage)
            {
                imageRect.X = e.X - imageOffset.X;
                imageRect.Y = e.Y - imageOffset.Y;
                Invalidate();
                return;
            }

            if (!drawing) return;

            bool onImage = IsOnImage(e.Location);

            //малювання
            Point imgPoint = new Point(e.X - imageRect.X, e.Y - imageRect.Y);

            switch (currentTool)
            {
                case Tool.Pen:
                    if (onImage && gImage != null)
                    {
                        Point lastImg = new Point(lastPoint.X - imageRect.X, lastPoint.Y - imageRect.Y);
                        gImage.DrawLine(pen, lastImg, imgPoint);
                    }
                    else
                    {
                        gCanvas.DrawLine(pen, lastPoint, e.Location);
                    }

                    lastPoint = e.Location;
                    Invalidate();
                    break;

                case Tool.Eraser:
                    using (Pen eraser = new Pen(Color.White, pen.Width + 10))
                    {
                        eraser.StartCap = eraser.EndCap = System.Drawing.Drawing2D.LineCap.Round;

                        if (onImage && gImage != null)
                        {
                            Point lastImg = new Point(lastPoint.X - imageRect.X, lastPoint.Y - imageRect.Y);
                            gImage.DrawLine(eraser, lastImg, imgPoint);
                        }
                        else
                        {
                            gCanvas.DrawLine(eraser, lastPoint, e.Location);
                        }
                    }
                    lastPoint = e.Location;
                    Invalidate();
                    break;

                case Tool.Line:
                case Tool.Rectangle:
                case Tool.Circle:
                    lastPoint = e.Location;
                    Invalidate();
                    break;
            }
        }
        //перевірка завершення роботи 
        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (movingImage)
            {
                movingImage = false;
                return;
            }

            if (!drawing) return;
            drawing = false;

            bool onImage = IsOnImage(e.Location);
            Graphics g = onImage ? gImage : gCanvas;

            Rectangle rect = RectFromPoints(startPoint, e.Location);

            if (onImage)
                rect = new Rectangle(rect.X - imageRect.X, rect.Y - imageRect.Y, rect.Width, rect.Height);

            if (currentTool == Tool.Line)
                g.DrawLine(pen, Transform(startPoint, onImage), Transform(e.Location, onImage));
            else if (currentTool == Tool.Rectangle)
                g.DrawRectangle(pen, rect);
            else if (currentTool == Tool.Circle)
                g.DrawEllipse(pen, rect);

            SaveState();
            Invalidate();
        }

        private bool IsOnImage(Point p) //перевірка чи малює на фоні чи на картинці 
        {
            return imageLayer != null && imageRect.Contains(p);
        }

        private Point Transform(Point p, bool onImage) //малювання в межах картинки 
        {
            if (!onImage) return p;
            return new Point(p.X - imageRect.X, p.Y - imageRect.Y);
        }

        private Rectangle RectFromPoints(Point p1, Point p2) //малювання прамокутника 
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p2.X - p1.X),
                Math.Abs(p2.Y - p1.Y)
            );
        }

        private void Form1_Paint(object sender, PaintEventArgs e) //малювання на основному фоні 
        {
            e.Graphics.DrawImage(canvas, 0, 0);

            if (imageLayer != null) //малювання на доданій картинці 
                e.Graphics.DrawImage(imageLayer, imageRect);

            if (drawing && (currentTool == Tool.Line || currentTool == Tool.Rectangle || currentTool == Tool.Circle)) // попереднє відображення фігури 
            {
                Rectangle rect = RectFromPoints(startPoint, lastPoint);
                switch (currentTool)
                {
                    case Tool.Line:
                        e.Graphics.DrawLine(pen, startPoint, lastPoint); //лінія 
                        break;
                    case Tool.Rectangle:
                        e.Graphics.DrawRectangle(pen, rect); //прямокутник 
                        break;
                    case Tool.Circle:
                        e.Graphics.DrawEllipse(pen, rect); //коло
                        break;
                }
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog(); //вибір картинки 
            dlg.Filter = "Image Files|*.png;*.jpg;*.bmp";

            if (dlg.ShowDialog() == DialogResult.OK) 
            {
                Image img = Image.FromFile(dlg.FileName); //завантаження картинки 

                imageLayer = new Bitmap(img.Width, img.Height); //створення власного шару для картинки
                gImage = Graphics.FromImage(imageLayer);
                gImage.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                gImage.DrawImage(img, 0, 0);

                imageRect = new Rectangle(0, 0, img.Width, img.Height);

                SaveState();
                Invalidate();
            }
        }

        private void btnSave_Click(object sender, EventArgs e) //збереження картинки 
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "PNG Image|*.png|JPEG Image|*.jpg";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                //об'єднання шарів
                using (Bitmap final = new Bitmap(canvas.Width, canvas.Height))
                using (Graphics gr = Graphics.FromImage(final))
                {
                    gr.DrawImage(canvas, 0, 0);
                    if (imageLayer != null)
                        gr.DrawImage(imageLayer, imageRect);
                    final.Save(dlg.FileName);
                }
            }
        }

        private void SaveState() //збереження стану картинки для Undo\Redo 
        {
            Bitmap merged = new Bitmap(canvas.Width, canvas.Height);
            using (Graphics gr = Graphics.FromImage(merged))
            {
                gr.DrawImage(canvas, 0, 0);
                if (imageLayer != null)
                    gr.DrawImage(imageLayer, imageRect);
            }
            undoStack.Push(merged);
            redoStack.Clear();
        }

        // Undo\Redo
        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (undoStack.Count == 0) return;

            redoStack.Push(CloneMerged());

            Bitmap img = undoStack.Pop();
            RestoreFromMerged(img);

            Invalidate();
        }

        private void btnRedo_Click(object sender, EventArgs e) //робота функції Redo
        {
            if (redoStack.Count == 0) return;

            undoStack.Push(CloneMerged());

            Bitmap img = redoStack.Pop();
            RestoreFromMerged(img);

            Invalidate();
        }

        Bitmap CloneMerged() //робота Undo\Redo
        {
            Bitmap merged = new Bitmap(canvas.Width, canvas.Height);
            using (Graphics gr = Graphics.FromImage(merged))
            {
                gr.DrawImage(canvas, 0, 0);
                if (imageLayer != null)
                    gr.DrawImage(imageLayer, imageRect);
            }
            return merged;
        }

        void RestoreFromMerged(Bitmap merged) //відновлення основного полотна із збереженого Undo/Redo стану
        {
            canvas = (Bitmap)merged.Clone();
            gCanvas = Graphics.FromImage(canvas);
            gCanvas.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            imageLayer = null;
            gImage = null;
            imageRect = Rectangle.Empty;
        }

        //заливка 
        void FloodFill(Bitmap bmp, int x, int y, Color newColor)
        {
            //заливка області 
            if (bmp == null) return;
            if (x < 0 || y < 0 || x >= bmp.Width || y >= bmp.Height) return;

            Color target = bmp.GetPixel(x, y); //визначення кольору 
            if (target.ToArgb() == newColor.ToArgb()) return;

            Stack<Point> pixels = new Stack<Point>();
            pixels.Push(new Point(x, y));

            while (pixels.Count > 0)
            {
                Point p = pixels.Pop();
                if (p.X < 0 || p.Y < 0 || p.X >= bmp.Width || p.Y >= bmp.Height) continue; //перевірка меж заливки 
                if (bmp.GetPixel(p.X, p.Y) != target) continue;

                bmp.SetPixel(p.X, p.Y, newColor);

                pixels.Push(new Point(p.X + 1, p.Y));
                pixels.Push(new Point(p.X - 1, p.Y));
                pixels.Push(new Point(p.X, p.Y + 1));
                pixels.Push(new Point(p.X, p.Y - 1));
            }
        }
         //вибір кольору 
        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                currentColor = cd.Color;
                UpdatePen();
            }
        }
        //встановлення інструментів для роботи 
        private void btnPen_Click(object sender, EventArgs e) => currentTool = Tool.Pen;
        private void btnEraser_Click(object sender, EventArgs e) => currentTool = Tool.Eraser;
        private void btnLine_Click(object sender, EventArgs e) => currentTool = Tool.Line;
        private void btnRect_Click(object sender, EventArgs e) => currentTool = Tool.Rectangle;
        private void btnCircle_Click(object sender, EventArgs e) => currentTool = Tool.Circle;
        private void btnFill_Click(object sender, EventArgs e) => currentTool = Tool.Fill;
        private void btnClear_Click(object sender, EventArgs e)
        {
           //очищення полотна
            gCanvas.Clear(Color.White); 
            imageLayer = null;
            gImage = null;
            imageRect = Rectangle.Empty;
            SaveState(); //збереження малюнку для повернення через Undo
            Invalidate();
        }

        //зміна товщини пензля 
        private void penSize_ValueChanged(object sender, EventArgs e)
        {
  
            if (pen != null && penSize != null)
            {
                pen.Width = (float)penSize.Value;
            }
        }
    }
}
