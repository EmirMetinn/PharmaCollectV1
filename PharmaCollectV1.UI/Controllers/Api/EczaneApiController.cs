using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.BL.Interfaces;
using PharmaCollectV1.BL.DTOs;
using System.ComponentModel.DataAnnotations;

namespace PharmaCollectV1.UI.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EczaneApiController : ControllerBase
    {
        private readonly IEczaneService _eczaneService;
        private readonly ILogger<EczaneApiController> _logger;

        public EczaneApiController(IEczaneService eczaneService, ILogger<EczaneApiController> logger)
        {
            _eczaneService = eczaneService;
            _logger = logger;
        }

        /// <summary>
        /// Tüm eczaneleri getirir
        /// </summary>
        /// <returns>Eczane listesi</returns>
        /// <response code="200">Başarılı</response>
        /// <response code="500">Sunucu hatası</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<EczaneDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<EczaneDTO>>> GetAll()
        {
            try
            {
                _logger.LogInformation("Tüm eczaneler getiriliyor");
                var eczaneler = await _eczaneService.GetAllAsync();
                return Ok(eczaneler);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eczaneler getirilirken hata oluştu");
                return StatusCode(500, "Eczaneler getirilemedi");
            }
        }

        /// <summary>
        /// ID'ye göre eczane getirir
        /// </summary>
        /// <param name="id">Eczane ID</param>
        /// <returns>Eczane bilgisi</returns>
        /// <response code="200">Başarılı</response>
        /// <response code="404">Eczane bulunamadı</response>
        /// <response code="500">Sunucu hatası</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(EczaneDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<EczaneDTO>> GetById([Required] int id)
        {
            try
            {
                _logger.LogInformation("Eczane getiriliyor: {EczaneId}", id);
                var eczane = await _eczaneService.GetByIdAsync(id);
                
                if (eczane == null)
                {
                    _logger.LogWarning("Eczane bulunamadı: {EczaneId}", id);
                    return NotFound($"ID: {id} olan eczane bulunamadı");
                }

                return Ok(eczane);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eczane getirilirken hata oluştu: {EczaneId}", id);
                return StatusCode(500, "Eczane getirilemedi");
            }
        }
        /// <summary>
        /// Eczane bilgilerini günceller
        /// </summary>
        /// <param name="id">Eczane ID</param>
        /// <param name="eczaneDto">Güncellenmiş eczane bilgileri</param>
        /// <returns>Güncelleme sonucu</returns>
        /// <response code="204">Başarıyla güncellendi</response>
        /// <response code="400">Geçersiz veri</response>
        /// <response code="404">Eczane bulunamadı</response>
        /// <response code="500">Sunucu hatası</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([Required] int id, [FromBody] EczaneDTO eczaneDto)
        {
            try
            {
                if (id != eczaneDto.Id)
                {
                    return BadRequest("ID uyuşmazlığı");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var mevcutEczane = await _eczaneService.GetByIdAsync(id);
                if (mevcutEczane == null)
                {
                    return NotFound($"ID: {id} olan eczane bulunamadı");
                }

                _logger.LogInformation("Eczane güncelleniyor: {EczaneId}", id);
                await _eczaneService.UpdateAsync(eczaneDto);
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eczane güncellenirken hata oluştu: {EczaneId}", id);
                return StatusCode(500, "Eczane güncellenemedi");
            }
        }

        /// <summary>
        /// Eczane bakiyesini günceller
        /// </summary>
        /// <param name="id">Eczane ID</param>
        /// <param name="miktar">Eklenecek/çıkarılacak miktar</param>
        /// <returns>Güncellenmiş bakiye</returns>
        /// <response code="200">Başarılı</response>
        /// <response code="400">Geçersiz miktar</response>
        /// <response code="404">Eczane bulunamadı</response>
        /// <response code="500">Sunucu hatası</response>
        [HttpPatch("{id:int}/bakiye")]
        [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<decimal>> UpdateBakiye([Required] int id, [FromBody] [Required] decimal miktar)
        {
            try
            {
                var eczane = await _eczaneService.GetByIdAsync(id);
                if (eczane == null)
                {
                    return NotFound($"ID: {id} olan eczane bulunamadı");
                }

                var yeniBakiye = eczane.Bakiye + miktar;
                if (yeniBakiye < 0)
                {
                    return BadRequest("Bakiye negatif olamaz");
                }

                eczane.Bakiye = yeniBakiye;
                await _eczaneService.UpdateAsync(eczane);

                _logger.LogInformation("Eczane bakiyesi güncellendi: {EczaneId}, Yeni Bakiye: {YeniBakiye}", id, yeniBakiye);
                
                return Ok(yeniBakiye);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eczane bakiyesi güncellenirken hata oluştu: {EczaneId}", id);
                return StatusCode(500, "Bakiye güncellenemedi");
            }
        }
    }
} 