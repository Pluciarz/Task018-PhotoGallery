using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PhotoGallery.Models;
using PhotoGallery.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace PhotoGallery.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly PictureInfoService _pictureInfoService;

        [ObservableProperty]
        private PictureInfo? _currentPicture;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Likes))]
        private int _likeCounter = 0;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Picture))]
        private int _currentIndex = 0;

        public string Picture => $"img_{CurrentIndex}.png";

        public string Likes => $"Liczba polubień: {LikeCounter}";

        public MainViewModel(PictureInfoService pictureInfoService)
        {
            _pictureInfoService = pictureInfoService;
            AssignCurrentPicture(0);
        }

        public void AssignCurrentPicture(int index)
        {
            CurrentPicture = _pictureInfoService.GetPictureInfo(index);
        }

        [RelayCommand]
        private void Like()
        {
            LikeCounter++;
        }

        [RelayCommand]
        private void DeleteLike()
        {
            if (LikeCounter > 0)
            {
                LikeCounter--;
            }
        }

        [RelayCommand]
        private async Task Localization()
        {
            await Application.Current.MainPage.DisplayAlertAsync("Lokalizacja", CurrentPicture.City, "OK");
        }

        [RelayCommand]
        private void PreviousPicture()
        {
            CurrentIndex--;
            if (CurrentIndex < 0)
            {
                CurrentIndex = _pictureInfoService.Count - 1;
            }
            AssignCurrentPicture(CurrentIndex);
        }

        [RelayCommand]
        private void NextPicture()
        {
            CurrentIndex++;
            if (CurrentIndex > _pictureInfoService.Count - 1)
            {
                CurrentIndex = 0;
            }
            AssignCurrentPicture(CurrentIndex);
        }
    }
}
