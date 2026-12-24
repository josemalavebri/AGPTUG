namespace AGPTUG.Models.Common.Query;

public class OrderRequestDTO<T>
{
    public T? Column { get; set; }
    public EOrderDirection Direction { get; set; }
}