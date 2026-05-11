-- Seed data for EventhandlerDb

-- 1. Insert a company profile
INSERT INTO "Companies" ("Id", "Name", "Siret", "VatNumber", "Email", "Phone", "Address", "City", "PostalCode", "Country", "Website", "Description", "IsActive", "CreatedAt", "UpdatedAt")
VALUES ('company456', 'ABC Events', '12345678901234', 'FR12345678901', 'contact@abcevents.com', '+33123456789', '123 Business St', 'Paris', '75001', 'France', 'https://abcevents.com', 'Professional event organizer since 2010', true, NOW(), NOW())
ON CONFLICT ("Id") DO NOTHING;

-- 2. Insert a second company
INSERT INTO "Companies" ("Id", "Name", "Siret", "Email", "Phone", "Address", "City", "PostalCode", "Country", "Description", "IsActive", "CreatedAt", "UpdatedAt")
VALUES ('company789', 'Paris Music Co', '98765432109876', 'info@parismusic.com', '+33987654321', '45 Rue de la Musique', 'Lyon', '69001', 'France', 'Music events specialist', true, NOW(), NOW())
ON CONFLICT ("Id") DO NOTHING;

-- 3. Insert APPROVED events (visible to clients)
INSERT INTO "Events" ("Title", "Description", "EventDate", "EndDate", "Location", "ExactAddress", "Latitude", "Longitude", "MaxParticipants", "CurrentParticipants", "Price", "CompanyId", "Category", "ImageUrl", "Status", "IsVisible", "FavoritesCount", "CreatedAt", "ValidatedAt", "ValidatedBy")
VALUES
('Summer Festival', 'Annual music festival with great artists', '2026-07-20T18:00:00', '2026-07-22T23:00:00', 'Paris', 'Champ de Mars, 2 Allée Adrienne Lecouvreur', 48.8566, 2.3522, 5000, 120, 50.00, 'company456', 'Music', 'https://example.com/festival.jpg', 'APPROVED', true, 5, NOW(), NOW(), 'admin789'),
('Lyon Jazz Night', 'An evening of smooth jazz in the heart of Lyon', '2026-08-15T20:00:00', '2026-08-15T23:30:00', 'Lyon', '45 Rue de la Musique', 45.7640, 4.8357, 500, 80, 35.00, 'company789', 'Music', 'https://example.com/jazz.jpg', 'APPROVED', true, 3, NOW(), NOW(), 'admin789'),
('Paris Tech Conference', 'The biggest tech conference in France', '2026-09-10T09:00:00', '2026-09-12T18:00:00', 'Paris', 'Palais des Congrès', 48.8786, 2.2854, 2000, 450, 120.00, 'company456', 'Technology', 'https://example.com/techconf.jpg', 'APPROVED', true, 12, NOW(), NOW(), 'admin789'),
('Sports Marathon', 'City marathon for all levels', '2026-10-05T07:00:00', '2026-10-05T14:00:00', 'Paris', 'Champs-Élysées', 48.8698, 2.3075, 10000, 2300, 25.00, 'company456', 'Sports', 'https://example.com/marathon.jpg', 'APPROVED', true, 8, NOW(), NOW(), 'admin789')
ON CONFLICT DO NOTHING;

-- 4. Insert a PENDING event (for admin validation)
INSERT INTO "Events" ("Title", "Description", "EventDate", "EndDate", "Location", "ExactAddress", "Latitude", "Longitude", "MaxParticipants", "CurrentParticipants", "Price", "CompanyId", "Category", "ImageUrl", "Status", "IsVisible", "FavoritesCount", "CreatedAt")
VALUES
('Food & Wine Expo', 'Discover the best of French gastronomy', '2026-11-20T10:00:00', '2026-11-22T19:00:00', 'Lyon', 'Eurexpo Lyon', 45.7365, 4.9355, 3000, 0, 45.00, 'company789', 'Food', 'https://example.com/foodexpo.jpg', 'PENDING', false, 0, NOW())
ON CONFLICT DO NOTHING;

-- 5. Insert user profiles
INSERT INTO "UserProfiles" ("UserId", "FirstName", "LastName", "PhoneNumber", "Address", "City", "Country", "BirthDate", "Role", "ProfileCompleted", "CreatedAt", "UpdatedAt")
VALUES
('user123', 'John', 'Doe', '+33612345678', '123 Main St', 'Paris', 'France', '1990-01-01', 0, true, NOW(), NOW()),
('user456', 'Jane', 'Smith', '+33698765432', '45 Oak Avenue', 'Lyon', 'France', '1988-05-15', 0, true, NOW(), NOW())
ON CONFLICT ("UserId") DO NOTHING;

-- 6. Insert user preferences
INSERT INTO "UserPreferences" ("UserId", "PreferredCategories", "PreferredCities", "Language", "Theme", "EmailNotifications", "PushNotifications", "EventReminders", "NewEventAlerts", "FavoriteEventUpdates", "CreatedAt", "UpdatedAt")
VALUES
('user123', 'Music,Sports', 'Paris,Lyon', 'fr', 'light', true, true, true, true, true, NOW(), NOW()),
('user456', 'Technology,Food', 'Paris,Lyon', 'fr', 'dark', true, true, true, false, true, NOW(), NOW())
ON CONFLICT ("UserId") DO NOTHING;

-- 7. Insert favorites
INSERT INTO "Favorites" ("EventId", "UserId", "UserType", "CreatedAt")
SELECT e."Id", 'user123', 'CLIENT', NOW()
FROM "Events" e
WHERE e."Title" IN ('Summer Festival', 'Lyon Jazz Night', 'Paris Tech Conference')
ON CONFLICT DO NOTHING;

INSERT INTO "Favorites" ("EventId", "UserId", "UserType", "CreatedAt")
SELECT e."Id", 'user456', 'CLIENT', NOW()
FROM "Events" e
WHERE e."Title" IN ('Summer Festival', 'Paris Tech Conference', 'Sports Marathon')
ON CONFLICT DO NOTHING;

-- 8. Insert comments
INSERT INTO "Comments" ("EventId", "UserId", "UserType", "Content", "Rating", "CreatedAt", "IsDeleted")
SELECT e."Id", 'user123', 'CLIENT', 'Great event! Looking forward to it.', 5, NOW(), false
FROM "Events" e WHERE e."Title" = 'Summer Festival';

INSERT INTO "Comments" ("EventId", "UserId", "UserType", "Content", "Rating", "CreatedAt", "IsDeleted")
SELECT e."Id", 'user456', 'CLIENT', 'Amazing lineup this year!', 4, NOW(), false
FROM "Events" e WHERE e."Title" = 'Summer Festival';

INSERT INTO "Comments" ("EventId", "UserId", "UserType", "Content", "Rating", "CreatedAt", "IsDeleted")
SELECT e."Id", 'user123', 'CLIENT', 'Very informative sessions.', 5, NOW(), false
FROM "Events" e WHERE e."Title" = 'Paris Tech Conference';

-- 9. Insert notifications
INSERT INTO "Notifications" ("UserId", "UserType", "Type", "Title", "Content", "IsRead", "CreatedAt", "ReferenceId", "ReferenceType")
VALUES
('user123', 'CLIENT', 'EVENT', 'Summer Festival Approaching', 'The Summer Festival is in 2 days! Don''t forget.', false, NOW(), 1, 'EVENT'),
('user123', 'CLIENT', 'PROMO', 'Special Offer', 'Get 20% off on summer events!', true, NOW() - INTERVAL '1 day', NULL, NULL),
('user456', 'CLIENT', 'INFO', 'New Feature Available', 'Check out our new map view!', false, NOW(), NULL, NULL),
('user456', 'CLIENT', 'EVENT', 'Tech Conference Update', 'The schedule for Paris Tech Conference has been updated.', false, NOW(), 3, 'EVENT');

-- 10. Insert event validations
INSERT INTO "EventValidations" ("EventId", "Status", "Comments", "ValidatedBy", "ValidationDate")
SELECT e."Id", 'APPROVED', 'Event approved - all requirements met', 'admin789', NOW()
FROM "Events" e WHERE e."Status" = 'APPROVED';

INSERT INTO "EventValidations" ("EventId", "Status", "Comments", "ValidationDate")
SELECT e."Id", 'PENDING', 'Awaiting admin review', NOW()
FROM "Events" e WHERE e."Status" = 'PENDING';

-- Reset sequences for auto-increment IDs
SELECT setval(pg_get_serial_sequence('"Events"', 'Id'), COALESCE(MAX("Id"), 1)) FROM "Events";
SELECT setval(pg_get_serial_sequence('"Comments"', 'Id'), COALESCE(MAX("Id"), 1)) FROM "Comments";
SELECT setval(pg_get_serial_sequence('"Favorites"', 'Id'), COALESCE(MAX("Id"), 1)) FROM "Favorites";
SELECT setval(pg_get_serial_sequence('"Notifications"', 'Id'), COALESCE(MAX("Id"), 1)) FROM "Notifications";
SELECT setval(pg_get_serial_sequence('"EventValidations"', 'Id'), COALESCE(MAX("Id"), 1)) FROM "EventValidations";
SELECT setval(pg_get_serial_sequence('"UserProfiles"', 'Id'), COALESCE(MAX("Id"), 1)) FROM "UserProfiles";
SELECT setval(pg_get_serial_sequence('"UserPreferences"', 'Id'), COALESCE(MAX("Id"), 1)) FROM "UserPreferences";
