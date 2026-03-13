using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AhmedProductsApp
{
    public partial class FormAdd : Form
    {
        public string ProductName => textBoxProductName.Text;
        public decimal ProductPrice => decimal.Parse(textBoxProductPrice.Text);

        public FormAdd()
        {
            InitializeComponent();
        }
    }
}
