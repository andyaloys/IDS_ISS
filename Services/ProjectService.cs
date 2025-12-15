using System.Globalization;
using Contracts;
using DevExpress.XtraReports.UI;
//using ServiceStack.Script;
using DMFASEntities;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Entities.Reports;
using Microsoft.EntityFrameworkCore;

namespace Services
{
    public class ProjectService : IProjectService
    {
        private DataContext dataContext;
        private DMFASContext dmfasContext;
        public ProjectService(DataContext dataContext, DMFASContext dmfasContext)
        //public ProjectService(DataContext dataContext)
        {
            this.dataContext = dataContext;
            this.dmfasContext = dmfasContext;
        }

        public async Task<APISingleResponse<Project>> Create(string userName, Project entity, CancellationToken token)
        {
            var count = dataContext.Project.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "")).Count();
            if (count > 0) return new APISingleResponse<Project>(400, entity, "Data already existed");

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = userName;
            entity.ModifiedBy = userName;
            dataContext.Project.Add(entity);
            await dataContext.SaveChangesAsync(token);

            return new APISingleResponse<Project>(201, entity, ResponseMessage.Success);
        }

        public async Task<APISingleResponse<Project>> Delete(string userName, string id, CancellationToken token)
        {
            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Project>(404, null, ResponseMessage.NotFound);
            }

            var data = await dataContext.Project.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Project>(404, null, ResponseMessage.NotFound);
            dataContext.Project.Remove(data);
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Project>(200, data, ResponseMessage.Success);
        }

        public XtraReport GenerateReport(string userName, string id, CancellationToken token)
        {
            var IdProject = new Guid(id);
            var project = dataContext.Project.FirstOrDefault(a => a.Id == IdProject);
            if (project != null)
            {
                var executingAgency = dataContext.VwProjectEA.FirstOrDefault(a => a.IdProject == IdProject);
                var implementingAgencies = (from a in dataContext.VwProjectIA.Where(a => a.IdProject == IdProject && a.SatkerName != null)
                                            select new { a.SatkerName }).Select(x => x.SatkerName).ToList<string>();
                var lokasis = (from a in dataContext.VwProjectLokasi.Where(a => a.IdProject == IdProject)
                               select new
                               {
                                   LokasiName =
                                   (a.KotaName != null && a.ProvinsiName != null) ? a.KotaName + ", " + a.ProvinsiName :
                                   (a.KotaName != null && a.ProvinsiName == null) ? a.KotaName :
                                   (a.KotaName == null && a.ProvinsiName != null) ? a.ProvinsiName : "n/a"
                               }).Select(x => x.LokasiName).ToList<string>();
                var TARGET_TTD_LA = project.D_la != null ? project.D_la?.ToString("dd MMMM yyyy", CultureInfo.CreateSpecificCulture("id-Id")) : "n/a";

                XtraReport report = new RptProjectOverview();
                report.Parameters["NAMA_PROYEK"].Value = project.Name != null && project.Name.Length > 0 ? project.Name : "n/a";
                report.Parameters["TUJUAN_PROYEK"].Value = project.Goal != null && project.Goal.Length > 0 ? project.Goal : "n/a";
                report.Parameters["EA_PROYEK"].Value = executingAgency != null ? (executingAgency.KLName != null && executingAgency.KLName.Length > 0 ? executingAgency.KLName : "n/a".Length > 0 ? executingAgency.KLName : "n/a") : "n/a";
                report.Parameters["IA_PROYEK"].Value = implementingAgencies.Count() > 0 ? string.Join("\n", implementingAgencies) : "n/a";
                report.Parameters["RINCIAN_PROYEK"].Value = project.Scope != null && project.Scope.Length > 0 ? project.Scope : "n/a";
                report.Parameters["LOKASI"].Value = lokasis.Count() > 0 ? string.Join("\n", lokasis) : "n/a";
                report.Parameters["TARGET_TTD_LA"].Value = TARGET_TTD_LA;

                var reportTOP = report.Bands["DetailReportTOP"] as DetailReportBand;
                if (reportTOP != null)
                {
                    var reportPP = reportTOP.Bands["DetailReportPP"] as DetailReportBand;
                    if (reportPP != null) reportPP.DataSource = GetPOById(IdProject).OrderBy(x => x.Tipe).ThenBy(x => x.Revisi).ThenBy(x => x.Tahun).ThenBy(x => x.TglSurat);

                    var reportRP = reportTOP.Bands["DetailReportRP"] as DetailReportBand;
                    if (reportRP != null) reportRP.DataSource = GetPORencanaPenarikanById(IdProject);
                }

                var reportBOTTOM = report.Bands["DetailReportBOTTOM"] as DetailReportBand;
                if (reportBOTTOM != null)
                {
                    var reportAC = reportBOTTOM.Bands["DetailReportActivity"] as DetailReportBand;
                    if (reportAC != null) reportAC.DataSource = GetPOActivitiesById(IdProject);

                    var reportL = reportBOTTOM.Bands["DetailReportLoan"] as DetailReportBand;
                    if (reportL != null) reportL.DataSource = GetPOLoansById(IdProject);
                }

                return report;
            }
            return null;
        }

        private List<ProjectOverviewRP> GetPORencanaPenarikanById(Guid IdProject)
        {
            var projectDsbs = dataContext.ProjectDsb.Where(x => x.IdProject == IdProject).OrderBy(x => x.Tahun).ToList();
            var rencanaPenarikans = new List<ProjectOverviewRP>();
            if (projectDsbs.Count() > 0)
            {
                foreach (var projectDsb in projectDsbs)
                {
                    var rencanaPenarikan = new ProjectOverviewRP();
                    rencanaPenarikan.RPTahun = projectDsb.Tahun;
                    rencanaPenarikan.RPJumlah = projectDsb.Jumlah != null && projectDsb.Jumlah != 0 ? projectDsb.Jumlah?.ToString("N2") : "0.00";
                    rencanaPenarikans.Add(rencanaPenarikan);
                }
            }
            else
            {
                var rencanaPenarikan = new ProjectOverviewRP();
                rencanaPenarikan.RPTahun = "n/a";
                rencanaPenarikan.RPJumlah = "n/a";
                rencanaPenarikans.Add(rencanaPenarikan);
            }
            return rencanaPenarikans;
        }

        private List<ProjectOverviewAC> GetPOActivitiesById(Guid IdProject)
        {
            // Get Parent and Child Id Project
            var projectList = new List<VwProjectDana>();
            projectList.Add(new VwProjectDana() { IdProject = IdProject });
            var checkHistory = dataContext.ProjectHistory.Where(x => x.IdProject == IdProject).ToList();
            var isChild = checkHistory.Count() > 0 ? true : false;
            if (isChild)
            {
                // Get Parents Id Project
                var parentProjects = dataContext.ProjectHistory.Where(x => x.IdProject == IdProject).Select(x => x.IdParent).ToList();
                if (parentProjects.Count() > 0)
                {
                    foreach (var item in parentProjects)
                    {
                        if (item != null) projectList.Add(new VwProjectDana() { IdProject = item.Value });
                    }
                }
            }
            else
            {
                // Get Childs Id Project
                var childProjects = dataContext.ProjectHistory.Where(x => x.IdParent == IdProject).Select(x => x.IdProject).ToList();
                if (childProjects.Count() > 0)
                {
                    foreach (var item in childProjects)
                    {
                        if (item != null) projectList.Add(new VwProjectDana() { IdProject = item.Value });
                    }
                }
            }
            var queryList = projectList.Select(x => x.IdProject).ToList();

            var vwPACs = dataContext.VwProjectActivity.Where(x => queryList.Contains(x.IdProject))
                .OrderBy(x => x.IdProject).ThenByDescending(x => x.D_Aktivitas).ToList();
            var activities = new List<ProjectOverviewAC>();
            if (vwPACs.Count() > 0)
            {
               foreach (var vwPAC in vwPACs)
                {
                    var namaDK = "n/a";
                    var nomorDK = "";
                    var tglDK = "";
                    var nomorTglDK = "n/a";

                    var relatedDK = dataContext.DaftarKegiatanProject.FirstOrDefault(x => x.IdProject == vwPAC.IdProject);
                    if (relatedDK != null)
                    {
                        var DK = dataContext.DaftarKegiatan.FirstOrDefault(x => x.Id == relatedDK.IdDaftarKegiatan);
                        if (DK != null)
                        {
                            if (DK.NamaSurat != null && DK.NamaSurat.Length > 0) namaDK = DK.NamaSurat;
                            if (DK.NoSurat != null && DK.NoSurat.Length > 0) nomorDK = DK.NoSurat;
                            if (DK.TglSurat != null) tglDK = " (" + DK.TglSurat?.ToString("dd MMMM yyyy", CultureInfo.CreateSpecificCulture("id-Id")) + ")";
                            if (nomorDK != null && nomorDK.Length > 0) nomorTglDK = nomorDK + tglDK;
                        }
                    }

                    var activity = new ProjectOverviewAC();
                    activity.ACNamaTahapan = vwPAC.NamaTahapan;
                    activity.ACNamaAktivitas = vwPAC.NamaAktivitas;
                    activity.ACStatus = vwPAC.Status;
                    activity.ACTanggal = vwPAC.D_Aktivitas?.ToString("dd-MM-yyyy");
                    activity.ACNamaDK = namaDK;
                    activity.ACNomorTglDK = nomorTglDK;
                    activity.ACRemark = vwPAC.Remark;
                    activities.Add(activity);
                }
            }
            else
            {
                var activity = new ProjectOverviewAC();
                activity.ACNamaTahapan = "n/a";
                activity.ACNamaAktivitas = "n/a";
                activity.ACStatus = "n/a";
                activity.ACTanggal = "n/a";
                activity.ACNamaDK = "n/a";
                activity.ACNomorTglDK = "n/a";
                activity.ACRemark = "n/a";
                activities.Add(activity);
            }
            return activities;
        }

        private List<ProjectOverviewL> GetPOLoansById(Guid IdProject)
        {
            var loans = new List<ProjectOverviewL>();
            try
            {
                var loanIds = dataContext.ProjectLoan.Where(x => x.IdProject == IdProject).Select(x => x.LoanId).ToList();
                var loanDetails = dmfasContext.VW_PROJECTLOAN_ISS.Where(x => loanIds.Contains(x.LOANID)).OrderBy(x => x.LOANID).ToList();
                if (loanDetails.Count() > 0)
                {
                    foreach (var loanDetail in loanDetails)
                    {
                        var loan = new ProjectOverviewL();
                        loan.LoanId = loanDetail.LOANID;
                        loan.LoanName = loanDetail.LONG_NAME;
                        loan.LoanStatus = loanDetail.STATUS;
                        loan.LoanSD = loanDetail.DATE_SIGNED?.ToString("dd-MM-yyyy");
                        loan.LoanED = loanDetail.DATE_EFFECTIVE?.ToString("dd-MM-yyyy");
                        loan.LoanDDL = loanDetail.DATE_DRAWING_LIMIT?.ToString("dd-MM-yyyy");
                        loan.LoanCurr = loanDetail.CU_BASE;
                        loan.LoanAmount = loanDetail.AMT != 0 ? loanDetail.AMT?.ToString("N2") : "0.00";
                        loan.LoanDisburse = loanDetail.AMTDSB != 0 ? loanDetail.AMTDSB?.ToString("N2") : "0.00";
                        loan.LoanNamaLender = loanDetail.CREDITOR_NAME;
                        loan.LoanNoRegister = loanDetail.REGISTER;
                        loans.Add(loan);
                    }
                }
                else
                {
                    var loan = new ProjectOverviewL();
                    loan.LoanId = "n/a";
                    loan.LoanName = "n/a";
                    loan.LoanStatus = "n/a";
                    loan.LoanSD = "n/a";
                    loan.LoanED = "n/a";
                    loan.LoanDDL = "n/a";
                    loan.LoanCurr = "n/a";
                    loan.LoanAmount = "n/a";
                    loan.LoanDisburse = "n/a";
                    loan.LoanNamaLender = "n/a";
                    loan.LoanNoRegister = "n/a";
                    loans.Add(loan);
                }
            }
            catch (Exception ex)
            {
                var loanIds = dataContext.ProjectLoan.Where(x => x.IdProject == IdProject).Select(x => x.LoanId).ToList();
                if (loanIds.Count() > 0)
                {
                    foreach (var item in loanIds)
                    {
                        var loan = new ProjectOverviewL();
                        loan.LoanId = item;
                        loan.LoanName = "n/a";
                        loan.LoanStatus = "n/a";
                        loan.LoanSD = "n/a";
                        loan.LoanED = "n/a";
                        loan.LoanDDL = "n/a";
                        loan.LoanCurr = "n/a";
                        loan.LoanAmount = "n/a";
                        loan.LoanDisburse = "n/a";
                        loan.LoanNamaLender = "n/a";
                        loan.LoanNoRegister = "n/a";
                        loans.Add(loan);
                    }
                }
                else
                {
                    var loan = new ProjectOverviewL();
                    loan.LoanId = "n/a";
                    loan.LoanName = "n/a";
                    loan.LoanStatus = "n/a";
                    loan.LoanSD = "n/a";
                    loan.LoanED = "n/a";
                    loan.LoanDDL = "n/a";
                    loan.LoanCurr = "n/a";
                    loan.LoanAmount = "n/a";
                    loan.LoanDisburse = "n/a";
                    loan.LoanNamaLender = "n/a";
                    loan.LoanNoRegister = "n/a";
                    loans.Add(loan);
                }

                return loans;
            }
            return loans;
        }

        private List<ProjectOverviewPP> GetPOById(Guid IdProject)
        {
            // Get Parent and Child Id Project
            var projectList = new List<VwProjectDana>();
            projectList.Add(new VwProjectDana() { IdProject = IdProject });
            var checkHistory = dataContext.ProjectHistory.Where(x => x.IdProject == IdProject).ToList();
            var isChild = checkHistory.Count() > 0 ? true : false;
            if (isChild)
            {
                // Get Parents Id Project
                var parentProjects = dataContext.ProjectHistory.Where(x => x.IdProject == IdProject).Select(x => x.IdParent).ToList();
                if (parentProjects.Count() > 0)
                {
                    foreach (var item in parentProjects)
                    {
                        if (item != null) projectList.Add(new VwProjectDana() { IdProject = item.Value });
                    }
                }
            }
            else
            {
                // Get Childs Id Project
                var childProjects = dataContext.ProjectHistory.Where(x => x.IdParent == IdProject).Select(x => x.IdProject).ToList();
                if (childProjects.Count() > 0)
                {
                    foreach (var item in childProjects)
                    {
                        if (item != null) projectList.Add(new VwProjectDana() { IdProject = item.Value });
                    }
                }
            }
            var queryList = projectList.Select(x => x.IdProject).ToList();

            var projectOverview = new List<ProjectOverviewPP>();
            var vwPDs = dataContext.VwProjectDana.Where(x => queryList.Contains(x.IdProject))
                .OrderBy(x => x.TabelId)
                .ThenBy(x => x.CreatedDate).ToList();

            if (vwPDs.Count > 0)
            {
                foreach (var vwPD in vwPDs)
                {
                    var item = new ProjectOverviewPP();
                    item.Tipe = vwPD.TabelId;

                    switch (item.Tipe)
                    {
                        case 1:
                            var BB = dataContext.BlueBook.FirstOrDefault(x => x.Id == vwPD.IdTabel);
                            item.Revisi = BB?.Revisi;
                            item.Tahun = BB?.Tahun;

                            item.NamaH = "Blue Book";
                            item.NamaSeparator = ":";
                            item.Nama = vwPD.Nama != null && vwPD.Nama.Length > 0 ? vwPD.Nama : "n/a";
                            item.NomorTglH = null;
                            item.NomorTglSeparator = null;
                            item.NomorTgl = null;

                            item.BBPinjamanH = "Pinjaman";
                            item.BBPinjaman = vwPD.Pinjaman != null && vwPD.Pinjaman != 0 ? vwPD.Pinjaman?.ToString("N2") : "0.00";
                            item.BBHibahH = "Hibah";
                            item.BBHibah = vwPD.Hibah != null && vwPD.Hibah != 0 ? vwPD.Hibah?.ToString("N2") : "0.00";
                            item.BBPendampingH = "Pendamping";
                            item.BBPendamping = vwPD.Pendamping != null && vwPD.Pendamping != 0 ? vwPD.Pendamping?.ToString("N2") : "0.00";
                            break;
                        case 2:
                            var GB = dataContext.GreenBook.FirstOrDefault(x => x.Id == vwPD.IdTabel);
                            item.Revisi = GB?.Revisi;
                            item.Tahun = GB?.Tahun;

                            item.NamaH = "Green Book";
                            item.NamaSeparator = ":";
                            item.Nama = vwPD.Nama != null && vwPD.Nama.Length > 0 ? vwPD.Nama : "n/a";
                            item.NomorTglH = null;
                            item.NomorTglSeparator = null;
                            item.NomorTgl = null;

                            item.GBTahunH = "Tahun GB";
                            item.GBTahun = GB != null ? (GB.Tahun != null && GB.Tahun.Length > 0 ? GB.Tahun : "n/a") : "n/a";
                            item.GBCalonLenderH = "Calon Lender";
                            item.GBCalonLender = vwPD.NamaLender != null && vwPD.NamaLender.Length > 0 ? vwPD.NamaLender : "n/a";
                            item.GBPinjamanH = "Pinjaman";
                            item.GBPinjaman = vwPD.Pinjaman != null && vwPD.Pinjaman != 0 ? vwPD.Pinjaman?.ToString("N2") : "0.00";
                            item.GBHibahH = "Hibah";
                            item.GBHibah = vwPD.Hibah != null && vwPD.Hibah != 0 ? vwPD.Hibah?.ToString("N2") : "0.00";
                            item.GBPendampingH = "Pendamping";
                            item.GBPendamping = vwPD.Pendamping != null && vwPD.Pendamping != 0 ? vwPD.Pendamping?.ToString("N2") : "0.00";
                            break;
                        case 3:
                            var DK = dataContext.DaftarKegiatan.FirstOrDefault(x => x.Id == vwPD.IdTabel);
                            item.TglSurat = DK?.TglSurat;
                            var tglSurat = DK.TglSurat != null ? " (" + DK.TglSurat?.ToString("dd MMMM yyyy", CultureInfo.CreateSpecificCulture("id-Id")) + ")" : "";
                            item.NamaH = "Daftar Kegiatan";
                            item.NamaSeparator = ":";
                            item.Nama = vwPD.Nama != null && vwPD.Nama.Length > 0 ? vwPD.Nama : "n/a";
                            item.NomorTglH = "Nomor & Tgl Surat";
                            item.NomorTglSeparator = ":";
                            item.NomorTgl = DK.NoSurat != null && DK.NoSurat.Length > 0 ? (DK.NoSurat + tglSurat) : "n/a";

                            item.DKCalonLenderH = "Calon Lender";
                            item.DKCalonLender = vwPD.NamaLender != null && vwPD.NamaLender.Length > 0 ? vwPD.NamaLender : "n/a";
                            item.DKPinjamanH = "Pinjaman";
                            item.DKPinjaman = vwPD.Pinjaman != null && vwPD.Pinjaman != 0 ? vwPD.Pinjaman?.ToString("N2") : "0.00";
                            item.DKHibahH = "Hibah";
                            item.DKHibah = vwPD.Hibah != null && vwPD.Hibah != 0 ? vwPD.Hibah?.ToString("N2") : "0.00";
                            item.DKPendampingH = "Pendamping";
                            item.DKPendamping = vwPD.Pendamping != null && vwPD.Pendamping != 0 ? vwPD.Pendamping?.ToString("N2") : "0.00";
                            item.DKKursH = "Kurs";
                            item.DKKurs = vwPD.Kurs != null && vwPD.Kurs.Length > 0 ? vwPD.Kurs : "n/a";
                            item.DKNilaiOriginalH = "Nilai Original";
                            item.DKNilaiOriginal = vwPD.NilaiOriginal != null && vwPD.NilaiOriginal != 0 ? vwPD.NilaiOriginal?.ToString("N2") : "0.00";
                            break;
                        default:
                            break;
                    }
                    projectOverview.Add(item);
                }
            }
            else
            {
                var item = new ProjectOverviewPP();
                item.Tipe = 1;
                item.NamaH = "Blue Book";
                item.NamaSeparator = ":";
                item.Nama = "n/a";
                item.NomorTglH = null;
                item.NomorTglSeparator = null;
                item.NomorTgl = null;
                item.BBPinjamanH = "Pinjaman";
                item.BBPinjaman = "n/a";
                item.BBHibahH = "Hibah";
                item.BBHibah = "n/a";
                item.BBPendampingH = "Pendamping";
                item.BBPendamping = "n/a";
                projectOverview.Add(item);
            }
            return projectOverview;
        }

        public async Task<APISingleResponse<Project>> GetById(string userName, string id, CancellationToken token)
        {


            Guid guidId = new Guid();
            try
            {
                guidId = new Guid(id);
            }
            catch
            {
                return new APISingleResponse<Project>(404, null, ResponseMessage.NotFound);
            }



            var data = await dataContext.Project.FindAsync(guidId);
            if (data == null) return new APISingleResponse<Project>(404, null, ResponseMessage.NotFound);


            return new APISingleResponse<Project>(200, data, ResponseMessage.Success);
        }

        public IQueryable Query(string userName)
        {
            return dataContext.VwProject.AsQueryable();
        }



        public async Task<APISingleResponse<Project>> Update(string userName, Project entity, CancellationToken token)
        {
            var count = dataContext.Project.Where(i => i.Name.ToLower().Replace(".", "").Replace(" ", "") == entity.Name.ToLower().Replace(".", "").Replace(" ", "") && i.Id != entity.Id).Count();
            if (count > 0) return new APISingleResponse<Project>(400, entity, "Data already existed");

            var data = await dataContext.Project.FindAsync(entity.Id);
            if (data == null) return new APISingleResponse<Project>(404, null, ResponseMessage.NotFound);

            data.Name = entity.Name;
            data.Duration = entity.Duration;
            data.IdProgram = entity.IdProgram;
            data.Remark = entity.Remark;
            data.Goal = entity.Goal;
            data.Scope = entity.Scope;
            data.D_la = entity.D_la;
            data.KdProject = entity.KdProject;
            data.ModifiedBy = userName;
            data.ModifiedDate = DateTime.UtcNow.AddHours(7);
            dataContext.Entry(data).State = EntityState.Modified;
            await dataContext.SaveChangesAsync(token);
            return new APISingleResponse<Project>(200, data, ResponseMessage.Success);
        }
    }
}

