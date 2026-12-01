using System.Collections.Generic;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Sigesoft.Node.WinClient.BE;

namespace NetPdf
{
    public class Informe_Radiologico_Lumina
    {
        public static void CreateInforme_Radiologico(string filePDF,
          PacientList datosPac,
          organizationDto infoEmpresaPropietaria, PacientList filiationData,
          List<ServiceComponentList> serviceComponent, UsuarioGrabo DatosGrabo)
        {
            Document document = new Document(PageSize.A4, 30f, 30f, 75f, 65f);
            document.SetPageSize(iTextSharp.text.PageSize.A4);

            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePDF, FileMode.Create));
            pdfPage_NEW page = new pdfPage_NEW();
            page.Title = string.Empty;
            writer.PageEvent = page;
            document.Open();

            #region Fonts
            Font fontTitle1 = FontFactory.GetFont("Calibri", 12, iTextSharp.text.Font.BOLD, new BaseColor(System.Drawing.Color.Black));
            Font fontTitleTable = FontFactory.GetFont("Calibri", 6, iTextSharp.text.Font.BOLD, new BaseColor(System.Drawing.Color.Black));
            Font fontColumnValue = FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.NORMAL, new BaseColor(System.Drawing.Color.Black));
            Font fontColumnValueBold = FontFactory.GetFont("Calibri", 9, iTextSharp.text.Font.BOLD, new BaseColor(System.Drawing.Color.Black));
            #endregion

            #region Datos
            if (datosPac == null) datosPac = new PacientList();
            if (filiationData == null) filiationData = new PacientList();

            string n_Placa = "- - -", informe = "- - -", conclusiones = "- - -";
            ServiceComponentList informe_radiologico = serviceComponent == null ? null : serviceComponent.Find(p => p.v_ComponentId == Sigesoft.Common.Constants.INFORME_RADIOLOGICO_ID);
            if (informe_radiologico != null && informe_radiologico.ServiceComponentFields != null)
            {
                n_Placa = ValorCampo(informe_radiologico, Sigesoft.Common.Constants.INFORME_RADIOLOGICO_N_PLACA);
                informe = ValorCampo(informe_radiologico, Sigesoft.Common.Constants.INFORME_RADIOLOGICO_DESCRIPCION);
                conclusiones = ValorCampo(informe_radiologico, Sigesoft.Common.Constants.INFORME_RADIOLOGICO_CONCLUSIONES);
            }

            string tipodoc = "DOCUMENTO";
            if (datosPac.i_DocTypeId == 1) { tipodoc = "DNI"; }
            else if (datosPac.i_DocTypeId == 2) { tipodoc = "PASAPORTE"; }
            else if (datosPac.i_DocTypeId == 3) { tipodoc = "LICENCIA DE CONDUCIR"; }
            else if (datosPac.i_DocTypeId == 4) { tipodoc = "CARNET DE EXTRANJERÍA"; }

            string nombre = ((datosPac.v_FirstName ?? "") + " " + (datosPac.v_FirstLastName ?? "") + " " + (datosPac.v_SecondLastName ?? "")).Trim();
            string fecha = datosPac.FechaServicio == null ? "" : datosPac.FechaServicio.Value.ToString("dd/MM/yyyy");
            #endregion

            #region TÍTULO
            var cellsTit = new List<PdfPCell>()
            {
                new PdfPCell(new Phrase("INFORME RADIOLÓGICO", fontTitle1)) { HorizontalAlignment = Element.ALIGN_CENTER, VerticalAlignment = Element.ALIGN_MIDDLE, MinimumHeight = 30f, Border = PdfPCell.NO_BORDER },
            };
            document.Add(HandlingItextSharp.GenerateTableFromCells(cellsTit, new float[] { 100f }, null, fontTitleTable));
            #endregion

            #region Datos del paciente
            var cells = new List<PdfPCell>()
            {
                Etiqueta("APELLIDOS Y NOMBRES:", fontColumnValueBold), Valor(nombre, fontColumnValue, 3),
                Etiqueta(tipodoc + ":", fontColumnValueBold), Valor(datosPac.v_DocNumber, fontColumnValue),
                Etiqueta("EDAD:", fontColumnValueBold), Valor(datosPac.Edad.HasValue ? datosPac.Edad.Value + " años" : "", fontColumnValue),
                Etiqueta("SEXO:", fontColumnValueBold), Valor(datosPac.Genero, fontColumnValue, 3),
                Etiqueta("EMPRESA:", fontColumnValueBold), Valor(datosPac.Empresa, fontColumnValue, 3),
                Etiqueta("FECHA:", fontColumnValueBold), Valor(fecha, fontColumnValue),
                Etiqueta("N° DE PLACA:", fontColumnValueBold), Valor(n_Placa, fontColumnValue),
            };
            document.Add(HandlingItextSharp.GenerateTableFromCells(cells, new float[] { 22f, 28f, 22f, 28f }, null, fontTitleTable));
            #endregion

            #region Informe y conclusiones
            cells = new List<PdfPCell>()
            {
                new PdfPCell(new Phrase("\nLA RADIOGRAFÍA MUESTRA:", fontColumnValueBold)) { Border = PdfPCell.NO_BORDER, MinimumHeight = 20f },
                new PdfPCell(new Phrase(informe, fontColumnValue)) { Border = PdfPCell.NO_BORDER, MinimumHeight = 60f, PaddingLeft = 10f },
                new PdfPCell(new Phrase("\nCONCLUSIONES:", fontColumnValueBold)) { Border = PdfPCell.NO_BORDER, MinimumHeight = 20f },
                new PdfPCell(new Phrase(conclusiones, fontColumnValue)) { Border = PdfPCell.NO_BORDER, MinimumHeight = 40f, PaddingLeft = 10f },
            };
            document.Add(HandlingItextSharp.GenerateTableFromCells(cells, new float[] { 100f }, null, fontTitleTable));
            #endregion

            #region Firma del médico
            PdfPCell cellFirma;
            if (DatosGrabo != null && DatosGrabo.Firma != null)
                cellFirma = new PdfPCell(HandlingItextSharp.GetImage(DatosGrabo.Firma, null, null, 120, 50));
            else
                cellFirma = new PdfPCell(new Phrase(" ", fontColumnValue));
            cellFirma.HorizontalAlignment = Element.ALIGN_CENTER;
            cellFirma.VerticalAlignment = Element.ALIGN_MIDDLE;
            cellFirma.FixedHeight = 60f;
            cellFirma.Border = PdfPCell.NO_BORDER;

            string medico = DatosGrabo == null ? "" : (DatosGrabo.Nombre ?? "") + (string.IsNullOrEmpty(DatosGrabo.CMP) ? "" : "\nCMP: " + DatosGrabo.CMP);

            cells = new List<PdfPCell>()
            {
                new PdfPCell(new Phrase(" ", fontColumnValue)) { Border = PdfPCell.NO_BORDER, MinimumHeight = 40f },
                new PdfPCell(new Phrase(" ", fontColumnValue)) { Border = PdfPCell.NO_BORDER, MinimumHeight = 40f },
                new PdfPCell(new Phrase(" ", fontColumnValue)) { Border = PdfPCell.NO_BORDER },
                cellFirma,
                new PdfPCell(new Phrase(" ", fontColumnValue)) { Border = PdfPCell.NO_BORDER },
                new PdfPCell(new Phrase("FIRMA Y SELLO DEL MÉDICO\n" + medico, fontColumnValueBold)) { HorizontalAlignment = Element.ALIGN_CENTER, Border = PdfPCell.TOP_BORDER },
            };
            document.Add(HandlingItextSharp.GenerateTableFromCells(cells, new float[] { 55f, 45f }, null, fontTitleTable));
            #endregion

            document.Close();
            writer.Close();
            writer.Dispose();
        }

        private static string ValorCampo(ServiceComponentList componente, string fieldId)
        {
            var campo = componente.ServiceComponentFields.Find(p => p.v_ComponentFieldsId == fieldId);
            return campo == null || string.IsNullOrWhiteSpace(campo.v_Value1) ? "- - -" : campo.v_Value1;
        }

        private static PdfPCell Etiqueta(string texto, Font font)
        {
            return new PdfPCell(new Phrase(texto, font)) { HorizontalAlignment = Element.ALIGN_LEFT, VerticalAlignment = Element.ALIGN_MIDDLE, MinimumHeight = 18f, Border = PdfPCell.NO_BORDER };
        }

        private static PdfPCell Valor(string texto, Font font, int colspan = 1)
        {
            return new PdfPCell(new Phrase(texto ?? "", font)) { Colspan = colspan, HorizontalAlignment = Element.ALIGN_LEFT, VerticalAlignment = Element.ALIGN_MIDDLE, MinimumHeight = 18f, Border = PdfPCell.BOTTOM_BORDER };
        }
    }
}
