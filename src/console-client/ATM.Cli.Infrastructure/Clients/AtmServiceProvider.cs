using ATM.Cli.Application.Abstractions;
using ATM.Cli.Application.Abstractions.AtmClientAdmins;
using ATM.Cli.Application.Abstractions.AtmClientUsers;

namespace ATM.Cli.Infrastructure.Clients;

public class AtmServiceProvider : IAtmServiceProvider
{
    public AtmServiceProvider(IAtmClientUser users, IAtmClientAdmin admins)
    {
        Users = users;
        Admins = admins;
    }

    public IAtmClientUser Users { get; }

    public IAtmClientAdmin Admins { get; }
}