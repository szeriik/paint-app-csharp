namespace PaintApp_C_
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.DrawingPanel = new System.Windows.Forms.Panel();
            this.closeButton = new System.Windows.Forms.Button();
            this.resetButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.blue_PictureBox = new System.Windows.Forms.PictureBox();
            this.red_PicureBox = new System.Windows.Forms.PictureBox();
            this.green_PicureBox = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.black_PicureBox = new System.Windows.Forms.PictureBox();
            this.yellow_PictureBox = new System.Windows.Forms.PictureBox();
            this.pink_PicureBox = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.blue_PictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.red_PicureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.green_PicureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.black_PicureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yellow_PictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pink_PicureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // DrawingPanel
            // 
            this.DrawingPanel.BackColor = System.Drawing.Color.White;
            this.DrawingPanel.Location = new System.Drawing.Point(12, 47);
            this.DrawingPanel.Name = "DrawingPanel";
            this.DrawingPanel.Size = new System.Drawing.Size(895, 417);
            this.DrawingPanel.TabIndex = 0;
            this.DrawingPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.DrawingPanel_Paint);
            this.DrawingPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DrawingPanel_MouseDown);
            this.DrawingPanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DrawingPanel_MouseMove);
            this.DrawingPanel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DrawingPanel_MouseUp);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(882, 13);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(27, 23);
            this.closeButton.TabIndex = 1;
            this.closeButton.Text = "X";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // resetButton
            // 
            this.resetButton.Location = new System.Drawing.Point(818, 13);
            this.resetButton.Name = "resetButton";
            this.resetButton.Size = new System.Drawing.Size(56, 23);
            this.resetButton.TabIndex = 1;
            this.resetButton.Text = "Törlés";
            this.resetButton.UseVisualStyleBackColor = true;
            this.resetButton.Click += new System.EventHandler(this.resetButton_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gray;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.closeButton);
            this.panel1.Controls.Add(this.DrawingPanel);
            this.panel1.Controls.Add(this.resetButton);
            this.panel1.Controls.Add(this.blue_PictureBox);
            this.panel1.Controls.Add(this.red_PicureBox);
            this.panel1.Controls.Add(this.green_PicureBox);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.black_PicureBox);
            this.panel1.Controls.Add(this.yellow_PictureBox);
            this.panel1.Controls.Add(this.pink_PicureBox);
            this.panel1.Location = new System.Drawing.Point(0, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(919, 478);
            this.panel1.TabIndex = 6;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.White;
            this.pictureBox2.Image = global::PaintApp_C_.Properties.Resources.vodorpaint;
            this.pictureBox2.Location = new System.Drawing.Point(503, 6);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(33, 35);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // blue_PictureBox
            // 
            this.blue_PictureBox.BackColor = System.Drawing.Color.RoyalBlue;
            this.blue_PictureBox.Location = new System.Drawing.Point(738, 6);
            this.blue_PictureBox.Name = "blue_PictureBox";
            this.blue_PictureBox.Size = new System.Drawing.Size(34, 35);
            this.blue_PictureBox.TabIndex = 2;
            this.blue_PictureBox.TabStop = false;
            this.blue_PictureBox.Click += new System.EventHandler(this.blue_PictureBox_Click);
            // 
            // red_PicureBox
            // 
            this.red_PicureBox.BackColor = System.Drawing.Color.Red;
            this.red_PicureBox.Location = new System.Drawing.Point(778, 6);
            this.red_PicureBox.Name = "red_PicureBox";
            this.red_PicureBox.Size = new System.Drawing.Size(34, 35);
            this.red_PicureBox.TabIndex = 1;
            this.red_PicureBox.TabStop = false;
            this.red_PicureBox.Click += new System.EventHandler(this.red_PicureBox_Click);
            // 
            // green_PicureBox
            // 
            this.green_PicureBox.BackColor = System.Drawing.Color.Green;
            this.green_PicureBox.Location = new System.Drawing.Point(698, 6);
            this.green_PicureBox.Name = "green_PicureBox";
            this.green_PicureBox.Size = new System.Drawing.Size(34, 35);
            this.green_PicureBox.TabIndex = 3;
            this.green_PicureBox.TabStop = false;
            this.green_PicureBox.Click += new System.EventHandler(this.green_PicureBox_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Image = global::PaintApp_C_.Properties.Resources.radirpaint1;
            this.pictureBox1.Location = new System.Drawing.Point(542, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(33, 35);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // black_PicureBox
            // 
            this.black_PicureBox.BackColor = System.Drawing.Color.Black;
            this.black_PicureBox.Location = new System.Drawing.Point(581, 6);
            this.black_PicureBox.Name = "black_PicureBox";
            this.black_PicureBox.Size = new System.Drawing.Size(34, 35);
            this.black_PicureBox.TabIndex = 5;
            this.black_PicureBox.TabStop = false;
            this.black_PicureBox.Click += new System.EventHandler(this.black_PicureBox_Click);
            // 
            // yellow_PictureBox
            // 
            this.yellow_PictureBox.BackColor = System.Drawing.Color.Yellow;
            this.yellow_PictureBox.Location = new System.Drawing.Point(659, 6);
            this.yellow_PictureBox.Name = "yellow_PictureBox";
            this.yellow_PictureBox.Size = new System.Drawing.Size(34, 35);
            this.yellow_PictureBox.TabIndex = 5;
            this.yellow_PictureBox.TabStop = false;
            this.yellow_PictureBox.Click += new System.EventHandler(this.yellow_PictureBox_Click);
            // 
            // pink_PicureBox
            // 
            this.pink_PicureBox.BackColor = System.Drawing.Color.Pink;
            this.pink_PicureBox.Location = new System.Drawing.Point(619, 6);
            this.pink_PicureBox.Name = "pink_PicureBox";
            this.pink_PicureBox.Size = new System.Drawing.Size(34, 35);
            this.pink_PicureBox.TabIndex = 4;
            this.pink_PicureBox.TabStop = false;
            this.pink_PicureBox.Click += new System.EventHandler(this.pink_PicureBox_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(919, 477);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "PaintApp";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.blue_PictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.red_PicureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.green_PicureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.black_PicureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yellow_PictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pink_PicureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel DrawingPanel;
        private System.Windows.Forms.PictureBox red_PicureBox;
        private System.Windows.Forms.PictureBox pink_PicureBox;
        private System.Windows.Forms.PictureBox green_PicureBox;
        private System.Windows.Forms.PictureBox blue_PictureBox;
        private System.Windows.Forms.PictureBox yellow_PictureBox;
        private System.Windows.Forms.PictureBox black_PicureBox;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

