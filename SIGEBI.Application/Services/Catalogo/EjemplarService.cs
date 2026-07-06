using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Catalogo;
using SIGEBI.Application.Interfaces.Catalogo;
using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Domain.Enums;
using SIGEBI.Persistence.Interfaces.Catalogo;

namespace SIGEBI.Application.Services.Catalogo
{
    public class EjemplarService : IEjemplarService
    {
        private readonly IEjemplarRepository _ejemplarRepository;
        private readonly IRecursoBibliograficoRepository _recursoBibliograficoRepository;

        public EjemplarService(
            IEjemplarRepository ejemplarRepository,
            IRecursoBibliograficoRepository recursoBibliograficoRepository)
        {
            _ejemplarRepository = ejemplarRepository;
            _recursoBibliograficoRepository = recursoBibliograficoRepository;
        }

        public async Task<OperationResult<List<EjemplarDto>>> GetAllAsync()
        {
            var ejemplares = await _ejemplarRepository.GetAllAsync();
            var recursos = await _recursoBibliograficoRepository.GetAllAsync();

            var result = ejemplares.Select(ejemplar => new EjemplarDto
            {
                Id = ejemplar.Id,
                RecursoBibliograficoId = ejemplar.RecursoBibliograficoId,
                Estado = ejemplar.Estado,
                TituloRecurso = recursos
                    .FirstOrDefault(recurso => recurso.Id == ejemplar.RecursoBibliograficoId)?.Titulo
            }).ToList();

            return OperationResult<List<EjemplarDto>>.Ok(result, "Ejemplares obtenidos correctamente.");
        }

        public async Task<OperationResult<EjemplarDto>> GetByIdAsync(int id)
        {
            var ejemplar = await _ejemplarRepository.GetEntityByIdAsync(id);

            if (ejemplar is null)
            {
                return OperationResult<EjemplarDto>.Fail("El ejemplar no existe.");
            }

            var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(ejemplar.RecursoBibliograficoId);

            var result = new EjemplarDto
            {
                Id = ejemplar.Id,
                RecursoBibliograficoId = ejemplar.RecursoBibliograficoId,
                Estado = ejemplar.Estado,
                TituloRecurso = recurso?.Titulo
            };

            return OperationResult<EjemplarDto>.Ok(result, "Ejemplar obtenido correctamente.");
        }

        public async Task<OperationResult<EjemplarDto>> SaveAsync(EjemplarDto dto)
        {
            var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(dto.RecursoBibliograficoId);

            if (recurso is null)
            {
                return OperationResult<EjemplarDto>.Fail("El recurso bibliográfico indicado no existe.");
            }

            var ejemplar = new Ejemplar
            {
                RecursoBibliograficoId = dto.RecursoBibliograficoId,
                Estado = dto.Estado == 0 ? EstadoEjemplar.Disponible : dto.Estado
            };

            await _ejemplarRepository.SaveEntityAsync(ejemplar);

            var result = new EjemplarDto
            {
                Id = ejemplar.Id,
                RecursoBibliograficoId = ejemplar.RecursoBibliograficoId,
                Estado = ejemplar.Estado,
                TituloRecurso = recurso.Titulo
            };

            return OperationResult<EjemplarDto>.Ok(result, "Ejemplar registrado correctamente.");
        }

        public async Task<OperationResult<EjemplarDto>> UpdateAsync(EjemplarDto dto)
        {
            var ejemplar = await _ejemplarRepository.GetEntityByIdAsync(dto.Id);

            if (ejemplar is null)
            {
                return OperationResult<EjemplarDto>.Fail("El ejemplar no existe.");
            }

            var recurso = await _recursoBibliograficoRepository.GetEntityByIdAsync(dto.RecursoBibliograficoId);

            if (recurso is null)
            {
                return OperationResult<EjemplarDto>.Fail("El recurso bibliográfico indicado no existe.");
            }

            ejemplar.RecursoBibliograficoId = dto.RecursoBibliograficoId;
            ejemplar.Estado = dto.Estado;

            await _ejemplarRepository.UpdateEntityAsync(ejemplar);

            var result = new EjemplarDto
            {
                Id = ejemplar.Id,
                RecursoBibliograficoId = ejemplar.RecursoBibliograficoId,
                Estado = ejemplar.Estado,
                TituloRecurso = recurso.Titulo
            };

            return OperationResult<EjemplarDto>.Ok(result, "Ejemplar actualizado correctamente.");
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var ejemplar = await _ejemplarRepository.GetEntityByIdAsync(id);

            if (ejemplar is null)
            {
                return OperationResult.Fail("El ejemplar no existe.");
            }

            await _ejemplarRepository.RemoveEntityAsync(ejemplar);

            return OperationResult.Ok("Ejemplar eliminado correctamente.");
        }
    }
}