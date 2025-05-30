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
    internal class IhaleService : IIhaleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IIhaleRepository _ihaleRepository; 

        public IhaleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _ihaleRepository = (IIhaleRepository)unitOfWork.GetRepository<Ihale>();
        }

        public async Task<List<IhaleDTO>> GetAllAsync()
        {
            var list = await _ihaleRepository.GetAll();
            return _mapper.Map<List<IhaleDTO>>(list);
        }

        public async Task<IhaleDTO> GetByIdAsync(int id)
        {
            var entity = _ihaleRepository.GetById(id);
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
                throw new Exception("Ürün bulunamadý");

            _ihaleRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(IhaleDTO dto)
        {
            var entity = _mapper.Map<Ihale>(dto);
            _ihaleRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

  
    }
} 