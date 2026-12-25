
using AutoMapper;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;
using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.BLL.Profiles;

public class SessionProfile : Profile
{
    public SessionProfile()
    {
        CreateMap<Session, SessionViewModel>()
            .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName));

        CreateMap<CreateSessionViewModel, Session>();

        CreateMap<Trainer, TrainerSelectedViewModel>();

        CreateMap<Category, CategorySelectedViewModel>();

        CreateMap<Session, SessionDetailsViewModel>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
            .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name));

        CreateMap<Session, SessionUpdateViewModel>().ReverseMap();
    }
}
