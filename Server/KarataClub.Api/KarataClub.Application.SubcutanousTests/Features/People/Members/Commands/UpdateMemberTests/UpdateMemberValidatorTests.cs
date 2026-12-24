using KarataClub.Application.Features.People.Members.Commands.UpdateMembers;
using KarataClub.Tests.Common.People;
using KarataClub.Tests.Common.People.Members;

namespace KarataClub.Application.SubcutanousTests.Features.People.Members.Commands.UpdateMemberTests
{
    public class UpdateMemberValidatorTests
    {
        private UpdateMemberValidator validator;
        public UpdateMemberValidatorTests()
        {
             validator=new UpdateMemberValidator();
        }
        [Fact]
        public void UpdateMemberValidator_ShouldPass_ForValidData()
        {
            string address = "Abdelrahman";
            string phone = "01114308227";
            string email = "Abdelrahman2@gmail.com";
            string name = "Abdelrahman";
            var person = PersonFactory.Create(name, email, phone, address).Value;
            var member = MemberFactory.Create(person.Id).Value;
            var command =new UpdateMemberCommand(member.Id,name,phone,email,address);

            var result = validator.Validate(command);
            Assert.True(result.IsValid);

        }
        [Fact]
        public void UpdateMemberValidator_ShouldFail_ForInValidAddress()
        {
            string address = "Abdelrahman";
            string phone = "01114308227";
            string email = "Abdelrahman2@gmail.com";
            string name = "Abdelrahman";
            var person = PersonFactory.Create(name, email, phone, address).Value;
            var member = MemberFactory.Create(person.Id).Value;
            address = "";
            var command =new UpdateMemberCommand(member.Id,name,phone,email,address);

            var result = validator.Validate(command);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "Address");
        }
        [Fact]
        public void UpdateMemberValidator_ShouldFail_ForInValidPhone()
        {
            string address = "Abdelrahman";
            string phone = "01114308227";
            string email = "Abdelrahman2@gmail.com";
            string name = "Abdelrahman";
            var person = PersonFactory.Create(name, email, phone, address).Value;
            var member = MemberFactory.Create(person.Id).Value;
            phone = "";
            var command =new UpdateMemberCommand(member.Id,name,phone,email,address);

            var result = validator.Validate(command);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "Phone");

        }
        [Fact]
        public void UpdateMemberValidator_ShouldFail_ForInValidName()
        {
            string address = "Abdelrahman";
            string phone = "01114308227";
            string email = "Abdelrahman2@gmail.com";
            string name = "Abdelrahman";
            var person = PersonFactory.Create(name, email, phone, address).Value;
            var member = MemberFactory.Create(person.Id).Value;
            name = "";
            var command =new UpdateMemberCommand(member.Id,name,phone,email,address);

            var result = validator.Validate(command);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "Name");

        }
    }
}
