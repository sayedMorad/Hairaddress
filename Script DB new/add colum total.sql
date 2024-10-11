/*ALTER TABLE tbl_PurDetails
ADD Total decimal(18,3) NULL;
*/
update tbl_PurDetails set Total = Qte * CAST(PriceBuy AS DECIMAL(18,3));
