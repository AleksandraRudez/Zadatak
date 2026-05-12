using HRPlatform.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HRPlatform.API.Data;

public class HRDbContext : DbContext
{
    public HRDbContext(DbContextOptions<HRDbContext> options) : base(options) { }

    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<CandidateSkill> CandidateSkills => Set<CandidateSkill>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CandidateSkill>()
            .HasKey(cs => new { cs.CandidateId, cs.SkillId });

        modelBuilder.Entity<CandidateSkill>()
            .HasOne(cs => cs.Candidate)
            .WithMany(c => c.CandidateSkills)
            .HasForeignKey(cs => cs.CandidateId);

        modelBuilder.Entity<CandidateSkill>()
            .HasOne(cs => cs.Skill)
            .WithMany(s => s.CandidateSkills)
            .HasForeignKey(cs => cs.SkillId);

        modelBuilder.Entity<Candidate>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<Skill>()
            .HasIndex(s => s.Name)
            .IsUnique();

        modelBuilder.Entity<Skill>().HasData(
            new Skill { Id = 1, Name = "C# Programming" },
            new Skill { Id = 2, Name = "Java Programming" },
            new Skill { Id = 3, Name = "Database Design" },
            new Skill { Id = 4, Name = "English" },
            new Skill { Id = 5, Name = "Russian" },
            new Skill { Id = 6, Name = "German" },
            new Skill { Id = 7, Name = "Python Programming" },
            new Skill { Id = 8, Name = "React" }
        );

        // Seed Candidates
        modelBuilder.Entity<Candidate>().HasData(
            new Candidate
            {
                Id = 1,
                FullName = "Ana Petrović",
                DateOfBirth = new DateTime(1992, 3, 15),
                ContactNumber = "+381601234567",
                Email = "ana.petrovic@email.com"
            },
            new Candidate
            {
                Id = 2,
                FullName = "Marko Nikolić",
                DateOfBirth = new DateTime(1988, 7, 22),
                ContactNumber = "+381609876543",
                Email = "marko.nikolic@email.com"
            },
            new Candidate
            {
                Id = 3,
                FullName = "Stefan Jovanović",
                DateOfBirth = new DateTime(1995, 11, 5),
                ContactNumber = "+381611112222",
                Email = "stefan.jovanovic@email.com"
            }
        );

        modelBuilder.Entity<CandidateSkill>().HasData(
            new CandidateSkill { CandidateId = 1, SkillId = 1 },
            new CandidateSkill { CandidateId = 1, SkillId = 3 },
            new CandidateSkill { CandidateId = 1, SkillId = 4 },
            new CandidateSkill { CandidateId = 2, SkillId = 2 },
            new CandidateSkill { CandidateId = 2, SkillId = 7 },
            new CandidateSkill { CandidateId = 2, SkillId = 4 },
            new CandidateSkill { CandidateId = 2, SkillId = 5 },
            new CandidateSkill { CandidateId = 3, SkillId = 1 },
            new CandidateSkill { CandidateId = 3, SkillId = 8 },
            new CandidateSkill { CandidateId = 3, SkillId = 4 },
            new CandidateSkill { CandidateId = 3, SkillId = 6 }
        );
    }
}