namespace TaskTracker.Storage;

using TaskTracker.Models;
using System.Text.Json;


public class JsonRepository<T>(string filePath) : IRepository<T> where T : class, IEntity
{
    //nastavenie odsadenia v JSON súbore
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    private async Task<List<T>> LoadAsync(CancellationToken ct)
    {
        /*Metóda LoadAsync precita subor a deserializuje ho do objektov v zozname List<T>
    */
        if (!File.Exists(filePath)) return []; //subor neexistuje -> vrat prazdny zoznam

        try
        {
            //otvorenie suboru a DESERIALIZACIA z JSON do List<T> OBJEKTU
            await using var stream = File.OpenRead(filePath);
            var data = await JsonSerializer.DeserializeAsync<List<T>>(stream, Options, ct);
            return data ?? []; // dostaneme data, alebo prazdny zoznam
        }
        //zachytenie poskodeneho suboru alebo chyby pri čítaní zo súboru
        catch (Exception ex) when (ex is JsonException or IOException)
        {

            throw new IOException($"Nepodarilo sa načítať súbor cesta:'{filePath}' chyba: {ex.Message}", ex);
        }

    }


    private async Task SaveAsync(List<T> items, CancellationToken ct)
    {
        try
        {
            //ak existuje v ceste priecinok napr data/ metoda CreateDirectory vytvori fyzicky priecinok
            string? dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            //vytvorenie pomocneho suboru napr. data/tasks.json.tmp
            string tempPath = filePath + ".tmp";
            //otvorenie streamu na zapis do suboru
            await using (var stream = File.Create(tempPath))
            {
                //serializacia objektov List<T> do JSON suboru
                await JsonSerializer.SerializeAsync(stream, items, Options, ct);
            }

            //premenovanie tmp suboru
            File.Move(tempPath, filePath, overwrite: true);
        }
        //zachytenie chyby pri zapise do suboru
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {

            throw new IOException($"Nepodarilo sa uložiť súbor '{filePath}' chyba: {ex.Message}", ex);
        }
    }


    //GetAllAsync metóda volá private LoadAsync - nacita subor a vrati data
    public async Task<List<T>> GetAllAsync(CancellationToken ct = default) => await LoadAsync(ct);


    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
    {    /*metoda GetByIdAsync ulozi data a vrati prvy objekt s hladanym IDckom*/

        var items = await LoadAsync(ct);
        return items.FirstOrDefault(x => x.Id == id);
    }
    public async Task AddAsync(T item, CancellationToken ct = default)
    {/*metoda nacita subor, vypocita nove ID, vlozi prvok do zoznamu a ulozi zoznam do suboru*/
        var items = await LoadAsync(ct);

        //vypocet ID, ak je 0 prvok, nastav ID = 1, inak najvyssie ID + 1
        item.Id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
        items.Add(item);
        await SaveAsync(items, ct);
    }


    public async Task UpdateAsync(T item, CancellationToken ct = default)
    {/*metoda UpdateAsync nacita zoznam prvkov, najde hladany prvok, updatne a ulozi do suboru*/
        
        var items = await LoadAsync(ct);

        //najdi index hladaneho prvku a nahrad prvok v zozname cez index
        int idx = items.FindIndex(x => x.Id == item.Id);

        if (idx >= 0)
        {
            items[idx] = item;
            //zapis vysledok do suboru 
            await SaveAsync(items, ct);
        }

    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {/*metoda DeleteAsync nacita zoznam prvkov, vymaze vsetky prvky s danym Id a ulozi do suboru*/
        
        var items = await LoadAsync(ct);

        int deleted = items.RemoveAll(x => x.Id == id);
        if (deleted == 0)
            return false;

        await SaveAsync(items, ct);
        return true;
    }




}