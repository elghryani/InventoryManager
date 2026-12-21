var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ItemRepository>();
builder.Services.AddHealthChecks();


var app = builder.Build();

var repository = app.Services.GetRequiredService<ItemRepository>();
repository.AddRange(new List<Item>
{
    new Item { Id = 1, Name = "Item1", Price = 10.0m, Quantity = 5 },
    new Item { Id = 2, Name = "Item2", Price = 20.0m, Quantity = 3 },
    new Item { Id = 3, Name = "Item3", Price = 15.0m, Quantity = 7 },
    new Item { Id = 4, Name = "Item4", Price = 25.0m, Quantity = 2 },
    new Item { Id = 5, Name = "Item5", Price = 30.0m, Quantity = 4 }
});


app.MapHealthChecks("/health");


app.MapGet("/items", (ItemRepository repository,HttpContext context) => 
{
    var port = context.Connection.LocalPort;
    return Results.Ok(new { Items = repository.GetAll(), Port = port });
});

app.MapGet("/items/{id}", (int id, ItemRepository repository,HttpContext context) =>
{
    var port = context.Connection.LocalPort;
    var item = repository.GetById(id);
    if (item == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(new { Item = item, Port = port });
});

app.MapPost("/items", (Item item, ItemRepository repository,HttpContext context) =>
{
    var port = context.Connection.LocalPort;
    repository.Add(item);
    return Results.Created($"/items/{item.Id}", new { Item = item, Port = port });
});




app.Run();

public class Item
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public class ItemRepository
{
    private  readonly List<Item> _items = new List<Item>();

    public  IEnumerable<Item> GetAll() => _items;

    public  void Add(Item item) => _items.Add(item); 
    public  void AddRange(IEnumerable<Item> items) => _items.AddRange(items);
    public  Item? GetById(int id) => _items.FirstOrDefault(item => item.Id == id);
}


    


