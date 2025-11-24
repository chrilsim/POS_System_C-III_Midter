using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CustomControls.RJControls
{
    [DefaultEvent("_TextChanged")]
    public partial class RJTextBox : UserControl
    {
        #region -> Fields
        private Color borderColor = Color.MediumSlateBlue;
        private Color borderFocusColor = Color.HotPink;
        private int borderSize = 2;
        private bool underlinedStyle = false;
        private bool isFocused = false;

        private int borderRadius = 0;
        private Color placeholderColor = Color.DarkGray;
        private string placeholderText = "";
        private bool isPlaceholder = false;
        private bool isPasswordChar = false;

        private TextBox textBox1 = new TextBox();

        public event EventHandler _TextChanged;
        #endregion

        #region -> Constructor
        public RJTextBox()
        {
            // Initialize the inner TextBox
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Dock = DockStyle.Fill;
            textBox1.BackColor = this.BackColor;
            textBox1.ForeColor = this.ForeColor;
            textBox1.Font = this.Font;

            // Forward events
            textBox1.TextChanged += textBox1_TextChanged;
            textBox1.Enter += textBox1_Enter;
            textBox1.Leave += textBox1_Leave;
            textBox1.KeyPress += textBox1_KeyPress;
            textBox1.Click += textBox1_Click;
            textBox1.MouseEnter += textBox1_MouseEnter;
            textBox1.MouseLeave += textBox1_MouseLeave;

            // Add TextBox to the UserControl
            this.Controls.Add(textBox1);

            // Optional: Set initial placeholder
            SetPlaceholder();
        }
        #endregion

        #region -> Properties
        [Category("RJ Code Advance")]
        public Color BorderColor { get => borderColor; set { borderColor = value; Invalidate(); } }

        [Category("RJ Code Advance")]
        public Color BorderFocusColor { get => borderFocusColor; set => borderFocusColor = value; }

        [Category("RJ Code Advance")]
        public int BorderSize
        {
            get => borderSize;
            set
            {
                if (value >= 1) { borderSize = value; Invalidate(); }
            }
        }

        [Category("RJ Code Advance")]
        public bool UnderlinedStyle { get => underlinedStyle; set { underlinedStyle = value; Invalidate(); } }

        [Category("RJ Code Advance")]
        public bool PasswordChar
        {
            get => isPasswordChar;
            set
            {
                isPasswordChar = value;
                if (!isPlaceholder)
                    textBox1.UseSystemPasswordChar = value;
            }
        }

        [Category("RJ Code Advance")]
        public bool Multiline { get => textBox1.Multiline; set { textBox1.Multiline = value; UpdateControlHeight(); } }

        [Category("RJ Code Advance")]
        public override Color BackColor
        {
            get => base.BackColor;
            set { base.BackColor = value; textBox1.BackColor = value; }
        }

        [Category("RJ Code Advance")]
        public override Color ForeColor
        {
            get => base.ForeColor;
            set { base.ForeColor = value; if (!isPlaceholder) textBox1.ForeColor = value; }
        }

        [Category("RJ Code Advance")]
        public override Font Font
        {
            get => base.Font;
            set { base.Font = value; textBox1.Font = value; if (DesignMode) UpdateControlHeight(); }
        }

        [Category("RJ Code Advance")]
        public string Texts
        {
            get => isPlaceholder ? "" : textBox1.Text;
            set
            {
                textBox1.Text = value;
                if (string.IsNullOrEmpty(value))
                    SetPlaceholder();
                else
                    RemovePlaceholder();
            }
        }

        [Category("RJ Code Advance")]
        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                if (value >= 0) { borderRadius = value; Invalidate(); }
            }
        }

        [Category("RJ Code Advance")]
        public Color PlaceholderColor
        {
            get => placeholderColor;
            set { placeholderColor = value; if (isPlaceholder) textBox1.ForeColor = value; }
        }

        [Category("RJ Code Advance")]
        public string PlaceholderText
        {
            get => placeholderText;
            set { placeholderText = value; SetPlaceholder(); }
        }
        #endregion

        #region -> Overridden Methods
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateControlHeight();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            UpdateControlHeight();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (borderRadius > 1)
            {
                Rectangle rectBorderSmooth = ClientRectangle;
                Rectangle rectBorder = Rectangle.Inflate(rectBorderSmooth, -borderSize, -borderSize);
                int smoothSize = borderSize > 0 ? borderSize : 1;

                using (GraphicsPath pathBorderSmooth = GetFigurePath(rectBorderSmooth, borderRadius))
                using (GraphicsPath pathBorder = GetFigurePath(rectBorder, borderRadius - borderSize))
                using (Pen penBorderSmooth = new Pen(Parent.BackColor, smoothSize))
                using (Pen penBorder = new Pen(isFocused ? borderFocusColor : borderColor, borderSize))
                {
                    penBorder.Alignment = PenAlignment.Center; // <-- key for smooth edges

                    // Set region for rounded corners
                    Region = new Region(pathBorderSmooth);
                    if (borderRadius > 15) SetTextBoxRoundedRegion();

                    // Draw underlined or normal style
                    if (underlinedStyle)
                    {
                        e.Graphics.DrawPath(penBorderSmooth, pathBorderSmooth);
                        e.Graphics.SmoothingMode = SmoothingMode.None;
                        e.Graphics.DrawLine(penBorder, 0, Height - 1, Width, Height - 1);
                    }
                    else
                    {
                        e.Graphics.DrawPath(penBorderSmooth, pathBorderSmooth);
                        e.Graphics.DrawPath(penBorder, pathBorder);
                    }
                }
            }
            else
            {
                using (Pen penBorder = new Pen(isFocused ? borderFocusColor : borderColor, borderSize))
                {
                    penBorder.Alignment = PenAlignment.Inset;
                    if (underlinedStyle)
                        e.Graphics.DrawLine(penBorder, 0, Height - 1, Width, Height - 1);
                    else
                        e.Graphics.DrawRectangle(penBorder, 0, 0, Width - 1, Height - 1);
                }
            }
        }

        #endregion

        #region -> Private Methods
        private void SetPlaceholder()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) && !string.IsNullOrEmpty(placeholderText))
            {
                isPlaceholder = true;
                textBox1.Text = placeholderText;
                textBox1.ForeColor = placeholderColor;
                textBox1.UseSystemPasswordChar = false;
            }
        }

        private void RemovePlaceholder()
        {
            if (isPlaceholder)
            {
                isPlaceholder = false;
                textBox1.Text = "";
                textBox1.ForeColor = ForeColor;
                textBox1.UseSystemPasswordChar = isPasswordChar;
            }
        }

        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void SetTextBoxRoundedRegion()
        {
            using (GraphicsPath pathTxt = Multiline
                ? GetFigurePath(textBox1.ClientRectangle, borderRadius - borderSize)
                : GetFigurePath(textBox1.ClientRectangle, borderSize * 2))
            {
                textBox1.Region = new Region(pathTxt);
            }
        }

        private void UpdateControlHeight()
        {
            if (!textBox1.Multiline)
            {
                int txtHeight = TextRenderer.MeasureText("Text", Font).Height + 1;
                textBox1.Multiline = true;
                textBox1.MinimumSize = new Size(0, txtHeight);
                textBox1.Multiline = false;
                Height = textBox1.Height + Padding.Top + Padding.Bottom;
            }
        }
        #endregion

        #region -> TextBox Events
        private void textBox1_TextChanged(object sender, EventArgs e) => _TextChanged?.Invoke(sender, e);
        private void textBox1_Click(object sender, EventArgs e) => OnClick(e);
        private void textBox1_MouseEnter(object sender, EventArgs e) => OnMouseEnter(e);
        private void textBox1_MouseLeave(object sender, EventArgs e) => OnMouseLeave(e);
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e) => OnKeyPress(e);

        private void textBox1_Enter(object sender, EventArgs e)
        {
            isFocused = true;
            Invalidate();
            RemovePlaceholder();
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            isFocused = false;
            Invalidate();
            SetPlaceholder();
        }
        #endregion
    }
}
