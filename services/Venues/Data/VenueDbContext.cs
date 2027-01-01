using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Venues.Entities;
using Venues.Enums;

namespace Venues.Data;

public class VenuesDbContext : DbContext
{
    public VenuesDbContext(DbContextOptions<VenuesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<VenueType> VenueTypes => Set<VenueType>();
    public DbSet<OpeningPeriod> OpeningPeriods => Set<OpeningPeriod>();
    public DbSet<ImportState> ImportStates => Set<ImportState>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureVenue(modelBuilder);
        ConfigureVenueType(modelBuilder);
        ConfigureOpeningPeriod(modelBuilder);
        ConfigureImportState(modelBuilder.Entity<ImportState>());
    }
    
    private static void ConfigureVenueType(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<VenueType>();

        entity.ToTable("venue_types");

        entity.HasKey(vt => vt.Id);

        entity.Property(vt => vt.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        entity.Property(vt => vt.Code)
            .HasColumnName("code")
            .IsRequired();

        entity.Property(vt => vt.DisplayName)
            .HasColumnName("display_name");

        entity.HasIndex(vt => vt.Code)
            .IsUnique()
            .HasDatabaseName("venue_types_code_key");
    }
    
    private static void ConfigureOpeningPeriod(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<OpeningPeriod>();

        entity.ToTable("opening_periods", table =>
        {
            table.HasCheckConstraint(
                "opening_periods_open_day_check",
                "open_day BETWEEN 0 AND 6");

            table.HasCheckConstraint(
                "opening_periods_close_day_check",
                "close_day IS NULL OR close_day BETWEEN 0 AND 6");

            table.HasCheckConstraint(
                "opening_periods_close_day_close_time_check",
                "(close_day IS NULL) = (close_time IS NULL)");

            table.HasCheckConstraint(
                "opening_periods_all_day_check",
                "close_day IS NOT NULL OR (open_day = 0 AND open_time = TIME '00:00:00')");
        });

        entity.HasKey(op => new
        {
            op.VenueId,
            op.OpenDay,
            op.OpenTime
        });

        entity.Property(op => op.VenueId)
            .HasColumnName("venue_id");

        entity.Property(op => op.OpenDay)
            .HasColumnName("open_day")
            .HasConversion<short>()
            .HasColumnType("smallint");

        entity.Property(op => op.OpenTime)
            .HasColumnName("open_time")
            .HasColumnType("time without time zone");

        entity.Property(op => op.CloseDay)
            .HasColumnName("close_day")
            .HasConversion<short?>()
            .HasColumnType("smallint");

        entity.Property(op => op.CloseTime)
            .HasColumnName("close_time")
            .HasColumnType("time without time zone");

        entity.HasOne<Venue>()
            .WithMany(v => v.OpeningPeriods)
            .HasForeignKey(op => op.VenueId)
            .OnDelete(DeleteBehavior.Cascade);
    }
    
    private static void ConfigureVenue(ModelBuilder modelBuilder)
{
    var entity = modelBuilder.Entity<Venue>();

    entity.ToTable("venues", table =>
    {
        table.HasCheckConstraint(
            "venues_name_check",
            "btrim(name) <> ''");

        table.HasCheckConstraint(
            "venues_price_min_rsd_check",
            "price_min_rsd IS NULL OR price_min_rsd >= 0");

        table.HasCheckConstraint(
            "venues_price_max_rsd_check",
            "price_max_rsd IS NULL OR price_max_rsd >= 0");

        table.HasCheckConstraint(
            "venues_price_range_ck",
            "price_min_rsd IS NULL OR price_max_rsd IS NULL OR price_max_rsd >= price_min_rsd");
    });

    entity.HasKey(v => v.Id);

    entity.Property(v => v.Id)
        .HasColumnName("id")
        .ValueGeneratedOnAdd();

    entity.Property(v => v.GooglePlaceId)
        .HasColumnName("google_place_id");

    entity.HasIndex(v => v.GooglePlaceId)
        .IsUnique()
        .HasDatabaseName("venues_google_place_id_key");

    entity.Property(v => v.Name)
        .HasColumnName("name")
        .IsRequired();

    entity.Property(v => v.NameLanguage)
        .HasColumnName("name_language");

    entity.Property(v => v.NameSearch)
        .HasColumnName("name_search")
        .HasComputedColumnSql("search_normalize(name)", stored: true);

    entity.Property(v => v.FormattedAddress)
        .HasColumnName("formatted_address")
        .IsRequired();

    entity.Property(v => v.Location)
        .HasColumnName("location")
        .HasColumnType("geography(Point, 4326)")
        .IsRequired();

    entity.Property(v => v.Phone)
        .HasColumnName("phone");

    entity.Property(v => v.WebsiteUrl)
        .HasColumnName("website_url");

    entity.Property(v => v.GoogleMapsUrl)
        .HasColumnName("google_maps_url");

    entity.Property(v => v.BusinessStatus)
        .HasColumnName("business_status")
        .HasColumnType("business_status")
        .HasDefaultValue(BusinessStatus.Operational);

    entity.Property(v => v.PrimaryTypeId)
        .HasColumnName("primary_type_id");

    entity.Property(v => v.PriceLevel)
        .HasColumnName("price_level")
        .HasColumnType("price_level");

    entity.Property(v => v.PriceMinRsd)
        .HasColumnName("price_min_rsd");

    entity.Property(v => v.PriceMaxRsd)
        .HasColumnName("price_max_rsd");

    entity.Property(v => v.ServesCoffee).HasColumnName("serves_coffee");
    entity.Property(v => v.ServesBeer).HasColumnName("serves_beer");
    entity.Property(v => v.ServesWine).HasColumnName("serves_wine");
    entity.Property(v => v.ServesCocktails).HasColumnName("serves_cocktails");
    entity.Property(v => v.ServesDinner).HasColumnName("serves_dinner");
    entity.Property(v => v.OutdoorSeating).HasColumnName("outdoor_seating");
    entity.Property(v => v.LiveMusic).HasColumnName("live_music");
    entity.Property(v => v.GoodForWatchingSports).HasColumnName("good_for_watching_sports");
    entity.Property(v => v.AcceptsCashOnly).HasColumnName("accepts_cash_only");
    entity.Property(v => v.AcceptsCreditCards).HasColumnName("accepts_credit_cards");
    entity.Property(v => v.AcceptsDebitCards).HasColumnName("accepts_debit_cards");
    entity.Property(v => v.AcceptsNfc).HasColumnName("accepts_nfc");

    entity.Property(v => v.GoogleSyncedAt)
        .HasColumnName("google_synced_at");

    entity.Property(v => v.CreatedAt)
        .HasColumnName("created_at")
        .HasDefaultValueSql("now()");

    entity.Property(v => v.UpdatedAt)
        .HasColumnName("updated_at")
        .HasDefaultValueSql("now()");

    entity.HasOne(v => v.PrimaryType)
        .WithMany()
        .HasForeignKey(v => v.PrimaryTypeId)
        .OnDelete(DeleteBehavior.NoAction);

    entity.HasMany(v => v.Types)
        .WithMany()
        .UsingEntity<Dictionary<string, object>>(
            "venue_type_links",
            right => right
                .HasOne<VenueType>()
                .WithMany()
                .HasForeignKey("venue_type_id")
                .OnDelete(DeleteBehavior.Cascade),
            left => left
                .HasOne<Venue>()
                .WithMany()
                .HasForeignKey("venue_id")
                .OnDelete(DeleteBehavior.Cascade),
            join =>
            {
                join.ToTable("venue_type_links");

                join.HasKey("venue_id", "venue_type_id");

                join.HasIndex("venue_type_id")
                    .HasDatabaseName("venue_type_links_type_idx");
            });

    entity.HasIndex(v => v.Location)
        .HasMethod("gist")
        .HasDatabaseName("venues_location_gist_idx");

    entity.HasIndex(v => v.NameSearch)
        .HasMethod("gin")
        .HasOperators("gin_trgm_ops")
        .HasDatabaseName("venues_name_search_trgm_idx");

    entity.HasIndex(v => v.PrimaryTypeId)
        .HasDatabaseName("venues_primary_type_id_idx");
    
    }
    private static void ConfigureImportState(
        EntityTypeBuilder<ImportState> builder)
    {
        builder.ToTable("import_state");

        builder.HasKey(x => x.Key);

        builder.Property(x => x.Key)
            .HasColumnName("key")
            .HasMaxLength(50);

        builder.Property(x => x.FileHash)
            .HasColumnName("file_hash")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.ImportedAt)
            .HasColumnName("imported_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
    }
}

