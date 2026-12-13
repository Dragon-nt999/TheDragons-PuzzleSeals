using System.Threading.Tasks;
namespace TheDragonsPuzzleSeals.Features.Map
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}

