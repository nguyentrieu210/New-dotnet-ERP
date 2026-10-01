using Microsoft.EntityFrameworkCore;

namespace NewDotnetErp.Infrastructure.Persistence;

public sealed class ErpDbContext(DbContextOptions<ErpDbContext> options) : DbContext(options)
{
}
