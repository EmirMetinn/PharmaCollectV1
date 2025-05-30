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
    internal class OdemeGecmisiService : IOdemeGecmisiService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IOdemeGecmisiRepository _odemeGecmisiRepository;

        public OdemeGecmisiService(IOdemeGecmisiRepository odemeGecmisiRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _odemeGecmisiRepository = (IOdemeGecmisiRepository)unitOfWork.GetRepository<OdemeGecmisi>();
            _unitOfWork = unitOfWork ;
            _mapper = mapper;
        }

        public async Task<List<OdemeGecmisiDTO>> GetAllAsync()
        {
            var query = await _odemeGecmisiRepository.GetAll();
            var list = await query.ToListAsync();
            return _mapper.Map<List<OdemeGecmisiDTO>>(list);
        }

        public async Task<OdemeGecmisiDTO> GetByIdAsync(int id)
        {
            var entity = await _odemeGecmisiRepository.GetById(id);
            return _mapper.Map<OdemeGecmisiDTO>(entity);
        }

        public async Task AddAsync(OdemeGecmisiDTO dto)
        {
            var entity = _mapper.Map<OdemeGecmisi>(dto);
            _odemeGecmisiRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(OdemeGecmisiDTO dto)
        {
            var entity = _mapper.Map<OdemeGecmisi>(dto);

            if (entity == null)
                throw new Exception("Ödeme geçmiþi bulunamadý");

            _odemeGecmisiRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(OdemeGecmisiDTO dto)
        {
            var entity = _mapper.Map<OdemeGecmisi>(dto);
            _odemeGecmisiRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

       
      

    }
}
