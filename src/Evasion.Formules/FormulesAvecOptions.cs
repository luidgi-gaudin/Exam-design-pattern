namespace Evasion.Formules;

public abstract class OptionFormule : IFormule
{
    protected readonly IFormule Formule;

    protected OptionFormule(IFormule formule)
    {
        Formule = formule ?? throw new ArgumentNullException(nameof(formule));
    }

    public int Nuits => Formule.Nuits;
    public int Voyageurs => Formule.Voyageurs;
    public abstract string Description { get; }
    public abstract decimal Prix();
}

public class Assurance : OptionFormule
{
    public Assurance(IFormule formule) : base(formule)
    {
    }

    public override string Description => Formule.Description + " + assurance";
    public override decimal Prix() => Math.Round(Formule.Prix() * 1.04m, 2, MidpointRounding.AwayFromZero);
}

public class Transfert : OptionFormule
{
    public Transfert(IFormule formule) : base(formule)
    {
    }

    public override string Description => Formule.Description + " + transfert aéroport";
    public override decimal Prix() => Formule.Prix() + 40m * Voyageurs;
}

public class DemiPension : OptionFormule
{
    public DemiPension(IFormule formule) : base(formule)
    {
    }

    public override string Description => Formule.Description + " + demi-pension";
    public override decimal Prix() => Formule.Prix() + 22m * Nuits * Voyageurs;
}
