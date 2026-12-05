namespace MarkdownConverter.Platform;

public interface IActiveOperationState
{
    bool IsOperationActive { get; }
}
