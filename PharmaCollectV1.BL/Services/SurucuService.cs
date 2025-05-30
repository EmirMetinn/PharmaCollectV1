using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    internal class SurucuService : ISurucuService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ISurucuRepository  _surucuRepository;

        public SurucuService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _surucuRepository = (ISurucuRepository)unitOfWork.GetRepository<Surucu>();
            _mapper = mapper;
        }

        public async Task<List<SurucuDTO>> GetAllAsync()
        {
            var entities = await _surucuRepository.GetAll();
            return _mapper.Map<List<SurucuDTO>>(entities);
        }

        public async Task<SurucuDTO?> GetByIdAsync(int id)
        {
            var entity = await _surucuRepository.GetById(id);
            return _mapper.Map<SurucuDTO>(entity);
        }


        public async Task AddAsync(SurucuDTO dto)
        {
            var entity = _mapper.Map<Surucu>(dto);
            _surucuRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(SurucuDTO dto)
        {
            var entity = _mapper.Map<Surucu>(dto);

            if (entity == null)
                throw new Exception("Sürücü bulunamadı");

            _surucuRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(SurucuDTO dto)
        {
            var entity = _mapper.Map<Surucu>(dto);
            _surucuRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

      
        
    }
} 