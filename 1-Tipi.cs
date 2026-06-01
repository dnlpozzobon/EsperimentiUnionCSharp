public class CommandResult<T>
{
    public string[] DetectedProblems { get; set; }
    public bool Success { get; set; }
    public T Result { get; set; }
}

public enum TipoRecapito
{
    TelefonoFisso,
    Cellulare,
    Fax,
    Email,
    Sitoweb,
    Pec,
    EmailPrincipale,
}

public class Recapito
{
    public int Id { get; set; }
    public TipoRecapito TipoRecapito { get; set; }
    public string Valore { get; set; }
}

public abstract class Persona
{
    public string CodiceFiscale { get; set; }
    public string PartitaIva { get; set; }
    public int TipoPersonaId { get; set; }

    public IList<Recapito> Recapiti { get; set; }

    public abstract string GetDenominazione();
}

public class PersonaFisica : Persona
{
    public string Cognome { get; set; }
    public string Nome { get; set; }

    public override string GetDenominazione()
    {
        return $"{Nome} {Cognome}";
    }
}

public class PersonaGiuridica : Persona
{
    public string RagioneSociale { get; set; }
    public string CodiceAmministrazione { get; set; }

    public override string GetDenominazione()
    {
        return RagioneSociale;
    }
}

#region PA

public class PubblicaAmministrazione : Persona
{
    public string RagioneSociale { get; set; }

    public override string GetDenominazione()
    {
        return RagioneSociale;
    }
}

#endregion PA

public class Servizio
{
    public CommandResult<Persona> EseguiOperazione(Persona persona)
    {
        // Simulazione di un'operazione
        return new CommandResult<Persona>
        {
            DetectedProblems = new string[] { },
            Success = true,
            Result = persona
        };
    }

    public IEnumerable<Persona> DammiPersoneInRange(int min, int max)
    {
        // Simulazione di un'operazione
        return new List<Persona>
        {
            new PersonaFisica { CodiceFiscale = "RSSMRA85M01", Nome = "Mario", Cognome = "Rossi", TipoPersonaId = 1 },
            new PersonaGiuridica { CodiceFiscale = "12345678901", RagioneSociale = "Azienda S.p.A.", TipoPersonaId = 2 }
        }.Where(p => p.TipoPersonaId >= min && p.TipoPersonaId <= max);
    }
}