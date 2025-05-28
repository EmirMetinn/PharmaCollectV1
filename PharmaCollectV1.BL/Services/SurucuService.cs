using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class SurucuService : ISurucuService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SurucuService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SurucuDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.SurucuRepository.GetAllAsync();
            return _mapper.Map<List<SurucuDTO>>(entities);
        }

        public async Task<SurucuDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.SurucuRepository.GetByIdAsync(id);
            return _mapper.Map<SurucuDTO>(entity);
        }

        public async Task<List<SurucuDTO>> GetAvailableDriversAsync()
        {
            var entities = await _unitOfWork.SurucuRepository.GetAvailableDriversAsync();
            return _mapper.Map<List<SurucuDTO>>(entities);
        }

        public async Task<List<SurucuDTO>> GetByBolgeAsync(int bolgeId)
        {
            var entities = await _unitOfWork.SurucuRepository.GetByBolgeAsync(bolgeId);
            return _mapper.Map<List<SurucuDTO>>(entities);
        }

        public async Task<bool> IsAvailableForDeliveryAsync(int surucuId)
        {
            return await _unitOfWork.SurucuRepository.IsAvailableForDeliveryAsync(surucuId);
        }

        public async Task<SurucuDTO> AddAsync(SurucuCreateDTO dto)
        {
            var entity = _mapper.Map<Surucu>(dto);
            await _unitOfWork.SurucuRepository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<SurucuDTO>(entity);
        }

        public async Task UpdateAsync(int id, SurucuUpdateDTO dto)
        {
            var entity = await _unitOfWork.SurucuRepository.GetByIdAsync(id);
            if (entity == null)
                throw new Exception("Sürücü bulunamadı");

            _mapper.Map(dto, entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.SurucuRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AssignToBolgeAsync(int surucuId, int bolgeId)
        {
            var surucu = await _unitOfWork.SurucuRepository.GetByIdAsync(surucuId);
            if (surucu == null)
                throw new Exception("Sürücü bulunamadı");

            var bolgeAtama = new SurucuBolgeAtama
            {
                SurucuId = surucuId,
                IlceId = bolgeId,
                AtamaTarihi = DateTime.Now
            };

            await _unitOfWork.Repository<SurucuBolgeAtama>().AddAsync(bolgeAtama);
            await _unitOfWork.SaveChangesAsync();
        }
    }
} 