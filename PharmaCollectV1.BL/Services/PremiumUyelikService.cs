using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    internal class PremiumUyelikService : IPremiumUyelikService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PremiumUyelikService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<PremiumUyelikDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.PremiumUyelik.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<PremiumUyelikDTO>>(list);
        }

        public async Task<PremiumUyelikDTO> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.PremiumUyelik.GetByIdWithIncludes(id);
            return _mapper.Map<PremiumUyelikDTO>(entity);
        }

        public async Task AddAsync(PremiumUyelikDTO dto)
        {
            var entity = _mapper.Map<PremiumUyelik>(dto);
            _unitOfWork.PremiumUyelik.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(PremiumUyelikDTO dto)
        {
            var entity = _mapper.Map<PremiumUyelik>(dto);
            _unitOfWork.PremiumUyelik.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.PremiumUyelik.GetByIdAsync(id);
            _unitOfWork.PremiumUyelik.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<PremiumUyelikDTO> GetByEczaneIdAsync(int eczaneId)
        {
            var entity = await _unitOfWork.PremiumUyelik.GetByEczaneIdAsync(eczaneId);
            return _mapper.Map<PremiumUyelikDTO>(entity);
        }

        public async Task<List<PremiumUyelikDTO>> GetAktifUyeliklerAsync()
        {
            var list = await _unitOfWork.PremiumUyelik.GetAktifUyeliklerAsync();
            return _mapper.Map<List<PremiumUyelikDTO>>(list);
        }

        public async Task<List<PremiumUyelikDTO>> GetSonaErenUyeliklerAsync()
        {
            var list = await _unitOfWork.PremiumUyelik.GetSonaErenUyeliklerAsync();
            return _mapper.Map<List<PremiumUyelikDTO>>(list);
        }

        public async Task<List<PremiumUyelikDTO>> GetByBaslangicTarihiAralikAsync(DateTime baslangic, DateTime bitis)
        {
            var list = await _unitOfWork.PremiumUyelik.GetByBaslangicTarihiAralikAsync(baslangic, bitis);
            return _mapper.Map<List<PremiumUyelikDTO>>(list);
        }

        public async Task<List<PremiumUyelikDTO>> GetByBitisTarihiAralikAsync(DateTime baslangic, DateTime bitis)
        {
            var list = await _unitOfWork.PremiumUyelik.GetByBitisTarihiAralikAsync(baslangic, bitis);
            return _mapper.Map<List<PremiumUyelikDTO>>(list);
        }
    }
} 