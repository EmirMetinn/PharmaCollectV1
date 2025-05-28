using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    internal class RolService : IRolService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RolService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<RolDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.Rol.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<RolDTO>>(list);
        }

        public async Task<RolDTO> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Rol.GetByIdWithIncludes(id);
            return _mapper.Map<RolDTO>(entity);
        }

        public async Task AddAsync(RolDTO dto)
        {
            var entity = _mapper.Map<Rol>(dto);
            _unitOfWork.Rol.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(RolDTO dto)
        {
            var entity = _mapper.Map<Rol>(dto);
            _unitOfWork.Rol.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Rol.GetByIdAsync(id);
            _unitOfWork.Rol.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<RolDTO> GetByRolAdiAsync(string rolAdi)
        {
            var entity = await _unitOfWork.Rol.GetByRolAdiAsync(rolAdi);
            return _mapper.Map<RolDTO>(entity);
        }

        public async Task<List<RolDTO>> GetByYetkiSeviyesiAsync(int yetkiSeviyesi)
        {
            var list = await _unitOfWork.Rol.GetByYetkiSeviyesiAsync(yetkiSeviyesi);
            return _mapper.Map<List<RolDTO>>(list);
        }

        public async Task<List<RolDTO>> GetAktifRollerAsync()
        {
            var list = await _unitOfWork.Rol.GetAktifRollerAsync();
            return _mapper.Map<List<RolDTO>>(list);
        }

        public async Task<bool> RolAdiVarMiAsync(string rolAdi)
        {
            return await _unitOfWork.Rol.RolAdiVarMiAsync(rolAdi);
        }
    }
} 