using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    public class IlService : IIlService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<Il> _ilRepository;

        public IlService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _ilRepository = _unitOfWork.GetRepository<Il>();
            _mapper = mapper;
        }

        public async Task<List<IlDTO>> GetAllAsync()
        {
            var list = await _ilRepository.GetAll();
            return _mapper.Map<List<IlDTO>>(list);
        }

        public async Task<IlDTO> GetByIdAsync(int id)
        {
            var entity = await _ilRepository.GetById(id);
            return _mapper.Map<IlDTO>(entity);
        }

        public async Task AddAsync(IlDTO dto)
        {
            var entity = _mapper.Map<Il>(dto);
            _ilRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IlDTO dto)
        {
            var entity = _mapper.Map<Il>(dto);

            if (entity == null)
                throw new Exception("�l bulunamad�");

            _ilRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(IlDTO dto)
        {
            var entity = _mapper.Map<Il>(dto);
            _ilRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<IlDTO> GetByNameAsync(string ilAdi)
        {
            var entity = (await _ilRepository.GetAll()).FirstOrDefault(x => x.Ad == ilAdi);
            return _mapper.Map<IlDTO>(entity);
        }
    }
} 