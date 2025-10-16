using ArcGIS.Core.CIM;
using ArcGIS.Core.Data;
using ArcGIS.Core.Geometry;
using ArcGIS.Desktop.Catalog;
using ArcGIS.Desktop.Core;
using ArcGIS.Desktop.Editing;
using ArcGIS.Desktop.Extensions;
using ArcGIS.Desktop.Framework;
using ArcGIS.Desktop.Framework.Contracts;
using ArcGIS.Desktop.Framework.Dialogs;
using ArcGIS.Desktop.Framework.Threading.Tasks;
using ArcGIS.Desktop.KnowledgeGraph;
using ArcGIS.Desktop.Layouts;
using ArcGIS.Desktop.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PACRIGIS.UI.DockPanes
{
    internal class PanelPACRISDockPaneViewModel : DockPane
    {
        private const string _dockPaneID = "PACRIGIS_UI_DockPanes_PanelPACRISDockPane";

        // Constructor protegido: el framework de ArcGIS Pro se encarga de crear esta instancia.
        protected PanelPACRISDockPaneViewModel()
        {
            
        }

        /// <summary>
        /// Método estático que muestra el panel si está cerrado.
        /// </summary>
        internal static void Show()
        {
            DockPane pane = FrameworkApplication.DockPaneManager.Find(_dockPaneID);
            if (pane == null)
                return;

            pane.Activate();
        }
    }
}