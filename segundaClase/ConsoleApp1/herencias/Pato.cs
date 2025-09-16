using System;




class Pato : Animal, interfaceVolar
{
    public override string Dormir()
    {
        return "Dormir pato";
    }

    
    public string Volar()
    {
        return "El pato está volando";
    }

}