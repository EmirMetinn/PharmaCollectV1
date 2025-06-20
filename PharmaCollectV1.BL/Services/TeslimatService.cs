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
using PharmaCollectV1.DAL.Context;

namespace PharmaCollectV1.BL.Services
{
    public class TeslimatService : ITeslimatService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<Teslimat> _teslimatRepository;
        private readonly PharmaCollectDbContext _context;

        public TeslimatService(IUnitOfWork unitOfWork, IMapper mapper, PharmaCollectDbContext context)
        {
            _unitOfWork = unitOfWork;
            _teslimatRepository = _unitOfWork.GetRepository<Teslimat>();
            _mapper = mapper;
            _context = context;
        }

        public async Task<List<TeslimatDTO>> GetAllAsync()
        {
            var teslimatlar = await _context.Teslimat
                .Include(t => t.IhaleKatilim)
                    .ThenInclude(k => k.Eczane)
                .Include(t => t.Surucu)
                .Where(t => t.Status != DataStatus.Deleted)
                .ToListAsync();

            return _mapper.Map<List<TeslimatDTO>>(teslimatlar);
        }

        public async Task<TeslimatDTO> GetByIdAsync(int id)
        {
            var teslimat = await _context.Teslimat
                .Include(t => t.IhaleKatilim)
                    .ThenInclude(k => k.Eczane)
                .Include(t => t.Surucu)
                .FirstOrDefaultAsync(t => t.Id == id && t.Status != DataStatus.Deleted);

            return _mapper.Map<TeslimatDTO>(teslimat);
        }

        public async Task AddAsync(TeslimatDTO dto)
        {
            var entity = _mapper.Map<Teslimat>(dto);
            _teslimatRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(TeslimatDTO dto)
        {
            var entity = _mapper.Map<Teslimat>(dto);

            if (entity == null)
                throw new Exception("Teslimat bulunamadı");

            _teslimatRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(TeslimatDTO dto)
        {
            var entity = _mapper.Map<Teslimat>(dto);
            _teslimatRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<TeslimatDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var list = await _context.Teslimat
                .Include(t => t.IhaleKatilim)
                    .ThenInclude(k => k.Ihale)
                .Include(t => t.IhaleKatilim)
                    .ThenInclude(k => k.Eczane)
                .Include(t => t.Surucu)
                .Where(t => t.Status != DataStatus.Deleted && t.IhaleKatilim.EczaneId == eczaneId)
                .ToListAsync();
            return _mapper.Map<List<TeslimatDTO>>(list);
        }

        public async Task<List<TeslimatDTO>> GetBySurucuIdAsync(int surucuId)
        {
            var list = await _context.Teslimat
                .Include(t => t.IhaleKatilim)
                    .ThenInclude(k => k.Ihale)
                .Include(t => t.IhaleKatilim)
                    .ThenInclude(k => k.Eczane)
                .Include(t => t.Surucu)
                .Where(t => t.Status != DataStatus.Deleted && t.SurucuId == surucuId)
                .ToListAsync();
            return _mapper.Map<List<TeslimatDTO>>(list);
        }

        public async Task<List<TeslimatDTO>> GetIhaleTeslimatlarAsync(int ihaleId, int surucuId)
        {
            var teslimatlar = await _context.Teslimat
                .Include(t => t.IhaleKatilim)
                    .ThenInclude(k => k.Ihale)
                .Include(t => t.IhaleKatilim)
                    .ThenInclude(k => k.Eczane)
                .Include(t => t.Surucu)
                .Where(t => t.Status != DataStatus.Deleted && t.IhaleKatilim.IhaleId == ihaleId && t.SurucuId == surucuId)
                .ToListAsync();
            return _mapper.Map<List<TeslimatDTO>>(teslimatlar);
        }

        public async Task TeslimatDurumunuGuncelle(int teslimatId, string yeniDurum)
        {
            var teslimat = await _teslimatRepository.GetById(teslimatId);
            if (teslimat == null) throw new Exception("Teslimat bulunamadı");
            teslimat.Durum = Enum.Parse<TeslimatDurum>(yeniDurum.Replace(" ", ""));
            _teslimatRepository.Update(teslimat);
            await _unitOfWork.SaveAsync();
        }

        public async Task TopluTeslimatDurumunuGuncelle(int ihaleId, int surucuId, string yeniDurum)
        {
            var teslimatlar = await _context.Teslimat
                .Include(t => t.IhaleKatilim)
                .Where(t => t.Status != DataStatus.Deleted && t.IhaleKatilim.IhaleId == ihaleId && t.SurucuId == surucuId)
                .ToListAsync();
            foreach (var teslimat in teslimatlar)
            {
                teslimat.Durum = Enum.Parse<TeslimatDurum>(yeniDurum.Replace(" ", ""));
                _teslimatRepository.Update(teslimat);
            }
            await _unitOfWork.SaveAsync();
        }

        public async Task IhaleTeslimatlariniBitir(int ihaleId, int surucuId)
        {
            var teslimatlar = await _context.Teslimat
                .Include(t => t.IhaleKatilim)
                .Where(t => t.Status != DataStatus.Deleted && t.IhaleKatilim.IhaleId == ihaleId && t.SurucuId == surucuId)
                .ToListAsync();
            foreach (var teslimat in teslimatlar)
            {
                teslimat.Durum = TeslimatDurum.TeslimEdildi;
                _teslimatRepository.Update(teslimat);
            }
            await _unitOfWork.SaveAsync();
        }
    }
} 