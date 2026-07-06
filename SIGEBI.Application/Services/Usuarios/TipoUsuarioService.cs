using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Usuarios;
using SIGEBI.Application.Interfaces.Usuarios;
using SIGEBI.Domain.Entities.Usuarios;
using SIGEBI.Persistence.Interfaces.Usuarios;

namespace SIGEBI.Application.Services.Usuarios
{
    public class TipoUsuarioService : ITipoUsuarioService
    {
        private readonly ITipoUsuarioRepository _tipoUsuarioRepository;

        public TipoUsuarioService(ITipoUsuarioRepository tipoUsuarioRepository)
        {
            _tipoUsuarioRepository = tipoUsuarioRepository;
        }

        public async Task<OperationResult<List<TipoUsuarioDto>>> GetAllAsync()
        {
            var tiposUsuario = await _tipoUsuarioRepository.GetAllAsync();

            var result = tiposUsuario.Select(tipo => new TipoUsuarioDto
            {
                Id = tipo.Id,
                Nombre = tipo.Nombre,
                Descripcion = tipo.Descripcion
            }).ToList();

            return OperationResult<List<TipoUsuarioDto>>.Ok(result, "Tipos de usuario obtenidos correctamente.");
        }

        public async Task<OperationResult<TipoUsuarioDto>> GetByIdAsync(int id)
        {
            var tipoUsuario = await _tipoUsuarioRepository.GetEntityByIdAsync(id);

            if (tipoUsuario is null)
            {
                return OperationResult<TipoUsuarioDto>.Fail("El tipo de usuario no existe.");
            }

            var result = new TipoUsuarioDto
            {
                Id = tipoUsuario.Id,
                Nombre = tipoUsuario.Nombre,
                Descripcion = tipoUsuario.Descripcion
            };

            return OperationResult<TipoUsuarioDto>.Ok(result, "Tipo de usuario obtenido correctamente.");
        }

        public async Task<OperationResult<TipoUsuarioDto>> SaveAsync(TipoUsuarioDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return OperationResult<TipoUsuarioDto>.Fail("El nombre del tipo de usuario es obligatorio.");
            }

            var exists = await _tipoUsuarioRepository.ExistsAsync(x => x.Nombre == dto.Nombre);

            if (exists)
            {
                return OperationResult<TipoUsuarioDto>.Fail("Ya existe un tipo de usuario con ese nombre.");
            }

            var tipoUsuario = new TipoUsuario
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            await _tipoUsuarioRepository.SaveEntityAsync(tipoUsuario);

            var result = new TipoUsuarioDto
            {
                Id = tipoUsuario.Id,
                Nombre = tipoUsuario.Nombre,
                Descripcion = tipoUsuario.Descripcion
            };

            return OperationResult<TipoUsuarioDto>.Ok(result, "Tipo de usuario registrado correctamente.");
        }

        public async Task<OperationResult<TipoUsuarioDto>> UpdateAsync(TipoUsuarioDto dto)
        {
            var tipoUsuario = await _tipoUsuarioRepository.GetEntityByIdAsync(dto.Id);

            if (tipoUsuario is null)
            {
                return OperationResult<TipoUsuarioDto>.Fail("El tipo de usuario no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return OperationResult<TipoUsuarioDto>.Fail("El nombre del tipo de usuario es obligatorio.");
            }

            tipoUsuario.Nombre = dto.Nombre;
            tipoUsuario.Descripcion = dto.Descripcion;

            await _tipoUsuarioRepository.UpdateEntityAsync(tipoUsuario);

            var result = new TipoUsuarioDto
            {
                Id = tipoUsuario.Id,
                Nombre = tipoUsuario.Nombre,
                Descripcion = tipoUsuario.Descripcion
            };

            return OperationResult<TipoUsuarioDto>.Ok(result, "Tipo de usuario actualizado correctamente.");
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var tipoUsuario = await _tipoUsuarioRepository.GetEntityByIdAsync(id);

            if (tipoUsuario is null)
            {
                return OperationResult.Fail("El tipo de usuario no existe.");
            }

            await _tipoUsuarioRepository.RemoveEntityAsync(tipoUsuario);

            return OperationResult.Ok("Tipo de usuario eliminado correctamente.");
        }
    }
}
