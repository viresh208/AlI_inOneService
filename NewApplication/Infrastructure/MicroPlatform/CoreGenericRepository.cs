using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Linq.Expressions;
namespace StudyConfigurationWizard.Infrastructure.MicroPlatform
{
    public abstract class CoreGenericRepository<TDbContext> where TDbContext : DbContext
    {
        public TDbContext _dbContext { get; set; }

        public CoreGenericRepository(TDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext), "DbContext cannot be null.");
        }
        public virtual async Task<TEntity> FindAsync<TEntity>(Guid key) where TEntity : class
        {
            return await _dbContext.FindAsync<TEntity>(new object[1] { key });
        }

        public virtual IQueryable<TEntity> GetQuery<TEntity>() where TEntity : class
        {
            return ApplyTenancy(_dbContext.Set<TEntity>().AsNoTracking());
        }

        public virtual IQueryable<TEntity> GetQuery<TEntity>(Expression<Func<TEntity, bool>> whereExpression) where TEntity : class
        {
            return ApplyTenancy(_dbContext.Set<TEntity>().AsNoTracking());
        }

        public virtual IQueryable<TEntity> GetEditQuery<TEntity>() where TEntity : class, IEntityBase
        {
            return ApplyTenancy(_dbContext.Set<TEntity>());
        }

        public virtual IQueryable<TEntity> GetEditQuery<TEntity>(Expression<Func<TEntity, bool>> whereExpression) where TEntity : class
        {
            return ApplyTenancy(_dbContext.Set<TEntity>()).Where(whereExpression);
        }


        public virtual EntityEntry<TEntity> Add<TEntity>(TEntity entity) where TEntity : class
        {
            return _dbContext.Add(entity);
        }

        public virtual async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            ApplyAuditData(_dbContext.ChangeTracker.Entries<IAuditableIrtBase>());
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }


        protected virtual void ApplyAuditData<TEntity>(IEnumerable<EntityEntry<TEntity>> list) where TEntity : class
        {
            foreach (EntityEntry<TEntity> item in list)
            {
                IAuditableIrtBase auditableIrtBase = item.Entity as IAuditableIrtBase;
                if (auditableIrtBase != null && (item.State == EntityState.Added || item.State == EntityState.Modified))
                {
                    auditableIrtBase.UpdateUser = "**NOTIMPL**";
                    auditableIrtBase.UpdateDate = DateTime.Now;
                }
            }
        }

        public virtual void RemoveRange(IEnumerable<object> entities)
        {
            _dbContext.RemoveRange(entities);
        }

        protected virtual IQueryable<TEntity> ApplyTenancy<TEntity>(IQueryable<TEntity> query) where TEntity : class
        {
            return query;
        }
    }
}
