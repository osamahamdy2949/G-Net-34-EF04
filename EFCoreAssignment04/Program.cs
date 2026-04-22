namespace EFCoreAssignment04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ApplicationDbContext context = new ApplicationDbContext();

            //DataSeeding.Seed(context);

            CRUD.MainMenue(context);
        }
    }
}
