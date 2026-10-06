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
        private List<int> _likeCounterList;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Picture))]
        [NotifyPropertyChangedFor(nameof(Likes))]
        private int _currentIndex = 0;

        public string Picture => $"img_{CurrentIndex}.png";

        public string Likes => $"Liczba polubień: {LikeCounterList[CurrentIndex]}";

        public MainViewModel(PictureInfoService pictureInfoService)
        {
            _pictureInfoService = pictureInfoService;
            LikeCounterList = new List<int>();
            for (int i = 0; i < _pictureInfoService.Count; i++)
            {
                LikeCounterList.Add(0);
            }
            AssignCurrentPicture(0);
        }

        public void AssignCurrentPicture(int index)
        {
            CurrentPicture = _pictureInfoService.GetPictureInfo(index);
        }

        [RelayCommand]
        private void Like()
        {
            LikeCounterList[CurrentIndex]++;
            OnPropertyChanged(nameof(Likes));
        }

        [RelayCommand]
        private void DeleteLike()
        {
            if (LikeCounterList[CurrentIndex] > 0)
            {
                LikeCounterList[CurrentIndex]--;
                OnPropertyChanged(nameof(Likes));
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
            if (CurrentIndex <= 0)
            {
                CurrentIndex = _pictureInfoService.Count - 1;
            }
            else
            {
                CurrentIndex--;
            }
            AssignCurrentPicture(CurrentIndex);
        }

        [RelayCommand]
        private void NextPicture()
        {
            if (CurrentIndex >= _pictureInfoService.Count - 1)
            {
                CurrentIndex = 0;
            }
            else
            {
                CurrentIndex++;
            }
            AssignCurrentPicture(CurrentIndex);
        }
    }
}
