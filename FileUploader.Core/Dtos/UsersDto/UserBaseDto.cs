namespace FileUploader.Core.Dtos.UsersDto
{
    public class UserBaseDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UpdateUserDto : UserBaseDto
    {

    }
}
