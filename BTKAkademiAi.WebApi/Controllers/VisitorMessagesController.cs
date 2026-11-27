using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebApi.Data;
using BTKAkademiAi.WebApi.Models;
using BTKAkademiAi.WebApi.Dtos.MessageDtos;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace BTKAkademiAi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VisitorMessagesController : ControllerBase
    {
        private readonly BlogAiContext _context;
        private readonly IMapper _mapper;

        public VisitorMessagesController(BlogAiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> VisitorMessageList()
        {
            var values = await _context.VisitorMessages.ToListAsync();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateVisitorMessage(CreateMessageDto visitorMessageDto)
        {
            var visitorMessage = _mapper.Map<VisitorMessage>(visitorMessageDto);

            _context.VisitorMessages.Add(visitorMessage);
            _context.SaveChanges();

            return Ok(visitorMessage);
        }

        [HttpPut("{id}/ReadStatus")]
        public async Task<IActionResult> UpdateReadStatus(int id, [FromBody] bool isRead)
        {
            var message = await _context.VisitorMessages.FindAsync(id);

            if (message == null)
                return NotFound();

            message.IsRead = isRead;

            await _context.SaveChangesAsync();

            return Ok();
        }
    }

}