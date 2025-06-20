using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.Core.Entities.Enums;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace PharmaCollectV1.BL.Services
{
    public class IhaleService : IIhaleService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<Ihale> _ihaleRepository; 

        public IhaleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _ihaleRepository = _unitOfWork.GetRepository<Ihale>();
            _mapper = mapper;
        }

        public async Task<List<IhaleDTO>> GetAllAsync()
        {
            var list = await _ihaleRepository.GetAll();
            return _mapper.Map<List<IhaleDTO>>(list.ToList());
        }

        public async Task<IhaleDTO> GetByIdAsync(int id)
        {
            var entity = await _ihaleRepository.GetById(id);
            return _mapper.Map<IhaleDTO>(entity);
        }
        public async Task<List<IhaleDTO>> GetAvailableIhalelerAsync(int eczaneId)
        {
            var entities = await _ihaleRepository.Search(x =>
                x.BaslangicTarihi <= DateTime.Now &&
                x.BitisTarihi >= DateTime.Now);
            return _mapper.Map<List<IhaleDTO>>(entities);
        }
        public async Task AddAsync(IhaleDTO dto)
        {
            var entity = _mapper.Map<Ihale>(dto);
            _ihaleRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IhaleDTO dto)
        {
            var entity = _mapper.Map<Ihale>(dto);

            if (entity == null)
                throw new Exception("Ürün bulunamadı");

            _ihaleRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(IhaleDTO dto)
        {
            var entity = _mapper.Map<Ihale>(dto);
            _ihaleRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

      
        public async Task<List<IhaleDTO>> GetSurucuyeAtanmisIhaleleriAsync(int surucuId)
        {
            // Doğrudan context kullanarak gerekli tüm navigation property'leri yükle
            var ihaleler = await _unitOfWork.Context.Set<Ihale>()
                .Where(x => x.Status != DataStatus.Deleted)
                .Include(i => i.Katilimlar)
                    .ThenInclude(k => k.Teslimatlar)
                .Include(i => i.Katilimlar)
                    .ThenInclude(k => k.Eczane)
                .Include(i => i.Tedarikci)
                .Include(i => i.Urun)
                .ToListAsync();

            var bekleyenIhaleler = ihaleler
                .Where(ihale =>
                    ihale.Katilimlar != null &&
                    ihale.Katilimlar.Any(k =>
                        k.Teslimatlar != null &&
                        k.Teslimatlar.Any(t => t.SurucuId == surucuId && t.Durum != TeslimatDurum.TeslimEdildi)
                    )
                )
                .ToList();
            return _mapper.Map<List<IhaleDTO>>(bekleyenIhaleler);
        }

        public async Task<List<IhaleDTO>> GetSurucununTumIhaleleriAsync(int surucuId)
        {
            // Sürücünün dahil olduğu tüm ihaleleri getir (bekleyen + tamamlanan)
            var ihaleler = await _unitOfWork.Context.Set<Ihale>()
                .Where(x => x.Status != DataStatus.Deleted)
                .Include(i => i.Katilimlar)
                    .ThenInclude(k => k.Teslimatlar)
                .Include(i => i.Katilimlar)
                    .ThenInclude(k => k.Eczane)
                .Include(i => i.Tedarikci)
                .Include(i => i.Urun)
                .ToListAsync();

            var surucuIhaleleri = ihaleler
                .Where(ihale =>
                    ihale.Katilimlar != null &&
                    ihale.Katilimlar.Any(k =>
                        k.Teslimatlar != null &&
                        k.Teslimatlar.Any(t => t.SurucuId == surucuId)
                    )
                )
                .ToList();
                
            return _mapper.Map<List<IhaleDTO>>(surucuIhaleleri);
        }

        public Task<List<IhaleDTO>> GetSurucununBekleyenIhaleleriAsync(int surucuId)
        {
            throw new NotImplementedException();
        }
    }
} 