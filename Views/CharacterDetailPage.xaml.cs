using CharacterWiki.Models;
using CharacterWiki.ViewModels;

namespace CharacterWiki.Views;

public partial class CharacterDetailPage : ContentPage
{
    private readonly CharacterDetailViewModel _viewModel;

    public CharacterDetailPage(CharacterDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }

    private void OnRelatedCharacterTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border && border.BindingContext is RelationDisplayItem item)
        {
            if (BindingContext is CharacterDetailViewModel vm)
            {
                vm.CharacterId = item.RelatedCharacter.Id.ToString();
            }
        }
    }
}