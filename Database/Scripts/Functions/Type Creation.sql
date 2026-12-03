-- TYPE CREATIONS

CREATE TYPE "Transactions"."type_TransactionDetails" AS
(
    "ProductId" INT,
	"Quantity" NUMERIC(18,4),
	"UnitCost" NUMERIC(18,4)
);