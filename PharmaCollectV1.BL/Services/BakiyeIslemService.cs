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
    internal class BakiyeIslemService : IBakiyeIslemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BakiyeIslemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<BakiyeIslemDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.BakiyeIslem.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<BakiyeIslemDTO>>(list);
        }

        public async Task<BakiyeIslemDTO> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.BakiyeIslem.GetByIdWithIncludes(id);
            return _mapper.Map<BakiyeIslemDTO>(entity);
        }

        public async Task AddAsync(BakiyeIslemDTO dto)
        {
            var entity = _mapper.Map<BakiyeIslem>(dto);
            _unitOfWork.BakiyeIslem.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(BakiyeIslemDTO dto)
        {
            var entity = _mapper.Map<BakiyeIslem>(dto);
            _unitOfWork.BakiyeIslem.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.BakiyeIslem.GetByIdAsync(id);
            _unitOfWork.BakiyeIslem.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<BakiyeIslemDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var list = await _unitOfWork.BakiyeIslem.GetByEczaneIdAsync(eczaneId);
            return _mapper.Map<List<BakiyeIslemDTO>>(list);
        }

        public async Task<List<BakiyeIslemDTO>> GetByIslemTuruAsync(string islemTuru)
        {
            var list = await _unitOfWork.BakiyeIslem.GetByIslemTuruAsync(islemTuru);
            return _mapper.Map<List<BakiyeIslemDTO>>(list);
        }

        public async Task<List<BakiyeIslemDTO>> GetByTarihAralikAsync(DateTime baslangic, DateTime bitis)
        {
            var list = await _unitOfWork.BakiyeIslem.GetByTarihAralikAsync(baslangic, bitis);
            return _mapper.Map<List<BakiyeIslemDTO>>(list);
        }

        public async Task<decimal> GetToplamBakiyeAsync(int eczaneId)
        {
            return await _unitOfWork.BakiyeIslem.GetToplamBakiyeAsync(eczaneId);
        }

        public async Task<List<BakiyeIslemDTO>> GetSonIslemlerAsync(int eczaneId, int adet)
        {
            var list = await _unitOfWork.BakiyeIslem.GetSonIslemlerAsync(eczaneId, adet);
            return _mapper.Map<List<BakiyeIslemDTO>>(list);
        }
    }
} 