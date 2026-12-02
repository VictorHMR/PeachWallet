
using PeachWallet.Database;
using PeachWallet.Database.Models;
using PeachWallet.Services.Firebase;
using System.Text.Json;
using UraniumUI.Icons.FontAwesome;

namespace PeachWallet.View;

public partial class NoteEditorPage : ContentPage, IQueryAttributable
{
    private readonly LocalDbService _connection;

    private int? _noteId;

    private bool _editorLoaded;
    private bool _noteLoaded;
    private bool _isSaving;

    private string _title = string.Empty;

    private string _document = """
    {
        "ops": [
            { "insert": "\n" }
        ]
    }
    """;

    private string _preview = string.Empty;

    private ToolbarItem? _deleteToolbarItem;

    public NoteEditorPage(LocalDbService connection)
    {
        InitializeComponent();

        _connection = connection;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        Shell.Current.ToolbarItems.Remove(
            ((AppShell)Shell.Current).ActionToolbarItem
        );
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        ((AppShell)Shell.Current).ToolbarItems.Add(
            ((AppShell)Shell.Current).ActionToolbarItem
        );
    }

    private void ConfigureToolbar()
    {
        // Remove o botão de deletar, caso já exista
        if (_deleteToolbarItem != null)
        {
            ToolbarItems.Remove(_deleteToolbarItem);
            _deleteToolbarItem = null;
        }

        if (_noteId.HasValue)
        {
            Title = "Editar Nota";

            // Deletar
            _deleteToolbarItem = new ToolbarItem
            {
                Text = "Deletar",
                Order = ToolbarItemOrder.Primary,
                Priority = 1,
                IconImageSource = new FontImageSource
                {
                    FontFamily = "FASolid",
                    Glyph = Solid.Trash,
                    Color = Colors.White,
                    Size = 22
                },
                Command = new Command(async () => await DeleteNoteAsync())
            };

            ToolbarItems.Add(_deleteToolbarItem);
        }
        else
        {
            Title = "Nova Nota";
        }
    }
    // Recebe os parâmetros enviados pela navegação do Shell
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _noteId = null;

        if (query.TryGetValue("id", out var idValue) &&
            int.TryParse(idValue?.ToString(), out int id))
        {
            _noteId = id;
        }

        ConfigureToolbar();

        if (_editorLoaded)
            _ = LoadNoteAsync();
    }

    // Quando o WebView terminar de carregar
    private async void OnEditorNavigated(
        object sender,
        WebNavigatedEventArgs e)
    {
        if (e.Result != WebNavigationResult.Success)
            return;

        _editorLoaded = true;

        await LoadNoteAsync();
    }

    // Carrega a nota do SQLite, caso seja uma edição
    private async Task LoadNoteAsync()
    {
        if (!_editorLoaded || _noteLoaded)
            return;

        try
        {
            if (_noteId.HasValue)
            {
                var note = await _connection.GetAsync<Notes>(
                    x => x.Id == _noteId.Value
                );

                if (note == null)
                {
                    await DisplayAlert(
                        "Erro",
                        "Não foi possível encontrar esta nota.",
                        "OK"
                    );

                    await Shell.Current.GoToAsync("..");
                    return;
                }

                _title = note.Title ?? string.Empty;
                _document = NormalizeDocument(note.Document);
            }

            await SetEditorDataAsync();

            _noteLoaded = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Erro",
                $"Não foi possível carregar a nota: {ex.Message}",
                "OK"
            );
        }
    }

    // Envia o título e o Delta para o Quill
    private async Task SetEditorDataAsync()
    {
        string titleArgument = JsonSerializer.Serialize(_title);

        string documentBase64 = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(_document)
        );

        await EditorWebView.EvaluateJavaScriptAsync(
            $"setTitle({titleArgument})"
        );

        string? result = await EditorWebView.EvaluateJavaScriptAsync(
            $"setDocumentBase64('{documentBase64}')"
        );

        System.Diagnostics.Debug.WriteLine(
            $"Resultado do carregamento do Quill: {result}"
        );
    }

    // Recupera os dados atuais do editor
    private async Task GetEditorDataAsync()
    {
        if (!_editorLoaded)
            return;

        _title =
            await EditorWebView.EvaluateJavaScriptAsync(
                "getTitle()"
            ) ?? string.Empty;

        string? document =
            await EditorWebView.EvaluateJavaScriptAsync(
                "getDocument()"
            );

        _document = NormalizeDocument(document ?? _document);

        _preview =
            await EditorWebView.EvaluateJavaScriptAsync(
                "getText()"
            ) ?? string.Empty;

        _preview = _preview.Trim();
        _preview = _preview.Replace("\\n", " ");

        if (_preview.Length > 200)
            _preview = _preview[..200];
    }

    // Salva uma nova nota ou atualiza uma existente
    private async Task SaveNoteAsync()
    {
        if (_isSaving || !_editorLoaded || !_noteLoaded)
            return;

        try
        {
            _isSaving = true;

            await GetEditorDataAsync();

            // Não cria notas completamente vazias
            if (!_noteId.HasValue &&
                string.IsNullOrWhiteSpace(_title) &&
                string.IsNullOrWhiteSpace(_preview))
            {
                await DisplayAlert(
                    "Nota vazia",
                    "Escreva um título ou algum conteúdo antes de salvar.",
                    "OK"
                );

                return;
            }

            if (_noteId.HasValue)
            {
                // Atualiza uma nota existente
                var note = await _connection.GetAsync<Notes>(
                    x => x.Id == _noteId.Value
                );

                if (note == null)
                {
                    await DisplayAlert(
                        "Erro",
                        "A nota não foi encontrada no banco de dados.",
                        "OK"
                    );

                    return;
                }

                note.Title = _title;
                note.Document = _document;
                note.Preview = _preview;
                note.UpdatedAt = DateTime.Now;
                note.PendingSync = true;

                bool updated =
                    await _connection.UpdateAsync<Notes>(note);

                if (!updated)
                {
                    await DisplayAlert(
                        "Erro",
                        "Não foi possível atualizar a nota.",
                        "OK"
                    );

                    return;
                }
            }
            else
            {
                // Cria uma nova nota
                var note = new Notes
                {
                    Title = _title,
                    Document = _document,
                    Preview = _preview,
                    PendingSync = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                int insertedId =
                    await _connection.CreateAsync<Notes>(note);

                if (insertedId <= 0)
                {
                    await DisplayAlert(
                        "Erro",
                        "Não foi possível criar a nota.",
                        "OK"
                    );

                    return;
                }

                // Guarda o ID para que os próximos salvamentos
                // atualizem a nota em vez de criar outra.
                _noteId = insertedId;
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Erro",
                $"Não foi possível salvar a nota: {ex.Message}",
                "OK"
            );
        }
        finally
        {
            _isSaving = false;
        }
    }

    // Botão Salvar da navbar nativa do MAUI
    private async void OnSaveClicked(object sender,EventArgs e)
    {
        await SaveNoteAsync();
    }

    private static string NormalizeDocument(string? document)
    {
        if (string.IsNullOrWhiteSpace(document))
        {
            return """
        {
            "ops": [
                { "insert": "\n" }
            ]
        }
        """;
        }

        string normalized = document.Trim();

        for (int attempt = 0; attempt < 3; attempt++)
        {
            try
            {
                using var json = JsonDocument.Parse(normalized);

                // Documento serializado como string JSON
                if (json.RootElement.ValueKind == JsonValueKind.String)
                {
                    normalized = json.RootElement.GetString() ?? "";
                    continue;
                }

                // Documento Delta válido
                if (json.RootElement.ValueKind == JsonValueKind.Object &&
                    json.RootElement.TryGetProperty("ops", out _))
                {
                    return normalized;
                }

                throw new JsonException("Estrutura Delta inválida.");
            }
            catch (JsonException)
            {
                // Recupera registros antigos que ficaram com aspas escapadas,
                // mas sem as aspas externas da string JSON.
                if (normalized.StartsWith("{\\\"ops\\\""))
                {
                    normalized = normalized.Replace("\\\"", "\"");
                    continue;
                }

                throw;
            }
        }

        throw new JsonException("Não foi possível normalizar o documento Delta.");
    }


    private async Task DeleteNoteAsync()
    {
        if (!_noteId.HasValue)
            return;

        bool confirm = await DisplayAlert(
            "Excluir nota",
            "Tem certeza de que deseja excluir esta nota? Essa ação não poderá ser desfeita.",
            "Excluir",
            "Cancelar"
        );

        if (!confirm)
            return;

        try
        {
            var note = await _connection.GetAsync<Notes>(
                x => x.Id == _noteId.Value
            );

            if (note == null)
            {
                await DisplayAlert("Erro", "Nota não encontrada.", "OK");
                return;
            }

            // Ajuste conforme a assinatura do seu LocalDbService.
            bool deleted = await _connection.DeleteAsync<Notes>(note.Id) > 0;

            NotesFirebase firebaseService = new NotesFirebase();
            if(!string.IsNullOrWhiteSpace(note.FirebaseId) && deleted)
                await firebaseService.DeleteNoteAsync(note.FirebaseId);

            if (!deleted)
            {
                await DisplayAlert("Erro", "Não foi possível excluir a nota.", "OK");
                return;
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Erro",
                $"Não foi possível excluir a nota: {ex.Message}",
                "OK"
            );
        }
    }

    private async void OnEditorNavigating(object sender, WebNavigatingEventArgs e)
    {
        if (!Uri.TryCreate(e.Url, UriKind.Absolute, out var uri))
            return;

        if (uri.Scheme == Uri.UriSchemeHttp ||
            uri.Scheme == Uri.UriSchemeHttps)
        {
            e.Cancel = true;

            await Launcher.OpenAsync(uri);
        }
    }
}
