using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Data;
using BTKAkademiAi.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebApi.Dtos.SliderCarouselDtos;
using AutoMapper;

namespace BTKAkademiAi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SliderCarouselController : ControllerBase
    {
        private readonly BlogAiContext _context;
        private readonly IMapper _mapper;

        public SliderCarouselController(BlogAiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> SliderCarouselList()
        {
            var values = await _context.SlidersCarousel.ToListAsync();
            var dto = _mapper.Map<List<ResultSliderCarouselDto>>(values);
            return Ok(dto);
        }

        [HttpPost]
        public IActionResult CreateSliderCarousel(CreateSliderCarouselDto sliderCarouselDto)
        {
            var sliderCarousel = _mapper.Map<SliderCarousel>(sliderCarouselDto);
            _context.SlidersCarousel.Add(sliderCarousel);
            _context.SaveChanges();
            return Ok(sliderCarousel);
        }

        [HttpDelete]
        public IActionResult DeleteSliderCarousel(int id)
        {
            var sliderCarousel = _context.SlidersCarousel.Find(id);
            if (sliderCarousel == null)
            {
                return NotFound();
            }
            _context.SlidersCarousel.Remove(sliderCarousel);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpGet("{id}")]
        public IActionResult GetSliderCarouselById(int id)
        {
            var sliderCarousel = _context.SlidersCarousel.Find(id);
            if (sliderCarousel == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<GetSliderCarouselDto>(sliderCarousel));
        }

        [HttpPut]
        public IActionResult UpdateSliderCarousel(UpdateSliderCarouselDto sliderCarouselDto)
        {
            var sliderCarousel = _mapper.Map<SliderCarousel>(sliderCarouselDto);
            _context.SlidersCarousel.Update(sliderCarousel);
            _context.SaveChanges();
            return Ok(sliderCarousel);
        }
    }
}