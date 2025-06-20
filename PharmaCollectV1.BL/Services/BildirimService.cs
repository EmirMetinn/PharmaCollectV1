using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    public class BildirimService : IBildirimService
    {
        private readonly IRepository<Bildirim> _bildirimRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BildirimService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _bildirimRepo = _unitOfWork.GetRepository<Bildirim>();
            _mapper = mapper;
        }

        public async Task<List<BildirimDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var all = await _bildirimRepo.GetAll();
            var list = all
                .Where(x => x.EczaneId == eczaneId)
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return _mapper.Map<List<BildirimDTO>>(list);
        }

        public async Task AddAsync(BildirimDTO dto)
        {
            var entity = _mapper.Map<Bildirim>(dto);
            _bildirimRepo.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task OkunduYapAsync(int bildirimId)
        {
            var entity = await _bildirimRepo.GetById(bildirimId);
            if (entity != null)
            {
                entity.OkunduMu = true;
                _bildirimRepo.Update(entity);
                await _unitOfWork.SaveAsync();
            }
        }
    }
}
