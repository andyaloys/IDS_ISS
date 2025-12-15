using System;
using System.Data;
using System.Dynamic;
using System.Net;
using System.Linq;
using Contracts;
using DMFASEntities;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
//using ServiceStack.Script;

namespace Services
{
    public class RawDataService : IRawDataService
    {
        private DataContext dataContext;
        private DMFASContext dmfasContext;
        public RawDataService(DataContext dataContext, DMFASContext dmfasContext)
        {
            this.dataContext = dataContext;
            this.dmfasContext = dmfasContext;

        }

        public APIResponse GetListBluebook(string userName)
        {
            var bb = dataContext.BlueBook.Where(i => i.Revisi == 0).OrderByDescending(i => i.Tahun);
            return new APIResponse(Convert.ToInt32(HttpStatusCode.OK), "Data berhasil ditarik.", "1.0", bb);
        }

        public APIResponse GetRawData(string userName, string filter, Guid id)
        {
            RawData rawData = new RawData();

            if (filter == null) filter = "";
            filter = filter.ToLower();
            //rawData.Project = (IEnumerable<ProjectResponse>)dataContext.VwPerkembanganProject_1.Where(i => Convert.ToDouble(i.Tahun) >= yearfrom && Convert.ToDouble(i.Tahun) <= yearto).Select(x => new { x.IdProject, x.ProjectName, x.EA }).ToList();

            string projectlist = "SELECT DISTINCT EA, ProjectName, IdProject, KdProject FROM [iss].[VwPerkembanganProject_1] WHERE IdBlueBook = '" + id + "'";
            rawData.Project = dataContext.VwPerkembanganProject_1.FromSqlRaw(projectlist).Select(x => new ProjectResponse { IdProject = x.IdProject, ProjectName = x.ProjectName, EA = x.EA, KdProject = x.KdProject }).OrderBy(x => x.ProjectName);

            List<Guid> listproject = new List<Guid>();
            List<ProjectResponse> listprores = new List<ProjectResponse>();
            //string parentsql = "SELECT DISTINCT a.IdParent FROM [iss].[VwProjectHistory] a INNER JOIN iss.BlueBook_Project b ON a.IdParent = b.IdProject INNER JOIN iss.BlueBook c ON b.IdBlueBook = c.Id LEFT JOIN iss.VwProjectEA d ON a.IdParent = d.IdProject WHERE (c.Id = '" + id + "' OR c.IdParent = '"+ id +"' ) AND  (LOWER(KLName) LIKE '%" + filter + "%' OR LOWER(ParentName) LIKE '%" + filter + "%' )";
            string parentsql = "SELECT DISTINCT a.IdParent FROM [iss].[Project_History] a WHERE a.IdParent IN (SELECT DISTINCT a.IdProject FROM [iss].[VwProjectHistory] a INNER JOIN iss.BlueBook_Project b ON a.IdParent = b.IdProject INNER JOIN iss.BlueBook c ON b.IdBlueBook = c.Id LEFT JOIN iss.VwProjectEA d ON a.IdParent = d.IdProject WHERE ( c.Id = '" + id + "' OR c.IdParent = '" + id + "' ) ) UNION ALL SELECT DISTINCT a.IdParent FROM [iss].[VwProjectHistory] a INNER JOIN iss.BlueBook_Project b ON a.IdParent = b.IdProject INNER JOIN iss.BlueBook c ON b.IdBlueBook = c.Id LEFT JOIN iss.VwProjectEA d ON a.IdParent = d.IdProject WHERE ( c.Id = '" + id + "' OR c.IdParent = '" + id + "' ) ";
            var parent = dataContext.ProjectHistory.FromSqlRaw(parentsql).Select(x => new ParentResponse { IdParent = x.IdParent }).OrderBy(x => x.IdParent).Distinct();

            var childtes = dataContext.VwProjectHistory.Select(i => i.IdProject).ToList();

            foreach (var item in parent)
            {
                listproject.Add(item.IdParent ?? new Guid());
                var child = dataContext.VwProjectHistory.Where(i => i.IdParent == item.IdParent && i.Childname.Contains(filter)).Select(i => i.IdProject);
                foreach (var item1 in child)
                {
                    listproject.Add(item1.Value);
                }
            }
            var uniqlist = listproject.Distinct().ToList();
            var exlist = rawData.Project.OrderBy(i => i.ProjectName).Select(i => i.IdProject).Except(uniqlist);
            var newlist = uniqlist.Concat(exlist);
            var newquery = from a in dataContext.VwProject
                           let z = dataContext.VwPerkembanganProject_1_Ext.Where(x => x.IdProject == a.Id).FirstOrDefault()
                           //join c in dataContext.VwPerkembanganProject_1_Ext on a.Id equals c.IdProject into join1
                           //from c in join1.DefaultIfEmpty()
                           select new { id = a.Id, nama = a.Name, ea = a.KLName, kdproject = a.KdProject, tahapan = z.NamaTahapan, aktivitas = z.NamaAktivitas };
            var filteredproject = newquery.Where(x => x.nama.ToLower().Contains(filter) || x.ea.ToLower().Contains(filter) || x.kdproject.ToLower().Contains(filter) || x.tahapan.ToLower().Contains(filter) || x.aktivitas.ToLower().Contains(filter)).Select(x => x.id).Distinct();
            //File.WriteAllLines("filtered.txt", filteredproject.Select(i => i.ToString()));

            List<Guid> duplicates = newlist.Intersect(filteredproject).ToList();


            foreach (var item in duplicates)
            {
                try
                {
                    string sqlproject = "SELECT Name ProjectName, KdProject, b.KLName EA FROM iss.Project a LEFT JOIN iss.VwProjectEA b ON a.Id = b.IdProject WHERE b.IdProject = '" + item + "'";
                    var selproject = dataContext.VwPerkembanganProject_1.FromSqlRaw(sqlproject).Select(x => new ProjectResponse { ProjectName = x.ProjectName, KdProject = x.KdProject, EA = x.EA });
                    ProjectResponse prores = new ProjectResponse();
                    prores.IdProject = item;
                    prores.ProjectName = selproject.First().ProjectName;
                    prores.EA = selproject.First().EA;
                    prores.KdProject = selproject.First().KdProject;
                    listprores.Add(prores);
                }
                catch(Exception ex)
                {
                    ProjectResponse prores = new ProjectResponse();
                    prores.IdProject = item;
                    prores.ProjectName = dataContext.Project.Where(i => i.Id == item).Select(i => i.Name).FirstOrDefault();
                    prores.EA = null;
                    prores.KdProject = prores.ProjectName = dataContext.Project.Where(i => i.Id == item).Select(i => i.KdProject).FirstOrDefault();
                    listprores.Add(prores);
                }
            }

            var bluebook = dataContext.BlueBook.Where(i => i.Id == id || i.IdParent == id).OrderBy(i => i.Revisi).Select(i => i.Name).ToList();
            var greenbook = dataContext.GreenBook.Where(i => i.IdBlueBook == id).OrderBy(i => i.Revisi).OrderBy(i => i.Tahun).Select(i => i.Name).ToList();
            var dk = dataContext.VwPerkembanganProject_1.Where(i => i.IdBlueBook == id && i.TabelId == 3)
                                                                 .Select(i => i.Remark + " " + i.Tahun.ToString())
                                                                 .Distinct()
                                                                 .ToList();
            var psp = dataContext.VwPerkembanganProject_1.Where(i => i.IdBlueBook == id && i.TabelId == 4)
                                                                 .Select(i => i.Remark + " " + i.Tahun.ToString())
                                                                 .Distinct()
                                                                 .ToList();
            List<string> list = new List<string>();
            foreach (var item in dk)
            {
                list.Add(item.ToString());
            }
            //var daftarkegiatan = dataContext.DaftarKegiatan.Where(i => Convert.ToDouble(i.tahu

            rawData.Filter = bluebook.Concat(greenbook).Concat(dk).Concat(psp).ToList();

            var y = new List<dynamic>();
            int i = 1;
            var data = dataContext.VwPerkembanganProject_1.ToList();
           
            //foreach (var item in rawData.Project.Distinct().OrderBy(i => i.ProjectName))
            foreach (var item in listprores)
                {
                //dynamic o = new ExpandoObject();
                JObject o = new JObject();
                o["No"] = i++;
                //string sqlproject = "SELECT Name ProjectName, KdProject, b.KLName EA FROM iss.Project a LEFT JOIN iss.VwProjectEA b ON a.Id = b.IdProject WHERE a.Id = '" + item +"'";
                //var selproject = dataContext.VwPerkembanganProject_1.FromSqlRaw(sqlproject).Select(x => new ProjectResponse { ProjectName = x.ProjectName, KdProject = x.KdProject, EA = x.EA });
                o["EA"] = item.EA;
                o["IdProject"] = item.ProjectName;
                o["KdProject"] = item.KdProject;
                if (dataContext.ProjectHistory.Where(x => x.IdParent == item.IdProject).Count() > 0)
                {
                    o["Parent_Child"] = "Parent";
                }
                else if (dataContext.ProjectHistory.Where(x => x.IdProject == item.IdProject).Count() > 0)
                {
                    o["Parent_Child"] = "Child";
                }
                else
                {
                    o["Parent_Child"] = "";
                }
                foreach (var item1 in rawData.Filter)
                {
                    var rawdata = data.Select(i => i.Pinjaman).FirstOrDefault();
                    if (item1.StartsWith("DKPDN"))
                    {
                        rawdata = data.Where(i => i.IdProject == item.IdProject && i.Nama == item1).Select(i => i.Pinjaman).FirstOrDefault();
                    }
                    else if (item1.StartsWith("DK"))
                    {
                        rawdata = data.Where(i => i.IdProject == item.IdProject && i.Remark + " " + i.Tahun == item1).Select(i => i.Pinjaman).FirstOrDefault();
                    }
                    else
                    {
                        rawdata = data.Where(i => i.IdProject == item.IdProject && i.Nama == item1).Select(i => i.Pinjaman).FirstOrDefault();
                    }
                    if (rawdata > 0)
                    {
                        o[item1] = rawdata;
                    }
                    else
                    {
                        o[item1] = 0;
                    }
                }
                var ext = dataContext.VwPerkembanganProject_1_Ext.Where(i => i.IdProject == item.IdProject).FirstOrDefault();
                if (ext != null)
                {
                    o["Tahapan"] = ext.NamaTahapan;
                    o["Aktivitas"] = ext.NamaAktivitas;
                    o["Remark Aktivitas"] = ext.Remark;
                }
                else
                {
                    o["Tahapan"] = null;
                    o["Aktivitas"] = null;
                    o["Remark Aktivitas"] = null;
                }
                var loan = dataContext.ProjectLoan.Where(i => i.IdProject == item.IdProject).ToList();

                JArray loanidObj = new JArray();
                JArray registerObj = new JArray();
                JArray lenderObj = new JArray();
                JArray dsignedObj = new JArray();
                JArray loanamtObj = new JArray();
                JArray statusObj = new JArray();
                JArray curObj = new JArray();
                JArray drawlimObj = new JArray();
                JArray disbObj = new JArray();

                if (loan.Count() > 0)
                {
                    foreach (var arr in loan)
                    {
                        //loanidObj.Add(arr.LoanId);
                        var loandmfass = dmfasContext.VW_PROJECTLOAN_ISS.Where(i => i.LOANID == arr.LoanId).FirstOrDefault();
                        //foreach (var arr1 in loandmfass)
                        //{
                        loanidObj.Add(new JObject() { new JProperty("Loan ID", loandmfass.LOANID) });
                        registerObj.Add(new JObject() { new JProperty("Register", loandmfass.REGISTER) });
                        lenderObj.Add(new JObject() { new JProperty("Lender", loandmfass.CREDITOR_NAME) });
                        dsignedObj.Add(new JObject() { new JProperty("DSigned", loandmfass.DATE_SIGNED) });
                        loanamtObj.Add(new JObject() { new JProperty("LoanAmt", loandmfass.AMT) });
                        statusObj.Add(new JObject() { new JProperty("StatusLA", loandmfass.STATUS) });
                        curObj.Add(new JObject() { new JProperty("Cur", loandmfass.CU_BASE) });
                        drawlimObj.Add(new JObject() { new JProperty("DDrawLim", loandmfass.DATE_DRAWING_LIMIT) });
                        disbObj.Add(new JObject() { new JProperty("Disb", loandmfass.AMTDSB) });
                        //loanidObj.Add(arr1.LOAN_ID);
                        //lenderObj.Add(arr1.CREDITOR_NAME);
                        //dsignedObj.Add(arr1.DATE_SIGNED);
                        //loanamtObj.Add(arr1.LOAN_AMOUNT);
                        //statusObj.Add(arr1.STATUS);
                        //curObj.Add(arr1.LOAN_BASE_CURRENCY);
                        //}

                    }
                    o["Loan ID"] = loanidObj;
                    o["Register"] = registerObj;
                    o["Lender"] = lenderObj;
                    o["DSigned"] = dsignedObj;
                    o["LoanAmt"] = loanamtObj;
                    o["StatusLA"] = statusObj;
                    o["Cur"] = curObj;
                    o["DDrawLim"] = drawlimObj;
                    o["Disb"] = disbObj;

                    //var loandmfas = dmfasContext.LOAN_TRANCHES.Where(i => i.LOAN_ID == loan.FirstOrDefault().LoanId).FirstOrDefault();
                    //o["Loan ID"] = loan.LoanId;
                    //o["Lender"] = loandmfas.CREDITOR_NAME;
                    //o["DSigned"] = loandmfas.DATE_SIGNED;
                    //o["LoanAmt"] = loandmfas.LOAN_AMOUNT;
                    //o["StatusLA"] = loandmfas.STATUS;
                    //o["Cur"] = loandmfas.LOAN_BASE_CURRENCY;

                    //o["DDigned"] = dmfas
                }
                else
                {
                    string lender = "";
                    string register = "";
                    string loanid = "";
                    string dsigned = "";
                    string loanamt = "";
                    string statusla = "";
                    string cur = "";
                    try
                    {
                        var tes = dataContext.VwProjectDana.FromSqlRaw("SELECT TOP 10 NamaLender FROM iss.VwProjectDana WHERE IdProject = '" + item.IdProject + "' AND NamaLender IS NOT NULL ORDER BY TabelId DESC").Select(x => new LenderResponse { Lender = x.NamaLender }).Distinct().First();

                        lenderObj.Add(new JObject() { new JProperty("Lender", tes.Lender) });
                        registerObj.Add(new JObject() { new JProperty("Register", null) });
                        loanidObj.Add(new JObject() { new JProperty("Loan ID", null) });
                        dsignedObj.Add(new JObject() { new JProperty("DSigned", null) });
                        loanamtObj.Add(new JObject() { new JProperty("LoanAmt", null) });
                        statusObj.Add(new JObject() { new JProperty("StatusLA", null) });
                        curObj.Add(new JObject() { new JProperty("Cur", null) });
                        drawlimObj.Add(new JObject() { new JProperty("DDrawLim", null) });
                        disbObj.Add(new JObject() { new JProperty("Disb", null) });
                        //lender = dataContext.VwProjectDana.Where(i => i.IdProject == item.IdProject).OrderByDescending(i => i.TabelId).Select(i => i.NamaLender).FirstOrDefault().ToString() ?? "";

                    }
                    catch
                    {
                        lender = "";

                        lenderObj.Add(new JObject() { new JProperty("Lender", lender) });
                        registerObj.Add(new JObject() { new JProperty("Register", null) });
                        loanidObj.Add(new JObject() { new JProperty("Loan ID", null) });
                        dsignedObj.Add(new JObject() { new JProperty("DSigned", null) });
                        loanamtObj.Add(new JObject() { new JProperty("LoanAmt", null) });
                        statusObj.Add(new JObject() { new JProperty("StatusLA", null) });
                        curObj.Add(new JObject() { new JProperty("Cur", null) });
                        drawlimObj.Add(new JObject() { new JProperty("DDrawLim", null) });
                        disbObj.Add(new JObject() { new JProperty("Disb", null) });
                    }
                    o["Loan ID"] = loanidObj;
                    o["Register"] = registerObj;
                    o["Lender"] = lenderObj;
                    o["DSigned"] = dsignedObj ;
                    o["LoanAmt"] = loanamtObj ;
                    o["StatusLA"] = statusObj ;
                    o["Cur"] = curObj;
                    o["DDrawLim"] = drawlimObj;
                    o["Disb"] = disbObj;
                }
                y.Add(o);
            }

            rawData.ResultData = y.Distinct().ToList();
            return new APIResponse(Convert.ToInt32(HttpStatusCode.OK), "Data berhasil ditarik.", "1.0", rawData);
        }
    }
}

