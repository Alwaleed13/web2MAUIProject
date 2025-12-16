using web2MAUIProject.ViewModels;

namespace web2MAUIProject.Views;

public partial class CataloguePage : ContentPage
{
    public CataloguePage()
    {
        InitializeComponent();
        BindingContext = new CatalogueViewModel();
    }
}