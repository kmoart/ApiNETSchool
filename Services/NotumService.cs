using ApiNETSchool.Models;
using ApiNETSchool.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ApiNETSchool.Services
{
    public class NotumService : INotumService
    {

        private readonly ApiSchoolDbContext _context;

        public NotumService(ApiSchoolDbContext apiSchoolDbContext)
        {
            _context = apiSchoolDbContext;
        }

        public async Task<List<NotaDto>> AllNotas()
        {
            return await _context.Nota
                .Select(n => new NotaDto
                {
                    Id = n.Id,
                    Nombre = n.Nombre,

                    IdProfesor = n.IdProfesor,
                    Profesor = n.IdProfesorNavigation.Nombre,

                    IdEstudiante = n.IdEstudiante,
                    Estudiante = n.IdEstudianteNavigation.Nombre,

                    Valor = n.Valor
                })
                .ToListAsync();
        }

        public async Task<NotaDto?> GetByIdAsync(int id)
        {
            return await _context.Nota
                .Where(n => n.Id == id)
                .Select(n => new NotaDto
                {
                    Id = n.Id,
                    Nombre = n.Nombre,
                    
                    IdProfesor = n.IdProfesor,
                    Profesor = n.IdProfesorNavigation.Nombre,

                    IdEstudiante = n.IdEstudiante,
                    Estudiante = n.IdEstudianteNavigation.Nombre,

                    Valor = n.Valor
                })
                .FirstOrDefaultAsync();
        }

        public async Task<NotaDto> AddNota(AddNotaDto notaDto)
        {
            var studentExists = await _context.Estudiantes
                .AnyAsync(s => s.Id == notaDto.IdEstudiante);

            if (!studentExists)
                throw new KeyNotFoundException("El estudiante no existe");

            var professorExists = await _context.Profesors
                .AnyAsync(p => p.Id == notaDto.IdProfesor);

            if (!professorExists)
                throw new KeyNotFoundException(
                    "El profesor no existe.");

            var nota = new Notum
            {
                Nombre = notaDto.Nombre,
                IdProfesor = notaDto.IdProfesor,
                IdEstudiante = notaDto.IdEstudiante,
                Valor = notaDto.Valor
            };

            _context.Nota.Add(nota);

            //Guarda y captura cuantas fila fueron afectadas
            await _context.SaveChangesAsync();

            //Retorna el número de filas afectadas
            return new NotaDto
            {
                Id = nota.Id,
                Nombre = nota.Nombre,
                Valor = nota.Valor,
                IdProfesor = nota.IdProfesor,
                IdEstudiante = nota.IdEstudiante
            };
        }



        public async Task<int> DeleteNota(int id)
        {
            // 1) Buscamos el empleado por su clave
            var nota = await _context.Nota.FindAsync(id);
            if (nota == null)
            {
                //Opcional: lanzar excepción o devolver 0
                return 0;
            }

            // 2) Marcamos para borrado
            _context.Nota.Remove(nota);

            // 3) Guardamos cambios y devolvemos el número de filas afectadas
            return await _context.SaveChangesAsync();

        }


        public async Task<int> UpdateNota(int id, UpdateNotaDto notaDto)
        {
            var nota = await _context.Nota
                .FirstOrDefaultAsync(n => n.Id == id);

            if (nota == null)
                return 0;

            var studentExists = await _context.Estudiantes
                .AnyAsync(s => s.Id == notaDto.IdEstudiante);

            if (!studentExists)
                throw new KeyNotFoundException(
                    "El estudiante no existe.");

            var proffesorExists = await _context.Profesors
                .AnyAsync(p => p.Id == notaDto.IdProfesor);

            if (!proffesorExists)
                throw new KeyNotFoundException(
                    "El profesor no existe.");

            nota.Nombre = notaDto.Nombre;
            nota.IdProfesor = notaDto.IdProfesor;
            nota.IdEstudiante = notaDto.IdEstudiante;
            nota.Valor = notaDto.Valor;

            return await _context.SaveChangesAsync();
        }
    }
}

