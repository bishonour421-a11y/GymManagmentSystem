
using AutoMapper;
using GymManagmentSystem.BLL.Services.Plans.ViewModels;
using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.BLL.Profiles;

internal class PlanProfile : Profile
{
    public PlanProfile()
    {
        CreateMap<Plan, PlanViewModel>();

        CreateMap<Plan, PlanDetailsViewModel>();

        CreateMap<Plan, PlanUpdateViewModel>();

        CreateMap<PlanUpdateViewModel, Plan>()
            .ForMember(dest => dest.IsActive, opt => opt.Ignore());


    }
}
