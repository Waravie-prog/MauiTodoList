using MauiTodoList.Models;
using MauiTodoList.Data;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MauiTodoList
{
    public partial class MainPage : ContentPage
    {
        TodoItemDatabase _database;
        private ObservableCollection<TodoItem> _allTodoItems;
        private string _currentFilter = "All";

        public MainPage()
        {
            InitializeComponent();
            _database = new TodoItemDatabase();
            BindingContext = this; // Set BindingContext to the Page itself
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            _allTodoItems = new ObservableCollection<TodoItem>(await _database.GetItemsAsync());
            ApplyFilter();
        }

        async void OnItemAdded(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(TodoItemPage));
        }

        async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (collectionView.SelectedItem != null)
            {
                string itemId = ((TodoItem)collectionView.SelectedItem).Id.ToString();
                await Shell.Current.GoToAsync($"{nameof(TodoItemPage)}?ItemId={itemId}");
                collectionView.SelectedItem = null;
            }
        }

        private async void OnFilterChanged(object sender, CheckedChangedEventArgs e)
        {
            if (sender is RadioButton radioButton && radioButton.IsChecked)
            {
                _currentFilter = radioButton.Content.ToString();
                ApplyFilter();
            }
        }

        private async void ApplyFilter()
        {
            List<TodoItem> filteredItems = new List<TodoItem>();

            switch (_currentFilter)
            {
                case "Active":
                    filteredItems = _allTodoItems.Where(item => !item.Done).ToList();
                    break;
                case "Completed":
                    filteredItems = _allTodoItems.Where(item => item.Done).ToList();
                    break;
                default:
                    filteredItems = _allTodoItems.ToList();
                    break;
            }

            collectionView.ItemsSource = filteredItems;
        }

        public bool ShowAll
        {
            get { return _currentFilter == "All"; }
            set { if (value) { _currentFilter = "All"; ApplyFilter(); } }
        }

        public bool ShowActive
        {
            get { return _currentFilter == "Active"; }
            set { if (value) { _currentFilter = "Active"; ApplyFilter(); } }
        }

        public bool ShowCompleted
        {
            get { return _currentFilter == "Completed"; }
            set { if (value) { _currentFilter = "Completed"; ApplyFilter(); } }
        }
    }
}