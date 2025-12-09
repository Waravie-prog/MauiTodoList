using MauiTodoList.Models;
using MauiTodoList.Data;

namespace MauiTodoList
{
    [QueryProperty(nameof(ItemId), nameof(ItemId))]
    public partial class TodoItemPage : ContentPage
    {
        TodoItemDatabase _database;

        public TodoItemPage()
        {
            InitializeComponent();
            _database = new TodoItemDatabase();
            BindingContext = new TodoItem();
        }

        public string ItemId
        {
            get;
            set;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!string.IsNullOrWhiteSpace(ItemId))
            {
                TodoItem todoItem = await _database.GetItemAsync(int.Parse(ItemId));
                BindingContext = todoItem;
            }
        }

        async void OnSaveClicked(object sender, EventArgs e)
        {
            await _database.SaveItemAsync((TodoItem)BindingContext);
            await Shell.Current.GoToAsync("..");
        }

        async void OnDeleteClicked(object sender, EventArgs e)
        {
            await _database.DeleteItemAsync((TodoItem)BindingContext);
            await Shell.Current.GoToAsync("..");
        }
    }
}