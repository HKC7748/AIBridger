using Autodesk.AutoCAD.ApplicationServices;
using CadBridger.Core.CommandManager;
using CadBridger.Tool.Bridge.Beam.Tbeam;
using CadBridger.Tool.Bridge.Pier.ColumnPier;
using CadBridger.Tool.Loger;
using CadBridger.Tool.Tool;

namespace CadBridger.Tool.CommandManager
{
    public class CadCommandManagerHandler : ICommandManagerHandler
    {
        public void AddColumnPierCommand(Document document)
        {
            try
            {
                LogerTool.Log("[AddColumnPierCommand]添加柱式墩");
                if (document == null)
                {
                    LogerTool.Log("[AddColumnPierCommand]文档为空，添加失败");
                    return;
                }
                ColumnPierTool.AddColumnPierCommand(document);
            }
            catch (Exception exception)
            {
                LogerTool.Log("[AddColumnPierCommand]添加失败: " + exception.GetDetail());
            }
        }

        public void AddTbeamCommand(Document document)
        {
            try
            {
                LogerTool.Log("[AddTbeamCommand]添加桥墩");
                if (document == null)
                {
                    LogerTool.Log("[AddTbeamCommand]文档为空，添加失败");
                    return;
                }
                TbeamTool.AddTbeamCommand(document);
            }
            catch (Exception exception)
            {
                LogerTool.Log("[AddTbeamCommand]添加失败: " + exception.GetDetail());
            }
        }
    }
}