using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    internal class SurucuBolgeAtamaService : ISurucuBolgeAtamaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ISurucuBolgeAtamaRepository _surucuBolgeAtamaRepository;

        public SurucuBolgeAtamaService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _surucuBolgeAtamaRepository = (ISurucuBolgeAtamaRepository)unitOfWork.GetRepository<SurucuBolgeAtama>();
        }

        public async Task<List<SurucuBolgeAtamaDTO>> GetAllAsync()
        {
            var entities = await _surucuBolgeAtamaRepository.GetAll();
            return _mapper.Map<List<SurucuBolgeAtamaDTO>>(entities);
        }

        public async Task<SurucuBolgeAtamaDTO?> GetByIdAsync(int id)
        {
            var entity = await _surucuBolgeAtamaRepository.GetById(id);
            return _mapper.Map<SurucuBolgeAtamaDTO>(entity);
        }

        public async Task<List<SurucuBolgeAtamaDTO>> GetBySurucuIdAsync(int surucuId)
        {
            var list = await _surucuBolgeAtamaRepository.GetById(surucuId);
            return _mapper.Map<List<SurucuBolgeAtamaDTO>>(list);
        }

        public async Task<List<SurucuBolgeAtamaDTO>> GetByIlceIdAsync(int ilceId)
        {
            var list = await _surucuBolgeAtamaRepository.GetById(ilceId);
            return _mapper.Map<List<SurucuBolgeAtamaDTO>>(list);
        }

        public async Task AddAsync(SurucuBolgeAtamaDTO dto)
        {
            var entity = _mapper.Map<SurucuBolgeAtama>(dto);
            _surucuBolgeAtamaRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(SurucuBolgeAtamaDTO dto)
        {
            var entity = _mapper.Map<SurucuBolgeAtama>(dto);

            if (entity == null)
                throw new Exception(" bulunamadı");

            _surucuBolgeAtamaRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(SurucuBolgeAtamaDTO dto)
        {
            var entity = _mapper.Map<SurucuBolgeAtama>(dto);
            _surucuBolgeAtamaRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }
    }
} 