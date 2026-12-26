using MedDeskPRO.Domain.Common;
using MedDeskPRO.Models;
using MedDeskPRO.Services.Applica.Contracts;
using MedDeskPRO.Services.Applica.Search;
using MedDeskPRO.UI.Theming;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    public partial class LogsForm : Form
    {
        private const int PageSize = 50;
        private const int SearchDebounceMilliseconds = 350;

        private readonly ILogQueryAppService logQueryAppService;
        private readonly BindingList<LogGridRow> logsBinding;
        private readonly Timer searchDebounceTimer;

        private int pageIndex;
        private int totalCount;
        private bool suspendAutoRefresh;
        private bool isLoading;

        public LogsForm(ILogQueryAppService logQueryAppService)
        {
            if (logQueryAppService == null)
                throw new ArgumentNullException(nameof(logQueryAppService));

            this.logQueryAppService = logQueryAppService;
            logsBinding = new BindingList<LogGridRow>();

            // Le designer doit normalement initialiser components, mais cette garde
            // évite toute ArgumentNullException si le designer a été régénéré sans cette ligne.
            if (components == null)
                components = new Container();

            InitializeComponent();

            dgvLogs.AutoGenerateColumns = false;
            dgvLogs.DataSource = logsBinding;

            searchDebounceTimer = new Timer(components);
            searchDebounceTimer.Interval = SearchDebounceMilliseconds;
            searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            ConfigurerTheme();
            ConfigurerGrille();
            InitialiserFiltres();
        }

        private void LogsForm_Load(object sender, EventArgs e)
        {
            pageIndex = 0;
            ChargerPage();
        }

        private void ConfigurerTheme()
        {
            UiListFormLayout.ApplyStandardListLayout(
                this,
                pnlHeader,
                lblTitre,
                lblSousTitre,
                pnlFiltres,
                null,
                pnlGridHost,
                pnlFooter,
                new Panel[0],
                new Label[]
                {
                    lblRecherche,
                    lblTo
                },
                new Label[0],
                new Label[0],
                new TextBoxBase[]
                {
                    txtSearch
                },
                new DateTimePicker[]
                {
                    dtpFrom,
                    dtpTo
                },
                new DataGridView[]
                {
                    dgvLogs
                },
                new Button[0],
                new Button[]
                {
                    btnPrev,
                    btnNext
                },
                lblPageInfo);

            lblTitre.Text = "Journal d’audit";
            lblSousTitre.Text = "Consultez les événements de sécurité et les opérations réalisées dans le cabinet.";

            lblRecherche.Text = "Recherche";
            chkDateFilter.Text = "Filtrer par période";
            lblTo.Text = "Au";

            btnPrev.Text = "Précédent";
            btnNext.Text = "Suivant";

            chkDateFilter.BackColor = Color.Transparent;
            chkDateFilter.ForeColor = UiThemeColors.TextPrimary;
            chkDateFilter.Font = UiFonts.Body;

            tlpRoot.BackColor = UiThemeColors.AppBackground;
            tlpRoot.ForeColor = UiThemeColors.TextPrimary;

            pnlHeader.BackColor = Color.Transparent;
            pnlFiltres.BackColor = UiThemeColors.Surface;
            pnlFiltres.BorderStyle = BorderStyle.FixedSingle;

            tlpFiltres.BackColor = Color.Transparent;
            tlpFiltres.ForeColor = UiThemeColors.TextPrimary;
            tlpFiltres.Margin = Padding.Empty;
            tlpFiltres.Padding = Padding.Empty;

            pnlGridHost.BackColor = UiThemeColors.Surface;
            pnlGridHost.BorderStyle = BorderStyle.FixedSingle;

            pnlFooter.BackColor = Color.Transparent;
            panelPagination.BackColor = Color.Transparent;
            flpActions.BackColor = Color.Transparent;
        }

        private void ConfigurerGrille()
        {
            ThemeManager.Instance.ApplyToDataGridView(dgvLogs);

            dgvLogs.AutoGenerateColumns = false;
            dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLogs.MultiSelect = false;
            dgvLogs.ReadOnly = true;
            dgvLogs.AllowUserToAddRows = false;
            dgvLogs.AllowUserToDeleteRows = false;
            dgvLogs.AllowUserToResizeRows = false;
            dgvLogs.RowHeadersVisible = false;
            dgvLogs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgvLogs.RowTemplate.Height = UiMetrics.Grid.RowHeight;
            dgvLogs.ColumnHeadersHeight = UiMetrics.Grid.ColumnHeadersHeight;
            dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvLogs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvLogs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLogs.BorderStyle = BorderStyle.None;
            dgvLogs.EnableHeadersVisualStyles = false;

            dgvLogs.DefaultCellStyle.SelectionBackColor = UiThemeColors.ListSelectionBackground;
            dgvLogs.DefaultCellStyle.SelectionForeColor = UiThemeColors.ListSelectionForeground;
            dgvLogs.DefaultCellStyle.Font = UiFonts.GridCell;

            dgvLogs.ColumnHeadersDefaultCellStyle.Font = UiFonts.GridHeader;
            dgvLogs.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colLogDate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colOperation.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colDetails.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDetails.MinimumWidth = 300;
        }

        private void InitialiserFiltres()
        {
            suspendAutoRefresh = true;

            try
            {
                pageIndex = 0;
                totalCount = 0;

                chkDateFilter.Checked = true;
                dtpFrom.Value = DateTime.Today.AddDays(-7);
                dtpTo.Value = DateTime.Today;

                txtSearch.Clear();

                dtpFrom.Enabled = true;
                dtpTo.Enabled = true;

                ReinitialiserAffichage();
            }
            finally
            {
                suspendAutoRefresh = false;
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            DemarrerRechercheDifferee();
        }

        private void chkDateFilter_CheckedChanged(object sender, EventArgs e)
        {
            dtpFrom.Enabled = chkDateFilter.Checked;
            dtpTo.Enabled = chkDateFilter.Checked;

            if (!suspendAutoRefresh)
            {
                pageIndex = 0;
                ChargerPage();
            }
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            if (!suspendAutoRefresh && chkDateFilter.Checked)
                DemarrerRechercheDifferee();
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            if (!suspendAutoRefresh && chkDateFilter.Checked)
                DemarrerRechercheDifferee();
        }

        private void DemarrerRechercheDifferee()
        {
            if (suspendAutoRefresh || isLoading)
                return;

            pageIndex = 0;

            searchDebounceTimer.Stop();
            searchDebounceTimer.Start();
        }

        private void SearchDebounceTimer_Tick(object sender, EventArgs e)
        {
            searchDebounceTimer.Stop();

            if (!suspendAutoRefresh)
                ChargerPage();
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            if (pageIndex <= 0 || isLoading)
                return;

            searchDebounceTimer.Stop();
            pageIndex--;
            ChargerPage();
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (isLoading || (pageIndex + 1) * PageSize >= totalCount)
                return;

            searchDebounceTimer.Stop();
            pageIndex++;
            ChargerPage();
        }

        private LogSearchCriteria ConstruireCriteria()
        {
            return new LogSearchCriteria
            {
                Du = chkDateFilter.Checked
                    ? (DateTime?)dtpFrom.Value.Date
                    : null,

                Au = chkDateFilter.Checked
                    ? (DateTime?)dtpTo.Value.Date
                    : null,

                SearchText = string.IsNullOrWhiteSpace(txtSearch.Text)
                    ? null
                    : txtSearch.Text.Trim()
            };
        }

        private void ChargerPage()
        {
            if (isLoading)
                return;

            isLoading = true;
            UseWaitCursor = true;
            Cursor = Cursors.WaitCursor;
            MettreAJourEtatBoutons();

            try
            {
                LogSearchCriteria criteria = ConstruireCriteria();

                PagedResult<LogEntryDto> result =
                    logQueryAppService.Rechercher(criteria, pageIndex, PageSize);

                totalCount = result == null ? 0 : result.TotalCount;

                List<LogGridRow> pageItems = MapperPage(result);

                if (totalCount > 0 && pageIndex * PageSize >= totalCount)
                {
                    pageIndex = (totalCount - 1) / PageSize;

                    result = logQueryAppService.Rechercher(
                        criteria,
                        pageIndex,
                        PageSize);

                    totalCount = result == null ? 0 : result.TotalCount;
                    pageItems = MapperPage(result);
                }

                logsBinding.RaiseListChangedEvents = false;

                try
                {
                    logsBinding.Clear();

                    foreach (LogGridRow row in pageItems)
                        logsBinding.Add(row);
                }
                finally
                {
                    logsBinding.RaiseListChangedEvents = true;
                    logsBinding.ResetBindings();
                }

                MettreAJourPagination(pageItems.Count);
            }
            catch (Exception ex)
            {
                ReinitialiserAffichage();

                MessageBox.Show(
                    this,
                    "Une erreur est survenue lors du chargement du journal d’audit." +
                    Environment.NewLine + Environment.NewLine + ex.Message,
                    "Journal d’audit",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
                UseWaitCursor = false;
                Cursor = Cursors.Default;
                MettreAJourEtatBoutons();
            }
        }

        private static List<LogGridRow> MapperPage(PagedResult<LogEntryDto> result)
        {
            if (result == null || result.Items == null)
                return new List<LogGridRow>();

            return result.Items
                .Where(dto => dto != null)
                .Select(MapToRow)
                .Where(row => row != null)
                .ToList();
        }

        private void ReinitialiserAffichage()
        {
            logsBinding.Clear();
            totalCount = 0;

            lblPageInfo.Text = "Page 1 - 0 à 0 / 0";

            btnPrev.Enabled = false;
            btnNext.Enabled = false;
        }

        private void MettreAJourPagination(int pageItemCount)
        {
            int start = totalCount == 0
                ? 0
                : (pageIndex * PageSize) + 1;

            int end = totalCount == 0
                ? 0
                : start + pageItemCount - 1;

            lblPageInfo.Text = string.Format(
                "Page {0} - {1} à {2} / {3}",
                pageIndex + 1,
                start,
                end,
                totalCount);

            MettreAJourEtatBoutons();
        }

        private void MettreAJourEtatBoutons()
        {
            btnPrev.Enabled = !isLoading && pageIndex > 0;
            btnNext.Enabled = !isLoading && (pageIndex + 1) * PageSize < totalCount;
        }

        private void dgvLogs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvLogs.Rows.Count)
                return;

            object value = dgvLogs.Rows[e.RowIndex].Cells[colDetails.Index].Value;
            string details = value == null ? string.Empty : value.ToString();

            if (string.IsNullOrWhiteSpace(details))
                return;

            MessageBox.Show(
                this,
                details,
                "Détails de l’événement",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static LogGridRow MapToRow(LogEntryDto dto)
        {
            if (dto == null)
                return null;

            return new LogGridRow
            {
                Id = dto.Id,
                LogDate = dto.LogDate,
                LogDateAffichage = dto.LogDate.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),
                Entity = dto.Entity,
                Operation = dto.Operation,
                Details = dto.Details,
                Username = dto.Username
            };
        }

        private sealed class LogGridRow
        {
            public int Id { get; set; }

            public DateTime LogDate { get; set; }

            public string LogDateAffichage { get; set; }

            public string Entity { get; set; }

            public string Operation { get; set; }

            public string Details { get; set; }

            public string Username { get; set; }
        }
    }
}