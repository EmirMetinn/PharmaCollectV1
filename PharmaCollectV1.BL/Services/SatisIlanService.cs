using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace PharmaCollectV1.BL.Services
{
    public class SatisIlanService : ISatisIlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<SatisIlan> _satisIlanRepository;

        public SatisIlanService(ISatisIlanRepository satisIlanRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _satisIlanRepository = _unitOfWork.GetRepository<SatisIlan>();
            _mapper = mapper;
        }

        public async Task<List<SatisIlanDTO>> GetAllAsync()
        {
            var query = await _satisIlanRepository.GetAll();
            //var list = await query.ToListAsync();
            return _mapper.Map<List<SatisIlanDTO>>(query);
        }

        public async Task<SatisIlanDTO> GetByIdAsync(int id)
        {
            var entity = await _satisIlanRepository.GetById(id);
            return _mapper.Map<SatisIlanDTO>(entity);
        }

        public async Task<List<SatisIlanDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var entities = await _satisIlanRepository.GetAll();
            var filteredEntities = entities.Where(x => x.EczaneId == eczaneId).ToList();
            return _mapper.Map<List<SatisIlanDTO>>(filteredEntities);
        }

        public async Task AddAsync(SatisIlanDTO dto)
        {
            var entity = _mapper.Map<SatisIlan>(dto);
            _satisIlanRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(SatisIlanDTO dto)
        {
            var entity = _mapper.Map<SatisIlan>(dto);

            if (entity == null)
                throw new Exception("Satış ilanı bulunamadı");

            _satisIlanRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(SatisIlanDTO dto)
        {
            var entity = _mapper.Map<SatisIlan>(dto);
            _satisIlanRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

       
    }
} 