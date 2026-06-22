namespace PdfForms.Web.Services;

/// <summary>Harness configuration (bound from the "PdfForms" section of appsettings).</summary>
public sealed class PdfFormsOptions
{
    /// <summary>Folder of blank source PDFs. Relative paths resolve against the content root.</summary>
    public string BlankPdfDir { get; set; } = "../../example";

    /// <summary>Folder where saved session JSON files live. Relative to the content root.</summary>
    public string SessionDir { get; set; } = "App_Data/sessions";
}
