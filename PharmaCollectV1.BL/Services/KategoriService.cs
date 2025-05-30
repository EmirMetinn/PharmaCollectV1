using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    internal class KategoriService : IKategoriService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IKategoriRepository _kategoriRepository;


        public KategoriService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _kategoriRepository = (IKategoriRepository)unitOfWork.GetRepository<Kategori>();
            _mapper = mapper;
        }

        public async Task<List<KategoriDTO>> GetAllAsync()
        {
            var entities = await _kategoriRepository.GetAll();
            return _mapper.Map<List<KategoriDTO>>(entities);
        }

        public async Task<KategoriDTO> GetByIdAsync(int id)
        {
            var entity = await _kategoriRepository.GetById(id);
            return _mapper.Map<KategoriDTO>(entity);
        }

        public async Task AddAsync(KategoriDTO dto)
        {
            var entity = _mapper.Map<Kategori>(dto);
            _kategoriRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(KategoriDTO dto)
        {
            var entity = _mapper.Map<Kategori>(dto);

            if (entity == null)
                throw new Exception("Kategori bulunamadı");

            _kategoriRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(KategoriDTO dto)
        {
            var entity = _mapper.Map<Kategori>(dto);
            _kategoriRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }
    }
} 