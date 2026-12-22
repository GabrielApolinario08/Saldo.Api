using Microsoft.EntityFrameworkCore;

namespace Saldo.Api.Data;

public sealed class SaldoDbContext(DbContextOptions<SaldoDbContext> options) : DbContext(options);
