using System.Windows.Controls;
using System.Windows.Input;
using StatsManager.ViewModels;

namespace StatsManager.Views;

public partial class StatsListView : UserControl
{
    public StatsListView()
    {
        InitializeComponent();
    }

    private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && DataContext is StatsListViewModel vm)
        {
            SearchTextBox.Clear();
            vm.ClearFilterCommand.Execute();
        }
    }
}
