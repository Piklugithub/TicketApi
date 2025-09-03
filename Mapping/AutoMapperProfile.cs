using AutoMapper;
using TicketApi.Entities;
using TicketApi.Models;

namespace TicketApi.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.ProfilePictureBase64,
                           opt => opt.MapFrom(src => src.ProfilePicture != null ? Convert.ToBase64String(src.ProfilePicture) : null));

            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) // Will handle hashing manually
                .ForMember(dest => dest.ProfilePicture, opt => opt.Ignore()); // Handle file upload manually

            CreateMap<Ticket, TicketDto>()
                .ForMember(dest => dest.CreatedByName,
                    opt => opt.MapFrom(src => src.CreatedByUser != null ? src.CreatedByUser.FullName : null))
                .ForMember(dest => dest.AssignedToName,
                    opt => opt.MapFrom(src => src.AssignedMember != null ? src.AssignedMember.MemberName : null))
                .ForMember(dest => dest.GroupName,
                    opt => opt.MapFrom(src => src.TicketGroup != null ? src.TicketGroup.GroupName : null));

            CreateMap<TicketCreateDto, Ticket>();
            CreateMap<TicketUpdateDto, Ticket>();

            // CreateMap<TicketComment, CommentDto>()
            //.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null))
            //.ForMember(dest => dest.ProfilePictureBase64, opt => opt.MapFrom(src => src.User != null && src.User.ProfilePicture != null
            //    ? Convert.ToBase64String(src.User.ProfilePicture)
            //    : null))
            //.ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachments));

            // CreateMap<CommentAttachment, CommentAttachmentDto>();
            CreateMap<TicketComment, CommentDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null))
            .ForMember(dest => dest.ProfilePictureBase64, opt => opt.MapFrom(src => src.User != null && src.User.ProfilePicture != null
                ? Convert.ToBase64String(src.User.ProfilePicture)
                : null))
            .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachments));

            CreateMap<CommentAttachment, CommentAttachmentDto>();
        }

    }
}
