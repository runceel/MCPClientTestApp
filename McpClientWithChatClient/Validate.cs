using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McpClientWithChatClient;
internal static class Validate
{
    public static void NotNull<T>([NotNull]T? value) where T : class
    {
        if (value is null)
        {
            throw new InvalidOperationException("Value cannot be null.");
        }
    }

    public static void NotNullOrEmpty([NotNull]string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new InvalidOperationException("Value cannot be null or empty.");
        }
    }
}
