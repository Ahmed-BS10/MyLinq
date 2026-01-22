using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;


List<string> books = new List<string> { "book1", "book1", "book2", "book3" };
List<string> nullBooks = new List<string>();
List<int> numbers = new List<int> {2, 14,20, 3, 4, 5, 6, 7, 8,10, 1,20,30,15,15,15,15 };



//var users = new[]
//{
//    new User { Id = 1, Name = "Ali" },
//    new User { Id = 2, Name = "Ahmed" }
//};

//var names = users.Select(u => new
//{
//    u.Name,
//    u.Id
//});

//foreach (var name in names)
//    Console.WriteLine(name);


var orders = new List<Order>
{
    new Order
    {
        Id = 1,
        Items = new List<OrderItem>
        {
            new OrderItem { ProductName = "Laptop" },
            new OrderItem { ProductName = "Mouse" }
        }
    },
    new Order
    {
        Id = 2,
        Items = new List<OrderItem>
        {
            new OrderItem { ProductName = "Keyboard" }
        }
    }
};



