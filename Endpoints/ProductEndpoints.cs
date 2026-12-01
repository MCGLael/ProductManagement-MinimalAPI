using MinimalASPWEB.Services;
using MinimalASPWEB.Models;
using MinimalASPWEB.ValidationProduct;



namespace MinimalASPWEB.Endpoints
{

    public static class ProductEndpoints
    {
        public static void MapProductEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/Products");

            group.MapGet("/", async (IProductService product) => await product.GetAllAsync());


            group.MapGet("/{id}", async (int id, IProductService product) =>
            {
                var item = await product.GetItemAsync(id);
                if (item == null)
                {
                    return Results.NotFound("Not Found");
                }
                return Results.Ok(item);
            });

            group.MapPost("/", async (ProductDto productdto, IProductService productservice, ValidateProduct Validator) =>
            {
                if (!Validator.IsValid(productdto))
                {
                    return Results.BadRequest();
                }
                var product = new Product
                {
                    Name = productdto.Name,
                    Price = productdto.Price,
                    Stock = productdto.Stock
                };

                var item = await productservice.AddItemAsync(product);
                if (item == null)
                {
                    return Results.Conflict(new { message = "Product's Name already exist" });
                }


                return Results.Created($"/Product/{item.Id}", item);
            });

            group.MapPut("/{id}", async (int id, ProductDto updatedProduct, IProductService products, ValidateProduct Validator) =>
            {
                if (!Validator.IsValid(updatedProduct))
                {
                    return Results.BadRequest();
                }
                var product = new Product
                {
                    Id = id,
                    Name = updatedProduct.Name,
                    Price = updatedProduct.Price,
                    Stock = updatedProduct.Stock
                };
                var validation = await products.UpdateItemAsync(id, product);
                if (validation == null)
                {
                    return Results.NotFound("Product Not Found");
                }
                return Results.NoContent();
            });

            group.MapDelete("/{id}", async (int id, IProductService products) =>
            {

                bool item = await products.DeleteItemAsync(id);

                if (!item)
                {
                    return Results.NotFound("Product Not Found");
                }

                return Results.NoContent();
            });
        }
    }
}
