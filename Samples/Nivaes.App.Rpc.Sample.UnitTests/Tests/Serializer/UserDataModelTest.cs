using Nivaes.App.Rpc.Sample;
using Nivaes.DataTestGenerator;
using Nivaes.Serializer;

namespace Nivaes.App.Rpc.Sample.Test.Serializer
{
    public class UserDataModelTest
    {
        [Fact]
        public void SerializerDataModel()
        {
            var contact = ContactGenerator.GenerateContact();

            var user = new UserDataModel
            {
                IdUser = Guid.NewGuid(),
                Identification = $"ID00000",
                Name = contact.SortName,
                GivenName = contact.GivenName,
                FamilyName = contact.FamilyName,
                Email = contact.Email,
                PhoneNumber = contact.TelephoneNumber,
                DateTimeStamp = DateTime.UtcNow
            };

            var bin = SerializerModel.Serialize(user);
            var userCopy = SerializerModel.Deserialize<UserDataModel>(bin);

            userCopy.ShouldNotBeNull();
            userCopy.Id.ShouldBe(user.Id);
            userCopy.IdUser.ShouldBe(user.IdUser);

            userCopy.IdUser.ShouldBe(user.IdUser);
            userCopy.Identification.ShouldBe(user.Identification);
            userCopy.Name.ShouldBe(user.Name);
            userCopy.GivenName.ShouldBe(user.GivenName);
            userCopy.FamilyName.ShouldBe(user.FamilyName);
            userCopy.Email.ShouldBe(user.Email);
            userCopy.IdUser.ShouldBe(user.IdUser);
            userCopy.PhoneNumber.ShouldBe(user.PhoneNumber);
            userCopy.DateTimeStamp.ShouldBe(user.DateTimeStamp);
            userCopy.DateTimeStampTicks.ShouldBe(user.DateTimeStampTicks);
        }

        [Fact]
        public void SerializerDataModelOverwrite()
        {
            var contact = ContactGenerator.GenerateContact();

            var user = new UserDataModel
            {
                IdUser = Guid.NewGuid(),
                Identification = $"ID00000",
                Name = contact.SortName,
                GivenName = contact.GivenName,
                FamilyName = contact.FamilyName,
                Email = contact.Email,
                PhoneNumber = contact.TelephoneNumber,
                DateTimeStamp = DateTime.UtcNow
            };

            var userCopy = SerializerModel.Clone(user);

            userCopy.ShouldNotBeNull();
            userCopy.Id.ShouldBe(user.Id);
            userCopy.IdUser.ShouldBe(user.IdUser);

            userCopy.IdUser.ShouldBe(user.IdUser);
            userCopy.Identification.ShouldBe(user.Identification);
            userCopy.Name.ShouldBe(user.Name);
            userCopy.GivenName.ShouldBe(user.GivenName);
            userCopy.FamilyName.ShouldBe(user.FamilyName);
            userCopy.Email.ShouldBe(user.Email);
            userCopy.IdUser.ShouldBe(user.IdUser);
            userCopy.PhoneNumber.ShouldBe(user.PhoneNumber);
            userCopy.DateTimeStamp.ShouldBe(user.DateTimeStamp);
            userCopy.DateTimeStampTicks.ShouldBe(user.DateTimeStampTicks);
        }
    }
}
