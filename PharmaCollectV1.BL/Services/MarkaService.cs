using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    internal class MarkaService : IMarkaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMarkaRepository _markaRepository;


        public MarkaService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _markaRepository = (IMarkaRepository)unitOfWork.GetRepository<Marka>();
            _mapper = mapper;
        }

        public async Task<List<MarkaDTO>> GetAllAsync()
        {
            var entities = await _markaRepository.GetAll();
            return _mapper.Map<List<MarkaDTO>>(entities);
        }

        public async Task<MarkaDTO?> GetByIdAsync(int id)
        {
            var entity = await _markaRepository.GetById(id);
            return _mapper.Map<MarkaDTO>(entity);
        }

        public async Task AddAsync(MarkaDTO dto)
        {
            var entity = _mapper.Map<Marka>(dto);
            _markaRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(MarkaDTO dto)
        {
            var entity = _mapper.Map<Marka>(dto);

            if (entity == null)
                throw new Exception("Marka bulunamadı");

            _markaRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(MarkaDTO dto)
        {
            var entity = _mapper.Map<Marka>(dto);
            _markaRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }
    }
} 