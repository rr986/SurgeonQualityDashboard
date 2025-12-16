public class ProcedureCase : BaseEntity
{
    // Ownership
    public Guid SurgeonId { get; private set; }
    public DateTime ProcedureDate { get; private set; }

    // Source provenance
    //public SourceRecord Source { get; private set; }

    // Editable fields
    //public EditableText Indications { get; private set; }
   // public EditableText ProcedurePerformed { get; private set; }

    // Complication fields
    public bool HasComplication { get; private set; } = false;
    //public EditableText? ComplicationDescription { get; private set; }
    public Guid? ClassificationId { get; private set; }  // maps to ComplicationClassification

    // Score (0/1/2) set by quality; null until reviewed
    //public CaseScore? Score { get; private set; }

    //public ReviewStatus Status { get; private set; } = ReviewStatus.Imported;

    /*private ProcedureCase() {  // EF
        Source = new SourceRecord(SourceSystem.Unknown, "");
        Indications = new EditableText("");
        ProcedurePerformed = new EditableText("");
    }

    public ProcedureCase(
        Guid surgeonId,
        DateOnly procedureDate,
        SourceRecord source,
        EditableText indications,
        EditableText procedurePerformed)
    {
        SurgeonId = surgeonId;
        ProcedureDate = procedureDate;
        Source = source;
        Indications = indications;
        ProcedurePerformed = procedurePerformed;
    }

    // Surgeon/Quality can override free-text fields
    public void OverrideIndications(string? text)
    {
        Indications.SetOverride(text);
        Status = ReviewStatus.EditedBySurgeon;
        Touch();
    }

    public void OverrideProcedurePerformed(string? text)
    {
        ProcedurePerformed.SetOverride(text);
        Status = ReviewStatus.EditedBySurgeon;
        Touch();
    }

    // Complication workflow
    public void SetComplication(bool hasComplication, string? description = null, Guid? classificationId = null)
    {
        HasComplication = hasComplication;
        if (hasComplication)
        {
            ComplicationDescription ??= new EditableText(description ?? "");
            ComplicationDescription.SetOverride(description); // allow editing
            ClassificationId = classificationId;              // optional until chosen
        }
        else
        {
            ComplicationDescription = null;
            ClassificationId = null;
        }
        Touch();
    }

    // Scoring by quality rep
    public void SetScore(CaseScore? score)
    {
        Score = score;
        Status = ReviewStatus.ReviewedByQuality;
        Touch();
    }

    public void SetClassification(Guid? classificationId)
    {
        ClassificationId = classificationId;
        Status = ReviewStatus.ReviewedByQuality;
        Touch();
    }

    public void Lock()
    {
        Status = ReviewStatus.Locked;
        Touch();
    }
    */
}