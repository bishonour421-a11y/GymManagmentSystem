using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Trainers.ViewModels;
using Microsoft.AspNetCore.Http;

namespace GymManagmentSystem.BLL.Services.Trainers.Interfaces;

public interface ITrainerService
{
    Task<Result<IEnumerable<TrainerViewModel>>> GetTrainersAsync();
    Task<Result> CreateTrainerAsync(CreateTrainerViewModel model);
    Task<Result<TrainerDetailesViewModel?>> GetTrainerAsync(int? id);
    Task<Result<TrainerUpdateViewModel?>> GetTrainerToUpdateAsync(int? id);
    Task<Result> UpdateTrainerAsync(TrainerUpdateViewModel model);
    Task<Result> DeleteTrainerAsync(int? id);
}
