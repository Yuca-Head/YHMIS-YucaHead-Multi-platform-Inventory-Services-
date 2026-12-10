SELECT sr."ThirdPartyRoleId", tpr."Code", tpr."Status" FROM "Thirdparties"."SupplierRoles" sr
INNER JOIN "Thirdparties"."ThirdPartyRoles" tpr ON sr."ThirdPartyRoleId" = tpr."ThirdPartyId"

-- Perform a LEFT JOIN between two tables
SELECT a.column, b.column
FROM TableA a
LEFT JOIN TableB b ON a.key = b.key;

TRUNCATE TABLE "Thirdparties"."Thirdparties" RESTART IDENTITY CASCADE;   

TRUNCATE TABLE "Common"."thirdparty_counters" RESTART IDENTITY CASCADE;