using System.Globalization;
using Evasion.Hebergement.Externe;

namespace Evasion.Hebergement;

public class AdaptateurHotelio : IFournisseurHebergement
{
    readonly HotelioClient _client;

    public AdaptateurHotelio(HotelioClient client)
    {
        _client = client;
    }

    public IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits)
    {
        try
        {
            return _client.Search(ville, arrivee.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), nuits)
                .Select(hotel => new Offre(hotel.Name, hotel.NightlyRateCents * nuits / 100m))
                .ToArray();
        }
        catch (HotelioUnavailableException)
        {
            return [];
        }
    }
}
