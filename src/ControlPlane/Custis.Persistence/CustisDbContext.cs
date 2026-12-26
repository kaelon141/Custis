using Microsoft.EntityFrameworkCore;

namespace Custis.Persistence;

public sealed class CustisDbContext(DbContextOptions<CustisDbContext> options) : DbContext(options);
