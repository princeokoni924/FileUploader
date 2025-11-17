using AutoMapper;
using FileUploader.Core.Dtos.SingleFile;
using FileUploader.Core.Dtos.UsersDto;
using FileUploader.Core.Entities;

namespace FileUploader.Core.App_Start
{
    public class Automaper:Profile
    {
        public Automaper()
        {
            CreateMap<UploadFileDto, FileModelResult>();
            CreateMap<UserCreateDto, Users>();
            //.ForMember(x=>x.FileUrl, opt=>opt.Ignore());

            //CreateMap<FileModelResult, GetFileDto>()
            //    .ForMember(des => des.FileUrl, mappToSrc => mappToSrc.MapFrom(src => src.FileUrl));

        }
    }
}
