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
    public class OdemeGecmisiService : IOdemeGecmisiService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<OdemeGecmisi> _odemeGecmisiRepository;

        public OdemeGecmisiService(IOdemeGecmisiRepository odemeGecmisiRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _odemeGecmisiRepository = _unitOfWork.GetRepository<OdemeGecmisi>();
            _mapper = mapper;
        }

        public async Task<List<OdemeGecmisiDTO>> GetAllAsync()
        {
            var query = await _odemeGecmisiRepository.GetAll();
            //var list = await query.ToListAsync();
            return _mapper.Map<List<OdemeGecmisiDTO>>(query);
        }

        public async Task<OdemeGecmisiDTO> GetByIdAsync(int id)
        {
            var entity = await _odemeGecmisiRepository.GetById(id);
            return _mapper.Map<OdemeGecmisiDTO>(entity);
        }

        public async Task<List<OdemeGecmisiDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var entities = await _odemeGecmisiRepository.Search(x => x.EczaneId == eczaneId);
            return _mapper.Map<List<OdemeGecmisiDTO>>(entities);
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
                throw new Exception("�deme ge�mi�i bulunamad�");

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
