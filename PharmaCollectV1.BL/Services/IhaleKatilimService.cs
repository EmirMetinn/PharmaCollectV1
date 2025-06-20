using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    public class IhaleKatilimService : IIhaleKatilimService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<IhaleKatilim> _ihaleKatilimRepository;

        public IhaleKatilimService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _ihaleKatilimRepository = _unitOfWork.GetRepository<IhaleKatilim>();
            _mapper = mapper;
        }

        public async Task<List<IhaleKatilimDTO>> GetAllAsync()
        {
            var entities = await _ihaleKatilimRepository.GetAll();
            return _mapper.Map<List<IhaleKatilimDTO>>(entities);
        }

        public async Task<IhaleKatilimDTO?> GetByIdAsync(int id)
        {
            var entity = await _ihaleKatilimRepository.GetById(id);
            return _mapper.Map<IhaleKatilimDTO>(entity);
        }

        public async Task<List<IhaleKatilimDTO>> GetByIhaleIdAsync(int ihaleId)
        {
            var query = await _ihaleKatilimRepository.GetAll();
            var filtered = query.Where(x => x.IhaleId == ihaleId).ToList();
            return _mapper.Map<List<IhaleKatilimDTO>>(filtered);
        }

        public async Task<List<IhaleKatilimDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var query = await _ihaleKatilimRepository.GetAll();
            var filtered = query.Where(x => x.EczaneId == eczaneId).ToList();
            return _mapper.Map<List<IhaleKatilimDTO>>(filtered);
        }

        public async Task AddAsync(IhaleKatilimDTO dto)
        {
            var entity = _mapper.Map<IhaleKatilim>(dto);
            _ihaleKatilimRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IhaleKatilimDTO dto)
        {
            var entity = _mapper.Map<IhaleKatilim>(dto);
            if (entity == null)
                throw new Exception("İhale Katılımı bulunamadı");

            _ihaleKatilimRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(IhaleKatilimDTO dto)
        {
            var entity = _mapper.Map<IhaleKatilim>(dto);
            _ihaleKatilimRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        // ✅ Yeni metod: Eczane ihaleye katılır
        public async Task IhaleyeKatilAsync(int eczaneId, int ihaleId, int talepMiktar)
        {
            var yeniKatilim = new IhaleKatilim
            {
                EczaneId = eczaneId,
                IhaleId = ihaleId,
                TalepMiktar = talepMiktar
            };

            _ihaleKatilimRepository.Add(yeniKatilim);
            await _unitOfWork.SaveAsync();
        }

        public async Task<bool> KatilAsync(int ihaleId, int eczaneId, decimal teklifFiyati)
        {
            try
            {
                var yeniKatilim = new IhaleKatilim
                {
                    EczaneId = eczaneId,
                    IhaleId = ihaleId,
                    TalepMiktar = (int)teklifFiyati // Simplified mapping
                };

                _ihaleKatilimRepository.Add(yeniKatilim);
                await _unitOfWork.SaveAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
