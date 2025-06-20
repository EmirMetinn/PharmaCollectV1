using AutoMapper;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using Microsoft.AspNetCore.Identity;

namespace PharmaCollectV1.BL.Services
{
    public class SurucuService : ISurucuService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<Surucu>  _surucuRepository;
        private readonly UserManager<IdentityUser> _userManager;

        public SurucuService(IUnitOfWork unitOfWork, IMapper mapper, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _surucuRepository = _unitOfWork.GetRepository<Surucu>();
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<List<SurucuDTO>> GetAllAsync()
        {
            var entities = await _surucuRepository.GetAll();
            var dtos = _mapper.Map<List<SurucuDTO>>(entities);
            foreach (var dto in dtos)
            {
                if (!string.IsNullOrEmpty(dto.KullaniciId))
                {
                    var user = await _userManager.FindByIdAsync(dto.KullaniciId);
                    dto.EPosta = user?.Email;
                }
            }
            return dtos;
        }

        public async Task<SurucuDTO?> GetByIdAsync(int id)
        {
            var entity = await _surucuRepository.GetById(id);
            var dto = _mapper.Map<SurucuDTO>(entity);
            
            // Identity'den e-posta bilgisini çek
            if (dto != null && !string.IsNullOrEmpty(dto.KullaniciId))
            {
                var user = await _userManager.FindByIdAsync(dto.KullaniciId);
                if (user != null)
                {
                    dto.EPosta = user.Email;
                }
            }
            
            return dto;
        }


        public async Task AddAsync(SurucuDTO dto)
        {
            var entity = _mapper.Map<Surucu>(dto);
            _surucuRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(SurucuDTO dto)
        {
            var entity = _mapper.Map<Surucu>(dto);

            if (entity == null)
                throw new Exception("Sürücü bulunamadı");

            _surucuRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _surucuRepository.GetById(id);
            if (entity == null) throw new System.Exception("Sürücü bulunamadı");
            _surucuRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }

      
        
    }
} 