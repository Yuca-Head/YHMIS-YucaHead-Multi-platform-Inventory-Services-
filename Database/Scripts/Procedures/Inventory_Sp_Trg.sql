-- INVENTORY TRIGGERS AND SP v0.1
-- FOR NOW JUST STORED PROCEDURES

DROP PROCEDURE "Inventory"."Sp_RegisterInMovement"
(	
	"p_TransactionId" INT,
	"p_CreatedAt" TIMESTAMPTZ,
	"p_PurchaseCart" "Transactions"."type_TransactionDetails"[]
)
LANGUAGE PLPGSQL
AS $$
	DECLARE v_InventoryMovementId INT;
BEGIN
	--if we do it like sp, i think validations are not neccesary cause' all validations were made in the other sp
	--id 1 -> purchases
	INSERT INTO "Inventory"."InventoryMovements"("TransactionSourceId","TransactionId")
	VALUES(1, "p_TransactionId")
	RETURNING "Id" INTO v_InventoryMovementId;

	INSERT INTO "Inventory"."InventoryMovementsDetails"("InventoryMovementId","ProductId","UnitCost","Quantity")
	SELECT
	v_InventoryMovementId,PC."ProductId",PC."UnitCost",PC."Quantity"
	FROM UNNEST("p_PurchaseCart") PC;
	
END;
$$



CREATE OR REPLACE PROCEDURE "Inventory"."Sp_RegisterOutMovement"
(	
	"p_TransactionId" INT,
	"p_CreatedAt" TIMESTAMPTZ,
	"p_PurchaseCart" "Transactions"."type_TransactionDetails"[]
)
LANGUAGE PLPGSQL
AS $$
	DECLARE v_InventoryMovementId INT;
BEGIN

	--id 2 -> sales
	INSERT INTO "Inventory"."InventoryMovements"("TransactionSourceId","TransactionId")
	VALUES(2,"p_TransactionId", )
	RETURNING "Id" INTO v_InventoryMovementId;

	INSERT INTO "Inventory"."InventoryMovementsDetails"("InventoryMovementId","ProductId","UnitCost","Quantity")
	SELECT
	v_InventoryMovementId,PC."ProductId",PC."UnitCost",PC."Quantity"
	FROM UNNEST("p_PurchaseCart") PC;
	
END;
$$


--Suggestions


CREATE OR REPLACE PROCEDURE "Inventory"."Sp_RegisterInMovement"
(
    "p_TransactionId" INT,
    "p_CreatedAt" TIMESTAMPTZ,
    "p_PurchaseCart" "Transactions"."type_TransactionDetails"[]
)
LANGUAGE PLPGSQL
AS $$
DECLARE
    v_InventoryMovementId INT;
BEGIN
    -- id 1 -> purchases
    INSERT INTO "Inventory"."InventoryMovements"
    (
        "TransactionSourceId",
        "TransactionId",
        "CreatedAt"
    )
    VALUES
    (
        1,
        "p_TransactionId",
        COALESCE("p_CreatedAt", CURRENT_TIMESTAMP)
    )
    RETURNING "Id" INTO v_InventoryMovementId;

    -- Register movement details
    INSERT INTO "Inventory"."InventoryMovementsDetails"
    (
        "InventoryMovementId",
        "ProductId",
        "UnitCost",
        "Quantity"
    )
    SELECT
        v_InventoryMovementId,
        PC."ProductId",
        PC."UnitCost",
        PC."Quantity"
    FROM UNNEST("p_PurchaseCart") PC;

    -- Update inventory using weighted average cost
    INSERT INTO "Inventory"."Inventories"
    (
        "ProductId",
        "Stock",
        "MinStock",
        "UnitCost"
    )
    SELECT
        PC."ProductId",
        PC."Quantity",
        0,
        PC."UnitCost"
    FROM UNNEST("p_PurchaseCart") PC

    ON CONFLICT ("ProductId")
    DO UPDATE SET
        "UnitCost" =
            CASE
                WHEN "Inventories"."Stock" + EXCLUDED."Stock" = 0
                THEN "Inventories"."UnitCost"
                ELSE
                    (
                        ("Inventories"."Stock" * "Inventories"."UnitCost") +
                        (EXCLUDED."Stock" * EXCLUDED."UnitCost")
                    ) /
                    ("Inventories"."Stock" + EXCLUDED."Stock")
            END,

        "Stock" = "Inventories"."Stock" + EXCLUDED."Stock";

END;
$$;



CREATE OR REPLACE PROCEDURE "Inventory"."Sp_RegisterOutMovement"
(
    "p_TransactionId" INT,
    "p_CreatedAt" TIMESTAMPTZ,
    "p_SaleCart" "Transactions"."type_TransactionDetails"[]
)
LANGUAGE PLPGSQL
AS $$
DECLARE
    v_InventoryMovementId INT;
    v_UpdatedCount INT;
    v_ExpectedCount INT;
BEGIN
    IF "p_SaleCart" IS NULL OR cardinality("p_SaleCart") = 0 THEN
        RAISE EXCEPTION 'El carrito no debe estar vacio.';
    END IF;

    -- id 2 -> sales
    INSERT INTO "Inventory"."InventoryMovements"
    (
        "TransactionSourceId",
        "TransactionId",
        "CreatedAt"
    )
    VALUES
    (
        2,
        "p_TransactionId",
        COALESCE("p_CreatedAt", CURRENT_TIMESTAMP)
    )
    RETURNING "Id" INTO v_InventoryMovementId;

    -- Decrease inventory stock
    UPDATE "Inventory"."Inventories" I
    SET "Stock" = I."Stock" - SC."Quantity"
    FROM UNNEST("p_SaleCart") SC
    WHERE I."ProductId" = SC."ProductId"
      AND I."Stock" >= SC."Quantity";

    GET DIAGNOSTICS v_UpdatedCount = ROW_COUNT;

    v_ExpectedCount := cardinality("p_SaleCart");

    IF v_UpdatedCount <> v_ExpectedCount THEN
        RAISE EXCEPTION
            'Stock insuficiente o inventario inexistente para uno o mas productos.';
    END IF;

    -- Register movement details using inventory cost
    INSERT INTO "Inventory"."InventoryMovementsDetails"
    (
        "InventoryMovementId",
        "ProductId",
        "UnitCost",
        "Quantity"
    )
    SELECT
        v_InventoryMovementId,
        SC."ProductId",
        I."UnitCost",
        SC."Quantity"
    FROM UNNEST("p_SaleCart") SC
    INNER JOIN "Inventory"."Inventories" I
        ON I."ProductId" = SC."ProductId";

END;
$$;


