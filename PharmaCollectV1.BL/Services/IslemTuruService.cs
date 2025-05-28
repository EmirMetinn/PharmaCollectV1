using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class IslemTuruService : IIslemTuruService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public IslemTuruService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<IslemTuruDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.Repository<IslemTuru>().GetAllAsync();
            return _mapper.Map<List<IslemTuruDTO>>(entities);
        }

        public async Task<IslemTuruDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Repository<IslemTuru>().GetByIdAsync(id);
            return _mapper.Map<IslemTuruDTO>(entity);
        }

        public async Task<IslemTuruDTO> AddAsync(IslemTuruCreateDTO dto)
        {
            var entity = _mapper.Map<IslemTuru>(dto);
            await _unitOfWork.Repository<IslemTuru>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<IslemTuruDTO>(entity);
        }

        public async Task UpdateAsync(int id, IslemTuruUpdateDTO dto)
        {
            var entity = await _unitOfWork.Repository<IslemTuru>().GetByIdAsync(id);
            if (entity == null)
                throw new Exception("İşlem türü bulunamadı");

            _mapper.Map(dto, entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Repository<IslemTuru>().DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
} 