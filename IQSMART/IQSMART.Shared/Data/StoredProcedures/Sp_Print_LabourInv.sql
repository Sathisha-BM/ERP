CREATE OR ALTER Procedure Sp_Print_LabourInv
@LabInvId int
As

select li.LabInvNo,convert(varchar,cast(li.LabInvDate as date),103)[LabInvDate],ld.DcNo,
convert(varchar,cast(ld.DcDate as date),103)[DcDate],lis.SlNo,c.CustName,c.CustAddr,c.VendorCode,c.StateId,c.GSTNo,
c.PANNo,c.ContactNo,lis.SlNo,i.ItemCode,i.ItemName,i.MeasureUnit,i.HSNCode,mp.PONo,convert(varchar,cast(mp.PODate as date),103)[PODate],
lis.Qty,lis.UnitPrice,lis.LineGross,lis.LineDiscountPercent,lis.LineBasicAmount,li.TotalGrossAmount,cu.CurrSub,cu.Symbol,
li.OtherCharges,li.RoundOff,li.FreightCharges,li.TotalTaxable,li.CGstRate,li.TotalCGSTAmount,li.SGstRate,
li.TotalSGSTAmount,li.IGstRate,li.TotalIGSTAmount,li.GrandTotal,li.TotalBasicAmount,li.MainRemark,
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
END AS TransMode,
  CASE WHEN li.InsuranceAmtOrPer = 1 THEN cu.Symbol
    ELSE CONCAT(CAST(li.InsurancePercent AS decimal(10,2)),' %') 
    END AS InsuranceSymbol,

Format( li.InsuranceCharges ,'N2') as InsuranceAmount,

	 CASE WHEN li.TCSAmtOrPer = 1 THEN cu.Symbol
    ELSE CONCAT(CAST(li.TCSPercent AS decimal(10,2)),' %') 
    END AS TcsSybol,

FORMAT(li.TCSAmount, 'N2') AS TcsAmount,

CASE WHEN li.PackingAmtOrPer = 1 THEN cu.Symbol
    ELSE CONCAT(CAST(li.PackingPercent AS decimal(10,2)),' %') 
    END AS PackSymbol,

Format( li.PackingCharges ,'N2') as PackAmount,

CASE WHEN li.DiscAmtOrPer = 1 THEN cu.Symbol
    ELSE CONCAT(CAST(li.DiscountPercent AS decimal(10,2)),' %') 
    END AS DiscSymbol,

Format( li.DiscountAmount ,'N2') as DiscountAmount,

CASE When CI.AltCustId IS NOT NULL Then CI.AltCustName
	ELSE C.CustName
	END As PrintCustName,
	CASE When CI.AltCustId IS NOT NULL 
	     Then CONCAT(CI.AltCustAddr1,CHAR(10),CI.AltCustAddr2,',',CI.City,',',CI.Pincode)
	ELSE C.CustAddr
	END As PrintCustAddr,
	CASE When CI.ContactNo Is Not Null 
	     Then CI.ContactNo 
	Else C.ContactNo
	End As PrintContactNo,
	CASE When CI.GSTNo Is Not Null 
	     Then CI.GSTNo 
	Else C.GSTNo
	End As PrintGSTNo,
	CASE When CI.PANNo Is Not Null 
	     Then CI.PANNo 
	Else C.PANNo
	End As PrintPANNo,
	CASE When CI.State Is Not Null 
	     Then CI.State 
	Else C.StateId
	End As PrintState

from LabInv li join LabInvSub lis on li.LabInvId=lis.LabInvId
left join LabourDcOutgoingSub lds on lds.DcSubId=lis.RefDcSubId
left join LabourDcOutgoing ld on ld.DcId=lds.DcId
left join Customer c on c.CustId=li.CustId
left join CustomerIndirect ci on ci.CustId=ld.CustId
left join item i on i.ItemId=lis.ItemId
left join MfgPoSub mps on mps.PoSubId=lds.RefPoSubId
left join MfgPo mp on mp.PoId=mps.PoId
left join Currency cu on cu.CurrId=li.CurrId
where li.LabInvId=@LabInvId
