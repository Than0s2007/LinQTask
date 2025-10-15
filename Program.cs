using ConsoleApp2.Data;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _db = new ApplicationDbContext();
            /*
            var customer = _db.Customers.Select(e => new
            {
                e.FirstName,
                e.LastName,
                e.Email
            });

            foreach (var item in customer)
            {
                Console.WriteLine($"{item.FirstName} {item.LastName} {item.Email}");
            }
            */



            /*
            var orders = _db.Orders
                .Where(e => e.StaffId == 3)
                .Select(e => new
                 {

                    e.OrderId,
                    e.OrderDate,
                    CustomerFirstName = e.Customer.FirstName,
                    CustomerLastName = e.Customer.LastName,
                    StaffFirstName = e.Staff.FirstName,
                    StaffLastName = e.Staff.LastName
                 });
            */




            /*
            var products = _db.Products
                .Where(e => e.Category.CategoryName == "Mountain Bikes")
                .Select(e => new
                {
                    e.ProductId,
                    e.ProductName,
                    e.Brand.BrandName,
                    e.Category.CategoryName,
                    e.ListPrice
                });
            foreach (var item in products) {
                Console.WriteLine($"{item.ProductName}");
            }
            */

            /*
            var OredersCount = _db.Orders
                .GroupBy(e => e.StoreId)
                .Select(g => new
                {
                    StoreId = g.Key,
                    OrdersCount = g.Count()
                });
            foreach (var item in OredersCount) 
            {
                Console.WriteLine($"StoreId: {item.StoreId} - OrdersCount: {item.OrdersCount}");
            }
            */

            /*
            var NullShippedDateOrders = _db.Orders
                .Where(e => e.ShippedDate == null)
                .Select(e => new
                {
                    e.OrderId,
                    e.OrderDate,
                    e.RequiredDate,
                    e.ShippedDate
                });
            foreach (var item in NullShippedDateOrders) 
            {
                Console.WriteLine($"OrderId: {item.OrderId} - OrderDate: {item.OrderDate} - RequiredDate: {item.RequiredDate} - ShippedDate: {item.ShippedDate}");
            }
            */



            /*
            var CustomerOrdersCount = _db.Orders
                .Select(e => new
                {
                    e.Customer.CustomerId,
                    e.Customer.FirstName,
                    e.Customer.LastName,
                    OrdersCount = _db.Orders.Count(o => o.CustomerId == e.Customer.CustomerId)
                });
            foreach (var item in CustomerOrdersCount) 
            {
                Console.WriteLine($"CustomerId: {item.CustomerId} - Name: {item.FirstName} {item.LastName} - OrdersCount: {item.OrdersCount}");
            }
            */



            /*
            var productsNoOrders = _db.Products
                .Where(p => !_db.OrderItems.Any(oi => oi.ProductId == p.ProductId))
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.ListPrice
                });
            */



            /*
            var prductsinStock = _db.Products
                .Where(p => _db.Stocks.Any(s => s.ProductId == p.ProductId && s.Quantity < 5))
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.ListPrice
                });
            */

            //var firstProduct = _db.Products.FirstOrDefault();

            /*
            var Products = _db.Products
                .Where(e => e.ModelYear == 2013);
            foreach (var item in Products)
            {
                Console.WriteLine($"{item.ProductName}");
            }
            */


            /*
            var productsTimesOrdered = _db.Products
                .Select(p => new
                {
                    p.ProductName,
                    TimesOrdered = _db.OrderItems.Count(o => o.ProductId == p.ProductId)
                });

            foreach (var item in productsTimesOrdered)
            {
                Console.WriteLine($"Name: {item.ProductName} - Times Ordered: {item.TimesOrdered}");
            }
            */

            /*
            var CategoriesProductsCount = _db.Categories
                .Select(c => new
                {
                    c.CategoryName,
                    ProductCount = _db.Products.Count(p => p.CategoryId == c.CategoryId)
                });

            foreach (var category in CategoriesProductsCount)
            {
                Console.WriteLine($"{category.CategoryName} count is : {category.ProductCount}");
            }
            */

            /*
            var AvgListPriceByProduct = _db.Products.Average(p => p.ListPrice);
            Console.WriteLine($"Avg List Price By Product is : {AvgListPriceByProduct}");
            */

            /*
            var Product = _db.Products.Find(5);
            Console.WriteLine(Product.ProductName);
            */

            /*

            var OrdreredProducts = _db.OrderItems
                .Where(p => p.Quantity > 3)
                .Select(p => new
                {
                    p.Product.ProductName,
                    p.Quantity,
                    p.Order.OrderId,
                })
                .Distinct();

            foreach (var item in OrdreredProducts)
            {
                Console.WriteLine($"Product Name: {item.ProductName} - Quantity: {item.Quantity} - OrderId: {item.OrderId}");
            }
            */

            /*
            var OrdersWithTotalCost = _db.Orders
                .Select(o => new
                {
                    o.OrderId,
                    TotalCost = o.OrderItems.Sum(oi => oi.Quantity * oi.ListPrice)
                })
                .Where(o => o.TotalCost > 1000);
            foreach (var item in OrdersWithTotalCost) 
            {
                Console.WriteLine($"OrderId: {item.OrderId} - TotalCost: {item.TotalCost}");
            }
            */

            /*
            var StaffOrders = _db.Staffs
                .Select(s => new
                {
                    s.FirstName,
                    s.LastName,
                    Orders = s.Orders.Select(o => new
                    {
                        o.OrderId,
                        o.OrderDate,
                        CustomerFirstName = o.Customer.FirstName,
                        CustomerLastName = o.Customer.LastName,
                        StaffFirstName = s.FirstName,
                        StaffLastName = s.LastName
                        StaffOrfersCount = s.Orders.Count()
                    })
                });
            foreach (var staff in StaffOrders)
            {
                Console.WriteLine($"Staff: {staff.FirstName} {staff.LastName}");
                foreach (var order in staff.Orders)
                {
                    Console.WriteLine($"\tOrderId: {order.OrderId} - OrderDate: {order.OrderDate} - Customer: {order.CustomerFirstName} {order.CustomerLastName} - Staff {order.StaffFirstName} {order.StaffLastName} Number Of Peocces {order.StaffOrfersCount}");
                }
            }
            */

            /*
            var ActiveStaff = _db.Staffs
                .Where(s => s.Active == true)
                .Select(s => new
                {
                    s.FirstName,
                    s.LastName,
                    s.Email,
                    s.Phone,
                    s.Active
                });
            foreach (var staff in ActiveStaff) 
            {
                Console.WriteLine(staff.FirstName );
            }
            */

            /*
            var OrderProductsByBrandThenByCategoryName = _db.Products
                .Select(p => new
                {
                    p.ProductName,
                    p.Brand.BrandName,
                    p.Category.CategoryName
                })
                .OrderBy(p => p.BrandName)
                .ThenBy(p => p.CategoryName);
            foreach (var item in OrderProductsByBrandThenByCategoryName) 
            {
                Console.WriteLine($"Product Name: {item.ProductName} - Brand Name: {item.BrandName} - Category Name: {item.CategoryName}");
            }
            */

            /*
            var ProductsAreNotInStock = _db.Products
                .Where(p => !_db.Stocks.Any(s => s.ProductId == p.ProductId && s.Quantity > 0))
                .Select(p => new
                {
                    p.ProductName,
                    p.ListPrice
                });
            foreach (var item in ProductsAreNotInStock) 
            {
                Console.WriteLine($"Product Name: {item.ProductName} - List Price: {item.ListPrice}");
            }
            */
            /*
            var ProductsTotalQuantitySold = _db.Products
                .Select(p => new
                {
                    p.ProductName,
                    TotalQuantitySold = p.OrderItems.Sum(oi => oi.Quantity)
                });

            foreach (var item in ProductsTotalQuantitySold)
            {
                Console.WriteLine($"Product: {item.ProductName} - Total Sold: {item.TotalQuantitySold}");
            }
            */



        }
    }
}
