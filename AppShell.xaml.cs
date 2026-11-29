using PeachWallet.View;
using UraniumUI.Icons.FontAwesome;

namespace PeachWallet
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("configuracoes",typeof(ConfigsPage));
            Navigated += OnShellNavigated;

        }
        private void OnShellNavigated(object sender, ShellNavigatedEventArgs e)
        {
            bool isNotesPage = CurrentPage is ListNotesPage;

            ActionToolbarItem.IconImageSource = new FontImageSource
            {
                FontFamily = "FASolid",
                Glyph = isNotesPage
                    ? Solid.ArrowRotateLeft
                    : Solid.Gear,
                Color = Colors.White,
                Size = 22
            };
        }

        private async void OnActionClicked(object sender, EventArgs e)
        {
            if (CurrentPage is ListNotesPage notesPage)
            {
                await notesPage!.OnSyncNotesClicked();
                return;
            }

            await GoToAsync("configuracoes");
        }
    }
}
