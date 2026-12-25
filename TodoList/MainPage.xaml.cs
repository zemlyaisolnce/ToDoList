using TodoList_Core;

namespace TodoList;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _vm;

    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Load();
    }

    private void CheckBox_Changed(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox cb && cb.BindingContext is TodoTask task)
            _vm.Toggle(task, e.Value);
    }

    private void Delete_Clicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is TodoTask task)
            _vm.Delete(task);
    }

    private async void Subtask_Clicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is TodoTask task)
        {
            string title = await DisplayPromptAsync("Подзадача", "Введите название:");
            if (!string.IsNullOrWhiteSpace(title))
                _vm.AddSubtask(task, title);
        }
    }
}