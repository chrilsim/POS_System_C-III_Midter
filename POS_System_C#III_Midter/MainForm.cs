using POS_System_C_III_Midter.Models;
using POS_System_C_III_Midter.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http.Headers;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS_System_C_III_Midter
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            InitializeFormInstances();
            RoundButton(buttonUser, 15);
            RoundButton(buttonUserRole, 15);
            RoundButton(buttonRole, 15);
            RoundButton(buttonProduct, 15);
            RoundButton(buttonCategory, 15);
            RoundButton(buttonAddStock, 15);
            RoundButton(buttonSale, 15);
            RoundButton(buttonSaleDetail, 15);
            RoundButton(buttonCustomer, 15);
            RoundButton(buttonSupplier, 15);
            RoundButton(buttonProduct, 10);
            
            buttonProfill.Text = LogIn.NameUser;
            labelAll_Click.Text = "User";
            pictureBoxAll_Click.Image = Properties.Resources.person_30dp_FFFFFF_FILL0_wght400_GRAD0_opsz24;

        }
        private Button _currentActiveButton;
        private Dictionary<Type, Form> _formInstances = new Dictionary<Type, Form>();
        
        private void InitializeFormInstances()
        {
           
            _formInstances[typeof(UserForm)] = new UserForm();
            _formInstances[typeof(UserRoleForm)] = new UserRoleForm();
            _formInstances[typeof(ProductForm)] = new ProductForm();
            _formInstances[typeof(CategoryForm)] = new CategoryForm();
            _formInstances[typeof(AddStockForm)] = new AddStockForm();
            _formInstances[typeof(SupplierForm)] = new SupplierForm();
            _formInstances[typeof(CustomerForm)] = new CustomerForm();
            _formInstances[typeof(RoleForm)] = new RoleForm();
            _formInstances[typeof(ProfillForm)] = new ProfillForm();
            _formInstances[typeof(SaleForm)] = new SaleForm();
            _formInstances[typeof(SaleDetailForm)] = new SaleDetailForm();


        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            SetActiveButton(buttonUser);
            ShowForm<UserForm>();

        }
        private void SetActiveButton(Button activeButton)
        {
            if (_currentActiveButton != null && _currentActiveButton != activeButton)
            {
                _currentActiveButton.BackColor = Color.FromArgb(0, 0, 192);
                _currentActiveButton.ForeColor = Color.White;
                _currentActiveButton.Font = new Font(_currentActiveButton.Font, FontStyle.Bold);

                _currentActiveButton.Font = new Font(_currentActiveButton.Font, FontStyle.Regular);
            }

            activeButton.BackColor = Color.FromArgb(100, 180, 255);
            activeButton.ForeColor = Color.Black;
            activeButton.Font = new Font(activeButton.Font, FontStyle.Bold);
            _currentActiveButton = activeButton;
        }
        //private void ShowForm<T>() where T : Form
        //{
        //    if (_formInstances.TryGetValue(typeof(T), out Form form))
        //    {
        //        panelShow.Controls.Clear();
        //        form.TopLevel = false;
        //        form.FormBorderStyle = FormBorderStyle.None;
        //        form.Dock = DockStyle.Fill;
        //        panelShow.Controls.Add(form);
        //        form.Show();
        //    }
        //}
        private void ShowForm<T>() where T : Form, new()
        {
            if (panelShow.Controls.Count > 0)
            {
                Form oldForm = panelShow.Controls[0] as Form;
                if (oldForm != null)
                {
                    oldForm.Close();
                    panelShow.Controls.Clear();
                }
            }

            if (!_formInstances.TryGetValue(typeof(T), out Form form) || form.IsDisposed)
            {
                form = new T();
                _formInstances[typeof(T)] = form;
            }
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelShow.Controls.Add(form);
            form.Show();
        }


        private void RoundButton(Button btn, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(btn.Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(btn.Width - radius, btn.Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, btn.Height - radius, radius, radius), 90, 90);
            path.CloseFigure();

            btn.Region = new Region(path);

            
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(Color.Navy, 1.5f)) 
                {
                    e.Graphics.DrawPath(pen, path);
                }
            };
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
           

        }

        private void buttonAddStock_Click(object sender, EventArgs e)
        {
            SetActiveButton(buttonAddStock);
            ShowForm<AddStockForm>();
            labelAll_Click.Text = "Add Stock";
            pictureBoxAll_Click.Image = Properties.Resources.AddStock;
        }

        private void buttonCustomer_Click(object sender, EventArgs e)
        {
            SetActiveButton(buttonCustomer);
            ShowForm<CustomerForm>();
            labelAll_Click.Text = "Customer";
            pictureBoxAll_Click.Image = Properties.Resources.Customer;
        }

        private void buttonLogOut_Click(object sender, EventArgs e)
        {
            var chek = MessageBox.Show("Log Uot ?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (chek != DialogResult.Yes)
            {
                return;
            }
            else
            {
                this.Hide();
                LogInForm logInForm = new LogInForm();
                logInForm.Show();
            }
           
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonUser_Click(object sender, EventArgs e)
        {
            SetActiveButton(buttonUser);
            ShowForm<UserForm>();
            labelAll_Click.Text = "User";
            pictureBoxAll_Click.Image= Properties.Resources.person_30dp_FFFFFF_FILL0_wght400_GRAD0_opsz24;
        }

        private void buttonUserRole_Click(object sender, EventArgs e)
        {
            SetActiveButton(buttonUserRole);
            ShowForm<UserRoleForm>();
            labelAll_Click.Text = "User Role";
            pictureBoxAll_Click.Image = Properties.Resources.UserRole;
          


        }

        private void buttonRole_Click(object sender, EventArgs e)
        {
            SetActiveButton(buttonRole);
            ShowForm<RoleForm>();
            labelAll_Click.Text = "Role";
            pictureBoxAll_Click.Image = Properties.Resources.Role;
        }

        private void buttonProduct_Click(object sender, EventArgs e)
        {
            SetActiveButton(buttonProduct);
            ShowForm<ProductForm>();
            labelAll_Click.Text = "Product";
            pictureBoxAll_Click.Image = Properties.Resources.Product;
        }

        private void buttonCategory_Click(object sender, EventArgs e)
        {
            SetActiveButton(buttonCategory);
            ShowForm<CategoryForm>();
            labelAll_Click.Text = "Category";
            pictureBoxAll_Click.Image = Properties.Resources.Category;
        }

        private void buttonSupplier_Click(object sender, EventArgs e)
        {
            SetActiveButton(buttonSupplier);
            ShowForm<SupplierForm>();
            labelAll_Click.Text = "Supplier";
            pictureBoxAll_Click.Image = Properties.Resources.Supplier;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panelClickProfall_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void buttonProfill_Click(object sender, EventArgs e)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Font = new Font("Khmer OS Battambang", 10);
            menu.RenderMode = ToolStripRenderMode.System;

            ToolStripMenuItem item1 = new ToolStripMenuItem("Log Out");

            item1.Click += (s, ev) =>
            {
                var chek= MessageBox.Show("Log Uot ?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(chek != DialogResult.Yes)
                {
                    return;
                }
                else
                {
                    this.Hide();
                    LogInForm logInForm = new LogInForm();
                    logInForm.Show();
                }
            };

            ToolStripMenuItem item2 = new ToolStripMenuItem("Seting");
            item2.Click += (s, ev) =>
            {
               
                ShowForm<ProfillForm>();
                SetActiveButton(buttonProfill);
                labelAll_Click.Text = "View Profill";
                pictureBoxAll_Click.Image = Properties.Resources.user__1_;

            };

            ToolStripMenuItem item3 = new ToolStripMenuItem("Log In");
            item3.Click += (s, ev) =>
            {
                if (MessageBox.Show("តើអ្នកពិតជាចង់ចាកចេញមែនទេ?", "អោយយល់ព្រម", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    //Loginform form = new Loginform();
                    //form.Show();
                    //this.Close();
                }
            };
            menu.Items.Add(item1);
            menu.Items.Add(item2);
            menu.Items.Add(item3);

            menu.Show(buttonProfill, 0, buttonProfill.Height);
        }

        private void buttonSale_Click(object sender, EventArgs e)
        {
            SetActiveButton(buttonSale);
            ShowForm<SaleForm>();
            labelAll_Click.Text = "Sale";
            pictureBoxAll_Click.Image = Properties.Resources.sale;
        }

        private void buttonSaleDetail_Click(object sender, EventArgs e)
        {

            SetActiveButton(buttonSaleDetail);
            ShowForm<SaleDetailForm>();
            labelAll_Click.Text = "Sale Detail";
            pictureBoxAll_Click.Image = Properties.Resources.SaleDetail;
        }
    }
}
