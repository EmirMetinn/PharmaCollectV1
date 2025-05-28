using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    internal class SatisIlanService : ISatisIlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SatisIlanService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SatisIlanDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.SatisIlan.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<SatisIlanDTO>>(list);
        }

        public async Task<SatisIlanDTO> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.SatisIlan.GetByIdWithIncludes(id);
            return _mapper.Map<SatisIlanDTO>(entity);
        }

        public async Task AddAsync(SatisIlanDTO dto)
        {
            var entity = _mapper.Map<SatisIlan>(dto);
            _unitOfWork.SatisIlan.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(SatisIlanDTO dto)
        {
            var entity = _mapper.Map<SatisIlan>(dto);
            _unitOfWork.SatisIlan.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.SatisIlan.GetByIdAsync(id);
            _unitOfWork.SatisIlan.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<SatisIlanDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var list = await _unitOfWork.SatisIlan.GetByEczaneIdAsync(eczaneId);
            return _mapper.Map<List<SatisIlanDTO>>(list);
        }

        public async Task<List<SatisIlanDTO>> GetByUrunIdAsync(int urunId)
        {
            var list = await _unitOfWork.SatisIlan.GetByUrunIdAsync(urunId);
            return _mapper.Map<List<SatisIlanDTO>>(list);
        }

        public async Task<List<SatisIlanDTO>> GetByDurumAsync(string durum)
        {
            var list = await _unitOfWork.SatisIlan.GetByDurumAsync(durum);
            return _mapper.Map<List<SatisIlanDTO>>(list);
        }

        public async Task<List<SatisIlanDTO>> GetAktifIlanlarAsync()
        {
            var list = await _unitOfWork.SatisIlan.GetAktifIlanlarAsync();
            return _mapper.Map<List<SatisIlanDTO>>(list);
        }

        public async Task<List<SatisIlanDTO>> GetByFiyatAralikAsync(decimal minFiyat, decimal maxFiyat)
        {
            var list = await _unitOfWork.SatisIlan.GetByFiyatAralikAsync(minFiyat, maxFiyat);
            return _mapper.Map<List<SatisIlanDTO>>(list);
        }

        public async Task<List<SatisIlanDTO>> GetByIlceIdAsync(int ilceId)
        {
            var list = await _unitOfWork.SatisIlan.GetByIlceIdAsync(ilceId);
            return _mapper.Map<List<SatisIlanDTO>>(list);
        }
    }
} 