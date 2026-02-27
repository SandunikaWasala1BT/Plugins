using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;

namespace Seer365.QualifySurveyJs.UAT.Plugins
{
    public class SetNameOnSurveyFontStyleCreationPlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetService(typeof(IPluginExecutionContext)) as IPluginExecutionContext;
            var organizationServiceFactory = serviceProvider.GetService(typeof(IOrganizationServiceFactory)) as IOrganizationServiceFactory;
            var service = organizationServiceFactory.CreateOrganizationService(context.UserId);

            try
            {
                var newEntity = context.InputParameters["Target"] as Entity;
                if (!newEntity.Contains("seer_qualifyfontmaster") || !newEntity.Contains("seer_survey"))
                {
                    throw new InvalidPluginExecutionException("Invalid aurguments");
                }
                var surveyRef = newEntity["seer_survey"] as EntityReference;
                var qualifyFontMasterRef = newEntity["seer_qualifyfontmaster"] as EntityReference;

                var survey = service.Retrieve("seer_surveys", surveyRef.Id, new ColumnSet("seer_name"));
                var fontMaster = service.Retrieve("seer_qualifyfontmaster", qualifyFontMasterRef.Id, new ColumnSet("seer_name"));

                newEntity["seer_name"] = $"{survey["seer_name"]} - {fontMaster["seer_name"]}";

            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException(ex.Message);
            }
        }
    }
}
