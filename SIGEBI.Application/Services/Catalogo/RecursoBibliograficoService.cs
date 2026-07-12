using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Catalogo;
using SIGEBI.Application.Interfaces.Catalogo;
using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Domain.Enums;
using SIGEBI.Persistence.Interfaces.Catalogo;

namespace SIGEBI.Application.Services.Catalogo
{
    public class RecursoBibliograficoService : IRecursoBibliograficoService
    {
        private readonly IRecursoBibliograficoRepository _recursoBibliograficoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IAutorRepository _autorRepository;
        private readonly IRecursoAutorRepository _recursoAutorRepository;
        private readonly IEjemplarRepository _ejemplarRepository;

        public RecursoBibliograficoService(
            IRecursoBibliograficoRepository recursoBibliograficoRepository,
            ICategoriaRepository categoriaRepository,
            IAutorRepository autorRepository,
            IRecursoAutorRepository recursoAutorRepository,
            IEjemplarRepository ejemplarRepository)
        {
            _recursoBibliograficoRepository = recursoBibliograficoRepository;
            _categoriaRepository = categoriaRepository;
            _autorRepository = autorRepository;
            _recursoAutorRepository = recursoAutorRepository;
            _ejemplarRepository = ejemplarRepository;
        }

        public async Task<OperationResult<List<RecursoBibliograficoDto>>> GetAllAsync()
        {
            var recursos = await _recursoBibliograficoRepository.GetAllAsync();
            var categorias = await _categoriaRepository.GetAllAsync();
            var autores = await _autorRepository.GetAllAsync();
            var ejemplares = await _ejemplarRepository.GetAllAsync();

            var result = new List<RecursoBibliograficoDto>();

            foreach (var recurso in recursos)
            {
                var recursoAutores = await _recursoAutorRepository.ObtenerPorRecursoIdAsync(recurso.Id);

                var autoresDto = recursoAutores
                    .Select(ra => autores.FirstOrDefault(a => a.Id == ra.AutorId))
                    .Where(a => a is not null)
                    .Select(a => new AutorDto
                    {
                        Id = a!.Id,
                        Nombre = a.Nombre,
                        Apellido = a.Apellido,
                        CorreoElectronico = a.CorreoElectronico,
                        Especialidad = a.Especialidad
                    })
                    .ToList();

                var ejemplaresDelRecurso = ejemplares
                    .Where(e => e.RecursoBibliograficoId == recurso.Id)
                    .ToList();

                result.Add(new RecursoBibliograficoDto
                {
                    Id = recurso.Id,
                    Identificador = recurso.Identificador,
                    Titulo = recurso.Titulo,
                    FechaPublicacion = recurso.FechaPublicacion,
                    CategoriaId = recurso.CategoriaId,
                    CategoriaNombre = categorias.FirstOrDefault(c => c.Id == recurso.CategoriaId)?.Nombre,
                    Autores = autoresDto,
                    CantidadEjemplares = ejemplaresDelRecurso.Count,
                    CantidadDisponibles = ejemplaresDelRecurso.Count(e => e.Estado == EstadoEjemplar.Disponible)
                });
            }

            return OperationResult<List<RecursoBibliograficoDto>>.Ok(result, "Recursos bibliográficos obtenidos correctamente.");
        }

        public async Task<OperationResult<RecursoBibliograficoDto>> GetByIdAsync(int id)
        {
            var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(id);

            if (recurso is null)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("El recurso bibliográfico no existe.");
            }

            var categoria = await _categoriaRepository.GetEntityByIdAsync(recurso.CategoriaId);
            var recursoAutores = await _recursoAutorRepository.ObtenerPorRecursoIdAsync(recurso.Id);
            var autores = await _autorRepository.GetAllAsync();
            var ejemplares = await _ejemplarRepository.GetAllAsync();

            var ejemplaresDelRecurso = ejemplares
                .Where(e => e.RecursoBibliograficoId == recurso.Id)
                .ToList();

            var autoresDto = recursoAutores
                .Select(ra => autores.FirstOrDefault(a => a.Id == ra.AutorId))
                .Where(a => a is not null)
                .Select(a => new AutorDto
                {
                    Id = a!.Id,
                    Nombre = a.Nombre,
                    Apellido = a.Apellido,
                    CorreoElectronico = a.CorreoElectronico,
                    Especialidad = a.Especialidad
                })
                .ToList();

            var result = new RecursoBibliograficoDto
            {
                Id = recurso.Id,
                Identificador = recurso.Identificador,
                Titulo = recurso.Titulo,
                FechaPublicacion = recurso.FechaPublicacion,
                CategoriaId = recurso.CategoriaId,
                CategoriaNombre = categoria?.Nombre,
                Autores = autoresDto,
                CantidadEjemplares = ejemplaresDelRecurso.Count,
                CantidadDisponibles = ejemplaresDelRecurso.Count(e => e.Estado == EstadoEjemplar.Disponible)
            };

            return OperationResult<RecursoBibliograficoDto>.Ok(result, "Recurso bibliográfico obtenido correctamente.");
        }

        public async Task<OperationResult<RecursoBibliograficoDto>> SaveAsync(CrearRecursoBibliograficoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Identificador))
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("El identificador del recurso es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(dto.Titulo))
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("El título del recurso es obligatorio.");
            }

            var identificador = dto.Identificador.Trim();
            var titulo = dto.Titulo.Trim();

            if (identificador.Length > 50)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("El identificador no puede tener más de 50 caracteres.");
            }

            if (titulo.Length > 200)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("El título no puede tener más de 200 caracteres.");
            }

            if (dto.FechaPublicacion.HasValue && dto.FechaPublicacion.Value.Date > DateTime.Today)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("La fecha de publicación no puede ser futura.");
            }

            if (dto.CantidadEjemplares <= 0)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("La cantidad de ejemplares debe ser mayor que cero.");
            }

            if (dto.AutoresIds is null || !dto.AutoresIds.Any())
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("Debe indicar al menos un autor.");
            }

            var identificadorExiste = await _recursoBibliograficoRepository.ExistsAsync(x =>
                x.Identificador == identificador);

            if (identificadorExiste)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("Ya existe un recurso con ese identificador.");
            }

            var categoria = await _categoriaRepository.GetEntityByIdAsync(dto.CategoriaId);

            if (categoria is null)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("La categoría indicada no existe.");
            }

            foreach (var autorId in dto.AutoresIds.Distinct())
            {
                var autor = await _autorRepository.GetEntityByIdAsync(autorId);

                if (autor is null)
                {
                    return OperationResult<RecursoBibliograficoDto>.Fail($"El autor con Id {autorId} no existe.");
                }
            }

            var recurso = new RecursoBibliografico
            {
                Identificador = identificador,
                Titulo = titulo,
                FechaPublicacion = dto.FechaPublicacion,
                CategoriaId = dto.CategoriaId
            };

            await _recursoBibliograficoRepository.SaveEntityAsync(recurso);

            foreach (var autorId in dto.AutoresIds.Distinct())
            {
                await _recursoAutorRepository.AgregarAsync(new RecursoAutor
                {
                    RecursoBibliograficoId = recurso.Id,
                    AutorId = autorId
                });
            }

            for (int i = 0; i < dto.CantidadEjemplares; i++)
            {
                await _ejemplarRepository.SaveEntityAsync(new Ejemplar
                {
                    RecursoBibliograficoId = recurso.Id,
                    Estado = EstadoEjemplar.Disponible
                });
            }

            var result = new RecursoBibliograficoDto
            {
                Id = recurso.Id,
                Identificador = recurso.Identificador,
                Titulo = recurso.Titulo,
                FechaPublicacion = recurso.FechaPublicacion,
                CategoriaId = recurso.CategoriaId,
                CategoriaNombre = categoria.Nombre,
                CantidadEjemplares = dto.CantidadEjemplares,
                CantidadDisponibles = dto.CantidadEjemplares
            };

            return OperationResult<RecursoBibliograficoDto>.Ok(result, "Recurso bibliográfico registrado correctamente.");
        }

        public async Task<OperationResult<RecursoBibliograficoDto>> UpdateAsync(ActualizarRecursoBibliograficoDto dto)
        {
            var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(dto.Id);

            if (recurso is null)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("El recurso bibliográfico no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.Identificador))
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("El identificador del recurso es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(dto.Titulo))
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("El título del recurso es obligatorio.");
            }

            var identificador = dto.Identificador.Trim();
            var titulo = dto.Titulo.Trim();

            if (identificador.Length > 50)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("El identificador no puede tener más de 50 caracteres.");
            }

            if (titulo.Length > 200)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("El título no puede tener más de 200 caracteres.");
            }

            if (dto.FechaPublicacion.HasValue && dto.FechaPublicacion.Value.Date > DateTime.Today)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("La fecha de publicación no puede ser futura.");
            }

            var identificadorExiste = await _recursoBibliograficoRepository.ExistsAsync(x =>
                x.Identificador == identificador &&
                x.Id != dto.Id);

            if (identificadorExiste)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("Ya existe otro recurso con ese identificador.");
            }

            var categoria = await _categoriaRepository.GetEntityByIdAsync(dto.CategoriaId);

            if (categoria is null)
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("La categoría indicada no existe.");
            }

            if (dto.AutoresIds is null || !dto.AutoresIds.Any())
            {
                return OperationResult<RecursoBibliograficoDto>.Fail("Debe indicar al menos un autor.");
            }

            foreach (var autorId in dto.AutoresIds.Distinct())
            {
                var autor = await _autorRepository.GetEntityByIdAsync(autorId);

                if (autor is null)
                {
                    return OperationResult<RecursoBibliograficoDto>.Fail($"El autor con Id {autorId} no existe.");
                }
            }

            recurso.Identificador = identificador;
            recurso.Titulo = titulo;
            recurso.FechaPublicacion = dto.FechaPublicacion;
            recurso.CategoriaId = dto.CategoriaId;

            await _recursoBibliograficoRepository.UpdateEntityAsync(recurso);

            var autoresActuales = await _recursoAutorRepository.ObtenerPorRecursoIdAsync(recurso.Id);

            foreach (var autorActual in autoresActuales)
            {
                await _recursoAutorRepository.EliminarAsync(recurso.Id, autorActual.AutorId);
            }

            foreach (var autorId in dto.AutoresIds.Distinct())
            {
                await _recursoAutorRepository.AgregarAsync(new RecursoAutor
                {
                    RecursoBibliograficoId = recurso.Id,
                    AutorId = autorId
                });
            }

            var result = await GetByIdAsync(recurso.Id);

            return OperationResult<RecursoBibliograficoDto>.Ok(
                result.Data!,
                "Recurso bibliográfico actualizado correctamente.");
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(id);

            if (recurso is null)
            {
                return OperationResult.Fail("El recurso bibliográfico no existe.");
            }

            await _recursoBibliograficoRepository.RemoveEntityAsync(recurso);

            return OperationResult.Ok("Recurso bibliográfico eliminado correctamente.");
        }
    }
}
