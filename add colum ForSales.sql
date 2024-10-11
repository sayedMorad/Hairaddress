--ALTER TABLE Products
--ADD ForSales BIT NOT NULL CONSTRAINT DF_Products_ForSales DEFAULT 1;
UPDATE Products SET ForSales = 1 where P_CategoryID =20