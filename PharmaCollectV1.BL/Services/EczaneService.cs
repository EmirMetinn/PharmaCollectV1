using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    internal class EczaneService : IEczaneService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IEczaneRepository _eczaneRepository;

        public EczaneService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _eczaneRepository =(IEczaneRepository)unitOfWork.GetRepository<Eczane>();
            _mapper = mapper;
        }

        public async Task<List<EczaneDTO>> GetAllAsync()
        {
            var list = await _eczaneRepository.GetAll();
            return _mapper.Map<List<EczaneDTO>>(list);
        }

        public async Task<EczaneDTO> GetByIdAsync(int id)
        {
            var entity = _eczaneRepository.GetById(id);
            return _mapper.Map<EczaneDTO>(entity);
        }

        public async Task AddAsync(EczaneDTO dto)
        {
            var entity = _mapper.Map<Eczane>(dto);
            _eczaneRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(EczaneDTO dto)
        {
            var entity = _mapper.Map<Eczane>(dto);

            if (entity == null)
                throw new Exception("Eczane bulunamadı");

            _eczaneRepository.Update(entity);
            await _unitOfWork.SaveAsync(); ;
        }

        public async Task DeleteAsync(EczaneDTO dto)
        {
            var entity = _mapper.Map<Eczane>(dto);
            _eczaneRepository.Delete(entity);
            await _unitOfWork.SaveAsync();

        }
    }
}
