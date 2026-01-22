using System.Collections.Generic;

internal class User
{
    public int Id { get; set; }
    public string Name { get; set; }
}


public class Order
{
    public int Id { get; set; }
    public List<OrderItem> Items { get; set; }
}

public class OrderItem
{
    public string ProductName { get; set; }
}
