
internal class Program
{
    private static void Main(string[] args)
    {
        var servizio = new Servizio();
        /**
        * cosa succede se chiamo un metodo che torna un Result<Persona>
        * in C# potrei dimenticare di gestire il caso di errore
        * o peggio ancora, potrebbe esserci un caso di incoerenza dei dati dove 
        *  - il Result è null e success false
        *  - result è valido success true ma ci sono errori nella lista di errori
        *  - ecc
        */
        var commandResult = servizio.EseguiOperazione(new PersonaFisica
        {
            CodiceFiscale = "RSSMRA85M01",
            PartitaIva = "12345678901",
            Cognome = "Rossi",
            Nome = "Mario",
            TipoPersonaId = 1,
        });
        /** null
         * ci siamo ricordati di gestire il caso null?
         */
        if (commandResult == null)
        {
            // ...
        }

        /**
          * Abbiamo controllato il caso di successo?
        */
        if (!commandResult.Success)
        {
            Console.WriteLine($"Operazione non riuscita: {string.Join(", ", commandResult.DetectedProblems)}");
            return;
        }

        Console.WriteLine($"Operazione eseguita con successo!: {commandResult.Result}");
        //return;
        /**
         * cosa succede se devo leggere result e fare cose differenti in base al tipo di persona?
         * 
         * volenti o nolenti per quanto non sia il modo più corretto di trattare un oggetto a livello OOP
         * questo è il modo più comunemente visto: si prendono dati da un db e si fanno elaborazioni su i suc questi dati
         *
         */
        if (commandResult.Result is PersonaFisica pf)
        {
            Console.WriteLine($"Operazione eseguita con successo!: {pf.Cognome}, {pf.Nome}");
        }
        else if (commandResult.Result is PersonaGiuridica pg)
        {
            Console.WriteLine($"Operazione eseguita con successo!: {pg.RagioneSociale}");
        }
        //return;
        #region soluzione OO
#if true
        Console.WriteLine($"Operazione eseguita con successo!: {commandResult.Result.GetDenominazione()}");
#endif
        #endregion

        /**
         * Come gestisco il caso di una chiamata ad un datasource o un servizio che torna una lista di oggetti
         * - cosa vuol dire ilcaso null ?
         * - cosa vuol dire il caso vuoto ?
         * - ci ricordiamo di gestire i due casi?
         */
        var listaPersone = servizio.DammiPersoneInRange(1, 2);

        if (listaPersone == null)
        {
            // ...
        }

        if (!listaPersone.Any())
        {
            // ...
        }

        /**
         * e se una persona può avere da uno a più recapiti di cui almeno un email principale?
         * 
        var persona = new PersonaFisica("email@example.com");
        var persona = PersonaFisica.Crea("email@example.com");
         //possibile null ref exception
        persona.Recapiti.FirstOrDefault();
         */

        /**************************************************************/
        /**
         * ora vediamo i tipi union
         * */

        /**
         * Tipo semplice che non contiene dati
         * */
        Dog dog = new Dog();

        Pet pet = dog;

        var tipoCane = pet.Value switch
        {
            Dog d => "It's a dog!",
            Cat c => "It's a cat!",
            _ => "caso non conosciuto",
        };
        Console.WriteLine(tipoCane);


        /**
         * Tipo semplice che non contiene dati
         * */

        Option<Persona> unaPersona = new Some<Persona>(listaPersone.First());
        Option<Persona> nessunaPersona = new None();
        Console.WriteLine("Descrizione con option");
        StampaPersona(unaPersona);
        StampaPersona(nessunaPersona);

        var servizioUnion = new ServizioUnion();
        /**
        * proviamo a fare le stese cose fatte prima 
        * cosa succede se chiamo un metodo che torna un Result<Persona>
        * in C# potrei dimenticare di gestire il caso di errore
        * o peggio ancora, potrebbe esserci un errore caso di incoerenza dei dati dove 
        *  - il Result è null e success false
        *  - result è valido success true ma ci sono errori nella lista di errori
        *  - ecc
        */
        var commandResultUnion = servizioUnion.EseguiOperazione((new PersonaFisicaU("Mario", "Rossi"), 1));

        // Ora non posso leggere il risultato così       
        // Console.WriteLine($"Operazione eseguita con successo!: {commandResultUnion.Result}");
        // Devo gestire i casi

        var descrizioneRisultato = commandResultUnion.Value switch
        {
            PersonaFisicaU pfu => $"Operazione eseguita con successo!: {pfu.Nome}, {pfu.Cognome}",
            PersonaGiuridicaU pju => $"Operazione eseguita con successo!: {pju.RagioneSociale}",
            Errors errors => $"Operazione non riuscita: {string.Join(", ", errors.DetectedProblems)}",
            #region
            _ => "azzittiamo",
            #endregion
        };
        Console.WriteLine(descrizioneRisultato);

        /**
         * Come gestisco il caso di una chiamata ad un datasource o un servizio che torna una lista di oggetti
         * - cosa vuol dire ilcaso null ?
         * - cosa vuol dire il caso vuoto ?
         * - ci ricordiamo di gestire i due casi?
         */
        var listaPersoneUnion = servizioUnion.DammiPersoneInRange(1, 2);

        var r = listaPersoneUnion.Value switch
        {
            Some<IEnumerable<PersonaUnion>> some => some.Value, // gestisco il risultato
            None => Enumerable.Empty<PersonaUnion>(), // gestisco il caso di mancanza del dato
        };

        /**
         * e se una persona può avere da uno a più recapiti di cui almeno un email principale?
         * 
        var persona = new PersonaFisica("email@example.com");
        var persona = PersonaFisica.Crea("email@example.com");
         //possibile null ref exception
        persona.Recapiti.FirstOrDefault();
         */

    }

    private static void StampaPersona(Option<Persona> persona)
    {
        var descrizione = persona.Value switch
        {
            Some<Persona> some => some.Value.GetDenominazione(),
            None => "Nessuna persona",
            //_ => "Caso non gestito",
        };
        Console.WriteLine(descrizione);
    }
}