using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Data;
using BTKAkademiAi.WebApi.Models;
using BTKAkademiAi.WebApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using BTKAkademiAi.WebApi.Dtos.RegisterDtos;
using BTKAkademiAi.WebApi.Dtos.TradingVideoDtos;
using Microsoft.AspNetCore.Identity;

namespace BTKAkademiAi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TradingVideoController : ControllerBase
    {
        private readonly BlogAiContext _context;
        private readonly IMapper _mapper;

        public TradingVideoController(BlogAiContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<TradingVideo>> GetTradingVideos()
        {
            var values = await _context.TradingVideos.Include(a => a.AppUser)
                .Include(a => a.Category)
                .ToListAsync();
            
            return Ok(_mapper.Map<List<ResultTradingVideoDto>>(values));
        }

        [HttpGet("GetTradingFeaturedVideo")]
        public async Task<ActionResult<TradingVideo>> GetTradingFeaturedVideo()
        {
            var featuredVideo = await _context.TradingVideos
            .Include(a => a.AppUser)
            .Include(a => a.Category)
            .OrderBy(x => Guid.NewGuid())
            .FirstOrDefaultAsync();

            if (featuredVideo == null)
            {
                return NotFound();
            }
            var result = _mapper.Map<ResultTradingVideoDto>(featuredVideo);
            return Ok(result);
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TradingVideo>> GetTradingVideo(int id)
        {
            var tradingVideo = await _context.TradingVideos.FindAsync(id);

            if (tradingVideo == null)
            {
                return NotFound();
            }

            return tradingVideo;
        }

        [HttpPost]
        public async Task<ActionResult<TradingVideo>> CreateTradingVideo(TradingVideo tradingVideo)
        {
            _context.TradingVideos.Add(tradingVideo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTradingVideo), new { id = tradingVideo.TradingVideoId }, tradingVideo);
        }

        [HttpPut]
        public async Task <ActionResult<TradingVideo>> UpdateTradingVideo(int id, TradingVideo tradingVideo)
        {
            var value = await _context.TradingVideos.FindAsync(id);
            if (value == null)
            {
                return NotFound();
            }
            tradingVideo.TradingVideoId = id;
            _context.Entry(value).CurrentValues.SetValues(tradingVideo);
            await _context.SaveChangesAsync();
            return value;

        }

        [HttpDelete]
        public async Task<ActionResult<TradingVideo>> DeleteTradingVideo(int id){
            var value= await _context.TradingVideos.FindAsync(id);
            if(value==null){
                return NotFound();
            }
            _context.TradingVideos.Remove(value);
            await _context.SaveChangesAsync();
            return Ok("Trading video deleted successfully");
        }
    }
}