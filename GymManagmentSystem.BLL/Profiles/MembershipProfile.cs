using AutoMapper;
using GymManagmentSystem.BLL.Services.MemberShips.ViewModels;
using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.BLL.Profiles;

public class MembershipProfile : Profile
{
    public MembershipProfile()
    {
        CreateMap<CreateMembershipViewModel, MemberShip>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.StartDate ?? DateTime.Now));

        CreateMap<MemberShip, MembershipForMemberViewModel>()
            .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.CreatedAt));

        CreateMap<MemberShip, MembershipViewModel>()
            .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.CreatedAt));

        CreateMap<Member, MemberSelectedViewModel>();
        CreateMap<Plan, PlanSelectedViewModel>();
    }
}
