using ArcGIS.Desktop.Framework;
using ArcGIS.Desktop.Framework.Contracts;
using PACRIGIS.UI.Formularios;

using ArcGIS.Desktop.Framework.Dialogs;



namespace PACRIGIS.UI.Ribbon
{
    internal class ShowProWindow1 : Button
    {
        private ProyectoWindow _prowindow1 = null;

        protected override void OnClick()
        {
            //already open?
            if (_prowindow1 != null)
                return;
            _prowindow1 = new ProyectoWindow();
            _prowindow1.Owner = FrameworkApplication.Current.MainWindow;
            _prowindow1.Closed += (o, e) => { _prowindow1 = null; };
            _prowindow1.Show();
            //uncomment for modal
            //_prowindow1.ShowDialog();
        }
    }
}
