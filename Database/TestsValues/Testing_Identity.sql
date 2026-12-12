SELECT * FROM "Identity"."AspNetUsers"

-- Update rows in 'TableName' where condition is met
UPDATE "Identity"."AspNetUsers"
SET "IsActive" = FALSE
WHERE "AspNetUsers"."Id" = 2;