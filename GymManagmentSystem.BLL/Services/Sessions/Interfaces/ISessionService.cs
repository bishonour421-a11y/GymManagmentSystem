
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;

namespace GymManagmentSystem.BLL.Services.Sessions.Interfaces;

public interface ISessionService
{
    Task<Result<IEnumerable<SessionViewModel>?>> GetAllSessionsAsync();
    Task<Result> CreateSessionAsync(CreateSessionViewModel model);
    Task<Result<IEnumerable<TrainerSelectedViewModel>>> GetTrainersForDropDownAsync();
    Task<Result<IEnumerable<CategorySelectedViewModel>>> GetCategoriesForDropDownAsync();
    Task<Result<SessionDetailsViewModel?>> GetSessionAsync(int? id);
    Task<Result<SessionUpdateViewModel?>> GetSessionToUpdateAsync(int? id);
    Task<Result> UpdateSessionAsync(int id, SessionUpdateViewModel model);
    Task<Result> DeleteSessionAsync(int? id);
}
