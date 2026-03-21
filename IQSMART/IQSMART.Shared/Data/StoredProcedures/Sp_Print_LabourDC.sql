CREATE OR ALTER Procedure Sp_Print_LabourDC
@DcId int
As

select ld.DcNo,convert(varchar,cast(ld.DcDate as date),103)[DcDate],mp.PONo,convert(varchar,cast(mp.PODate as date),103)[PODate],
ld.VehicleNo,ld.EwayNo,lg.RefDcNo,convert(varchar,cast(lg.RefDcDate as date),103)[RefDcDate],c.CustName,c.CustAddr,
c.VendorCode,c.GSTNo,c.PANNo,c.StateId,c.ContactNo,ci.AltCustName,CONCAT(ci.AltCustAddr1, ' ', ci.AltCustAddr2) AS ConsigneeAddress,
ci.GSTNo as congst,ci.ContactNo,ci.State,ci.PANNo as congpan,lds.SlNo,i.ItemCode,i.ItemName,i.MeasureUnit,i.HSNCode,
lds.Qty,lds.UnitPrice,(lds.Qty * lds.UnitPrice) as Itemamount,ld.Remarks,lds.DcRowRem,
CASE 
 WHEN ld.TransportMode = '1'
        Then 'ByRoad'
 WHEN ld.TransportMode = '2'
        Then 'ByRailway'
 WHEN ld.TransportMode = '3'
        Then 'ByAirway'
 WHEN ld.TransportMode = '4'
        Then 'BySeaway'
 ELSE ''
END AS TransMode
from LabourDcOutgoing ld join LabourDcOutgoingSub lds on ld.DcId=lds.DcId
left join MfgPoSub mps on mps.PoSubId = lds.RefPoSubId
left join MfgPo mp on mp.PoId=mps.PoId
left join LabourGRNSub lgs on lgs.GRNSubId=lds.RefGRNSubId
left join LabourGRN lg on lg.GRNId=lgs.GRNId
left join Customer c on c.CustId=ld.CustId
left join CustomerIndirect ci on ci.CustId=ld.CustId
left join Item i on i.ItemId=lds.ItemId
where ld.DcId=@DcId 