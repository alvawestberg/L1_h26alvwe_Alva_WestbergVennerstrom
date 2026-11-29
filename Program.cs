//Skapar variabler som används för att spara temperatur, vindhastighet, beräknat resultat och vald enhet
double temperatur = 0;
double vindhastighet = 0;
double wct = 0;
string enhet;

//Styr om programmet ska fortsätta köras eller avslutas.
bool programmetKör = true;

//Upprepar menyn så att användaren kan göra fler beräknaingar.
while(programmetKör)
{
    Console.WriteLine("WIND CHILL CALCULATOR");
    Console.WriteLine("1. Beräkna Wind Chill");
    Console.WriteLine("2. Avsluta");
    Console.Write("Ditt val: ");

    //Läser in användarens menyval
    string val = Console.ReadLine()?.Trim() ?? "";
    Console.WriteLine("Du skrev in menyval: [" + val + "]");

    switch (val)
    {
        //Startar beräkningen av Wind Chill.
        case "1":
            Console.WriteLine("Du har valt att beräkna Wind Chill.");

            //Kontrollerar att användaren inmatningar är giltiga.
            bool giltigTemperatur = false;
            bool giltigVindhastighet = false;
            bool giltigEnhet = false;

            //Läser in temperaturen som användaren skrivit in
            Console.Write("Ange utetemperatur i Celsius: ");

            //Fortsätter fråga tills användaren skriver in ett giltigt tal.
            while (!giltigTemperatur)
            {
                if (double.TryParse(Console.ReadLine(), out temperatur))
                {
                    Console.WriteLine("Du skrev in: " + temperatur);
                    giltigTemperatur = true;
                }
                else
                {
                    Console.WriteLine("Felaktig temperatur! Ange en siffra.");
                    Console.Write("Försök igen: ");
                }
            }

            //Läser in vindhastigheten som användaren skrivit in
            Console.Write("Ange vindhastighet: ");

            //Kontrollerar att vindhastigheten är ett giltigt och positivt tal eller noll.
            while (!giltigVindhastighet)
            {
                if (double.TryParse(Console.ReadLine(), out vindhastighet))
                {
                    if (vindhastighet >= 0)
                    {
                        Console.WriteLine("Du skrev in: " + vindhastighet);
                        giltigVindhastighet = true;
                    }
                    else
                    {
                        Console.WriteLine("Vindhastigheten kan inte vara negativ!");
                        Console.Write("Försök igen: ");
                    }
                }
                else
                {
                    Console.WriteLine("Felaktig vindhastighet! Ange en siffra.");
                    Console.Write("Försök igen: ");
                }
            }
            //Användaren väljer vindhastighetens enhet
            Console.Write("Ange enhet (km/h eller m/s): ");
            enhet = Console.ReadLine()?.Trim() ?? "";

            //Kontrollerar enheten och omvandlar m/s till km/
            while (!giltigEnhet)
            {
                if (enhet == "m/s")
                {
                    vindhastighet = vindhastighet * 3.6;
                    giltigEnhet = true;
                }
                else if (enhet == "km/h")
                {
                    Console.WriteLine("Du har valt km/h.");
                    giltigEnhet = true;
                }
                else
                {
                    Console.WriteLine("Ogiltig enhet! Ange km/h eller m/s.");
                    Console.Write("Försök igen: ");
                    enhet = Console.ReadLine()?.Trim() ?? "";
                }
            }

            //Beräknar Wind Chill enligt formeln
            if (giltigEnhet && giltigTemperatur && giltigVindhastighet)
            {
                wct = 13.12 + 0.6215 * temperatur
                  - 11.37 * Math.Pow(vindhastighet, 0.16)
                  + 0.3965 * temperatur * Math.Pow(vindhastighet, 0.16);

                //Visar resultatet med en decimal
                Console.WriteLine("Wind chill-faktorn är " + wct.ToString("F1") + " grader.");

                //Klassificerar resultatet utifrån hur kallt det känns.
                if(wct > -25)
                {
                    Console.WriteLine("Klassificering: Kallt");
                }
                else if (wct >= -35)
                {
                    Console.WriteLine("Klassificering: Mycket kallt");
                }
                else if (wct >= -60)
                {
                    Console.WriteLine("Klassificering: Risk för frostskada");
                }
                else
                {
                    Console.WriteLine("Klassificering: Stor risk för frostskada");
                }
            }

            break;

        //Avslutar programmet när användaren väljer alt 2.
        case "2":
            Console.WriteLine("Programmet avslutas. Hejdå!");
            programmetKör = false;
            break;

        //Hanterar menyval som inte finns.
        default:
            Console.WriteLine("Ogiltigt val! Var vänlig att försöka igen.");
            break;
    }
}
