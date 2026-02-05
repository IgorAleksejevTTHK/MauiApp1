namespace MauiApp1;

public partial class StartPage : ContentPage
{
	VerticalStackLayout vst;
	ScrollView sv;
	public List<ContentPage> Lehed = new List<ContentPage>() { new TextPage(), new FigurePage() };
    public List<string> LehedNimed = new List<string>() { "tekst","joonis"};
    public StartPage()
	{
		Title = "avaleht";
		vst = new VerticalStackLayout { Padding = 20, Spacing = 15 };
		for (int i=0; i < Lehed.Count; i++)
		{
			Button nupp = new Button
			{
				Text = LehedNimed[i],
				FontSize = 32,
				FontFamily = "LievidenceAgain",
                BackgroundColor = Colors.White,
				TextColor = Colors.White,
				CornerRadius = 10,
				HeightRequest = 50,
				ZIndex = i
			};
			vst.Add(nupp);
			nupp.Clicked += (sender, e) =>
			{
				var valik = Lehed[nupp.ZIndex];
				Navigation.PushAsync(valik);
			};
		}
		sv = new ScrollView { Content = vst };
		Content = sv;
	}
}