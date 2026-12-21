INSERT INTO "Products"."Categories" ("Name")
VALUES ('Aretes');



--Meaning the 'verb' not the brand
--Did you know there is a brand named "No brand"?
--I guess «There's no brand, like no brand»...
INSERT INTO "Products"."Brands" ("Id", "Name")
OVERRIDING SYSTEM VALUE
VALUES (0, 'No Brand');


--Ain't necessary
INSERT INTO "Products"."Brands" ("Name")
VALUES ('Xuping'), ('Delicate');


INSERT INTO "Products"."UnitsOfMeasure" ("Id", "Name", "Abbreviation")
OVERRIDING SYSTEM VALUE
VALUES (0, 'Unit', 'U');


--This was missing
ALTER TABLE "Products"."Products" ALTER COLUMN "Status" SET DEFAULT TRUE;