using AutoMapper;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;

namespace PharmaCollectV1.BL.Services
{
    internal class IhaleKatilimService : IIhaleKatilimService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public IhaleKatilimService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<IhaleKatilimDTO>> GetAllAsync()
        {
            var entities = await _unitOfWork.IhaleKatilimRepository.GetAllAsync();
            return _mapper.Map<List<IhaleKatilimDTO>>(entities);
        }

        public async Task<IhaleKatilimDTO?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.IhaleKatilimRepository.GetByIdAsync(id);
            return _mapper.Map<IhaleKatilimDTO>(entity);
        }

        public async Task<List<IhaleKatilimDTO>> GetByIhaleIdAsync(int ihaleId)
        {
            var entities = await _unitOfWork.IhaleKatilimRepository.GetByIhaleIdAsync(ihaleId);
            return _mapper.Map<List<IhaleKatilimDTO>>(entities);
        }

        public async Task<List<IhaleKatilimDTO>> GetByEczaneIdAsync(int eczaneId)
        {
            var entities = await _unitOfWork.IhaleKatilimRepository.GetByEczaneIdAsync(eczaneId);
            return _mapper.Map<List<IhaleKatilimDTO>>(entities);
        }

        public async Task<bool> HasParticipatedAsync(int ihaleId, int eczaneId)
        {
            return await _unitOfWork.IhaleKatilimRepository.HasParticipatedAsync(ihaleId, eczaneId);
        }

        public async Task<IhaleKatilimDTO> AddAsync(IhaleKatilimDTO dto)
        {
            var entity = _mapper.Map<IhaleKatilim>(dto);
            await _unitOfWork.IhaleKatilimRepository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<IhaleKatilimDTO>(entity);
        }

        public async Task UpdateAsync(int id, IhaleKatilimDTO dto)
        {
            var entity = await _unitOfWork.IhaleKatilimRepository.GetByIdAsync(id);
            if (entity == null)
                throw new Exception("İhale katılımı bulunamadı");

            _mapper.Map(dto, entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.IhaleKatilimRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> SubmitBidAsync(int ihaleId, int eczaneId, decimal teklifFiyati)
        {
            var ihale = await _unitOfWork.IhaleRepository.GetByIdAsync(ihaleId);
            if (ihale == null || !ihale.Aktif || ihale.BitisTarihi <= DateTime.Now)
                return false;

            var katilim = new IhaleKatilim
            {
                IhaleId = ihaleId,
                EczaneId = eczaneId,
                TeklifFiyati = teklifFiyati,
                TeklifTarihi = DateTime.Now
            };

            await _unitOfWork.IhaleKatilimRepository.AddAsync(katilim);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
} 