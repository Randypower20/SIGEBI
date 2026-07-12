using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Usuarios;
using SIGEBI.Application.Interfaces.Usuarios;
using SIGEBI.Domain.Entities.Usuarios;
using SIGEBI.Domain.Enums;
using SIGEBI.Persistence.Interfaces.Usuarios;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace SIGEBI.Application.Services.Usuarios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ITipoUsuarioRepository _tipoUsuarioRepository;

        public UsuarioService(
            IUsuarioRepository usuarioRepository,
            ITipoUsuarioRepository tipoUsuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
            _tipoUsuarioRepository = tipoUsuarioRepository;
        }

        public async Task<OperationResult<List<UsuarioDto>>> GetAllAsync()
        {
            var usuarios = await _usuarioRepository.GetAllAsync();
            var tiposUsuario = await _tipoUsuarioRepository.GetAllAsync();

            var result = usuarios.Select(usuario => new UsuarioDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Correo = usuario.Correo,
                Estado = usuario.Estado,
                TipoUsuarioId = usuario.TipoUsuarioId,
                TipoUsuarioNombre = tiposUsuario
                    .FirstOrDefault(tipo => tipo.Id == usuario.TipoUsuarioId)?.Nombre
            }).ToList();

            return OperationResult<List<UsuarioDto>>.Ok(result, "Usuarios obtenidos correctamente.");
        }

        public async Task<OperationResult<UsuarioDto>> GetByIdAsync(int id)
        {
            var usuario = await _usuarioRepository.GetEntityByIdAsync(id);

            if (usuario is null)
            {
                return OperationResult<UsuarioDto>.Fail("El usuario no existe.");
            }

            var tipoUsuario = await _tipoUsuarioRepository.GetEntityByIdAsync(usuario.TipoUsuarioId);

            var result = new UsuarioDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Correo = usuario.Correo,
                Estado = usuario.Estado,
                TipoUsuarioId = usuario.TipoUsuarioId,
                TipoUsuarioNombre = tipoUsuario?.Nombre
            };

            return OperationResult<UsuarioDto>.Ok(result, "Usuario obtenido correctamente.");
        }

        public async Task<OperationResult<UsuarioDto>> SaveAsync(CrearUsuarioDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return OperationResult<UsuarioDto>.Fail("El nombre del usuario es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(dto.Apellido))
            {
                return OperationResult<UsuarioDto>.Fail("El apellido del usuario es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(dto.Correo))
            {
                return OperationResult<UsuarioDto>.Fail("El correo del usuario es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(dto.Contrasena))
            {
                return OperationResult<UsuarioDto>.Fail("La contraseña del usuario es obligatoria.");
            }

            var nombre = dto.Nombre.Trim();
            var apellido = dto.Apellido.Trim();
            var correo = dto.Correo.Trim().ToLowerInvariant();

            var errorNombre = ValidarNombrePersona(nombre, "nombre");
            if (errorNombre is not null)
            {
                return OperationResult<UsuarioDto>.Fail(errorNombre);
            }

            var errorApellido = ValidarNombrePersona(apellido, "apellido");
            if (errorApellido is not null)
            {
                return OperationResult<UsuarioDto>.Fail(errorApellido);
            }

            if (correo.Length > 100 || !EsCorreoValido(correo))
            {
                return OperationResult<UsuarioDto>.Fail("El correo del usuario no tiene un formato válido o supera los 100 caracteres.");
            }

            if (dto.Contrasena.Length < 8)
            {
                return OperationResult<UsuarioDto>.Fail("La contraseña debe tener al menos 8 caracteres.");
            }

            var correoExiste = await _usuarioRepository.ExistsAsync(x => x.Correo == correo);

            if (correoExiste)
            {
                return OperationResult<UsuarioDto>.Fail("Ya existe un usuario con ese correo.");
            }

            var tipoUsuario = await _tipoUsuarioRepository.GetEntityByIdAsync(dto.TipoUsuarioId);

            if (tipoUsuario is null)
            {
                return OperationResult<UsuarioDto>.Fail("El tipo de usuario indicado no existe.");
            }

            var usuario = new Usuario
            {
                Nombre = nombre,
                Apellido = apellido,
                Correo = correo,
                ContrasenaHash = HashPassword(dto.Contrasena),
                Estado = dto.Estado == 0 ? EstadoUsuario.Activo : dto.Estado,
                TipoUsuarioId = dto.TipoUsuarioId
            };

            await _usuarioRepository.SaveEntityAsync(usuario);

            var result = new UsuarioDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Correo = usuario.Correo,
                Estado = usuario.Estado,
                TipoUsuarioId = usuario.TipoUsuarioId,
                TipoUsuarioNombre = tipoUsuario.Nombre
            };

            return OperationResult<UsuarioDto>.Ok(result, "Usuario registrado correctamente.");
        }

        public async Task<OperationResult<UsuarioDto>> UpdateAsync(ActualizarUsuarioDto dto)
        {
            var usuario = await _usuarioRepository.GetEntityByIdAsync(dto.Id);

            if (usuario is null)
            {
                return OperationResult<UsuarioDto>.Fail("El usuario no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return OperationResult<UsuarioDto>.Fail("El nombre del usuario es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(dto.Apellido))
            {
                return OperationResult<UsuarioDto>.Fail("El apellido del usuario es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(dto.Correo))
            {
                return OperationResult<UsuarioDto>.Fail("El correo del usuario es obligatorio.");
            }

            var nombre = dto.Nombre.Trim();
            var apellido = dto.Apellido.Trim();
            var correo = dto.Correo.Trim().ToLowerInvariant();

            var errorNombre = ValidarNombrePersona(nombre, "nombre");
            if (errorNombre is not null)
            {
                return OperationResult<UsuarioDto>.Fail(errorNombre);
            }

            var errorApellido = ValidarNombrePersona(apellido, "apellido");
            if (errorApellido is not null)
            {
                return OperationResult<UsuarioDto>.Fail(errorApellido);
            }

            if (correo.Length > 100 || !EsCorreoValido(correo))
            {
                return OperationResult<UsuarioDto>.Fail("El correo del usuario no tiene un formato válido o supera los 100 caracteres.");
            }

            var tipoUsuario = await _tipoUsuarioRepository.GetEntityByIdAsync(dto.TipoUsuarioId);

            if (tipoUsuario is null)
            {
                return OperationResult<UsuarioDto>.Fail("El tipo de usuario indicado no existe.");
            }

            var correoExiste = await _usuarioRepository.ExistsAsync(x =>
                x.Correo == correo &&
                x.Id != dto.Id);

            if (correoExiste)
            {
                return OperationResult<UsuarioDto>.Fail("Ya existe otro usuario con ese correo.");
            }

            usuario.Nombre = nombre;
            usuario.Apellido = apellido;
            usuario.Correo = correo;
            usuario.Estado = dto.Estado;
            usuario.TipoUsuarioId = dto.TipoUsuarioId;

            await _usuarioRepository.UpdateEntityAsync(usuario);

            var result = new UsuarioDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Correo = usuario.Correo,
                Estado = usuario.Estado,
                TipoUsuarioId = usuario.TipoUsuarioId,
                TipoUsuarioNombre = tipoUsuario.Nombre
            };

            return OperationResult<UsuarioDto>.Ok(result, "Usuario actualizado correctamente.");
        }

        public async Task<OperationResult> RemoveAsync(int id)
        {
            var usuario = await _usuarioRepository.GetEntityByIdAsync(id);

            if (usuario is null)
            {
                return OperationResult.Fail("El usuario no existe.");
            }

            await _usuarioRepository.RemoveEntityAsync(usuario);

            return OperationResult.Ok("Usuario eliminado correctamente.");
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(password);
            var hashBytes = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hashBytes);
        }

        private static string? ValidarNombrePersona(string valor, string campo)
        {
            if (valor.Length > 50)
            {
                return $"El {campo} no puede tener más de 50 caracteres.";
            }

            if (valor.Any(char.IsDigit))
            {
                return $"El {campo} no puede contener números.";
            }

            return null;
        }

        private static bool EsCorreoValido(string correo)
        {
            try
            {
                var direccion = new MailAddress(correo);
                return direccion.Address == correo;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
