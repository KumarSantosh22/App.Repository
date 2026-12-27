# App.Repository

A lightweight generic repository library built on top of Entity Framework Core for .NET 10.

## Installation

```bash
dotnet add package App.Repository
```

## Quick Start

### Register the repository
```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
```

### Inject and use it
```csharp
public class UserService(IRepository<User> userRepository)
{
    public async Task<User?> GetUserAsync(int id)
    {
        return await userRepository.GetByIdAsync(id);
    }
}
```