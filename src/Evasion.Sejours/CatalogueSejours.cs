namespace Evasion.Sejours;

// Partie B : les séjours « prêts à vendre ». Chaque méthode décrit un séjour type en pilotant le
// constructeur qu'elle reçoit.
public static class CatalogueSejours
{
    public static Sejour WeekEndARome(ConstructeurSejour constructeur, DateOnly vendredi)
    {
        var dimanche = vendredi.AddDays(2);

        constructeur.Vers("Rome");
        constructeur.Du(vendredi, dimanche);
        constructeur.Pour(2);
        constructeur.AvecHotel("Albergo Roma", 120);
        constructeur.AvecTransport(150);
        constructeur.AvecAssurance();
        return constructeur.Construire();
    }
}
