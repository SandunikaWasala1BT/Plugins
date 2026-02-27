using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;

namespace Seer365.QualifySurveyJs.UAT.Plugins
{
    public class GenerateBlobFolderPlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetService(typeof(IPluginExecutionContext)) as IPluginExecutionContext;
            var organizationServiceFactory = serviceProvider.GetService(typeof(IOrganizationServiceFactory)) as IOrganizationServiceFactory;
            var service = organizationServiceFactory.CreateOrganizationService(context.UserId);

            try
            {
                if (context.InputParameters.Contains("Target"))
                {
                    if (context.InputParameters["Target"] is Entity target)
                    {
                        var surveyEntity = service.Retrieve("seer_surveys", target.Id, new ColumnSet("seer_surveytemplate, seer_slogan"));
                        if (surveyEntity.Contains("seer_surveytemplate"))
                        {
                            surveyEntity.TryGetAttributeValue<EntityReference>("seer_surveytemplate", out var templateRef);
                            var template = service.Retrieve("seer_surveytemplate", templateRef.Id, new ColumnSet("seer_bloburl"));
                            if (template.Contains("seer_bloburl"))
                            {
                                template.TryGetAttributeValue<string>("seer_bloburl", out var templateFolderBlobUrl);
                                var surveyFolderName = surveyEntity["seer_slogan"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException(ex.Message);
            }
        }
    }
}
