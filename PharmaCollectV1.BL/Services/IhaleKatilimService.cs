using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    internal class IhaleKatilimService : IIhaleKatilimService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IIhaleKatilimRepository _ihaleKatilimRepository;
        public IhaleKatilimService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _ihaleKatilimRepository = (IIhaleKatilimRepository)unitOfWork.GetRepository<IhaleKatilim>();
        }

        public async Task<List<IhaleKatilimDTO>> GetAllAsync()
        {
            var entities = await _ihaleKatilimRepository.GetAll();
            return _mapper.Map<List<IhaleKatilimDTO>>(entities);
        }

        public async Task<IhaleKatilimDTO?> GetByIdAsync(int id)
        {
            var entity = await _ihaleKatilimRepository.GetById(id);
            return _mapper.Map<IhaleKatilimDTO>(entity);
        }

        public async Task<List<IhaleKatilimDTO>> GetByIhaleIdAsync(int ihaleId)
        {
            var entities = await _ihaleKatilimRepository.GetById(ihaleId);
            return _mapper.Map<List<IhaleKatilimDTO>>(entities);
        }

        public async Task<List<IhaleKatilimDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var entities = await _ihaleKatilimRepository.GetById(eczaneId);
            return _mapper.Map<List<IhaleKatilimDTO>>(entities);
        }



        public async Task AddAsync(IhaleKatilimDTO dto)
        {
            var entity = _mapper.Map<IhaleKatilim>(dto);
            _ihaleKatilimRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IhaleKatilimDTO dto)
        {
            var entity = _mapper.Map<IhaleKatilim>(dto);

            if (entity == null)
                throw new Exception("İhale Katılımı bulunamadı");

            _ihaleKatilimRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(IhaleKatilimDTO dto)
        {
            var entity = _mapper.Map<IhaleKatilim>(dto);
            _ihaleKatilimRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }


    }
} 