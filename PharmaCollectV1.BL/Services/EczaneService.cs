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
using System.Linq;

namespace PharmaCollectV1.BL.Services
{
    public class EczaneService : IEczaneService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository <Eczane> _eczaneRepository;

        public EczaneService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _eczaneRepository = _unitOfWork.GetRepository<Eczane>();
            _mapper = mapper;
        }

        public async Task<List<EczaneDTO>> GetAllAsync()
        {
            var list = await _eczaneRepository.GetAllWithIncludes();
            return _mapper.Map<List<EczaneDTO>>(list);
        }

        public async Task<EczaneDTO> GetByIdAsync(int id)
        {
            var list = await _eczaneRepository.GetAllWithIncludes();
            var entity = list.FirstOrDefault(x => x.Id == id);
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

        public async Task<EczaneDTO> GetByKullaniciIdAsync(string kullaniciId)
        {
            var entity = (await _eczaneRepository.GetAllWithIncludes()).FirstOrDefault(x => x.KullaniciId == kullaniciId);
            if (entity == null)
                return null;
            return _mapper.Map<EczaneDTO>(entity);
        }

        public async Task<List<EczaneDTO>> GetPendingBasvurularAsync()
        {
            var list = await _eczaneRepository.GetAllWithIncludes();
            var pending = list.Where(e => !e.OnaylandiMi).ToList();
            return _mapper.Map<List<EczaneDTO>>(pending);
        }

        public async Task OnaylaAsync(int id)
        {
            var list = await _eczaneRepository.GetAllWithIncludes();
            var entity = list.FirstOrDefault(x => x.Id == id);
            if (entity == null) throw new System.Exception("Eczane bulunamadı");
            entity.OnaylandiMi = true;
            _eczaneRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task ReddetAsync(int id)
        {
            var list = await _eczaneRepository.GetAllWithIncludes();
            var entity = list.FirstOrDefault(x => x.Id == id);
            if (entity == null) throw new System.Exception("Eczane bulunamadı");
            _eczaneRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }
    }
}
