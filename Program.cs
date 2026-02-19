class Program
{
    static void Main(string[] args)
    {
        string myDbConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EfCore37726;Integrated Security=True;MultipleActiveResultSets=True";

        EfCore37726.Owned.Test37726.Test_As_OwnedEntityType(myDbConnectionString);

        EfCore37726.Complex.Test37726.Test_As_ComplexEntityType(myDbConnectionString);
    }

}
