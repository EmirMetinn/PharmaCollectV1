using AutoMapper;
using Microsoft.EntityFrameworkCore;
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
    public class PremiumUyelikService : IPremiumUyelikService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<PremiumUyelik> _premiumUyelikRepository;

        public PremiumUyelikService(IPremiumUyelikRepository premiumUyelikRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _premiumUyelikRepository = _unitOfWork.GetRepository<PremiumUyelik>();
            _mapper = mapper;
        }

        public async Task<List<PremiumUyelikDTO>> GetAllAsync()
        {
            var query = await _premiumUyelikRepository.GetAll();
            //var list = await query.ToListAsync();
            return _mapper.Map<List<PremiumUyelikDTO>>(query);
        }

        public async Task<PremiumUyelikDTO> GetByIdAsync(int id)
        {
            var entity = await _premiumUyelikRepository.GetByIdWithIncludes(id);
            return _mapper.Map<PremiumUyelikDTO>(entity);
        }

        public async Task<PremiumUyelikDTO?> GetByEczaneIdAsync(int eczaneId)
        {
            var entities = await _premiumUyelikRepository.Search(x => x.EczaneId == eczaneId);
            var entity = entities.FirstOrDefault();
            return entity != null ? _mapper.Map<PremiumUyelikDTO>(entity) : null;
        }

        public async Task<bool> SatinAlAsync(int eczaneId, string paketTuru)
        {
            try
            {
                var yeniUyelik = new PremiumUyelik
                {
                    EczaneId = eczaneId,
                    BaslangicTarihi = DateTime.Now,
                    BitisTarihi = paketTuru switch
                    {
                        "Aylık" => DateTime.Now.AddMonths(1),
                        "3 Aylık" => DateTime.Now.AddMonths(3),
                        "6 Aylık" => DateTime.Now.AddMonths(6),
                        "Yıllık" => DateTime.Now.AddYears(1),
                        _ => DateTime.Now.AddMonths(1)
                    }
                };

                _premiumUyelikRepository.Add(yeniUyelik);
                await _unitOfWork.SaveAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task AddAsync(PremiumUyelikDTO dto)
        {
            var entity = _mapper.Map<PremiumUyelik>(dto);
            _premiumUyelikRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(PremiumUyelikDTO dto)
        {
            var entity = _mapper.Map<PremiumUyelik>(dto);

            if (entity == null)
                throw new Exception("Premiun �yelik bulunamad�");

            _premiumUyelikRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(PremiumUyelikDTO dto)
        {
            var entity = _mapper.Map<PremiumUyelik>(dto);
            _premiumUyelikRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        
    }
} 