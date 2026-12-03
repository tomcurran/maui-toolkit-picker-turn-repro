namespace PickerTurnRepro;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		// A NavigationPage whose page hides the navigation bar (see MainPage.xaml).
		return new Window(new NavigationPage(new MainPage()));
	}
}
