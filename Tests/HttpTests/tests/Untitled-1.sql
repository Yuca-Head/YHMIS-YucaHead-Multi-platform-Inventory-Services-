SELECT * FROM "Thirdparties"."ThirdpartyRolesInfo"

SELECT * FROM "Thirdparties"."Thirdparties"

SELECT * FROM "Thirdparties"."ThirdPartyRoles"

SELECT * FROM "Thirdparties"."CustomerRoles"

SELECT * FROM "Thirdparties"."SupplierRoles"

-- Perform a LEFT JOIN between two tables
SELECT a.column, b.column
FROM TableA a
LEFT JOIN TableB b ON a.key = b.key;

TRUNCATE TABLE "Thirdparties"."Thirdparties" RESTART IDENTITY CASCADE;   

TRUNCATE TABLE "Common"."thirdparty_counters" RESTART IDENTITY CASCADE;