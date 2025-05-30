using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    internal class SatisIlanService : ISatisIlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ISatisIlanRepository _satisIlanRepository;

        public SatisIlanService(ISatisIlanRepository satisIlanRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _satisIlanRepository = (ISatisIlanRepository)unitOfWork.GetRepository<SatisIlan>();
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SatisIlanDTO>> GetAllAsync()
        {
            var query = await _satisIlanRepository.GetAll();
            var list = await query.ToListAsync();
            return _mapper.Map<List<SatisIlanDTO>>(list);
        }

        public async Task<SatisIlanDTO> GetByIdAsync(int id)
        {
            var entity = await _satisIlanRepository.GetById(id);
            return _mapper.Map<SatisIlanDTO>(entity);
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
                throw new Exception("Satýþ ilaný bulunamadý");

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