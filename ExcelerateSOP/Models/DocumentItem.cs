namespace ExcelerateSOP.Models;

/// <summary>
/// Represents a document or folder item retrieved from a SharePoint document library.
/// </summary>
public class DocumentItem
{
    /// <summary>Gets or sets the unique Graph item identifier.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Gets or sets the parent drive identifier. Used to call the Graph preview API.</summary>
    public string DriveId { get; set; } = string.Empty;

    /// <summary>Gets or sets the display name of the file or folder.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the browser-accessible URL to the item in SharePoint.</summary>
    public string WebUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the URL suitable for embedding in an &lt;iframe&gt;.
    /// For SharePoint-hosted files this is the WebUrl with <c>?web=1</c> appended,
    /// which renders the SharePoint Online viewer inside the iframe using the
    /// user's existing SharePoint session.
    /// </summary>
    public string EmbedUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the category of the item.
    /// For folders this is "Folder"; for files it is the uppercased file extension (e.g. "PDF", "DOCX").
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets the UTC date and time the item was created.</summary>
    public DateTime? CreatedDate { get; set; }

    /// <summary>Gets or sets the UTC date and time the item was last modified.</summary>
    public DateTime? ModifiedDate { get; set; }

    /// <summary>Gets or sets the display name of the user who created the item.</summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>Gets or sets the size of the item in bytes. Null for folders.</summary>
    public long? Size { get; set; }

    // ?? SharePoint custom metadata columns ????????????????????????????????
    /// <summary>Maps to the SharePoint "Process" column.</summary>
    public string Process { get; set; } = string.Empty;

    /// <summary>Maps to the SharePoint "Subprocess" column.</summary>
    public string SubProcess { get; set; } = string.Empty;

    /// <summary>Maps to the SharePoint "LOB_x002F_Segment" column (LOB/Segment).</summary>
    public string LobSegment { get; set; } = string.Empty;

    /// <summary>Maps to the SharePoint "ContentType" column.</summary>
    public string DocContentType { get; set; } = string.Empty;

    /// <summary>Maps to the SharePoint "Owner" column.</summary>
    public string Owner { get; set; } = string.Empty;
}
