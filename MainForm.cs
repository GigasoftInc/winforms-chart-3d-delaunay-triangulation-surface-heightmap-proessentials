using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Gigasoft.ProEssentials;
using Gigasoft.ProEssentials.Enums;

namespace DelaunayHeightmap
{
    /// <summary>
    /// ProEssentials WinForms 3D Delaunay Heightmap from Point Cloud  (.NET 8)
    ///
    /// Code-built WinForms port. Reads 70 scattered XYZ points from
    /// DelaunaySample.txt and renders a Delaunay-triangulated 3D surface with
    /// contour coloring and per-point 3D annotations.
    ///
    /// PORT NOTES (only host pieces changed; the data loader and the entire
    /// Pe3do configuration are IDENTICAL to the WPF code-behind):
    ///   - MessageBox / MessageBoxButton.OK -> WinForms MessageBox / MessageBoxButtons.OK
    ///   - Application.Current.Shutdown()    -> Application.Exit()
    ///   - System.Windows.Media.Color        -> System.Drawing.Color
    ///   - Pe3doWpf control                  -> Pe3do
    /// </summary>
    public class MainForm : Form
    {
        private Pe3do Pe3do1;

        public MainForm()
        {
            Pe3do1 = new Pe3do();
            Pe3do1.Dock = DockStyle.Fill;
            Controls.Add(Pe3do1);

            Text = "ProEssentials — WinForms 3D Delaunay Heightmap from Point Cloud";
            ClientSize = new Size(1200, 900);
            MinimumSize = new Size(800, 500);
            StartPosition = FormStartPosition.CenterScreen;

            this.Load += MainForm_Load;
            this.FormClosing += MainForm_FormClosing;
        }

        // -----------------------------------------------------------------------
        // MainForm_Load — chart initialization (WinForms Form.Load)
        // -----------------------------------------------------------------------
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Step 1 — Enable Delaunay3D and set plotting method
            Pe3do1.PePlot.Option.Delaunay3D = true;
            Pe3do1.PePlot.Method = ThreeDGraphPlottingMethod.Four; // Surface With Contour

            // Step 2 — Declare data dimensions
            Pe3do1.PeData.Subsets = 1;
            Pe3do1.PeData.Points  = 70;

            // Step 3 — Load DelaunaySample.txt (pure C# — IDENTICAL to WPF)
            int nPointCount = 0;

            string[] fileArray = { "", "" };
            try
            {
                fileArray = File.ReadAllLines("DelaunaySample.txt");
            }
            catch
            {
                MessageBox.Show(
                    "DelaunaySample.txt not found.\n\nMake sure DelaunaySample.txt is in the same folder as the executable.",
                    "File Not Found", MessageBoxButtons.OK);
                Application.Exit();
                return;
            }

            for (int i = 0; i < fileArray.Length; i++)
            {
                string line = fileArray[i];
                if (line.Length < 3) continue;

                var columns = line.Split(' ');
                float fX = float.Parse(columns[0], CultureInfo.InvariantCulture.NumberFormat);
                float fZ = float.Parse(columns[1], CultureInfo.InvariantCulture.NumberFormat); // col 2 → Z
                float fY = float.Parse(columns[2], CultureInfo.InvariantCulture.NumberFormat); // col 3 → Y (height)

                Pe3do1.PeData.X[0, nPointCount] = fX;
                Pe3do1.PeData.Y[0, nPointCount] = fY;
                Pe3do1.PeData.Z[0, nPointCount] = fZ;

                Pe3do1.PeAnnotation.Graph.X[nPointCount]     = fX;
                Pe3do1.PeAnnotation.Graph.Y[nPointCount]     = fY;
                Pe3do1.PeAnnotation.Graph.Z[nPointCount]     = fZ;
                Pe3do1.PeAnnotation.Graph.Type[nPointCount]  = (int)GraphAnnotationType.SmallDotSolid;
                Pe3do1.PeAnnotation.Graph.Color[nPointCount] = Color.FromArgb(255, 0, 0, 0);
                Pe3do1.PeAnnotation.Graph.Text[nPointCount]  = string.Format("{0:##0.0}", fY);

                nPointCount++;
            }

            // Step 4 — Null data values and axis padding
            Pe3do1.PeData.NullDataValueX = -9999;
            Pe3do1.PeData.NullDataValue  = -9999;
            Pe3do1.PeData.NullDataValueZ = -9999;

            Pe3do1.PeGrid.Configure.AutoPadBeyondZeroX = true;
            Pe3do1.PeConfigure.ImageAdjustLeft         = 100;

            // Step 5 — Titles
            Pe3do1.PeString.MainTitle         = "Hand Held Sound Meter Readings [dBA]";
            Pe3do1.PeString.SubTitle          = "CVHF 1300.31 Impeller Diameter: LTO 40214, DGI=6";
            Pe3do1.PeString.MultiSubTitles[0] = "|Contour of DRS Attribute = [1339]|";

            Pe3do1.PeFont.MainTitle.Font = "Arial";
            Pe3do1.PeFont.SubTitle.Font  = "Arial";

            Pe3do1.PeString.YAxisLabel = "PC";
            Pe3do1.PeString.XAxisLabel = "Q/N";

            // Step 6 — Manual contour range
            Pe3do1.PePlot.Option.ManualContourScaleControl = ManualScaleControl.MinMax;
            Pe3do1.PePlot.Option.ManualContourMin          = 80.0F;
            Pe3do1.PePlot.Option.ManualContourMax          = 102.0F;

            // Step 7 — Custom contour color array
            Pe3do1.PeColor.ContourColors.Clear(6);
            Pe3do1.PeColor.ContourColors[0] = Color.FromArgb(255, 0,   0,   255); // blue
            Pe3do1.PeColor.ContourColors[1] = Color.FromArgb(255, 17,  211, 214); // cyan
            Pe3do1.PeColor.ContourColors[2] = Color.FromArgb(255, 0,   255, 0);   // green
            Pe3do1.PeColor.ContourColors[3] = Color.FromArgb(255, 255, 255, 0);   // yellow
            Pe3do1.PeColor.ContourColors[4] = Color.FromArgb(255, 245, 181, 5);   // orange
            Pe3do1.PeColor.ContourColors[5] = Color.FromArgb(255, 255, 0,   0);   // red

            Pe3do1.PeColor.ContourColorBlends = 4;
            Pe3do1.PeColor.ContourColorAlpha  = 225;
            Pe3do1.PeColor.ContourColorSet    = ContourColorSet.ContourColors;

            // Step 8 — Axis padding and legend
            Pe3do1.PeGrid.Configure.AutoMinMaxPadding = 1;

            Pe3do1.PeLegend.Location                   = LegendLocation.Right;
            Pe3do1.PeLegend.Show                       = true;
            Pe3do1.PeUserInterface.Menu.LegendLocation = MenuControl.Show;
            Pe3do1.PeLegend.ContourStyle               = true;
            Pe3do1.PeLegend.ContourLegendPrecision     = ContourLegendPrecision.ZeroDecimals;

            // Step 9 — Bottom contour projection
            Pe3do1.PePlot.Option.ShowContour = ShowContour.BottomColors;

            // Step 10 — Theme, fonts, rendering engine
            Pe3do1.PeConfigure.RenderEngine   = RenderEngine.Direct3D;
            Pe3do1.PeColor.BitmapGradientMode = true;
            Pe3do1.PeColor.QuickStyle         = QuickStyle.LightNoBorder;

            Pe3do1.PeFont.Fixed          = true;
            Pe3do1.PeFont.FontSize       = Gigasoft.ProEssentials.Enums.FontSize.Medium;
            Pe3do1.PeFont.SizeGlobalCntl = 1.1F;
            Pe3do1.PeConfigure.TextShadows = TextShadows.BoldText;
            Pe3do1.PeFont.Label.Bold     = true;

            Pe3do1.PeData.Precision = DataPrecision.TwoDecimals;

            // Step 11 — Surface colors
            Pe3do1.PeColor.SubsetColors[(int)(SurfaceColors.WireFrame)]    = Color.FromArgb(255, 198, 0,   0);
            Pe3do1.PeColor.SubsetColors[(int)(SurfaceColors.SolidSurface)] = Color.FromArgb(255, 0,   148, 90);

            // Step 12 — Image padding
            Pe3do1.PeConfigure.ImageAdjustLeft   = 100;
            Pe3do1.PeConfigure.ImageAdjustRight  = 100;
            Pe3do1.PeConfigure.ImageAdjustBottom = 100;

            // Step 13 — Performance and interaction
            Pe3do1.PeConfigure.PrepareImages       = true;
            Pe3do1.PeConfigure.CacheBmp            = true;
            Pe3do1.PeUserInterface.Allow.FocalRect = false;

            // Step 14 — 3D camera and viewport
            Pe3do1.PePlot.Option.DxFitControlShape = false;
            Pe3do1.PeGrid.Option.GridAspectY       = .5F;

            Pe3do1.PePlot.Option.DxZoom                       = .3F;
            Pe3do1.PeUserInterface.Scrollbar.ViewingHeight    = 26;
            Pe3do1.PeUserInterface.Scrollbar.DegreeOfRotation = 180;

            Pe3do1.PePlot.Option.DxZoomMax           = 3F;
            Pe3do1.PePlot.Option.DxZoomMin           = -.20F;
            Pe3do1.PePlot.Option.DxViewportPanFactor = 2.0F;
            Pe3do1.PeUserInterface.Scrollbar.MouseWheelZoomFactor = 3.75F;

            // Step 15 — Lighting
            Pe3do1.PeFunction.SetLight(0, -9.0F, -3.2F, 1.0F);
            Pe3do1.PePlot.Option.LightStrength = .35F;

            // Step 16 — DegreePrompting
            Pe3do1.PePlot.Option.DegreePrompting = true;

            // Step 17 — Cursor and hotspot
            Pe3do1.PeUserInterface.Cursor.PromptTracking       = true;
            Pe3do1.PeUserInterface.Cursor.PromptStyle          = CursorPromptStyle.YValue;
            Pe3do1.PeUserInterface.Cursor.TrackingTooltipTitle = "dBA";
            Pe3do1.PeUserInterface.Cursor.PromptLocation       = CursorPromptLocation.ToolTip;
            Pe3do1.PeUserInterface.Cursor.HighlightColor       = Color.FromArgb(255, 255, 0, 0);
            Pe3do1.PeUserInterface.HotSpot.Data                = true;

            // Step 18 — Context menu configuration
            Pe3do1.PeUserInterface.Menu.DataShadow              = MenuControl.Show;
            Pe3do1.PeUserInterface.Menu.ShowWireFrame           = MenuControl.Hide;
            Pe3do1.PeUserInterface.Menu.AnnotationControl       = true;
            Pe3do1.PeUserInterface.Menu.ShowAnnotationText      = MenuControl.Show;
            Pe3do1.PeUserInterface.Menu.AnnotationTextFixedSize = MenuControl.Show;

            // Step 19 — Smooth rotation and drag
            Pe3do1.PeUserInterface.Scrollbar.ScrollSmoothness        = 2;
            Pe3do1.PeUserInterface.Scrollbar.MouseWheelZoomSmoothness = 2;
            Pe3do1.PeUserInterface.Scrollbar.PinchZoomSmoothness      = 2;
            Pe3do1.PeUserInterface.Scrollbar.MouseDraggingX           = true;
            Pe3do1.PeUserInterface.Scrollbar.MouseDraggingY           = true;

            // Step 20 — 3D graph annotation display settings
            Pe3do1.PeAnnotation.Graph.LeftJustificationOutside = true;
            Pe3do1.PeAnnotation.Graph.SymbolObstacles          = true;
            Pe3do1.PeFont.GraphAnnotationTextSize              = 90;
            Pe3do1.PeUserInterface.HotSpot.GraphAnnotation     = true;
            Pe3do1.PePlot.Option.DxSphereComplexity            = 12;
            Pe3do1.PeAnnotation.Graph.SizeCntl                 = 1.2f;
            Pe3do1.PeAnnotation.Graph.AnnotationTextFixedSize  = true;
            Pe3do1.PeAnnotation.Show                           = true;
            Pe3do1.PeAnnotation.Graph.Show                     = true;

            // Step 21 — Initial camera ViewingAt point
            float vx = (float)Pe3do1.PeAnnotation.Graph.X[0];
            float vy = (float)Pe3do1.PeAnnotation.Graph.Y[0];
            float vz = (float)Pe3do1.PeAnnotation.Graph.Z[0];
            Pe3do1.PeFunction.SetViewingAt(vx, vy, vz);

            // Step 22 — Finalization (Pe3do-specific sequence)
            Pe3do1.PeFunction.Force3dxVerticeRebuild      = true;
            Pe3do1.PeFunction.Force3dxAnnotVerticeRebuild = true;

            Pe3do1.PeFunction.ReinitializeResetImage();
            Pe3do1.Invalidate();
            Pe3do1.Refresh();
        }

        // WPF Window.Closing -> WinForms FormClosing
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
    }
}
