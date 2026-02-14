/*
Stored Procedure: Get Export Gate Out response data by GODID
Called after saving Export Gate Out to display the saved record details in popup.
Customize this SP as needed for your requirements.

EXEC pr_ExportGateOut_GetResponse @GODID = 123
*/
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[pr_ExportGateOut_GetResponse]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[pr_ExportGateOut_GetResponse]
GO

CREATE PROCEDURE [dbo].[pr_ExportGateOut_GetResponse]
    @GODID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Returns saved Export Gate Out details by GODID
    SELECT 
        go.GODID,
        go.GODNO,
        go.GODATE,
        go.GOTIME,
        go.VHLNO,
        go.GDRVNAME,
        go.CHASNAME,
        go.LSEALNO,
        go.SSEALNO,
        go.GIDID,
        gi.CONTNRNO,
        CONVERT(VARCHAR(10), gi.GIDATE, 103) AS GIDATE,
        cs.CONTNRSDESC AS SIZE,
        ct.CONTNRTCODE AS CONTNRTYPE,
        (SELECT TOP 1 VTNO FROM VEHICLETICKETDETAIL (NOLOCK) WHERE GIDID = gi.GIDID AND COMPYID = gi.COMPYID AND SDPTID = 2) AS FVTDNO
    FROM GATEOUTDETAIL go (NOLOCK)
    INNER JOIN GATEINDETAIL gi (NOLOCK) ON go.GIDID = gi.GIDID AND go.COMPYID = gi.COMPYID AND go.SDPTID = 2
    LEFT JOIN CONTAINERSIZEMASTER cs (NOLOCK) ON gi.CONTNRSID = cs.CONTNRSID
    LEFT JOIN CONTAINERTYPEMASTER ct (NOLOCK) ON gi.CONTNRTID = ct.CONTNRTID
    WHERE go.GODID = @GODID AND go.SDPTID = 2
END
GO
