/**
 * Definire un risultato che può essere di tipo successo o errore 
 * per puoi utilizzarlo per gestiere in modo più sicuro i risultati delle operazioni
 * 
 * public union CommandResultUnion<T>(Success<T>, Errors)
 * CommandResultUnion<Persona> result = Success<Persona>(persona);
 * CommandResultUnion<Persona> result = Errors(errors);
 * */

public record struct Errors(string[] DetectedProblems);
public record struct Success<T>(T Result);

public record struct CommandResultUnion<T> : IUnion
{
    public object Value { get; set; }
    private CommandResultUnion(Success<T> success)
    {
        Value = success;
    }
    private CommandResultUnion(Errors errors)
    {
        Value = errors;
    }

    public static implicit operator CommandResultUnion<T>(Success<T> success) => new CommandResultUnion<T>(success);
    public static implicit operator CommandResultUnion<T>(Errors errors) => new CommandResultUnion<T>(errors);
}


/**
 * Definire una persona come tipo union che quindi può essere persona giuridica o persona fisica
 * 
 * public union Persona(PersonaFisica, PersonaGiuridica)
 */

public record struct PersonaFisicaU(string Cognome, string Nome);
public record struct PersonaGiuridicaU(string RagioneSociale, string CodiceAmministrazione);
public record struct PersonaUnion : IUnion
{
    public object? Value { get; }
    private PersonaUnion((PersonaFisicaU personaFisica, int Id) personaFisica)
    {
        Value = personaFisica;
    }
    private PersonaUnion((PersonaGiuridicaU, int Id) personaGiuridica)
    {
        Value = personaGiuridica;
    }
    public static implicit operator PersonaUnion((PersonaFisicaU personaFisica, int Id) personaFisica) => new PersonaUnion(personaFisica);
    public static implicit operator PersonaUnion((PersonaGiuridicaU personaGiuridica, int Id) personaGiuridica) => new PersonaUnion(personaGiuridica);
}
#region PA
public record struct PubblicaAmministrazioneU(string RagioneSociale, string CodiceAmministrazione);
#endregion
public class ServizioUnion
{
    public CommandResultUnion<PersonaUnion> EseguiOperazione(PersonaUnion persona)
    {
        // Simulazione di un'operazione
        return new Success<PersonaUnion>(persona);
    }

    public Option<IEnumerable<PersonaUnion>> DammiPersoneInRange(int min, int max)
    {
        // Simulazione di un'operazione
        return new Some<IEnumerable<PersonaUnion>>(new List<PersonaUnion>
        {
            (new PersonaFisicaU("Rossi", "Mario"), 1 ),
            (new PersonaGiuridicaU("Azienda S.p.A.", "12345678901"), 2)
        }.Where(p =>
            ((object, int))p.Value switch
            {
                (_, int id) pf => id >= min && id <= max,
            }));
    }
}
#region Recapito

public record struct TelefonoFisso(int Id, string Valore);
public record struct Cellulare(int Id, string Valore);
public record struct Fax(int Id, string Valore);
public record struct Email(int Id, string Valore);
public record struct Sitoweb(int Id, string Valore);
public record struct Pec(int Id, string Valore);
public record struct EmailPrincipale(int Id, string Valore);

public record struct RecapitoUnion : IUnion
{
    public object? Value { get; }
    private RecapitoUnion(TelefonoFisso telefonoFisso)
    {
        Value = telefonoFisso;
    }
    private RecapitoUnion(Cellulare cellulare)
    {
        Value = cellulare;
    }
    private RecapitoUnion(Fax fax)
    {
        Value = fax;
    }
    private RecapitoUnion(Email email)
    {
        Value = email;
    }
    private RecapitoUnion(Sitoweb sitoweb)
    {
        Value = sitoweb;
    }
    private RecapitoUnion(Pec pec)
    {
        Value = pec;
    }
    private RecapitoUnion(EmailPrincipale emailPrincipale)
    {
        Value = emailPrincipale;
    }
    public static implicit operator RecapitoUnion(TelefonoFisso telefonoFisso) => new RecapitoUnion(telefonoFisso);
    public static implicit operator RecapitoUnion(Cellulare cellulare) => new RecapitoUnion(cellulare);
    public static implicit operator RecapitoUnion(Fax fax) => new RecapitoUnion(fax);
    public static implicit operator RecapitoUnion(Email email) => new RecapitoUnion(email);
    public static implicit operator RecapitoUnion(Sitoweb sitoweb) => new RecapitoUnion(sitoweb);
    public static implicit operator RecapitoUnion(Pec pec) => new RecapitoUnion(pec);
    public static implicit operator RecapitoUnion(EmailPrincipale emailPrincipale) => new RecapitoUnion(emailPrincipale);
}

public record struct PersonaFisicaUConRecapiti(
    string Cognome,
    string Nome,
    EmailPrincipale emailPrincipale,
    List<RecapitoUnion> recapiti);

#endregion