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
            try
            {
                // Manuel olarak ilişkili verileri içeren sorgu oluştur
                var query = await _ihaleRepository.GetAll();
                
                // İlişkili verileri yükle
                var ihaleler = query
                    .Include(i => i.Urun)
                    .Include(i => i.Tedarikci)
                    .Include(i => i.IhaleIlceler)
                        .ThenInclude(ii => ii.Ilce)
                    .Include(i => i.Katilimlar)
                        .ThenInclude(k => k.Eczane)
                    .Include(i => i.Katilimlar)
                        .ThenInclude(k => k.Teslimatlar)
                    .AsSplitQuery() // Performans için sorguyu böl
                    .ToList();
                
                // Sürücüye atanmış tüm ihaleleri filtrele (aktif ve tamamlanmış)
                var filtered = ihaleler.Where(ihale => 
                    ihale.Katilimlar != null && 
                    ihale.Katilimlar.Any(k => 
                        k.Teslimatlar != null && 
                        k.Teslimatlar.Any(t => 
                            t.SurucuId == surucuId
                        )
                    )
                ).ToList();
                
                // Hata ayıklama için log
                Console.WriteLine($"Bulunan ihale sayısı: {filtered.Count}");
                
                return _mapper.Map<List<IhaleDTO>>(filtered);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return new List<IhaleDTO>();
            }
        }
    }
} 