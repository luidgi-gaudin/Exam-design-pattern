namespace Evasion.Sejours;

// Partie B : complétez ce constructeur de séjours.
// Chaque étape mémorise sa valeur et renvoie le constructeur lui-même, pour enchaîner les appels :
//     new ConstructeurSejour().Vers("Porto").Du(depart, retour).Pour(2).AvecAssurance().Construire()
// Construire vérifie les règles de l'énoncé, puis crée le Sejour.
public class ConstructeurSejour
{
    bool _assurance;
    DateOnly _depart;
    // Déclarez ici les champs qui mémorisent les valeurs en cours de construction.
    // Par défaut : 1 voyageur, pas d'hôtel (prix de la nuit 0), pas de transport (0), pas d'assurance.
    string? _destination;
    string? _nom;
    decimal _prixNuit;
    decimal _prixParVoyageur;
    DateOnly _retour;
    int _voyageurs = 1;

    public ConstructeurSejour Vers(string destination)
    {
        _destination = destination;
        return this;
    }

    public ConstructeurSejour Du(DateOnly depart, DateOnly retour)
    {
        _depart = depart;
        _retour = retour;
        return this;
    }

    public ConstructeurSejour Pour(int voyageurs)
    {
        _voyageurs = voyageurs;
        return this;
    }

    public ConstructeurSejour AvecHotel(string nom, decimal prixNuit)
    {
        _nom = nom;
        _prixNuit = prixNuit;
        return this;
    }

    public ConstructeurSejour AvecTransport(decimal prixParVoyageur)
    {
        _prixParVoyageur = prixParVoyageur;
        return this;
    }

    public ConstructeurSejour AvecAssurance()
    {
        _assurance = true;
        return this;
    }

    public Sejour Construire()
    {
        if (string.IsNullOrWhiteSpace(_destination))
        {
            throw new InvalidOperationException("La destination doit être renseignée.");
        }

        if (_retour <= _depart)
        {
            throw new InvalidOperationException("La date de retour doit être après la date de départ.");
        }

        if (_voyageurs < 1)
        {
            throw new InvalidOperationException("Il faut au moins un voyageur.");
        }

        if (_prixNuit < 0)
        {
            throw new InvalidOperationException("Le prix de l'hôtel ne peut pas être négatif.");
        }

        if (_prixParVoyageur < 0)
        {
            throw new InvalidOperationException("Le prix du transport ne peut pas être négatif.");
        }

        return new Sejour(_destination, _depart, _retour, _voyageurs, _nom, _prixNuit, _prixParVoyageur, _assurance);
    }
}
