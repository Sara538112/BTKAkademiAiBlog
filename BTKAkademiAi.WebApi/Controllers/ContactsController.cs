using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Data;
using BTKAkademiAi.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebApi.Dtos.ContactDtos;
using AutoMapper;

namespace BTKAkademiAi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly BlogAiContext _context;
        private readonly IMapper _mapper;

        public ContactsController(BlogAiContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> ContactList()
        {
            var values = await _context.Contacts.ToListAsync();
            var dto = _mapper.Map<List<ResultContactDto>>(values);
            return Ok(dto);
        }

        [HttpPost]
        public IActionResult CreateContact(CreateContactDto contactDto)
        {
            var contact = _mapper.Map<Contact>(contactDto);
            _context.Contacts.Add(contact);
            _context.SaveChanges();
            return Ok(contact);
        }

        [HttpDelete]
        public IActionResult DeleteContact(int id)
        {
            var contact = _context.Contacts.Find(id);
            if (contact == null)
            {
                return NotFound();
            }
            _context.Contacts.Remove(contact);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpGet("{id}")]
        public IActionResult GetContactById(int id)
        {
            var contact = _context.Contacts.Find(id);
            if (contact == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<GetContactByIdDto>(contact));
        }

        [HttpPut]
        public IActionResult UpdateContact(UpdateContactDto contactDto)
        {
            var contact = _mapper.Map<Contact>(contactDto);
            _context.Contacts.Update(contact);
            _context.SaveChanges();
            return Ok(contact);
        }

        [HttpGet("GetLastContact")]
        public async Task<IActionResult> GetLastContact()
        {
            var contact = await _context.Contacts.OrderByDescending(x => x.ContactId).FirstOrDefaultAsync();
            if(contact == null) return NotFound();

            return Ok(_mapper.Map<ResultContactDto>(contact));
            
        }
    }
}