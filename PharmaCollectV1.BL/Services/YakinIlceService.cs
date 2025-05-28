using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class YakinIlceService : IYakinIlceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public YakinIlceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<YakinIlceDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.Repository<YakinIlce>().GetAllAsync();
            return _mapper.Map<List<YakinIlceDTO>>(entities);
        }

        public async Task<YakinIlceDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Repository<YakinIlce>().GetByIdAsync(id);
            return _mapper.Map<YakinIlceDTO>(entity);
        }

        public async Task<List<YakinIlceDTO>> GetByIlceIdAsync(int ilceId)
        {
            var entities = await _unitOfWork.Repository<YakinIlce>()
                .GetQueryable()
                .Where(yi => yi.IlceId == ilceId || yi.YakinIlceId == ilceId)
                .ToListAsync();
            return _mapper.Map<List<YakinIlceDTO>>(entities);
        }

        public async Task<YakinIlceDTO> AddAsync(YakinIlceCreateDTO dto)
        {
            var entity = _mapper.Map<YakinIlce>(dto);
            await _unitOfWork.Repository<YakinIlce>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<YakinIlceDTO>(entity);
        }

        public async Task UpdateAsync(int id, YakinIlceUpdateDTO dto)
        {
            var entity = await _unitOfWork.Repository<YakinIlce>().GetByIdAsync(id);
            if (entity == null)
                throw new Exception("Yakın ilçe bulunamadı");

            _mapper.Map(dto, entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Repository<YakinIlce>().DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
} 