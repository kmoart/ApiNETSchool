using ApiNETSchool.Models;
using ApiNETSchool.DTOs;

namespace ApiNETSchool.Services
{
    public interface IEstudianteService
    {
        Task<List<EstudianteDto>> AllStudents();
        Task<EstudianteDto?> GetByIdAsync(int id);
        Task<EstudianteDto> AddStudent(AddEstudianteDto studiante);
        Task<int> UpdateStudent(int id, UpdateEstudianteDto estudiante);
        Task<int> DeleteStudent(int id);
    }
}
