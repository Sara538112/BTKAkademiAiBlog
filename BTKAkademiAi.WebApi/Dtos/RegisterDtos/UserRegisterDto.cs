namespace BTKAkademiAi.WebApi.Dtos.RegisterDtos
{
    public class UserRegisterDto 
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; }
        public string Surname { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

    }
}