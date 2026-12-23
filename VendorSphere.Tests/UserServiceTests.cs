using Microsoft.AspNetCore.Identity;
using Moq;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Security;
using VendorSphere.Api.Services;

namespace VendorSphere.Tests;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly PasswordHasher<User> _hasher = new();
    private readonly UserService _sut;

    public UserServiceTests()
    {
        var current = new Mock<ICurrentUser>();
        current.SetupGet(c => c.OrganizationId).Returns(1);
        current.SetupGet(c => c.UserId).Returns(10);
        _sut = new UserService(_users.Object, new PasswordService(_hasher), current.Object);
    }

    private static CreateUserRequest Request(string password = "Pass1234", string role = "Officer") =>
        new() { Username = " new.officer ", Password = password, Role = role };

    [Fact]
    public async Task Create_JoinsAdminsOrganization_AndHashesPassword()
    {
        User? added = null;
        _users.Setup(r => r.Add(It.IsAny<User>())).Callback<User>(u => added = u);

        var dto = await _sut.CreateAsync(Request(), CancellationToken.None);

        Assert.Equal("new.officer", dto.Username);
        Assert.Equal(1, added!.OrganizationId);
        Assert.NotEqual("Pass1234", added.PasswordHash);
        Assert.Equal(PasswordVerificationResult.Success, _hasher.VerifyHashedPassword(added, added.PasswordHash, "Pass1234"));
    }

    [Fact]
    public async Task Create_TakenUsername_ThrowsConflict()
    {
        _users.Setup(r => r.UsernameExistsAsync("new.officer", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.CreateAsync(Request(), CancellationToken.None));
    }

    [Theory]
    [InlineData("short1")]
    [InlineData("onlyletters")]
    [InlineData("12345678")]
    public async Task Create_WeakPassword_Throws(string password) =>
        await Assert.ThrowsAsync<BusinessRuleException>(() => _sut.CreateAsync(Request(password), CancellationToken.None));

    [Fact]
    public async Task Create_SuperAdminRole_IsNotAllowed() =>
        await Assert.ThrowsAsync<BusinessRuleException>(() => _sut.CreateAsync(Request(role: "SuperAdmin"), CancellationToken.None));

    [Fact]
    public async Task Deactivate_OwnAccount_Throws()
    {
        _users.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(new User { Id = 10, IsActive = true });

        await Assert.ThrowsAsync<BusinessRuleException>(() => _sut.SetActiveAsync(10, false, CancellationToken.None));
    }

    [Fact]
    public async Task Deactivate_AnotherUser_Saves()
    {
        var other = new User { Id = 11, IsActive = true };
        _users.Setup(r => r.GetByIdAsync(11, It.IsAny<CancellationToken>())).ReturnsAsync(other);

        await _sut.SetActiveAsync(11, false, CancellationToken.None);

        Assert.False(other.IsActive);
        _users.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}