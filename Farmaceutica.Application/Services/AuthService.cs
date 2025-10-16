using Farmaceutica.Core.Entities;
using Farmaceutica.Core.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Application.Services
{
    public class AuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly PasswordHasher<Usuario> _hasher;
        private readonly EmailService _emailService;
        public AuthService(IUsuarioRepository usuarioRepository, EmailService emailService)
        {
            _hasher = new PasswordHasher<Usuario>();
            _usuarioRepository = usuarioRepository;
            _emailService = emailService;
        }

        public async Task<Usuario?> LoginAsync(string usuarioNombre, string password)
        {
            var usuario = await _usuarioRepository.GetByUsuarioNombreAsync(usuarioNombre);
            if (usuario == null) return null;

            var valid = await _usuarioRepository.ValidarPasswordAsync(usuario, password);
            return valid ? usuario : null;
        }

        public async Task<string?> RegistrarUsuarioAsync(string email, string username, string password, string nombre, string apellido, string telefono)
        {
            // Verificar si ya existe el email o username
            if (await _usuarioRepository.GetByEmailAsync(email) != null)
                return "El correo ya está registrado";

            if (await _usuarioRepository.GetByUsernameAsync(username) != null)
                return "El usuario ya existe";

            var usuario = new Usuario
            {
                Email = email,
                UsuarioNombre = username,
                Rol = Core.Enums.RolUsuario.Cliente, // Por defecto es Cliente
                Nombre = nombre,    
                Apellido = apellido,
                Telefono = telefono
            };

            // Hashear la contraseña
            usuario.Password = _hasher.HashPassword(usuario, password);

            await _usuarioRepository.AddAsync(usuario);

            return null; // null significa éxito
        }

        public async Task<bool> RestaurarContraseniaAsync(int usuarioId, string nuevaContrasenia, string confirmarContrasenia)
        {
            if (nuevaContrasenia != confirmarContrasenia)
                throw new ArgumentException("Las contraseñas no coinciden.");

            var usuario = await _usuarioRepository.ObtenerPorIdAsync(usuarioId);
            if (usuario == null)
                throw new Exception("Usuario no encontrado.");

            usuario.Password = _hasher.HashPassword(usuario, nuevaContrasenia);

            await _usuarioRepository.ActualizarAsync(usuario);
            return true;
        }

        public async Task EnviarCorreoRecuperacionAsync(string correo)
        {
            var usuario = await _usuarioRepository.ObtenerPorCorreoAsync(correo);
            if (usuario == null)
                throw new Exception("No existe una cuenta con ese correo.");

            var token = Guid.NewGuid().ToString("N");
            var tokenRec = new TokenRecuperacion
            {
                Token = token,
                UsuarioId = usuario.Id,
                FechaExpiracion = DateTime.UtcNow.AddHours(1),
                Usado = false
            };

            await _usuarioRepository.GuardarTokenAsync(tokenRec);

            string link = $"https://fersoftweb.com/Acceso/RestaurarConstrasenia?token={token}";
            string html = $@"
                <h3>Restablecimiento de contraseña</h3>
                <p>Hola {usuario.UsuarioNombre},</p>
                <p>Haz clic en el siguiente enlace para restablecer tu contraseña:</p>
                <p><a href='{link}'>Restaurar Contraseña</a></p>
                <p>Este enlace expirará en 1 hora.</p>";

            await _emailService.EnviarAsync(usuario.Email, "Recuperar Contraseña", html);
        }

        public async Task<bool> RestaurarContraseniaAsync(string token, string nuevaContrasenia, string confirmarContrasenia)
        {
            if (nuevaContrasenia != confirmarContrasenia)
                throw new Exception("Las contraseñas no coinciden.");

            var usuario = await _usuarioRepository.ObtenerPorTokenAsync(token);
            if (usuario == null)
                throw new Exception("Token inválido o expirado.");

            usuario.Password = _hasher.HashPassword(usuario, nuevaContrasenia);
            await _usuarioRepository.ActualizarAsync(usuario);
            return true;
        }
    }
}
