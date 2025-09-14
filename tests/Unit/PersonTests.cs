using App.Domain;

namespace UnitTests;

public class PersonTests
{
    [Fact]
    public void PersonConstructor_WithCorrectProperties()
    {
        // Arrange
        var name = "Rita";
        var dob = new DateTime(1998, 4, 3);
        var email = "rita@example.com";

        // Act
        var person = new Person
        {
            Name = name,
            DateOfBirth = dob,
            Email = email
        };

        // Assert
        Assert.Equal(name, person.Name);
        Assert.Equal(dob, person.DateOfBirth);
        Assert.Equal(email, person.Email);
    }

    [Theory]
    [InlineData("2000-01-01", 25)]
    [InlineData("2000-12-31", 24)]
    public void Age_ShouldBeCorrect(string birthDate, int expectedAge)
    {
        // Arrange
        var dob = DateTime.Parse(birthDate);
        var person = new Person { DateOfBirth = dob };

        // Assert
        Assert.Equal(expectedAge, person.Age);
    }
}
