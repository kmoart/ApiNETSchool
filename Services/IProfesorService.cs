using ApiNETSchool.DTOs;
using ApiNETSchool.Models;

namespace ApiNETSchool.Services
{
    public interface IProfesorService
    {
        Task<List<ProfesorDto>> GetAllAsync();
        Task<ProfesorDto?> GetByIdAsync(int id);
        Task<ProfesorDto> AddProfesor(AddProfesorDto profesor);
        Task<int> UpdateProfesor(int id, UpdateProfesorDto profesor);
        Task<int> DeleteProfesor(int id);
    }
}
