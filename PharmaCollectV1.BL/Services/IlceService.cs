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
    internal class IlceService : IIlceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IIlceRepository _ilceRepository;

        public IlceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _ilceRepository=(IIlceRepository)_unitOfWork.GetRepository<Ilce>();
            _mapper = mapper;
        }
        public async Task<List<IlceDTO>> GetAllAsync()
        {
            var list = await _ilceRepository.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<IlceDTO>>(list);
        }

        public async Task<IlceDTO> GetByIdAsync(int id)
        {
            var entity = await _ilceRepository.GetById(id);
            return _mapper.Map<IlceDTO>(entity);
        }

        public async Task AddAsync(IlceDTO dto)
        {
            var entity = _mapper.Map<Ilce>(dto);
            _unitOfWork.Ilce.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IlceDTO dto)
        {
            var entity = _mapper.Map<Ilce>(dto);
            _unitOfWork.Ilce.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Ilce.GetByIdAsync(id);
            _unitOfWork.Ilce.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<IlceDTO>> GetByIlIdAsync(int ilId)
        {
            var list = await _unitOfWork.Ilce.GetByIlIdAsync(ilId);
            return _mapper.Map<List<IlceDTO>>(list);
        }

        public async Task<IlceDTO> GetByIlKodAndIlceKodAsync(string ilKod, string ilceKod)
        {
            var entity = await _unitOfWork.Ilce.GetByIlKodAndIlceKodAsync(ilKod, ilceKod);
            return _mapper.Map<IlceDTO>(entity);
        }
    }
} 