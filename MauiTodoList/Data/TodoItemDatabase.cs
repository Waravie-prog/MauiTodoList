using SQLite;
using MauiTodoList.Models;

namespace MauiTodoList.Data
{
    public class TodoItemDatabase
    {
        private SQLiteAsyncConnection _dbConnection;

        public TodoItemDatabase()
        {
        }

        private async Task Init()
        {
            if (_dbConnection != null)
                return;

            // Get an absolute path to the database file
            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "MauiTodoList.db");

            _dbConnection = new SQLiteAsyncConnection(databasePath);

            await _dbConnection.CreateTableAsync<TodoItem>();
        }

        public async Task<List<TodoItem>> GetItemsAsync()
        {
            await Init();
            return await _dbConnection.Table<TodoItem>().ToListAsync();
        }

        public async Task<List<TodoItem>> GetItemsNotDoneAsync()
        {
            await Init();
            return await _dbConnection.Table<TodoItem>().Where(i => i.Done == false).ToListAsync();

            // SQL queries are also possible
            //return await _dbConnection.QueryAsync<TodoItem>("SELECT * FROM [TodoItem] WHERE [Done] = 0");
        }

        public async Task<TodoItem> GetItemAsync(int id)
        {
            await Init();
            return await _dbConnection.Table<TodoItem>()
                            .Where(i => i.Id == id)
                            .FirstOrDefaultAsync();
        }

        public async Task<int> SaveItemAsync(TodoItem item)
        {
            await Init();
            if (item.Id != 0)
                return await _dbConnection.UpdateAsync(item);
            else
                return await _dbConnection.InsertAsync(item);
        }

        public async Task<int> DeleteItemAsync(TodoItem item)
        {
            await Init();
            return await _dbConnection.DeleteAsync(item);
        }
    }
}