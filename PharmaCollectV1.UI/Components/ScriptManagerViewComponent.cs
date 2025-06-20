using Microsoft.AspNetCore.Mvc;
using PharmaCollectV1.UI.Services;

namespace PharmaCollectV1.UI.Components
{
    public class ScriptManagerViewComponent : ViewComponent
    {
        private readonly IScriptManagerService _scriptManager;

        public ScriptManagerViewComponent(IScriptManagerService scriptManager)
        {
            _scriptManager = scriptManager;
        }

        public IViewComponentResult Invoke()
        {
            var scripts = _scriptManager.GetAllScripts();
            return Content(scripts);
        }
    }
} 