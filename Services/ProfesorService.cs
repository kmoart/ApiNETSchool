using ApiNETSchool.Models;
using ApiNETSchool.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ApiNETSchool.Services
{
    public class ProfesorService : IProfesorService
    {
        private readonly ApiSchoolDbContext _context;


        public ProfesorService(ApiSchoolDbContext apiSchoolDbContext)
        {

            _context = apiSchoolDbContext;

        }

        public async Task<List<ProfesorDto>> GetAllAsync()
        {
            return await _context.Profesors
                .Select(profesor => new ProfesorDto
                {
                    Id = profesor.Id,
                    Nombre = profesor.Nombre,
                    AltImg = profesor.AltImg

                })
                .ToListAsync();
        }

        public async Task<ProfesorDto?> GetByIdAsync(int id)
        {
            return await _context.Profesors
                .Where(p => p.Id == id)
                .Select(p => new ProfesorDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    AltImg = p.AltImg
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProfesorDto> AddProfesor(AddProfesorDto profesorDto)
        {
            var profesor = new Profesor
            {
                Nombre = profesorDto.Nombre,
                AltImg = profesorDto.AltImg
            };

            //Agrega la entidad al ChangeTracker
            _context.Profesors.Add(profesor);

            //Guarda y captura cuantas filas fueron afectadas
            await _context.SaveChangesAsync();

            //Retorna el número de fila afectadas 
            return new ProfesorDto
            {
                Id = profesor.Id,
                Nombre = profesor.Nombre
            };
        }

        public async Task<int> DeleteProfesor(int id)
        {
            // 1) Buscamos el profesor por su clave
            var profesor = await _context.Profesors.FindAsync(id);

            if (profesor == null)
            {
                //Opcional: lanzar excepción o devolver 0
                return 0;
            }

            //Si tiene el profesor notas asociadas devuelve -1
            var tieneNotas = await _context.Nota
                .AnyAsync(n => n.IdProfesor == id);

            if (tieneNotas)
                return -1;

            // 2) Marcamos para borrado
            _context.Profesors.Remove(profesor);

            // 3) Guardamos cambios y devolvemos el número de filas afectadas
            return await _context.SaveChangesAsync();

        }

        public async Task<int> UpdateProfesor(
            int id,
            UpdateProfesorDto profesorDto)
        {
            var profesor =
                await _context.Profesors
                   .FirstOrDefaultAsync(p => p.Id == id);

            if (profesor == null)
            {
                return 0;
            }

            profesor.Nombre = profesorDto.Nombre;
            profesor.AltImg = profesorDto.AltImg;

            return await _context.SaveChangesAsync();

        }
    }
}

