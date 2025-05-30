using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.Core.Entities.Concrete;

namespace PharmaCollectV1.BL.Interfaces
{
    internal interface IOdemeGecmisiService
    {
        Task<List<OdemeGecmisiDTO>> GetAllAsync();
        Task<OdemeGecmisiDTO> GetByIdAsync(int id);
        Task AddAsync(OdemeGecmisiDTO dto);
        Task UpdateAsync(OdemeGecmisiDTO dto);
        Task DeleteAsync(OdemeGecmisiDTO dto);
        
    }
} 