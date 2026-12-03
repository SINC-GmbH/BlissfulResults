namespace BlissfulResults;

/// <summary>
///     The error codes the library reports itself, such as <see cref="ErrorCode.None" /> and
///     <see cref="ErrorCode.Multiple" />.
/// </summary>
/// <remarks>
///     A separate type, because record equality includes the type: a code a consumer creates with the
///     same text can never equal one of these, and only the library can construct them.
/// </remarks>
internal sealed record InternalErrorCode : ErrorCode
{
    internal InternalErrorCode(string value)
        : base(value, skipValidation: true)
    {
    }
}
