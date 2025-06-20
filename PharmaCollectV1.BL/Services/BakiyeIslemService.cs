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
    public class BakiyeIslemService : IBakiyeIslemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<BakiyeIslem> _bakiyeIslemRepository;

        public BakiyeIslemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _bakiyeIslemRepository = _unitOfWork.GetRepository<BakiyeIslem>();
            _mapper = mapper;
        }

        public async Task<List<BakiyeIslemDTO>> GetAllAsync()
        {
            var list = await _bakiyeIslemRepository.GetAllWithIncludes();
            return _mapper.Map<List<BakiyeIslemDTO>>(list);
        }

        public async Task<BakiyeIslemDTO> GetByIdAsync(int id)
        {
            var entity = await _bakiyeIslemRepository.GetByIdWithIncludes(id);
            return _mapper.Map<BakiyeIslemDTO>(entity);
        }

        public async Task<List<BakiyeIslemDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var entities = await _bakiyeIslemRepository.Search(x => x.EczaneId == eczaneId);
            return _mapper.Map<List<BakiyeIslemDTO>>(entities);
        }

        public async Task AddAsync(BakiyeIslemDTO dto)
        {
            var entity = _mapper.Map<BakiyeIslem>(dto);
            _bakiyeIslemRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(BakiyeIslemDTO dto)
        {
            var entity = _mapper.Map<BakiyeIslem>(dto);

            if (entity == null)
                throw new Exception("Bakiye bulunamad?");

            _bakiyeIslemRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(BakiyeIslemDTO dto)
        {
            var entity = _mapper.Map<BakiyeIslem>(dto);
            _bakiyeIslemRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

       
    }
} 