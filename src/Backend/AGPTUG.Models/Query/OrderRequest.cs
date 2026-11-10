namespace AGPTUG.Models.Query;

public class OrderRequestDTO<T>
{
    public T? Column { get; set; }
    public EOrderDirection Direction { get; set; }
}