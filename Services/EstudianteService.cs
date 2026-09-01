using ApiNETSchool.Models;
using ApiNETSchool.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ApiNETSchool.Services
{
    public class EstudianteService : IEstudianteService
    {
        private readonly ApiSchoolDbContext _context;


        public EstudianteService(ApiSchoolDbContext apiSchoolDbContext)
        {
            _context = apiSchoolDbContext;

        }

        public async Task<List<EstudianteDto>> AllStudents()
        {
            return await _context.Estudiantes
                .Select(e => new EstudianteDto
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    AltImg = e.AltImg
                })
                .ToListAsync();
        }

        public async Task<EstudianteDto?> GetByIdAsync(int id)
        {
            return await _context.Estudiantes
                .Where(e => e.Id == id)
                .Select(e => new EstudianteDto
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    AltImg = e.AltImg
                })
                .FirstOrDefaultAsync();
        }

        public async Task<EstudianteDto> AddStudent(AddEstudianteDto studentDto)
        {
            var estudiante = new Estudiante
            {
                Nombre = studentDto.Nombre,
                AltImg = studentDto.AltImg
            };

            //Agrega la entidad al ChangeTracker
            _context.Estudiantes.Add(estudiante);

            //Guarda y captura cuantas filas fueron afectadas
            int filasAfectadas = await _context.SaveChangesAsync();


            return new EstudianteDto
            {
                Id = estudiante.Id,
                Nombre = estudiante.Nombre,
                AltImg = estudiante.AltImg 
            };
        }

        public async Task<int> DeleteStudent(int id)
        {
            // 1) Buscamos el estudiante por su clave
            var estudiante = await _context.Estudiantes.FindAsync(id);

            if (estudiante == null)
            {
                //Opcional: lanzar excepcion o devlolver 0
                return 0;
            }

            //Retorna -1 si tiene notas asociadas
            var tieneNotas = await _context.Nota
                .AnyAsync(n => n.IdEstudiante == id);

            if (tieneNotas)
                return -1;

            // 2) Marcar como borrado
            _context.Estudiantes.Remove(estudiante);

            // 3) Gurdamos cambios y devolvemos el número de filas afectadas
            return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateStudent(int id, UpdateEstudianteDto estudianteDto)
        {
            var estudiante =
            await _context.Estudiantes
            .FirstOrDefaultAsync(e => e.Id == id);

            if (estudiante == null)
            {
                return 0;
            }

            estudiante.Nombre = estudianteDto.Nombre;
            estudiante.AltImg = estudianteDto.AltImg;

            return await _context.SaveChangesAsync();
        }
    }
}

