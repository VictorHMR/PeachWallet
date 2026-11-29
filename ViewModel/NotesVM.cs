using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mopups.Services;
using PeachWallet.Database;
using PeachWallet.Database.Models;
using PeachWallet.Models;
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
                  orderBy: x => x.PinnedAt,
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
            }
            else
            {
                return;
                //Método deverá criar uma nova nota e em seguida enviar para outra página, ao retornar, se o objeto estiver sem titulo e nem nada escrito, deverá ser deletado
            }
        }

        [RelayCommand]
        public async Task UpdateNoteAsync(NotesDTO? nota = null)
        {
            if (nota != null)
            {
                await _connection.UpdateAsync<Notes>(new Notes
                {
                    FirebaseId = nota.FirebaseId,
                    Title = nota.Title,
                    Document = nota.Document,
                    Preview = nota.Preview,
                    PendingSync = true,
                    UpdatedAt = DateTime.Now
                });
            }
            //Método deverá enviar para outra página, enviando o id do item clicado
        }
        #endregion

    }
}
