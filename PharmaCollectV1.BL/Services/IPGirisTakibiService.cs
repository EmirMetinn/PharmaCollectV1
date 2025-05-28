using Microsoft.EntityFrameworkCore;
using AutoMapper;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class IPGirisTakibiService : IIPGirisTakibiService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private const int MaxGirisDenemesi = 5;
        private const int GirisDenemesiSuresiDakika = 15;

        public IPGirisTakibiService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<IPGirisTakibiDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.Repository<IPGirisTakibi>().GetAllAsync();
            return _mapper.Map<List<IPGirisTakibiDTO>>(entities);
        }

        public async Task<IPGirisTakibiDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Repository<IPGirisTakibi>().GetByIdAsync(id);
            return _mapper.Map<IPGirisTakibiDTO>(entity);
        }

        public async Task<List<IPGirisTakibiDTO>> GetByKullaniciIdAsync(int kullaniciId)
        {
            var entities = await _unitOfWork.Repository<IPGirisTakibi>()
                .GetQueryable()
                .Where(ip => ip.KullaniciId == kullaniciId)
                .OrderByDescending(ip => ip.GirisTarihi)
                .ToListAsync();
            return _mapper.Map<List<IPGirisTakibiDTO>>(entities);
        }

        public async Task<List<IPGirisTakibiDTO>> GetByIpAdresAsync(string ipAdres)
        {
            var entities = await _unitOfWork.Repository<IPGirisTakibi>()
                .GetQueryable()
                .Where(ip => ip.IpAdres == ipAdres)
                .OrderByDescending(ip => ip.GirisTarihi)
                .ToListAsync();
            return _mapper.Map<List<IPGirisTakibiDTO>>(entities);
        }

        public async Task<List<IPGirisTakibiDTO>> GetByTarihAralikAsync(DateTime baslangic, DateTime bitis)
        {
            var entities = await _unitOfWork.Repository<IPGirisTakibi>()
                .GetQueryable()
                .Where(ip => ip.GirisTarihi >= baslangic && ip.GirisTarihi <= bitis)
                .OrderByDescending(ip => ip.GirisTarihi)
                .ToListAsync();
            return _mapper.Map<List<IPGirisTakibiDTO>>(entities);
        }

        public async Task GirisKaydiEkleAsync(string ipAdres, int? kullaniciId = null, string? tarayiciBilgisi = null)
        {
            var girisKaydi = new IPGirisTakibi
            {
                IpAdres = ipAdres,
                KullaniciId = kullaniciId,
                TarayiciBilgisi = tarayiciBilgisi,
                GirisTarihi = DateTime.Now,
                BasariliGiris = true
            };

            await _unitOfWork.Repository<IPGirisTakibi>().AddAsync(girisKaydi);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> IpAdresKontrolAsync(string ipAdres)
        {
            var kontrolSuresi = DateTime.Now.AddMinutes(-GirisDenemesiSuresiDakika);
            
            var basarisizDenemeSayisi = await _unitOfWork.Repository<IPGirisTakibi>()
                .GetQueryable()
                .Where(ip => ip.IpAdres == ipAdres && 
                            ip.GirisTarihi >= kontrolSuresi && 
                            !ip.BasariliGiris)
                .CountAsync();

            return basarisizDenemeSayisi < MaxGirisDenemesi;
        }
    }
} 