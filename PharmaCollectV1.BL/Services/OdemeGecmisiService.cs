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
    internal class OdemeGecmisiService : IOdemeGecmisiService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OdemeGecmisiService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<OdemeGecmisiDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.OdemeGecmisi.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<OdemeGecmisiDTO>>(list);
        }

        public async Task<OdemeGecmisiDTO> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.OdemeGecmisi.GetByIdWithIncludes(id);
            return _mapper.Map<OdemeGecmisiDTO>(entity);
        }

        public async Task AddAsync(OdemeGecmisiDTO dto)
        {
            var entity = _mapper.Map<OdemeGecmisi>(dto);
            _unitOfWork.OdemeGecmisi.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(OdemeGecmisiDTO dto)
        {
            var entity = _mapper.Map<OdemeGecmisi>(dto);
            _unitOfWork.OdemeGecmisi.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.OdemeGecmisi.GetByIdAsync(id);
            _unitOfWork.OdemeGecmisi.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<OdemeGecmisiDTO>> GetByDateRangeAsync(DateTime baslangic, DateTime bitis)
        {
            var list = await _unitOfWork.OdemeGecmisi.GetByDateRangeAsync(baslangic, bitis);
            return _mapper.Map<List<OdemeGecmisiDTO>>(list);
        }

        public async Task<List<OdemeGecmisiDTO>> GetByEczaneAsync(int eczaneId)
        {
            var list = await _unitOfWork.OdemeGecmisi.GetByEczaneAsync(eczaneId);
            return _mapper.Map<List<OdemeGecmisiDTO>>(list);
        }

        public async Task<List<OdemeGecmisiDTO>> GetByOdemeSekliAsync(string odemeSekli)
        {
            var list = await _unitOfWork.OdemeGecmisi.GetByOdemeSekliAsync(odemeSekli);
            return _mapper.Map<List<OdemeGecmisiDTO>>(list);
        }

        public async Task<List<OdemeGecmisiDTO>> GetByDurumAsync(string durum)
        {
            var list = await _unitOfWork.OdemeGecmisi.GetByDurumAsync(durum);
            return _mapper.Map<List<OdemeGecmisiDTO>>(list);
        }

        public async Task<decimal> GetToplamOdemeAsync(int eczaneId)
        {
            return await _unitOfWork.OdemeGecmisi.GetToplamOdemeAsync(eczaneId);
        }

        public async Task<OdemeGecmisiDTO> GetByIslemKodAsync(string islemKod)
        {
            var entity = await _unitOfWork.OdemeGecmisi.GetByIslemKodAsync(islemKod);
            return _mapper.Map<OdemeGecmisiDTO>(entity);
        }
    }
} 