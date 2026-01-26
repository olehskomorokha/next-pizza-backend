using NextPizza.Data.Models;

namespace NextPizza.Data.Interfaces;

public interface IOrderDetailRepository
{
    Task AddAsync(OrderDetail orderDetail);
    Task<IEnumerable<OrderDetail>> GetAllAsync();
    Task<OrderDetail> GetByIdAsync(int id);
    Task UpdateAsync(OrderDetail orderDetail);
    Task DeleteAsync(OrderDetail orderDetail);
}
