namespace Splivo.Module.Dtos.Common
{
    public class MessageResponseDto
    {
        public MessageResponseDto(string message) => Message = message;

        public string Message { get; }
    }
}
