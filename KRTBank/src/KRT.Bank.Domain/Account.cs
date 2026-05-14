namespace KRT.Bank.Domain.Entities;

public class Account
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string CPF { get; private set; }
    public bool Active { get; private set; }

    protected Account() {}

    public Account(string Name, string cpf)
    {
        Id = Guid.NewGuid();
        HolderName = Name;
        CPF = cpf;
        Active = true;
    }

    public void Update(string Name)
    {
        Name = Name;
    }

    public void Deactivate()
    {
        Active = false;
    }
}