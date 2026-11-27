using SQLite;

namespace Example;
public class FieldNotes
{
    private SQLiteAsyncConnection? db;
    private async Task<SQLiteAsyncConnection> Db()
    {
        if (db is null)
        {
            db = new SQLiteAsyncConnection(System.IO.Path.Combine(FileSystem.AppDataDirectory, "field-notes.db"));
            await db.CreateTableAsync<Note>();
        }

        return db;
    }

    public async Task Save(string text)
    {
        var c = await Db();
        await c.InsertOrReplaceAsync(new Note { Id = 1, Text = text });
    }

    public async Task<string> Load()
    {
        var c = await Db();
        return (await c.FindAsync<Note>(1))?.Text ?? "";
    }

    public class Note
    {
        [PrimaryKey]
        public int Id { get; set; }
        public string Text { get; set; } = "";
    }
}
