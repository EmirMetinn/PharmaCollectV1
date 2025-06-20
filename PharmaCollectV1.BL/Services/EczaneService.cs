using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.Core.Entities.Enums;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Identity;

namespace PharmaCollectV1.BL.Services
{
    public class EczaneService : IEczaneService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository <Eczane> _eczaneRepository;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<IdentityUser> _userManager;

        public EczaneService(IUnitOfWork unitOfWork, IMapper mapper, IEmailSender emailSender, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _eczaneRepository = _unitOfWork.GetRepository<Eczane>();
            _mapper = mapper;
            _emailSender = emailSender;
            _userManager = userManager;
        }

        public async Task<List<EczaneDTO>> GetAllAsync()
        {
            var list = await _eczaneRepository.GetAllWithIncludes();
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
        
        public async Task UpdateAsync(EczaneDTO dto)
        {
            var entity = _mapper.Map<Eczane>(dto);

            if (entity == null)
                throw new Exception("Eczane bulunamadı");

            _eczaneRepository.Update(entity);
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

        // Yeni eklenen methodlar
        public async Task AddAsync(EczaneDTO eczaneDto)
        {
            var entity = _mapper.Map<Eczane>(eczaneDto);
            entity.Status = DataStatus.Created;
            entity.OnaylandiMi = false; // Yeni eczane onay bekliyor
            
            _eczaneRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _eczaneRepository.GetById(id);
            if (entity == null)
                throw new Exception("Eczane bulunamadı");

            entity.Status = DataStatus.Deleted;
            _eczaneRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task<EczaneDTO> GetByKullaniciIdAsync(string kullaniciId)
        {
            var entity = await _eczaneRepository
                .GetQueryable()
                .Include(x => x.Ilce)
                .ThenInclude(i => i.Il)
                .FirstOrDefaultAsync(x => x.KullaniciId == kullaniciId && x.Status != DataStatus.Deleted);

            return _mapper.Map<EczaneDTO>(entity);
        }

        public async Task<List<EczaneDTO>> GetPendingBasvurularAsync()
        {
            var entities = await _eczaneRepository
                .GetAll();
                //.Include(x => x.Ilce)
                //.ThenInclude(i => i.Il)
                entities=entities.Where(x => x.OnaylandiMi == false && x.Status != DataStatus.Deleted)
                .ToList();
            return _mapper.Map<List<EczaneDTO>>(entities);
        }

        public async Task OnaylaAsync(int eczaneId)
        {
            var entity = await _eczaneRepository.GetById(eczaneId);
            if (entity == null)
                throw new Exception("Eczane bulunamadı");

            entity.OnaylandiMi = true;
            entity.UpdatedDate = DateTime.Now;
            
            _eczaneRepository.Update(entity);
            await _unitOfWork.SaveAsync();

            // Kullanıcıya e-posta gönder
            if (!string.IsNullOrEmpty(entity.KullaniciId))
            {
                var user = await _userManager.FindByIdAsync(entity.KullaniciId);
                if (user != null && !string.IsNullOrEmpty(user.Email))
                {
                    await _emailSender.SendEmailAsync(
                        user.Email,
                        "Eczane Başvurunuz Onaylandı",
                        $"Sayın {entity.SahipAdSoyad}, eczane başvurunuz onaylanmıştır. Sisteme giriş yapabilirsiniz."
                    );
                }
            }
        }

        public async Task ReddetAsync(int eczaneId)
        {
            var entity = await _eczaneRepository.GetById(eczaneId);
            if (entity == null)
                throw new Exception("Eczane bulunamadı");

            entity.Status = DataStatus.Deleted;
            entity.UpdatedDate = DateTime.Now;
            
            _eczaneRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }
    }
}
