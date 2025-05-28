using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class KategoriService : IKategoriService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public KategoriService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<KategoriDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.Repository<Kategori>().GetAllAsync();
            return _mapper.Map<List<KategoriDTO>>(entities);
        }

        public async Task<KategoriDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Repository<Kategori>().GetByIdAsync(id);
            return _mapper.Map<KategoriDTO>(entity);
        }

        public async Task<KategoriDTO> AddAsync(KategoriCreateDTO dto)
        {
            var entity = _mapper.Map<Kategori>(dto);
            await _unitOfWork.Repository<Kategori>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<KategoriDTO>(entity);
        }

        public async Task UpdateAsync(int id, KategoriUpdateDTO dto)
        {
            var entity = await _unitOfWork.Repository<Kategori>().GetByIdAsync(id);
            if (entity == null)
                throw new Exception("Kategori bulunamadı");

            _mapper.Map(dto, entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Repository<Kategori>().DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
} 