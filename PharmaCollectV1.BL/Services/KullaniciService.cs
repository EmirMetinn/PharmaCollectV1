using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace PharmaCollectV1.BL.Services
{
    internal class KullaniciService : IKullaniciService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public KullaniciService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<KullaniciDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.KullaniciRepository.GetAllAsync();
            return _mapper.Map<List<KullaniciDTO>>(entities);
        }

        public async Task<KullaniciDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.KullaniciRepository.GetByIdAsync(id);
            return _mapper.Map<KullaniciDTO>(entity);
        }

        public async Task<KullaniciDTO?> GetByEmailAsync(string email)
        {
            var entity = await _unitOfWork.KullaniciRepository.GetByEmailAsync(email);
            return _mapper.Map<KullaniciDTO>(entity);
        }

        public async Task<bool> IsEmailExistsAsync(string email)
        {
            return await _unitOfWork.KullaniciRepository.IsEmailExistsAsync(email);
        }

        public async Task<List<KullaniciDTO>> GetByRolIdAsync(int rolId)
        {
            var entities = await _unitOfWork.KullaniciRepository.GetByRolIdAsync(rolId);
            return _mapper.Map<List<KullaniciDTO>>(entities);
        }

        public async Task<KullaniciDTO> AddAsync(KullaniciCreateDTO dto)
        {
            var entity = _mapper.Map<Kullanici>(dto);
            entity.Sifre = HashPassword(dto.Sifre);
            
            await _unitOfWork.KullaniciRepository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            
            return _mapper.Map<KullaniciDTO>(entity);
        }

        public async Task UpdateAsync(int id, KullaniciUpdateDTO dto)
        {
            var entity = await _unitOfWork.KullaniciRepository.GetByIdAsync(id);
            if (entity == null)
                throw new Exception("Kullanıcı bulunamadı");

            _mapper.Map(dto, entity);
            if (!string.IsNullOrEmpty(dto.Sifre))
                entity.Sifre = HashPassword(dto.Sifre);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.KullaniciRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> ValidateCredentialsAsync(string email, string password)
        {
            var user = await _unitOfWork.KullaniciRepository.GetByEmailAsync(email);
            if (user == null)
                return false;

            var hashedPassword = HashPassword(password);
            return user.Sifre == hashedPassword;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
} 