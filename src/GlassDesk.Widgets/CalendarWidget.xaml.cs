using Microsoft.UI.Xaml.Controls;

namespace GlassDesk.Widgets;

public sealed partial class CalendarWidget : UserControl
{
    public CalendarWidget()
    {
        InitializeComponent();
        Loaded += (_, _) => Update();
    }

    private void Update()
    {
        var now = DateTime.Now;
        MonthText.Text = now.ToString("MMMM yyyy");
        DayText.Text = now.Day.ToString();
        WeekdayText.Text = now.ToString("dddd");
    }
}
