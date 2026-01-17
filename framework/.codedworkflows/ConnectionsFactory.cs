using UiPath.CodedWorkflows;
using System;

namespace sisua_f003_process_test
{
    public class ExcelFactory
    {
        public UiPath.MicrosoftOffice365.Activities.Api.ExcelConnection LARRAIN_VIAL_srvoperpa_larrainvial_com__2 { get; set; }

        public UiPath.MicrosoftOffice365.Activities.Api.ExcelConnection SISUACL_INTERNO_SISUA_CL_NON_PROD___SharePoint { get; set; }

        public ExcelFactory(ICodedWorkflowsServiceContainer resolver)
        {
            LARRAIN_VIAL_srvoperpa_larrainvial_com__2 = new UiPath.MicrosoftOffice365.Activities.Api.ExcelConnection("2466acf9-ed3d-4c52-b015-0dd8261a2d0c", resolver);
            SISUACL_INTERNO_SISUA_CL_NON_PROD___SharePoint = new UiPath.MicrosoftOffice365.Activities.Api.ExcelConnection("cba9a6b5-cd96-43db-9a09-3e7fca8b78fe", resolver);
        }
    }

    public class O365MailFactory
    {
        public UiPath.MicrosoftOffice365.Activities.Api.MailConnection SISUACL_INTERNO_SISUA_CL_NON_PROD_sisuadigital_com { get; set; }

        public UiPath.MicrosoftOffice365.Activities.Api.MailConnection TEST_SISUA_CL_NON_PROD_sisuadigital_com__2 { get; set; }

        public UiPath.MicrosoftOffice365.Activities.Api.MailConnection LARRAIN_VIAL_SISUA_CL_NON_PROD_sisuadigital_com__3 { get; set; }

        public UiPath.MicrosoftOffice365.Activities.Api.MailConnection LARRAIN_VIAL_srvoperpa_larrainvial_com__2 { get; set; }

        public O365MailFactory(ICodedWorkflowsServiceContainer resolver)
        {
            SISUACL_INTERNO_SISUA_CL_NON_PROD_sisuadigital_com = new UiPath.MicrosoftOffice365.Activities.Api.MailConnection("937f6aee-e0ed-4050-9fb1-418d790704d0", resolver);
            TEST_SISUA_CL_NON_PROD_sisuadigital_com__2 = new UiPath.MicrosoftOffice365.Activities.Api.MailConnection("a3c68e89-a331-4b80-bac8-ec860945ab8d", resolver);
            LARRAIN_VIAL_SISUA_CL_NON_PROD_sisuadigital_com__3 = new UiPath.MicrosoftOffice365.Activities.Api.MailConnection("51327d79-1da1-4dd5-b69c-5d1680412c73", resolver);
            LARRAIN_VIAL_srvoperpa_larrainvial_com__2 = new UiPath.MicrosoftOffice365.Activities.Api.MailConnection("a258c252-395f-4b97-a3d9-f693023182ba", resolver);
        }
    }

    public class OneDriveFactory
    {
        public UiPath.MicrosoftOffice365.Activities.Api.OneDriveConnection LARRAIN_VIAL_srvoperpa_larrainvial_com__2 { get; set; }

        public UiPath.MicrosoftOffice365.Activities.Api.OneDriveConnection SISUACL_INTERNO_SISUA_CL_NON_PROD___SharePoint { get; set; }

        public OneDriveFactory(ICodedWorkflowsServiceContainer resolver)
        {
            LARRAIN_VIAL_srvoperpa_larrainvial_com__2 = new UiPath.MicrosoftOffice365.Activities.Api.OneDriveConnection("2466acf9-ed3d-4c52-b015-0dd8261a2d0c", resolver);
            SISUACL_INTERNO_SISUA_CL_NON_PROD___SharePoint = new UiPath.MicrosoftOffice365.Activities.Api.OneDriveConnection("cba9a6b5-cd96-43db-9a09-3e7fca8b78fe", resolver);
        }
    }
}