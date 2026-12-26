namespace Vairas.UserManagement.Domain.Tests.Entities;

[TestFixture, Category("Unit")]
public sealed class UserProfileTests
{
    private static readonly DateTimeOffset Created = new(2026, 11, 24, 12, 0, 0, TimeSpan.Zero);

    private static UserProfile NewProfile(UserStatus status = UserStatus.Active)
    {
        return new()
        {
            UserId = Guid.NewGuid(),
            IdentityId = Guid.NewGuid(),
            FirstName = "Ada",
            LastName = "Lovelace",
            EmailAddress = "ada@example.test",
            PhoneNumber = "+123456789",
            Status = status,
            CreatedAt = Created,
            UpdatedAt = Created,
        };
    }

    [Test]
    public void NewProfileIsActiveAtItsFirstRevision()
    {
        var profile = NewProfile();
        Assert.Multiple(() =>
        {
            Assert.That(profile.IsActive, Is.True);
            Assert.That(profile.Status, Is.EqualTo(UserStatus.Active));
            Assert.That(profile.Revision, Is.EqualTo(1));
        });
    }

    [Test]
    public void ChangingPersonalInformationReplacesEveryEditableFieldAndAdvancesRevision()
    {
        var profile = NewProfile();
        var (userId, identityId) = (profile.UserId, profile.IdentityId);
        var changedAt = Created.AddHours(1);

        profile.ChangePersonalInformation("Grace", "Hopper", null, "+987", changedAt);

        Assert.Multiple(() =>
        {
            Assert.That(profile.FirstName, Is.EqualTo("Grace"));
            Assert.That(profile.LastName, Is.EqualTo("Hopper"));
            Assert.That(profile.EmailAddress, Is.Null);
            Assert.That(profile.PhoneNumber, Is.EqualTo("+987"));
            Assert.That(profile.Revision, Is.EqualTo(2));
            Assert.That(profile.UpdatedAt, Is.EqualTo(changedAt));
            Assert.That(profile.CreatedAt, Is.EqualTo(Created));
            Assert.That(profile.UserId, Is.EqualTo(userId));
            Assert.That(profile.IdentityId, Is.EqualTo(identityId));
            Assert.That(profile.IsActive, Is.True);
        });
    }

    [Test]
    public void DeactivatingAnActiveProfileChangesStatusAndAdvancesRevision()
    {
        var profile = NewProfile();
        var deactivatedAt = Created.AddDays(1);

        var changed = profile.Deactivate(deactivatedAt);

        Assert.Multiple(() =>
        {
            Assert.That(changed, Is.True);
            Assert.That(profile.IsActive, Is.False);
            Assert.That(profile.Status, Is.EqualTo(UserStatus.Inactive));
            Assert.That(profile.Revision, Is.EqualTo(2));
            Assert.That(profile.UpdatedAt, Is.EqualTo(deactivatedAt));
        });
    }

    [Test]
    public void DeactivatingAnInactiveProfileChangesNothing()
    {
        var profile = NewProfile(UserStatus.Inactive);

        var changed = profile.Deactivate(Created.AddDays(1));

        Assert.Multiple(() =>
        {
            Assert.That(changed, Is.False);
            Assert.That(profile.Revision, Is.EqualTo(1));
            Assert.That(profile.UpdatedAt, Is.EqualTo(Created));
        });
    }
}
