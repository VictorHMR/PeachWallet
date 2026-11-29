using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeachWallet.Models
{
    public partial class NotesDTO: ObservableObject
    {
        [ObservableProperty]
        public int idNota;
        [ObservableProperty]
        public string firebaseId;
        [ObservableProperty]
        public string title;
        [ObservableProperty]
        public string document;
        [ObservableProperty]
        public string preview ;
        [ObservableProperty]
        public bool pendingSync;
        [ObservableProperty]
        public int pinnedAt;
        [ObservableProperty]
        public DateTime createdAt;
        [ObservableProperty]
        public DateTime updatedAt;
    }
}
