using System.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace StudentManagement.Desktop;

internal static class PremiumPdfExports
{
    private const string Navy="#0E2554";
    private const string Teal="#00796B";
    private const string Purple="#6D4BC3";
    private const string Blue="#1689C4";
    private const string Orange="#D87922";
    private const string Text="#0F172A";
    private const string Muted="#64748B";
    private const string Line="#D7E0E8";
    private const string Soft="#F4F8FB";

    public static void ExportSearchStudentsPdf(
        string filePath,
        IReadOnlyList<StudentRecord> rows,
        string filterSummary,
        string schoolName)
    {
        QuestPDF.Settings.License=LicenseType.Community;
        schoolName=string.IsNullOrWhiteSpace(schoolName)?"Student Management":schoolName.Trim();

        var longestName=rows.Select(x=>(x.Name??"").Trim().Length).DefaultIfEmpty(12).Max();
        var nameWeight=Math.Clamp(2.8f+(longestName-18)*0.055f,2.8f,4.8f);

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A3.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(x=>x.FontSize(9.2f).FontColor(Text));

                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text(schoolName).FontSize(20).Bold().FontColor(Navy);
                    col.Item().PaddingTop(2).AlignCenter().Text("STUDENT SEARCH").FontSize(12).SemiBold().FontColor(Teal);
                    col.Item().PaddingTop(4).AlignCenter().Text(filterSummary).FontSize(9.5f).FontColor(Muted);
                    col.Item().PaddingTop(2).AlignCenter()
                        .Text($"Students: {rows.Count:#,0}    |    Exported: {DateTime.Now:dd/MM/yyyy hh:mm tt}")
                        .FontSize(8.5f).FontColor(Muted);
                    col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Line);
                });

                page.Content().PaddingTop(8).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1.05f); // Student No
                        columns.RelativeColumn(nameWeight);
                        columns.RelativeColumn(0.82f); // Gender
                        columns.RelativeColumn(1.30f); // Iquama
                        columns.RelativeColumn(1.22f); // DOB
                        columns.RelativeColumn(0.82f); // Grade
                        columns.RelativeColumn(0.72f); // Room
                    });

                    table.Header(header =>
                    {
                        PdfHeader(header.Cell(),"Student No");
                        PdfHeader(header.Cell(),"Name");
                        PdfHeader(header.Cell(),"Gender");
                        PdfHeader(header.Cell(),"Iquama");
                        PdfHeader(header.Cell(),"Date of Birth");
                        PdfHeader(header.Cell(),"Grade");
                        PdfHeader(header.Cell(),"Room");
                    });

                    var rowIndex=0;
                    foreach(var s in rows)
                    {
                        rowIndex++;
                        var alt=rowIndex%2==0;
                        PdfCell(table.Cell(),s.StudentNo,false,alt);
                        PdfCell(table.Cell(),s.Name,true,alt);
                        PdfCell(table.Cell(),s.Gender,false,alt);
                        PdfCell(table.Cell(),s.Iquama,false,alt);
                        PdfCell(table.Cell(),s.DateOfBirth,false,alt);
                        PdfCell(table.Cell(),s.Grade,false,alt);
                        PdfCell(table.Cell(),s.Room,false,alt);
                    }
                });

                AddFooter(page);
            });
        }).GeneratePdf(filePath);
    }

    public static void ExportDashboardPdf(
        string filePath,
        DataTable filtered,
        string filterSummary,
        string schoolName)
    {
        QuestPDF.Settings.License=LicenseType.Community;
        schoolName=string.IsNullOrWhiteSpace(schoolName)?"Student Management":schoolName.Trim();

        var data=filtered.Rows.Cast<DataRow>().ToList();
        var total=data.Count;
        var male=data.Count(IsMale);
        var female=data.Count(IsFemale);

        var grades=data
            .GroupBy(r=>S(r,"Grade"))
            .Where(g=>!string.IsNullOrWhiteSpace(g.Key))
            .OrderBy(g=>g.Key)
            .Select(g=>new Dist(g.Key,g.Count()))
            .ToList();

        var rooms=data
            .GroupBy(r=>S(r,"Room"))
            .Where(g=>!string.IsNullOrWhiteSpace(g.Key))
            .OrderBy(g=>g.Key)
            .Select(g=>new Dist(g.Key,g.Count()))
            .ToList();

        var gradeSummary=data
            .GroupBy(r=>S(r,"Grade"))
            .Where(g=>!string.IsNullOrWhiteSpace(g.Key))
            .OrderBy(g=>g.Key)
            .Select(g =>
            {
                var gt=g.Count();
                var gm=g.Count(IsMale);
                var gf=g.Count(IsFemale);
                return new GradeLine(
                    g.Key,gm,gt>0?100.0*gm/gt:0,
                    gf,gt>0?100.0*gf/gt:0,
                    gt,total>0?100.0*gt/total:0);
            })
            .ToList();

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A3.Landscape());
                page.Margin(18);
                page.DefaultTextStyle(x=>x.FontSize(8.8f).FontColor(Text));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item().Text(schoolName).FontSize(18).Bold().FontColor(Navy);
                            left.Item().Text("STUDENT DASHBOARD").FontSize(11).SemiBold().FontColor(Teal);
                        });
                        row.ConstantItem(360).AlignRight().Column(right =>
                        {
                            right.Item().AlignRight().Text(filterSummary).FontSize(8.5f).FontColor(Muted);
                            right.Item().AlignRight().Text($"Exported: {DateTime.Now:dd/MM/yyyy hh:mm tt}").FontSize(8f).FontColor(Muted);
                        });
                    });
                    col.Item().PaddingTop(7).LineHorizontal(1).LineColor(Line);
                });

                page.Content().PaddingTop(8).Column(content =>
                {
                    content.Item().Row(row =>
                    {
                        Kpi(row.RelativeItem(),"TOTAL STUDENTS",total.ToString("#,0"),Navy);
                        Kpi(row.RelativeItem(),"MALE",$"{male:#,0}  ·  {(total>0?100.0*male/total:0):0.0}%",Teal);
                        Kpi(row.RelativeItem(),"FEMALE",$"{female:#,0}  ·  {(total>0?100.0*female/total:0):0.0}%","#C63F77");
                        Kpi(row.RelativeItem(),"GRADES",grades.Count.ToString("#,0"),Purple);
                        Kpi(row.RelativeItem(),"ROOMS",rooms.Count.ToString("#,0"),Blue);
                    });

                    content.Item().PaddingTop(10).Row(row =>
                    {
                        row.RelativeItem(0.80f).PaddingRight(5).Column(left =>
                        {
                            left.Item().Element(x=>SectionTitle(x,"GENDER DISTRIBUTION","Student composition",Teal));
                            left.Item().PaddingTop(5).Element(x=>PercentLine(x,"Male",male,total,Teal));
                            left.Item().PaddingTop(4).Element(x=>PercentLine(x,"Female",female,total,"#C63F77"));

                            left.Item().PaddingTop(12).Element(x=>SectionTitle(x,"ROOM DISTRIBUTION","Share of current filtered population",Blue));
                            foreach(var item in rooms)
                                left.Item().PaddingTop(4).Element(x=>DistLine(x,item,total,Blue));
                        });

                        row.RelativeItem(0.94f).PaddingHorizontal(5).Column(mid =>
                        {
                            mid.Item().Element(x=>SectionTitle(x,"GRADE DISTRIBUTION","Share of current filtered population",Purple));
                            foreach(var item in grades)
                                mid.Item().PaddingTop(4).Element(x=>DistLine(x,item,total,Purple));
                        });

                        row.RelativeItem(1.36f).PaddingLeft(5).Column(right =>
                        {
                            right.Item().Element(x=>SectionTitle(x,"GRADE SUMMARY","Male, female, total and percentage",Orange));
                            right.Item().PaddingTop(5).Table(table =>
                            {
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.RelativeColumn(1.05f);
                                    cols.RelativeColumn(0.78f);
                                    cols.RelativeColumn(1.00f);
                                    cols.RelativeColumn(0.88f);
                                    cols.RelativeColumn(1.08f);
                                    cols.RelativeColumn(0.76f);
                                    cols.RelativeColumn(1.02f);
                                });

                                table.Header(header =>
                                {
                                    PdfHeader(header.Cell(),"Grade");
                                    PdfHeader(header.Cell(),"Male");
                                    PdfHeader(header.Cell(),"Male %");
                                    PdfHeader(header.Cell(),"Female");
                                    PdfHeader(header.Cell(),"Female %");
                                    PdfHeader(header.Cell(),"Total");
                                    PdfHeader(header.Cell(),"Share %");
                                });

                                var index=0;
                                foreach(var g in gradeSummary)
                                {
                                    index++;
                                    var alt=index%2==0;
                                    PdfCell(table.Cell(),g.Grade,false,alt);
                                    PdfCell(table.Cell(),g.Male.ToString("#,0"),false,alt);
                                    PdfCell(table.Cell(),$"{g.MalePct:0.0}%",false,alt);
                                    PdfCell(table.Cell(),g.Female.ToString("#,0"),false,alt);
                                    PdfCell(table.Cell(),$"{g.FemalePct:0.0}%",false,alt);
                                    PdfCell(table.Cell(),g.Total.ToString("#,0"),false,alt);
                                    PdfCell(table.Cell(),$"{g.SharePct:0.0}%",false,alt);
                                }
                            });
                        });
                    });
                });

                AddFooter(page);
            });
        }).GeneratePdf(filePath);
    }

    private static void SectionTitle(IContainer container,string title,string subtitle,string accent)
    {
        container.BorderBottom(1).BorderColor(Line).PaddingBottom(5).Row(row =>
        {
            row.ConstantItem(5).Background(accent);
            row.RelativeItem().PaddingLeft(8).Column(col =>
            {
                col.Item().Text(title).FontSize(10).SemiBold().FontColor(Navy);
                col.Item().Text(subtitle).FontSize(7.5f).FontColor(Muted);
            });
        });
    }

    private static void DistLine(IContainer container,Dist item,int total,string accent)
    {
        var pct=total>0?100.0*item.Count/total:0;
        container.Row(row =>
        {
            row.ConstantItem(54).AlignMiddle().Text(item.Label).FontSize(8).SemiBold().FontColor("#475569");
            row.RelativeItem().PaddingHorizontal(5).AlignMiddle().Row(bar =>
            {
                var p=(float)Math.Clamp(pct,0.1,99.9);
                bar.RelativeItem(p).Height(7).Background(accent);
                bar.RelativeItem(100-p).Height(7).Background("#EDF2F6");
            });
            row.ConstantItem(72).AlignMiddle().AlignRight().Text($"{item.Count:#,0} · {pct:0.0}%").FontSize(8).SemiBold().FontColor(Navy);
        });
    }

    private static void PercentLine(IContainer container,string label,int value,int total,string accent)
        =>DistLine(container,new Dist(label,value),total,accent);

    private static void Kpi(IContainer container,string label,string value,string accent)
    {
        container.PaddingHorizontal(4).Border(1).BorderColor(Line).Background("#FFFFFF").Padding(9).Column(col =>
        {
            col.Item().Text(label).FontSize(7.5f).SemiBold().FontColor(Muted);
            col.Item().PaddingTop(2).Text(value).FontSize(15).Bold().FontColor(accent);
        });
    }

    private static void PdfHeader(IContainer container,string text)
    {
        container.Background(Navy).Border(0.5f).BorderColor("#FFFFFF")
            .PaddingVertical(4).PaddingHorizontal(3).AlignCenter()
            .Text(text).FontColor("#FFFFFF").FontSize(8.2f).SemiBold();
    }

    private static void PdfCell(IContainer container,string? text,bool left,bool alt)
    {
        var cell=container.Background(alt?Soft:"#FFFFFF")
            .BorderBottom(0.5f).BorderColor(Line)
            .PaddingVertical(3.2f).PaddingHorizontal(3);

        if(left)
            cell.AlignLeft().Text(text??"").FontSize(8.4f).FontColor(Text);
        else
            cell.AlignCenter().Text(text??"").FontSize(8.3f).FontColor(Text);
    }

    private static void AddFooter(PageDescriptor page)
    {
        // Dedicated footer height keeps the e-signature completely outside report content.
        page.Footer().PaddingTop(4).Height(46).Row(row =>
        {
            row.ConstantItem(112)
                .Height(40)
                .AlignBottom()
                .Image(SignatureAsset.Bytes)
                .FitArea();

            row.RelativeItem()
                .PaddingLeft(8)
                .AlignBottom()
                .Text("Student Management")
                .FontSize(7.5f)
                .FontColor(Muted);

            row.ConstantItem(92)
                .AlignBottom()
                .AlignRight()
                .DefaultTextStyle(style=>style.FontSize(7.5f).FontColor(Muted))
                .Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" of ");
                    text.TotalPages();
                });
        });
    }

    private static string S(DataRow r,string c)
        =>r.Table.Columns.Contains(c)?Convert.ToString(r[c])?.Trim()??"":"";

    private static bool IsMale(DataRow r)
    {
        var v=S(r,"Gender");
        return v.Equals("M",StringComparison.OrdinalIgnoreCase)
            ||v.Equals("Male",StringComparison.OrdinalIgnoreCase)
            ||v.Equals("Boy",StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsFemale(DataRow r)
    {
        var v=S(r,"Gender");
        return v.Equals("F",StringComparison.OrdinalIgnoreCase)
            ||v.Equals("Female",StringComparison.OrdinalIgnoreCase)
            ||v.Equals("Girl",StringComparison.OrdinalIgnoreCase);
    }

    private sealed record Dist(string Label,int Count);
    private sealed record GradeLine(string Grade,int Male,double MalePct,int Female,double FemalePct,int Total,double SharePct);
}
