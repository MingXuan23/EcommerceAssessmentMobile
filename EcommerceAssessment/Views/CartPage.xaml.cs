using EcommerceAssessment.Dto;
using EcommerceAssessment.ViewModels;

namespace EcommerceAssessment.Views;

public partial class CartPage : ContentPage
{
    private readonly CartViewModel _viewModel;
    public CartPage(CartViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;

        (Shell.Current as AppShell)?.UpdateTitle(title: "Cart");
    }


    private void SwipeView_SwipeEnded(object sender, SwipeEndedEventArgs e)
    {
        var cart = (sender as SwipeView)?.BindingContext as CartItemDto;
        if (cart == null) return;

        _viewModel.RemoveCartCommand.Execute(cart?.SkuByUOM);
    }
}