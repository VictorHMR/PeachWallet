using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mopups.Services;
using PeachWallet.Database;
using PeachWallet.Database.Models;
using PeachWallet.Models;
using PeachWallet.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PeachWallet.ViewModel
{
    public partial class NotesVM: ObservableObject
    {
        private readonly LocalDbService _connection;
        public ObservableCollection<NotesDTO> Notas { get; } = [];
        private bool _dataCompleted;
        private int _pageSize = 999;
        private int _pageNumber = 1;

        public NotesVM(LocalDbService connection)
        {
            _connection = connection;
        }

        public async Task InitializeVMAsync()
        {
            await ReloadNotesAsync();
        }

        #region COMANDOS
        [RelayCommand]
        public async Task ReloadNotesAsync()
        {
            Notas.Clear();
            _pageNumber = 1;
            _dataCompleted = false;
            await GetNotesAsync();
        }

        [RelayCommand]
        public async Task GetNotesAsync()
        {
            if (_dataCompleted)
                return;

            var lstLancamentos = await _connection.SelectPagedAsync<Notes>(
                  pageNumber: _pageNumber,
                  pageSize: _pageSize,
                  orderBy: x => x.UpdatedAt,
                  ascending: false
              );

            if (lstLancamentos.Count < _pageSize)
                _dataCompleted = true;

            foreach (var item in lstLancamentos)
            {
                Notas.Add(new NotesDTO
                {
                    IdNota = item.Id,
                    FirebaseId = item.FirebaseId,
                    Title = item.Title,
                    Document = item.Document,
                    Preview = item.Preview,
                    PendingSync = item.PendingSync,
                    CreatedAt = item.CreatedAt,
                    UpdatedAt = item.UpdatedAt

                });
            }

            _pageNumber++;
        }

        [RelayCommand]
        public async Task AddNoteAsync(NotesDTO? nota = null)
        {
            if(nota != null)
            {
                await _connection.CreateAsync<Notes>(new Notes
                {
                    FirebaseId = nota.FirebaseId,
                    Title = nota.Title,
                    Document = nota.Document,
                    Preview = nota.Preview,
                    PendingSync = false,
                    CreatedAt = nota.CreatedAt,
                    UpdatedAt = nota.UpdatedAt
                });

                return;
            }
            await Shell.Current.GoToAsync(nameof(NoteEditorPage));

        }

        [RelayCommand]
        public async Task SelectNoteAsync(NotesDTO? nota = null)
        {
            await Shell.Current.GoToAsync($"{nameof(NoteEditorPage)}?id={nota.IdNota}");
        }
        #endregion


        public async Task UpdateNoteAsync(NotesDTO nota = null, bool keepUpdated = false)
        {
            await _connection.UpdateAsync<Notes>(new Notes
            {
                Id = nota.IdNota,
                FirebaseId = nota.FirebaseId,
                Title = nota.Title,
                Document = nota.Document,
                Preview = nota.Preview,
                PendingSync = nota.PendingSync,
                UpdatedAt = !keepUpdated ? DateTime.Now : nota.UpdatedAt
            });
        }
    }
}
