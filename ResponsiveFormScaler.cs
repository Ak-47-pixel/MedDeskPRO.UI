using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    /// <summary>
    /// Scaling visuel pour WinForms, C# 7.3 / .NET Framework 4.8.
    ///
    /// Principes :
    /// - Dock, Anchor, TableLayoutPanel et FlowLayoutPanel restent prioritaires.
    /// - La géométrie des contrôles ancrés à droite ou en bas reste native.
    /// - Les contrôles libres Top/Left peuvent être redimensionnés.
    /// - Le formulaire lui-même n'est jamais repositionné par le scaler.
    /// - Les polices créées par le scaler sont suivies et libérées.
    ///
    /// Utilisation exclusivement sur le thread UI.
    /// </summary>
    public sealed class ResponsiveFormScaler : IDisposable
    {
        private const float FontSizeEpsilon = 0.25f;

        private sealed class FontSlot : IDisposable
        {
            private readonly Func<Font> getter;
            private readonly Action<Font> setter;

            private readonly Font originalFont;
            private Font baselineFont;
            private Font ownedFont;

            public FontSlot(Func<Font> getter, Action<Font> setter)
            {
                this.getter = getter;
                this.setter = setter;

                this.originalFont = getter();

                if (this.originalFont != null)
                    this.baselineFont = (Font)this.originalFont.Clone();
            }

            public void Apply(float factor, float minimumSize)
            {
                if (this.baselineFont == null)
                    return;

                float size = (float)Math.Round(
                    Math.Max(
                        minimumSize,
                        this.baselineFont.SizeInPoints * factor),
                    2);

                Font current = this.getter();

                if (Matches(current, this.baselineFont, size))
                    return;

                Font replacement = new Font(
                    this.baselineFont.FontFamily,
                    size,
                    this.baselineFont.Style,
                    GraphicsUnit.Point,
                    this.baselineFont.GdiCharSet,
                    this.baselineFont.GdiVerticalFont);

                try
                {
                    this.setter(replacement);
                }
                catch
                {
                    replacement.Dispose();
                    throw;
                }

                Font previous = this.ownedFont;
                this.ownedFont = replacement;

                if (previous != null)
                    previous.Dispose();
            }

            public void Release(bool restore)
            {
                if (restore &&
                    this.ownedFont != null &&
                    ReferenceEquals(this.getter(), this.ownedFont))
                {
                    this.setter(this.originalFont);
                }

                if (this.ownedFont != null)
                {
                    this.ownedFont.Dispose();
                    this.ownedFont = null;
                }
            }

            public void Dispose()
            {
                this.Release(false);

                if (this.baselineFont != null)
                {
                    this.baselineFont.Dispose();
                    this.baselineFont = null;
                }
            }

            private static bool Matches(
                Font current,
                Font baseline,
                float size)
            {
                return current != null
                    && Math.Abs(current.SizeInPoints - size) < FontSizeEpsilon
                    && current.Style == baseline.Style
                    && current.Unit == GraphicsUnit.Point
                    && current.GdiCharSet == baseline.GdiCharSet
                    && current.GdiVerticalFont == baseline.GdiVerticalFont
                    && string.Equals(
                        current.FontFamily.Name,
                        baseline.FontFamily.Name,
                        StringComparison.OrdinalIgnoreCase);
            }
        }

        private sealed class ControlSnapshot : IDisposable
        {
            public ControlSnapshot(Control control)
            {
                this.Bounds = control.Bounds;
                this.Margin = control.Margin;
                this.Padding = control.Padding;

                this.ControlFont = new FontSlot(
                    () => control.Font,
                    value => control.Font = value);

                DataGridView grid = control as DataGridView;

                if (grid != null)
                {
                    this.RowTemplateHeight = grid.RowTemplate.Height;
                    this.ColumnHeadersHeight = grid.ColumnHeadersHeight;

                    this.GridFonts = new[]
                    {
                        CreateStyleSlot(grid.DefaultCellStyle),
                        CreateStyleSlot(grid.AlternatingRowsDefaultCellStyle),
                        CreateStyleSlot(grid.ColumnHeadersDefaultCellStyle),
                        CreateStyleSlot(grid.RowHeadersDefaultCellStyle)
                    };
                }

                SplitContainer split = control as SplitContainer;

                if (split != null)
                    this.SplitterDistance = split.SplitterDistance;
            }

            public Rectangle Bounds { get; private set; }

            public Padding Margin { get; private set; }

            public Padding Padding { get; private set; }

            public FontSlot ControlFont { get; private set; }

            public FontSlot[] GridFonts { get; private set; }

            public int? RowTemplateHeight { get; private set; }

            public int? ColumnHeadersHeight { get; private set; }

            public int? SplitterDistance { get; private set; }

            public float CaptureScaleX { get; set; }

            public float CaptureScaleY { get; set; }

            public float CaptureFontScale { get; set; }

            public void ReleaseFonts(bool restore)
            {
                this.ControlFont.Release(restore);

                if (this.GridFonts == null)
                    return;

                foreach (FontSlot slot in this.GridFonts)
                    slot.Release(restore);
            }

            public void Dispose()
            {
                this.ControlFont.Dispose();

                if (this.GridFonts == null)
                    return;

                foreach (FontSlot slot in this.GridFonts)
                    slot.Dispose();
            }

            private static FontSlot CreateStyleSlot(
                DataGridViewCellStyle style)
            {
                return new FontSlot(
                    () => style.Font,
                    value => style.Font = value);
            }
        }

        private readonly Form targetForm;
        private readonly Dictionary<Control, ControlSnapshot> snapshots;
        private readonly HashSet<Control> excludedControls;
        private readonly HashSet<string> excludedNames;
        private readonly HashSet<Control> headlineControls;
        private readonly Timer debounceTimer;

        private Size baselineClientSize;

        private bool initialized;
        private bool disposed;
        private bool scalingInProgress;

        private float lastScaleX = 1f;
        private float lastScaleY = 1f;
        private float lastFontScale = 1f;

        public ResponsiveFormScaler(Form targetForm)
        {
            if (targetForm == null)
                throw new ArgumentNullException(nameof(targetForm));

            this.targetForm = targetForm;

            this.snapshots =
                new Dictionary<Control, ControlSnapshot>();

            this.excludedControls = new HashSet<Control>();

            this.excludedNames = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            this.headlineControls = new HashSet<Control>();

            this.debounceTimer = new Timer
            {
                Interval = 60
            };

            this.debounceTimer.Tick += this.DebounceTimerTick;

            this.MinScaleFactor = 0.95f;
            this.MaxScaleFactor = 1.10f;
            this.MinFontSize = 9f;
            this.MinHeadlineFontSize = 12.5f;

            this.ResizeFonts = true;
            this.ResizeControlBounds = true;
            this.ResizePaddingAndMargins = false;
            this.ResizeDataGridViewRows = true;
            this.ResizeLooseControls = false;

            this.SuspendWhileMinimized = true;
            this.RespectFixedDialogForms = true;
            this.ExcludeGlassControlsByDefault = true;
        }

        public float MinScaleFactor { get; set; }

        public float MaxScaleFactor { get; set; }

        public float MinFontSize { get; set; }

        public float MinHeadlineFontSize { get; set; }

        public bool ResizeFonts { get; set; }

        public bool ResizeControlBounds { get; set; }

        public bool ResizePaddingAndMargins { get; set; }

        public bool ResizeDataGridViewRows { get; set; }

        /// <summary>
        /// Autorise aussi la géométrie des contrôles sans aucun ancrage.
        /// Ne désactive jamais la protection des ancrages Right/Bottom.
        /// </summary>
        public bool ResizeLooseControls { get; set; }

        public bool SuspendWhileMinimized { get; set; }

        public bool RespectFixedDialogForms { get; set; }

        public bool ExcludeGlassControlsByDefault { get; set; }

        public int DebounceMilliseconds
        {
            get { return this.debounceTimer.Interval; }
            set { this.debounceTimer.Interval = Math.Max(16, value); }
        }

        public void Initialize()
        {
            this.ThrowIfDisposed();

            if (this.initialized || IsInDesignMode(this.targetForm))
                return;

            this.ValidateSettings();

            this.targetForm.PerformLayout();

            this.baselineClientSize = this.targetForm.ClientSize;
            this.CaptureRecursive(this.targetForm);

            this.AttachEvents();
            this.initialized = true;

            this.RefreshScaling();
        }

        public void RegisterHeadline(Control control)
        {
            this.ThrowIfDisposed();

            if (control != null)
                this.headlineControls.Add(control);
        }

        public void Exclude(Control control)
        {
            this.ThrowIfDisposed();

            if (control != null)
                this.excludedControls.Add(control);
        }

        public void Exclude(string controlName)
        {
            this.ThrowIfDisposed();

            if (!string.IsNullOrWhiteSpace(controlName))
                this.excludedNames.Add(controlName.Trim());
        }

        public void Include(Control control)
        {
            this.ThrowIfDisposed();

            if (control == null)
                return;

            this.excludedControls.Remove(control);

            if (!string.IsNullOrWhiteSpace(control.Name))
                this.excludedNames.Remove(control.Name);
        }

        /// <summary>
        /// Capture les nouveaux contrôles à partir de leur état actuel.
        /// Leur géométrie évoluera relativement au facteur de capture.
        /// </summary>
        public void CaptureNewControls()
        {
            this.ThrowIfDisposed();

            if (!this.initialized)
                return;

            this.PurgeDisposedControls();
            this.CaptureRecursive(this.targetForm);
            this.RefreshScaling();
        }

        public void RefreshScaling()
        {
            this.ThrowIfDisposed();

            if (!this.CanScale() || this.scalingInProgress)
                return;

            this.debounceTimer.Stop();
            this.debounceTimer.Start();
        }

        /// <summary>
        /// Restaure les valeurs visuelles de référence sans redimensionner
        /// le formulaire ni annuler les positions gérées par Anchor/Dock.
        /// </summary>
        public void ResetToBaseline()
        {
            this.ThrowIfDisposed();

            if (!this.initialized || this.targetForm.IsDisposed)
                return;

            this.debounceTimer.Stop();
            this.ApplyScaling(1f, 1f, 1f);
        }

        private bool CanScale()
        {
            if (!this.initialized ||
                this.disposed ||
                this.targetForm.IsDisposed ||
                this.targetForm.Disposing ||
                IsInDesignMode(this.targetForm))
            {
                return false;
            }

            if (this.SuspendWhileMinimized &&
                this.targetForm.WindowState == FormWindowState.Minimized)
            {
                return false;
            }

            if (this.RespectFixedDialogForms &&
                IsFixedDialogLike(this.targetForm))
            {
                return false;
            }

            return this.baselineClientSize.Width > 0
                && this.baselineClientSize.Height > 0;
        }

        private void DebounceTimerTick(object sender, EventArgs e)
        {
            this.debounceTimer.Stop();

            if (!this.CanScale() || this.scalingInProgress)
                return;

            this.ValidateSettings();

            float scaleX = Clamp(
                (float)this.targetForm.ClientSize.Width
                    / this.baselineClientSize.Width,
                this.MinScaleFactor,
                this.MaxScaleFactor);

            float scaleY = Clamp(
                (float)this.targetForm.ClientSize.Height
                    / this.baselineClientSize.Height,
                this.MinScaleFactor,
                this.MaxScaleFactor);

            float fontScale = Math.Min(scaleX, scaleY);

            this.ApplyScaling(scaleX, scaleY, fontScale);
        }

        private void ApplyScaling(
            float scaleX,
            float scaleY,
            float fontScale)
        {
            if (this.scalingInProgress || this.targetForm.IsDisposed)
                return;

            this.scalingInProgress = true;

            List<Control> suspended = new List<Control>();

            try
            {
                this.PurgeDisposedControls();

                SuspendRecursive(this.targetForm, suspended);

                foreach (var pair in this.snapshots.ToArray())
                {
                    Control control = pair.Key;

                    if (control.IsDisposed ||
                        control.Disposing ||
                        !this.IsInsideTarget(control) ||
                        this.IsExcluded(control))
                    {
                        continue;
                    }

                    this.ApplyControlScaling(
                        control,
                        pair.Value,
                        scaleX,
                        scaleY,
                        fontScale);
                }

                this.lastScaleX = scaleX;
                this.lastScaleY = scaleY;
                this.lastFontScale = fontScale;
            }
            finally
            {
                try
                {
                    for (int i = suspended.Count - 1; i >= 0; i--)
                    {
                        Control control = suspended[i];

                        if (!control.IsDisposed)
                            control.ResumeLayout(true);
                    }

                    if (!this.targetForm.IsDisposed)
                    {
                        this.targetForm.PerformLayout();
                        this.targetForm.Invalidate(true);
                    }
                }
                finally
                {
                    this.scalingInProgress = false;
                }
            }
        }

        private void ApplyControlScaling(
            Control control,
            ControlSnapshot snapshot,
            float scaleX,
            float scaleY,
            float fontScale)
        {
            float relativeX = scaleX / snapshot.CaptureScaleX;
            float relativeY = scaleY / snapshot.CaptureScaleY;
            float relativeFont =
                fontScale / snapshot.CaptureFontScale;

            bool isTarget = ReferenceEquals(control, this.targetForm);

            if (!isTarget &&
                this.ResizeControlBounds &&
                this.CanScaleGeometry(control))
            {
                Rectangle original = snapshot.Bounds;

                control.SetBounds(
                    ScaleInt(original.X, relativeX),
                    ScaleInt(original.Y, relativeY),
                    Math.Max(1, ScaleInt(original.Width, relativeX)),
                    Math.Max(1, ScaleInt(original.Height, relativeY)));
            }

            if (this.ResizePaddingAndMargins)
            {
                control.Margin = ScalePadding(
                    snapshot.Margin,
                    relativeX,
                    relativeY);

                control.Padding = ScalePadding(
                    snapshot.Padding,
                    relativeX,
                    relativeY);
            }

            if (this.ResizeFonts)
            {
                float minimum = this.headlineControls.Contains(control)
                    ? this.MinHeadlineFontSize
                    : this.MinFontSize;

                snapshot.ControlFont.Apply(relativeFont, minimum);
            }

            DataGridView grid = control as DataGridView;

            if (grid != null)
            {
                if (this.ResizeDataGridViewRows)
                {
                    ApplyGridDimensions(
                        grid,
                        snapshot,
                        relativeY);
                }

                if (this.ResizeFonts && snapshot.GridFonts != null)
                {
                    foreach (FontSlot slot in snapshot.GridFonts)
                        slot.Apply(relativeFont, this.MinFontSize);
                }
            }

            SplitContainer split = control as SplitContainer;

            if (split != null && this.ResizeControlBounds)
            {
                ApplySplitter(
                    split,
                    snapshot,
                    relativeX,
                    relativeY);
            }
        }

        private bool CanScaleGeometry(Control control)
        {
            if (control.Dock != DockStyle.None ||
                control.AutoSize ||
                IsLayoutContainer(control))
            {
                return false;
            }

            if (control.Parent is TableLayoutPanel ||
                control.Parent is FlowLayoutPanel)
            {
                return false;
            }

            AnchorStyles anchor = control.Anchor;

            // Right/Bottom comprennent également les ancrages étirés :
            // Left|Right, Top|Bottom, etc.
            // WinForms possède entièrement leur géométrie.
            if ((anchor & AnchorStyles.Right) != 0 ||
                (anchor & AnchorStyles.Bottom) != 0)
            {
                return false;
            }

            if (anchor == (AnchorStyles.Top | AnchorStyles.Left))
                return true;

            return this.ResizeLooseControls
                && anchor == AnchorStyles.None;
        }

        private static void ApplyGridDimensions(
            DataGridView grid,
            ControlSnapshot snapshot,
            float relativeY)
        {
            if (snapshot.RowTemplateHeight.HasValue)
            {
                grid.RowTemplate.Height = Math.Max(
                    22,
                    ScaleInt(
                        snapshot.RowTemplateHeight.Value,
                        relativeY));
            }

            if (snapshot.ColumnHeadersHeight.HasValue &&
                grid.ColumnHeadersHeightSizeMode ==
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing)
            {
                grid.ColumnHeadersHeight = Math.Max(
                    24,
                    ScaleInt(
                        snapshot.ColumnHeadersHeight.Value,
                        relativeY));
            }

            // Les lignes existantes ne sont pas parcourues :
            // cela évite de désolidariser les lignes partagées
            // et de pénaliser les grandes grilles.
        }

        private static void ApplySplitter(
            SplitContainer split,
            ControlSnapshot snapshot,
            float relativeX,
            float relativeY)
        {
            if (!snapshot.SplitterDistance.HasValue ||
                split.IsSplitterFixed ||
                split.FixedPanel != FixedPanel.None ||
                split.Panel1Collapsed ||
                split.Panel2Collapsed)
            {
                return;
            }

            int length = split.Orientation == Orientation.Vertical
                ? split.ClientSize.Width
                : split.ClientSize.Height;

            int minimum = split.Panel1MinSize;
            int maximum =
                length - split.SplitterWidth - split.Panel2MinSize;

            if (maximum < minimum)
                return;

            float factor = split.Orientation == Orientation.Vertical
                ? relativeX
                : relativeY;

            int distance = ScaleInt(
                snapshot.SplitterDistance.Value,
                factor);

            distance = Math.Max(minimum, Math.Min(distance, maximum));

            if (split.SplitterDistance != distance)
                split.SplitterDistance = distance;
        }

        private void CaptureRecursive(Control control)
        {
            if (control == null || control.IsDisposed)
                return;

            if (!this.snapshots.ContainsKey(control))
            {
                this.snapshots.Add(
                    control,
                    new ControlSnapshot(control)
                    {
                        CaptureScaleX = this.lastScaleX,
                        CaptureScaleY = this.lastScaleY,
                        CaptureFontScale = this.lastFontScale
                    });

                control.ControlAdded += this.ControlAdded;
            }

            foreach (Control child in control.Controls)
                this.CaptureRecursive(child);
        }

        private void ControlAdded(object sender, ControlEventArgs e)
        {
            if (this.disposed || e.Control == null)
                return;

            this.CaptureRecursive(e.Control);

            if (!this.scalingInProgress)
                this.RefreshScaling();
        }

        private void PurgeDisposedControls()
        {
            foreach (var pair in this.snapshots.ToArray())
            {
                Control control = pair.Key;

                if (!control.IsDisposed)
                    continue;

                control.ControlAdded -= this.ControlAdded;

                pair.Value.Dispose();
                this.snapshots.Remove(control);

                this.excludedControls.Remove(control);
                this.headlineControls.Remove(control);
            }
        }

        private bool IsInsideTarget(Control control)
        {
            Control current = control;

            while (current != null)
            {
                if (ReferenceEquals(current, this.targetForm))
                    return true;

                current = current.Parent;
            }

            return false;
        }

        private bool IsExcluded(Control control)
        {
            // L'exclusion d'un conteneur protège également ses enfants.
            Control current = control;

            while (current != null)
            {
                if (this.excludedControls.Contains(current))
                    return true;

                if (!string.IsNullOrWhiteSpace(current.Name) &&
                    this.excludedNames.Contains(current.Name))
                {
                    return true;
                }

                if (this.ExcludeGlassControlsByDefault &&
                    current.GetType().Name.StartsWith(
                        "Glass",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (ReferenceEquals(current, this.targetForm))
                    break;

                current = current.Parent;
            }

            return false;
        }

        private void AttachEvents()
        {
            this.targetForm.Load += this.TargetFormLoad;
            this.targetForm.Resize += this.TargetFormResize;
            this.targetForm.Disposed += this.TargetFormDisposed;
        }

        private void DetachEvents()
        {
            this.targetForm.Load -= this.TargetFormLoad;
            this.targetForm.Resize -= this.TargetFormResize;
            this.targetForm.Disposed -= this.TargetFormDisposed;
        }

        private void TargetFormLoad(object sender, EventArgs e)
        {
            this.RefreshScaling();
        }

        private void TargetFormResize(object sender, EventArgs e)
        {
            this.RefreshScaling();
        }

        private void TargetFormDisposed(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ValidateSettings()
        {
            if (!IsPositiveFinite(this.MinScaleFactor) ||
                !IsPositiveFinite(this.MaxScaleFactor) ||
                this.MinScaleFactor > this.MaxScaleFactor)
            {
                throw new InvalidOperationException(
                    "Les facteurs de scaling doivent être positifs, " +
                    "finis et MinScaleFactor <= MaxScaleFactor.");
            }

            if (!IsPositiveFinite(this.MinFontSize) ||
                !IsPositiveFinite(this.MinHeadlineFontSize))
            {
                throw new InvalidOperationException(
                    "Les tailles minimales de police doivent être " +
                    "positives et finies.");
            }
        }

        private static bool IsPositiveFinite(float value)
        {
            return value > 0f
                && !float.IsNaN(value)
                && !float.IsInfinity(value);
        }

        private static bool IsLayoutContainer(Control control)
        {
            return control is TableLayoutPanel
                || control is FlowLayoutPanel
                || control is SplitContainer
                || control is TabControl
                || control is TabPage;
        }

        private static bool IsFixedDialogLike(Form form)
        {
            return form.FormBorderStyle == FormBorderStyle.FixedDialog
                || form.FormBorderStyle == FormBorderStyle.FixedSingle
                || form.FormBorderStyle == FormBorderStyle.Fixed3D
                || form.FormBorderStyle == FormBorderStyle.FixedToolWindow;
        }

        private static bool IsInDesignMode(Control control)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return true;

            while (control != null)
            {
                if (control.Site != null && control.Site.DesignMode)
                    return true;

                control = control.Parent;
            }

            return false;
        }

        private static void SuspendRecursive(
            Control control,
            List<Control> suspended)
        {
            if (control == null || control.IsDisposed)
                return;

            control.SuspendLayout();
            suspended.Add(control);

            foreach (Control child in control.Controls)
                SuspendRecursive(child, suspended);
        }

        private static Padding ScalePadding(
            Padding padding,
            float scaleX,
            float scaleY)
        {
            return new Padding(
                ScaleInt(padding.Left, scaleX),
                ScaleInt(padding.Top, scaleY),
                ScaleInt(padding.Right, scaleX),
                ScaleInt(padding.Bottom, scaleY));
        }

        private static int ScaleInt(int value, float factor)
        {
            return (int)Math.Round(
                value * factor,
                MidpointRounding.AwayFromZero);
        }

        private static float Clamp(float value, float min, float max)
        {
            return value < min ? min : value > max ? max : value;
        }

        private void ThrowIfDisposed()
        {
            if (this.disposed)
                throw new ObjectDisposedException(
                    nameof(ResponsiveFormScaler));
        }

        public void Dispose()
        {
            if (this.disposed)
                return;

            this.disposed = true;

            this.DetachEvents();

            this.debounceTimer.Stop();
            this.debounceTimer.Tick -= this.DebounceTimerTick;
            this.debounceTimer.Dispose();

            // Restaurer toutes les références avant de libérer les polices.
            foreach (var pair in this.snapshots)
            {
                Control control = pair.Key;
                control.ControlAdded -= this.ControlAdded;

                bool restore = !control.IsDisposed && !control.Disposing;
                pair.Value.ReleaseFonts(restore);
            }

            foreach (ControlSnapshot snapshot in this.snapshots.Values)
                snapshot.Dispose();

            this.snapshots.Clear();
            this.excludedControls.Clear();
            this.excludedNames.Clear();
            this.headlineControls.Clear();
        }
    }
}