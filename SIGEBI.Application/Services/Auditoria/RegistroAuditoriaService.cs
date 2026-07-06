using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Auditoria;
using SIGEBI.Application.Interfaces.Auditoria;
using SIGEBI.Domain.Entities.Auditoria;
using SIGEBI.Persistence.Interfaces.Auditoria;
using SIGEBI.Persistence.Interfaces.Usuarios;

namespace SIGEBI.Application.Services.Auditoria
{
    public class RegistroAuditoriaService : IRegistroAuditoriaService
    {
        private readonly IRegistroAuditoriaRepository _registroAuditoriaRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public RegistroAuditoriaService(
            IRegistroAuditoriaRepository registroAuditoriaRepository,
            IUsuarioRepository usuarioRepository)
        {
            _registroAuditoriaRepository = registroAuditoriaRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<OperationResult<List<RegistroAuditoriaDto>>> GetAllAsync()
        {
            var registros = await _registroAuditoriaRepository.GetAllAsync();
            var usuarios = await _usuarioRepository.GetAllAsync();

            var result = registros.Select(registro => new RegistroAuditoriaDto
            {
                Id = registro.Id,
                UsuarioId = registro.UsuarioId,
                UsuarioNombre = registro.UsuarioId.HasValue
                    ? usuarios.FirstOrDefault(u => u.Id == registro.UsuarioId.Value)?.Nombre
                    : null,
                Modulo = registro.Modulo,
                TipoAccion = registro.TipoAccion,
                Resultado = registro.Resultado,
                Fecha = registro.Fecha,
                Descripcion = registro.Descripcion
            }).ToList();

            return OperationResult<List<RegistroAuditoriaDto>>.Ok(result, "Registros de auditoría obtenidos correctamente.");
        }

        public async Task<OperationResult<RegistroAuditoriaDto>> GetByIdAsync(int id)
        {
            var registro = await _registroAuditoriaRepository.GetEntityByIdAsync(id);

            if (registro is null)
            {
                return OperationResult<RegistroAuditoriaDto>.Fail("El registro de auditoría no existe.");
            }

            var usuario = registro.UsuarioId.HasValue
                ? await _usuarioRepository.GetEntityByIdAsync(registro.UsuarioId.Value)
                : null;

            var result = new RegistroAuditoriaDto
            {
                Id = registro.Id,
                UsuarioId = registro.UsuarioId,
                UsuarioNombre = usuario?.Nombre,
                Modulo = registro.Modulo,
                TipoAccion = registro.TipoAccion,
                Resultado = registro.Resultado,
                Fecha = registro.Fecha,
                Descripcion = registro.Descripcion
            };

            return OperationResult<RegistroAuditoriaDto>.Ok(result, "Registro de auditoría obtenido correctamente.");
        }

        public async Task<OperationResult> RegistrarAsync(RegistroAuditoriaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Modulo))
            {
                return OperationResult.Fail("El módulo es obligatorio para registrar auditoría.");
            }

            if (string.IsNullOrWhiteSpace(dto.TipoAccion))
            {
                return OperationResult.Fail("El tipo de acción es obligatorio para registrar auditoría.");
            }

            if (string.IsNullOrWhiteSpace(dto.Resultado))
            {
                return OperationResult.Fail("El resultado es obligatorio para registrar auditoría.");
            }

            if (dto.UsuarioId.HasValue)
            {
                var usuario = await _usuarioRepository.GetEntityByIdAsync(dto.UsuarioId.Value);

                if (usuario is null)
                {
                    return OperationResult.Fail("El usuario indicado para auditoría no existe.");
                }
            }

            var registro = new RegistroAuditoria
            {
                UsuarioId = dto.UsuarioId,
                Modulo = dto.Modulo,
                TipoAccion = dto.TipoAccion,
                Resultado = dto.Resultado,
                Fecha = dto.Fecha == default ? DateTime.Now : dto.Fecha,
                Descripcion = dto.Descripcion
            };

            await _registroAuditoriaRepository.SaveEntityAsync(registro);

            return OperationResult.Ok("Registro de auditoría guardado correctamente.");
        }
    }
}
