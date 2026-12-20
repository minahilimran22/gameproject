using System;
using System.Drawing;
using System.Windows.Forms;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Entities
{
    public class Player : GameObject, IMovable
    {
        public bool GoLeft, GoRight, GoUp, GoDown, Firing;

        private ProgressBar healthBar;
        private Form form;
        private int speed = 8;
        private int fireDelay = 0;
        private int hitDelay = 0;

        public Player(PictureBox ship, ProgressBar bar, Form form)
        {
            Box = ship;
            healthBar = bar;
            this.form = form;
        }

        public int Health
        {
            get { return healthBar.Value; }
        }

        public override Rectangle Bounds
        {
            get { return new Rectangle(Box.Left + 8, Box.Top + 6, Box.Width - 16, Box.Height - 12); }
        }

        public void Reset()
        {
            IsAlive = true;
            Box.Visible = true;
            healthBar.Value = 100;
            Box.Left = (form.ClientSize.Width - Box.Width) / 2;
            Box.Top = form.ClientSize.Height - Box.Height - 40;
            GoLeft = GoRight = GoUp = GoDown = Firing = false;
            fireDelay = 0;
            hitDelay = 0;
            MoveHealthBar();
        }

        public void Move()
        {
            if (GoLeft)
            {
                Box.Left = Box.Left - speed;
            }
            if (GoRight)
            {
                Box.Left = Box.Left + speed;
            }
            if (GoUp)
            {
                Box.Top = Box.Top - speed;
            }
            if (GoDown)
            {
                Box.Top = Box.Top + speed;
            }

            if (Box.Left < 0)
            {
                Box.Left = 0;
            }
            if (Box.Right > form.ClientSize.Width)
            {
                Box.Left = form.ClientSize.Width - Box.Width;
            }
            if (Box.Top < form.ClientSize.Height / 2)
            {
                Box.Top = form.ClientSize.Height / 2;
            }
            if (Box.Top > form.ClientSize.Height - Box.Height - 20)
            {
                Box.Top = form.ClientSize.Height - Box.Height - 20;
            }
            MoveHealthBar();
        }

        private void MoveHealthBar()
        {
            healthBar.Left = Box.Left;
            healthBar.Top = Box.Bottom + 2;
        }

        public override void Update()
        {
            Move();
            if (fireDelay > 0)
            {
                fireDelay--;
            }
            if (hitDelay > 0)
            {
                hitDelay--;
                Box.Visible = hitDelay % 6 < 3;
                if (hitDelay == 0)
                {
                    Box.Visible = true;
                }
            }
        }

        public bool CanFire()
        {
            if (Firing && fireDelay == 0)
            {
                fireDelay = 12;
                return true;
            }
            return false;
        }

        public void TakeDamage(int amount)
        {
            if (hitDelay > 0)
            {
                return;
            }
            healthBar.Value = Math.Max(0, healthBar.Value - amount);
            hitDelay = 30;
            Sound.Play("hit");
            if (healthBar.Value == 0)
            {
                IsAlive = false;
            }
        }
    }
}
