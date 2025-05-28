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
    internal class IhaleIlceService : IIhaleIlceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public IhaleIlceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<IhaleIlceDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.IhaleIlce.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<IhaleIlceDTO>>(list);
        }

        public async Task<IhaleIlceDTO> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.IhaleIlce.GetByIdWithIncludes(id);
            return _mapper.Map<IhaleIlceDTO>(entity);
        }

        public async Task AddAsync(IhaleIlceDTO dto)
        {
            var entity = _mapper.Map<IhaleIlce>(dto);
            _unitOfWork.IhaleIlce.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IhaleIlceDTO dto)
        {
            var entity = _mapper.Map<IhaleIlce>(dto);
            _unitOfWork.IhaleIlce.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.IhaleIlce.GetByIdAsync(id);
            _unitOfWork.IhaleIlce.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<IhaleIlceDTO>> GetByIhaleIdAsync(int ihaleId)
        {
            var list = await _unitOfWork.IhaleIlce.GetByIhaleIdAsync(ihaleId);
            return _mapper.Map<List<IhaleIlceDTO>>(list);
        }

        public async Task<List<IhaleIlceDTO>> GetByIlceIdAsync(int ilceId)
        {
            var list = await _unitOfWork.IhaleIlce.GetByIlceIdAsync(ilceId);
            return _mapper.Map<List<IhaleIlceDTO>>(list);
        }

        public async Task<bool> IlceIhaledeMiAsync(int ihaleId, int ilceId)
        {
            return await _unitOfWork.IhaleIlce.IlceIhaledeMiAsync(ihaleId, ilceId);
        }

        public async Task<List<IhaleIlceDTO>> GetAktifIhalelerinIlceleriAsync()
        {
            var list = await _unitOfWork.IhaleIlce.GetAktifIhalelerinIlceleriAsync();
            return _mapper.Map<List<IhaleIlceDTO>>(list);
        }

        public async Task TopluIlceEkleAsync(int ihaleId, List<int> ilceIdler)
        {
            await _unitOfWork.IhaleIlce.TopluIlceEkleAsync(ihaleId, ilceIdler);
            await _unitOfWork.SaveAsync();
        }
    }
} 