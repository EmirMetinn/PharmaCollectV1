using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    internal class IslemTuruService : IIslemTuruService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IIslemTuruRepository _islemTuruRepository;

        public IslemTuruService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _islemTuruRepository = (IIslemTuruRepository)unitOfWork.GetRepository<IslemTuru>();
            _mapper = mapper;
        }

        public async Task<List<IslemTuruDTO>> GetAllAsync()
        {
            var entities = await _islemTuruRepository.GetAll();
            return _mapper.Map<List<IslemTuruDTO>>(entities);
        }

        public async Task<IslemTuruDTO> GetByIdAsync(int id)
        {
            var entity = await _islemTuruRepository.GetById(id);
            return _mapper.Map<IslemTuruDTO>(entity);
        }

        public async Task AddAsync(IslemTuruDTO dto)
        {
            var entity = _mapper.Map<IslemTuru>(dto);
            _islemTuruRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IslemTuruDTO dto)
        {
            var entity = _mapper.Map<IslemTuru>(dto);

            if (entity == null)
                throw new Exception("İşlem Türü bulunamadı");

            _islemTuruRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(IslemTuruDTO dto)
        {
            var entity = _mapper.Map<IslemTuru>(dto);
            _islemTuruRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }
    }
} 