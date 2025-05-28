using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    internal class IlService : IIlService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public IlService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<IlDTO>> GetAllAsync()
        {
            var list = await _unitOfWork.Il.GetAllWithIncludes().ToListAsync();
            return _mapper.Map<List<IlDTO>>(list);
        }

        public async Task<IlDTO> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Il.GetByIdWithIncludes(id);
            return _mapper.Map<IlDTO>(entity);
        }

        public async Task AddAsync(IlDTO dto)
        {
            var entity = _mapper.Map<Il>(dto);
            _unitOfWork.Il.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IlDTO dto)
        {
            var entity = _mapper.Map<Il>(dto);
            _unitOfWork.Il.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Il.GetByIdAsync(id);
            _unitOfWork.Il.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<IlDTO> GetByKodAsync(string kod)
        {
            var entity = await _unitOfWork.Il.GetByKodAsync(kod);
            return _mapper.Map<IlDTO>(entity);
        }

        public async Task<List<string>> GetIlcelerByIlIdAsync(int ilId)
        {
            var ilceler = await _unitOfWork.Il.GetIlcelerByIlIdAsync(ilId);
            return ilceler.Select(x => x.Ad).ToList();
        }
    }
} 