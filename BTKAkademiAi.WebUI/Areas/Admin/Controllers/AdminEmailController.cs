using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Areas.Admin.Models;
using BTKAkademiAi.WebUI.Services;

namespace BTKAkademiAi.WebUI.Areas.Admin.Controllers{
   
   [Area("Admin")]
    public class AdminEmailController : Controller
    {
        private readonly IAiEmailReplyService _aiReplyService;
        private readonly IMailSender _mailSender;

        public AdminEmailController(IAiEmailReplyService aiReplyService, IMailSender mailSender)
        {
            _aiReplyService = aiReplyService;
            _mailSender = mailSender;
        }

        [HttpGet]
        public IActionResult SendMessage(){
            return View(new EmailReplyViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> GenerateReply(EmailReplyViewModel model){
            if(string.IsNullOrWhiteSpace(model.MessageDetail)){
                model.Error = "Lütfen yanıtlanacak mail içeriğini yazın.";
                return View("SendMessage", model);
            }

            try{
                model.GeneratedReply = await _aiReplyService.GenerateReplyAsync(
                model.SenderFullName??"", model.MessageSubject ??"",
                model.MessageDetail , model.Tone ?? "Profesyonel"
                );
            }
            catch(Exception ex){
                model.Error = ex.Message;
            }

            return View("SendMessage" , model);
        }

        [HttpPost]
        public async Task<IActionResult> Send(EmailReplyViewModel model){
            if (string.IsNullOrWhiteSpace(model.SenderEmail) || string.IsNullOrWhiteSpace(model.GeneratedReply))
            {
                model.Error = "Alıcı e-posta ve yanıt metni boş olamaz.";
                return View("SendMessage", model);
            }

            try{
                var subject = "Re: "+ (model.MessageSubject ??"");
                await _mailSender.SendAsync(model.SenderFullName ??"" , model.SenderEmail, subject, model.GeneratedReply);
                model.Success = "Mail başarıyla gönderildi. ";
            }
            catch(Exception ex){
                model.Error = "Mail gönderilemedi: " + ex.Message;
            }

            return View("SendMessage" , model);
        }
    }

}