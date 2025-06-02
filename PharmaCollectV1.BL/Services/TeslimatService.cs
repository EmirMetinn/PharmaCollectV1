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
    internal class TeslimatService : ITeslimatService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITeslimatRepository _teslimatRepository;

        public TeslimatService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _teslimatRepository = (ITeslimatRepository)unitOfWork.GetRepository<Teslimat>();
        }

        public async Task<List<TeslimatDTO>> GetAllAsync()
        {
            var list = await _teslimatRepository.GetAll();
            return _mapper.Map<List<TeslimatDTO>>(list);
        }

        public async Task<TeslimatDTO> GetByIdAsync(int id)
        {
            var entity = await _teslimatRepository.GetById(id);
            return _mapper.Map<TeslimatDTO>(entity);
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
            var list = await _teslimatRepository.GetById(eczaneId);
            return _mapper.Map<List<TeslimatDTO>>(list);
        }

        public async Task<List<TeslimatDTO>> GetBySurucuIdAsync(int surucuId)
        {
            var list = await _teslimatRepository.GetById(surucuId);
            return _mapper.Map<List<TeslimatDTO>>(list);
        }

        public async Task<List<TeslimatDTO>> GetByDurumAsync(TeslimatDurum durum)
        {
            var list = await _teslimatRepository.GetBy(durum);
            return _mapper.Map<List<TeslimatDTO>>(list);
        }

        public async Task<List<TeslimatDTO>> GetIhaleTeslimatlarAsync(int ihaleId, int surucuId)
        {
            var teslimatlar = await _teslimatRepository.GetAll();
            var filtered = teslimatlar.Where(t => t.IhaleKatilim.IhaleId == ihaleId && t.SurucuId == surucuId).ToList();
            return _mapper.Map<List<TeslimatDTO>>(filtered);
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
            var teslimatlar = await _teslimatRepository.GetAll();
            var filtered = teslimatlar.Where(t => t.IhaleKatilim.IhaleId == ihaleId && t.SurucuId == surucuId).ToList();
            foreach (var teslimat in filtered)
            {
                teslimat.Durum = Enum.Parse<TeslimatDurum>(yeniDurum.Replace(" ", ""));
                _teslimatRepository.Update(teslimat);
            }
            await _unitOfWork.SaveAsync();
        }

        public async Task IhaleTeslimatlariniBitir(int ihaleId, int surucuId)
        {
            var teslimatlar = await _teslimatRepository.GetAll();
            var filtered = teslimatlar.Where(t => t.IhaleKatilim.IhaleId == ihaleId && t.SurucuId == surucuId).ToList();
            foreach (var teslimat in filtered)
            {
                teslimat.Durum = TeslimatDurum.TeslimEdildi;
                _teslimatRepository.Update(teslimat);
            }
            await _unitOfWork.SaveAsync();
        }
    }
} 