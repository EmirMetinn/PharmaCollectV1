using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Abstract;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    public class EczaneTalepService : IEczaneTalepService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<EczaneTalep> _eczaneTalepRepository;


        public EczaneTalepService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _eczaneTalepRepository = _unitOfWork.GetRepository<EczaneTalep>();
            _mapper = mapper;
        }

        public async Task<List<EczaneTalepDTO>> GetAllAsync()
        {
            var list = await _eczaneTalepRepository.GetAll();
            return _mapper.Map<List<EczaneTalepDTO>>(list);

        }

        public async Task<EczaneTalepDTO> GetByIdAsync(int id)
        {
            var entity = await _eczaneTalepRepository.GetById(id);
            return _mapper.Map<EczaneTalepDTO>(entity);
        }

        public async Task AddAsync(EczaneTalepDTO dto)
        {
            var entity = _mapper.Map<EczaneTalep>(dto);
            _eczaneTalepRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(EczaneTalepDTO dto)
        {
            var entity = _mapper.Map<EczaneTalep>(dto);

            if (entity == null)
                throw new Exception("Eczane Talep bulunamadı");

            _eczaneTalepRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(EczaneTalepDTO dto)
        {
            var entity = _mapper.Map<EczaneTalep>(dto);
           _eczaneTalepRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<EczaneTalepDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var talepler = await _eczaneTalepRepository.Search(x=>x.EczaneId==eczaneId);
            return _mapper.Map<List<EczaneTalepDTO>>(talepler);
        }
    }
} 