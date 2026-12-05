using System.Collections.Generic;
using System.Linq;

namespace MarkdownConverter.Platform;

public static class ActiveOperationGuard
{
    public static bool CanExit(IEnumerable<IActiveOperationState> operations) =>
        !operations.Any(operation => operation.IsOperationActive);
}
