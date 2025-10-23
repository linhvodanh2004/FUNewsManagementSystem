using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DataAccess.Interceptor
{
    public class AuditingInterceptor : SaveChangesInterceptor
    {
        // This method is called for context.SaveChanges()
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            SetAuditProperties(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        // ✅ ADD THIS ASYNC METHOD
        // This method is called for context.SaveChangesAsync()
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            SetAuditProperties(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        // Helper method to avoid duplicating code
        private void SetAuditProperties(DbContext? context)
        {
            if (context == null) return;

            var entries = context.ChangeTracker.Entries<IAuditable>();

            foreach (var entry in entries)
            {
                // Use UtcNow for better consistency across time zones
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                    entry.Entity.ModifiedDate = DateTime.UtcNow;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModifiedDate = DateTime.UtcNow;
                }
            }
        }
    }
}