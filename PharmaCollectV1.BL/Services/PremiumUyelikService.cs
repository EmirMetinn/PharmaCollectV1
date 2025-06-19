using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System;
using System.Collections.Generic;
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
            var entity = await _premiumUyelikRepository.GetById(id);
            return _mapper.Map<PremiumUyelikDTO>(entity);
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
                throw new Exception("Premiun üyelik bulunamadý");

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