using System.Net.Http.Json;
using Example;

using var http = new HttpClient
{
    BaseAddress = new Uri(args.Length > 0 ? args[0] : "http://localhost:5244")
};
var products = await http.GetFromJsonAsync<Product[]>("/api/products");
foreach (var p in products ?? [])
    Console.WriteLine($"{p.Id}: {p.Name} ({p.Price:C})");
