using Microsoft.EntityFrameworkCore;
using vanlife_backend.Api.Models;

namespace vanlife_backend.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
	private static readonly DateTimeOffset SeedTimestamp = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

	private static void ConfigureAuditFields<TEntity>(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TEntity> entity)
		where TEntity : AuditableEntity
	{
		entity.Property(e => e.CreatedAt)
			.HasColumnName("created_at")
			.HasDefaultValueSql("CURRENT_TIMESTAMP")
			.IsRequired();

		entity.Property(e => e.UpdatedAt)
			.HasColumnName("updated_at")
			.HasDefaultValueSql("CURRENT_TIMESTAMP")
			.IsRequired();
	}

	public DbSet<User> Users => Set<User>();
	public DbSet<Van> Vans => Set<Van>();
	public DbSet<VanImage> VanImages => Set<VanImage>();
	public DbSet<Transaction> Transactions => Set<Transaction>();
	public DbSet<Review> Reviews => Set<Review>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<User>(entity =>
		{
			entity.ToTable("users", table =>
			{
				table.HasCheckConstraint("ck_users_user_type", "user_type IN ('Admin', 'Buyer', 'Seller')");
			});
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Id).UseIdentityByDefaultColumn();
			ConfigureAuditFields(entity);

			entity.Property(e => e.Uuid).HasColumnName("uuid").IsRequired();
			entity.Property(e => e.FirstName).HasColumnName("first_name");
			entity.Property(e => e.LastName).HasColumnName("last_name");
			entity.Property(e => e.Password).HasColumnName("password");
			entity.Property(e => e.Email).HasColumnName("email").IsRequired();
			entity.Property(e => e.UserType)
				.HasColumnName("user_type")
				.HasConversion<string>()
				.IsRequired();

			entity.HasAlternateKey(e => e.Uuid);
			entity.HasAlternateKey(e => e.Email);
			entity.HasIndex(e => new { e.Uuid, e.Email, e.UserType })
				.HasDatabaseName("users_index_0");

			entity.HasData(new User
			{
				Id = 1,
				Uuid = "9d5f6f2d-a4e7-4a45-b576-df8184fe2d10",
				FirstName = "Seed",
				LastName = "Seller",
				Password = "seed_dev_only",
				Email = "seed.seller@vanlife.dev",
				UserType = UserType.Seller,
				CreatedAt = SeedTimestamp,
				UpdatedAt = SeedTimestamp
			});
		});

		modelBuilder.Entity<Van>(entity =>
		{
			entity.ToTable("vans");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Id).UseIdentityByDefaultColumn();
			ConfigureAuditFields(entity);

			entity.Property(e => e.Uuid).HasColumnName("uuid").IsRequired();
			entity.Property(e => e.Name).HasColumnName("name").IsRequired();
			entity.Property(e => e.Category).HasColumnName("category").IsRequired().HasDefaultValue("general");
			entity.Property(e => e.PricePerDay).HasColumnName("price_per_day").HasPrecision(18, 2).IsRequired();
			entity.Property(e => e.SellerUuid).HasColumnName("seller_uuid").IsRequired();
			entity.Property(e => e.IsVisible).HasColumnName("is_visible").IsRequired();

			entity.HasAlternateKey(e => e.Uuid);
			entity.HasIndex(e => new { e.Uuid, e.SellerUuid, e.IsVisible })
				.HasDatabaseName("Vans_index_0");

			entity.HasOne(e => e.Seller)
				.WithMany(e => e.VansForSale)
				.HasForeignKey(e => e.SellerUuid)
				.HasPrincipalKey(e => e.Uuid)
				.OnDelete(DeleteBehavior.NoAction)
				.HasConstraintName("fk_users_uuid_Vans");
		});

		modelBuilder.Entity<VanImage>(entity =>
		{
			entity.ToTable("van_images");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Id).UseIdentityByDefaultColumn();
			ConfigureAuditFields(entity);

			entity.Property(e => e.Uuid).HasColumnName("uuid").IsRequired();
			entity.Property(e => e.ImageUrl).HasColumnName("image_url").IsRequired();
			entity.Property(e => e.IsDefault).HasColumnName("is_default").IsRequired();
			entity.Property(e => e.VanUuid).HasColumnName("van_uuid").IsRequired();

			entity.HasIndex(e => new { e.Uuid, e.VanUuid })
				.HasDatabaseName("Van_images_index_0");

			entity.HasOne(e => e.Van)
				.WithMany(e => e.Images)
				.HasForeignKey(e => e.VanUuid)
				.HasPrincipalKey(e => e.Uuid)
				.OnDelete(DeleteBehavior.NoAction)
				.HasConstraintName("fk_Van_images_van_uuid_Vans");
		});

		modelBuilder.Entity<Transaction>(entity =>
		{
			entity.ToTable("transactions");
			entity.HasKey(e => e.Uuid);
			ConfigureAuditFields(entity);

			entity.Property(e => e.Uuid).HasColumnName("uuid").IsRequired();
			entity.Property(e => e.TransactionReference).HasColumnName("transaction_reference").IsRequired();
			entity.Property(e => e.SellerUuid).HasColumnName("seller_uuid").IsRequired();
			entity.Property(e => e.BuyerUuid).HasColumnName("buyer_uuid").IsRequired();
			entity.Property(e => e.SellerEmail).HasColumnName("seller_email").IsRequired();
			entity.Property(e => e.BuyerEmail).HasColumnName("buyer_email").IsRequired();

			entity.HasAlternateKey(e => e.TransactionReference);
			entity.HasIndex(e => new { e.TransactionReference, e.Uuid, e.SellerUuid, e.BuyerUuid })
				.HasDatabaseName("transactions_index_0");

			entity.HasOne(e => e.Seller)
				.WithMany(e => e.SellerTransactions)
				.HasForeignKey(e => e.SellerUuid)
				.HasPrincipalKey(e => e.Uuid)
				.OnDelete(DeleteBehavior.NoAction)
				.HasConstraintName("fk_users_uuid_transactions_seller");

			entity.HasOne(e => e.Buyer)
				.WithMany(e => e.BuyerTransactions)
				.HasForeignKey(e => e.BuyerUuid)
				.HasPrincipalKey(e => e.Uuid)
				.OnDelete(DeleteBehavior.NoAction)
				.HasConstraintName("fk_users_uuid_transactions_buyer");

			entity.HasOne(e => e.SellerByEmail)
				.WithMany(e => e.SellerEmailTransactions)
				.HasForeignKey(e => e.SellerEmail)
				.HasPrincipalKey(e => e.Email)
				.OnDelete(DeleteBehavior.NoAction)
				.HasConstraintName("fk_transactions_seller_email_users");

			entity.HasOne(e => e.BuyerByEmail)
				.WithMany(e => e.BuyerEmailTransactions)
				.HasForeignKey(e => e.BuyerEmail)
				.HasPrincipalKey(e => e.Email)
				.OnDelete(DeleteBehavior.NoAction)
				.HasConstraintName("fk_users_email_transactions");
		});

		modelBuilder.Entity<Review>(entity =>
		{
			entity.ToTable("reviews");
			entity.HasKey(e => e.Uuid);
			ConfigureAuditFields(entity);

			entity.Property(e => e.Uuid).HasColumnName("uuid").IsRequired();
			entity.Property(e => e.VanUuid).HasColumnName("van_uuid").IsRequired();
			entity.Property(e => e.Rating).HasColumnName("rating");
			entity.Property(e => e.Comment).HasColumnName("comment");
			entity.Property(e => e.ReviewerUuid).HasColumnName("reviewer_uuid").IsRequired();
			entity.Property(e => e.RevieweeUuid).HasColumnName("reviewee_uuid");
			entity.Property(e => e.TransactionRef).HasColumnName("transaction_ref");

			entity.HasIndex(e => new { e.VanUuid, e.ReviewerUuid, e.RevieweeUuid, e.TransactionRef })
				.HasDatabaseName("reviews_index_0");

			entity.HasOne(e => e.Van)
				.WithMany(e => e.Reviews)
				.HasForeignKey(e => e.VanUuid)
				.HasPrincipalKey(e => e.Uuid)
				.OnDelete(DeleteBehavior.NoAction)
				.HasConstraintName("fk_Vans_uuid_reviews");

			entity.HasOne(e => e.Reviewer)
				.WithMany(e => e.ReviewsWritten)
				.HasForeignKey(e => e.ReviewerUuid)
				.HasPrincipalKey(e => e.Uuid)
				.OnDelete(DeleteBehavior.NoAction)
				.HasConstraintName("fk_users_uuid_reviews_reviewer");

			entity.HasOne(e => e.Reviewee)
				.WithMany(e => e.ReviewsReceived)
				.HasForeignKey(e => e.RevieweeUuid)
				.HasPrincipalKey(e => e.Uuid)
				.OnDelete(DeleteBehavior.NoAction)
				.HasConstraintName("fk_users_uuid_reviews_reviewee");

			entity.HasOne(e => e.Transaction)
				.WithMany(e => e.Reviews)
				.HasForeignKey(e => e.TransactionRef)
				.HasPrincipalKey(e => e.TransactionReference)
				.OnDelete(DeleteBehavior.NoAction)
				.HasConstraintName("fk_transactions_transaction_reference_reviews");
		});
	}
}
