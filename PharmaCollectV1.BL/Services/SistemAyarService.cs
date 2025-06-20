using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    public class SistemAyarService : ISistemAyarService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<SistemAyar> _sistemAyarRepository;

        public SistemAyarService(ISistemAyarRepository odemeGecmisiRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sistemAyarRepository = _unitOfWork.GetRepository<SistemAyar>();
            _mapper = mapper;
        }

        public async Task<List<SistemAyarDTO>> GetAllAsync()
        {
            var query = await _sistemAyarRepository.GetAll();
            //var list = await query.ToListAsync();
            return _mapper.Map<List<SistemAyarDTO>>(query);
        }

        public async Task<SistemAyarDTO?> GetByIdAsync(int id)
        {
            var entity = await _sistemAyarRepository.GetById(id);
            return _mapper.Map<SistemAyarDTO>(entity);
        }

        public async Task AddAsync(SistemAyarDTO dto)
        {
            var entity = _mapper.Map<SistemAyar>(dto);
            _sistemAyarRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(SistemAyarDTO dto)
        {
            var entity = _mapper.Map<SistemAyar>(dto);

            if (entity == null)
                throw new Exception("Sistem ayarı bulunamadı");

            _sistemAyarRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(SistemAyarDTO dto)
        {
            var entity = _mapper.Map<SistemAyar>(dto);
            _sistemAyarRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }
    }
} 