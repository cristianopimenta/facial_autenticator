using FacialCDP.Domain.Entities;

namespace FacialCDP.Application.Interfaces;

public interface ITotenRepository
{
    Task<Toten?> GetByIdAsync(int id);
}
