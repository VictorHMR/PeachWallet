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
        try
        {
            var notasFirebase = await _firebaseService.GetNotesFromFirebaseAsync();

            // 1. Envia notas locais que ainda não possuem FirebaseId
            foreach (var nota in _viewModel.Notas.ToList())
            {
                if (string.IsNullOrWhiteSpace(nota.FirebaseId))
                {
                    nota.FirebaseId = await _firebaseService.AddNoteAsync(nota);
                    nota.PendingSync = false;

                    await _viewModel.UpdateNoteAsync(nota, true);
                }
            }

            // Atualiza a lista de notas do Firebase após os envios
            notasFirebase = await _firebaseService.GetNotesFromFirebaseAsync();

            // 2. Compara notas que existem nos dois bancos
            foreach (var nota in _viewModel.Notas.ToList())
            {
                var notaFirebase = notasFirebase.FirstOrDefault(
                    x => x.FirebaseId == nota.FirebaseId
                );

                // Caso o registro local tenha um FirebaseId,
                // mas não exista mais no Firebase, envia novamente.
                if (notaFirebase == null)
                {
                    nota.FirebaseId = await _firebaseService.AddNoteAsync(nota);
                    nota.PendingSync = false;

                    await _viewModel.UpdateNoteAsync(nota);
                    continue;
                }

                // A versão local é mais recente
                if (nota.UpdatedAt > notaFirebase.UpdatedAt && nota.PendingSync)
                {
                    await _firebaseService.UpdateNoteAsync(nota);
                }
                // A versão do Firebase é mais recente
                else if (notaFirebase.UpdatedAt > nota.UpdatedAt)
                {
                    nota.Title = notaFirebase.Title;
                    nota.Document = notaFirebase.Document;
                    nota.Preview = notaFirebase.Preview;
                    nota.CreatedAt = notaFirebase.CreatedAt;
                    nota.UpdatedAt = notaFirebase.UpdatedAt;
                    nota.PendingSync = false;

                    await _viewModel.UpdateNoteAsync(nota);
                }

            }

            // 3. Baixa notas que existem no Firebase, mas não localmente
            foreach (var notaFirebase in notasFirebase)
            {
                bool existeLocalmente = _viewModel.Notas.Any(
                    x => x.FirebaseId == notaFirebase.FirebaseId
                );

                if (!existeLocalmente)
                {
                    await _viewModel.AddNoteAsync(notaFirebase);
                }
            }

            await _viewModel.ReloadNotesAsync();

            await DisplayAlert("Sucesso", "Notas sincronizadas com sucesso!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", $"Não foi possível sincronizar as notas: {ex.Message}", "OK");
        }
    }


}