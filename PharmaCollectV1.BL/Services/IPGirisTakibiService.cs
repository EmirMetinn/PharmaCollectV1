using Microsoft.EntityFrameworkCore;
using AutoMapper;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;

namespace PharmaCollectV1.BL.Services
{
    internal class IPGirisTakibiService : IIPGirisTakibiService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private const int MaxGirisDenemesi = 5;
        private const int GirisDenemesiSuresiDakika = 15;
        private readonly IIPGirisTakibiRepository _ipGirisTakibiRepository;


        public IPGirisTakibiService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _ipGirisTakibiRepository= (IIPGirisTakibiRepository)unitOfWork.GetRepository<IPGirisTakibi>();
            _mapper = mapper;
        }

        public async Task<List<IPGirisTakibiDTO>> GetAllAsync()
        {
            var entities = await _ipGirisTakibiRepository.GetAll();
            return _mapper.Map<List<IPGirisTakibiDTO>>(entities);
        }

        public async Task<IPGirisTakibiDTO?> GetByIdAsync(int id)
        {
            var entity = await _ipGirisTakibiRepository.GetById(id);
            return _mapper.Map<IPGirisTakibiDTO>(entity);
        }

        public async Task AddAsync(IPGirisTakibiDTO dto)
        {
            var entity = _mapper.Map<IPGirisTakibi>(dto);
            _ipGirisTakibiRepository.Add(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(IPGirisTakibiDTO dto)
        {
            var entity = _mapper.Map<IPGirisTakibi>(dto);

            _ipGirisTakibiRepository.Update(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(IPGirisTakibiDTO dto)
        {
            var entity = _mapper.Map<IPGirisTakibi>(dto);
            _ipGirisTakibiRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
        }
    }
} 