using Inventory.API.Data;
using Inventory.API.DTOs.Auth;
using Inventory.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Services;

public enum SignupResult
{
    Success,
    UsernameExists,
    CompanyExists
}

public sealed class AuthService(ApplicationDbContext dbContext, JwtService jwtService)
{
    private readonly PasswordHasher<User> passwordHasher = new();

    public async Task<SignupResult> SignupAsync(SignupRequest request)
    {
        var username = request.Username.Trim();
        var companyName = request.CompanyName.Trim();
        if (await dbContext.Users.AnyAsync(user => user.Username == username)) return SignupResult.UsernameExists;
        if (await dbContext.Companies.AnyAsync(company => company.Name == companyName)) return SignupResult.CompanyExists;
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        var company = new Company { Name = companyName };
        var user = new User { Username = username, Email = request.Email.Trim(), Company = company };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
        return SignupResult.Success;
    }

    public async Task<string?> LoginAsync(LoginRequest request)
    {
        var user = await dbContext.Users.SingleOrDefaultAsync(item => item.Username == request.Username.Trim());
        if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            return null;
        return jwtService.CreateToken(user);
    }
}