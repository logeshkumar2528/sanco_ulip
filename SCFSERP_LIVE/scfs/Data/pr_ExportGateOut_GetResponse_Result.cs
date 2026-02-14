//------------------------------------------------------------------------------
// Result class for pr_ExportGateOut_GetResponse stored procedure
//------------------------------------------------------------------------------

namespace scfs.Data
{
    using System;

    public partial class pr_ExportGateOut_GetResponse_Result
    {
        public int GODID { get; set; }
        public string GODNO { get; set; }
        public DateTime GODATE { get; set; }
        public DateTime GOTIME { get; set; }
        public string VHLNO { get; set; }
        public string GDRVNAME { get; set; }
        public string CHASNAME { get; set; }
        public string LSEALNO { get; set; }
        public string SSEALNO { get; set; }
        public int? GIDID { get; set; }
        public string CONTNRNO { get; set; }
        public string GIDATE { get; set; }
        public string SIZE { get; set; }
        public string CONTNRTYPE { get; set; }
        public int? FVTDNO { get; set; }
    }
}
