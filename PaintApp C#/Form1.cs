using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace PaintApp_C_
{
    public partial class Form1 : Form
    {

        Graphics graphics;
        int X = -1;
        int Y = -1;
        bool moving = false;
        Pen pen;


        public Form1()
        {
            InitializeComponent();
            graphics = DrawingPanel.CreateGraphics();
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            pen = new Pen (Color.Black);
            pen.StartCap = pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.Width = 10;
        }

        private void DrawingPanel_MouseDown(object sender, MouseEventArgs e)
        {
            moving = true;
            X = e.X;
            Y = e.Y;
        }

        private void DrawingPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (moving && X != -1 && Y != -1)
            {
                graphics.DrawLine(pen, new Point(X, Y), e.Location);
                X = e.X;
                Y = e.Y;
                DrawingPanel.Cursor = Cursors.Cross;

            }

        }

        private void DrawingPanel_MouseUp(object sender, MouseEventArgs e)
        {
            moving = false;
            X = -1;
            Y = -1;
        }

        private void yellow_PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = (PictureBox)sender;
            pen.Color = pictureBox.BackColor;
            DrawingPanel.Cursor= Cursors.Default;
        }

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void blue_PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = (PictureBox)sender;
            pen.Color = pictureBox.BackColor;
            DrawingPanel.Cursor = Cursors.Default;
        }

        private void red_PicureBox_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = (PictureBox)sender;
            pen.Color = pictureBox.BackColor;
            DrawingPanel.Cursor = Cursors.Default;
        }

        private void green_PicureBox_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = (PictureBox)sender;
            pen.Color = pictureBox.BackColor;
            DrawingPanel.Cursor = Cursors.Default;
        }

        private void pink_PicureBox_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = (PictureBox)sender;
            pen.Color = pictureBox.BackColor;
            DrawingPanel.Cursor = Cursors.Default;
        }
        
        private void black_PicureBox_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = (PictureBox)sender;
            pen.Color = pictureBox.BackColor;
            DrawingPanel.Cursor = Cursors.Default;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pen.Color = Color.White;
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            graphics.Clear(Color.White);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                
                Color selectedColor = colorDialog.Color;             
                DrawingPanel.BackColor = selectedColor;
            }
        }
    }
}
