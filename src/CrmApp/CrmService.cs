namespace CrmApp;

public interface ICrmService
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Update(Customer c);
    List<Note> GetNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
    string ExportCsv();
}

public class CrmService : ICrmService
{
    private readonly CustomerService _customerService = new(new InMemoryCustomerRepository());

    public List<Customer> GetAll() => _customerService.GetAll();

    public Customer? GetById(int id) => _customerService.GetById(id);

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

    public string ExportCsv()
    {
        var s = "id;namn;epost\n";
        foreach (var c in Store.Customers)
            s += c.Id + ";" + c.Name + ";" + c.Email + "\n";
        return s;
    }
}
