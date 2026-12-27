// Only the exception factory for the unused IniSection.Builder.ToString path
// is substituted. The INI parser, version inspection and file repair are real.
global using Snap.Hutao.Extended.Extension;

namespace Snap.Hutao.Extended.Core.ExceptionService;

internal static class HutaoException
{
    public static InvalidOperationException InvalidOperation(string message)
    {
        return new(message);
    }

    public static NotSupportedException NotSupported()
    {
        return new();
    }
}
