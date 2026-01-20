namespace Agenda.Core.Models;

public class TransactionEN
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int Id { get; set; }    
}

public class TransactionEN<T> : TransactionEN
{
    public T? Data { get; set; } = default;
}
