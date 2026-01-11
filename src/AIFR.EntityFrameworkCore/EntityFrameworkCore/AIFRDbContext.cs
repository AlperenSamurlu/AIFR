using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using AIFR.Food;

namespace AIFR.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class AIFRDbContext :
    AbpDbContext<AIFRDbContext>,
    ITenantManagementDbContext,
    IIdentityDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Instruction> Instructions { get; set; }
    public DbSet<RecipeImage> RecipeImages { get; set; }
    public DbSet<IngredientDetail> IngredientDetails { get; set; }
    public DbSet<UserFavoriteRecipe> UserFavoriteRecipes { get; set; }
    public DbSet<RecipeVector> RecipeVectors { get; set; }
    #region Entities from the modules

    /* Notice: We only implemented IIdentityProDbContext and ISaasDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityProDbContext and ISaasDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public AIFRDbContext(DbContextOptions<AIFRDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureTenantManagement();
        builder.ConfigureBlobStoring();
        builder.HasPostgresExtension("vector");


        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(AIFRConsts.DbTablePrefix + "YourEntities", AIFRConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});

        // Recipes
        builder.Entity<Recipe>(b =>
        {
            b.ToTable("Recipes");
            b.HasKey(r => r.Id);
            b.Property(r => r.Title).HasMaxLength(255);
            b.Property(r => r.Url).HasMaxLength(1000);
            b.Property(r => r.Partition).HasMaxLength(20);
            b.HasIndex(r => r.Partition);
        });

        // Ingredients
        builder.Entity<Ingredient>(b =>
        {
            b.ToTable("Ingredients");
            b.HasKey(i => i.Id);
            b.Property(i => i.Text).HasMaxLength(500);
            b.HasOne(i => i.Recipe).WithMany(r => r.Ingredients).HasForeignKey(i => i.RecipeId);
            b.HasIndex(i => i.RecipeId);
        });

        // Instructions
        builder.Entity<Instruction>(b =>
        {
            b.ToTable("Instructions");
            b.HasKey(i => i.Id);
            b.Property(i => i.Text).IsRequired();
            b.HasOne(i => i.Recipe).WithMany(r => r.Instructions).HasForeignKey(i => i.RecipeId);
            b.HasIndex(i => i.RecipeId);
        });

        // RecipeImages
        builder.Entity<RecipeImage>(b =>
        {
            b.ToTable("RecipeImages");
            b.HasKey(i => i.Id);
            b.Property(i => i.ImageId).HasMaxLength(100);
            b.Property(i => i.ImageUrl).HasMaxLength(1000);
            b.HasOne(i => i.Recipe).WithMany(r => r.RecipeImages).HasForeignKey(i => i.RecipeId);
            b.HasIndex(i => i.RecipeId);
        });

        // IngredientDetails
        builder.Entity<IngredientDetail>(b =>
        {
            b.ToTable("IngredientDetails");
            b.HasKey(i => i.Id);
            b.Property(i => i.Text).HasMaxLength(500);
            b.HasOne(i => i.Recipe).WithMany(r => r.IngredientDetails).HasForeignKey(i => i.RecipeId);
            b.HasIndex(i => i.RecipeId);

        });

        // UserFavoriteRecipes
        builder.Entity<UserFavoriteRecipe>(b =>
        {
            b.ToTable("UserFavoriteRecipes");
            b.HasKey(i => i.Id);
            b.HasOne(i => i.Recipe).WithMany(r => r.UserFavorites).HasForeignKey(i => i.RecipeId);
            b.HasIndex(i => i.UserId);
            b.HasIndex(i => i.RecipeId);
        });

        builder.Entity<RecipeVector>(b =>
        {
            b.ToTable("RecipeVectors");
            b.HasKey(x => x.Id);

            b.Property(x => x.ContentVector)
             .HasColumnType("vector(384)")
             .IsRequired();

            b.Property(x => x.VectorModel)
             .HasMaxLength(100)
             .IsRequired();

            b.Property(x => x.UpdatedAt)
             .IsRequired();

            b.HasOne(x => x.Recipe)
             .WithOne(r => r.RecipeVector)
             .HasForeignKey<RecipeVector>(x => x.Id)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
