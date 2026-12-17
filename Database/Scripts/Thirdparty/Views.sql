-- Create a new view called '"ThirdpartyRolesInfo"' in schema '"Thirdparties"'  
-- Drop the view if it already exists
IF EXISTS (
SELECT *
    FROM sys.views
    JOIN sys.schemas
    ON sys.views.schema_id = sys.schemas.schema_id
    WHERE sys.schemas.name = N'Thirdparties'
    AND sys.views.name = N'ThirdpartyRolesInfo'
)
DROP VIEW "Thirdparties"."ThirdpartyRolesInfo"
GO
-- Create the view in the specified schema
CREATE OR REPLACE VIEW "Thirdparties"."ThirdpartyRolesInfo"
AS
    -- body of the view
    SELECT tpr."ThirdPartyId", tpr."Code",tpr."Status",cr is not null "Is Customer", sr is not null  "Is Supplier"
    FROM "Thirdparties"."ThirdPartyRoles" tpr
    LEFT JOIN "Thirdparties"."SupplierRoles" sr ON sr."ThirdPartyRoleId" = tpr."ThirdPartyId"
    LEFT JOIN "Thirdparties"."CustomerRoles" cr ON cr."ThirdPartyRoleId" = tpr."ThirdPartyId"
GO  

SELECT * FROM "Thirdparties"."ThirdpartyRolesInfo"