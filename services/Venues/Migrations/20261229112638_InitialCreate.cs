using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Venues.Enums;

#nullable disable

namespace Venues.Migrations;

/// <inheritdoc />
public partial class _20261229112638_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "CREATE EXTENSION IF NOT EXISTS unaccent WITH SCHEMA public;");

        migrationBuilder.Sql(
            "CREATE EXTENSION IF NOT EXISTS pg_trgm WITH SCHEMA public;");
        
        migrationBuilder.Sql(
            """
            CREATE FUNCTION search_normalize(value text)
            RETURNS text
            LANGUAGE sql IMMUTABLE PARALLEL SAFE STRICT AS $$
                SELECT public.unaccent(
                    'public.unaccent'::regdictionary,
                    translate(
                        replace(
                            replace(
                                replace(lower(value), 'љ', 'lj'),
                                'њ', 'nj'
                            ),
                            'џ', 'dž'
                        ),
                        'абвгдђежзијклмнопрстћуфхцчш',
                        'abvgdđežzijklmnoprstćufhcčš'
                    )
                )
            $$;
            """);
        
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:Enum:business_status", "closed_permanently,closed_temporarily,operational")
            .Annotation("Npgsql:Enum:price_level", "expensive,free,inexpensive,moderate,very_expensive")
            .Annotation("Npgsql:PostgresExtension:postgis", ",,");

        migrationBuilder.CreateTable(
            name: "venue_types",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                code = table.Column<string>(type: "text", nullable: false),
                display_name = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_venue_types", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "venues",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                google_place_id = table.Column<string>(type: "text", nullable: true),
                name = table.Column<string>(type: "text", nullable: false),
                name_language = table.Column<string>(type: "text", nullable: true),
                name_search = table.Column<string>(type: "text", nullable: false, computedColumnSql: "search_normalize(name)", stored: true),
                formatted_address = table.Column<string>(type: "text", nullable: false),
                location = table.Column<Point>(type: "geography(Point, 4326)", nullable: false),
                phone = table.Column<string>(type: "text", nullable: true),
                website_url = table.Column<string>(type: "text", nullable: true),
                google_maps_url = table.Column<string>(type: "text", nullable: true),
                business_status = table.Column<BusinessStatus>(type: "business_status", nullable: false, defaultValue: BusinessStatus.Operational),
                primary_type_id = table.Column<int>(type: "integer", nullable: true),
                price_level = table.Column<PriceLevel>(type: "price_level", nullable: true),
                price_min_rsd = table.Column<int>(type: "integer", nullable: true),
                price_max_rsd = table.Column<int>(type: "integer", nullable: true),
                serves_coffee = table.Column<bool>(type: "boolean", nullable: true),
                serves_beer = table.Column<bool>(type: "boolean", nullable: true),
                serves_wine = table.Column<bool>(type: "boolean", nullable: true),
                serves_cocktails = table.Column<bool>(type: "boolean", nullable: true),
                serves_dinner = table.Column<bool>(type: "boolean", nullable: true),
                outdoor_seating = table.Column<bool>(type: "boolean", nullable: true),
                live_music = table.Column<bool>(type: "boolean", nullable: true),
                good_for_watching_sports = table.Column<bool>(type: "boolean", nullable: true),
                accepts_cash_only = table.Column<bool>(type: "boolean", nullable: true),
                accepts_credit_cards = table.Column<bool>(type: "boolean", nullable: true),
                accepts_debit_cards = table.Column<bool>(type: "boolean", nullable: true),
                accepts_nfc = table.Column<bool>(type: "boolean", nullable: true),
                google_synced_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_venues", x => x.id);
                table.CheckConstraint("venues_name_check", "btrim(name) <> ''");
                table.CheckConstraint("venues_price_max_rsd_check", "price_max_rsd IS NULL OR price_max_rsd >= 0");
                table.CheckConstraint("venues_price_min_rsd_check", "price_min_rsd IS NULL OR price_min_rsd >= 0");
                table.CheckConstraint("venues_price_range_ck", "price_min_rsd IS NULL OR price_max_rsd IS NULL OR price_max_rsd >= price_min_rsd");
                table.ForeignKey(
                    name: "FK_venues_venue_types_primary_type_id",
                    column: x => x.primary_type_id,
                    principalTable: "venue_types",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "opening_periods",
            columns: table => new
            {
                venue_id = table.Column<int>(type: "integer", nullable: false),
                open_day = table.Column<short>(type: "smallint", nullable: false),
                open_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                close_day = table.Column<short>(type: "smallint", nullable: true),
                close_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_opening_periods", x => new { x.venue_id, x.open_day, x.open_time });
                table.CheckConstraint("opening_periods_all_day_check", "close_day IS NOT NULL OR (open_day = 0 AND open_time = TIME '00:00:00')");
                table.CheckConstraint("opening_periods_close_day_check", "close_day IS NULL OR close_day BETWEEN 0 AND 6");
                table.CheckConstraint("opening_periods_close_day_close_time_check", "(close_day IS NULL) = (close_time IS NULL)");
                table.CheckConstraint("opening_periods_open_day_check", "open_day BETWEEN 0 AND 6");
                table.ForeignKey(
                    name: "FK_opening_periods_venues_venue_id",
                    column: x => x.venue_id,
                    principalTable: "venues",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "venue_type_links",
            columns: table => new
            {
                venue_id = table.Column<int>(type: "integer", nullable: false),
                venue_type_id = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_venue_type_links", x => new { x.venue_id, x.venue_type_id });
                table.ForeignKey(
                    name: "FK_venue_type_links_venue_types_venue_type_id",
                    column: x => x.venue_type_id,
                    principalTable: "venue_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_venue_type_links_venues_venue_id",
                    column: x => x.venue_id,
                    principalTable: "venues",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "venue_type_links_type_idx",
            table: "venue_type_links",
            column: "venue_type_id");

        migrationBuilder.CreateIndex(
            name: "venue_types_code_key",
            table: "venue_types",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "venues_google_place_id_key",
            table: "venues",
            column: "google_place_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "venues_location_gist_idx",
            table: "venues",
            column: "location")
            .Annotation("Npgsql:IndexMethod", "gist");

        migrationBuilder.CreateIndex(
            name: "venues_name_search_trgm_idx",
            table: "venues",
            column: "name_search")
            .Annotation("Npgsql:IndexMethod", "gin")
            .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

        migrationBuilder.CreateIndex(
            name: "venues_primary_type_id_idx",
            table: "venues",
            column: "primary_type_id");
        
        migrationBuilder.Sql(
            """
            CREATE FUNCTION venue_is_open(
                p_venue_id integer,
                p_at timestamptz DEFAULT now()
            )
            RETURNS boolean
            LANGUAGE sql STABLE AS $$
                WITH local AS (
                    SELECT p_at AT TIME ZONE 'Europe/Belgrade' AS t
                ),
                now_min AS (
                    SELECT (
                        extract(dow FROM t) * 1440
                        + extract(hour FROM t) * 60
                        + extract(minute FROM t)
                    )::int AS m
                    FROM local
                ),
                periods AS (
                    SELECT
                        open_day * 1440
                            + (extract(epoch FROM open_time) / 60)::int AS o,
                        close_day * 1440
                            + (extract(epoch FROM close_time) / 60)::int AS c
                    FROM opening_periods
                    WHERE venue_id = p_venue_id
                )
                SELECT CASE
                    WHEN v.business_status <> 'operational' THEN false
                    ELSE (
                        SELECT bool_or(
                            CASE
                                WHEN c IS NULL THEN true
                                WHEN o < c THEN m >= o AND m < c
                                ELSE m >= o OR m < c
                            END
                        )
                        FROM periods, now_min
                    )
                END
                FROM venues v
                WHERE v.id = p_venue_id
            $$;
            """);
        
        migrationBuilder.Sql(
            """
            CREATE FUNCTION set_updated_at()
            RETURNS trigger
            LANGUAGE plpgsql AS $$
            BEGIN
                NEW.updated_at := now();
                RETURN NEW;
            END
            $$;
            """);

        migrationBuilder.Sql(
            """
            CREATE TRIGGER venues_set_updated_at
            BEFORE UPDATE ON venues
            FOR EACH ROW
            EXECUTE FUNCTION set_updated_at();
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "DROP FUNCTION IF EXISTS venue_is_open(integer, timestamptz);");

        migrationBuilder.Sql(
            "DROP TRIGGER IF EXISTS venues_set_updated_at ON venues;");

        migrationBuilder.Sql(
            "DROP FUNCTION IF EXISTS set_updated_at();");
        
        migrationBuilder.DropTable(
            name: "opening_periods");

        migrationBuilder.DropTable(
            name: "venue_type_links");

        migrationBuilder.DropTable(
            name: "venues");
        
        migrationBuilder.Sql(
            "DROP FUNCTION IF EXISTS search_normalize(text);");

        migrationBuilder.DropTable(
            name: "venue_types");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:Enum:business_status", "closed_permanently,closed_temporarily,operational")
            .OldAnnotation("Npgsql:Enum:price_level", "expensive,free,inexpensive,moderate,very_expensive")
            .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");
    }
}
