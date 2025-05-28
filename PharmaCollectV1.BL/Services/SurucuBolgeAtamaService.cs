using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class SurucuBolgeAtamaService : ISurucuBolgeAtamaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SurucuBolgeAtamaService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SurucuBolgeAtamaDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.Repository<SurucuBolgeAtama>().GetAllAsync();
            return _mapper.Map<List<SurucuBolgeAtamaDTO>>(entities);
        }

        public async Task<SurucuBolgeAtamaDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Repository<SurucuBolgeAtama>().GetByIdAsync(id);
            return _mapper.Map<SurucuBolgeAtamaDTO>(entity);
        }

        public async Task<List<SurucuBolgeAtamaDTO>> GetBySurucuIdAsync(int surucuId)
        {
            var entities = await _unitOfWork.Repository<SurucuBolgeAtama>()
                .GetQueryable()
                .Where(sba => sba.SurucuId == surucuId)
                .ToListAsync();
            return _mapper.Map<List<SurucuBolgeAtamaDTO>>(entities);
        }

        public async Task<List<SurucuBolgeAtamaDTO>> GetByIlceIdAsync(int ilceId)
        {
            var entities = await _unitOfWork.Repository<SurucuBolgeAtama>()
                .GetQueryable()
                .Where(sba => sba.IlceId == ilceId)
                .ToListAsync();
            return _mapper.Map<List<SurucuBolgeAtamaDTO>>(entities);
        }

        public async Task<SurucuBolgeAtamaDTO> AddAsync(SurucuBolgeAtamaCreateDTO dto)
        {
            var entity = _mapper.Map<SurucuBolgeAtama>(dto);
            await _unitOfWork.Repository<SurucuBolgeAtama>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<SurucuBolgeAtamaDTO>(entity);
        }

        public async Task UpdateAsync(int id, SurucuBolgeAtamaUpdateDTO dto)
        {
            var entity = await _unitOfWork.Repository<SurucuBolgeAtama>().GetByIdAsync(id);
            if (entity == null)
                throw new Exception("Sürücü bölge ataması bulunamadı");

            _mapper.Map(dto, entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Repository<SurucuBolgeAtama>().DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
} 