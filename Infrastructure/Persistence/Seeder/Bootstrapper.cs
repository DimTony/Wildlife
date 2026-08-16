namespace Infrastructure.Persistence.Seeder;

public sealed class Bootstrapper
{
    private readonly RoleSeeder _roleSeeder;
    private readonly AdminSeeder _adminSeeder;

    public Bootstrapper(
        RoleSeeder roleSeeder,
        AdminSeeder adminSeeder)
    {
        _roleSeeder = roleSeeder;
        _adminSeeder = adminSeeder;
    }

    public async Task Run()
    {
        await _roleSeeder.Seed();

        await _adminSeeder.Seed();
    }
}