using System.Net;
using Contracts.Analysis;

namespace ApiGateway.Rendering;


public static class ReportHtmlRenderer
{
    // Строит HTML-страницу с карточками билдов
    public static string Render(string assignmentId, List<BuildReportResponse> reports)
    {
        var cards = string.Concat(reports.OrderBy(r => r.StudentName).Select(Card));
        var ok = reports.Count(r => r.Success);

        return $"<html><head><meta charset='utf-8'><title>ВышBuild</title></head>" +
               $"<body style='font-family:sans-serif;background:#f3f5f7;max-width:700px;margin:30px auto'>" +
               $"<h2>ВышBuild: {WebUtility.HtmlEncode(assignmentId)}</h2>" +
               $"<p>Зелёных: {ok} из {reports.Count}</p>{cards}</body></html>";
    }
    
    // Страница с одной карточкой: результат одной сдачи (для студента)
    public static string RenderSingle(BuildReportResponse report)
    {
        return $"<html><head><meta charset='utf-8'><title>ВышBuild: результат</title></head>" +
               $"<body style='font-family:sans-serif;background:#f3f5f7;max-width:700px;margin:30px auto'>" +
               $"<h2>ВышBuild: {WebUtility.HtmlEncode(report.AssignmentId)}</h2>" +
               Card(report) +
               $"<p><small>Номер сдачи: {report.SubmissionId}</small></p>" +
               $"</body></html>";
    }
    
    // Одна карточка: зелёная для успешной проверки, красная для неуспешной
    private static string Card(BuildReportResponse r)
    {
        var color = r.Success ? "#308446" : "#d64545";
        var title = r.Success ? "SUCCESS" : "FAILED";
        return $"<div style='border-left:8px solid {color};background:#fff;padding:12px 16px;margin:10px 0;border-radius:6px;box-shadow:0 1px 4px #0002'>" +
               $"<b>{WebUtility.HtmlEncode(r.StudentName)}</b> <span style='color:{color}'>{title}</span><br>" +
               $"<small>{WebUtility.HtmlEncode(r.Details)}<br>{r.CreatedAt:yyyy-MM-dd HH:mm:ss} UTC</small></div>";
    }
}