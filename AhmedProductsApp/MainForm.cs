using AhmedProductsApp.Data;
using AhmedProductsApp.Data.Models;

namespace AhmedProductsApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonAddProduct_Click(object sender, EventArgs e)
        {
            var addForm = new FormAdd();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                var name = addForm.ProductName;
                var price = addForm.ProductPrice;
                var newProduct = new Product()
                {
                    Name = name,
                    Price = price
                };
                AddProductInDb(newProduct);
                ReloadProducts();
            }
        }

        private void AddProductInDb(Product product)
        {
            using (var context = new ProductsDbContext())
            {
                context.Products.Add(product);
                context.SaveChanges();
            }
        }

        private void buttonEditProduct_Click(object sender, EventArgs e)
        {
            var selectedProduct = (Product)productBindingSource.Current;
            var editForm = new FormEdit(selectedProduct.Name, selectedProduct.Price);
            if(editForm.ShowDialog() == DialogResult.OK)
            {
                selectedProduct.Name = editForm.ProductName;
                selectedProduct.Price = editForm.ProductPrice;
                EditProductInDb(selectedProduct);
                ReloadProducts();
            }
        }

        private void EditProductInDb(Product product)
        {
            using (var context = new ProductsDbContext())
            {
                var productFromDb = context.Products.FirstOrDefault(p => p.Id == product.Id);
                if(productFromDb is not null)
                {
                    productFromDb.Name = product.Name;
                    productFromDb.Price = product.Price;
                    context.SaveChanges();
                }
            }
        }

        private void buttonDeleteProduct_Click(object sender, EventArgs e)
        {
            var selectedProduct = (Product)productBindingSource.Current;
            var deleteForm = new FormDelete(selectedProduct.Name);
            if(deleteForm.ShowDialog() == DialogResult.OK)
            {
                DeleteProductFromDb(selectedProduct);
                ReloadProducts();
            }
        }

        private void DeleteProductFromDb(Product product)
        {
            using (var context = new ProductsDbContext())
            {
                context.Remove(product);
                context.SaveChanges();
            }
        }

        private List<Product> LoadProductsFromDb()
        {
            using (var context = new ProductsDbContext())
            {
                return context.Products.ToList();
            }
        }

        private void ReloadProducts()
        {
            var products = LoadProductsFromDb();
            productBindingSource.DataSource = products;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ReloadProducts();
        }
    }
}
