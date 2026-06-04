	/**THIS IS FOR PRODUCT**/
--SELECT DISTINCT T0."U_spParentItem" from OITM T0 WHERE ISNULL(T0."U_spParentItem",'') <> ''
	
/**THIS IS FOR VARIANT**/
DECLARE @tblItem TABLE ("ItemCode" nvarchar(100), "BpCode" nvarchar(50))
                        INSERT INTO @tblItem 
                        SELECT  T2.ItemCode, T1.BpCode 
                        from OCPN T0 INNER JOIN CPN1 T1 ON T0."CpnNo" = T1."CpnNo"	 
	                        inner join CPN2 T2 ON T0."CpnNo" = T2."CpnNo"	
                            /**CHECK FOR OTHER VARIANT**/
                            LEFT JOIN OITM I0 ON T2."ItemCode" = I0."ItemCode"
                        where T0."Status" = 'O' AND T1."BpName" like '%Shopify%'

                        select case when isnull(T0."U_spParentItem",'') = '' Then 'Products'
                                  when T0."U_spParentItem" <> T0."ItemCode" Then 'Variants'
                                  else 'Products'
                                  End as "ItemType"
	                        , T1."Currency", T1."Price"
                            , case when isnull(T0."U_spParentItem",'') = '' Then T0."ItemCode"
                                  when T0."U_spParentItem" <> T0."ItemCode" Then T0."U_spParentItem"
                                  else T0."ItemCode"
                                  End as "Parent"
                            , (SELECT TOP 1 sq."Substitute" FROM OSCN sq WHERE sq."ItemCode" = T0."ItemCode") as "IntegrationId"
	                        , (SELECT TOP 1 sq."BpCode" FROM @tblItem sq WHERE sq."ItemCode" = T0."ItemCode") as "BpCatalog"
                            , T0.*
                        from OITM T0
                            inner join ITM1 T1 ON T0."ItemCode" = T1."ItemCode"
                            inner join OPLN P0 ON T1."PriceList" = P0."ListNum"
                        where P0.ListName = 'Shopify' and (T0."U_spParentItem" IN (SELECT ItemCode FROM @tblItem) OR T0."ItemCode" IN (SELECT ItemCode FROM @tblItem)) 
                              and (isnull(T0."U_spParentItem",'') = '' OR T0."U_spParentItem" = T0."ItemCode"  ) 

	/**
select * from CPN1
select * from CPN2
select * from CPN3
select * from OSCN
**/
	
	