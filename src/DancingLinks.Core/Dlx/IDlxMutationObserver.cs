namespace DancingLinks.Dlx;

internal interface IDlxMutationObserver
{
    void ColumnCovered(DlxColumnHeader column);

    void NodeRemoved(DlxNode node);

    void NodeRestored(DlxNode node);

    void ColumnUncovered(DlxColumnHeader column);
}
