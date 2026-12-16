namespace CrmApp;

public interface ICrmService
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer c);
    void Update(Customer c);
    void Delete(int id);
    void Archive(int id);
    List<Customer> Search(string q);
    List<Note> GetNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
    double GetTotalValue();
    void SendWelcomeMail(Customer c);
    string Stats();
    string ExportCsv();
}

public class CrmService : ICrmService
{
    private readonly CustomerService _customerService = new();

    public List<Customer> GetAll() => _customerService.GetAll();

    public Customer? GetById(int id) => _customerService.GetById(id);

    public void Add(Customer c)
    {
        _customerService.Add(c);
    }

    public void Update(Customer c)
    {
        var old = GetById(c.Id);
        if (old == null) return;
        if (c.Email.Contains("@") == false)
            throw new InvalidOperationException("Ogiltig e-post");
        if (c.Name == "")
            throw new InvalidOperationException("Namn saknas");
        old.Name = c.Name;
        old.Email = c.Email;
        old.Company = c.Company;
        old.DealValue = c.DealValue;
    }

    public void Delete(int id)
    {
        _customerService.Delete(id);
    }

    public void Archive(int id)
    {
        _customerService.Archive(id);
    }

    public List<Customer> Search(string q)
    {
        return _customerService.Search(q);
    }

    public List<Note> GetNotes() => Store.Notes;

    public void AddNote(Note n)
    {
        n.Id = Store.Notes.Count + 1;
        Store.Notes.Add(n);
    }

    public void DeleteNote(int id)
    {
        Store.Notes.RemoveAll(n => n.Id == id);
    }

    public double GetTotalValue() => _customerService.GetTotalValue();

    public void SendWelcomeMail(Customer c)
    {
        Console.WriteLine("Skickar mejl till " + c.Email + ": Välkommen " + c.Name);
    }

    public string Stats()
    {
        return _customerService.Stats();
    }

    public string ExportCsv()
    {
        var s = "id;namn;epost\n";
        foreach (var c in Store.Customers)
            s += c.Id + ";" + c.Name + ";" + c.Email + "\n";
        return s;
    }
}
