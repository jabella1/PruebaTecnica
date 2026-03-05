using System.Net.Http.Json;

var baseUrl = "http://localhost:5078";

using var http = new HttpClient
{
    BaseAddress = new Uri(baseUrl)
};

// prueba - GET /api/products
Console.WriteLine("GET /api/products");

var products = await http.GetFromJsonAsync<object>("/api/products?page=1&pageSize=10");

Console.WriteLine(products);

//  prueba - POST /api/orders
Console.WriteLine("POST /api/orders");

var orderRequest = new
{
    customerName = "Acme S.A.",
    items = new[]
    {
        new { productId = 1, quantity = 2 },
        new { productId = 2, quantity = 1 }
    }
};

var createResponse = await http.PostAsJsonAsync("/api/orders", orderRequest);

createResponse.EnsureSuccessStatusCode();

var createdOrder = await createResponse.Content.ReadFromJsonAsync<CreateOrderResponse>();

Console.WriteLine($"Order created with id: {createdOrder!.Id}");

// 3) prueba - GET /api/orders/{id}
Console.WriteLine("GET /api/orders/{id}");

var order = await http.GetFromJsonAsync<object>($"/api/orders/{createdOrder.Id}");

Console.WriteLine(order);

public class CreateOrderResponse
{
    public int Id { get; set; }
}