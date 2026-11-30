using PeachWallet.View;
using UraniumUI.Icons.FontAwesome;

namespace PeachWallet
{
    public partial class AppShell : Shell
    {
        public List<Page> lstPagesConfig = [];
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("configuracoes",typeof(ConfigsPage));
            Routing.RegisterRoute(nameof(NoteEditorPage), typeof(NoteEditorPage)
);
            Navigated += OnShellNavigated;

        }
        private void OnShellNavigated(object sender, ShellNavigatedEventArgs e)
        {

            if(CurrentPage is ListNotesPage)
            {
                ActionToolbarItem.IconImageSource = new FontImageSource
                {
                    FontFamily = "FASolid",
                    Glyph = Solid.ArrowRotateLeft,
                    Color = Colors.White,
                    Size = 22
                };
            }
            else
            {
                ActionToolbarItem.IconImageSource = new FontImageSource
                {
                    FontFamily = "FASolid",
                    Glyph = Solid.Gear,
                    Color = Colors.White,
                    Size = 22
                };
                
            }

            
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
