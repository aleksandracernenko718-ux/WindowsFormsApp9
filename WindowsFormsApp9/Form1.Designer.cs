using System;

namespace SimplePaintApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTools;
        private System.Windows.Forms.NumericUpDown penSize;

        protected override void Dispose(bool disposing) //очищення 
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent() //створення елементів 
        {
            this.components = new System.ComponentModel.Container();
            this.panelTools = new System.Windows.Forms.Panel();
            this.penSize = new System.Windows.Forms.NumericUpDown();

            this.SuspendLayout();

            this.panelTools.BackColor = System.Drawing.SystemColors.ControlLight; //сворення фону для інструментів 
            this.panelTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTools.Height = 60; //висота панелі для кнопок інструментів 
            this.panelTools.Name = "panelTools";

            int x = 10;

            void AddButton(string text, System.EventHandler click, int width = 70) //додавння кнопок інструментів 
            {
                System.Windows.Forms.Button btn = new System.Windows.Forms.Button(); //створення кнопки 
                btn.Location = new System.Drawing.Point(x, 10); //розташування 
                btn.Size = new System.Drawing.Size(width, 40); //розмір
                btn.Text = text;
                btn.Click += click;
                panelTools.Controls.Add(btn);
                x += width + 5;
            }

            AddButton("Кисть", btnPen_Click);
            AddButton("Гумка", btnEraser_Click);
            AddButton("Колір", btnColor_Click);
            AddButton("Лінія", btnLine_Click);
            AddButton("Прямокутник", btnRect_Click, 95);
            AddButton("Коло", btnCircle_Click);
            AddButton("Заливка", btnFill_Click);

            //товщина пензля 
            this.penSize.Location = new System.Drawing.Point(x, 15);
            this.penSize.Minimum = 1;
            this.penSize.Maximum = 50;
            this.penSize.Value = 3;
            this.penSize.Size = new System.Drawing.Size(60, 20);
            this.penSize.ValueChanged += new System.EventHandler(this.penSize_ValueChanged);
            panelTools.Controls.Add(this.penSize);
            x += 70;

            // додавання кнопок Undo/Redo
            AddButton("←", btnUndo_Click);
            AddButton("→", btnRedo_Click);

            //робота Undo\Redo
            AddButton("Очистити", btnClear_Click, 90);
            AddButton("Відкрити", btnOpen_Click, 90);
            AddButton("Зберегти", btnSave_Click, 90);

            this.Controls.Add(panelTools);

            // Form1
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; //масштаб 
            this.ClientSize = new System.Drawing.Size(1000, 700); //розмір робочої області 
            this.Name = "Form1";
            this.Text = "Графічний редактор"; //назва проекту 
            //малювання мишею
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseUp);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);

            ((System.ComponentModel.ISupportInitialize)(this.penSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.penSize)).EndInit();

            this.ResumeLayout(false);
        }
       //зміна товщини пензля 
        private void PenSize_ValueChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
