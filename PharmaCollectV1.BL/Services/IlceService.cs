using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace PharmaCollectV1.BL.Services
{
    public class IlceService : IIlceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<Ilce> _ilceRepository;

        public IlceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _ilceRepository= _unitOfWork.GetRepository<Ilce>();
            _mapper = mapper;
        }
        public async Task<List<IlceDTO>> GetAllAsync()
        {
            var list = await _ilceRepository.GetAll();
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
            _ilceRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IlceDTO dto)
        {
            var entity = _mapper.Map<Ilce>(dto);

            if (entity == null)
                throw new Exception("�l�e bulunamad�");

            _ilceRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(IlceDTO dto)
        {
            var entity = _mapper.Map<Ilce>(dto);
            _ilceRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<IlceDTO>> GetByIlIdAsync(int ilId)
        {
            var list = await _ilceRepository.GetById(ilId);
            return _mapper.Map<List<IlceDTO>>(list);
        }

        public async Task<IlceDTO> GetByNameAndIlIdAsync(string ilceAdi, int ilId)
        {
            var entity = (await _ilceRepository.GetAll())
                .FirstOrDefault(x => x.Ad.ToLower().Trim() == ilceAdi.ToLower().Trim() && x.IlId == ilId);
            return _mapper.Map<IlceDTO>(entity);
        }
    }
} 