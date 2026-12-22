namespace ZpiConnect.Domain.Entities.Projects;

/// <summary>
/// Reprezentuje prezentację multimedialną projektu wraz ze zgodą na publikację w galerii.
/// </summary>
public class MultimediaPresentation : ProjectFile
{
    /// <summary>Informacja, czy zespół wyraził zgodę na publiczne udostępnienie prezentacji.</summary>
    public bool ShareConsent { get; set; }
}
