namespace Payment.Application.Shared.Exceptions
{
  public class MissingEnvironmentVariableException(string variableName) : Exception($"Required environment variable '{variableName}' is missing.")
  {
  }
}

