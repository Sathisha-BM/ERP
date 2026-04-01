CREATE OR ALTER Procedure Sp_Print_LabourDC
@DcId INT
AS
BEGIN

SELECT 
    CONCAT(LD.Prefix, ' ',ld.DcNo, ' ',LD.Suffix) AS DcNo,
    CONVERT(VARCHAR, CAST(ld.DcDate AS DATE), 103) AS DcDate,

    -- PO Details
    mp.PONo,
    CONVERT(VARCHAR, CAST(mp.PODate AS DATE), 103) AS PODate,

    -- GRN Details (FIXED)
    gm.GrnNo,
    CONVERT(VARCHAR, CAST(gm.GrnDate AS DATE), 103) AS GrnDate,
    gs.ItemSpecification,

    ld.VehicleNo,
    ld.EwayNo,
    ld.EwayDate,
    c.CustName,
    c.CustAddr,
    c.VendorCode,
    c.GSTNo,
    c.PANNo,
    c.StateId,
    c.ContactNo,
    c.StateName,

    ci.AltCustName,
    CONCAT(ci.AltCustAddr1, ' ', ci.AltCustAddr2) AS ConsigneeAddress,
    ci.GSTNo AS congst,
    ci.ContactNo,
    ci.State,
    ci.PANNo AS congpan,

    lds.SlNo,
    i.ItemCode,
    i.ItemName,
    i.MeasureUnit,
    i.HSNCode,

    lds.Qty,
    lds.UnitPrice,
    (lds.Qty * lds.UnitPrice) AS Itemamount,

    ld.Remarks,
    lds.DcRowRem,


    CASE 
        WHEN ld.TransportMode = '1' THEN 'ByRoad'
        WHEN ld.TransportMode = '2' THEN 'ByRailway'
        WHEN ld.TransportMode = '3' THEN 'ByAirway'
        WHEN ld.TransportMode = '4' THEN 'BySeaway'
        ELSE ''
    END AS TransMode

FROM LabourDcOutgoing ld

JOIN LabourDcOutgoingSub lds 
    ON ld.DcId = lds.DcId

-- ✅ 🔥 CORRECT GRN LINK (same as Invoice)
LEFT JOIN LabourDcReturnCompTrack rt 
    ON lds.DcSubId = rt.RefDcSubId

LEFT JOIN LabourGRNSub gs 
    ON rt.RefGrnSubId = gs.GrnSubId

LEFT JOIN LabourGRN gm 
    ON gs.GrnId = gm.GrnId

-- ✅ PO LINK
LEFT JOIN MfgPoSub mps 
    ON mps.PoSubId = lds.RefPoSubId

LEFT JOIN MfgPo mp 
    ON mp.PoId = mps.PoId

-- Other joins
LEFT JOIN Customer c 
    ON c.CustId = ld.CustId

LEFT JOIN CustomerIndirect ci 
    ON ci.CustId = ld.CustId

LEFT JOIN Item i 
    ON i.ItemId = lds.ItemId

WHERE ld.DcId = @DcId

END