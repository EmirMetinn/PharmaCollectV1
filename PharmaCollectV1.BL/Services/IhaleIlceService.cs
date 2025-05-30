using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    internal class IhaleIlceService : IIhaleIlceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IIhaleIlceRepository _ihaleIlceRepository;

        public IhaleIlceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _ihaleIlceRepository = (IIhaleIlceRepository)unitOfWork.GetRepository<IhaleIlce>();
            _mapper = mapper;
        }

        public async Task<List<IhaleIlceDTO>> GetAllAsync()
        {
            var list = await _ihaleIlceRepository.GetAll();
            return _mapper.Map<List<IhaleIlceDTO>>(list);
        }

        public async Task<IhaleIlceDTO> GetByIdAsync(int id)
        {
            var entity = await _ihaleIlceRepository.GetById(id);
            return _mapper.Map<IhaleIlceDTO>(entity);
        }

        public async Task AddAsync(IhaleIlceDTO dto)
        {
            var entity = _mapper.Map<IhaleIlce>(dto);
            _ihaleIlceRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IhaleIlceDTO dto)
        {
            var entity = _mapper.Map<IhaleIlce>(dto);

            if (entity == null)
                throw new Exception("Ihale İlçe bulunamadı");

            _ihaleIlceRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(IhaleIlceDTO dto)
        {
            var entity = _mapper.Map<IhaleIlce>(dto);
            _ihaleIlceRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

      
    }
} 