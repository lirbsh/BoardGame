using BoardGame.ModelsLogic;

namespace BoardGame.ViewModels
{
    internal class MainPageVM(Grid grdBoard, double width)
    {
        private readonly Game game = new (grdBoard, width);
         
    }
    
}
