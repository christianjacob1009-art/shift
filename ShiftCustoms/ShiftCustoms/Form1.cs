using System;
using System.Drawing;
using System.Windows.Forms;

namespace ShiftCustoms
{
    public partial class Form1 : Form
    {
        // ================= THEME COLORS =================
        private Color colorBackground = Color.FromArgb(15, 15, 15);
        private Color colorCard = Color.FromArgb(28, 28, 28);
        private Color colorAccent = Color.FromArgb(187, 134, 252);
        private Color colorText = Color.FromArgb(230, 230, 230);

        public Form1()
        {
            InitializeComponent();
            DesignUI();
        }

        private void DesignUI()
        {
            // ================= FORM SETTINGS =================
            this.Text = "SHIFT CUSTOMS | Elite Mechanical Gear";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = colorBackground;
            this.AutoScroll = true;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            // ================= HEADER =================
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.Black
            };

            this.Controls.Add(header);

            // ================= LOGO/TITLE =================
            Label title = new Label
            {
                Text = "SHIFT CUSTOMS",
                ForeColor = colorAccent,
                Font = new Font("Impact", 32),
                AutoSize = true,
                Location = new Point(50, 22)
            };

            header.Controls.Add(title);

            // ================= NAVIGATION =================
            FlowLayoutPanel navBar = new FlowLayoutPanel
            {
                Location = new Point(550, 38),
                Size = new Size(800, 45),
                BackColor = Color.Transparent
            };

            string[] menuItems =
            {
                "HOME",
                "SHOP",
                "KEYBOARDS",
                "SWITCHES",
                "COMMUNITY"
            };

            foreach (string item in menuItems)
            {
                Label navItem = new Label
                {
                    Text = item,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    AutoSize = true,
                    Margin = new Padding(25, 0, 25, 0),
                    Cursor = Cursors.Hand
                };

                navItem.MouseEnter += (s, e) =>
                {
                    ((Label)s).ForeColor = colorAccent;
                };

                navItem.MouseLeave += (s, e) =>
                {
                    ((Label)s).ForeColor = Color.White;
                };

                navBar.Controls.Add(navItem);
            }

            header.Controls.Add(navBar);

            // ================= HERO PRODUCT =================
            Panel heroCard = CreateProductCard(
                50,
                130,
                Properties.Resources.das3,
                "THE FUTURE OF TYPING\nMAY 2026 DROP\nLIMITED ONLY!",
                "View Details",
                colorAccent
            );

            this.Controls.Add(heroCard);

            // ================= SECOND PRODUCT =================
            Panel comboCard = CreateProductCard(
                50,
                600,
                Properties.Resources.das2,
                "X9 RGB BUNDLE\nKEYBOARD & MOUSE",
                "Add To Cart",
                Color.White
            );

            this.Controls.Add(comboCard);

            // ================= ABOUT SECTION =================
            CreateAboutSection();

            // ================= FOOTER =================
            Label footer = new Label
            {
                Text = "© 2026 SHIFT CUSTOMS | ALL RIGHTS RESERVED",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(500, 1720)
            };

            this.Controls.Add(footer);
        }

        // ================= PRODUCT CARD METHOD =================
        private Panel CreateProductCard(
            int x,
            int y,
            Image productImageSource,
            string titleText,
            string buttonText,
            Color buttonColor)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(1250, 420),
                BackColor = colorCard
            };

            // ================= PRODUCT IMAGE =================
            PictureBox productImage = new PictureBox
            {
                Size = new Size(750, 320),
                Location = new Point(30, 50),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(20, 20, 20),
                Image = productImageSource
            };

            card.Controls.Add(productImage);

            // ================= PRODUCT TITLE =================
            Label title = new Label
            {
                Text = titleText,
                ForeColor = buttonColor,
                Font = new Font("Impact", 28),
                AutoSize = false,
                Size = new Size(380, 180),
                Location = new Point(820, 90),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(title);

            // ================= ACTION BUTTON =================
            Button actionButton = new Button
            {
                Text = buttonText,
                Size = new Size(180, 50),
                Location = new Point(820, 300),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                ForeColor = buttonColor,
                Font = new Font("Segoe UI Semibold", 11),
                Cursor = Cursors.Hand
            };

            actionButton.FlatAppearance.BorderSize = 1;
            actionButton.FlatAppearance.BorderColor = buttonColor;

            // ================= BUTTON HOVER EFFECT =================
            actionButton.MouseEnter += (s, e) =>
            {
                actionButton.BackColor = buttonColor;
                actionButton.ForeColor = Color.Black;
            };

            actionButton.MouseLeave += (s, e) =>
            {
                actionButton.BackColor = Color.Transparent;
                actionButton.ForeColor = buttonColor;
            };

            card.Controls.Add(actionButton);

            return card;
        }

        // ================= ABOUT SECTION =================
        private void CreateAboutSection()
        {
            Panel aboutSection = new Panel
            {
                Location = new Point(50, 1080),
                Size = new Size(1250, 600),
                BackColor = Color.Transparent
            };

            this.Controls.Add(aboutSection);

            // ================= ABOUT TITLE =================
            Label aboutTitle = new Label
            {
                Text = "ABOUT\nUS",
                ForeColor = colorAccent,
                Font = new Font("Impact", 100, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(-10, 20)
            };

            aboutSection.Controls.Add(aboutTitle);

            // ================= ABOUT DESCRIPTION =================
            Label aboutDescription = new Label
            {
                Text =
                    "Shift Customs was founded with the vision of bringing creativity and personalization into the keyboard community.\n\n" +

                    "We specialize in premium mechanical keyboards, artisan keycaps, RGB setups, and enthusiast-grade accessories.\n\n" +

                    "Every build is designed to blend performance, aesthetics, and personality for gamers, creators, and professionals.\n\n" +

                    "Built in the Philippines and inspired by the global keyboard scene, Shift Customs continues to push modern desk setup culture forward.\n\n" +

                    "We believe keyboards are more than tools — they are expressions of style, identity, and creativity.",

                ForeColor = colorText,
                Font = new Font("Segoe UI", 12),
                Location = new Point(480, 55),
                Size = new Size(720, 500)
            };

            aboutSection.Controls.Add(aboutDescription);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}