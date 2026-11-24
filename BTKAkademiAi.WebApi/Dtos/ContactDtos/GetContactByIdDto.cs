namespace BTKAkademiAi.WebApi.Dtos.ContactDtos{
    public class GetContactByIdDto{
        public int ContactId {get; set;}
        public string PhoneNumber1 {get; set;} = string.Empty;
        public string PhoneNumber2 {get; set;} = string.Empty;
        public string Email1 {get; set;} = string.Empty;
        public string Email2 {get; set;} = string.Empty;
        public string Address {get; set;} = string.Empty;
        public string MapLocation {get; set;} = string.Empty;
    }
}
