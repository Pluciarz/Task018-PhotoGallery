using PhotoGallery.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace PhotoGallery.Services
{
    public class PictureInfoService
    {
        // Lista zdjęć
        private List<PictureInfo> _pictureInfos;

        public PictureInfoService()
        {
            // Tutaj możemy umieścić wywołanie InitializeAsync(), ale musimy zaczekać na jej zakończenie
            InitializeAsync().GetAwaiter().GetResult();
        }

        private async Task InitializeAsync()
        {
            // Wczytywanie pliku JSON oraz jego deserializacji
            using var stream = await FileSystem.OpenAppPackageFileAsync("pictures.json");
            using var reader = new StreamReader(stream);

            var contents = reader.ReadToEnd();
            _pictureInfos = JsonSerializer.Deserialize<List<PictureInfo>>(contents)!;
        }

        public PictureInfo GetPictureInfo(int index)
        {
            // Pobieranie zdjęcia o zadanym indexsie
            return _pictureInfos[index];
        }

        public int Count
        {
            // Pobieranie liczby wszystkich zdjęć
            get { return _pictureInfos.Count; }
        }
    }
}
