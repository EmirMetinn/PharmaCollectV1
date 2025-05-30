using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    internal class YakinIlceService : IYakinIlceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IYakinIlceRepository _yakinIlceRepository;



        public YakinIlceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _yakinIlceRepository = (IYakinIlceRepository)unitOfWork.GetRepository<YakinIlce>();
            _mapper = mapper;
        }

        public async Task<List<YakinIlceDTO>> GetAllAsync()
        {
            var entities = await _yakinIlceRepository.GetAll();
            return _mapper.Map<List<YakinIlceDTO>>(entities);
        }

        public async Task<YakinIlceDTO?> GetByIdAsync(int id)
        {
            var entity = await _yakinIlceRepository.GetById(id);
            return _mapper.Map<YakinIlceDTO>(entity);
        }


        public async Task AddAsync(YakinIlceDTO dto)
        {
            var entity = _mapper.Map<YakinIlce>(dto);
            _yakinIlceRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(YakinIlceDTO dto)
        {
            var entity = _mapper.Map<YakinIlce>(dto);

            if (entity == null)
                throw new Exception("Yakın İlçe bulunamadı");

            _yakinIlceRepository.Update(entity);
            await _unitOfWork.SaveAsync(); ;
        }

        public async Task DeleteAsync(YakinIlceDTO dto)
        {
            var entity = _mapper.Map<YakinIlce>(dto);
            _yakinIlceRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }
    }
} 