using System.Drawing;
using System.Windows.Forms;

namespace SpaceShooter.Entities
{
    public abstract class GameObject
    {
        public PictureBox Box;
        public bool IsAlive = true;

        public virtual Rectangle Bounds
        {
            get { return Box.Bounds; }
        }

        public virtual void Update()
        {
        }

        public void Destroy()
        {
            IsAlive = false;
            Box.Visible = false;
        }

        public static PictureBox MakePictureBox(Image img, int width, int height, int left, int top)
        {
            PictureBox pb = new PictureBox();
            pb.Image = img;
            pb.Width = width;
            pb.Height = height;
            pb.Left = left;
            pb.Top = top;
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
            pb.BackColor = Color.Transparent;
            return pb;
        }
    }
}
