using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PharmaCollectV1.BL.DTOs;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.Core.Entities.Concrete;
using PharmaCollectV1.DAL.Interfaces;
using PharmaCollectV1.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmaCollectV1.BL.Services
{
    internal class SistemLogService : ISistemLogService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ISistemLogRepository _sistemLogRepository;

        public SistemLogService(ISistemLogRepository sistemLogRepository,IUnitOfWork unitOfWork, IMapper mapper)
        {
            _sistemLogRepository = (ISistemLogRepository)unitOfWork.GetRepository<SistemLog>();
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
    }
} 