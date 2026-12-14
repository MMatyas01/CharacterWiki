using CharacterWiki.ViewModels;

namespace CharacterWiki.Views;

public partial class RelationEditPage : ContentPage
{
    private readonly RelationEditViewModel _viewModel;

    public RelationEditPage(RelationEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}