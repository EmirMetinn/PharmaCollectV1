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
    internal class EczaneTalepService : IEczaneTalepService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EczaneTalepService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<EczaneTalepDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.EczaneTalep.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<EczaneTalepDTO>>(list);
        }

        public async Task<EczaneTalepDTO> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.EczaneTalep.GetByIdWithIncludes(id);
            return _mapper.Map<EczaneTalepDTO>(entity);
        }

        public async Task AddAsync(EczaneTalepDTO dto)
        {
            var entity = _mapper.Map<EczaneTalep>(dto);
            _unitOfWork.EczaneTalep.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(EczaneTalepDTO dto)
        {
            var entity = _mapper.Map<EczaneTalep>(dto);
            _unitOfWork.EczaneTalep.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.EczaneTalep.GetByIdAsync(id);
            _unitOfWork.EczaneTalep.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<EczaneTalepDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var list = await _unitOfWork.EczaneTalep.GetByEczaneIdAsync(eczaneId);
            return _mapper.Map<List<EczaneTalepDTO>>(list);
        }

        public async Task<List<EczaneTalepDTO>> GetByUrunIdAsync(int urunId)
        {
            var list = await _unitOfWork.EczaneTalep.GetByUrunIdAsync(urunId);
            return _mapper.Map<List<EczaneTalepDTO>>(list);
        }

        public async Task<List<EczaneTalepDTO>> GetByDurumAsync(string durum)
        {
            var list = await _unitOfWork.EczaneTalep.GetByDurumAsync(durum);
            return _mapper.Map<List<EczaneTalepDTO>>(list);
        }

        public async Task<List<EczaneTalepDTO>> GetAktifTaleplerAsync()
        {
            var list = await _unitOfWork.EczaneTalep.GetAktifTaleplerAsync();
            return _mapper.Map<List<EczaneTalepDTO>>(list);
        }

        public async Task<List<EczaneTalepDTO>> GetByTarihAralikAsync(DateTime baslangic, DateTime bitis)
        {
            var list = await _unitOfWork.EczaneTalep.GetByTarihAralikAsync(baslangic, bitis);
            return _mapper.Map<List<EczaneTalepDTO>>(list);
        }
    }
} 