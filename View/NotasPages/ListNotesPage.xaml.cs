using PeachWallet.Database;
using PeachWallet.Services.Firebase;
using PeachWallet.ViewModel;

namespace PeachWallet.View;

public partial class ListNotesPage : ContentPage
{
    private NotesVM _viewModel;
    private NotesFirebase _firebaseService;

    public ListNotesPage(LocalDbService connection)
	{
		InitializeComponent();
        _viewModel = new NotesVM(connection);
        _firebaseService = new NotesFirebase();
        BindingContext = _viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeVMAsync();

    }

    public async Task OnSyncNotesClicked()
    {
        var notasFirebase = await _firebaseService.GetNotesFromFirebaseAsync();
        if (_viewModel.Notas.Count() <= 0)
        {
            notasFirebase.ForEach(async nota =>
            {
                await _viewModel.AddNoteAsync(nota);
            });

            await _viewModel.ReloadNotesAsync();
        }
        else if (_viewModel.Notas.Any(x => x.PendingSync))
        {
            var NotasAAtualizar = _viewModel.Notas.Where(x => x.PendingSync).ToList();
            foreach (var nota in NotasAAtualizar)
            {
                if (!string.IsNullOrEmpty(nota.FirebaseId) || notasFirebase.Any(x => x.FirebaseId == nota.FirebaseId))
                {
                    await _firebaseService.UpdateNoteAsync(nota);
                }
                else
                {
                    await _firebaseService.AddNoteAsync(nota);
                }
                nota.PendingSync = false;
                await _viewModel.UpdateNoteAsync(nota);
            }
            await _viewModel.ReloadNotesAsync();
        }
    }
}