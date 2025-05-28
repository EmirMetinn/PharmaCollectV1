using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class SistemAyarService : ISistemAyarService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SistemAyarService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SistemAyarDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.Repository<SistemAyar>().GetAllAsync();
            return _mapper.Map<List<SistemAyarDTO>>(entities);
        }

        public async Task<SistemAyarDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Repository<SistemAyar>().GetByIdAsync(id);
            return _mapper.Map<SistemAyarDTO>(entity);
        }

        public async Task<SistemAyarDTO?> GetByAnahtarAsync(string anahtar)
        {
            var entity = await _unitOfWork.Repository<SistemAyar>()
                .GetQueryable()
                .FirstOrDefaultAsync(sa => sa.Anahtar == anahtar);
            return _mapper.Map<SistemAyarDTO>(entity);
        }

        public async Task<SistemAyarDTO> AddAsync(SistemAyarCreateDTO dto)
        {
            var entity = _mapper.Map<SistemAyar>(dto);
            await _unitOfWork.Repository<SistemAyar>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<SistemAyarDTO>(entity);
        }

        public async Task UpdateAsync(int id, SistemAyarUpdateDTO dto)
        {
            var entity = await _unitOfWork.Repository<SistemAyar>().GetByIdAsync(id);
            if (entity == null)
                throw new Exception("Sistem ayarı bulunamadı");

            _mapper.Map(dto, entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Repository<SistemAyar>().DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
} 