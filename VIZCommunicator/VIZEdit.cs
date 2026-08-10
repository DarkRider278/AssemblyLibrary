namespace VIZCommunicator
{
    public class VIZEdit:VizCommandsBase
    {
        public string CreateContainer(VIZTreePosition position,string containerid, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            string id = SendCommand2Viz("RENDERER*{0}*TREE CREATE {1} {2}", layer, position, containerid);
            if (id.StartsWith("#"))
                return id;
            return "";
        }

        public string GetContainerIdbyName(string containername, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            string id = SendCommand2Viz("MAIN*LOCATION CONVERT RENDERER*{0}*TREE*${1}", layer, containername);
            if (id.StartsWith("#"))
                return id;
            return "";
        }

        public void SetContainerName(string containerid, string name, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa("RENDERER*{0}*TREE*{1}*NAME SET {2}",layer,containerid,name);
        }

        public void DeleteContainer(string containerid, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa("RENDERER*{0}*TREE*{1} DELETE ALL", layer, containerid);
        }

        public void MoveContainer(string containeridsrc, string containeriddst,
            VIZTreePosition position = VIZTreePosition.RIGHT,VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa("RENDERER*{0}*TREE*{1} MOVE {2} {3}", layer, containeridsrc,containeriddst,position);
        }

        public string CopyContainer(string containeridsrc, string containeriddst,
            VIZTreePosition position = VIZTreePosition.RIGHT, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            string id=SendCommand2Viz("RENDERER*{0}*TREE*{1} COPY {2} {3}", layer, containeridsrc, containeriddst, position);
            if (id.StartsWith("#"))
                return id;
            return "";
        }

        public string GetGeometryId(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            return SendCommand2Viz("RENDERER*{0}*TREE*{1}*GEOM GET", layer, CheckIdorName(container));
        }
        public string GetGeometryType(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            return SendCommand2Viz("RENDERER*{0}*TREE*{1}*GEOM TYPE GET", layer, CheckIdorName(container));
        }

        public string CreateGeometry(string container, string geomtype, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            return SendCommand2Viz("RENDERER*{0}*TREE*{1}*GEOM SET BUILT_IN*GEOM*{2}", layer, CheckIdorName(container),geomtype);
        }

        public void DeleteGeometry(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa("RENDERER*{0}*TREE*{1}*GEOM DELETE", layer, CheckIdorName(container));
        }

        public void SetContainerTransformation(string container, VIZContainerTransformation trans,
            VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa("RENDERER*{0}*TREE*{1}*TRANSFORMATION CREATE {2}", layer, CheckIdorName(container),trans);
        }

        public void CreateMaterial(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            CreateContainerPlugin(container,"MATERIAL",layer);
        }
        public void DeleteMaterial(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            DeleteContainerPlugin(container, "MATERIAL", layer);
        }

        public void CreateContainerPlugin(string container, string plugin, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            switch (plugin.ToUpper())
            {
                case "ALPHA":
                case "AUDIO":
                case "CLIPPER_TARGET":
                case "EXPERT":
                case "EXTRUSION":
                case "INFOTEXT":
                case "GLOW":
                case "HDR":
                case "KEY":
                case "LOOK_AT":
                case "MASK_SOURCE":
                case "MASK_TARGET":
                case "PER_OBJECT_LIGHTING":
                case "PROJECTION_TARGET":
                case "PROJECTOR":
                case "SCRIPT":
                case "SHADOW_CASTER":
                case "SHADOW_RECEIVER":
                case "SUBSCENE":
                case "SYNC_PROPERTIES":
                case "VIDEO_CLIP":
                case "WINDOW_MASK":
                case "PRIORITY":
                    SendCommandNa("RENDERER*{0}*TREE*{1}*{2} SET {2}*{2}", layer, CheckIdorName(container), plugin.ToUpper());
                    break;
                case "TALENT_REFLECTION_PLUGIN":
                case "MAGNIFIER_PLUGIN":
                case "MATERIAL":
                    SendCommandNa("RENDERER*{0}*TREE*{1}*{2} CREATE", layer, CheckIdorName(container), plugin.ToUpper());
                    break;
                default:
                    SendCommandNa("RENDERER*{0}*TREE*{1}*FUNCTION SET BUILT_IN*FUNCTION*{2}", layer, CheckIdorName(container), plugin);
                    break;
            }

        }
        public void DeleteContainerPlugin(string container, string plugin, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            switch (plugin.ToUpper())
            {
                case "ALPHA":
                case "AUDIO":
                case "CLIPPER_TARGET":
                case "EXPERT":
                case "EXTRUSION":
                case "INFOTEXT":
                case "GLOW":
                case "HDR":
                case "KEY":
                case "LOOK_AT":
                case "MASK_SOURCE":
                case "MASK_TARGET":
                case "PER_OBJECT_LIGHTING":
                case "PROJECTION_TARGET":
                case "PROJECTOR":
                case "SCRIPT":
                case "SHADOW_CASTER":
                case "SHADOW_RECEIVER":
                case "SUBSCENE":
                case "SYNC_PROPERTIES":
                case "VIDEO_CLIP":
                case "WINDOW_MASK":
                case "PRIORITY":
                case "TALENT_REFLECTION_PLUGIN":
                case "MAGNIFIER_PLUGIN":
                case "MATERIAL":
                    SendCommandNa("RENDERER*{0}*TREE*{1}*{2} DELETE", layer, CheckIdorName(container), plugin.ToUpper());
                    break;
                default:
                    SendCommandNa("RENDERER*{0}*TREE*{1}*FUNCTION*{2} DELETE", layer, CheckIdorName(container), plugin);
                    break;
            }
        }

        public string ScriptCompile(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa("RENDERER*{0}*TREE*{1}*SCRIPT*PLUGIN COMPILE", layer, CheckIdorName(container));
            return SendCommand2Viz("RENDERER*{0}*TREE*{1}*SCRIPT*PLUGIN COMPILESTATUS", layer,
                CheckIdorName(container));
        }

        public void ScriptStop(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa("RENDERER*{0}*TREE*{1}*SCRIPT*PLUGIN STOP", layer, CheckIdorName(container));
        }

        public string ScriptStatus(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            return SendCommand2Viz("RENDERER*{0}*TREE*{1}*SCRIPT*PLUGIN STATUS", layer, CheckIdorName(container));
        }

        public void ScriptSetCode(string container,string code, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa("RENDERER*{0}*TREE*{1}*SCRIPT*PLUGIN*SOURCE_CODE SET {2}", layer, CheckIdorName(container),code);
        }

        public string ScriptGetCode(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            return SendCommand2Viz("RENDERER*{0}*TREE*{1}*SCRIPT*PLUGIN*SOURCE_CODE GET", layer, CheckIdorName(container));
        }

        public void CreateTexture(string container,VizTextureType type, string nameornumber, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            switch (type)
            {
                case VizTextureType.IMAGE:
                    SendCommandNa("RENDERER*{0}*TREE*{1}*IMAGE SET {2}", layer, CheckIdorName(container), nameornumber);
                    break;
                case VizTextureType.IMAGECHANNEL:
                case VizTextureType.SUPERCHANNEL:
                    break;
                case VizTextureType.VIEWPORT_TILE:
                case VizTextureType.DYNAMIC_SCENE:
                case VizTextureType.DYNAMIC_TEXTURE:
                    SendCommandNa("RENDERER*{0}*TREE*{1}*IMAGE SET BUILT_IN*IMAGE*{2}", layer, CheckIdorName(container), type);
                    break;
                default:
                    SendCommandNa("RENDERER*{0}*TREE*{1}*IMAGE SET BUILT_IN*IMAGE*{2}{3}", layer, CheckIdorName(container), type,nameornumber);
                    break;
            }
        }

        public void DeleteTexture(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa("RENDERER*{0}*TREE*{1}*TEXTURE DELETE", layer, CheckIdorName(container));
        }

        public void CreateDVE(VizTextureType type, int number,int index, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            switch (type)
            {
                case VizTextureType.IMAGE:
                case VizTextureType.AUX:
                case VizTextureType.VIEWPORT_TILE:
                case VizTextureType.DYNAMIC_SCENE:
                case VizTextureType.DYNAMIC_TEXTURE:
                    break;
                default:
                    SendCommandNa("RENDERER*{0}*MEDIA_ASSETS*DVE ADD \"{1}{2}\" {3} BEFORE",layer,type,number,index);
                    break;
            }
        }
    }
}
