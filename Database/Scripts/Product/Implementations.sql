-- Insert data into '"Product"'



--Index for case insensitive.
    
CREATE UNIQUE INDEX "IX_UnitsOfMeasure_Name"
ON "Products"."UnitsOfMeasure" (LOWER("Name"));

CREATE UNIQUE INDEX "IX_Category_Name"
ON "Products"."Categories" (LOWER("Name"));

CREATE UNIQUE INDEX "IX_Brand_Name"
ON "Products"."Brands" (LOWER("Name"))