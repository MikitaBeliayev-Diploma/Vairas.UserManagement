using Microsoft.EntityFrameworkCore;
using Vairas.UserManagement.Business.Interfaces;
using Vairas.UserManagement.Domain.Entities;
using Vairas.UserManagement.Persistence.DataAccess;

namespace Vairas.UserManagement.Persistence.Repositories;

public sealed class ProfileOperationRepository(VairasDbContext db) : IProfileOperationRepository
{
    public Task<ProfileOperation?> FindByIdAsync(Guid operationId, CancellationToken ct) =>
        db.Operations.AsNoTracking().SingleOrDefaultAsync(x => x.OperationId == operationId, ct);

    public void Add(ProfileOperation operation) => db.Operations.Add(operation);
}
