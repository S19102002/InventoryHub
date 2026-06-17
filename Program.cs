Issue 2: CORS Error
Solution
builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());


------
  Issue 3: Malformed JSON
Error Handling
try
{
    var response =
        await Http.GetAsync(
        "https://localhost:5001/api/productlist");

    response.EnsureSuccessStatusCode();

    var json =
        await response.Content.ReadAsStringAsync();

    products =
        JsonSerializer.Deserialize<Product[]>(
            json);
}
catch(Exception ex)
{
    Console.WriteLine(
        $"Error: {ex.Message}");
}
