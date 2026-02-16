using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using scfs_erp.Context;
using scfs_erp.Helper;
using scfs_erp.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json.Linq;
using scfs.Data;
using scfs_erp;

namespace scfs_erp.Controllers.Export
{
    [SessionExpire]
    public class ExportGateOutController : Controller
    {
        // GET: ExportGateOut

        #region Context declaration
        SCFSERPContext context = new SCFSERPContext();
        #endregion

        #region Index Page
        [Authorize(Roles = "ExportGateOutIndex")]
        public ActionResult Index()
        {
            if (Convert.ToInt32(Session["compyid"]) == 0) { return RedirectToAction("Login", "Account"); }
            if (string.IsNullOrEmpty(Session["SDATE"] as string))
            {
                Session["SDATE"] = DateTime.Now.ToString("dd-MM-yyyy");
                Session["EDATE"] = DateTime.Now.ToString("dd-MM-yyyy");

            }
            else
            {
                if (Request.Form.Get("from") != null)
                {
                    Session["SDATE"] = Request.Form.Get("from");
                    Session["EDATE"] = Request.Form.Get("to");
                }
            }

            DateTime fromdate = Convert.ToDateTime(System.Web.HttpContext.Current.Session["SDATE"]).Date;
            DateTime todate = Convert.ToDateTime(System.Web.HttpContext.Current.Session["EDATE"]).Date;

            TotalContainerDetails(fromdate, todate);

            return View();
        }
        #endregion

        #region GetAjaxData
        public JsonResult GetAjaxData(JQueryDataTableParamModel param)
        {
            using (var e = new CFSExportEntities())
            {
                var totalRowsCount = new System.Data.Entity.Core.Objects.ObjectParameter("TotalRowsCount", typeof(int));
                var filteredRowsCount = new System.Data.Entity.Core.Objects.ObjectParameter("FilteredRowsCount", typeof(int));

                var data = e.pr_Search_Export_GateOut(param.sSearch, Convert.ToInt32(Request["iSortCol_0"]),
                    Request["sSortDir_0"], param.iDisplayStart, param.iDisplayStart + param.iDisplayLength,
                    totalRowsCount, filteredRowsCount, Convert.ToDateTime(Session["SDATE"]), Convert.ToDateTime(Session["EDATE"]), Convert.ToInt32(Session["compyid"]));

                //var aaData = data.Select(d => new string[] { d.GODATE.Value.ToString("dd/MM/yyyy"), d.GODNO.ToString(), d.CONTNRNO, d.CONTNRSCODE, d.IGMNO, d.VSLNAME, d.STMRNAME, d.PRDTDESC.ToString(), d.GIDID.ToString(), d.GODID.ToString() }).ToArray();
                var aaData = data.Select(d => new string[] { d.GODATE.Value.ToString("dd/MM/yyyy"), d.GODNO.ToString(), d.CONTNRNO, d.CONTNRSCODE, d.CHANAME.ToString(), d.VHLNO.ToString(), d.GDRVNAME.ToString(), d.GODID.ToString(), d.GIDID.ToString() }).ToArray();
                return Json(new
                {
                    sEcho = param.sEcho,
                    aaData = aaData,
                    iTotalRecords = Convert.ToInt32(totalRowsCount.Value),
                    iTotalDisplayRecords = Convert.ToInt32(filteredRowsCount.Value)
                }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region TotalContainerDetails
        public JsonResult TotalContainerDetails(DateTime fromdate, DateTime todate)
        {
            string fdate = ""; string tdate = ""; int sdptid = 1;
            if (fromdate == null)
            {
                fromdate = DateTime.Now.Date;
                fdate = Convert.ToString(fromdate);
            }
            else
            {
                string infdate = Convert.ToString(fromdate);
                var in_date = infdate.Split(' ');
                var in_date1 = in_date[0].Split('/');
                fdate = Convert.ToString(in_date1[2] + "-" + in_date1[1] + "-" + in_date1[0]);
            }
            if (todate == null)
            {
                todate = DateTime.Now.Date;
                tdate = Convert.ToString(todate);
            }
            else
            {
                string intdate = Convert.ToString(todate);

                var in_date1 = intdate.Split(' ');
                var in_date2 = in_date1[0].Split('/');
                tdate = Convert.ToString(in_date2[2] + "-" + in_date2[1] + "-" + in_date2[0]);

            }


            var result = context.Database.SqlQuery<PR_EXPORT_LOADVEHICLEGATEOUT_DETAILS_Result>("EXEC PR_EXPORT_LOADVEHICLEGATEOUT_DETAILS @PFDT='" + fdate + "',@PTDT='" + tdate + "',@PSDPTID=2").ToList();

            foreach (var rslt in result)
            {
                if ((rslt.Sno == 3) && (rslt.Descriptn == "EXPORT - GATEOUT"))
                {

                    @ViewBag.Total20 = rslt.c_20;
                    @ViewBag.Total40 = rslt.c_40;
                    @ViewBag.Total45 = rslt.c_45;
                    @ViewBag.TotalTues = rslt.c_tues;

                    Session["EGO20"] = rslt.c_20;
                    Session["EGO40"] = rslt.c_40;
                    Session["EGO45"] = rslt.c_45;
                    Session["EGOTTU"] = rslt.c_tues;

                }

            }

            return Json(result, JsonRequestBehavior.AllowGet);

        }
        #endregion

        #region Edit Page
        [Authorize(Roles = "ExportGateOutEdit")]
        public void Edit(int id)
        {
            Response.Redirect("/ExportGateOut/Form/" + id);
        }
        #endregion

        #region FORM 
        [Authorize(Roles = "ExportGateOutCreate")]
        public ActionResult Form(int? id = 0)
        {
            if (Convert.ToInt32(Session["compyid"]) == 0) { return RedirectToAction("Login", "Account"); }
            GateOutDetail tab = new GateOutDetail();
            // VW_EXPORT_GATEOUT_MOD_ASSGN tab = new VW_EXPORT_GATEOUT_MOD_ASSGN();
            tab.GODID = 0;
            if (tab.GODID == 0)
            {
                tab.GODATE = DateTime.Now.Date;
                tab.GOTIME = DateTime.Now;
            }

            if (id != 0)
               
            
            //ViewBag.GIDID = new SelectList("");
           
            //-----------------------------Transport type-----------
          
            //end


            //-----------------------------CHA type-----------
           
            //end


            if (id != 0)//Edit Mode
            {

                //var query = context.Database.SqlQuery<VW_EXPORT_GATEOUT_MOD_ASSGN>("select * from VW_EXPORT_GATEOUT_MOD_ASSGN where GODID=" + id).ToList();
                tab = context.gateoutdetail.Find(id);

                 var query = context.Database.SqlQuery<VW_EXPORT_GATEOUT_CONTAINER_CBX_ASSGN>("select * from VW_EXPORT_GATEOUT_CONTAINER_CBX_ASSGN where GODID=" + tab.GODID).ToList();
                    ViewBag.FVTDNO = "";
                    ViewBag.CONTNRNO = "";
                    //var query = context.Database.SqlQuery<string>("select CONTNRNO from GATEINDETAIL where GIDID=" + tab.GIDID).ToList();
                    if (query.Count > 0)
                    {
                        ViewBag.FVTDNO = query[0].ToString();
                        ViewBag.CONTNRNO = query[1].ToString();
                    }
                    
                             

            }
            return View(tab);
        }
        #endregion

        #region  Insert/Modify data
        /// <summary>
        /// AJAX save - returns JSON with GODID for use with GetGateOutSpResponse popup
        /// </summary>
        [HttpPost]
        public JsonResult SaveDataJson(GateOutDetail tab)
        {
            try
            {
                using (var trans = context.Database.BeginTransaction())
                {
                    savedataCore(tab, trans);
                    trans.Commit();
                    return Json(new { success = true, godid = tab.GODID, message = "Data saved successfully." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, godid = 0, message = ex.Message });
            }
        }

        /// <summary>
        /// Returns PR_IBTRACKING_GATEOUT_AUTOMATE SP response in IB Tracking JSON format
        /// </summary>
        [HttpGet]
        public JsonResult GetGateOutSpResponse(int godid)
        {
            try
            {
                var spRow = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                var connStr = ConfigurationManager.ConnectionStrings["SCFSERP"].ConnectionString;
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("PR_IBTRACKING_GATEOUT_AUTOMATE", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@GODID", godid);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    var val = reader.GetValue(i);
                                    spRow[reader.GetName(i)] = val == DBNull.Value ? null : val;
                                }
                            }
                        }
                    }
                }

                // Map SP columns to IB Tracking JSON format (column names from PR_IBTRACKING_GATEOUT_AUTOMATE)
                var json = new Dictionary<string, object>
                {
                    ["ContainerNumber"] = GetVal(spRow, "CONTNRNO", "ContainerNumber", "CONTAINERNO"),
                    ["ContainerSize"] = GetVal(spRow, "CONTNRSDESC", "ContainerSize", "SIZE"),
                    ["ContainerStatus"] = GetVal(spRow, "ContainerStatus", "CONTNRSTATUS"),
                    ["LadenStatus"] = GetVal(spRow, "LadenStatus", "LADENSTATUS"),
                    ["TrailerRegistrationNumber"] = GetVal(spRow, "VHLNO", "TrailerRegistrationNumber"),
                    ["DriverLicenceNumber"] = GetVal(spRow, "DriverLicenceNumber", "DRVLICNO"),
                    ["DriverName"] = GetVal(spRow, "DriverName", "GDRVNAME", "DRVNAME"),
                    ["TerminalHandled"] = GetVal(spRow, "GPPTYPEDESC", "TerminalHandled", "TERMINAL", "CFSNAME"),
                    ["EIRF13Number"] = GetVal(spRow, "EIRF13Number", "EIRF13NO"),
                    ["EGMNo"] = GetVal(spRow, "EGMNo", "GOEGMNO"),
                    ["CustomsSealNo"] = GetVal(spRow, "CustomsSealNo", "SSEALNO", "CSEALNO"),
                    ["LinerSealNo"] = GetVal(spRow, "LinerSealNo", "LSEALNO"),
                    ["GateOutPassNumber"] = GetVal(spRow, "GODNO", "GateOutPassNumber"),
                    ["ChennaiPortPassNumber"] = GetVal(spRow, "ChennaiPortPassNumber", "CHNPORTPASSNO"),
                    ["CFSID"] = GetVal(spRow, "CFSID", "COMPYID"),
                    ["SecrateKey"] = GetVal(spRow, "SecrateKey", "SECRATEKEY"),
                    ["Gate"] = GetVal(spRow, "GATE", "Gate", "GATETYPE") ?? "OUT",
                    ["CHAOrConsolidator"] = GetVal(spRow, "CHASNAME", "CHAOrConsolidator", "CHANAME"),
                    ["Exporter"] = GetVal(spRow, "EXPRTNAME", "Exporter", "IMPRTNAME"),
                    ["ShippingBillNumbers"] = GetVal(spRow, "SBILLNO", "ShippingBillNumbers", "SBILNO"),
                    ["ShippingBillDates"] = GetVal(spRow, "SBILLDATE", "ShippingBillDates", "SBILDATE"),
                    ["ShippingBillCount"] = GetVal(spRow, "ShippingBillCount", "SBILCOUNT"),
                    ["GateOutDateTime"] = FormatGateOutDateTime(spRow)
                };

                return Json(json, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Checks if IBTRACKINGREFNO is already set for the given GODID
        /// </summary>
        [HttpGet]
        public JsonResult CheckIbTrackingRefNo(int godid)
        {
            try
            {
                var refNo = context.Database.SqlQuery<string>(
                    "SELECT ISNULL(CAST(IBTRACKINGREFNO AS NVARCHAR(50)), '') FROM GATEOUTDETAIL WHERE GODID = @p0",
                    godid).FirstOrDefault();
                var alreadyExists = !string.IsNullOrWhiteSpace(refNo) && refNo.Trim() != "0";
                return Json(new { alreadyExists = alreadyExists, ibTrackingRefNo = refNo ?? "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { alreadyExists = false, ibTrackingRefNo = "", error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Sends the gate out JSON to Chennai Port IB Tracking API, then updates IBTRACKINGREFNO with slno from response
        /// Skips API call if IBTRACKINGREFNO is already set
        /// </summary>
        [HttpPost]
        public JsonResult SendToChennaiApi()
        {
            try
            {
                string jsonPayload = Request.Form["payload"] ?? Request["payload"];
                if (string.IsNullOrWhiteSpace(jsonPayload))
                {
                    Request.InputStream.Position = 0;
                    using (var reader = new StreamReader(Request.InputStream))
                    {
                        jsonPayload = reader.ReadToEnd();
                    }
                }
                int godid = 0;
                int.TryParse(Request.Form["godid"] ?? Request["godid"] ?? Request.QueryString["godid"], out godid);
                if (string.IsNullOrWhiteSpace(jsonPayload))
                {
                    return Json(new { success = false, message = "No payload to send." });
                }

                // Check if IBTRACKINGREFNO already exists - skip API call if data is already there
                var existingRef = context.Database.SqlQuery<string>(
                    "SELECT ISNULL(CAST(IBTRACKINGREFNO AS NVARCHAR(50)), '') FROM GATEOUTDETAIL WHERE GODID = @p0",
                    godid).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(existingRef) && existingRef.Trim() != "0")
                {
                    return Json(new { success = true, alreadyExists = true, message = "Data is already in the database.", ibTrackingRefNo = existingRef.Trim(), slno = (int?)null });
                }
                var apiUrl = ConfigurationManager.AppSettings["ChennaiApiTransactionUrl"] ?? "https://chnport.ibtrack.in/ChennaiApiService/Transaction";
                var request = (HttpWebRequest)WebRequest.Create(apiUrl);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";
                var bytes = Encoding.UTF8.GetBytes(jsonPayload);
                request.ContentLength = bytes.Length;
                using (var stream = request.GetRequestStream())
                {
                    stream.Write(bytes, 0, bytes.Length);
                }
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    using (var reader = new StreamReader(response.GetResponseStream()))
                    {
                        var responseText = reader.ReadToEnd();
                        var slno = ExtractSlnoFromResponse(responseText);
                        if (slno.HasValue && godid > 0)
                        {
                            context.Database.ExecuteSqlCommand("UPDATE GATEOUTDETAIL SET IBTRACKINGREFNO = @p0 WHERE GODID = @p1", slno.Value.ToString(), godid);
                        }
                        return Json(new { success = response.StatusCode == HttpStatusCode.OK, message = responseText, slno = slno, alreadyExists = false, statusCode = (int)response.StatusCode });
                    }
                }
            }
            catch (WebException ex)
            {
                var msg = ex.Message;
                if (ex.Response is HttpWebResponse errResp)
                {
                    var stream = errResp.GetResponseStream();
                    if (stream != null)
                    {
                        using (var reader = new StreamReader(stream))
                        {
                            msg = reader.ReadToEnd();
                        }
                    }
                    else
                    {
                        msg = $"{(int)errResp.StatusCode} {errResp.StatusDescription}";
                    }
                }
                return Json(new { success = false, message = msg });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private static int? ExtractSlnoFromResponse(string responseText)
        {
            if (string.IsNullOrWhiteSpace(responseText)) return null;
            try
            {
                var token = JToken.Parse(responseText);
                var slnoToken = token.SelectToken("slno") ?? token.SelectToken("Slno") ?? (token is JArray arr && arr.Count > 0 ? arr[0]["slno"] ?? arr[0]["Slno"] : null);
                if (slnoToken != null)
                {
                    return slnoToken.Type == JTokenType.Integer ? (int)slnoToken : int.Parse(slnoToken.ToString());
                }
            }
            catch { }
            return null;
        }

        private static object GetVal(Dictionary<string, object> row, params string[] keys)
        {
            foreach (var k in keys)
            {
                if (row.TryGetValue(k, out var v) && v != null && v != DBNull.Value && !string.IsNullOrWhiteSpace(v.ToString()))
                    return v;
            }
            return null;
        }

        private static string FormatGateOutDateTime(Dictionary<string, object> row)
        {
            // SP returns GOTIME as full datetime (e.g. 2026-02-14 18:52:03.000)
            var dt = GetVal(row, "GOTIME", "GateOutDateTime", "GODATETIME");
            if (dt is DateTime d) return d.ToString("yyyy-MM-ddTHH:mm:ss");
            if (dt != null && DateTime.TryParse(dt.ToString(), out var parsed)) return parsed.ToString("yyyy-MM-ddTHH:mm:ss");
            var dateVal = GetVal(row, "GODATE");
            var timeVal = GetVal(row, "GOTIME");
            if (dateVal != null)
            {
                var parsedDate = dateVal is DateTime dd ? dd : DateTime.TryParse(dateVal.ToString(), out var dx) ? dx : (DateTime?)null;
                var t = timeVal is DateTime tt ? tt : timeVal != null && DateTime.TryParse(timeVal.ToString(), out var tx) ? tx : (DateTime?)null;
                if (parsedDate.HasValue)
                {
                    var combined = t.HasValue ? parsedDate.Value.Date.Add(t.Value.TimeOfDay) : parsedDate.Value;
                    return combined.ToString("yyyy-MM-ddTHH:mm:ss");
                }
            }
            return null;
        }

        private void savedataCore(GateOutDetail tab, System.Data.Entity.DbContextTransaction trans)
        {
            tab.COMPYID = Convert.ToInt32(Session["compyid"]);
            tab.SDPTID = 2;
            tab.REGSTRID = 1;
            tab.TRANDID = 0;
            tab.GOOTYPE = 0; tab.GOCTYPE = 0; tab.GOTTYPE = 0;

            string indate = Convert.ToString(tab.GODATE);
            if (indate != null || indate != "")
            {
                tab.GODATE = Convert.ToDateTime(indate).Date;
            }
            else { tab.GODATE = DateTime.Now.Date; }

            string intime = Convert.ToString(tab.GOTIME);
            if ((intime != null || intime != "") && ((indate != null || indate != "")))
            {
                if ((intime.Contains(' ')) && (indate.Contains(' ')))
                {
                    var in_time = intime.Split(' ');
                    var in_date = indate.Split(' ');
                    if ((in_time[1].Contains(':')) && (in_date[0].Contains('/')))
                    {
                        var in_time1 = in_time[1].Split(':');
                        var in_date1 = in_date[0].Split('/');
                        string in_datetime = in_date1[2] + "-" + in_date1[1] + "-" + in_date1[0] + "  " + in_time1[0] + ":" + in_time1[1] + ":" + in_time1[2];
                        tab.GOTIME = Convert.ToDateTime(in_datetime);
                    }
                    else { tab.GOTIME = DateTime.Now; }
                }
                else
                {
                    var in_time = intime;
                    var in_date = indate;
                    if ((in_time.Contains(':')) && (in_date.Contains('/')))
                    {
                        var in_time1 = in_time.Split(':');
                        var in_date1 = in_date.Split('/');
                        string in_datetime = in_date1[2] + "-" + in_date1[1] + "-" + in_date1[0] + "  " + in_time1[0] + ":" + in_time1[1] + ":" + in_time1[2];
                        tab.GOTIME = Convert.ToDateTime(in_datetime);
                    }
                    else { tab.GOTIME = DateTime.Now; }
                }
            }
            else { tab.GOTIME = DateTime.Now; }

            tab.LMUSRID = Session["CUSRID"].ToString();
            tab.PRCSDATE = DateTime.Now;
            tab.EHIDATE = DateTime.Now;
            tab.EHITIME = DateTime.Now;

            if ((tab.GODID).ToString() != "0")
            {
                context.Entry(tab).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();
            }
            else
            {
                tab.CUSRID = Session["CUSRID"].ToString();
                tab.GONO = Convert.ToInt32(Autonumber.autonum("GateOutDetail", "GONO", "COMPYID=" + Convert.ToInt32(Session["compyid"]) + " and SDPTID=2").ToString());
                int ano = tab.GONO;
                string prfx = string.Format("{0:D5}", ano);
                tab.GODNO = prfx.ToString();
                context.gateoutdetail.Add(tab);
                context.SaveChanges();
            }
        }

        public void savedata(GateOutDetail tab)
        {
            try
            {
                using (var trans = context.Database.BeginTransaction())
                {
                    savedataCore(tab, trans);
                    trans.Commit();
                    Response.Redirect("Index");
                }
            }
            catch (Exception ex)
            {
                var em = ex.Message;
                Response.Redirect("/Error/AccessDenied");
            }
        }
        #endregion

        #region Getdetails from  vt
        public JsonResult GetVehicleDetails(int id)
        {
            //var query = context.Database.SqlQuery<VW_EXPORT_GATEOUT_CONTAINER_CBX_CHNG_ASSGN>("select * from VW_EXPORT_GATEOUT_CONTAINER_CBX_CHNG_ASSGN where GIDID=" + id).ToList();
            var query = context.Database.SqlQuery<VW_EXPORT_GATEOUT_CONTAINER_CBX_CHNG_ASSGN>("select * from VW_EXPORT_GATEOUT_CONTAINER_CBX_CHNG_ASSGN where VTNO=" + id).ToList();
            return Json(query, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Detail(int id)
        {
            var query = context.Database.SqlQuery<VW_EXPORT_GATEOUT_CONTAINER_CBX_CHNG_ASSGN>("select * from VW_EXPORT_GATEOUT_CONTAINER_CBX_CHNG_ASSGN where GIDID=" + id).ToList();
            return Json(query, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DetailEdit(int id)
        {
            var query = context.Database.SqlQuery<VW_EXPORT_GATEOUT_MOD_ASSGN>("select * from VW_EXPORT_GATEOUT_MOD_ASSGN where GIDID=" + id).ToList();
            return Json(query, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region VtMaxDate
        public JsonResult VtMaxDate(string id)
        {
            int GIDID = 0;

            if (id != "" || id != null)
            {
                GIDID = Convert.ToInt32(id);
            }

            var data = (from q in context.vehicleticketdetail
                        where q.GIDID == GIDID && q.SDPTID == 2
                        group q by q.VTDATE into g
                        select new { VTDATE = g.Max(t => t.VTDATE) }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region PrintView
        [Authorize(Roles = "ExportGateOutPrint")]
        public void PrintView(int? id = 0)
        {
            String constring = ConfigurationManager.ConnectionStrings["SCFSERP"].ConnectionString;
            SqlConnectionStringBuilder stringbuilder = new SqlConnectionStringBuilder(constring);
            //  ........delete TMPRPT...//
            context.Database.ExecuteSqlCommand("DELETE FROM TMPRPT_IDS WHERE KUSRID='" + Session["CUSRID"] + "'");
            var TMPRPT_IDS = TMP_InsertPrint.InsertToTMP("TMPRPT_IDS", "EXPORTGATEOUT", Convert.ToInt32(id), Session["CUSRID"].ToString());
            if (TMPRPT_IDS == "Successfully Added")
            {
                ReportDocument cryRpt = new ReportDocument();
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;

                cryRpt.Load(ConfigurationManager.AppSettings["Reporturl"] + "Export_GateOut.RPT");
                //cryRpt.Load("D:\\CFSReports\\Export_GateOut.RPT");

                cryRpt.RecordSelectionFormula = "{VW_EXPORT_GATE_Out_PRINT_ASSGN.KUSRID} = '" + Session["CUSRID"].ToString() + "' AND {VW_EXPORT_GATE_Out_PRINT_ASSGN.GODID} = " + id;

                crConnectionInfo.ServerName = stringbuilder.DataSource;
                crConnectionInfo.DatabaseName = stringbuilder.InitialCatalog;
                crConnectionInfo.UserID = stringbuilder.UserID;// "ftec";
                crConnectionInfo.Password = stringbuilder.Password; //"ftec";

                CrTables = cryRpt.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }


                cryRpt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "");
                cryRpt.Dispose();
                cryRpt.Close();
                GC.Collect();
                stringbuilder.Clear();
            }

        }
        #endregion

        #region delete
        [Authorize(Roles = "ExportGateOutDelete")]
        public void Del()
        {
            String id = Request.Form.Get("id");
            String fld = Request.Form.Get("fld");
            var param = id.Split(';');
            String temp = Delete_fun.delete_check1(fld, param[1]);

            if (temp.Equals("PROCEED"))
            {
                GateOutDetail gateoutdetail = context.gateoutdetail.Find(Convert.ToInt32(param[0]));
                context.gateoutdetail.Remove(gateoutdetail);
                context.SaveChanges();
                Response.Write("Deleted successfully...");
            }
            else
                Response.Write(temp);
        }
        #endregion
    }
}