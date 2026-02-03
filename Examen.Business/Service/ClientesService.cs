using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Interfaces.Services;
using Examen.Business.Dtos;
using Examen.Entities;
using Examen.Business.Shared;
using Examen.Business.Interfaces.Repositories;
using Examen.Business.Interfaces.Security;
using Examen.Business.Mappers;


namespace Examen.Business.Service
{
    //Servicios de Clientes
    public class ClientesService : IClientesService
    {
        private readonly IClientesRepository _repo_client;
        private readonly IUsuarioRepository _repo_usu;
        private readonly IPasswordHasher _passhasher;
        public ClientesService(IClientesRepository repo_client, IUsuarioRepository repo_usu, IPasswordHasher passhasher)
        {
            _repo_client = repo_client;
            _repo_usu = repo_usu;
            _passhasher = passhasher;
        }

        public async Task<List<ClientesDto>> GetAllAsync()
        {
            var clientes = await _repo_client.GetAllAsync();//Obtenemos los clientes
            return clientes.Select(c => c.ToDto()).ToList();//Mapea usando el mapper 
        }

        public async Task<ClientesDto?> GetByIdAsync(int id)
        {
            var cliente = await _repo_client.GetByIdAsync(id);//Obtiene el cliente del id
            if (cliente == null) return null;//SI no existe retorna null

            return cliente.ToDto();//Mapea usando el mapper y retorna
        }

        public async Task<ServiceResult> AddAsync(ClienteUsuarioCreateDto cliente)
        {
            //Valida la existencia de otro cliente con el mismo usuario
            if (await _repo_usu.ExistUsuario(cliente.ID_USUARIO, cliente.USUARIO))
            {
                return ServiceResult.Fail(ErrorStatus.Duplicate, "Ya existe un registro con el mismo usuario");
            }

            cliente.PASSWORD = _passhasher.HasherPassword(cliente.PASSWORD);//Hasheamos la contraseña

            //Mapeamos al usuario con el mapper
            var usuario = cliente.ToUsuarioEntity();

            //Mapeamos al cliente con mapper 
            var client = cliente.ToClienteEntity();

            //Creamos el cliente y al usuario con el
            if (await _repo_client.AddAsync(client,usuario))
            {
                return ServiceResult.Ok();
            }
            else
            {               
                return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al guardar el cliente");
            }
        }

        public async Task<ServiceResult> UpdateAsync(ClientesDto cliente)
        {
            ///Valida la existencia de otro cliente con el mismo usuario
            if (await _repo_usu.ExistUsuario(cliente.ID_USUARIO, cliente.USUARIO))
            {
                return ServiceResult.Fail(ErrorStatus.Duplicate, "Ya existe un registro con el mismo usuario");
            }

            var valid = await _repo_client.GetByIdAsync(cliente.ID_CLIENTE);//Verifica la existencia
            if (valid == null) return ServiceResult.Fail(ErrorStatus.NotFound, "El cliente no existe");

            //Mapeamos al usuario con el mapper
            var usuario = cliente.ToEntityUsuario(valid.USUARIOS.PASSWORD_HASH); //Enviamos la contraseña actual del usuario       

            //Mapeamos al cliente con el mapper
            var client = cliente.ToEntity();

            if (await _repo_client.UpdateAsync(client,usuario))//Actualizamos el cliente y su usuario (unicamente el usuario no la contraseña)
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al actualizar el cliente");
            }
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var cliente = await _repo_client.GetByIdAsync(id);//Valida la existencia del cliente
            if (cliente == null) return ServiceResult.Fail(ErrorStatus.NotFound, "El cliente no existe");

            //Valida e indica el estado de la operacion 
            if (await _repo_usu.DeleteAsync(cliente.USUARIOS))
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al eliminar al cliente");
            }
        }
    }
}
