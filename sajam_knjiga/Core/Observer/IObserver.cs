
namespace Core.Observer
{
    //Ugovor za posmatraca: ko hoce da bude obavesten o promenama mora imati Update()
    public interface IObserver
    {
        //Poziva se kad se podaci promene
        void Update();
    }
}
