//namespace Salon.Infrastructure.Persistence.Common
//{
//    using Microsoft.EntityFrameworkCore;
//    using SharedKernel.Domain.Abstractions;

//    internal abstract class DataRepository<TDbContext, TEntity>
//        where TDbContext : DbContext
//        where TEntity : class, IAggregateRoot
//    {
//        protected DataRepository(TDbContext db) 
//            => Data = db;

//        protected TDbContext Data { get; }

//        protected IQueryable<TEntity> All() 
//            => Data.Set<TEntity>();

//        public async Task Save(
//            TEntity entity, 
//            CancellationToken cancellationToken = default)
//        {
//            var entry = Data.Entry(entity);
//            var key = entry.Metadata.FindPrimaryKey()!.Properties[0];
//            var keyValue = entry.Property(key.Name).CurrentValue;

//            var isNew = keyValue is null || 
//                keyValue.Equals(Activator.CreateInstance(key.ClrType));

//            if (isNew)
//                Data.Set<TEntity>().Add(entity);
//            else
//                Data.Update(entity);

//            await Data.SaveChangesAsync(cancellationToken);
//        }
//    }
//}

namespace Salon.Infrastructure.Persistence.Common
{
    using Microsoft.EntityFrameworkCore;
    using SharedKernel.Domain.Abstractions;

    internal abstract class DataRepository<TDbContext, TEntity>
        where TDbContext : DbContext
        where TEntity : class, IAggregateRoot
    {
        protected DataRepository(TDbContext db)
            => Data = db;

        protected TDbContext Data { get; }

        protected IQueryable<TEntity> All()
            => Data.Set<TEntity>();

        public async Task Save(
            TEntity entity,
            CancellationToken cancellationToken = default)
        {
            var entry = Data.Entry(entity);

            if (entry.State == EntityState.Detached)
            {
                var key = entry.Metadata.FindPrimaryKey()!.Properties[0];
                var keyValue = entry.Property(key.Name).CurrentValue;

                var isNew = keyValue is null ||
                    keyValue.Equals(Activator.CreateInstance(key.ClrType));

                if (isNew)
                    Data.Set<TEntity>().Add(entity);
                else
                    Data.Set<TEntity>().Attach(entity);
            }

            await Data.SaveChangesAsync(cancellationToken);
        }
    }
}
