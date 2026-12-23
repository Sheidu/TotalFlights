using TotalFlights.DTOs;

namespace TotalFlights.Interfaces
{
    public interface ICalculate
    {
        ItemDTO CalculatePath(List<ItemDTO> input);
    }
}
