using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace RecruitmentManagementSystem.Helpers
{
    public static class UiTheme
    {
        // Light-Neutral Apple-Inspired Palette (macOS Sequoia / Sonoma aesthetic)
        public static readonly Color CanvasBg = Color.FromArgb(245, 245, 247);          // #F5F5F7 Soft Alabaster
        public static readonly Color SidebarBg = Color.FromArgb(251, 251, 253);         // #FBFBFD Frosted Light Sidebar
        public static readonly Color SidebarHover = Color.FromArgb(242, 242, 247);      // #F2F2F7 Subtle Hover Pill
        public static readonly Color SidebarActiveBg = Color.FromArgb(232, 242, 255);   // #E8F2FF Tinted Blue Pill
        public static readonly Color SidebarActiveFg = Color.FromArgb(0, 102, 204);     // #0066CC Apple Blue
        public static readonly Color HeaderBg = Color.FromArgb(255, 255, 255);          // #FFFFFF Crisp Header
        public static readonly Color CardBg = Color.FromArgb(255, 255, 255);            // #FFFFFF Elevated Card
        public static readonly Color CardBorder = Color.FromArgb(229, 229, 234);        // #E5E5EA Hairline Border
        public static readonly Color InputBorder = Color.FromArgb(210, 210, 215);       // #D2D2D7 Input Hairline

        public static readonly Color PrimaryAccent = Color.FromArgb(0, 102, 204);       // #0066CC Apple Blue
        public static readonly Color PrimaryHover = Color.FromArgb(0, 82, 163);         // #0052A3 Deep Blue Hover
        public static readonly Color SuccessAccent = Color.FromArgb(30, 142, 62);       // #1E8E3E Emerald
        public static readonly Color SuccessHover = Color.FromArgb(24, 118, 51);
        public static readonly Color WarningAccent = Color.FromArgb(180, 83, 9);        // #B45309 Warm Amber
        public static readonly Color DangerAccent = Color.FromArgb(197, 34, 31);        // #C5221F Crimson
        public static readonly Color DangerHover = Color.FromArgb(165, 28, 25);
        public static readonly Color NeutralMuted = Color.FromArgb(134, 134, 139);      // #86868B Muted Gray
        public static readonly Color TextPrimary = Color.FromArgb(29, 29, 31);          // #1D1D1F Charcoal Ink
        public static readonly Color TextSecondary = Color.FromArgb(110, 110, 115);     // #6E6E73 Secondary Ink

        public static readonly Font PageTitleFont = new Font("Segoe UI Semibold", 15f, FontStyle.Regular);
        public static readonly Font SectionTitleFont = new Font("Segoe UI Semibold", 10.75f, FontStyle.Regular);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font BoldBodyFont = new Font("Segoe UI Semibold", 9.5f, FontStyle.Regular);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        public static readonly Font KpiValueFont = new Font("Segoe UI Semibold", 19.5f, FontStyle.Regular);

        public static bool IsDesignMode(Control control)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return true;

            Control current = control;
            while (current != null)
            {
                if (current.Site != null && current.Site.DesignMode)
                    return true;
                current = current.Parent;
            }
            return false;
        }

        public static void ApplyCardStyle(Panel panel)
        {
            if (panel == null)
                return;

            panel.BackColor = CardBg;
            panel.Paint -= CardPanel_Paint;
            panel.Paint += CardPanel_Paint;
        }

        private static void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            if (panel == null || panel.Width <= 1 || panel.Height <= 1)
                return;

            using (var pen = new Pen(CardBorder, 1f))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }

        public static void ApplyBottomDivider(Panel panel)
        {
            if (panel == null)
                return;

            panel.Paint -= BottomDivider_Paint;
            panel.Paint += BottomDivider_Paint;
        }

        private static void BottomDivider_Paint(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            if (panel == null)
                return;

            using (var pen = new Pen(CardBorder, 1f))
            {
                e.Graphics.DrawLine(pen, 0, panel.Height - 1, panel.Width, panel.Height - 1);
            }
        }

        public static void ApplyRightDivider(Panel panel)
        {
            if (panel == null)
                return;

            panel.Paint -= RightDivider_Paint;
            panel.Paint += RightDivider_Paint;
        }

        private static void RightDivider_Paint(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            if (panel == null)
                return;

            using (var pen = new Pen(CardBorder, 1f))
            {
                e.Graphics.DrawLine(pen, panel.Width - 1, 0, panel.Width - 1, panel.Height);
            }
        }

        public static void StylePrimaryButton(Button btn)
        {
            if (btn == null) return;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = PrimaryHover;
            btn.BackColor = PrimaryAccent;
            btn.ForeColor = Color.White;
            btn.Font = BoldBodyFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleSuccessButton(Button btn)
        {
            if (btn == null) return;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = SuccessHover;
            btn.BackColor = SuccessAccent;
            btn.ForeColor = Color.White;
            btn.Font = BoldBodyFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleDangerButton(Button btn)
        {
            if (btn == null) return;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = DangerHover;
            btn.BackColor = DangerAccent;
            btn.ForeColor = Color.White;
            btn.Font = BoldBodyFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleSecondaryButton(Button btn)
        {
            if (btn == null) return;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = InputBorder;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = SidebarHover;
            btn.BackColor = Color.White;
            btn.ForeColor = TextPrimary;
            btn.Font = BodyFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            if (grid == null)
                return;

            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(238, 238, 242);
            grid.EnableHeadersVisualStyles = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 36;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 247);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextSecondary;
            grid.ColumnHeadersDefaultCellStyle.Font = BoldBodyFont;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 242, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 73, 153);
            grid.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 252);
        }

        public static void AttachStatusBadgeFormatting(DataGridView grid, params string[] columnNames)
        {
            if (grid == null || columnNames == null || columnNames.Length == 0)
                return;

            grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
                    return;

                string colName = grid.Columns[e.ColumnIndex].Name;
                if (!columnNames.Contains(colName, StringComparer.OrdinalIgnoreCase))
                    return;

                string text = e.Value.ToString().Trim();
                if (string.IsNullOrEmpty(text))
                    return;

                Color bg;
                Color fg;
                if (IsPositiveBadge(text))
                {
                    bg = Color.FromArgb(230, 244, 234);
                    fg = Color.FromArgb(19, 115, 51);
                }
                else if (IsWarningBadge(text))
                {
                    bg = Color.FromArgb(254, 247, 224);
                    fg = Color.FromArgb(176, 96, 0);
                }
                else if (IsDangerBadge(text))
                {
                    bg = Color.FromArgb(252, 232, 230);
                    fg = Color.FromArgb(197, 34, 31);
                }
                else if (IsInfoBadge(text))
                {
                    bg = Color.FromArgb(232, 242, 255);
                    fg = Color.FromArgb(0, 102, 204);
                }
                else
                {
                    bg = Color.FromArgb(241, 243, 244);
                    fg = Color.FromArgb(95, 99, 104);
                }

                e.CellStyle.BackColor = bg;
                e.CellStyle.ForeColor = fg;
                e.CellStyle.Font = BoldBodyFont;
                e.CellStyle.SelectionBackColor = bg;
                e.CellStyle.SelectionForeColor = fg;
            };
        }

        private static bool IsPositiveBadge(string val)
        {
            return val.Equals("Open", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Shortlisted", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Completed", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Strong Hire", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Hire", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Hired", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Yes", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsInfoBadge(string val)
        {
            return val.Equals("Active", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Scheduled", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Offer", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Applied", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsWarningBadge(string val)
        {
            return val.Equals("Screening", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Interview", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Evaluation", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Hold", StringComparison.OrdinalIgnoreCase)
                || val.Equals("On Hold", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Rescheduled", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Next Round", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsDangerBadge(string val)
        {
            return val.Equals("Rejected", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Do Not Hire", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Cancelled", StringComparison.OrdinalIgnoreCase)
                || val.Equals("No-Show", StringComparison.OrdinalIgnoreCase)
                || val.Equals("Closed", StringComparison.OrdinalIgnoreCase);
        }
    }
}
