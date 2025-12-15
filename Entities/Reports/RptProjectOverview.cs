using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Entities.Reports
{
    public partial class RptProjectOverview : DevExpress.XtraReports.UI.XtraReport
    {
        public RptProjectOverview()
        {
            InitializeComponent();

            // Pendanaan
            xrPPNamaH.DataBindings.Add("Text", DetailReportPP.DataSource, "NamaH");
            xrPPNamaSeparator.DataBindings.Add("Text", DetailReportPP.DataSource, "NamaSeparator");
            xrPPNama.DataBindings.Add("Text", DetailReportPP.DataSource, "Nama");
            xrPPNomorTglH.DataBindings.Add("Text", DetailReportPP.DataSource, "NomorTglH");
            xrPPNomorTglSeparator.DataBindings.Add("Text", DetailReportPP.DataSource, "NomorTglSeparator");
            xrPPNomorTgl.DataBindings.Add("Text", DetailReportPP.DataSource, "NomorTgl");

            // Bluebook
            xrPPBBPinjamanH.DataBindings.Add("Text", DetailReportPP.DataSource, "BBPinjamanH");
            xrPPBBPinjaman.DataBindings.Add("Text", DetailReportPP.DataSource, "BBPinjaman");
            xrPPBBHibahH.DataBindings.Add("Text", DetailReportPP.DataSource, "BBHibahH");
            xrPPBBHibah.DataBindings.Add("Text", DetailReportPP.DataSource, "BBHibah");
            xrPPBBPendampingH.DataBindings.Add("Text", DetailReportPP.DataSource, "BBPendampingH");
            xrPPBBPendamping.DataBindings.Add("Text", DetailReportPP.DataSource, "BBPendamping");

            // Greenbook
            xrPPGBPinjamanH.DataBindings.Add("Text", DetailReportPP.DataSource, "GBPinjamanH");
            xrPPGBPinjaman.DataBindings.Add("Text", DetailReportPP.DataSource, "GBPinjaman");
            xrPPGBHibahH.DataBindings.Add("Text", DetailReportPP.DataSource, "GBHibahH");
            xrPPGBHibah.DataBindings.Add("Text", DetailReportPP.DataSource, "GBHibah");
            xrPPGBPendampingH.DataBindings.Add("Text", DetailReportPP.DataSource, "GBPendampingH");
            xrPPGBPendamping.DataBindings.Add("Text", DetailReportPP.DataSource, "GBPendamping");
            xrPPGBTahunH.DataBindings.Add("Text", DetailReportPP.DataSource, "GBTahunH");
            xrPPGBTahun.DataBindings.Add("Text", DetailReportPP.DataSource, "GBTahun");
            xrPPGBCalonLenderH.DataBindings.Add("Text", DetailReportPP.DataSource, "GBCalonLenderH");
            xrPPGBCalonLender.DataBindings.Add("Text", DetailReportPP.DataSource, "GBCalonLender");

            // Daftar Kegiatan
            xrPPDKPinjamanH.DataBindings.Add("Text", DetailReportPP.DataSource, "DKPinjamanH");
            xrPPDKPinjaman.DataBindings.Add("Text", DetailReportPP.DataSource, "DKPinjaman");
            xrPPDKHibahH.DataBindings.Add("Text", DetailReportPP.DataSource, "DKHibahH");
            xrPPDKHibah.DataBindings.Add("Text", DetailReportPP.DataSource, "DKHibah");
            xrPPDKPendampingH.DataBindings.Add("Text", DetailReportPP.DataSource, "DKPendampingH");
            xrPPDKPendamping.DataBindings.Add("Text", DetailReportPP.DataSource, "DKPendamping");
            xrPPDKCalonLenderH.DataBindings.Add("Text", DetailReportPP.DataSource, "DKCalonLenderH");
            xrPPDKCalonLender.DataBindings.Add("Text", DetailReportPP.DataSource, "DKCalonLender");
            xrPPDKKursH.DataBindings.Add("Text", DetailReportPP.DataSource, "DKKursH");
            xrPPDKKurs.DataBindings.Add("Text", DetailReportPP.DataSource, "DKKurs");
            xrPPDKNilaiOriginalH.DataBindings.Add("Text", DetailReportPP.DataSource, "DKNilaiOriginalH");
            xrPPDKNilaiOriginal.DataBindings.Add("Text", DetailReportPP.DataSource, "DKNilaiOriginal");

            // Rencana Penarikan
            xrRPTahun.DataBindings.Add("Text", DetailReportRP.DataSource, "RPTahun");
            xrRPJumlah.DataBindings.Add("Text", DetailReportRP.DataSource, "RPJumlah");

            // Activity
            xrActivityTahapan.DataBindings.Add("Text", DetailReportActivity.DataSource , "ACNamaTahapan");
            xrActivityAktivitas.DataBindings.Add("Text", DetailReportActivity.DataSource, "ACNamaAktivitas");
            xrActivityTanggal.DataBindings.Add("Text", DetailReportActivity.DataSource, "ACTanggal");
            xrActivityRemark.DataBindings.Add("Text", DetailReportActivity.DataSource, "ACRemark");
            xrActivityDK.DataBindings.Add("Text", DetailReportActivity.DataSource, "ACNamaDK");
            xrActivityDKNomorTgl.DataBindings.Add("Text", DetailReportActivity.DataSource, "ACNomorTglDK");

            // Loan
            xrLoanId.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanId");
            xrLoanName.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanName");
            xrLoanStatus.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanStatus");
            xrLoanSD.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanSD");
            xrLoanED.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanED");
            xrLoanCurr.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanCurr");
            xrLoanAmount.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanAmount");
            xrLoanDDL.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanDDL");
            xrLoanDisburse.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanDisburse");
            xrLoanNamaLender.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanNamaLender");
            xrLoanNoRegister.DataBindings.Add("Text", DetailReportLoan.DataSource, "LoanNoRegister");
        }
    }
}
