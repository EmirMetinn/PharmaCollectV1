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
    internal class TeslimatService : ITeslimatService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TeslimatService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<TeslimatDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.Teslimat.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<TeslimatDTO>>(list);
        }

        public async Task<TeslimatDTO> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Teslimat.GetByIdWithIncludes(id);
            return _mapper.Map<TeslimatDTO>(entity);
        }

        public async Task AddAsync(TeslimatDTO dto)
        {
            var entity = _mapper.Map<Teslimat>(dto);
            _unitOfWork.Teslimat.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(TeslimatDTO dto)
        {
            var entity = _mapper.Map<Teslimat>(dto);
            _unitOfWork.Teslimat.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Teslimat.GetByIdAsync(id);
            _unitOfWork.Teslimat.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<TeslimatDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var list = await _unitOfWork.Teslimat.GetByEczaneIdAsync(eczaneId);
            return _mapper.Map<List<TeslimatDTO>>(list);
        }

        public async Task<List<TeslimatDTO>> GetBySurucuIdAsync(int surucuId)
        {
            var list = await _unitOfWork.Teslimat.GetBySurucuIdAsync(surucuId);
            return _mapper.Map<List<TeslimatDTO>>(list);
        }

        public async Task<List<TeslimatDTO>> GetByDurumAsync(string durum)
        {
            var list = await _unitOfWork.Teslimat.GetByDurumAsync(durum);
            return _mapper.Map<List<TeslimatDTO>>(list);
        }

        public async Task<List<TeslimatDTO>> GetByTarihAralikAsync(DateTime baslangic, DateTime bitis)
        {
            var list = await _unitOfWork.Teslimat.GetByTarihAralikAsync(baslangic, bitis);
            return _mapper.Map<List<TeslimatDTO>>(list);
        }
    }
} 