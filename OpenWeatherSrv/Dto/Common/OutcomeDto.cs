namespace OpenWeatherSrv.Dto.Common;

/// <summary>
/// Returned on error responses to communicate what went wrong.
/// On success, data is returned directly without this wrapper.
/// </summary>
public class OutcomeDto
{
    /// <summary>
    /// Human-readable error message.
    /// Value is "No errors, everything went well." when no error occurred.
    /// </summary>
    public string ErrorMessage { get; init; }

    /// <summary>
    /// Initializes a new instance of <see cref="OutcomeDto"/>.
    /// </summary>
    /// <param name="errorMessage">The error message. Defaults to a success message if null.</param>
    public OutcomeDto(string? errorMessage = null)
    {
        ErrorMessage = errorMessage ?? "No errors, everything went well.";
    }
}
