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
            var list = await _eczaneRepository.GetAll();
            return _mapper.Map<List<EczaneDTO>>(list);
        }

        public async Task<EczaneDTO> GetByIdAsync(int id)
        {
            var entity = await _eczaneRepository
                .GetQueryable()
                .Include(x => x.Ilce)
                .ThenInclude(i => i.Il)
                .FirstOrDefaultAsync(x => x.Id == id);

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
        public async Task<int> GetAktifIhaleSayisiAsync(int eczaneId)
        {
            var repo = _unitOfWork.GetRepository<IhaleKatilim>();
            var query = await repo.GetAll(); // IQueryable<IhaleKatilim>

            return query
                .Where(x => x.EczaneId == eczaneId && x.Ihale.BitisTarihi > DateTime.Now)
                .Count();
        }


        public async Task<int> GetBekleyenKatilimSayisiAsync(int eczaneId)
        {
            var repo = _unitOfWork.GetRepository<IhaleKatilim>();
            var query = await repo.GetAll();

            return query
                .Where(x => x.EczaneId == eczaneId && x.Ihale.BitisTarihi > DateTime.Now && !x.Teslimatlar.Any())
                .Count();
        }


        public async Task<int> GetTicketSayisiAsync(int eczaneId)
        {
            var eczane = await _eczaneRepository.GetById(eczaneId);
            return eczane?.TicketAdet ?? 0;
        }

        public async Task<decimal> GetToplamKazancAsync(int eczaneId)
        {
            var bakiyeRepo = _unitOfWork.GetRepository<BakiyeIslem>();
            var liste = await bakiyeRepo.GetAll();
            var filtered = liste.Where(x => x.EczaneId == eczaneId).ToList();
            return filtered.Sum(x => x.Tutar);
        }

    }
}
