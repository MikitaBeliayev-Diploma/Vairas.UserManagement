namespace Vairas.UserManagement.Business.Tests.Services;

[TestFixture, Category("Unit")]
public sealed class UserProfileServiceReadTests : ProfileServiceTestBase
{
    [Test]
    public async Task ReadingOwnProfileReturnsContactsAndAllRoleIds()
    {
        var user = GivenUser();
        var ids = Enum.GetValues<ProfileKind>().ToDictionary(k => k, _ => Guid.NewGuid());
        foreach (var pair in ids)
        {
            GivenRole(pair.Key, user.UserId, pair.Value);
        }

        var result = await Service.GetMyAsync(Actor, default);
        Assert.Multiple(() =>
        {
            Assert.That(result.UserId, Is.EqualTo(user.UserId));
            Assert.That(result.EmailAddress, Is.EqualTo(user.EmailAddress));
            Assert.That(result.StudentId, Is.EqualTo(ids[ProfileKind.Student]));
            Assert.That(result.TeacherId, Is.EqualTo(ids[ProfileKind.Teacher]));
            Assert.That(result.AdministratorId, Is.EqualTo(ids[ProfileKind.Administrator]));
        });
        var expected = new UserDto(
            user.UserId,
            user.IdentityId,
            user.FirstName,
            user.LastName,
            user.EmailAddress,
            user.PhoneNumber,
            user.Status,
            user.Revision,
            user.CreatedAt,
            user.UpdatedAt
        );
        Assert.That(await Service.FindUserAsync(user.UserId, default), Is.EqualTo(expected));
        Assert.That(await Service.FindUserAsync(Guid.NewGuid(), default), Is.Null);
    }

    [Test]
    public async Task RoleProfilesResolveAUserForDeactivationReconciliationEvenWhenInactive()
    {
        var user = GivenUser(status: UserStatus.Inactive);
        var teacher = Guid.NewGuid();
        GivenRole(ProfileKind.Teacher, user.UserId, teacher);

        var result = await Service.FindRoleProfilesAsync(user.UserId, default);

        Assert.Multiple(() =>
        {
            Assert.That(result.UserId, Is.EqualTo(user.UserId));
            Assert.That(result.Status, Is.EqualTo(UserStatus.Inactive));
            Assert.That(result.Revision, Is.EqualTo(user.Revision));
            Assert.That(result.TeacherId, Is.EqualTo(teacher));
            Assert.That(result.StudentId, Is.Null);
            Assert.That(result.AdministratorId, Is.Null);
        });
        Assert.ThrowsAsync<NotFoundException>(() => Service.FindRoleProfilesAsync(Guid.NewGuid(), default));
    }

    [Test]
    public void ReadsHideMissingProfilesAndRejectInactiveUsers()
    {
        Assert.ThrowsAsync<NotFoundException>(() => Service.GetMyAsync(Actor, default));
        var user = GivenUser();
        Assert.ThrowsAsync<NotFoundException>(() => Service.GetMyRoleAsync(ProfileKind.Student, Actor, default));
        Assert.ThrowsAsync<NotFoundException>(() => Service.GetMyRoleAsync((ProfileKind)99, Actor, default));
        Assert.ThrowsAsync<NotFoundException>(() =>
            Service.FindRoleAsync(ProfileKind.Teacher, Guid.NewGuid(), default)
        );
        user.Status = UserStatus.Inactive;
        Assert.ThrowsAsync<ForbiddenException>(() => Service.GetMyAsync(Actor, default));
    }
}
