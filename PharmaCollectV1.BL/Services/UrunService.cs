using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Abstract;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    internal class UrunService : IUrunService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUrunRepository _urunRepository;

        public UrunService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _urunRepository= (IUrunRepository)unitOfWork.GetRepository<Urun>();
            _mapper = mapper;
        }

        public async Task<List<UrunDTO>> GetAllAsync()
        {
            var entities = await _urunRepository.GetAll();
            return _mapper.Map<List<UrunDTO>>(entities);
        }

        public async Task<UrunDTO?> GetByIdAsync(int id)
        {
            var entity = await _urunRepository.GetById(id);
            return _mapper.Map<UrunDTO>(entity);
        }

        public async Task AddAsync(UrunDTO dto)
        {
            var entity = _mapper.Map<Urun>(dto);
            _urunRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(UrunDTO dto)
        {
            var entity = _mapper.Map<Urun>(dto);
           
            if (entity == null)
                throw new Exception("Ürün bulunamadı");

            _urunRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(UrunDTO dto)
        {
            var entity = _mapper.Map<Urun>(dto);
            _urunRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }
    }
} 