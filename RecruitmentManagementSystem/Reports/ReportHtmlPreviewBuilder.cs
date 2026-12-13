using System;
using System.Data;
using System.Net;
using System.Text;

namespace RecruitmentManagementSystem.Reports
{
    public static class ReportHtmlPreviewBuilder
    {
        public static string BuildHtmlReport(string reportTitle, DataTable table, string generatedBy, DateTime fromDate, DateTime toDate)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><meta charset='utf-8'>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: 'Segoe UI', -apple-system, BlinkMacSystemFont, Arial, sans-serif; color: #1d1d1f; background-color: #ffffff; margin: 28px; }");
            sb.AppendLine(".header { border-bottom: 2px solid #0066cc; padding-bottom: 14px; margin-bottom: 20px; }");
            sb.AppendLine(".title { font-size: 20px; font-weight: 600; color: #1d1d1f; letter-spacing: -0.2px; }");
            sb.AppendLine(".meta { font-size: 12px; color: #6e6e73; margin-top: 6px; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; font-size: 12px; }");
            sb.AppendLine("th { background-color: #f5f5f7; color: #1d1d1f; font-weight: 600; text-align: left; padding: 9px 10px; border-bottom: 1px solid #d2d2d7; }");
            sb.AppendLine("td { border-bottom: 1px solid #e5e5ea; padding: 8px 10px; color: #1d1d1f; }");
            sb.AppendLine("tr:nth-child(even) { background-color: #fbfbfd; }");
            sb.AppendLine(".footer { margin-top: 20px; font-size: 11px; color: #86868b; }");
            sb.AppendLine("</style></head><body>");
            sb.AppendLine("<div class='header'>");
            sb.AppendLine("<div class='title'>" + WebUtility.HtmlEncode(reportTitle) + "</div>");
            sb.AppendLine("<div class='meta'>Period: " + fromDate.ToString("yyyy-MM-dd") + " to " + toDate.ToString("yyyy-MM-dd") +
                          " &bull; Prepared By: " + WebUtility.HtmlEncode(generatedBy) +
                          " &bull; Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "</div>");
            sb.AppendLine("</div>");

            sb.AppendLine("<table><thead><tr>");
            foreach (DataColumn col in table.Columns)
            {
                sb.Append("<th>").Append(WebUtility.HtmlEncode(col.ColumnName)).Append("</th>");
            }
            sb.AppendLine("</tr></thead><tbody>");

            if (table.Rows.Count == 0)
            {
                sb.AppendLine("<tr><td colspan='" + table.Columns.Count + "'>No records found for the selected date range.</td></tr>");
            }
            else
            {
                foreach (DataRow row in table.Rows)
                {
                    sb.Append("<tr>");
                    foreach (DataColumn col in table.Columns)
                    {
                        object val = row[col];
                        string formatted = val is DateTime dt
                            ? dt.ToString("yyyy-MM-dd")
                            : (val is decimal dec ? dec.ToString("N2") : Convert.ToString(val));
                        sb.Append("<td>").Append(WebUtility.HtmlEncode(formatted)).Append("</td>");
                    }
                    sb.AppendLine("</tr>");
                }
            }

            sb.AppendLine("</tbody></table>");
            sb.AppendLine("<div class='footer'>Recruitment Management System (VS2026 &bull; MySQL 8) &bull; Strongly-Typed DataSet: RecruitmentReportDataSet.xsd</div>");
            sb.AppendLine("</body></html>");
            return sb.ToString();
        }
    }
}
