namespace PickerTurnRepro;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		Column.ItemsSource = Enumerable.Range(0, 60).Select(minute => $"{minute} minutes").ToList();
		Column.SelectedIndex = 30;

		// Shows the picker's width next to the width of its wheel (the content of the picker's internal ScrollView).
		Dispatcher.StartTimer(TimeSpan.FromMilliseconds(500), () =>
		{
			var wheel = FindScrollView(Picker)?.Content;
			Readout.Text = $"Picker width: {Picker.Width:0} pt\nWheel width: {wheel?.Width:0} pt";
			return true;
		});
	}

	static ScrollView? FindScrollView(IVisualTreeElement element)
	{
		foreach (var child in element.GetVisualChildren())
		{
			if (child is ScrollView scrollView)
			{
				return scrollView;
			}

			if (FindScrollView(child) is { } found)
			{
				return found;
			}
		}

		return null;
	}
}
