using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SQLServer_Connection.Models;
using Microsoft.Data.SqlClient;


namespace SQLServer_Connection.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var orders = new List<OrdersViewModel>();
            string connectionString = @"Server=localhost\SQL_PRACTICE;Database=ORDERS;Trusted_Connection=True;Encrypt=False;";

            //接続の確認
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    Debug.WriteLine("接続成功: " + conn.State);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("接続失敗: " + ex.Message);
            }

            //注文一覧取得SQL
            string query = @"
                            SELECT 
                             o.OrderID,
                             c.CustomerName,
                             CONVERT(date, o.OrderDate) AS OrderDate,
                             SUM(od.Quantity * od.Price) AS TotalAmount
                            FROM Orders o
                             INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                             INNER JOIN OrderDetails od ON o.OrderID = od.OrderID
                            GROUP BY o.OrderID, c.CustomerName, CONVERT(date, o.OrderDate)
                            ORDER BY o.OrderID;
                            ";

            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new OrdersViewModel
                            {
                                OrderID = (int)reader["OrderID"],
                                CustomerName = (string)reader["CustomerName"],
                                OrderDate = (DateTime)reader["OrderDate"],
                                TotalAmount = (int)reader["TotalAmount"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Orders取得エラー");
            }

            // モデルをビューに渡す
            return View(orders);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
