using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nivaes.App.Rpc.Sample.Client;
using Nivaes.App.Rpc.Sample.Client.LiteDB;
using Nivaes.DataTestGenerator;

namespace Nivaes.App.Rpc.Sample;

public static class CreateMartenDatas
{
    public static Task InitializeCreateDatas(IHost host)
    {
        var database = host.Services.GetRequiredService<ClientMartenLiteDatabaseContext>();

        var users = new List<UserDataModel>();
        for (var i = 1; i <= 10; i++)
        {
            var contact = ContactGenerator.GenerateContact();
            users.Add(new UserDataModel
            {
                IdUser = Guid.NewGuid(),
                Identification = $"ID{i:00000}",
                Name = contact.SortName,
                GivenName = contact.GivenName,
                FamilyName = contact.FamilyName,
                Email = contact.Email,
                PhoneNumber = contact.TelephoneNumber
            });
        }

        var rootCategory = new CategoryDataModel
        {
            IdCategory = Guid.NewGuid(),
            Name = "Electronics"
        };
        var categories = new List<CategoryDataModel>
        {
            rootCategory,
            new()
            {
                IdCategory = Guid.NewGuid(),
                IdParentCategory = rootCategory.IdCategory,
                ParentCategory = rootCategory,
                Name = "Accessories"
            }
        };

        var products = new List<ProductDataModel>();
        var addresses = new List<AddressDataModel>();
        var orders = new List<OrderDataModel>();
        var inventories = new List<InventoryDataModel>();

        for (var i = 0; i < users.Count; i++)
        {
            var category = categories[i % categories.Count];
            var product = new ProductDataModel
            {
                IdProduct = Guid.NewGuid(),
                IdCategory = category.IdCategory,
                Category = category,
                Name = $"Product {i + 1}",
                Description = $"Sample product {i + 1}",
                Price = 12.50m + i * 3m,
                IsAvailable = i % 2 == 0
            };
            var address = new AddressDataModel
            {
                IdAddress = Guid.NewGuid(),
                IdUser = users[i].IdUser,
                User = users[i],
                Street = $"{i + 1} Sample Street",
                City = "Sample City",
                PostalCode = $"100{i:00}",
                Country = "Sample Country"
            };
            var order = new OrderDataModel
            {
                IdOrder = Guid.NewGuid(),
                IdUser = users[i].IdUser,
                IdAddress = address.IdAddress,
                IdProduct = product.IdProduct,
                User = users[i],
                Address = address,
                Product = product,
                OrderNumber = $"ORD{i + 1:00000}",
                Status = "Created",
                Total = product.Price * (i % 3 + 1)
            };
            var inventory = new InventoryDataModel
            {
                IdInventory = Guid.NewGuid(),
                IdProduct = product.IdProduct,
                Product = product,
                Quantity = 10 + i,
                Location = $"Warehouse {(i % 3) + 1}"
            };

            products.Add(product);
            addresses.Add(address);
            orders.Add(order);
            inventories.Add(inventory);
        }

        database.GetCollection<UserDataModel>().InsertBulk(users);
        database.GetCollection<CategoryDataModel>().InsertBulk(categories);
        database.GetCollection<ProductDataModel>().InsertBulk(products);
        database.GetCollection<AddressDataModel>().InsertBulk(addresses);
        database.GetCollection<OrderDataModel>().InsertBulk(orders);
        database.GetCollection<InventoryDataModel>().InsertBulk(inventories);

        return Task.CompletedTask;
    }
}
