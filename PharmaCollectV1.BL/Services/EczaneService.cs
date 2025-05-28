using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    internal class EczaneService : IEczaneService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EczaneService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<EczaneDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.Eczane.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<EczaneDTO>>(list);
        }

        public async Task<EczaneDTO> GetByIdAsync(int id)
        {
            var entity = _unitOfWork.Eczane.GetByIdwithIncludes(id);
            return _mapper.Map<EczaneDTO>(entity);
        }

        public async Task AddAsync(EczaneDTO dto)
        {
            var entity = _mapper.Map<Eczane>(dto);
            _unitOfWork.Eczane.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(EczaneDTO dto)
        {
            var entity = _mapper.Map<Eczane>(dto);
            _unitOfWork.Eczane.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = _unitOfWork.Eczane.GetById(id);
            _unitOfWork.Eczane.Delete(entity); // Soft delete
            await _unitOfWork.SaveAsync();
            
        }
    }
}
