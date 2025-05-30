using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    internal class TedarikciService : ITedarikciService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITedarikciRepository _tedarikcirepository;

        public TedarikciService(ITedarikciRepository tedarikciRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _tedarikcirepository = (ITedarikciRepository)unitOfWork.GetRepository<Tedarikci>();
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TedarikciDTO>> GetAllAsync()
        {
            var entities = await _tedarikcirepository.GetAll();
            return _mapper.Map<List<TedarikciDTO>>(entities);
        }

        public async Task<TedarikciDTO?> GetByIdAsync(int id)
        {
            var entity = await _tedarikcirepository.GetById(id);
            return _mapper.Map<TedarikciDTO>(entity);
        }

        public async Task AddAsync(TedarikciDTO dto)
        {
            var entity = _mapper.Map<Tedarikci>(dto);
            _tedarikcirepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync( TedarikciDTO dto)
        {
            var entity = _mapper.Map<Tedarikci>(dto);

            if (entity == null)
                throw new Exception("Tedarikçi bulunamadı");

            _tedarikcirepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(TedarikciDTO dto)
        {
            var entity = _mapper.Map<Tedarikci>(dto);
            _tedarikcirepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }
    }
} 