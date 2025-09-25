using CSharpEgitimKampi501.Dtos;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi501
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection("Data Source=localhost;Initial Catalog=EgitimKampi501Db;Integrated Security=True");

        private async void btnList_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM TblProduct";
            var values = await connection.QueryAsync<ResultProductDto>(query);
            dataGridView1.DataSource = values;



        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string query= "INSERT INTO TblProduct (ProductName,ProductStock,ProductPrice,ProductCategory) VALUES (@ProductName,@ProductStock,@ProductPrice,@ProductCategory)";
            var paramaters = new DynamicParameters();
            paramaters.Add("@ProductName", txtProductName.Text);
            paramaters.Add("@ProductStock", int.Parse(txtProductStock.Text));
            paramaters.Add("@ProductPrice", decimal.Parse(txtProductPrice.Text));
            paramaters.Add("@ProductCategory", txtProductCategory.Text);
            await connection.ExecuteAsync(query,paramaters);
            MessageBox.Show("Ürün Eklendi");
        }

        private async void btnDel_Click(object sender, EventArgs e)
        {
            string qary = "DELETE FROM TblProduct WHERE ProductId=@ProductId";
            var paramaters= new DynamicParameters();
            paramaters.Add("@ProductId",int.Parse(txtProductId.Text));
            await connection.ExecuteAsync(qary,paramaters);
            MessageBox.Show("Ürün Silindi");
        }

        private async void btnUp_Click(object sender, EventArgs e)
        {
            string query = "UPDATE TblProduct SET ProductName=@ProductName,ProductStock=@ProductStock," +
                "ProductPrice=@ProductPrice,ProductCategory=@ProductCategory WHERE ProductId=@ProductId";
            var paramaters = new DynamicParameters();
            paramaters.Add("@ProductId", int.Parse(txtProductId.Text));
            paramaters.Add("@ProductName", txtProductName.Text);
            paramaters.Add("@ProductStock", int.Parse(txtProductStock.Text));
            paramaters.Add("@ProductPrice", decimal.Parse(txtProductPrice.Text));
            paramaters.Add("@ProductCategory", txtProductCategory.Text);
            await connection.ExecuteAsync(query, paramaters);
            MessageBox.Show("Ürün Güncellendi");
        }

        private async void btnGetById_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM TblProduct WHERE ProductId=@ProductId";
            var paramaters = new DynamicParameters();
            paramaters.Add("@ProductId", int.Parse(txtProductId.Text));

            var values = await connection.QueryAsync(query, paramaters);

            if (values.Any())
            {
                // values.Any() => values içerisinde herhangi bir eleman var mı? Eğer varsa şu değeri döndürür.
                

                dataGridView1.DataSource = values;
            }
            else
            {
                MessageBox.Show("Böyle bir ürün yok: "+ values.Any());
            }
                


        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            string query = "Select Count(*) from TblProduct";
           // var totalProduct =  connection.QueryAsync<int>(query).Result.SingleOrDefault();//Result => Sorguyu beklemeden sonucu alır. SingleOrDefault() => Tek bir değer döner.
            var totalProduct = await connection.QueryFirstOrDefaultAsync<int>(query);//QueryFirstOrDefaultAsync => Sorguyu bekler ve tek bir değer döner.
            lblTotalProduct.Text = totalProduct.ToString();

            string query2 = "Select ProductName From TblProduct Where ProductPrice=(Select Max(ProductPrice) From TblProduct)";
            var MaxPriceProduct = await connection.QueryFirstOrDefaultAsync<string>(query2);
            lblMaxPriceProduct.Text = MaxPriceProduct;

            string query3 = "Select Count(Distinct ProductCategory) From TblProduct";
            var totalCategory = await connection.QueryFirstOrDefaultAsync<int>(query3);
            lblTotalCategory.Text = totalCategory.ToString();
        }
    }
}
