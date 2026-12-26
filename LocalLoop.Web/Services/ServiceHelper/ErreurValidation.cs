namespace LocalLoop.Web.Services.ServiceHelper;

public class ErreurValidation
{
    public string Champ { get; }
    public string Message { get; }

    public ErreurValidation(string champ, string message)
    {
        Champ = champ;
        Message = message;
    }
}
