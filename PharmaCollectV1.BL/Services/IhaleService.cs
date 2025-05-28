using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    internal class IhaleService : IIhaleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public IhaleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<IhaleDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.Ihale.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<IhaleDTO>>(list);
        }

        public async Task<IhaleDTO> GetByIdAsync(int id)
        {
            var entity = _unitOfWork.Ihale.GetByIdwithIncludes(id);
            return _mapper.Map<IhaleDTO>(entity);
        }

        public async Task AddAsync(IhaleDTO dto)
        {
            var entity = _mapper.Map<Ihale>(dto);
            _unitOfWork.Ihale.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IhaleDTO dto)
        {
            var entity = _mapper.Map<Ihale>(dto);
            _unitOfWork.Ihale.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = _unitOfWork.Ihale.GetById(id);
            _unitOfWork.Ihale.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

  
    }
} 