using PhotoPoint.Models;
using Microsoft.Data.SqlClient;

namespace PhotoPoint.Repositories
{
    public class AdoExample
    {
        public List<Product> GetProducts()
        {
            List<Product> products = new List<Product>();
            using (SqlConnection connection = new SqlConnection("Server=Srv2\\pupils;DataBase=LibraryDemo;"))
            {
                using (SqlCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.CommandText = "select * from Products";

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        products.Add(
                            new Product
                            {
                                ProdName = dr["name"].ToString(),
                              
                         

                            });
                    }
                }
            }
            return products;
        }
    }
}
