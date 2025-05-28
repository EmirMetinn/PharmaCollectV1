using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class TedarikciService : ITedarikciService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TedarikciService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TedarikciDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.Repository<Tedarikci>().GetAllAsync();
            return _mapper.Map<List<TedarikciDTO>>(entities);
        }

        public async Task<TedarikciDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Repository<Tedarikci>().GetByIdAsync(id);
            return _mapper.Map<TedarikciDTO>(entity);
        }

        public async Task<TedarikciDTO> AddAsync(TedarikciDTO dto)
        {
            var entity = _mapper.Map<Tedarikci>(dto);
            await _unitOfWork.Repository<Tedarikci>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<TedarikciDTO>(entity);
        }

        public async Task UpdateAsync(int id, TedarikciUpdateDTO dto)
        {
            var entity = await _unitOfWork.Repository<Tedarikci>().GetByIdAsync(id);
            if (entity == null)
                throw new Exception("Tedarikçi bulunamadı");

            _mapper.Map(dto, entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Repository<Tedarikci>().DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
} 