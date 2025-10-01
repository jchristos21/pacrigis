using ArcGIS.Core.CIM;
using ArcGIS.Core.Data;
using ArcGIS.Core.Geometry;
using ArcGIS.Desktop.Catalog;
using ArcGIS.Desktop.Core;
using ArcGIS.Desktop.Editing;
using ArcGIS.Desktop.Extensions;
using ArcGIS.Desktop.Framework;
using ArcGIS.Desktop.Framework.Contracts;
using ArcGIS.Desktop.Framework.Threading.Tasks;
using ArcGIS.Desktop.KnowledgeGraph;
using ArcGIS.Desktop.Layouts;
using ArcGIS.Desktop.Mapping;
using PACRIGIS.UI.Formularios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

using ArcGIS.Desktop.Framework.Dialogs;

namespace PACRIGIS.UI.Ribbon;

internal class BtnRegistrarProyecto : Button
{
    public static string Content { get; internal set; }

    protected override void OnClick()
    {
        ProyectoWindow win = new ProyectoWindow();
        win.Owner = System.Windows.Application.Current.MainWindow;
        win.ShowDialog();
        //System.Windows.MessageBox.Show("Boton registrar Proyecto ejecutado.");


    }
}
