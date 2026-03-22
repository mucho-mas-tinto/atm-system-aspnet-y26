using ATM.Cli.Application.Abstractions.AtmClientAdmins;
using ATM.Cli.Application.Abstractions.AtmClientUsers;

namespace ATM.Cli.Application.Abstractions;

public interface IAtmServiceProvider
{
    IAtmClientUser Users { get; }

    IAtmClientAdmin Admins { get; }
}