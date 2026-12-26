using Nivaes.App.Rpc.Sample;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Sample.Test.Serializer
{
    public class DataModelRelationsTest
    {
        [Fact]
        public void SerializerDataModelRelations()
        {
            var user = new UserDataModel { IdUser = Guid.NewGuid() };
            var parentCategory = new CategoryDataModel { IdCategory = Guid.NewGuid() };
            var category = new CategoryDataModel
            {
                IdCategory = Guid.NewGuid(),
                IdParentCategory = parentCategory.IdCategory,
                ParentCategory = parentCategory
            };
            var product = new ProductDataModel
            {
                IdProduct = Guid.NewGuid(),
                IdCategory = category.IdCategory,
                Category = category
            };
            var address = new AddressDataModel
            {
                IdAddress = Guid.NewGuid(),
                IdUser = user.IdUser,
                User = user
            };
            var order = new OrderDataModel
            {
                IdOrder = Guid.NewGuid(),
                IdUser = user.IdUser,
                IdAddress = address.IdAddress,
                IdProduct = product.IdProduct,
                User = user,
                Address = address,
                Product = product
            };
            var inventory = new InventoryDataModel
            {
                IdInventory = Guid.NewGuid(),
                IdProduct = product.IdProduct,
                Product = product
            };

            var orderCopy = SerializerModel.Deserialize<OrderDataModel>(SerializerModel.Serialize(order));
            var inventoryCopy = SerializerModel.Deserialize<InventoryDataModel>(SerializerModel.Serialize(inventory));

            orderCopy.ShouldNotBeNull();
            orderCopy.User!.IdUser.ShouldBe(user.IdUser);
            orderCopy.Address!.User!.IdUser.ShouldBe(user.IdUser);
            orderCopy.Product!.Category!.IdCategory.ShouldBe(category.IdCategory);
            orderCopy.Product.Category!.ParentCategory!.IdCategory.ShouldBe(parentCategory.IdCategory);
            inventoryCopy.ShouldNotBeNull();
            inventoryCopy.Product!.IdProduct.ShouldBe(product.IdProduct);
            inventoryCopy.Product.Category!.IdCategory.ShouldBe(category.IdCategory);
        }
    }
}