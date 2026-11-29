using PeachWallet.View;

namespace PeachWallet
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("configuracoes",typeof(ConfigsPage));
        }
        private async void OnSettingsClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("configuracoes");
        }
    }
}
