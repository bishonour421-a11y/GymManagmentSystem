
using AutoMapper;
using GymManagmentSystem.BLL.Services.Trainers.ViewModels;
using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.BLL.Profiles;

public class TrainerProfile : Profile
{
    public TrainerProfile()
    {
        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(dest => dest.Specialty, opt => opt.MapFrom(src => src.Specialty.ToString()));

        CreateMap<CreateTrainerViewModel, Trainer>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(scr => new Address()
            {
                BuildingNumber = scr.BuildingNumber,
                City = scr.City,
                Street = scr.Street,
            }));

        CreateMap<Trainer, TrainerDetailesViewModel>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
            .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Specialty.ToString()));

        CreateMap<Trainer, TrainerUpdateViewModel>()
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

        CreateMap<TrainerUpdateViewModel, Trainer>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(scr => new Address()
            {
                BuildingNumber = scr.BuildingNumber,
                City = scr.City,
                Street = scr.Street,
            }));
    }
}
