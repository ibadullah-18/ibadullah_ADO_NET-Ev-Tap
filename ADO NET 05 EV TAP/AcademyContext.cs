
using Microsoft.EntityFrameworkCore;

class AcademyContext : DbContext
    {
        public DbSet<Group> Groups { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }

        public AcademyContext()
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Acedemy;Integrated Security=True;Trust Server Certificate=True;");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasKey(g => g.GroupId);

                entity.Property(g => g.Name)
                      .IsRequired()
                      .HasMaxLength(10);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_GroupRating", "GroupRating >= 0 AND GroupRating <= 5");
                    t.HasCheckConstraint("CK_CourseYear", "CourseYear >= 1 AND CourseYear <= 5");
                });
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.DepartmentId);

                entity.Property(d => d.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(d => d.Financing)
                      .IsRequired()
                      .HasColumnType("money")
                      .HasDefaultValue(0);
            });

            modelBuilder.Entity<Faculty>(entity =>
            {
                entity.HasKey(f => f.FacultyId);

                entity.Property(f => f.Name)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.HasKey(t => t.TeacherId);

                entity.Property(t => t.TeacherId)
                      .HasColumnName("Id")
                      .ValueGeneratedOnAdd();

                entity.Property(t => t.FirstName)
                      .IsRequired();

                entity.Property(t => t.LastName)
                      .IsRequired();

                entity.Property(t => t.EmploymentDate)
                      .IsRequired();

                entity.Property(t => t.Premium)
                      .IsRequired()
                      .HasColumnType("money")
                      .HasDefaultValue(0);

                entity.Property(t => t.Salary)
                      .IsRequired()
                      .HasColumnType("money");

                entity.HasOne(t => t.Department)
                      .WithMany(d => d.Teachers)
                      .HasForeignKey(t => t.DepartmentId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);

                entity.Property(s => s.FirstName)
                      .IsRequired();

                entity.Property(s => s.LastName)
                      .IsRequired();

                entity.Property(s => s.GroupId)
                      .HasColumnName("Id_group");
            });
        }
    }


