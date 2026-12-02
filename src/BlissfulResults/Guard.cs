using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BlissfulResults;

/// <summary>
///     Null checks at the library boundary that keep a member expression-bodied: each overload checks
///     the receiver and the given arguments, then hands the receiver back to continue the expression.
/// </summary>
/// <remarks>
///     The guard has to sit on whatever the expression evaluates first, so every argument is checked
///     before anything runs — a check placed where an argument is used would only run on the track
///     that uses it. The parameter names come from <see cref="CallerArgumentExpressionAttribute" />.
/// </remarks>
internal static class Guard
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TReceiver GuardNotNull<TReceiver>(
        [NotNull] this TReceiver receiver,
        [CallerArgumentExpression(nameof(receiver))] string? receiverName = null)
    {
        ThrowIfNull(receiver, receiverName);
        return receiver;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TReceiver GuardNotNull<TReceiver>(
        [NotNull] this TReceiver receiver,
        [NotNull] object? argument,
        [CallerArgumentExpression(nameof(receiver))] string? receiverName = null,
        [CallerArgumentExpression(nameof(argument))] string? argumentName = null)
    {
        ThrowIfNull(receiver, receiverName);
        ThrowIfNull(argument, argumentName);
        return receiver;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TReceiver GuardNotNull<TReceiver>(
        [NotNull] this TReceiver receiver,
        [NotNull] object? first,
        [NotNull] object? second,
        [CallerArgumentExpression(nameof(receiver))] string? receiverName = null,
        [CallerArgumentExpression(nameof(first))] string? firstName = null,
        [CallerArgumentExpression(nameof(second))] string? secondName = null)
    {
        ThrowIfNull(receiver, receiverName);
        ThrowIfNull(first, firstName);
        ThrowIfNull(second, secondName);
        return receiver;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TReceiver GuardNotNull<TReceiver>(
        [NotNull] this TReceiver receiver,
        [NotNull] object? first,
        [NotNull] object? second,
        [NotNull] object? third,
        [CallerArgumentExpression(nameof(receiver))] string? receiverName = null,
        [CallerArgumentExpression(nameof(first))] string? firstName = null,
        [CallerArgumentExpression(nameof(second))] string? secondName = null,
        [CallerArgumentExpression(nameof(third))] string? thirdName = null)
    {
        ThrowIfNull(receiver, receiverName);
        ThrowIfNull(first, firstName);
        ThrowIfNull(second, secondName);
        ThrowIfNull(third, thirdName);
        return receiver;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ThrowIfNull<T>([NotNull] T value, string? name)
    {
        if (value is null)
        {
            Throw(name);
        }
    }

    [DoesNotReturn]
    private static void Throw(string? name)
        => throw new ArgumentNullException(name);
}
