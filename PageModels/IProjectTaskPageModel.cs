using CommunityToolkit.Mvvm.Input;
using lab3.Models;

namespace lab3.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}