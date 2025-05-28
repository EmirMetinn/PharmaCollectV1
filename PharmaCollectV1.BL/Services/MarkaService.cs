using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class MarkaService : IMarkaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MarkaService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<MarkaDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.Repository<Marka>().GetAllAsync();
            return _mapper.Map<List<MarkaDTO>>(entities);
        }

        public async Task<MarkaDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Repository<Marka>().GetByIdAsync(id);
            return _mapper.Map<MarkaDTO>(entity);
        }

        public async Task<MarkaDTO> AddAsync(MarkaCreateDTO dto)
        {
            var entity = _mapper.Map<Marka>(dto);
            await _unitOfWork.Repository<Marka>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<MarkaDTO>(entity);
        }

        public async Task UpdateAsync(int id, MarkaUpdateDTO dto)
        {
            var entity = await _unitOfWork.Repository<Marka>().GetByIdAsync(id);
            if (entity == null)
                throw new Exception("Marka bulunamadı");

            _mapper.Map(dto, entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Repository<Marka>().DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
} 