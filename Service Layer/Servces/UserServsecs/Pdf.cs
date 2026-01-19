using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Servces.UserServsecs
{
    public  class Pdf
    {
        /// <summary>
        /// داله اخراج تقرير
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="outputPath"></param>
        public  void GeneratePdfFromDataTable(DataTable dt, string outputPath, string textHeader)
        {
            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x =>
                        x.FontFamily("Cairo").FontSize(12));

                    page.Header()
                        .Text(textHeader)
                        .Bold().FontSize(16)
                        .AlignCenter();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            foreach (DataColumn col in dt.Columns)
                                columns.RelativeColumn();
                        });

                        // Header
                        table.Header(header =>
                        {
                            foreach (DataColumn col in dt.Columns)
                            {
                                header.Cell()
                                      .Background(Colors.Grey.Lighten2)
                                      .Padding(5)
                                      .AlignRight()
                                      .Text(col.ColumnName).Bold();
                            }
                        });

                        // Rows
                        foreach (DataRow row in dt.Rows)
                        {
                            foreach (var item in row.ItemArray)
                            {
                                table.Cell()
                                     .Padding(5)
                                     .AlignRight()
                                     .Text(item?.ToString());
                            }
                        }
                    });

                    // Footer: رقم الصفحة
                    page.Footer()
                        .AlignCenter()
                        .Element(container =>
                        {
                            container.Text(txt =>
                            {
                                txt.CurrentPageNumber();
                                txt.Span(" / ");
                                txt.TotalPages();
                            });
                        });
                });
            })
            .GeneratePdf(outputPath);
        }

    }
}
