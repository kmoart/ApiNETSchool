using ApiNETSchool.DTOs;
using ApiNETSchool.Models;

namespace ApiNETSchool.Services
{
    public interface INotumService
    {
        Task<List<NotaDto>> AllNotas();
        Task<NotaDto?> GetByIdAsync(int id);
        Task<NotaDto> AddNota(AddNotaDto nota);
        Task<int> UpdateNota(int id, UpdateNotaDto nota);
        Task<int> DeleteNota(int id);

    }
}
