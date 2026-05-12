using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HRPlatform.API.Data;
using HRPlatform.API.DTOs;
using HRPlatform.API.Services;
using Microsoft.EntityFrameworkCore;

using Xunit;

namespace HRPlatform.Tests;

public class CandidateServiceTests
{
    private HRDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<HRDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) 
            .Options;

        var context = new HRDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task CreateAsync_ShouldSuccessfullyCreateCandidate_WhenDataIsValid()
    {
        
        var db = GetDbContext();
        var service = new CandidateService(db);
        var dto = new CreateCandidateDto(
            "Aleksandra Mirić",
            new DateTime(1995, 5, 20),
            "+381641234567",
            "aleksandra@email.com"
        );

        
        var result = await service.CreateAsync(dto);

        Assert.NotNull(result);
        Assert.Equal("aleksandra@email.com", result.Email);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenEmailIsDuplicate()
    {
        
        var db = GetDbContext();
        var service = new CandidateService(db);
        var dto1 = new CreateCandidateDto("Ana", new DateTime(1990, 1, 1), "123", "duplicate@email.com");
        var dto2 = new CreateCandidateDto("Marko", new DateTime(1988, 2, 2), "456", "duplicate@email.com");

        await service.CreateAsync(dto1);

        
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(dto2));
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnCandidates_WhenNameMatches()
    {
        
        var db = GetDbContext();
        var service = new CandidateService(db);
        await service.CreateAsync(new CreateCandidateDto("Nikola Tesla", new DateTime(1856, 7, 10), "000", "tesla@email.com"));
        await service.CreateAsync(new CreateCandidateDto("Mihajlo Pupin", new DateTime(1854, 10, 4), "111", "pupin@email.com"));

       
        var results = await service.SearchAsync("Tesla", null);

        Assert.Single(results);
        Assert.Contains("Tesla", results[0].FullName);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenCandidateDoesNotExist()
    {
        var db = GetDbContext();
        var service = new CandidateService(db);

        var result = await service.DeleteAsync(999); 

        Assert.False(result);
    }
}