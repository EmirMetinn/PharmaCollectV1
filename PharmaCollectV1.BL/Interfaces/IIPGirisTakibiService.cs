using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IIPGirisTakibiService
    {
        Task<List<IPGirisTakibiDTO>> GetAllAsync();
        Task<IPGirisTakibiDTO> GetByIdAsync(int id);
        Task AddAsync(IPGirisTakibiDTO dto);
        Task UpdateAsync(IPGirisTakibiDTO dto);
        Task DeleteAsync(IPGirisTakibiDTO dto);
    }
} 