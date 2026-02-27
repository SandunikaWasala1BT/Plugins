using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Text.RegularExpressions;

namespace Seer365.QualifySurveyJs.UAT.Plugins
{
    public class LoadJsonOnSurveyCreatePlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetService(typeof(IPluginExecutionContext)) as IPluginExecutionContext;
            var organizationServiceFactory = serviceProvider.GetService(typeof(IOrganizationServiceFactory)) as IOrganizationServiceFactory;
            var service = organizationServiceFactory.CreateOrganizationService(context.UserId);

            try
            {
                var newSurvey = context.InputParameters["Target"] as Entity;

                if (!newSurvey.Contains("seer_surveytemplate") || !newSurvey.Contains("seer_surveyidentifier"))
                {
                    return;
                }
                var templateRef = newSurvey["seer_surveytemplate"] as EntityReference;
                var template = service.Retrieve("seer_surveytemplate", templateRef.Id, new ColumnSet("seer_json"));
                if (!template.Contains("seer_json"))
                {
                    return;
                }
                var surveyJson = template["seer_json"] as string;
                var surveyidentifier = newSurvey["seer_surveyidentifier"] as string;
                // Update image references
                string pattern = @"/partner-templates/[^/]+/Images/([^""'\s]+)";
                string replacement = $"/userfunctions/{surveyidentifier}/Images/$1";
                string result = Regex.Replace(surveyJson, pattern, replacement);
                newSurvey["seer_json"] = result;
            }
            catch (Exception ex) {
                throw new InvalidPluginExecutionException(ex.Message);
            }
        }
    }
}
