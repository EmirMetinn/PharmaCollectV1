using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class UrunService : IUrunService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UrunService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<UrunDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.Repository<Urun>().GetAllAsync();
            return _mapper.Map<List<UrunDTO>>(entities);
        }

        public async Task<UrunDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Repository<Urun>().GetByIdAsync(id);
            return _mapper.Map<UrunDTO>(entity);
        }

        public async Task<UrunDTO> AddAsync(UrunCreateDTO dto)
        {
            var entity = _mapper.Map<Urun>(dto);
            await _unitOfWork.Repository<Urun>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<UrunDTO>(entity);
        }

        public async Task UpdateAsync(int id, UrunUpdateDTO dto)
        {
            var entity = await _unitOfWork.Repository<Urun>().GetByIdAsync(id);
            if (entity == null)
                throw new Exception("Ürün bulunamadı");

            _mapper.Map(dto, entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Repository<Urun>().DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
} 