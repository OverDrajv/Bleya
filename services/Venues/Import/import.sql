-- Uvoz detalji.json u šemu iz schema.sql. Može se pokretati više puta (ažurira po google_place_id).
\encoding UTF8
BEGIN;

CREATE TEMP TABLE json_lines (n bigserial, line text) ON COMMIT DROP;
-- Učitava fajl red po red 
\copy json_lines (line) FROM '/app/Import/venues.json' WITH (FORMAT csv, QUOTE E'\x01', DELIMITER E'\x02')
CREATE TEMP TABLE src ON COMMIT DROP AS
SELECT e.value AS d
FROM jsonb_each((SELECT string_agg(line, E'\n' ORDER BY n) FROM json_lines)::jsonb) AS e;

INSERT INTO venue_types (code)
SELECT DISTINCT t
FROM src, jsonb_array_elements_text(d->'types') AS t
    ON CONFLICT (code) DO NOTHING;

INSERT INTO venues (
    google_place_id, name, name_language, formatted_address, location,
    phone, website_url, google_maps_url, business_status, primary_type_id,
    price_level, price_min_rsd, price_max_rsd,
    serves_coffee, serves_beer, serves_wine, serves_cocktails, serves_dinner,
    outdoor_seating, live_music, good_for_watching_sports,
    accepts_cash_only, accepts_credit_cards, accepts_debit_cards, accepts_nfc,
    google_synced_at)
SELECT
    d->>'id',
    d#>>'{displayName,text}',
    d#>>'{displayName,languageCode}',
    d->>'formattedAddress',
    ST_SetSRID(ST_MakePoint((d#>>'{location,longitude}')::float8,
    (d#>>'{location,latitude}')::float8), 4326)::geography,
    d->>'internationalPhoneNumber',
    d->>'websiteUri',
    d->>'googleMapsUri',
    coalesce(lower(d->>'businessStatus'), 'operational')::business_status,
    pt.id,
    lower(replace(d->>'priceLevel', 'PRICE_LEVEL_', ''))::price_level,
    (d#>>'{priceRange,startPrice,units}')::int,
    (d#>>'{priceRange,endPrice,units}')::int,
    (d->>'servesCoffee')::boolean,
    (d->>'servesBeer')::boolean,
    (d->>'servesWine')::boolean,
    (d->>'servesCocktails')::boolean,
    (d->>'servesDinner')::boolean,
    (d->>'outdoorSeating')::boolean,
    (d->>'liveMusic')::boolean,
    (d->>'goodForWatchingSports')::boolean,
    (d#>>'{paymentOptions,acceptsCashOnly}')::boolean,
    (d#>>'{paymentOptions,acceptsCreditCards}')::boolean,
    (d#>>'{paymentOptions,acceptsDebitCards}')::boolean,
    (d#>>'{paymentOptions,acceptsNfc}')::boolean,
    now() 
FROM src
    LEFT JOIN venue_types pt ON pt.code = d->>'primaryType'
    ON CONFLICT (google_place_id) DO UPDATE SET
    name = EXCLUDED.name, name_language = EXCLUDED.name_language,
                                         formatted_address = EXCLUDED.formatted_address, location = EXCLUDED.location,
                                         phone = EXCLUDED.phone, website_url = EXCLUDED.website_url,
                                         google_maps_url = EXCLUDED.google_maps_url, business_status = EXCLUDED.business_status,
                                         primary_type_id = EXCLUDED.primary_type_id, price_level = EXCLUDED.price_level,
                                         price_min_rsd = EXCLUDED.price_min_rsd, price_max_rsd = EXCLUDED.price_max_rsd,
                                         serves_coffee = EXCLUDED.serves_coffee, serves_beer = EXCLUDED.serves_beer,
                                         serves_wine = EXCLUDED.serves_wine, serves_cocktails = EXCLUDED.serves_cocktails,
                                         serves_dinner = EXCLUDED.serves_dinner, outdoor_seating = EXCLUDED.outdoor_seating,
                                         live_music = EXCLUDED.live_music, good_for_watching_sports = EXCLUDED.good_for_watching_sports,
                                         accepts_cash_only = EXCLUDED.accepts_cash_only, accepts_credit_cards = EXCLUDED.accepts_credit_cards,
                                         accepts_debit_cards = EXCLUDED.accepts_debit_cards, accepts_nfc = EXCLUDED.accepts_nfc,
                                         google_synced_at = EXCLUDED.google_synced_at;

-- Tipovi i radno vreme se za uvezene lokale zamenjuju u celini
DELETE FROM venue_type_links l USING venues v, src
WHERE l.venue_id = v.id AND v.google_place_id = src.d->>'id';

INSERT INTO venue_type_links (venue_id, venue_type_id)
SELECT v.id, vt.id
FROM src
         JOIN venues v ON v.google_place_id = src.d->>'id'
    CROSS JOIN LATERAL jsonb_array_elements_text(src.d->'types') AS t(code)
    JOIN venue_types vt ON vt.code = t.code;

DELETE FROM opening_periods o USING venues v, src
WHERE o.venue_id = v.id AND v.google_place_id = src.d->>'id';

INSERT INTO opening_periods (venue_id, open_day, open_time, close_day, close_time)
SELECT v.id,
       (p#>>'{open,day}')::smallint,
    make_time((p#>>'{open,hour}')::int, (p#>>'{open,minute}')::int, 0),
       (p#>>'{close,day}')::smallint,
    make_time((p#>>'{close,hour}')::int, (p#>>'{close,minute}')::int, 0)
FROM src
         JOIN venues v ON v.google_place_id = src.d->>'id'
    CROSS JOIN LATERAL jsonb_array_elements(src.d#>'{regularOpeningHours,periods}') AS p;

COMMIT;