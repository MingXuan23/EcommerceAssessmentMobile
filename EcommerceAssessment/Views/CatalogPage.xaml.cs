using EcommerceAssessment.Dto;
using EcommerceAssessment.ViewModels;

namespace EcommerceAssessment.Views;

public partial class CatalogPage : ContentPage
{
    private readonly CatalogViewModel _viewModel;
    public CatalogPage(CatalogViewModel viewModel)
    {
        InitializeComponent();

        // 1. Set the BindingContext
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (Shell.Current as AppShell)?.UpdateTitle();
        // 2. Execute the LoadData function when the page appears
        if (_viewModel.LoadDataCommand.CanExecute(null))
        {
            _viewModel.LoadDataCommand.Execute(null);
        }
    }

    private void IncreaseButtonClicked(object sender, EventArgs e)
    {
        var product = (sender as Button).BindingContext as ProductDto;
        _viewModel.IncreaseCommand.Execute(product?.Id);
    }
    private void DecreaseButtonClicked(object sender, EventArgs e)
    {
        var product = (sender as Button).BindingContext as ProductDto;
        _viewModel.DecreaseCommand.Execute(product?.Id);
    }

    private void AddtoCartButton_Clicked(object sender, EventArgs e)
    {
        var product = (sender as Button).BindingContext as ProductDto;
        _viewModel.AddtoCartCommand.Execute(product?.Id);
    }
}