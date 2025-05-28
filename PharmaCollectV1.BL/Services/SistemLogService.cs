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
    internal class SistemLogService : ISistemLogService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SistemLogService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SistemLogDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.SistemLog.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<SistemLogDTO>>(list);
        }

        public async Task<SistemLogDTO> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.SistemLog.GetByIdWithIncludes(id);
            return _mapper.Map<SistemLogDTO>(entity);
        }

        public async Task AddAsync(SistemLogDTO dto)
        {
            var entity = _mapper.Map<SistemLog>(dto);
            _unitOfWork.SistemLog.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(SistemLogDTO dto)
        {
            var entity = _mapper.Map<SistemLog>(dto);
            _unitOfWork.SistemLog.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.SistemLog.GetByIdAsync(id);
            _unitOfWork.SistemLog.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<SistemLogDTO>> GetByLogTuruAsync(string logTuru)
        {
            var list = await _unitOfWork.SistemLog.GetByLogTuruAsync(logTuru);
            return _mapper.Map<List<SistemLogDTO>>(list);
        }

        public async Task<List<SistemLogDTO>> GetByTarihAralikAsync(DateTime baslangic, DateTime bitis)
        {
            var list = await _unitOfWork.SistemLog.GetByTarihAralikAsync(baslangic, bitis);
            return _mapper.Map<List<SistemLogDTO>>(list);
        }

        public async Task<List<SistemLogDTO>> GetByKullaniciIdAsync(int kullaniciId)
        {
            var list = await _unitOfWork.SistemLog.GetByKullaniciIdAsync(kullaniciId);
            return _mapper.Map<List<SistemLogDTO>>(list);
        }

        public async Task<List<SistemLogDTO>> GetByIpAdresAsync(string ipAdres)
        {
            var list = await _unitOfWork.SistemLog.GetByIpAdresAsync(ipAdres);
            return _mapper.Map<List<SistemLogDTO>>(list);
        }

        public async Task<List<SistemLogDTO>> GetSonLoglarAsync(int adet)
        {
            var list = await _unitOfWork.SistemLog.GetSonLoglarAsync(adet);
            return _mapper.Map<List<SistemLogDTO>>(list);
        }

        public async Task<List<SistemLogDTO>> GetByHataKoduAsync(string hataKodu)
        {
            var list = await _unitOfWork.SistemLog.GetByHataKoduAsync(hataKodu);
            return _mapper.Map<List<SistemLogDTO>>(list);
        }

        public async Task LogEkleAsync(string islem, string aciklama, int? kullaniciId = null)
        {
            var log = new SistemLog
            {
                Islem = islem,
                Aciklama = aciklama,
                KullaniciId = kullaniciId,
                Tarih = DateTime.Now
            };

            _unitOfWork.SistemLog.Add(log);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<SistemLogDTO>> GetByIslemAsync(string islem)
        {
            var list = await _unitOfWork.SistemLog.GetByIslemAsync(islem);
            return _mapper.Map<List<SistemLogDTO>>(list);
        }
    }
} 