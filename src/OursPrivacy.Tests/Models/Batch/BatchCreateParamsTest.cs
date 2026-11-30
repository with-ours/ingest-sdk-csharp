using System;
using System.Collections.Generic;
using System.Text.Json;
using OursPrivacy.Core;
using OursPrivacy.Models.Batch;

namespace OursPrivacy.Tests.Models.Batch;

public class BatchCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BatchCreateParams
        {
            Token = "P",
            Events =
            [
                new()
                {
                    DistinctID = "P",
                    EventValue = "P",
                    DefaultProperties = new()
                    {
                        _EfTransactionID = "_ef_transaction_id",
                        ActiveDuration = 0,
                        AdID = "ad_id",
                        AdTouchAdID = "ad_touch_ad_id",
                        AdTouchAdsetID = "ad_touch_adset_id",
                        AdTouchCampaignID = "ad_touch_campaign_id",
                        AdTouchPlatform = "ad_touch_platform",
                        AdTouchSource = "ad_touch_source",
                        Adct = "adct",
                        AdmitadUid = "admitad_uid",
                        AdsetID = "adset_id",
                        AffiliatlyV3 = "affiliatly_v3",
                        Alart = "alart",
                        Aleid = "aleid",
                        Axwrt = "axwrt",
                        BasisCid = "basis_cid",
                        BeeswaxAuctionID = "beeswax_auction_id",
                        BrowserLanguage = "browser_language",
                        BrowserName = "browser_name",
                        BrowserVersion = "browser_version",
                        CampaignID = "campaign_id",
                        Clickid = "clickid",
                        Clid = "clid",
                        CpuArchitecture = "cpu_architecture",
                        CurrentUrl = "current_url",
                        Dclid = "dclid",
                        DeviceModel = "device_model",
                        DeviceType = "device_type",
                        DeviceVendor = "device_vendor",
                        Duration = 0,
                        Encoding = "encoding",
                        EngineName = "engine_name",
                        EngineVersion = "engine_version",
                        Epik = "epik",
                        Fbc = "fbc",
                        Fbclid = "fbclid",
                        Fbp = "fbp",
                        Fv = true,
                        GadCampaignid = "gad_campaignid",
                        GadSource = "gad_source",
                        Gbraid = "gbraid",
                        GcRefID = "gc_ref_id",
                        Gclid = "gclid",
                        Graid = "graid",
                        Grclid = "grclid",
                        Host = "host",
                        Iframe = true,
                        ImRef = "im_ref",
                        IP = "ip",
                        Irclickid = "irclickid",
                        IsBot = "string",
                        KatalysOfferID = "katalys_offer_id",
                        KatalysPublisherID = "katalys_publisher_id",
                        KatalysTransactionID = "katalys_transaction_id",
                        LiFatID = "li_fat_id",
                        Msclkid = "msclkid",
                        Ndclid = "ndclid",
                        NewS = true,
                        ObClickID = "ob_click_id",
                        Oppref = "oppref",
                        OsName = "os_name",
                        OsVersion = "os_version",
                        OursAd = "ours_ad",
                        PageHash = 0,
                        Pathname = "pathname",
                        Qclid = "qclid",
                        RdtCid = "rdt_cid",
                        ReceivedAt = "received_at",
                        Referrer = "referrer",
                        ReferringDomain = "referring_domain",
                        RenshuUid = "renshu_uid",
                        Sacid = "sacid",
                        Sccid = "sccid",
                        ScreenHeight = 0,
                        ScreenWidth = 0,
                        SessionCount = 0,
                        Sid = "sid",
                        Sr = "sr",
                        Title = "title",
                        Ttclid = "ttclid",
                        TtdImpressionID = "ttd_impression_id",
                        Twclid = "twclid",
                        Uafvl = "uafvl",
                        UserAgent = "user_agent",
                        UtmCampaign = "utm_campaign",
                        UtmContent = "utm_content",
                        UtmID = "utm_id",
                        UtmMedium = "utm_medium",
                        UtmName = "utm_name",
                        UtmSource = "utm_source",
                        UtmTerm = "utm_term",
                        Version = "version",
                        ViantClickID = "viant_click_id",
                        ViantImpressionID = "viant_impression_id",
                        Wbraid = "wbraid",
                        Webview = true,
                        Ylpcid = "ylpcid",
                    },
                    Email = "P",
                    EventProperties = new Dictionary<string, EventProperty?>()
                    {
                        { "foo", "string" },
                    },
                    ExternalID = "P",
                    IdentityContext = new() { IP = "ip", UserAgent = "userAgent" },
                    Time = 0,
                    UserID = "P",
                    UserProperties = new()
                    {
                        _EfTransactionID = "_ef_transaction_id",
                        AdID = "ad_id",
                        Adct = "adct",
                        AdmitadUid = "admitad_uid",
                        AdsetID = "adset_id",
                        AffiliatlyV3 = "affiliatly_v3",
                        Alart = "alart",
                        Aleid = "aleid",
                        Axwrt = "axwrt",
                        BasisCid = "basis_cid",
                        BeeswaxAuctionID = "beeswax_auction_id",
                        CampaignID = "campaign_id",
                        City = "city",
                        Clickid = "clickid",
                        Clid = "clid",
                        CompanyName = "company_name",
                        Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
                        Country = "country",
                        CustomProperties = new Dictionary<string, CustomProperty?>()
                        {
                            { "foo", "string" },
                        },
                        DateOfBirth = "date_of_birth",
                        Dclid = "dclid",
                        Email = "email",
                        Epik = "epik",
                        ExternalID = "external_id",
                        Fbc = "fbc",
                        Fbclid = "fbclid",
                        Fbp = "fbp",
                        FirstName = "first_name",
                        GadSource = "gad_source",
                        Gbraid = "gbraid",
                        GcRefID = "gc_ref_id",
                        Gclid = "gclid",
                        Gender = "gender",
                        Graid = "graid",
                        Grclid = "grclid",
                        ImRef = "im_ref",
                        IP = "ip",
                        Irclickid = "irclickid",
                        IsBot = "string",
                        JobTitle = "job_title",
                        KatalysOfferID = "katalys_offer_id",
                        KatalysPublisherID = "katalys_publisher_id",
                        KatalysTransactionID = "katalys_transaction_id",
                        LastName = "last_name",
                        LiFatID = "li_fat_id",
                        Msclkid = "msclkid",
                        Ndclid = "ndclid",
                        ObClickID = "ob_click_id",
                        Oppref = "oppref",
                        PhoneNumber = "string",
                        Qclid = "qclid",
                        RdtCid = "rdt_cid",
                        Referrer = "referrer",
                        ReferringDomain = "referring_domain",
                        RenshuUid = "renshu_uid",
                        Sacid = "sacid",
                        Sccid = "sccid",
                        Sid = "sid",
                        State = "state",
                        Ttclid = "ttclid",
                        TtdImpressionID = "ttd_impression_id",
                        Twclid = "twclid",
                        UserAgent = "user_agent",
                        UserAgentFullList = "user_agent_full_list",
                        UtmCampaign = "utm_campaign",
                        UtmContent = "utm_content",
                        UtmMedium = "utm_medium",
                        UtmName = "utm_name",
                        UtmSource = "utm_source",
                        UtmTerm = "utm_term",
                        ViantClickID = "viant_click_id",
                        ViantImpressionID = "viant_impression_id",
                        Wbraid = "wbraid",
                        Ylpcid = "ylpcid",
                        Zip = "string",
                    },
                    VisitorID = "P",
                },
            ],
        };

        string expectedToken = "P";
        List<Event> expectedEvents =
        [
            new()
            {
                DistinctID = "P",
                EventValue = "P",
                DefaultProperties = new()
                {
                    _EfTransactionID = "_ef_transaction_id",
                    ActiveDuration = 0,
                    AdID = "ad_id",
                    AdTouchAdID = "ad_touch_ad_id",
                    AdTouchAdsetID = "ad_touch_adset_id",
                    AdTouchCampaignID = "ad_touch_campaign_id",
                    AdTouchPlatform = "ad_touch_platform",
                    AdTouchSource = "ad_touch_source",
                    Adct = "adct",
                    AdmitadUid = "admitad_uid",
                    AdsetID = "adset_id",
                    AffiliatlyV3 = "affiliatly_v3",
                    Alart = "alart",
                    Aleid = "aleid",
                    Axwrt = "axwrt",
                    BasisCid = "basis_cid",
                    BeeswaxAuctionID = "beeswax_auction_id",
                    BrowserLanguage = "browser_language",
                    BrowserName = "browser_name",
                    BrowserVersion = "browser_version",
                    CampaignID = "campaign_id",
                    Clickid = "clickid",
                    Clid = "clid",
                    CpuArchitecture = "cpu_architecture",
                    CurrentUrl = "current_url",
                    Dclid = "dclid",
                    DeviceModel = "device_model",
                    DeviceType = "device_type",
                    DeviceVendor = "device_vendor",
                    Duration = 0,
                    Encoding = "encoding",
                    EngineName = "engine_name",
                    EngineVersion = "engine_version",
                    Epik = "epik",
                    Fbc = "fbc",
                    Fbclid = "fbclid",
                    Fbp = "fbp",
                    Fv = true,
                    GadCampaignid = "gad_campaignid",
                    GadSource = "gad_source",
                    Gbraid = "gbraid",
                    GcRefID = "gc_ref_id",
                    Gclid = "gclid",
                    Graid = "graid",
                    Grclid = "grclid",
                    Host = "host",
                    Iframe = true,
                    ImRef = "im_ref",
                    IP = "ip",
                    Irclickid = "irclickid",
                    IsBot = "string",
                    KatalysOfferID = "katalys_offer_id",
                    KatalysPublisherID = "katalys_publisher_id",
                    KatalysTransactionID = "katalys_transaction_id",
                    LiFatID = "li_fat_id",
                    Msclkid = "msclkid",
                    Ndclid = "ndclid",
                    NewS = true,
                    ObClickID = "ob_click_id",
                    Oppref = "oppref",
                    OsName = "os_name",
                    OsVersion = "os_version",
                    OursAd = "ours_ad",
                    PageHash = 0,
                    Pathname = "pathname",
                    Qclid = "qclid",
                    RdtCid = "rdt_cid",
                    ReceivedAt = "received_at",
                    Referrer = "referrer",
                    ReferringDomain = "referring_domain",
                    RenshuUid = "renshu_uid",
                    Sacid = "sacid",
                    Sccid = "sccid",
                    ScreenHeight = 0,
                    ScreenWidth = 0,
                    SessionCount = 0,
                    Sid = "sid",
                    Sr = "sr",
                    Title = "title",
                    Ttclid = "ttclid",
                    TtdImpressionID = "ttd_impression_id",
                    Twclid = "twclid",
                    Uafvl = "uafvl",
                    UserAgent = "user_agent",
                    UtmCampaign = "utm_campaign",
                    UtmContent = "utm_content",
                    UtmID = "utm_id",
                    UtmMedium = "utm_medium",
                    UtmName = "utm_name",
                    UtmSource = "utm_source",
                    UtmTerm = "utm_term",
                    Version = "version",
                    ViantClickID = "viant_click_id",
                    ViantImpressionID = "viant_impression_id",
                    Wbraid = "wbraid",
                    Webview = true,
                    Ylpcid = "ylpcid",
                },
                Email = "P",
                EventProperties = new Dictionary<string, EventProperty?>() { { "foo", "string" } },
                ExternalID = "P",
                IdentityContext = new() { IP = "ip", UserAgent = "userAgent" },
                Time = 0,
                UserID = "P",
                UserProperties = new()
                {
                    _EfTransactionID = "_ef_transaction_id",
                    AdID = "ad_id",
                    Adct = "adct",
                    AdmitadUid = "admitad_uid",
                    AdsetID = "adset_id",
                    AffiliatlyV3 = "affiliatly_v3",
                    Alart = "alart",
                    Aleid = "aleid",
                    Axwrt = "axwrt",
                    BasisCid = "basis_cid",
                    BeeswaxAuctionID = "beeswax_auction_id",
                    CampaignID = "campaign_id",
                    City = "city",
                    Clickid = "clickid",
                    Clid = "clid",
                    CompanyName = "company_name",
                    Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
                    Country = "country",
                    CustomProperties = new Dictionary<string, CustomProperty?>()
                    {
                        { "foo", "string" },
                    },
                    DateOfBirth = "date_of_birth",
                    Dclid = "dclid",
                    Email = "email",
                    Epik = "epik",
                    ExternalID = "external_id",
                    Fbc = "fbc",
                    Fbclid = "fbclid",
                    Fbp = "fbp",
                    FirstName = "first_name",
                    GadSource = "gad_source",
                    Gbraid = "gbraid",
                    GcRefID = "gc_ref_id",
                    Gclid = "gclid",
                    Gender = "gender",
                    Graid = "graid",
                    Grclid = "grclid",
                    ImRef = "im_ref",
                    IP = "ip",
                    Irclickid = "irclickid",
                    IsBot = "string",
                    JobTitle = "job_title",
                    KatalysOfferID = "katalys_offer_id",
                    KatalysPublisherID = "katalys_publisher_id",
                    KatalysTransactionID = "katalys_transaction_id",
                    LastName = "last_name",
                    LiFatID = "li_fat_id",
                    Msclkid = "msclkid",
                    Ndclid = "ndclid",
                    ObClickID = "ob_click_id",
                    Oppref = "oppref",
                    PhoneNumber = "string",
                    Qclid = "qclid",
                    RdtCid = "rdt_cid",
                    Referrer = "referrer",
                    ReferringDomain = "referring_domain",
                    RenshuUid = "renshu_uid",
                    Sacid = "sacid",
                    Sccid = "sccid",
                    Sid = "sid",
                    State = "state",
                    Ttclid = "ttclid",
                    TtdImpressionID = "ttd_impression_id",
                    Twclid = "twclid",
                    UserAgent = "user_agent",
                    UserAgentFullList = "user_agent_full_list",
                    UtmCampaign = "utm_campaign",
                    UtmContent = "utm_content",
                    UtmMedium = "utm_medium",
                    UtmName = "utm_name",
                    UtmSource = "utm_source",
                    UtmTerm = "utm_term",
                    ViantClickID = "viant_click_id",
                    ViantImpressionID = "viant_impression_id",
                    Wbraid = "wbraid",
                    Ylpcid = "ylpcid",
                    Zip = "string",
                },
                VisitorID = "P",
            },
        ];

        Assert.Equal(expectedToken, parameters.Token);
        Assert.Equal(expectedEvents.Count, parameters.Events.Count);
        for (int i = 0; i < expectedEvents.Count; i++)
        {
            Assert.Equal(expectedEvents[i], parameters.Events[i]);
        }
    }

    [Fact]
    public void Url_Works()
    {
        BatchCreateParams parameters = new()
        {
            Token = "P",
            Events =
            [
                new()
                {
                    DistinctID = "P",
                    EventValue = "P",
                    DefaultProperties = new()
                    {
                        _EfTransactionID = "_ef_transaction_id",
                        ActiveDuration = 0,
                        AdID = "ad_id",
                        AdTouchAdID = "ad_touch_ad_id",
                        AdTouchAdsetID = "ad_touch_adset_id",
                        AdTouchCampaignID = "ad_touch_campaign_id",
                        AdTouchPlatform = "ad_touch_platform",
                        AdTouchSource = "ad_touch_source",
                        Adct = "adct",
                        AdmitadUid = "admitad_uid",
                        AdsetID = "adset_id",
                        AffiliatlyV3 = "affiliatly_v3",
                        Alart = "alart",
                        Aleid = "aleid",
                        Axwrt = "axwrt",
                        BasisCid = "basis_cid",
                        BeeswaxAuctionID = "beeswax_auction_id",
                        BrowserLanguage = "browser_language",
                        BrowserName = "browser_name",
                        BrowserVersion = "browser_version",
                        CampaignID = "campaign_id",
                        Clickid = "clickid",
                        Clid = "clid",
                        CpuArchitecture = "cpu_architecture",
                        CurrentUrl = "current_url",
                        Dclid = "dclid",
                        DeviceModel = "device_model",
                        DeviceType = "device_type",
                        DeviceVendor = "device_vendor",
                        Duration = 0,
                        Encoding = "encoding",
                        EngineName = "engine_name",
                        EngineVersion = "engine_version",
                        Epik = "epik",
                        Fbc = "fbc",
                        Fbclid = "fbclid",
                        Fbp = "fbp",
                        Fv = true,
                        GadCampaignid = "gad_campaignid",
                        GadSource = "gad_source",
                        Gbraid = "gbraid",
                        GcRefID = "gc_ref_id",
                        Gclid = "gclid",
                        Graid = "graid",
                        Grclid = "grclid",
                        Host = "host",
                        Iframe = true,
                        ImRef = "im_ref",
                        IP = "ip",
                        Irclickid = "irclickid",
                        IsBot = "string",
                        KatalysOfferID = "katalys_offer_id",
                        KatalysPublisherID = "katalys_publisher_id",
                        KatalysTransactionID = "katalys_transaction_id",
                        LiFatID = "li_fat_id",
                        Msclkid = "msclkid",
                        Ndclid = "ndclid",
                        NewS = true,
                        ObClickID = "ob_click_id",
                        Oppref = "oppref",
                        OsName = "os_name",
                        OsVersion = "os_version",
                        OursAd = "ours_ad",
                        PageHash = 0,
                        Pathname = "pathname",
                        Qclid = "qclid",
                        RdtCid = "rdt_cid",
                        ReceivedAt = "received_at",
                        Referrer = "referrer",
                        ReferringDomain = "referring_domain",
                        RenshuUid = "renshu_uid",
                        Sacid = "sacid",
                        Sccid = "sccid",
                        ScreenHeight = 0,
                        ScreenWidth = 0,
                        SessionCount = 0,
                        Sid = "sid",
                        Sr = "sr",
                        Title = "title",
                        Ttclid = "ttclid",
                        TtdImpressionID = "ttd_impression_id",
                        Twclid = "twclid",
                        Uafvl = "uafvl",
                        UserAgent = "user_agent",
                        UtmCampaign = "utm_campaign",
                        UtmContent = "utm_content",
                        UtmID = "utm_id",
                        UtmMedium = "utm_medium",
                        UtmName = "utm_name",
                        UtmSource = "utm_source",
                        UtmTerm = "utm_term",
                        Version = "version",
                        ViantClickID = "viant_click_id",
                        ViantImpressionID = "viant_impression_id",
                        Wbraid = "wbraid",
                        Webview = true,
                        Ylpcid = "ylpcid",
                    },
                    Email = "P",
                    EventProperties = new Dictionary<string, EventProperty?>()
                    {
                        { "foo", "string" },
                    },
                    ExternalID = "P",
                    IdentityContext = new() { IP = "ip", UserAgent = "userAgent" },
                    Time = 0,
                    UserID = "P",
                    UserProperties = new()
                    {
                        _EfTransactionID = "_ef_transaction_id",
                        AdID = "ad_id",
                        Adct = "adct",
                        AdmitadUid = "admitad_uid",
                        AdsetID = "adset_id",
                        AffiliatlyV3 = "affiliatly_v3",
                        Alart = "alart",
                        Aleid = "aleid",
                        Axwrt = "axwrt",
                        BasisCid = "basis_cid",
                        BeeswaxAuctionID = "beeswax_auction_id",
                        CampaignID = "campaign_id",
                        City = "city",
                        Clickid = "clickid",
                        Clid = "clid",
                        CompanyName = "company_name",
                        Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
                        Country = "country",
                        CustomProperties = new Dictionary<string, CustomProperty?>()
                        {
                            { "foo", "string" },
                        },
                        DateOfBirth = "date_of_birth",
                        Dclid = "dclid",
                        Email = "email",
                        Epik = "epik",
                        ExternalID = "external_id",
                        Fbc = "fbc",
                        Fbclid = "fbclid",
                        Fbp = "fbp",
                        FirstName = "first_name",
                        GadSource = "gad_source",
                        Gbraid = "gbraid",
                        GcRefID = "gc_ref_id",
                        Gclid = "gclid",
                        Gender = "gender",
                        Graid = "graid",
                        Grclid = "grclid",
                        ImRef = "im_ref",
                        IP = "ip",
                        Irclickid = "irclickid",
                        IsBot = "string",
                        JobTitle = "job_title",
                        KatalysOfferID = "katalys_offer_id",
                        KatalysPublisherID = "katalys_publisher_id",
                        KatalysTransactionID = "katalys_transaction_id",
                        LastName = "last_name",
                        LiFatID = "li_fat_id",
                        Msclkid = "msclkid",
                        Ndclid = "ndclid",
                        ObClickID = "ob_click_id",
                        Oppref = "oppref",
                        PhoneNumber = "string",
                        Qclid = "qclid",
                        RdtCid = "rdt_cid",
                        Referrer = "referrer",
                        ReferringDomain = "referring_domain",
                        RenshuUid = "renshu_uid",
                        Sacid = "sacid",
                        Sccid = "sccid",
                        Sid = "sid",
                        State = "state",
                        Ttclid = "ttclid",
                        TtdImpressionID = "ttd_impression_id",
                        Twclid = "twclid",
                        UserAgent = "user_agent",
                        UserAgentFullList = "user_agent_full_list",
                        UtmCampaign = "utm_campaign",
                        UtmContent = "utm_content",
                        UtmMedium = "utm_medium",
                        UtmName = "utm_name",
                        UtmSource = "utm_source",
                        UtmTerm = "utm_term",
                        ViantClickID = "viant_click_id",
                        ViantImpressionID = "viant_impression_id",
                        Wbraid = "wbraid",
                        Ylpcid = "ylpcid",
                        Zip = "string",
                    },
                    VisitorID = "P",
                },
            ],
        };

        var url = parameters.Url(new() { });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.oursprivacy.com/api/v1/batch"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BatchCreateParams
        {
            Token = "P",
            Events =
            [
                new()
                {
                    DistinctID = "P",
                    EventValue = "P",
                    DefaultProperties = new()
                    {
                        _EfTransactionID = "_ef_transaction_id",
                        ActiveDuration = 0,
                        AdID = "ad_id",
                        AdTouchAdID = "ad_touch_ad_id",
                        AdTouchAdsetID = "ad_touch_adset_id",
                        AdTouchCampaignID = "ad_touch_campaign_id",
                        AdTouchPlatform = "ad_touch_platform",
                        AdTouchSource = "ad_touch_source",
                        Adct = "adct",
                        AdmitadUid = "admitad_uid",
                        AdsetID = "adset_id",
                        AffiliatlyV3 = "affiliatly_v3",
                        Alart = "alart",
                        Aleid = "aleid",
                        Axwrt = "axwrt",
                        BasisCid = "basis_cid",
                        BeeswaxAuctionID = "beeswax_auction_id",
                        BrowserLanguage = "browser_language",
                        BrowserName = "browser_name",
                        BrowserVersion = "browser_version",
                        CampaignID = "campaign_id",
                        Clickid = "clickid",
                        Clid = "clid",
                        CpuArchitecture = "cpu_architecture",
                        CurrentUrl = "current_url",
                        Dclid = "dclid",
                        DeviceModel = "device_model",
                        DeviceType = "device_type",
                        DeviceVendor = "device_vendor",
                        Duration = 0,
                        Encoding = "encoding",
                        EngineName = "engine_name",
                        EngineVersion = "engine_version",
                        Epik = "epik",
                        Fbc = "fbc",
                        Fbclid = "fbclid",
                        Fbp = "fbp",
                        Fv = true,
                        GadCampaignid = "gad_campaignid",
                        GadSource = "gad_source",
                        Gbraid = "gbraid",
                        GcRefID = "gc_ref_id",
                        Gclid = "gclid",
                        Graid = "graid",
                        Grclid = "grclid",
                        Host = "host",
                        Iframe = true,
                        ImRef = "im_ref",
                        IP = "ip",
                        Irclickid = "irclickid",
                        IsBot = "string",
                        KatalysOfferID = "katalys_offer_id",
                        KatalysPublisherID = "katalys_publisher_id",
                        KatalysTransactionID = "katalys_transaction_id",
                        LiFatID = "li_fat_id",
                        Msclkid = "msclkid",
                        Ndclid = "ndclid",
                        NewS = true,
                        ObClickID = "ob_click_id",
                        Oppref = "oppref",
                        OsName = "os_name",
                        OsVersion = "os_version",
                        OursAd = "ours_ad",
                        PageHash = 0,
                        Pathname = "pathname",
                        Qclid = "qclid",
                        RdtCid = "rdt_cid",
                        ReceivedAt = "received_at",
                        Referrer = "referrer",
                        ReferringDomain = "referring_domain",
                        RenshuUid = "renshu_uid",
                        Sacid = "sacid",
                        Sccid = "sccid",
                        ScreenHeight = 0,
                        ScreenWidth = 0,
                        SessionCount = 0,
                        Sid = "sid",
                        Sr = "sr",
                        Title = "title",
                        Ttclid = "ttclid",
                        TtdImpressionID = "ttd_impression_id",
                        Twclid = "twclid",
                        Uafvl = "uafvl",
                        UserAgent = "user_agent",
                        UtmCampaign = "utm_campaign",
                        UtmContent = "utm_content",
                        UtmID = "utm_id",
                        UtmMedium = "utm_medium",
                        UtmName = "utm_name",
                        UtmSource = "utm_source",
                        UtmTerm = "utm_term",
                        Version = "version",
                        ViantClickID = "viant_click_id",
                        ViantImpressionID = "viant_impression_id",
                        Wbraid = "wbraid",
                        Webview = true,
                        Ylpcid = "ylpcid",
                    },
                    Email = "P",
                    EventProperties = new Dictionary<string, EventProperty?>()
                    {
                        { "foo", "string" },
                    },
                    ExternalID = "P",
                    IdentityContext = new() { IP = "ip", UserAgent = "userAgent" },
                    Time = 0,
                    UserID = "P",
                    UserProperties = new()
                    {
                        _EfTransactionID = "_ef_transaction_id",
                        AdID = "ad_id",
                        Adct = "adct",
                        AdmitadUid = "admitad_uid",
                        AdsetID = "adset_id",
                        AffiliatlyV3 = "affiliatly_v3",
                        Alart = "alart",
                        Aleid = "aleid",
                        Axwrt = "axwrt",
                        BasisCid = "basis_cid",
                        BeeswaxAuctionID = "beeswax_auction_id",
                        CampaignID = "campaign_id",
                        City = "city",
                        Clickid = "clickid",
                        Clid = "clid",
                        CompanyName = "company_name",
                        Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
                        Country = "country",
                        CustomProperties = new Dictionary<string, CustomProperty?>()
                        {
                            { "foo", "string" },
                        },
                        DateOfBirth = "date_of_birth",
                        Dclid = "dclid",
                        Email = "email",
                        Epik = "epik",
                        ExternalID = "external_id",
                        Fbc = "fbc",
                        Fbclid = "fbclid",
                        Fbp = "fbp",
                        FirstName = "first_name",
                        GadSource = "gad_source",
                        Gbraid = "gbraid",
                        GcRefID = "gc_ref_id",
                        Gclid = "gclid",
                        Gender = "gender",
                        Graid = "graid",
                        Grclid = "grclid",
                        ImRef = "im_ref",
                        IP = "ip",
                        Irclickid = "irclickid",
                        IsBot = "string",
                        JobTitle = "job_title",
                        KatalysOfferID = "katalys_offer_id",
                        KatalysPublisherID = "katalys_publisher_id",
                        KatalysTransactionID = "katalys_transaction_id",
                        LastName = "last_name",
                        LiFatID = "li_fat_id",
                        Msclkid = "msclkid",
                        Ndclid = "ndclid",
                        ObClickID = "ob_click_id",
                        Oppref = "oppref",
                        PhoneNumber = "string",
                        Qclid = "qclid",
                        RdtCid = "rdt_cid",
                        Referrer = "referrer",
                        ReferringDomain = "referring_domain",
                        RenshuUid = "renshu_uid",
                        Sacid = "sacid",
                        Sccid = "sccid",
                        Sid = "sid",
                        State = "state",
                        Ttclid = "ttclid",
                        TtdImpressionID = "ttd_impression_id",
                        Twclid = "twclid",
                        UserAgent = "user_agent",
                        UserAgentFullList = "user_agent_full_list",
                        UtmCampaign = "utm_campaign",
                        UtmContent = "utm_content",
                        UtmMedium = "utm_medium",
                        UtmName = "utm_name",
                        UtmSource = "utm_source",
                        UtmTerm = "utm_term",
                        ViantClickID = "viant_click_id",
                        ViantImpressionID = "viant_impression_id",
                        Wbraid = "wbraid",
                        Ylpcid = "ylpcid",
                        Zip = "string",
                    },
                    VisitorID = "P",
                },
            ],
        };

        BatchCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class EventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Event
        {
            DistinctID = "P",
            EventValue = "P",
            DefaultProperties = new()
            {
                _EfTransactionID = "_ef_transaction_id",
                ActiveDuration = 0,
                AdID = "ad_id",
                AdTouchAdID = "ad_touch_ad_id",
                AdTouchAdsetID = "ad_touch_adset_id",
                AdTouchCampaignID = "ad_touch_campaign_id",
                AdTouchPlatform = "ad_touch_platform",
                AdTouchSource = "ad_touch_source",
                Adct = "adct",
                AdmitadUid = "admitad_uid",
                AdsetID = "adset_id",
                AffiliatlyV3 = "affiliatly_v3",
                Alart = "alart",
                Aleid = "aleid",
                Axwrt = "axwrt",
                BasisCid = "basis_cid",
                BeeswaxAuctionID = "beeswax_auction_id",
                BrowserLanguage = "browser_language",
                BrowserName = "browser_name",
                BrowserVersion = "browser_version",
                CampaignID = "campaign_id",
                Clickid = "clickid",
                Clid = "clid",
                CpuArchitecture = "cpu_architecture",
                CurrentUrl = "current_url",
                Dclid = "dclid",
                DeviceModel = "device_model",
                DeviceType = "device_type",
                DeviceVendor = "device_vendor",
                Duration = 0,
                Encoding = "encoding",
                EngineName = "engine_name",
                EngineVersion = "engine_version",
                Epik = "epik",
                Fbc = "fbc",
                Fbclid = "fbclid",
                Fbp = "fbp",
                Fv = true,
                GadCampaignid = "gad_campaignid",
                GadSource = "gad_source",
                Gbraid = "gbraid",
                GcRefID = "gc_ref_id",
                Gclid = "gclid",
                Graid = "graid",
                Grclid = "grclid",
                Host = "host",
                Iframe = true,
                ImRef = "im_ref",
                IP = "ip",
                Irclickid = "irclickid",
                IsBot = "string",
                KatalysOfferID = "katalys_offer_id",
                KatalysPublisherID = "katalys_publisher_id",
                KatalysTransactionID = "katalys_transaction_id",
                LiFatID = "li_fat_id",
                Msclkid = "msclkid",
                Ndclid = "ndclid",
                NewS = true,
                ObClickID = "ob_click_id",
                Oppref = "oppref",
                OsName = "os_name",
                OsVersion = "os_version",
                OursAd = "ours_ad",
                PageHash = 0,
                Pathname = "pathname",
                Qclid = "qclid",
                RdtCid = "rdt_cid",
                ReceivedAt = "received_at",
                Referrer = "referrer",
                ReferringDomain = "referring_domain",
                RenshuUid = "renshu_uid",
                Sacid = "sacid",
                Sccid = "sccid",
                ScreenHeight = 0,
                ScreenWidth = 0,
                SessionCount = 0,
                Sid = "sid",
                Sr = "sr",
                Title = "title",
                Ttclid = "ttclid",
                TtdImpressionID = "ttd_impression_id",
                Twclid = "twclid",
                Uafvl = "uafvl",
                UserAgent = "user_agent",
                UtmCampaign = "utm_campaign",
                UtmContent = "utm_content",
                UtmID = "utm_id",
                UtmMedium = "utm_medium",
                UtmName = "utm_name",
                UtmSource = "utm_source",
                UtmTerm = "utm_term",
                Version = "version",
                ViantClickID = "viant_click_id",
                ViantImpressionID = "viant_impression_id",
                Wbraid = "wbraid",
                Webview = true,
                Ylpcid = "ylpcid",
            },
            Email = "P",
            EventProperties = new Dictionary<string, EventProperty?>() { { "foo", "string" } },
            ExternalID = "P",
            IdentityContext = new() { IP = "ip", UserAgent = "userAgent" },
            Time = 0,
            UserID = "P",
            UserProperties = new()
            {
                _EfTransactionID = "_ef_transaction_id",
                AdID = "ad_id",
                Adct = "adct",
                AdmitadUid = "admitad_uid",
                AdsetID = "adset_id",
                AffiliatlyV3 = "affiliatly_v3",
                Alart = "alart",
                Aleid = "aleid",
                Axwrt = "axwrt",
                BasisCid = "basis_cid",
                BeeswaxAuctionID = "beeswax_auction_id",
                CampaignID = "campaign_id",
                City = "city",
                Clickid = "clickid",
                Clid = "clid",
                CompanyName = "company_name",
                Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
                Country = "country",
                CustomProperties = new Dictionary<string, CustomProperty?>()
                {
                    { "foo", "string" },
                },
                DateOfBirth = "date_of_birth",
                Dclid = "dclid",
                Email = "email",
                Epik = "epik",
                ExternalID = "external_id",
                Fbc = "fbc",
                Fbclid = "fbclid",
                Fbp = "fbp",
                FirstName = "first_name",
                GadSource = "gad_source",
                Gbraid = "gbraid",
                GcRefID = "gc_ref_id",
                Gclid = "gclid",
                Gender = "gender",
                Graid = "graid",
                Grclid = "grclid",
                ImRef = "im_ref",
                IP = "ip",
                Irclickid = "irclickid",
                IsBot = "string",
                JobTitle = "job_title",
                KatalysOfferID = "katalys_offer_id",
                KatalysPublisherID = "katalys_publisher_id",
                KatalysTransactionID = "katalys_transaction_id",
                LastName = "last_name",
                LiFatID = "li_fat_id",
                Msclkid = "msclkid",
                Ndclid = "ndclid",
                ObClickID = "ob_click_id",
                Oppref = "oppref",
                PhoneNumber = "string",
                Qclid = "qclid",
                RdtCid = "rdt_cid",
                Referrer = "referrer",
                ReferringDomain = "referring_domain",
                RenshuUid = "renshu_uid",
                Sacid = "sacid",
                Sccid = "sccid",
                Sid = "sid",
                State = "state",
                Ttclid = "ttclid",
                TtdImpressionID = "ttd_impression_id",
                Twclid = "twclid",
                UserAgent = "user_agent",
                UserAgentFullList = "user_agent_full_list",
                UtmCampaign = "utm_campaign",
                UtmContent = "utm_content",
                UtmMedium = "utm_medium",
                UtmName = "utm_name",
                UtmSource = "utm_source",
                UtmTerm = "utm_term",
                ViantClickID = "viant_click_id",
                ViantImpressionID = "viant_impression_id",
                Wbraid = "wbraid",
                Ylpcid = "ylpcid",
                Zip = "string",
            },
            VisitorID = "P",
        };

        string expectedDistinctID = "P";
        string expectedEventValue = "P";
        DefaultProperties expectedDefaultProperties = new()
        {
            _EfTransactionID = "_ef_transaction_id",
            ActiveDuration = 0,
            AdID = "ad_id",
            AdTouchAdID = "ad_touch_ad_id",
            AdTouchAdsetID = "ad_touch_adset_id",
            AdTouchCampaignID = "ad_touch_campaign_id",
            AdTouchPlatform = "ad_touch_platform",
            AdTouchSource = "ad_touch_source",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            BrowserLanguage = "browser_language",
            BrowserName = "browser_name",
            BrowserVersion = "browser_version",
            CampaignID = "campaign_id",
            Clickid = "clickid",
            Clid = "clid",
            CpuArchitecture = "cpu_architecture",
            CurrentUrl = "current_url",
            Dclid = "dclid",
            DeviceModel = "device_model",
            DeviceType = "device_type",
            DeviceVendor = "device_vendor",
            Duration = 0,
            Encoding = "encoding",
            EngineName = "engine_name",
            EngineVersion = "engine_version",
            Epik = "epik",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            Fv = true,
            GadCampaignid = "gad_campaignid",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Graid = "graid",
            Grclid = "grclid",
            Host = "host",
            Iframe = true,
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            NewS = true,
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            OsName = "os_name",
            OsVersion = "os_version",
            OursAd = "ours_ad",
            PageHash = 0,
            Pathname = "pathname",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            ReceivedAt = "received_at",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            ScreenHeight = 0,
            ScreenWidth = 0,
            SessionCount = 0,
            Sid = "sid",
            Sr = "sr",
            Title = "title",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            Uafvl = "uafvl",
            UserAgent = "user_agent",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmID = "utm_id",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            Version = "version",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Webview = true,
            Ylpcid = "ylpcid",
        };
        string expectedEmail = "P";
        Dictionary<string, EventProperty?> expectedEventProperties = new() { { "foo", "string" } };
        string expectedExternalID = "P";
        IdentityContext expectedIdentityContext = new() { IP = "ip", UserAgent = "userAgent" };
        double expectedTime = 0;
        string expectedUserID = "P";
        UserProperties expectedUserProperties = new()
        {
            _EfTransactionID = "_ef_transaction_id",
            AdID = "ad_id",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            CampaignID = "campaign_id",
            City = "city",
            Clickid = "clickid",
            Clid = "clid",
            CompanyName = "company_name",
            Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
            Country = "country",
            CustomProperties = new Dictionary<string, CustomProperty?>() { { "foo", "string" } },
            DateOfBirth = "date_of_birth",
            Dclid = "dclid",
            Email = "email",
            Epik = "epik",
            ExternalID = "external_id",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            FirstName = "first_name",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Gender = "gender",
            Graid = "graid",
            Grclid = "grclid",
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            JobTitle = "job_title",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LastName = "last_name",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            PhoneNumber = "string",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            Sid = "sid",
            State = "state",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            UserAgent = "user_agent",
            UserAgentFullList = "user_agent_full_list",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Ylpcid = "ylpcid",
            Zip = "string",
        };
        string expectedVisitorID = "P";

        Assert.Equal(expectedDistinctID, model.DistinctID);
        Assert.Equal(expectedEventValue, model.EventValue);
        Assert.Equal(expectedDefaultProperties, model.DefaultProperties);
        Assert.Equal(expectedEmail, model.Email);
        Assert.NotNull(model.EventProperties);
        Assert.Equal(expectedEventProperties.Count, model.EventProperties.Count);
        foreach (var item in expectedEventProperties)
        {
            Assert.True(model.EventProperties.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.EventProperties[item.Key]);
        }
        Assert.Equal(expectedExternalID, model.ExternalID);
        Assert.Equal(expectedIdentityContext, model.IdentityContext);
        Assert.Equal(expectedTime, model.Time);
        Assert.Equal(expectedUserID, model.UserID);
        Assert.Equal(expectedUserProperties, model.UserProperties);
        Assert.Equal(expectedVisitorID, model.VisitorID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Event
        {
            DistinctID = "P",
            EventValue = "P",
            DefaultProperties = new()
            {
                _EfTransactionID = "_ef_transaction_id",
                ActiveDuration = 0,
                AdID = "ad_id",
                AdTouchAdID = "ad_touch_ad_id",
                AdTouchAdsetID = "ad_touch_adset_id",
                AdTouchCampaignID = "ad_touch_campaign_id",
                AdTouchPlatform = "ad_touch_platform",
                AdTouchSource = "ad_touch_source",
                Adct = "adct",
                AdmitadUid = "admitad_uid",
                AdsetID = "adset_id",
                AffiliatlyV3 = "affiliatly_v3",
                Alart = "alart",
                Aleid = "aleid",
                Axwrt = "axwrt",
                BasisCid = "basis_cid",
                BeeswaxAuctionID = "beeswax_auction_id",
                BrowserLanguage = "browser_language",
                BrowserName = "browser_name",
                BrowserVersion = "browser_version",
                CampaignID = "campaign_id",
                Clickid = "clickid",
                Clid = "clid",
                CpuArchitecture = "cpu_architecture",
                CurrentUrl = "current_url",
                Dclid = "dclid",
                DeviceModel = "device_model",
                DeviceType = "device_type",
                DeviceVendor = "device_vendor",
                Duration = 0,
                Encoding = "encoding",
                EngineName = "engine_name",
                EngineVersion = "engine_version",
                Epik = "epik",
                Fbc = "fbc",
                Fbclid = "fbclid",
                Fbp = "fbp",
                Fv = true,
                GadCampaignid = "gad_campaignid",
                GadSource = "gad_source",
                Gbraid = "gbraid",
                GcRefID = "gc_ref_id",
                Gclid = "gclid",
                Graid = "graid",
                Grclid = "grclid",
                Host = "host",
                Iframe = true,
                ImRef = "im_ref",
                IP = "ip",
                Irclickid = "irclickid",
                IsBot = "string",
                KatalysOfferID = "katalys_offer_id",
                KatalysPublisherID = "katalys_publisher_id",
                KatalysTransactionID = "katalys_transaction_id",
                LiFatID = "li_fat_id",
                Msclkid = "msclkid",
                Ndclid = "ndclid",
                NewS = true,
                ObClickID = "ob_click_id",
                Oppref = "oppref",
                OsName = "os_name",
                OsVersion = "os_version",
                OursAd = "ours_ad",
                PageHash = 0,
                Pathname = "pathname",
                Qclid = "qclid",
                RdtCid = "rdt_cid",
                ReceivedAt = "received_at",
                Referrer = "referrer",
                ReferringDomain = "referring_domain",
                RenshuUid = "renshu_uid",
                Sacid = "sacid",
                Sccid = "sccid",
                ScreenHeight = 0,
                ScreenWidth = 0,
                SessionCount = 0,
                Sid = "sid",
                Sr = "sr",
                Title = "title",
                Ttclid = "ttclid",
                TtdImpressionID = "ttd_impression_id",
                Twclid = "twclid",
                Uafvl = "uafvl",
                UserAgent = "user_agent",
                UtmCampaign = "utm_campaign",
                UtmContent = "utm_content",
                UtmID = "utm_id",
                UtmMedium = "utm_medium",
                UtmName = "utm_name",
                UtmSource = "utm_source",
                UtmTerm = "utm_term",
                Version = "version",
                ViantClickID = "viant_click_id",
                ViantImpressionID = "viant_impression_id",
                Wbraid = "wbraid",
                Webview = true,
                Ylpcid = "ylpcid",
            },
            Email = "P",
            EventProperties = new Dictionary<string, EventProperty?>() { { "foo", "string" } },
            ExternalID = "P",
            IdentityContext = new() { IP = "ip", UserAgent = "userAgent" },
            Time = 0,
            UserID = "P",
            UserProperties = new()
            {
                _EfTransactionID = "_ef_transaction_id",
                AdID = "ad_id",
                Adct = "adct",
                AdmitadUid = "admitad_uid",
                AdsetID = "adset_id",
                AffiliatlyV3 = "affiliatly_v3",
                Alart = "alart",
                Aleid = "aleid",
                Axwrt = "axwrt",
                BasisCid = "basis_cid",
                BeeswaxAuctionID = "beeswax_auction_id",
                CampaignID = "campaign_id",
                City = "city",
                Clickid = "clickid",
                Clid = "clid",
                CompanyName = "company_name",
                Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
                Country = "country",
                CustomProperties = new Dictionary<string, CustomProperty?>()
                {
                    { "foo", "string" },
                },
                DateOfBirth = "date_of_birth",
                Dclid = "dclid",
                Email = "email",
                Epik = "epik",
                ExternalID = "external_id",
                Fbc = "fbc",
                Fbclid = "fbclid",
                Fbp = "fbp",
                FirstName = "first_name",
                GadSource = "gad_source",
                Gbraid = "gbraid",
                GcRefID = "gc_ref_id",
                Gclid = "gclid",
                Gender = "gender",
                Graid = "graid",
                Grclid = "grclid",
                ImRef = "im_ref",
                IP = "ip",
                Irclickid = "irclickid",
                IsBot = "string",
                JobTitle = "job_title",
                KatalysOfferID = "katalys_offer_id",
                KatalysPublisherID = "katalys_publisher_id",
                KatalysTransactionID = "katalys_transaction_id",
                LastName = "last_name",
                LiFatID = "li_fat_id",
                Msclkid = "msclkid",
                Ndclid = "ndclid",
                ObClickID = "ob_click_id",
                Oppref = "oppref",
                PhoneNumber = "string",
                Qclid = "qclid",
                RdtCid = "rdt_cid",
                Referrer = "referrer",
                ReferringDomain = "referring_domain",
                RenshuUid = "renshu_uid",
                Sacid = "sacid",
                Sccid = "sccid",
                Sid = "sid",
                State = "state",
                Ttclid = "ttclid",
                TtdImpressionID = "ttd_impression_id",
                Twclid = "twclid",
                UserAgent = "user_agent",
                UserAgentFullList = "user_agent_full_list",
                UtmCampaign = "utm_campaign",
                UtmContent = "utm_content",
                UtmMedium = "utm_medium",
                UtmName = "utm_name",
                UtmSource = "utm_source",
                UtmTerm = "utm_term",
                ViantClickID = "viant_click_id",
                ViantImpressionID = "viant_impression_id",
                Wbraid = "wbraid",
                Ylpcid = "ylpcid",
                Zip = "string",
            },
            VisitorID = "P",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Event>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Event
        {
            DistinctID = "P",
            EventValue = "P",
            DefaultProperties = new()
            {
                _EfTransactionID = "_ef_transaction_id",
                ActiveDuration = 0,
                AdID = "ad_id",
                AdTouchAdID = "ad_touch_ad_id",
                AdTouchAdsetID = "ad_touch_adset_id",
                AdTouchCampaignID = "ad_touch_campaign_id",
                AdTouchPlatform = "ad_touch_platform",
                AdTouchSource = "ad_touch_source",
                Adct = "adct",
                AdmitadUid = "admitad_uid",
                AdsetID = "adset_id",
                AffiliatlyV3 = "affiliatly_v3",
                Alart = "alart",
                Aleid = "aleid",
                Axwrt = "axwrt",
                BasisCid = "basis_cid",
                BeeswaxAuctionID = "beeswax_auction_id",
                BrowserLanguage = "browser_language",
                BrowserName = "browser_name",
                BrowserVersion = "browser_version",
                CampaignID = "campaign_id",
                Clickid = "clickid",
                Clid = "clid",
                CpuArchitecture = "cpu_architecture",
                CurrentUrl = "current_url",
                Dclid = "dclid",
                DeviceModel = "device_model",
                DeviceType = "device_type",
                DeviceVendor = "device_vendor",
                Duration = 0,
                Encoding = "encoding",
                EngineName = "engine_name",
                EngineVersion = "engine_version",
                Epik = "epik",
                Fbc = "fbc",
                Fbclid = "fbclid",
                Fbp = "fbp",
                Fv = true,
                GadCampaignid = "gad_campaignid",
                GadSource = "gad_source",
                Gbraid = "gbraid",
                GcRefID = "gc_ref_id",
                Gclid = "gclid",
                Graid = "graid",
                Grclid = "grclid",
                Host = "host",
                Iframe = true,
                ImRef = "im_ref",
                IP = "ip",
                Irclickid = "irclickid",
                IsBot = "string",
                KatalysOfferID = "katalys_offer_id",
                KatalysPublisherID = "katalys_publisher_id",
                KatalysTransactionID = "katalys_transaction_id",
                LiFatID = "li_fat_id",
                Msclkid = "msclkid",
                Ndclid = "ndclid",
                NewS = true,
                ObClickID = "ob_click_id",
                Oppref = "oppref",
                OsName = "os_name",
                OsVersion = "os_version",
                OursAd = "ours_ad",
                PageHash = 0,
                Pathname = "pathname",
                Qclid = "qclid",
                RdtCid = "rdt_cid",
                ReceivedAt = "received_at",
                Referrer = "referrer",
                ReferringDomain = "referring_domain",
                RenshuUid = "renshu_uid",
                Sacid = "sacid",
                Sccid = "sccid",
                ScreenHeight = 0,
                ScreenWidth = 0,
                SessionCount = 0,
                Sid = "sid",
                Sr = "sr",
                Title = "title",
                Ttclid = "ttclid",
                TtdImpressionID = "ttd_impression_id",
                Twclid = "twclid",
                Uafvl = "uafvl",
                UserAgent = "user_agent",
                UtmCampaign = "utm_campaign",
                UtmContent = "utm_content",
                UtmID = "utm_id",
                UtmMedium = "utm_medium",
                UtmName = "utm_name",
                UtmSource = "utm_source",
                UtmTerm = "utm_term",
                Version = "version",
                ViantClickID = "viant_click_id",
                ViantImpressionID = "viant_impression_id",
                Wbraid = "wbraid",
                Webview = true,
                Ylpcid = "ylpcid",
            },
            Email = "P",
            EventProperties = new Dictionary<string, EventProperty?>() { { "foo", "string" } },
            ExternalID = "P",
            IdentityContext = new() { IP = "ip", UserAgent = "userAgent" },
            Time = 0,
            UserID = "P",
            UserProperties = new()
            {
                _EfTransactionID = "_ef_transaction_id",
                AdID = "ad_id",
                Adct = "adct",
                AdmitadUid = "admitad_uid",
                AdsetID = "adset_id",
                AffiliatlyV3 = "affiliatly_v3",
                Alart = "alart",
                Aleid = "aleid",
                Axwrt = "axwrt",
                BasisCid = "basis_cid",
                BeeswaxAuctionID = "beeswax_auction_id",
                CampaignID = "campaign_id",
                City = "city",
                Clickid = "clickid",
                Clid = "clid",
                CompanyName = "company_name",
                Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
                Country = "country",
                CustomProperties = new Dictionary<string, CustomProperty?>()
                {
                    { "foo", "string" },
                },
                DateOfBirth = "date_of_birth",
                Dclid = "dclid",
                Email = "email",
                Epik = "epik",
                ExternalID = "external_id",
                Fbc = "fbc",
                Fbclid = "fbclid",
                Fbp = "fbp",
                FirstName = "first_name",
                GadSource = "gad_source",
                Gbraid = "gbraid",
                GcRefID = "gc_ref_id",
                Gclid = "gclid",
                Gender = "gender",
                Graid = "graid",
                Grclid = "grclid",
                ImRef = "im_ref",
                IP = "ip",
                Irclickid = "irclickid",
                IsBot = "string",
                JobTitle = "job_title",
                KatalysOfferID = "katalys_offer_id",
                KatalysPublisherID = "katalys_publisher_id",
                KatalysTransactionID = "katalys_transaction_id",
                LastName = "last_name",
                LiFatID = "li_fat_id",
                Msclkid = "msclkid",
                Ndclid = "ndclid",
                ObClickID = "ob_click_id",
                Oppref = "oppref",
                PhoneNumber = "string",
                Qclid = "qclid",
                RdtCid = "rdt_cid",
                Referrer = "referrer",
                ReferringDomain = "referring_domain",
                RenshuUid = "renshu_uid",
                Sacid = "sacid",
                Sccid = "sccid",
                Sid = "sid",
                State = "state",
                Ttclid = "ttclid",
                TtdImpressionID = "ttd_impression_id",
                Twclid = "twclid",
                UserAgent = "user_agent",
                UserAgentFullList = "user_agent_full_list",
                UtmCampaign = "utm_campaign",
                UtmContent = "utm_content",
                UtmMedium = "utm_medium",
                UtmName = "utm_name",
                UtmSource = "utm_source",
                UtmTerm = "utm_term",
                ViantClickID = "viant_click_id",
                ViantImpressionID = "viant_impression_id",
                Wbraid = "wbraid",
                Ylpcid = "ylpcid",
                Zip = "string",
            },
            VisitorID = "P",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Event>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedDistinctID = "P";
        string expectedEventValue = "P";
        DefaultProperties expectedDefaultProperties = new()
        {
            _EfTransactionID = "_ef_transaction_id",
            ActiveDuration = 0,
            AdID = "ad_id",
            AdTouchAdID = "ad_touch_ad_id",
            AdTouchAdsetID = "ad_touch_adset_id",
            AdTouchCampaignID = "ad_touch_campaign_id",
            AdTouchPlatform = "ad_touch_platform",
            AdTouchSource = "ad_touch_source",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            BrowserLanguage = "browser_language",
            BrowserName = "browser_name",
            BrowserVersion = "browser_version",
            CampaignID = "campaign_id",
            Clickid = "clickid",
            Clid = "clid",
            CpuArchitecture = "cpu_architecture",
            CurrentUrl = "current_url",
            Dclid = "dclid",
            DeviceModel = "device_model",
            DeviceType = "device_type",
            DeviceVendor = "device_vendor",
            Duration = 0,
            Encoding = "encoding",
            EngineName = "engine_name",
            EngineVersion = "engine_version",
            Epik = "epik",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            Fv = true,
            GadCampaignid = "gad_campaignid",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Graid = "graid",
            Grclid = "grclid",
            Host = "host",
            Iframe = true,
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            NewS = true,
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            OsName = "os_name",
            OsVersion = "os_version",
            OursAd = "ours_ad",
            PageHash = 0,
            Pathname = "pathname",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            ReceivedAt = "received_at",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            ScreenHeight = 0,
            ScreenWidth = 0,
            SessionCount = 0,
            Sid = "sid",
            Sr = "sr",
            Title = "title",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            Uafvl = "uafvl",
            UserAgent = "user_agent",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmID = "utm_id",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            Version = "version",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Webview = true,
            Ylpcid = "ylpcid",
        };
        string expectedEmail = "P";
        Dictionary<string, EventProperty?> expectedEventProperties = new() { { "foo", "string" } };
        string expectedExternalID = "P";
        IdentityContext expectedIdentityContext = new() { IP = "ip", UserAgent = "userAgent" };
        double expectedTime = 0;
        string expectedUserID = "P";
        UserProperties expectedUserProperties = new()
        {
            _EfTransactionID = "_ef_transaction_id",
            AdID = "ad_id",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            CampaignID = "campaign_id",
            City = "city",
            Clickid = "clickid",
            Clid = "clid",
            CompanyName = "company_name",
            Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
            Country = "country",
            CustomProperties = new Dictionary<string, CustomProperty?>() { { "foo", "string" } },
            DateOfBirth = "date_of_birth",
            Dclid = "dclid",
            Email = "email",
            Epik = "epik",
            ExternalID = "external_id",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            FirstName = "first_name",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Gender = "gender",
            Graid = "graid",
            Grclid = "grclid",
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            JobTitle = "job_title",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LastName = "last_name",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            PhoneNumber = "string",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            Sid = "sid",
            State = "state",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            UserAgent = "user_agent",
            UserAgentFullList = "user_agent_full_list",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Ylpcid = "ylpcid",
            Zip = "string",
        };
        string expectedVisitorID = "P";

        Assert.Equal(expectedDistinctID, deserialized.DistinctID);
        Assert.Equal(expectedEventValue, deserialized.EventValue);
        Assert.Equal(expectedDefaultProperties, deserialized.DefaultProperties);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.NotNull(deserialized.EventProperties);
        Assert.Equal(expectedEventProperties.Count, deserialized.EventProperties.Count);
        foreach (var item in expectedEventProperties)
        {
            Assert.True(deserialized.EventProperties.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.EventProperties[item.Key]);
        }
        Assert.Equal(expectedExternalID, deserialized.ExternalID);
        Assert.Equal(expectedIdentityContext, deserialized.IdentityContext);
        Assert.Equal(expectedTime, deserialized.Time);
        Assert.Equal(expectedUserID, deserialized.UserID);
        Assert.Equal(expectedUserProperties, deserialized.UserProperties);
        Assert.Equal(expectedVisitorID, deserialized.VisitorID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Event
        {
            DistinctID = "P",
            EventValue = "P",
            DefaultProperties = new()
            {
                _EfTransactionID = "_ef_transaction_id",
                ActiveDuration = 0,
                AdID = "ad_id",
                AdTouchAdID = "ad_touch_ad_id",
                AdTouchAdsetID = "ad_touch_adset_id",
                AdTouchCampaignID = "ad_touch_campaign_id",
                AdTouchPlatform = "ad_touch_platform",
                AdTouchSource = "ad_touch_source",
                Adct = "adct",
                AdmitadUid = "admitad_uid",
                AdsetID = "adset_id",
                AffiliatlyV3 = "affiliatly_v3",
                Alart = "alart",
                Aleid = "aleid",
                Axwrt = "axwrt",
                BasisCid = "basis_cid",
                BeeswaxAuctionID = "beeswax_auction_id",
                BrowserLanguage = "browser_language",
                BrowserName = "browser_name",
                BrowserVersion = "browser_version",
                CampaignID = "campaign_id",
                Clickid = "clickid",
                Clid = "clid",
                CpuArchitecture = "cpu_architecture",
                CurrentUrl = "current_url",
                Dclid = "dclid",
                DeviceModel = "device_model",
                DeviceType = "device_type",
                DeviceVendor = "device_vendor",
                Duration = 0,
                Encoding = "encoding",
                EngineName = "engine_name",
                EngineVersion = "engine_version",
                Epik = "epik",
                Fbc = "fbc",
                Fbclid = "fbclid",
                Fbp = "fbp",
                Fv = true,
                GadCampaignid = "gad_campaignid",
                GadSource = "gad_source",
                Gbraid = "gbraid",
                GcRefID = "gc_ref_id",
                Gclid = "gclid",
                Graid = "graid",
                Grclid = "grclid",
                Host = "host",
                Iframe = true,
                ImRef = "im_ref",
                IP = "ip",
                Irclickid = "irclickid",
                IsBot = "string",
                KatalysOfferID = "katalys_offer_id",
                KatalysPublisherID = "katalys_publisher_id",
                KatalysTransactionID = "katalys_transaction_id",
                LiFatID = "li_fat_id",
                Msclkid = "msclkid",
                Ndclid = "ndclid",
                NewS = true,
                ObClickID = "ob_click_id",
                Oppref = "oppref",
                OsName = "os_name",
                OsVersion = "os_version",
                OursAd = "ours_ad",
                PageHash = 0,
                Pathname = "pathname",
                Qclid = "qclid",
                RdtCid = "rdt_cid",
                ReceivedAt = "received_at",
                Referrer = "referrer",
                ReferringDomain = "referring_domain",
                RenshuUid = "renshu_uid",
                Sacid = "sacid",
                Sccid = "sccid",
                ScreenHeight = 0,
                ScreenWidth = 0,
                SessionCount = 0,
                Sid = "sid",
                Sr = "sr",
                Title = "title",
                Ttclid = "ttclid",
                TtdImpressionID = "ttd_impression_id",
                Twclid = "twclid",
                Uafvl = "uafvl",
                UserAgent = "user_agent",
                UtmCampaign = "utm_campaign",
                UtmContent = "utm_content",
                UtmID = "utm_id",
                UtmMedium = "utm_medium",
                UtmName = "utm_name",
                UtmSource = "utm_source",
                UtmTerm = "utm_term",
                Version = "version",
                ViantClickID = "viant_click_id",
                ViantImpressionID = "viant_impression_id",
                Wbraid = "wbraid",
                Webview = true,
                Ylpcid = "ylpcid",
            },
            Email = "P",
            EventProperties = new Dictionary<string, EventProperty?>() { { "foo", "string" } },
            ExternalID = "P",
            IdentityContext = new() { IP = "ip", UserAgent = "userAgent" },
            Time = 0,
            UserID = "P",
            UserProperties = new()
            {
                _EfTransactionID = "_ef_transaction_id",
                AdID = "ad_id",
                Adct = "adct",
                AdmitadUid = "admitad_uid",
                AdsetID = "adset_id",
                AffiliatlyV3 = "affiliatly_v3",
                Alart = "alart",
                Aleid = "aleid",
                Axwrt = "axwrt",
                BasisCid = "basis_cid",
                BeeswaxAuctionID = "beeswax_auction_id",
                CampaignID = "campaign_id",
                City = "city",
                Clickid = "clickid",
                Clid = "clid",
                CompanyName = "company_name",
                Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
                Country = "country",
                CustomProperties = new Dictionary<string, CustomProperty?>()
                {
                    { "foo", "string" },
                },
                DateOfBirth = "date_of_birth",
                Dclid = "dclid",
                Email = "email",
                Epik = "epik",
                ExternalID = "external_id",
                Fbc = "fbc",
                Fbclid = "fbclid",
                Fbp = "fbp",
                FirstName = "first_name",
                GadSource = "gad_source",
                Gbraid = "gbraid",
                GcRefID = "gc_ref_id",
                Gclid = "gclid",
                Gender = "gender",
                Graid = "graid",
                Grclid = "grclid",
                ImRef = "im_ref",
                IP = "ip",
                Irclickid = "irclickid",
                IsBot = "string",
                JobTitle = "job_title",
                KatalysOfferID = "katalys_offer_id",
                KatalysPublisherID = "katalys_publisher_id",
                KatalysTransactionID = "katalys_transaction_id",
                LastName = "last_name",
                LiFatID = "li_fat_id",
                Msclkid = "msclkid",
                Ndclid = "ndclid",
                ObClickID = "ob_click_id",
                Oppref = "oppref",
                PhoneNumber = "string",
                Qclid = "qclid",
                RdtCid = "rdt_cid",
                Referrer = "referrer",
                ReferringDomain = "referring_domain",
                RenshuUid = "renshu_uid",
                Sacid = "sacid",
                Sccid = "sccid",
                Sid = "sid",
                State = "state",
                Ttclid = "ttclid",
                TtdImpressionID = "ttd_impression_id",
                Twclid = "twclid",
                UserAgent = "user_agent",
                UserAgentFullList = "user_agent_full_list",
                UtmCampaign = "utm_campaign",
                UtmContent = "utm_content",
                UtmMedium = "utm_medium",
                UtmName = "utm_name",
                UtmSource = "utm_source",
                UtmTerm = "utm_term",
                ViantClickID = "viant_click_id",
                ViantImpressionID = "viant_impression_id",
                Wbraid = "wbraid",
                Ylpcid = "ylpcid",
                Zip = "string",
            },
            VisitorID = "P",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Event { DistinctID = "P", EventValue = "P" };

        Assert.Null(model.DefaultProperties);
        Assert.False(model.RawData.ContainsKey("defaultProperties"));
        Assert.Null(model.Email);
        Assert.False(model.RawData.ContainsKey("email"));
        Assert.Null(model.EventProperties);
        Assert.False(model.RawData.ContainsKey("eventProperties"));
        Assert.Null(model.ExternalID);
        Assert.False(model.RawData.ContainsKey("externalId"));
        Assert.Null(model.IdentityContext);
        Assert.False(model.RawData.ContainsKey("identityContext"));
        Assert.Null(model.Time);
        Assert.False(model.RawData.ContainsKey("time"));
        Assert.Null(model.UserID);
        Assert.False(model.RawData.ContainsKey("userId"));
        Assert.Null(model.UserProperties);
        Assert.False(model.RawData.ContainsKey("userProperties"));
        Assert.Null(model.VisitorID);
        Assert.False(model.RawData.ContainsKey("visitorId"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Event { DistinctID = "P", EventValue = "P" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Event
        {
            DistinctID = "P",
            EventValue = "P",

            DefaultProperties = null,
            Email = null,
            EventProperties = null,
            ExternalID = null,
            IdentityContext = null,
            Time = null,
            UserID = null,
            UserProperties = null,
            VisitorID = null,
        };

        Assert.Null(model.DefaultProperties);
        Assert.True(model.RawData.ContainsKey("defaultProperties"));
        Assert.Null(model.Email);
        Assert.True(model.RawData.ContainsKey("email"));
        Assert.Null(model.EventProperties);
        Assert.True(model.RawData.ContainsKey("eventProperties"));
        Assert.Null(model.ExternalID);
        Assert.True(model.RawData.ContainsKey("externalId"));
        Assert.Null(model.IdentityContext);
        Assert.True(model.RawData.ContainsKey("identityContext"));
        Assert.Null(model.Time);
        Assert.True(model.RawData.ContainsKey("time"));
        Assert.Null(model.UserID);
        Assert.True(model.RawData.ContainsKey("userId"));
        Assert.Null(model.UserProperties);
        Assert.True(model.RawData.ContainsKey("userProperties"));
        Assert.Null(model.VisitorID);
        Assert.True(model.RawData.ContainsKey("visitorId"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Event
        {
            DistinctID = "P",
            EventValue = "P",

            DefaultProperties = null,
            Email = null,
            EventProperties = null,
            ExternalID = null,
            IdentityContext = null,
            Time = null,
            UserID = null,
            UserProperties = null,
            VisitorID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Event
        {
            DistinctID = "P",
            EventValue = "P",
            DefaultProperties = new()
            {
                _EfTransactionID = "_ef_transaction_id",
                ActiveDuration = 0,
                AdID = "ad_id",
                AdTouchAdID = "ad_touch_ad_id",
                AdTouchAdsetID = "ad_touch_adset_id",
                AdTouchCampaignID = "ad_touch_campaign_id",
                AdTouchPlatform = "ad_touch_platform",
                AdTouchSource = "ad_touch_source",
                Adct = "adct",
                AdmitadUid = "admitad_uid",
                AdsetID = "adset_id",
                AffiliatlyV3 = "affiliatly_v3",
                Alart = "alart",
                Aleid = "aleid",
                Axwrt = "axwrt",
                BasisCid = "basis_cid",
                BeeswaxAuctionID = "beeswax_auction_id",
                BrowserLanguage = "browser_language",
                BrowserName = "browser_name",
                BrowserVersion = "browser_version",
                CampaignID = "campaign_id",
                Clickid = "clickid",
                Clid = "clid",
                CpuArchitecture = "cpu_architecture",
                CurrentUrl = "current_url",
                Dclid = "dclid",
                DeviceModel = "device_model",
                DeviceType = "device_type",
                DeviceVendor = "device_vendor",
                Duration = 0,
                Encoding = "encoding",
                EngineName = "engine_name",
                EngineVersion = "engine_version",
                Epik = "epik",
                Fbc = "fbc",
                Fbclid = "fbclid",
                Fbp = "fbp",
                Fv = true,
                GadCampaignid = "gad_campaignid",
                GadSource = "gad_source",
                Gbraid = "gbraid",
                GcRefID = "gc_ref_id",
                Gclid = "gclid",
                Graid = "graid",
                Grclid = "grclid",
                Host = "host",
                Iframe = true,
                ImRef = "im_ref",
                IP = "ip",
                Irclickid = "irclickid",
                IsBot = "string",
                KatalysOfferID = "katalys_offer_id",
                KatalysPublisherID = "katalys_publisher_id",
                KatalysTransactionID = "katalys_transaction_id",
                LiFatID = "li_fat_id",
                Msclkid = "msclkid",
                Ndclid = "ndclid",
                NewS = true,
                ObClickID = "ob_click_id",
                Oppref = "oppref",
                OsName = "os_name",
                OsVersion = "os_version",
                OursAd = "ours_ad",
                PageHash = 0,
                Pathname = "pathname",
                Qclid = "qclid",
                RdtCid = "rdt_cid",
                ReceivedAt = "received_at",
                Referrer = "referrer",
                ReferringDomain = "referring_domain",
                RenshuUid = "renshu_uid",
                Sacid = "sacid",
                Sccid = "sccid",
                ScreenHeight = 0,
                ScreenWidth = 0,
                SessionCount = 0,
                Sid = "sid",
                Sr = "sr",
                Title = "title",
                Ttclid = "ttclid",
                TtdImpressionID = "ttd_impression_id",
                Twclid = "twclid",
                Uafvl = "uafvl",
                UserAgent = "user_agent",
                UtmCampaign = "utm_campaign",
                UtmContent = "utm_content",
                UtmID = "utm_id",
                UtmMedium = "utm_medium",
                UtmName = "utm_name",
                UtmSource = "utm_source",
                UtmTerm = "utm_term",
                Version = "version",
                ViantClickID = "viant_click_id",
                ViantImpressionID = "viant_impression_id",
                Wbraid = "wbraid",
                Webview = true,
                Ylpcid = "ylpcid",
            },
            Email = "P",
            EventProperties = new Dictionary<string, EventProperty?>() { { "foo", "string" } },
            ExternalID = "P",
            IdentityContext = new() { IP = "ip", UserAgent = "userAgent" },
            Time = 0,
            UserID = "P",
            UserProperties = new()
            {
                _EfTransactionID = "_ef_transaction_id",
                AdID = "ad_id",
                Adct = "adct",
                AdmitadUid = "admitad_uid",
                AdsetID = "adset_id",
                AffiliatlyV3 = "affiliatly_v3",
                Alart = "alart",
                Aleid = "aleid",
                Axwrt = "axwrt",
                BasisCid = "basis_cid",
                BeeswaxAuctionID = "beeswax_auction_id",
                CampaignID = "campaign_id",
                City = "city",
                Clickid = "clickid",
                Clid = "clid",
                CompanyName = "company_name",
                Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
                Country = "country",
                CustomProperties = new Dictionary<string, CustomProperty?>()
                {
                    { "foo", "string" },
                },
                DateOfBirth = "date_of_birth",
                Dclid = "dclid",
                Email = "email",
                Epik = "epik",
                ExternalID = "external_id",
                Fbc = "fbc",
                Fbclid = "fbclid",
                Fbp = "fbp",
                FirstName = "first_name",
                GadSource = "gad_source",
                Gbraid = "gbraid",
                GcRefID = "gc_ref_id",
                Gclid = "gclid",
                Gender = "gender",
                Graid = "graid",
                Grclid = "grclid",
                ImRef = "im_ref",
                IP = "ip",
                Irclickid = "irclickid",
                IsBot = "string",
                JobTitle = "job_title",
                KatalysOfferID = "katalys_offer_id",
                KatalysPublisherID = "katalys_publisher_id",
                KatalysTransactionID = "katalys_transaction_id",
                LastName = "last_name",
                LiFatID = "li_fat_id",
                Msclkid = "msclkid",
                Ndclid = "ndclid",
                ObClickID = "ob_click_id",
                Oppref = "oppref",
                PhoneNumber = "string",
                Qclid = "qclid",
                RdtCid = "rdt_cid",
                Referrer = "referrer",
                ReferringDomain = "referring_domain",
                RenshuUid = "renshu_uid",
                Sacid = "sacid",
                Sccid = "sccid",
                Sid = "sid",
                State = "state",
                Ttclid = "ttclid",
                TtdImpressionID = "ttd_impression_id",
                Twclid = "twclid",
                UserAgent = "user_agent",
                UserAgentFullList = "user_agent_full_list",
                UtmCampaign = "utm_campaign",
                UtmContent = "utm_content",
                UtmMedium = "utm_medium",
                UtmName = "utm_name",
                UtmSource = "utm_source",
                UtmTerm = "utm_term",
                ViantClickID = "viant_click_id",
                ViantImpressionID = "viant_impression_id",
                Wbraid = "wbraid",
                Ylpcid = "ylpcid",
                Zip = "string",
            },
            VisitorID = "P",
        };

        Event copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DefaultPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DefaultProperties
        {
            _EfTransactionID = "_ef_transaction_id",
            ActiveDuration = 0,
            AdID = "ad_id",
            AdTouchAdID = "ad_touch_ad_id",
            AdTouchAdsetID = "ad_touch_adset_id",
            AdTouchCampaignID = "ad_touch_campaign_id",
            AdTouchPlatform = "ad_touch_platform",
            AdTouchSource = "ad_touch_source",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            BrowserLanguage = "browser_language",
            BrowserName = "browser_name",
            BrowserVersion = "browser_version",
            CampaignID = "campaign_id",
            Clickid = "clickid",
            Clid = "clid",
            CpuArchitecture = "cpu_architecture",
            CurrentUrl = "current_url",
            Dclid = "dclid",
            DeviceModel = "device_model",
            DeviceType = "device_type",
            DeviceVendor = "device_vendor",
            Duration = 0,
            Encoding = "encoding",
            EngineName = "engine_name",
            EngineVersion = "engine_version",
            Epik = "epik",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            Fv = true,
            GadCampaignid = "gad_campaignid",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Graid = "graid",
            Grclid = "grclid",
            Host = "host",
            Iframe = true,
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            NewS = true,
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            OsName = "os_name",
            OsVersion = "os_version",
            OursAd = "ours_ad",
            PageHash = 0,
            Pathname = "pathname",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            ReceivedAt = "received_at",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            ScreenHeight = 0,
            ScreenWidth = 0,
            SessionCount = 0,
            Sid = "sid",
            Sr = "sr",
            Title = "title",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            Uafvl = "uafvl",
            UserAgent = "user_agent",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmID = "utm_id",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            Version = "version",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Webview = true,
            Ylpcid = "ylpcid",
        };

        string expected_EfTransactionID = "_ef_transaction_id";
        double expectedActiveDuration = 0;
        string expectedAdID = "ad_id";
        string expectedAdTouchAdID = "ad_touch_ad_id";
        string expectedAdTouchAdsetID = "ad_touch_adset_id";
        string expectedAdTouchCampaignID = "ad_touch_campaign_id";
        string expectedAdTouchPlatform = "ad_touch_platform";
        string expectedAdTouchSource = "ad_touch_source";
        string expectedAdct = "adct";
        string expectedAdmitadUid = "admitad_uid";
        string expectedAdsetID = "adset_id";
        string expectedAffiliatlyV3 = "affiliatly_v3";
        string expectedAlart = "alart";
        string expectedAleid = "aleid";
        string expectedAxwrt = "axwrt";
        string expectedBasisCid = "basis_cid";
        string expectedBeeswaxAuctionID = "beeswax_auction_id";
        string expectedBrowserLanguage = "browser_language";
        string expectedBrowserName = "browser_name";
        string expectedBrowserVersion = "browser_version";
        string expectedCampaignID = "campaign_id";
        string expectedClickid = "clickid";
        string expectedClid = "clid";
        string expectedCpuArchitecture = "cpu_architecture";
        string expectedCurrentUrl = "current_url";
        string expectedDclid = "dclid";
        string expectedDeviceModel = "device_model";
        string expectedDeviceType = "device_type";
        string expectedDeviceVendor = "device_vendor";
        double expectedDuration = 0;
        string expectedEncoding = "encoding";
        string expectedEngineName = "engine_name";
        string expectedEngineVersion = "engine_version";
        string expectedEpik = "epik";
        string expectedFbc = "fbc";
        string expectedFbclid = "fbclid";
        string expectedFbp = "fbp";
        bool expectedFv = true;
        string expectedGadCampaignid = "gad_campaignid";
        string expectedGadSource = "gad_source";
        string expectedGbraid = "gbraid";
        string expectedGcRefID = "gc_ref_id";
        string expectedGclid = "gclid";
        string expectedGraid = "graid";
        string expectedGrclid = "grclid";
        string expectedHost = "host";
        bool expectedIframe = true;
        string expectedImRef = "im_ref";
        string expectedIP = "ip";
        string expectedIrclickid = "irclickid";
        IsBot expectedIsBot = "string";
        string expectedKatalysOfferID = "katalys_offer_id";
        string expectedKatalysPublisherID = "katalys_publisher_id";
        string expectedKatalysTransactionID = "katalys_transaction_id";
        string expectedLiFatID = "li_fat_id";
        string expectedMsclkid = "msclkid";
        string expectedNdclid = "ndclid";
        bool expectedNewS = true;
        string expectedObClickID = "ob_click_id";
        string expectedOppref = "oppref";
        string expectedOsName = "os_name";
        string expectedOsVersion = "os_version";
        string expectedOursAd = "ours_ad";
        double expectedPageHash = 0;
        string expectedPathname = "pathname";
        string expectedQclid = "qclid";
        string expectedRdtCid = "rdt_cid";
        string expectedReceivedAt = "received_at";
        string expectedReferrer = "referrer";
        string expectedReferringDomain = "referring_domain";
        string expectedRenshuUid = "renshu_uid";
        string expectedSacid = "sacid";
        string expectedSccid = "sccid";
        double expectedScreenHeight = 0;
        double expectedScreenWidth = 0;
        double expectedSessionCount = 0;
        string expectedSid = "sid";
        string expectedSr = "sr";
        string expectedTitle = "title";
        string expectedTtclid = "ttclid";
        string expectedTtdImpressionID = "ttd_impression_id";
        string expectedTwclid = "twclid";
        string expectedUafvl = "uafvl";
        string expectedUserAgent = "user_agent";
        string expectedUtmCampaign = "utm_campaign";
        string expectedUtmContent = "utm_content";
        string expectedUtmID = "utm_id";
        string expectedUtmMedium = "utm_medium";
        string expectedUtmName = "utm_name";
        string expectedUtmSource = "utm_source";
        string expectedUtmTerm = "utm_term";
        string expectedVersion = "version";
        string expectedViantClickID = "viant_click_id";
        string expectedViantImpressionID = "viant_impression_id";
        string expectedWbraid = "wbraid";
        bool expectedWebview = true;
        string expectedYlpcid = "ylpcid";

        Assert.Equal(expected_EfTransactionID, model._EfTransactionID);
        Assert.Equal(expectedActiveDuration, model.ActiveDuration);
        Assert.Equal(expectedAdID, model.AdID);
        Assert.Equal(expectedAdTouchAdID, model.AdTouchAdID);
        Assert.Equal(expectedAdTouchAdsetID, model.AdTouchAdsetID);
        Assert.Equal(expectedAdTouchCampaignID, model.AdTouchCampaignID);
        Assert.Equal(expectedAdTouchPlatform, model.AdTouchPlatform);
        Assert.Equal(expectedAdTouchSource, model.AdTouchSource);
        Assert.Equal(expectedAdct, model.Adct);
        Assert.Equal(expectedAdmitadUid, model.AdmitadUid);
        Assert.Equal(expectedAdsetID, model.AdsetID);
        Assert.Equal(expectedAffiliatlyV3, model.AffiliatlyV3);
        Assert.Equal(expectedAlart, model.Alart);
        Assert.Equal(expectedAleid, model.Aleid);
        Assert.Equal(expectedAxwrt, model.Axwrt);
        Assert.Equal(expectedBasisCid, model.BasisCid);
        Assert.Equal(expectedBeeswaxAuctionID, model.BeeswaxAuctionID);
        Assert.Equal(expectedBrowserLanguage, model.BrowserLanguage);
        Assert.Equal(expectedBrowserName, model.BrowserName);
        Assert.Equal(expectedBrowserVersion, model.BrowserVersion);
        Assert.Equal(expectedCampaignID, model.CampaignID);
        Assert.Equal(expectedClickid, model.Clickid);
        Assert.Equal(expectedClid, model.Clid);
        Assert.Equal(expectedCpuArchitecture, model.CpuArchitecture);
        Assert.Equal(expectedCurrentUrl, model.CurrentUrl);
        Assert.Equal(expectedDclid, model.Dclid);
        Assert.Equal(expectedDeviceModel, model.DeviceModel);
        Assert.Equal(expectedDeviceType, model.DeviceType);
        Assert.Equal(expectedDeviceVendor, model.DeviceVendor);
        Assert.Equal(expectedDuration, model.Duration);
        Assert.Equal(expectedEncoding, model.Encoding);
        Assert.Equal(expectedEngineName, model.EngineName);
        Assert.Equal(expectedEngineVersion, model.EngineVersion);
        Assert.Equal(expectedEpik, model.Epik);
        Assert.Equal(expectedFbc, model.Fbc);
        Assert.Equal(expectedFbclid, model.Fbclid);
        Assert.Equal(expectedFbp, model.Fbp);
        Assert.Equal(expectedFv, model.Fv);
        Assert.Equal(expectedGadCampaignid, model.GadCampaignid);
        Assert.Equal(expectedGadSource, model.GadSource);
        Assert.Equal(expectedGbraid, model.Gbraid);
        Assert.Equal(expectedGcRefID, model.GcRefID);
        Assert.Equal(expectedGclid, model.Gclid);
        Assert.Equal(expectedGraid, model.Graid);
        Assert.Equal(expectedGrclid, model.Grclid);
        Assert.Equal(expectedHost, model.Host);
        Assert.Equal(expectedIframe, model.Iframe);
        Assert.Equal(expectedImRef, model.ImRef);
        Assert.Equal(expectedIP, model.IP);
        Assert.Equal(expectedIrclickid, model.Irclickid);
        Assert.Equal(expectedIsBot, model.IsBot);
        Assert.Equal(expectedKatalysOfferID, model.KatalysOfferID);
        Assert.Equal(expectedKatalysPublisherID, model.KatalysPublisherID);
        Assert.Equal(expectedKatalysTransactionID, model.KatalysTransactionID);
        Assert.Equal(expectedLiFatID, model.LiFatID);
        Assert.Equal(expectedMsclkid, model.Msclkid);
        Assert.Equal(expectedNdclid, model.Ndclid);
        Assert.Equal(expectedNewS, model.NewS);
        Assert.Equal(expectedObClickID, model.ObClickID);
        Assert.Equal(expectedOppref, model.Oppref);
        Assert.Equal(expectedOsName, model.OsName);
        Assert.Equal(expectedOsVersion, model.OsVersion);
        Assert.Equal(expectedOursAd, model.OursAd);
        Assert.Equal(expectedPageHash, model.PageHash);
        Assert.Equal(expectedPathname, model.Pathname);
        Assert.Equal(expectedQclid, model.Qclid);
        Assert.Equal(expectedRdtCid, model.RdtCid);
        Assert.Equal(expectedReceivedAt, model.ReceivedAt);
        Assert.Equal(expectedReferrer, model.Referrer);
        Assert.Equal(expectedReferringDomain, model.ReferringDomain);
        Assert.Equal(expectedRenshuUid, model.RenshuUid);
        Assert.Equal(expectedSacid, model.Sacid);
        Assert.Equal(expectedSccid, model.Sccid);
        Assert.Equal(expectedScreenHeight, model.ScreenHeight);
        Assert.Equal(expectedScreenWidth, model.ScreenWidth);
        Assert.Equal(expectedSessionCount, model.SessionCount);
        Assert.Equal(expectedSid, model.Sid);
        Assert.Equal(expectedSr, model.Sr);
        Assert.Equal(expectedTitle, model.Title);
        Assert.Equal(expectedTtclid, model.Ttclid);
        Assert.Equal(expectedTtdImpressionID, model.TtdImpressionID);
        Assert.Equal(expectedTwclid, model.Twclid);
        Assert.Equal(expectedUafvl, model.Uafvl);
        Assert.Equal(expectedUserAgent, model.UserAgent);
        Assert.Equal(expectedUtmCampaign, model.UtmCampaign);
        Assert.Equal(expectedUtmContent, model.UtmContent);
        Assert.Equal(expectedUtmID, model.UtmID);
        Assert.Equal(expectedUtmMedium, model.UtmMedium);
        Assert.Equal(expectedUtmName, model.UtmName);
        Assert.Equal(expectedUtmSource, model.UtmSource);
        Assert.Equal(expectedUtmTerm, model.UtmTerm);
        Assert.Equal(expectedVersion, model.Version);
        Assert.Equal(expectedViantClickID, model.ViantClickID);
        Assert.Equal(expectedViantImpressionID, model.ViantImpressionID);
        Assert.Equal(expectedWbraid, model.Wbraid);
        Assert.Equal(expectedWebview, model.Webview);
        Assert.Equal(expectedYlpcid, model.Ylpcid);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DefaultProperties
        {
            _EfTransactionID = "_ef_transaction_id",
            ActiveDuration = 0,
            AdID = "ad_id",
            AdTouchAdID = "ad_touch_ad_id",
            AdTouchAdsetID = "ad_touch_adset_id",
            AdTouchCampaignID = "ad_touch_campaign_id",
            AdTouchPlatform = "ad_touch_platform",
            AdTouchSource = "ad_touch_source",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            BrowserLanguage = "browser_language",
            BrowserName = "browser_name",
            BrowserVersion = "browser_version",
            CampaignID = "campaign_id",
            Clickid = "clickid",
            Clid = "clid",
            CpuArchitecture = "cpu_architecture",
            CurrentUrl = "current_url",
            Dclid = "dclid",
            DeviceModel = "device_model",
            DeviceType = "device_type",
            DeviceVendor = "device_vendor",
            Duration = 0,
            Encoding = "encoding",
            EngineName = "engine_name",
            EngineVersion = "engine_version",
            Epik = "epik",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            Fv = true,
            GadCampaignid = "gad_campaignid",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Graid = "graid",
            Grclid = "grclid",
            Host = "host",
            Iframe = true,
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            NewS = true,
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            OsName = "os_name",
            OsVersion = "os_version",
            OursAd = "ours_ad",
            PageHash = 0,
            Pathname = "pathname",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            ReceivedAt = "received_at",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            ScreenHeight = 0,
            ScreenWidth = 0,
            SessionCount = 0,
            Sid = "sid",
            Sr = "sr",
            Title = "title",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            Uafvl = "uafvl",
            UserAgent = "user_agent",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmID = "utm_id",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            Version = "version",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Webview = true,
            Ylpcid = "ylpcid",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DefaultProperties>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DefaultProperties
        {
            _EfTransactionID = "_ef_transaction_id",
            ActiveDuration = 0,
            AdID = "ad_id",
            AdTouchAdID = "ad_touch_ad_id",
            AdTouchAdsetID = "ad_touch_adset_id",
            AdTouchCampaignID = "ad_touch_campaign_id",
            AdTouchPlatform = "ad_touch_platform",
            AdTouchSource = "ad_touch_source",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            BrowserLanguage = "browser_language",
            BrowserName = "browser_name",
            BrowserVersion = "browser_version",
            CampaignID = "campaign_id",
            Clickid = "clickid",
            Clid = "clid",
            CpuArchitecture = "cpu_architecture",
            CurrentUrl = "current_url",
            Dclid = "dclid",
            DeviceModel = "device_model",
            DeviceType = "device_type",
            DeviceVendor = "device_vendor",
            Duration = 0,
            Encoding = "encoding",
            EngineName = "engine_name",
            EngineVersion = "engine_version",
            Epik = "epik",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            Fv = true,
            GadCampaignid = "gad_campaignid",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Graid = "graid",
            Grclid = "grclid",
            Host = "host",
            Iframe = true,
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            NewS = true,
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            OsName = "os_name",
            OsVersion = "os_version",
            OursAd = "ours_ad",
            PageHash = 0,
            Pathname = "pathname",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            ReceivedAt = "received_at",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            ScreenHeight = 0,
            ScreenWidth = 0,
            SessionCount = 0,
            Sid = "sid",
            Sr = "sr",
            Title = "title",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            Uafvl = "uafvl",
            UserAgent = "user_agent",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmID = "utm_id",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            Version = "version",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Webview = true,
            Ylpcid = "ylpcid",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DefaultProperties>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expected_EfTransactionID = "_ef_transaction_id";
        double expectedActiveDuration = 0;
        string expectedAdID = "ad_id";
        string expectedAdTouchAdID = "ad_touch_ad_id";
        string expectedAdTouchAdsetID = "ad_touch_adset_id";
        string expectedAdTouchCampaignID = "ad_touch_campaign_id";
        string expectedAdTouchPlatform = "ad_touch_platform";
        string expectedAdTouchSource = "ad_touch_source";
        string expectedAdct = "adct";
        string expectedAdmitadUid = "admitad_uid";
        string expectedAdsetID = "adset_id";
        string expectedAffiliatlyV3 = "affiliatly_v3";
        string expectedAlart = "alart";
        string expectedAleid = "aleid";
        string expectedAxwrt = "axwrt";
        string expectedBasisCid = "basis_cid";
        string expectedBeeswaxAuctionID = "beeswax_auction_id";
        string expectedBrowserLanguage = "browser_language";
        string expectedBrowserName = "browser_name";
        string expectedBrowserVersion = "browser_version";
        string expectedCampaignID = "campaign_id";
        string expectedClickid = "clickid";
        string expectedClid = "clid";
        string expectedCpuArchitecture = "cpu_architecture";
        string expectedCurrentUrl = "current_url";
        string expectedDclid = "dclid";
        string expectedDeviceModel = "device_model";
        string expectedDeviceType = "device_type";
        string expectedDeviceVendor = "device_vendor";
        double expectedDuration = 0;
        string expectedEncoding = "encoding";
        string expectedEngineName = "engine_name";
        string expectedEngineVersion = "engine_version";
        string expectedEpik = "epik";
        string expectedFbc = "fbc";
        string expectedFbclid = "fbclid";
        string expectedFbp = "fbp";
        bool expectedFv = true;
        string expectedGadCampaignid = "gad_campaignid";
        string expectedGadSource = "gad_source";
        string expectedGbraid = "gbraid";
        string expectedGcRefID = "gc_ref_id";
        string expectedGclid = "gclid";
        string expectedGraid = "graid";
        string expectedGrclid = "grclid";
        string expectedHost = "host";
        bool expectedIframe = true;
        string expectedImRef = "im_ref";
        string expectedIP = "ip";
        string expectedIrclickid = "irclickid";
        IsBot expectedIsBot = "string";
        string expectedKatalysOfferID = "katalys_offer_id";
        string expectedKatalysPublisherID = "katalys_publisher_id";
        string expectedKatalysTransactionID = "katalys_transaction_id";
        string expectedLiFatID = "li_fat_id";
        string expectedMsclkid = "msclkid";
        string expectedNdclid = "ndclid";
        bool expectedNewS = true;
        string expectedObClickID = "ob_click_id";
        string expectedOppref = "oppref";
        string expectedOsName = "os_name";
        string expectedOsVersion = "os_version";
        string expectedOursAd = "ours_ad";
        double expectedPageHash = 0;
        string expectedPathname = "pathname";
        string expectedQclid = "qclid";
        string expectedRdtCid = "rdt_cid";
        string expectedReceivedAt = "received_at";
        string expectedReferrer = "referrer";
        string expectedReferringDomain = "referring_domain";
        string expectedRenshuUid = "renshu_uid";
        string expectedSacid = "sacid";
        string expectedSccid = "sccid";
        double expectedScreenHeight = 0;
        double expectedScreenWidth = 0;
        double expectedSessionCount = 0;
        string expectedSid = "sid";
        string expectedSr = "sr";
        string expectedTitle = "title";
        string expectedTtclid = "ttclid";
        string expectedTtdImpressionID = "ttd_impression_id";
        string expectedTwclid = "twclid";
        string expectedUafvl = "uafvl";
        string expectedUserAgent = "user_agent";
        string expectedUtmCampaign = "utm_campaign";
        string expectedUtmContent = "utm_content";
        string expectedUtmID = "utm_id";
        string expectedUtmMedium = "utm_medium";
        string expectedUtmName = "utm_name";
        string expectedUtmSource = "utm_source";
        string expectedUtmTerm = "utm_term";
        string expectedVersion = "version";
        string expectedViantClickID = "viant_click_id";
        string expectedViantImpressionID = "viant_impression_id";
        string expectedWbraid = "wbraid";
        bool expectedWebview = true;
        string expectedYlpcid = "ylpcid";

        Assert.Equal(expected_EfTransactionID, deserialized._EfTransactionID);
        Assert.Equal(expectedActiveDuration, deserialized.ActiveDuration);
        Assert.Equal(expectedAdID, deserialized.AdID);
        Assert.Equal(expectedAdTouchAdID, deserialized.AdTouchAdID);
        Assert.Equal(expectedAdTouchAdsetID, deserialized.AdTouchAdsetID);
        Assert.Equal(expectedAdTouchCampaignID, deserialized.AdTouchCampaignID);
        Assert.Equal(expectedAdTouchPlatform, deserialized.AdTouchPlatform);
        Assert.Equal(expectedAdTouchSource, deserialized.AdTouchSource);
        Assert.Equal(expectedAdct, deserialized.Adct);
        Assert.Equal(expectedAdmitadUid, deserialized.AdmitadUid);
        Assert.Equal(expectedAdsetID, deserialized.AdsetID);
        Assert.Equal(expectedAffiliatlyV3, deserialized.AffiliatlyV3);
        Assert.Equal(expectedAlart, deserialized.Alart);
        Assert.Equal(expectedAleid, deserialized.Aleid);
        Assert.Equal(expectedAxwrt, deserialized.Axwrt);
        Assert.Equal(expectedBasisCid, deserialized.BasisCid);
        Assert.Equal(expectedBeeswaxAuctionID, deserialized.BeeswaxAuctionID);
        Assert.Equal(expectedBrowserLanguage, deserialized.BrowserLanguage);
        Assert.Equal(expectedBrowserName, deserialized.BrowserName);
        Assert.Equal(expectedBrowserVersion, deserialized.BrowserVersion);
        Assert.Equal(expectedCampaignID, deserialized.CampaignID);
        Assert.Equal(expectedClickid, deserialized.Clickid);
        Assert.Equal(expectedClid, deserialized.Clid);
        Assert.Equal(expectedCpuArchitecture, deserialized.CpuArchitecture);
        Assert.Equal(expectedCurrentUrl, deserialized.CurrentUrl);
        Assert.Equal(expectedDclid, deserialized.Dclid);
        Assert.Equal(expectedDeviceModel, deserialized.DeviceModel);
        Assert.Equal(expectedDeviceType, deserialized.DeviceType);
        Assert.Equal(expectedDeviceVendor, deserialized.DeviceVendor);
        Assert.Equal(expectedDuration, deserialized.Duration);
        Assert.Equal(expectedEncoding, deserialized.Encoding);
        Assert.Equal(expectedEngineName, deserialized.EngineName);
        Assert.Equal(expectedEngineVersion, deserialized.EngineVersion);
        Assert.Equal(expectedEpik, deserialized.Epik);
        Assert.Equal(expectedFbc, deserialized.Fbc);
        Assert.Equal(expectedFbclid, deserialized.Fbclid);
        Assert.Equal(expectedFbp, deserialized.Fbp);
        Assert.Equal(expectedFv, deserialized.Fv);
        Assert.Equal(expectedGadCampaignid, deserialized.GadCampaignid);
        Assert.Equal(expectedGadSource, deserialized.GadSource);
        Assert.Equal(expectedGbraid, deserialized.Gbraid);
        Assert.Equal(expectedGcRefID, deserialized.GcRefID);
        Assert.Equal(expectedGclid, deserialized.Gclid);
        Assert.Equal(expectedGraid, deserialized.Graid);
        Assert.Equal(expectedGrclid, deserialized.Grclid);
        Assert.Equal(expectedHost, deserialized.Host);
        Assert.Equal(expectedIframe, deserialized.Iframe);
        Assert.Equal(expectedImRef, deserialized.ImRef);
        Assert.Equal(expectedIP, deserialized.IP);
        Assert.Equal(expectedIrclickid, deserialized.Irclickid);
        Assert.Equal(expectedIsBot, deserialized.IsBot);
        Assert.Equal(expectedKatalysOfferID, deserialized.KatalysOfferID);
        Assert.Equal(expectedKatalysPublisherID, deserialized.KatalysPublisherID);
        Assert.Equal(expectedKatalysTransactionID, deserialized.KatalysTransactionID);
        Assert.Equal(expectedLiFatID, deserialized.LiFatID);
        Assert.Equal(expectedMsclkid, deserialized.Msclkid);
        Assert.Equal(expectedNdclid, deserialized.Ndclid);
        Assert.Equal(expectedNewS, deserialized.NewS);
        Assert.Equal(expectedObClickID, deserialized.ObClickID);
        Assert.Equal(expectedOppref, deserialized.Oppref);
        Assert.Equal(expectedOsName, deserialized.OsName);
        Assert.Equal(expectedOsVersion, deserialized.OsVersion);
        Assert.Equal(expectedOursAd, deserialized.OursAd);
        Assert.Equal(expectedPageHash, deserialized.PageHash);
        Assert.Equal(expectedPathname, deserialized.Pathname);
        Assert.Equal(expectedQclid, deserialized.Qclid);
        Assert.Equal(expectedRdtCid, deserialized.RdtCid);
        Assert.Equal(expectedReceivedAt, deserialized.ReceivedAt);
        Assert.Equal(expectedReferrer, deserialized.Referrer);
        Assert.Equal(expectedReferringDomain, deserialized.ReferringDomain);
        Assert.Equal(expectedRenshuUid, deserialized.RenshuUid);
        Assert.Equal(expectedSacid, deserialized.Sacid);
        Assert.Equal(expectedSccid, deserialized.Sccid);
        Assert.Equal(expectedScreenHeight, deserialized.ScreenHeight);
        Assert.Equal(expectedScreenWidth, deserialized.ScreenWidth);
        Assert.Equal(expectedSessionCount, deserialized.SessionCount);
        Assert.Equal(expectedSid, deserialized.Sid);
        Assert.Equal(expectedSr, deserialized.Sr);
        Assert.Equal(expectedTitle, deserialized.Title);
        Assert.Equal(expectedTtclid, deserialized.Ttclid);
        Assert.Equal(expectedTtdImpressionID, deserialized.TtdImpressionID);
        Assert.Equal(expectedTwclid, deserialized.Twclid);
        Assert.Equal(expectedUafvl, deserialized.Uafvl);
        Assert.Equal(expectedUserAgent, deserialized.UserAgent);
        Assert.Equal(expectedUtmCampaign, deserialized.UtmCampaign);
        Assert.Equal(expectedUtmContent, deserialized.UtmContent);
        Assert.Equal(expectedUtmID, deserialized.UtmID);
        Assert.Equal(expectedUtmMedium, deserialized.UtmMedium);
        Assert.Equal(expectedUtmName, deserialized.UtmName);
        Assert.Equal(expectedUtmSource, deserialized.UtmSource);
        Assert.Equal(expectedUtmTerm, deserialized.UtmTerm);
        Assert.Equal(expectedVersion, deserialized.Version);
        Assert.Equal(expectedViantClickID, deserialized.ViantClickID);
        Assert.Equal(expectedViantImpressionID, deserialized.ViantImpressionID);
        Assert.Equal(expectedWbraid, deserialized.Wbraid);
        Assert.Equal(expectedWebview, deserialized.Webview);
        Assert.Equal(expectedYlpcid, deserialized.Ylpcid);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DefaultProperties
        {
            _EfTransactionID = "_ef_transaction_id",
            ActiveDuration = 0,
            AdID = "ad_id",
            AdTouchAdID = "ad_touch_ad_id",
            AdTouchAdsetID = "ad_touch_adset_id",
            AdTouchCampaignID = "ad_touch_campaign_id",
            AdTouchPlatform = "ad_touch_platform",
            AdTouchSource = "ad_touch_source",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            BrowserLanguage = "browser_language",
            BrowserName = "browser_name",
            BrowserVersion = "browser_version",
            CampaignID = "campaign_id",
            Clickid = "clickid",
            Clid = "clid",
            CpuArchitecture = "cpu_architecture",
            CurrentUrl = "current_url",
            Dclid = "dclid",
            DeviceModel = "device_model",
            DeviceType = "device_type",
            DeviceVendor = "device_vendor",
            Duration = 0,
            Encoding = "encoding",
            EngineName = "engine_name",
            EngineVersion = "engine_version",
            Epik = "epik",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            Fv = true,
            GadCampaignid = "gad_campaignid",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Graid = "graid",
            Grclid = "grclid",
            Host = "host",
            Iframe = true,
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            NewS = true,
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            OsName = "os_name",
            OsVersion = "os_version",
            OursAd = "ours_ad",
            PageHash = 0,
            Pathname = "pathname",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            ReceivedAt = "received_at",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            ScreenHeight = 0,
            ScreenWidth = 0,
            SessionCount = 0,
            Sid = "sid",
            Sr = "sr",
            Title = "title",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            Uafvl = "uafvl",
            UserAgent = "user_agent",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmID = "utm_id",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            Version = "version",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Webview = true,
            Ylpcid = "ylpcid",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new DefaultProperties { };

        Assert.Null(model._EfTransactionID);
        Assert.False(model.RawData.ContainsKey("_ef_transaction_id"));
        Assert.Null(model.ActiveDuration);
        Assert.False(model.RawData.ContainsKey("activeDuration"));
        Assert.Null(model.AdID);
        Assert.False(model.RawData.ContainsKey("ad_id"));
        Assert.Null(model.AdTouchAdID);
        Assert.False(model.RawData.ContainsKey("ad_touch_ad_id"));
        Assert.Null(model.AdTouchAdsetID);
        Assert.False(model.RawData.ContainsKey("ad_touch_adset_id"));
        Assert.Null(model.AdTouchCampaignID);
        Assert.False(model.RawData.ContainsKey("ad_touch_campaign_id"));
        Assert.Null(model.AdTouchPlatform);
        Assert.False(model.RawData.ContainsKey("ad_touch_platform"));
        Assert.Null(model.AdTouchSource);
        Assert.False(model.RawData.ContainsKey("ad_touch_source"));
        Assert.Null(model.Adct);
        Assert.False(model.RawData.ContainsKey("adct"));
        Assert.Null(model.AdmitadUid);
        Assert.False(model.RawData.ContainsKey("admitad_uid"));
        Assert.Null(model.AdsetID);
        Assert.False(model.RawData.ContainsKey("adset_id"));
        Assert.Null(model.AffiliatlyV3);
        Assert.False(model.RawData.ContainsKey("affiliatly_v3"));
        Assert.Null(model.Alart);
        Assert.False(model.RawData.ContainsKey("alart"));
        Assert.Null(model.Aleid);
        Assert.False(model.RawData.ContainsKey("aleid"));
        Assert.Null(model.Axwrt);
        Assert.False(model.RawData.ContainsKey("axwrt"));
        Assert.Null(model.BasisCid);
        Assert.False(model.RawData.ContainsKey("basis_cid"));
        Assert.Null(model.BeeswaxAuctionID);
        Assert.False(model.RawData.ContainsKey("beeswax_auction_id"));
        Assert.Null(model.BrowserLanguage);
        Assert.False(model.RawData.ContainsKey("browser_language"));
        Assert.Null(model.BrowserName);
        Assert.False(model.RawData.ContainsKey("browser_name"));
        Assert.Null(model.BrowserVersion);
        Assert.False(model.RawData.ContainsKey("browser_version"));
        Assert.Null(model.CampaignID);
        Assert.False(model.RawData.ContainsKey("campaign_id"));
        Assert.Null(model.Clickid);
        Assert.False(model.RawData.ContainsKey("clickid"));
        Assert.Null(model.Clid);
        Assert.False(model.RawData.ContainsKey("clid"));
        Assert.Null(model.CpuArchitecture);
        Assert.False(model.RawData.ContainsKey("cpu_architecture"));
        Assert.Null(model.CurrentUrl);
        Assert.False(model.RawData.ContainsKey("current_url"));
        Assert.Null(model.Dclid);
        Assert.False(model.RawData.ContainsKey("dclid"));
        Assert.Null(model.DeviceModel);
        Assert.False(model.RawData.ContainsKey("device_model"));
        Assert.Null(model.DeviceType);
        Assert.False(model.RawData.ContainsKey("device_type"));
        Assert.Null(model.DeviceVendor);
        Assert.False(model.RawData.ContainsKey("device_vendor"));
        Assert.Null(model.Duration);
        Assert.False(model.RawData.ContainsKey("duration"));
        Assert.Null(model.Encoding);
        Assert.False(model.RawData.ContainsKey("encoding"));
        Assert.Null(model.EngineName);
        Assert.False(model.RawData.ContainsKey("engine_name"));
        Assert.Null(model.EngineVersion);
        Assert.False(model.RawData.ContainsKey("engine_version"));
        Assert.Null(model.Epik);
        Assert.False(model.RawData.ContainsKey("epik"));
        Assert.Null(model.Fbc);
        Assert.False(model.RawData.ContainsKey("fbc"));
        Assert.Null(model.Fbclid);
        Assert.False(model.RawData.ContainsKey("fbclid"));
        Assert.Null(model.Fbp);
        Assert.False(model.RawData.ContainsKey("fbp"));
        Assert.Null(model.Fv);
        Assert.False(model.RawData.ContainsKey("fv"));
        Assert.Null(model.GadCampaignid);
        Assert.False(model.RawData.ContainsKey("gad_campaignid"));
        Assert.Null(model.GadSource);
        Assert.False(model.RawData.ContainsKey("gad_source"));
        Assert.Null(model.Gbraid);
        Assert.False(model.RawData.ContainsKey("gbraid"));
        Assert.Null(model.GcRefID);
        Assert.False(model.RawData.ContainsKey("gc_ref_id"));
        Assert.Null(model.Gclid);
        Assert.False(model.RawData.ContainsKey("gclid"));
        Assert.Null(model.Graid);
        Assert.False(model.RawData.ContainsKey("graid"));
        Assert.Null(model.Grclid);
        Assert.False(model.RawData.ContainsKey("grclid"));
        Assert.Null(model.Host);
        Assert.False(model.RawData.ContainsKey("host"));
        Assert.Null(model.Iframe);
        Assert.False(model.RawData.ContainsKey("iframe"));
        Assert.Null(model.ImRef);
        Assert.False(model.RawData.ContainsKey("im_ref"));
        Assert.Null(model.IP);
        Assert.False(model.RawData.ContainsKey("ip"));
        Assert.Null(model.Irclickid);
        Assert.False(model.RawData.ContainsKey("irclickid"));
        Assert.Null(model.IsBot);
        Assert.False(model.RawData.ContainsKey("is_bot"));
        Assert.Null(model.KatalysOfferID);
        Assert.False(model.RawData.ContainsKey("katalys_offer_id"));
        Assert.Null(model.KatalysPublisherID);
        Assert.False(model.RawData.ContainsKey("katalys_publisher_id"));
        Assert.Null(model.KatalysTransactionID);
        Assert.False(model.RawData.ContainsKey("katalys_transaction_id"));
        Assert.Null(model.LiFatID);
        Assert.False(model.RawData.ContainsKey("li_fat_id"));
        Assert.Null(model.Msclkid);
        Assert.False(model.RawData.ContainsKey("msclkid"));
        Assert.Null(model.Ndclid);
        Assert.False(model.RawData.ContainsKey("ndclid"));
        Assert.Null(model.NewS);
        Assert.False(model.RawData.ContainsKey("new_s"));
        Assert.Null(model.ObClickID);
        Assert.False(model.RawData.ContainsKey("ob_click_id"));
        Assert.Null(model.Oppref);
        Assert.False(model.RawData.ContainsKey("oppref"));
        Assert.Null(model.OsName);
        Assert.False(model.RawData.ContainsKey("os_name"));
        Assert.Null(model.OsVersion);
        Assert.False(model.RawData.ContainsKey("os_version"));
        Assert.Null(model.OursAd);
        Assert.False(model.RawData.ContainsKey("ours_ad"));
        Assert.Null(model.PageHash);
        Assert.False(model.RawData.ContainsKey("page_hash"));
        Assert.Null(model.Pathname);
        Assert.False(model.RawData.ContainsKey("pathname"));
        Assert.Null(model.Qclid);
        Assert.False(model.RawData.ContainsKey("qclid"));
        Assert.Null(model.RdtCid);
        Assert.False(model.RawData.ContainsKey("rdt_cid"));
        Assert.Null(model.ReceivedAt);
        Assert.False(model.RawData.ContainsKey("received_at"));
        Assert.Null(model.Referrer);
        Assert.False(model.RawData.ContainsKey("referrer"));
        Assert.Null(model.ReferringDomain);
        Assert.False(model.RawData.ContainsKey("referring_domain"));
        Assert.Null(model.RenshuUid);
        Assert.False(model.RawData.ContainsKey("renshu_uid"));
        Assert.Null(model.Sacid);
        Assert.False(model.RawData.ContainsKey("sacid"));
        Assert.Null(model.Sccid);
        Assert.False(model.RawData.ContainsKey("sccid"));
        Assert.Null(model.ScreenHeight);
        Assert.False(model.RawData.ContainsKey("screen_height"));
        Assert.Null(model.ScreenWidth);
        Assert.False(model.RawData.ContainsKey("screen_width"));
        Assert.Null(model.SessionCount);
        Assert.False(model.RawData.ContainsKey("sessionCount"));
        Assert.Null(model.Sid);
        Assert.False(model.RawData.ContainsKey("sid"));
        Assert.Null(model.Sr);
        Assert.False(model.RawData.ContainsKey("sr"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
        Assert.Null(model.Ttclid);
        Assert.False(model.RawData.ContainsKey("ttclid"));
        Assert.Null(model.TtdImpressionID);
        Assert.False(model.RawData.ContainsKey("ttd_impression_id"));
        Assert.Null(model.Twclid);
        Assert.False(model.RawData.ContainsKey("twclid"));
        Assert.Null(model.Uafvl);
        Assert.False(model.RawData.ContainsKey("uafvl"));
        Assert.Null(model.UserAgent);
        Assert.False(model.RawData.ContainsKey("user_agent"));
        Assert.Null(model.UtmCampaign);
        Assert.False(model.RawData.ContainsKey("utm_campaign"));
        Assert.Null(model.UtmContent);
        Assert.False(model.RawData.ContainsKey("utm_content"));
        Assert.Null(model.UtmID);
        Assert.False(model.RawData.ContainsKey("utm_id"));
        Assert.Null(model.UtmMedium);
        Assert.False(model.RawData.ContainsKey("utm_medium"));
        Assert.Null(model.UtmName);
        Assert.False(model.RawData.ContainsKey("utm_name"));
        Assert.Null(model.UtmSource);
        Assert.False(model.RawData.ContainsKey("utm_source"));
        Assert.Null(model.UtmTerm);
        Assert.False(model.RawData.ContainsKey("utm_term"));
        Assert.Null(model.Version);
        Assert.False(model.RawData.ContainsKey("version"));
        Assert.Null(model.ViantClickID);
        Assert.False(model.RawData.ContainsKey("viant_click_id"));
        Assert.Null(model.ViantImpressionID);
        Assert.False(model.RawData.ContainsKey("viant_impression_id"));
        Assert.Null(model.Wbraid);
        Assert.False(model.RawData.ContainsKey("wbraid"));
        Assert.Null(model.Webview);
        Assert.False(model.RawData.ContainsKey("webview"));
        Assert.Null(model.Ylpcid);
        Assert.False(model.RawData.ContainsKey("ylpcid"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new DefaultProperties { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new DefaultProperties
        {
            _EfTransactionID = null,
            ActiveDuration = null,
            AdID = null,
            AdTouchAdID = null,
            AdTouchAdsetID = null,
            AdTouchCampaignID = null,
            AdTouchPlatform = null,
            AdTouchSource = null,
            Adct = null,
            AdmitadUid = null,
            AdsetID = null,
            AffiliatlyV3 = null,
            Alart = null,
            Aleid = null,
            Axwrt = null,
            BasisCid = null,
            BeeswaxAuctionID = null,
            BrowserLanguage = null,
            BrowserName = null,
            BrowserVersion = null,
            CampaignID = null,
            Clickid = null,
            Clid = null,
            CpuArchitecture = null,
            CurrentUrl = null,
            Dclid = null,
            DeviceModel = null,
            DeviceType = null,
            DeviceVendor = null,
            Duration = null,
            Encoding = null,
            EngineName = null,
            EngineVersion = null,
            Epik = null,
            Fbc = null,
            Fbclid = null,
            Fbp = null,
            Fv = null,
            GadCampaignid = null,
            GadSource = null,
            Gbraid = null,
            GcRefID = null,
            Gclid = null,
            Graid = null,
            Grclid = null,
            Host = null,
            Iframe = null,
            ImRef = null,
            IP = null,
            Irclickid = null,
            IsBot = null,
            KatalysOfferID = null,
            KatalysPublisherID = null,
            KatalysTransactionID = null,
            LiFatID = null,
            Msclkid = null,
            Ndclid = null,
            NewS = null,
            ObClickID = null,
            Oppref = null,
            OsName = null,
            OsVersion = null,
            OursAd = null,
            PageHash = null,
            Pathname = null,
            Qclid = null,
            RdtCid = null,
            ReceivedAt = null,
            Referrer = null,
            ReferringDomain = null,
            RenshuUid = null,
            Sacid = null,
            Sccid = null,
            ScreenHeight = null,
            ScreenWidth = null,
            SessionCount = null,
            Sid = null,
            Sr = null,
            Title = null,
            Ttclid = null,
            TtdImpressionID = null,
            Twclid = null,
            Uafvl = null,
            UserAgent = null,
            UtmCampaign = null,
            UtmContent = null,
            UtmID = null,
            UtmMedium = null,
            UtmName = null,
            UtmSource = null,
            UtmTerm = null,
            Version = null,
            ViantClickID = null,
            ViantImpressionID = null,
            Wbraid = null,
            Webview = null,
            Ylpcid = null,
        };

        Assert.Null(model._EfTransactionID);
        Assert.True(model.RawData.ContainsKey("_ef_transaction_id"));
        Assert.Null(model.ActiveDuration);
        Assert.True(model.RawData.ContainsKey("activeDuration"));
        Assert.Null(model.AdID);
        Assert.True(model.RawData.ContainsKey("ad_id"));
        Assert.Null(model.AdTouchAdID);
        Assert.True(model.RawData.ContainsKey("ad_touch_ad_id"));
        Assert.Null(model.AdTouchAdsetID);
        Assert.True(model.RawData.ContainsKey("ad_touch_adset_id"));
        Assert.Null(model.AdTouchCampaignID);
        Assert.True(model.RawData.ContainsKey("ad_touch_campaign_id"));
        Assert.Null(model.AdTouchPlatform);
        Assert.True(model.RawData.ContainsKey("ad_touch_platform"));
        Assert.Null(model.AdTouchSource);
        Assert.True(model.RawData.ContainsKey("ad_touch_source"));
        Assert.Null(model.Adct);
        Assert.True(model.RawData.ContainsKey("adct"));
        Assert.Null(model.AdmitadUid);
        Assert.True(model.RawData.ContainsKey("admitad_uid"));
        Assert.Null(model.AdsetID);
        Assert.True(model.RawData.ContainsKey("adset_id"));
        Assert.Null(model.AffiliatlyV3);
        Assert.True(model.RawData.ContainsKey("affiliatly_v3"));
        Assert.Null(model.Alart);
        Assert.True(model.RawData.ContainsKey("alart"));
        Assert.Null(model.Aleid);
        Assert.True(model.RawData.ContainsKey("aleid"));
        Assert.Null(model.Axwrt);
        Assert.True(model.RawData.ContainsKey("axwrt"));
        Assert.Null(model.BasisCid);
        Assert.True(model.RawData.ContainsKey("basis_cid"));
        Assert.Null(model.BeeswaxAuctionID);
        Assert.True(model.RawData.ContainsKey("beeswax_auction_id"));
        Assert.Null(model.BrowserLanguage);
        Assert.True(model.RawData.ContainsKey("browser_language"));
        Assert.Null(model.BrowserName);
        Assert.True(model.RawData.ContainsKey("browser_name"));
        Assert.Null(model.BrowserVersion);
        Assert.True(model.RawData.ContainsKey("browser_version"));
        Assert.Null(model.CampaignID);
        Assert.True(model.RawData.ContainsKey("campaign_id"));
        Assert.Null(model.Clickid);
        Assert.True(model.RawData.ContainsKey("clickid"));
        Assert.Null(model.Clid);
        Assert.True(model.RawData.ContainsKey("clid"));
        Assert.Null(model.CpuArchitecture);
        Assert.True(model.RawData.ContainsKey("cpu_architecture"));
        Assert.Null(model.CurrentUrl);
        Assert.True(model.RawData.ContainsKey("current_url"));
        Assert.Null(model.Dclid);
        Assert.True(model.RawData.ContainsKey("dclid"));
        Assert.Null(model.DeviceModel);
        Assert.True(model.RawData.ContainsKey("device_model"));
        Assert.Null(model.DeviceType);
        Assert.True(model.RawData.ContainsKey("device_type"));
        Assert.Null(model.DeviceVendor);
        Assert.True(model.RawData.ContainsKey("device_vendor"));
        Assert.Null(model.Duration);
        Assert.True(model.RawData.ContainsKey("duration"));
        Assert.Null(model.Encoding);
        Assert.True(model.RawData.ContainsKey("encoding"));
        Assert.Null(model.EngineName);
        Assert.True(model.RawData.ContainsKey("engine_name"));
        Assert.Null(model.EngineVersion);
        Assert.True(model.RawData.ContainsKey("engine_version"));
        Assert.Null(model.Epik);
        Assert.True(model.RawData.ContainsKey("epik"));
        Assert.Null(model.Fbc);
        Assert.True(model.RawData.ContainsKey("fbc"));
        Assert.Null(model.Fbclid);
        Assert.True(model.RawData.ContainsKey("fbclid"));
        Assert.Null(model.Fbp);
        Assert.True(model.RawData.ContainsKey("fbp"));
        Assert.Null(model.Fv);
        Assert.True(model.RawData.ContainsKey("fv"));
        Assert.Null(model.GadCampaignid);
        Assert.True(model.RawData.ContainsKey("gad_campaignid"));
        Assert.Null(model.GadSource);
        Assert.True(model.RawData.ContainsKey("gad_source"));
        Assert.Null(model.Gbraid);
        Assert.True(model.RawData.ContainsKey("gbraid"));
        Assert.Null(model.GcRefID);
        Assert.True(model.RawData.ContainsKey("gc_ref_id"));
        Assert.Null(model.Gclid);
        Assert.True(model.RawData.ContainsKey("gclid"));
        Assert.Null(model.Graid);
        Assert.True(model.RawData.ContainsKey("graid"));
        Assert.Null(model.Grclid);
        Assert.True(model.RawData.ContainsKey("grclid"));
        Assert.Null(model.Host);
        Assert.True(model.RawData.ContainsKey("host"));
        Assert.Null(model.Iframe);
        Assert.True(model.RawData.ContainsKey("iframe"));
        Assert.Null(model.ImRef);
        Assert.True(model.RawData.ContainsKey("im_ref"));
        Assert.Null(model.IP);
        Assert.True(model.RawData.ContainsKey("ip"));
        Assert.Null(model.Irclickid);
        Assert.True(model.RawData.ContainsKey("irclickid"));
        Assert.Null(model.IsBot);
        Assert.True(model.RawData.ContainsKey("is_bot"));
        Assert.Null(model.KatalysOfferID);
        Assert.True(model.RawData.ContainsKey("katalys_offer_id"));
        Assert.Null(model.KatalysPublisherID);
        Assert.True(model.RawData.ContainsKey("katalys_publisher_id"));
        Assert.Null(model.KatalysTransactionID);
        Assert.True(model.RawData.ContainsKey("katalys_transaction_id"));
        Assert.Null(model.LiFatID);
        Assert.True(model.RawData.ContainsKey("li_fat_id"));
        Assert.Null(model.Msclkid);
        Assert.True(model.RawData.ContainsKey("msclkid"));
        Assert.Null(model.Ndclid);
        Assert.True(model.RawData.ContainsKey("ndclid"));
        Assert.Null(model.NewS);
        Assert.True(model.RawData.ContainsKey("new_s"));
        Assert.Null(model.ObClickID);
        Assert.True(model.RawData.ContainsKey("ob_click_id"));
        Assert.Null(model.Oppref);
        Assert.True(model.RawData.ContainsKey("oppref"));
        Assert.Null(model.OsName);
        Assert.True(model.RawData.ContainsKey("os_name"));
        Assert.Null(model.OsVersion);
        Assert.True(model.RawData.ContainsKey("os_version"));
        Assert.Null(model.OursAd);
        Assert.True(model.RawData.ContainsKey("ours_ad"));
        Assert.Null(model.PageHash);
        Assert.True(model.RawData.ContainsKey("page_hash"));
        Assert.Null(model.Pathname);
        Assert.True(model.RawData.ContainsKey("pathname"));
        Assert.Null(model.Qclid);
        Assert.True(model.RawData.ContainsKey("qclid"));
        Assert.Null(model.RdtCid);
        Assert.True(model.RawData.ContainsKey("rdt_cid"));
        Assert.Null(model.ReceivedAt);
        Assert.True(model.RawData.ContainsKey("received_at"));
        Assert.Null(model.Referrer);
        Assert.True(model.RawData.ContainsKey("referrer"));
        Assert.Null(model.ReferringDomain);
        Assert.True(model.RawData.ContainsKey("referring_domain"));
        Assert.Null(model.RenshuUid);
        Assert.True(model.RawData.ContainsKey("renshu_uid"));
        Assert.Null(model.Sacid);
        Assert.True(model.RawData.ContainsKey("sacid"));
        Assert.Null(model.Sccid);
        Assert.True(model.RawData.ContainsKey("sccid"));
        Assert.Null(model.ScreenHeight);
        Assert.True(model.RawData.ContainsKey("screen_height"));
        Assert.Null(model.ScreenWidth);
        Assert.True(model.RawData.ContainsKey("screen_width"));
        Assert.Null(model.SessionCount);
        Assert.True(model.RawData.ContainsKey("sessionCount"));
        Assert.Null(model.Sid);
        Assert.True(model.RawData.ContainsKey("sid"));
        Assert.Null(model.Sr);
        Assert.True(model.RawData.ContainsKey("sr"));
        Assert.Null(model.Title);
        Assert.True(model.RawData.ContainsKey("title"));
        Assert.Null(model.Ttclid);
        Assert.True(model.RawData.ContainsKey("ttclid"));
        Assert.Null(model.TtdImpressionID);
        Assert.True(model.RawData.ContainsKey("ttd_impression_id"));
        Assert.Null(model.Twclid);
        Assert.True(model.RawData.ContainsKey("twclid"));
        Assert.Null(model.Uafvl);
        Assert.True(model.RawData.ContainsKey("uafvl"));
        Assert.Null(model.UserAgent);
        Assert.True(model.RawData.ContainsKey("user_agent"));
        Assert.Null(model.UtmCampaign);
        Assert.True(model.RawData.ContainsKey("utm_campaign"));
        Assert.Null(model.UtmContent);
        Assert.True(model.RawData.ContainsKey("utm_content"));
        Assert.Null(model.UtmID);
        Assert.True(model.RawData.ContainsKey("utm_id"));
        Assert.Null(model.UtmMedium);
        Assert.True(model.RawData.ContainsKey("utm_medium"));
        Assert.Null(model.UtmName);
        Assert.True(model.RawData.ContainsKey("utm_name"));
        Assert.Null(model.UtmSource);
        Assert.True(model.RawData.ContainsKey("utm_source"));
        Assert.Null(model.UtmTerm);
        Assert.True(model.RawData.ContainsKey("utm_term"));
        Assert.Null(model.Version);
        Assert.True(model.RawData.ContainsKey("version"));
        Assert.Null(model.ViantClickID);
        Assert.True(model.RawData.ContainsKey("viant_click_id"));
        Assert.Null(model.ViantImpressionID);
        Assert.True(model.RawData.ContainsKey("viant_impression_id"));
        Assert.Null(model.Wbraid);
        Assert.True(model.RawData.ContainsKey("wbraid"));
        Assert.Null(model.Webview);
        Assert.True(model.RawData.ContainsKey("webview"));
        Assert.Null(model.Ylpcid);
        Assert.True(model.RawData.ContainsKey("ylpcid"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new DefaultProperties
        {
            _EfTransactionID = null,
            ActiveDuration = null,
            AdID = null,
            AdTouchAdID = null,
            AdTouchAdsetID = null,
            AdTouchCampaignID = null,
            AdTouchPlatform = null,
            AdTouchSource = null,
            Adct = null,
            AdmitadUid = null,
            AdsetID = null,
            AffiliatlyV3 = null,
            Alart = null,
            Aleid = null,
            Axwrt = null,
            BasisCid = null,
            BeeswaxAuctionID = null,
            BrowserLanguage = null,
            BrowserName = null,
            BrowserVersion = null,
            CampaignID = null,
            Clickid = null,
            Clid = null,
            CpuArchitecture = null,
            CurrentUrl = null,
            Dclid = null,
            DeviceModel = null,
            DeviceType = null,
            DeviceVendor = null,
            Duration = null,
            Encoding = null,
            EngineName = null,
            EngineVersion = null,
            Epik = null,
            Fbc = null,
            Fbclid = null,
            Fbp = null,
            Fv = null,
            GadCampaignid = null,
            GadSource = null,
            Gbraid = null,
            GcRefID = null,
            Gclid = null,
            Graid = null,
            Grclid = null,
            Host = null,
            Iframe = null,
            ImRef = null,
            IP = null,
            Irclickid = null,
            IsBot = null,
            KatalysOfferID = null,
            KatalysPublisherID = null,
            KatalysTransactionID = null,
            LiFatID = null,
            Msclkid = null,
            Ndclid = null,
            NewS = null,
            ObClickID = null,
            Oppref = null,
            OsName = null,
            OsVersion = null,
            OursAd = null,
            PageHash = null,
            Pathname = null,
            Qclid = null,
            RdtCid = null,
            ReceivedAt = null,
            Referrer = null,
            ReferringDomain = null,
            RenshuUid = null,
            Sacid = null,
            Sccid = null,
            ScreenHeight = null,
            ScreenWidth = null,
            SessionCount = null,
            Sid = null,
            Sr = null,
            Title = null,
            Ttclid = null,
            TtdImpressionID = null,
            Twclid = null,
            Uafvl = null,
            UserAgent = null,
            UtmCampaign = null,
            UtmContent = null,
            UtmID = null,
            UtmMedium = null,
            UtmName = null,
            UtmSource = null,
            UtmTerm = null,
            Version = null,
            ViantClickID = null,
            ViantImpressionID = null,
            Wbraid = null,
            Webview = null,
            Ylpcid = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DefaultProperties
        {
            _EfTransactionID = "_ef_transaction_id",
            ActiveDuration = 0,
            AdID = "ad_id",
            AdTouchAdID = "ad_touch_ad_id",
            AdTouchAdsetID = "ad_touch_adset_id",
            AdTouchCampaignID = "ad_touch_campaign_id",
            AdTouchPlatform = "ad_touch_platform",
            AdTouchSource = "ad_touch_source",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            BrowserLanguage = "browser_language",
            BrowserName = "browser_name",
            BrowserVersion = "browser_version",
            CampaignID = "campaign_id",
            Clickid = "clickid",
            Clid = "clid",
            CpuArchitecture = "cpu_architecture",
            CurrentUrl = "current_url",
            Dclid = "dclid",
            DeviceModel = "device_model",
            DeviceType = "device_type",
            DeviceVendor = "device_vendor",
            Duration = 0,
            Encoding = "encoding",
            EngineName = "engine_name",
            EngineVersion = "engine_version",
            Epik = "epik",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            Fv = true,
            GadCampaignid = "gad_campaignid",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Graid = "graid",
            Grclid = "grclid",
            Host = "host",
            Iframe = true,
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            NewS = true,
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            OsName = "os_name",
            OsVersion = "os_version",
            OursAd = "ours_ad",
            PageHash = 0,
            Pathname = "pathname",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            ReceivedAt = "received_at",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            ScreenHeight = 0,
            ScreenWidth = 0,
            SessionCount = 0,
            Sid = "sid",
            Sr = "sr",
            Title = "title",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            Uafvl = "uafvl",
            UserAgent = "user_agent",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmID = "utm_id",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            Version = "version",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Webview = true,
            Ylpcid = "ylpcid",
        };

        DefaultProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IsBotTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        IsBot value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        IsBot value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        IsBot value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        IsBot value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        IsBot value = new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        IsBot value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IsBot>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        IsBot value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IsBot>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        IsBot value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IsBot>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        IsBot value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IsBot>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        IsBot value = new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IsBot>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class EventPropertyTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        EventProperty value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        EventProperty value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        EventProperty value = true;
        value.Validate();
    }

    [Fact]
    public void JsonValuesValidationWorks()
    {
        EventProperty value = new([new JsonValue("string")]);
        value.Validate();
    }

    [Fact]
    public void UnionMember4ItemsValidationWorks()
    {
        EventProperty value = new(
            new Dictionary<string, UnionMember4Item?>() { { "foo", "string" } }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        EventProperty value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventProperty>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        EventProperty value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventProperty>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        EventProperty value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventProperty>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonValuesSerializationRoundtripWorks()
    {
        EventProperty value = new([new JsonValue("string")]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventProperty>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember4ItemsSerializationRoundtripWorks()
    {
        EventProperty value = new(
            new Dictionary<string, UnionMember4Item?>() { { "foo", "string" } }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventProperty>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class JsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        JsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        JsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        JsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        JsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        JsonValue value = new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        JsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<JsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        JsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<JsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        JsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<JsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        JsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<JsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        JsonValue value = new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<JsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        UnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        UnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        UnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void UnionMember4ItemJsonValuesValidationWorks()
    {
        UnionMember4Item value = new([new UnionMember4ItemJsonValue("string")]);
        value.Validate();
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemsValidationWorks()
    {
        UnionMember4Item value = new(
            new Dictionary<string, UnionMember4ItemUnionMember4Item?>() { { "foo", "string" } }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        UnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        UnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        UnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        UnionMember4Item value = new([new UnionMember4ItemJsonValue("string")]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemsSerializationRoundtripWorks()
    {
        UnionMember4Item value = new(
            new Dictionary<string, UnionMember4ItemUnionMember4Item?>() { { "foo", "string" } }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember4ItemJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        UnionMember4ItemJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        UnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        UnionMember4ItemJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        UnionMember4ItemJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        UnionMember4ItemJsonValue value = new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        UnionMember4ItemJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        UnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        UnionMember4ItemJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        UnionMember4ItemJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        UnionMember4ItemJsonValue value = new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember4ItemUnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        UnionMember4ItemUnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        UnionMember4ItemUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        UnionMember4ItemUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemJsonValuesValidationWorks()
    {
        UnionMember4ItemUnionMember4Item value = new(
            [new UnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        value.Validate();
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemUnionMember4ItemsValidationWorks()
    {
        UnionMember4ItemUnionMember4Item value = new(
            new Dictionary<string, UnionMember4ItemUnionMember4ItemUnionMember4Item?>()
            {
                { "foo", "string" },
            }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4Item value = new(
            [new UnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemUnionMember4ItemsSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4Item value = new(
            new Dictionary<string, UnionMember4ItemUnionMember4ItemUnionMember4Item?>()
            {
                { "foo", "string" },
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember4ItemUnionMember4ItemJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        UnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        UnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember4ItemUnionMember4ItemUnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [new UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        value.Validate();
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemsValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            new Dictionary<
                string,
                UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item?
            >()
            {
                { "foo", "string" },
            }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [new UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemsSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            new Dictionary<
                string,
                UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item?
            >()
            {
                { "foo", "string" },
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [
                new UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue(
                    "string"
                ),
            ]
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [
                new UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue(
                    "string"
                ),
            ]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValueTest
    : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<UnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class IdentityContextTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new IdentityContext { IP = "ip", UserAgent = "userAgent" };

        string expectedIP = "ip";
        string expectedUserAgent = "userAgent";

        Assert.Equal(expectedIP, model.IP);
        Assert.Equal(expectedUserAgent, model.UserAgent);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new IdentityContext { IP = "ip", UserAgent = "userAgent" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IdentityContext>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new IdentityContext { IP = "ip", UserAgent = "userAgent" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IdentityContext>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedIP = "ip";
        string expectedUserAgent = "userAgent";

        Assert.Equal(expectedIP, deserialized.IP);
        Assert.Equal(expectedUserAgent, deserialized.UserAgent);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new IdentityContext { IP = "ip", UserAgent = "userAgent" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new IdentityContext { IP = "ip", UserAgent = "userAgent" };

        IdentityContext copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UserPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UserProperties
        {
            _EfTransactionID = "_ef_transaction_id",
            AdID = "ad_id",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            CampaignID = "campaign_id",
            City = "city",
            Clickid = "clickid",
            Clid = "clid",
            CompanyName = "company_name",
            Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
            Country = "country",
            CustomProperties = new Dictionary<string, CustomProperty?>() { { "foo", "string" } },
            DateOfBirth = "date_of_birth",
            Dclid = "dclid",
            Email = "email",
            Epik = "epik",
            ExternalID = "external_id",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            FirstName = "first_name",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Gender = "gender",
            Graid = "graid",
            Grclid = "grclid",
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            JobTitle = "job_title",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LastName = "last_name",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            PhoneNumber = "string",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            Sid = "sid",
            State = "state",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            UserAgent = "user_agent",
            UserAgentFullList = "user_agent_full_list",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Ylpcid = "ylpcid",
            Zip = "string",
        };

        string expected_EfTransactionID = "_ef_transaction_id";
        string expectedAdID = "ad_id";
        string expectedAdct = "adct";
        string expectedAdmitadUid = "admitad_uid";
        string expectedAdsetID = "adset_id";
        string expectedAffiliatlyV3 = "affiliatly_v3";
        string expectedAlart = "alart";
        string expectedAleid = "aleid";
        string expectedAxwrt = "axwrt";
        string expectedBasisCid = "basis_cid";
        string expectedBeeswaxAuctionID = "beeswax_auction_id";
        string expectedCampaignID = "campaign_id";
        string expectedCity = "city";
        string expectedClickid = "clickid";
        string expectedClid = "clid";
        string expectedCompanyName = "company_name";
        Dictionary<string, Consent?> expectedConsent = new() { { "foo", "string" } };
        string expectedCountry = "country";
        Dictionary<string, CustomProperty?> expectedCustomProperties = new()
        {
            { "foo", "string" },
        };
        string expectedDateOfBirth = "date_of_birth";
        string expectedDclid = "dclid";
        string expectedEmail = "email";
        string expectedEpik = "epik";
        string expectedExternalID = "external_id";
        string expectedFbc = "fbc";
        string expectedFbclid = "fbclid";
        string expectedFbp = "fbp";
        string expectedFirstName = "first_name";
        string expectedGadSource = "gad_source";
        string expectedGbraid = "gbraid";
        string expectedGcRefID = "gc_ref_id";
        string expectedGclid = "gclid";
        string expectedGender = "gender";
        string expectedGraid = "graid";
        string expectedGrclid = "grclid";
        string expectedImRef = "im_ref";
        string expectedIP = "ip";
        string expectedIrclickid = "irclickid";
        UserPropertiesIsBot expectedIsBot = "string";
        string expectedJobTitle = "job_title";
        string expectedKatalysOfferID = "katalys_offer_id";
        string expectedKatalysPublisherID = "katalys_publisher_id";
        string expectedKatalysTransactionID = "katalys_transaction_id";
        string expectedLastName = "last_name";
        string expectedLiFatID = "li_fat_id";
        string expectedMsclkid = "msclkid";
        string expectedNdclid = "ndclid";
        string expectedObClickID = "ob_click_id";
        string expectedOppref = "oppref";
        PhoneNumber expectedPhoneNumber = "string";
        string expectedQclid = "qclid";
        string expectedRdtCid = "rdt_cid";
        string expectedReferrer = "referrer";
        string expectedReferringDomain = "referring_domain";
        string expectedRenshuUid = "renshu_uid";
        string expectedSacid = "sacid";
        string expectedSccid = "sccid";
        string expectedSid = "sid";
        string expectedState = "state";
        string expectedTtclid = "ttclid";
        string expectedTtdImpressionID = "ttd_impression_id";
        string expectedTwclid = "twclid";
        string expectedUserAgent = "user_agent";
        string expectedUserAgentFullList = "user_agent_full_list";
        string expectedUtmCampaign = "utm_campaign";
        string expectedUtmContent = "utm_content";
        string expectedUtmMedium = "utm_medium";
        string expectedUtmName = "utm_name";
        string expectedUtmSource = "utm_source";
        string expectedUtmTerm = "utm_term";
        string expectedViantClickID = "viant_click_id";
        string expectedViantImpressionID = "viant_impression_id";
        string expectedWbraid = "wbraid";
        string expectedYlpcid = "ylpcid";
        Zip expectedZip = "string";

        Assert.Equal(expected_EfTransactionID, model._EfTransactionID);
        Assert.Equal(expectedAdID, model.AdID);
        Assert.Equal(expectedAdct, model.Adct);
        Assert.Equal(expectedAdmitadUid, model.AdmitadUid);
        Assert.Equal(expectedAdsetID, model.AdsetID);
        Assert.Equal(expectedAffiliatlyV3, model.AffiliatlyV3);
        Assert.Equal(expectedAlart, model.Alart);
        Assert.Equal(expectedAleid, model.Aleid);
        Assert.Equal(expectedAxwrt, model.Axwrt);
        Assert.Equal(expectedBasisCid, model.BasisCid);
        Assert.Equal(expectedBeeswaxAuctionID, model.BeeswaxAuctionID);
        Assert.Equal(expectedCampaignID, model.CampaignID);
        Assert.Equal(expectedCity, model.City);
        Assert.Equal(expectedClickid, model.Clickid);
        Assert.Equal(expectedClid, model.Clid);
        Assert.Equal(expectedCompanyName, model.CompanyName);
        Assert.NotNull(model.Consent);
        Assert.Equal(expectedConsent.Count, model.Consent.Count);
        foreach (var item in expectedConsent)
        {
            Assert.True(model.Consent.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Consent[item.Key]);
        }
        Assert.Equal(expectedCountry, model.Country);
        Assert.NotNull(model.CustomProperties);
        Assert.Equal(expectedCustomProperties.Count, model.CustomProperties.Count);
        foreach (var item in expectedCustomProperties)
        {
            Assert.True(model.CustomProperties.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.CustomProperties[item.Key]);
        }
        Assert.Equal(expectedDateOfBirth, model.DateOfBirth);
        Assert.Equal(expectedDclid, model.Dclid);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedEpik, model.Epik);
        Assert.Equal(expectedExternalID, model.ExternalID);
        Assert.Equal(expectedFbc, model.Fbc);
        Assert.Equal(expectedFbclid, model.Fbclid);
        Assert.Equal(expectedFbp, model.Fbp);
        Assert.Equal(expectedFirstName, model.FirstName);
        Assert.Equal(expectedGadSource, model.GadSource);
        Assert.Equal(expectedGbraid, model.Gbraid);
        Assert.Equal(expectedGcRefID, model.GcRefID);
        Assert.Equal(expectedGclid, model.Gclid);
        Assert.Equal(expectedGender, model.Gender);
        Assert.Equal(expectedGraid, model.Graid);
        Assert.Equal(expectedGrclid, model.Grclid);
        Assert.Equal(expectedImRef, model.ImRef);
        Assert.Equal(expectedIP, model.IP);
        Assert.Equal(expectedIrclickid, model.Irclickid);
        Assert.Equal(expectedIsBot, model.IsBot);
        Assert.Equal(expectedJobTitle, model.JobTitle);
        Assert.Equal(expectedKatalysOfferID, model.KatalysOfferID);
        Assert.Equal(expectedKatalysPublisherID, model.KatalysPublisherID);
        Assert.Equal(expectedKatalysTransactionID, model.KatalysTransactionID);
        Assert.Equal(expectedLastName, model.LastName);
        Assert.Equal(expectedLiFatID, model.LiFatID);
        Assert.Equal(expectedMsclkid, model.Msclkid);
        Assert.Equal(expectedNdclid, model.Ndclid);
        Assert.Equal(expectedObClickID, model.ObClickID);
        Assert.Equal(expectedOppref, model.Oppref);
        Assert.Equal(expectedPhoneNumber, model.PhoneNumber);
        Assert.Equal(expectedQclid, model.Qclid);
        Assert.Equal(expectedRdtCid, model.RdtCid);
        Assert.Equal(expectedReferrer, model.Referrer);
        Assert.Equal(expectedReferringDomain, model.ReferringDomain);
        Assert.Equal(expectedRenshuUid, model.RenshuUid);
        Assert.Equal(expectedSacid, model.Sacid);
        Assert.Equal(expectedSccid, model.Sccid);
        Assert.Equal(expectedSid, model.Sid);
        Assert.Equal(expectedState, model.State);
        Assert.Equal(expectedTtclid, model.Ttclid);
        Assert.Equal(expectedTtdImpressionID, model.TtdImpressionID);
        Assert.Equal(expectedTwclid, model.Twclid);
        Assert.Equal(expectedUserAgent, model.UserAgent);
        Assert.Equal(expectedUserAgentFullList, model.UserAgentFullList);
        Assert.Equal(expectedUtmCampaign, model.UtmCampaign);
        Assert.Equal(expectedUtmContent, model.UtmContent);
        Assert.Equal(expectedUtmMedium, model.UtmMedium);
        Assert.Equal(expectedUtmName, model.UtmName);
        Assert.Equal(expectedUtmSource, model.UtmSource);
        Assert.Equal(expectedUtmTerm, model.UtmTerm);
        Assert.Equal(expectedViantClickID, model.ViantClickID);
        Assert.Equal(expectedViantImpressionID, model.ViantImpressionID);
        Assert.Equal(expectedWbraid, model.Wbraid);
        Assert.Equal(expectedYlpcid, model.Ylpcid);
        Assert.Equal(expectedZip, model.Zip);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UserProperties
        {
            _EfTransactionID = "_ef_transaction_id",
            AdID = "ad_id",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            CampaignID = "campaign_id",
            City = "city",
            Clickid = "clickid",
            Clid = "clid",
            CompanyName = "company_name",
            Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
            Country = "country",
            CustomProperties = new Dictionary<string, CustomProperty?>() { { "foo", "string" } },
            DateOfBirth = "date_of_birth",
            Dclid = "dclid",
            Email = "email",
            Epik = "epik",
            ExternalID = "external_id",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            FirstName = "first_name",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Gender = "gender",
            Graid = "graid",
            Grclid = "grclid",
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            JobTitle = "job_title",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LastName = "last_name",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            PhoneNumber = "string",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            Sid = "sid",
            State = "state",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            UserAgent = "user_agent",
            UserAgentFullList = "user_agent_full_list",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Ylpcid = "ylpcid",
            Zip = "string",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UserProperties>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UserProperties
        {
            _EfTransactionID = "_ef_transaction_id",
            AdID = "ad_id",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            CampaignID = "campaign_id",
            City = "city",
            Clickid = "clickid",
            Clid = "clid",
            CompanyName = "company_name",
            Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
            Country = "country",
            CustomProperties = new Dictionary<string, CustomProperty?>() { { "foo", "string" } },
            DateOfBirth = "date_of_birth",
            Dclid = "dclid",
            Email = "email",
            Epik = "epik",
            ExternalID = "external_id",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            FirstName = "first_name",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Gender = "gender",
            Graid = "graid",
            Grclid = "grclid",
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            JobTitle = "job_title",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LastName = "last_name",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            PhoneNumber = "string",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            Sid = "sid",
            State = "state",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            UserAgent = "user_agent",
            UserAgentFullList = "user_agent_full_list",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Ylpcid = "ylpcid",
            Zip = "string",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UserProperties>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expected_EfTransactionID = "_ef_transaction_id";
        string expectedAdID = "ad_id";
        string expectedAdct = "adct";
        string expectedAdmitadUid = "admitad_uid";
        string expectedAdsetID = "adset_id";
        string expectedAffiliatlyV3 = "affiliatly_v3";
        string expectedAlart = "alart";
        string expectedAleid = "aleid";
        string expectedAxwrt = "axwrt";
        string expectedBasisCid = "basis_cid";
        string expectedBeeswaxAuctionID = "beeswax_auction_id";
        string expectedCampaignID = "campaign_id";
        string expectedCity = "city";
        string expectedClickid = "clickid";
        string expectedClid = "clid";
        string expectedCompanyName = "company_name";
        Dictionary<string, Consent?> expectedConsent = new() { { "foo", "string" } };
        string expectedCountry = "country";
        Dictionary<string, CustomProperty?> expectedCustomProperties = new()
        {
            { "foo", "string" },
        };
        string expectedDateOfBirth = "date_of_birth";
        string expectedDclid = "dclid";
        string expectedEmail = "email";
        string expectedEpik = "epik";
        string expectedExternalID = "external_id";
        string expectedFbc = "fbc";
        string expectedFbclid = "fbclid";
        string expectedFbp = "fbp";
        string expectedFirstName = "first_name";
        string expectedGadSource = "gad_source";
        string expectedGbraid = "gbraid";
        string expectedGcRefID = "gc_ref_id";
        string expectedGclid = "gclid";
        string expectedGender = "gender";
        string expectedGraid = "graid";
        string expectedGrclid = "grclid";
        string expectedImRef = "im_ref";
        string expectedIP = "ip";
        string expectedIrclickid = "irclickid";
        UserPropertiesIsBot expectedIsBot = "string";
        string expectedJobTitle = "job_title";
        string expectedKatalysOfferID = "katalys_offer_id";
        string expectedKatalysPublisherID = "katalys_publisher_id";
        string expectedKatalysTransactionID = "katalys_transaction_id";
        string expectedLastName = "last_name";
        string expectedLiFatID = "li_fat_id";
        string expectedMsclkid = "msclkid";
        string expectedNdclid = "ndclid";
        string expectedObClickID = "ob_click_id";
        string expectedOppref = "oppref";
        PhoneNumber expectedPhoneNumber = "string";
        string expectedQclid = "qclid";
        string expectedRdtCid = "rdt_cid";
        string expectedReferrer = "referrer";
        string expectedReferringDomain = "referring_domain";
        string expectedRenshuUid = "renshu_uid";
        string expectedSacid = "sacid";
        string expectedSccid = "sccid";
        string expectedSid = "sid";
        string expectedState = "state";
        string expectedTtclid = "ttclid";
        string expectedTtdImpressionID = "ttd_impression_id";
        string expectedTwclid = "twclid";
        string expectedUserAgent = "user_agent";
        string expectedUserAgentFullList = "user_agent_full_list";
        string expectedUtmCampaign = "utm_campaign";
        string expectedUtmContent = "utm_content";
        string expectedUtmMedium = "utm_medium";
        string expectedUtmName = "utm_name";
        string expectedUtmSource = "utm_source";
        string expectedUtmTerm = "utm_term";
        string expectedViantClickID = "viant_click_id";
        string expectedViantImpressionID = "viant_impression_id";
        string expectedWbraid = "wbraid";
        string expectedYlpcid = "ylpcid";
        Zip expectedZip = "string";

        Assert.Equal(expected_EfTransactionID, deserialized._EfTransactionID);
        Assert.Equal(expectedAdID, deserialized.AdID);
        Assert.Equal(expectedAdct, deserialized.Adct);
        Assert.Equal(expectedAdmitadUid, deserialized.AdmitadUid);
        Assert.Equal(expectedAdsetID, deserialized.AdsetID);
        Assert.Equal(expectedAffiliatlyV3, deserialized.AffiliatlyV3);
        Assert.Equal(expectedAlart, deserialized.Alart);
        Assert.Equal(expectedAleid, deserialized.Aleid);
        Assert.Equal(expectedAxwrt, deserialized.Axwrt);
        Assert.Equal(expectedBasisCid, deserialized.BasisCid);
        Assert.Equal(expectedBeeswaxAuctionID, deserialized.BeeswaxAuctionID);
        Assert.Equal(expectedCampaignID, deserialized.CampaignID);
        Assert.Equal(expectedCity, deserialized.City);
        Assert.Equal(expectedClickid, deserialized.Clickid);
        Assert.Equal(expectedClid, deserialized.Clid);
        Assert.Equal(expectedCompanyName, deserialized.CompanyName);
        Assert.NotNull(deserialized.Consent);
        Assert.Equal(expectedConsent.Count, deserialized.Consent.Count);
        foreach (var item in expectedConsent)
        {
            Assert.True(deserialized.Consent.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Consent[item.Key]);
        }
        Assert.Equal(expectedCountry, deserialized.Country);
        Assert.NotNull(deserialized.CustomProperties);
        Assert.Equal(expectedCustomProperties.Count, deserialized.CustomProperties.Count);
        foreach (var item in expectedCustomProperties)
        {
            Assert.True(deserialized.CustomProperties.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.CustomProperties[item.Key]);
        }
        Assert.Equal(expectedDateOfBirth, deserialized.DateOfBirth);
        Assert.Equal(expectedDclid, deserialized.Dclid);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedEpik, deserialized.Epik);
        Assert.Equal(expectedExternalID, deserialized.ExternalID);
        Assert.Equal(expectedFbc, deserialized.Fbc);
        Assert.Equal(expectedFbclid, deserialized.Fbclid);
        Assert.Equal(expectedFbp, deserialized.Fbp);
        Assert.Equal(expectedFirstName, deserialized.FirstName);
        Assert.Equal(expectedGadSource, deserialized.GadSource);
        Assert.Equal(expectedGbraid, deserialized.Gbraid);
        Assert.Equal(expectedGcRefID, deserialized.GcRefID);
        Assert.Equal(expectedGclid, deserialized.Gclid);
        Assert.Equal(expectedGender, deserialized.Gender);
        Assert.Equal(expectedGraid, deserialized.Graid);
        Assert.Equal(expectedGrclid, deserialized.Grclid);
        Assert.Equal(expectedImRef, deserialized.ImRef);
        Assert.Equal(expectedIP, deserialized.IP);
        Assert.Equal(expectedIrclickid, deserialized.Irclickid);
        Assert.Equal(expectedIsBot, deserialized.IsBot);
        Assert.Equal(expectedJobTitle, deserialized.JobTitle);
        Assert.Equal(expectedKatalysOfferID, deserialized.KatalysOfferID);
        Assert.Equal(expectedKatalysPublisherID, deserialized.KatalysPublisherID);
        Assert.Equal(expectedKatalysTransactionID, deserialized.KatalysTransactionID);
        Assert.Equal(expectedLastName, deserialized.LastName);
        Assert.Equal(expectedLiFatID, deserialized.LiFatID);
        Assert.Equal(expectedMsclkid, deserialized.Msclkid);
        Assert.Equal(expectedNdclid, deserialized.Ndclid);
        Assert.Equal(expectedObClickID, deserialized.ObClickID);
        Assert.Equal(expectedOppref, deserialized.Oppref);
        Assert.Equal(expectedPhoneNumber, deserialized.PhoneNumber);
        Assert.Equal(expectedQclid, deserialized.Qclid);
        Assert.Equal(expectedRdtCid, deserialized.RdtCid);
        Assert.Equal(expectedReferrer, deserialized.Referrer);
        Assert.Equal(expectedReferringDomain, deserialized.ReferringDomain);
        Assert.Equal(expectedRenshuUid, deserialized.RenshuUid);
        Assert.Equal(expectedSacid, deserialized.Sacid);
        Assert.Equal(expectedSccid, deserialized.Sccid);
        Assert.Equal(expectedSid, deserialized.Sid);
        Assert.Equal(expectedState, deserialized.State);
        Assert.Equal(expectedTtclid, deserialized.Ttclid);
        Assert.Equal(expectedTtdImpressionID, deserialized.TtdImpressionID);
        Assert.Equal(expectedTwclid, deserialized.Twclid);
        Assert.Equal(expectedUserAgent, deserialized.UserAgent);
        Assert.Equal(expectedUserAgentFullList, deserialized.UserAgentFullList);
        Assert.Equal(expectedUtmCampaign, deserialized.UtmCampaign);
        Assert.Equal(expectedUtmContent, deserialized.UtmContent);
        Assert.Equal(expectedUtmMedium, deserialized.UtmMedium);
        Assert.Equal(expectedUtmName, deserialized.UtmName);
        Assert.Equal(expectedUtmSource, deserialized.UtmSource);
        Assert.Equal(expectedUtmTerm, deserialized.UtmTerm);
        Assert.Equal(expectedViantClickID, deserialized.ViantClickID);
        Assert.Equal(expectedViantImpressionID, deserialized.ViantImpressionID);
        Assert.Equal(expectedWbraid, deserialized.Wbraid);
        Assert.Equal(expectedYlpcid, deserialized.Ylpcid);
        Assert.Equal(expectedZip, deserialized.Zip);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UserProperties
        {
            _EfTransactionID = "_ef_transaction_id",
            AdID = "ad_id",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            CampaignID = "campaign_id",
            City = "city",
            Clickid = "clickid",
            Clid = "clid",
            CompanyName = "company_name",
            Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
            Country = "country",
            CustomProperties = new Dictionary<string, CustomProperty?>() { { "foo", "string" } },
            DateOfBirth = "date_of_birth",
            Dclid = "dclid",
            Email = "email",
            Epik = "epik",
            ExternalID = "external_id",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            FirstName = "first_name",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Gender = "gender",
            Graid = "graid",
            Grclid = "grclid",
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            JobTitle = "job_title",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LastName = "last_name",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            PhoneNumber = "string",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            Sid = "sid",
            State = "state",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            UserAgent = "user_agent",
            UserAgentFullList = "user_agent_full_list",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Ylpcid = "ylpcid",
            Zip = "string",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UserProperties { };

        Assert.Null(model._EfTransactionID);
        Assert.False(model.RawData.ContainsKey("_ef_transaction_id"));
        Assert.Null(model.AdID);
        Assert.False(model.RawData.ContainsKey("ad_id"));
        Assert.Null(model.Adct);
        Assert.False(model.RawData.ContainsKey("adct"));
        Assert.Null(model.AdmitadUid);
        Assert.False(model.RawData.ContainsKey("admitad_uid"));
        Assert.Null(model.AdsetID);
        Assert.False(model.RawData.ContainsKey("adset_id"));
        Assert.Null(model.AffiliatlyV3);
        Assert.False(model.RawData.ContainsKey("affiliatly_v3"));
        Assert.Null(model.Alart);
        Assert.False(model.RawData.ContainsKey("alart"));
        Assert.Null(model.Aleid);
        Assert.False(model.RawData.ContainsKey("aleid"));
        Assert.Null(model.Axwrt);
        Assert.False(model.RawData.ContainsKey("axwrt"));
        Assert.Null(model.BasisCid);
        Assert.False(model.RawData.ContainsKey("basis_cid"));
        Assert.Null(model.BeeswaxAuctionID);
        Assert.False(model.RawData.ContainsKey("beeswax_auction_id"));
        Assert.Null(model.CampaignID);
        Assert.False(model.RawData.ContainsKey("campaign_id"));
        Assert.Null(model.City);
        Assert.False(model.RawData.ContainsKey("city"));
        Assert.Null(model.Clickid);
        Assert.False(model.RawData.ContainsKey("clickid"));
        Assert.Null(model.Clid);
        Assert.False(model.RawData.ContainsKey("clid"));
        Assert.Null(model.CompanyName);
        Assert.False(model.RawData.ContainsKey("company_name"));
        Assert.Null(model.Consent);
        Assert.False(model.RawData.ContainsKey("consent"));
        Assert.Null(model.Country);
        Assert.False(model.RawData.ContainsKey("country"));
        Assert.Null(model.CustomProperties);
        Assert.False(model.RawData.ContainsKey("custom_properties"));
        Assert.Null(model.DateOfBirth);
        Assert.False(model.RawData.ContainsKey("date_of_birth"));
        Assert.Null(model.Dclid);
        Assert.False(model.RawData.ContainsKey("dclid"));
        Assert.Null(model.Email);
        Assert.False(model.RawData.ContainsKey("email"));
        Assert.Null(model.Epik);
        Assert.False(model.RawData.ContainsKey("epik"));
        Assert.Null(model.ExternalID);
        Assert.False(model.RawData.ContainsKey("external_id"));
        Assert.Null(model.Fbc);
        Assert.False(model.RawData.ContainsKey("fbc"));
        Assert.Null(model.Fbclid);
        Assert.False(model.RawData.ContainsKey("fbclid"));
        Assert.Null(model.Fbp);
        Assert.False(model.RawData.ContainsKey("fbp"));
        Assert.Null(model.FirstName);
        Assert.False(model.RawData.ContainsKey("first_name"));
        Assert.Null(model.GadSource);
        Assert.False(model.RawData.ContainsKey("gad_source"));
        Assert.Null(model.Gbraid);
        Assert.False(model.RawData.ContainsKey("gbraid"));
        Assert.Null(model.GcRefID);
        Assert.False(model.RawData.ContainsKey("gc_ref_id"));
        Assert.Null(model.Gclid);
        Assert.False(model.RawData.ContainsKey("gclid"));
        Assert.Null(model.Gender);
        Assert.False(model.RawData.ContainsKey("gender"));
        Assert.Null(model.Graid);
        Assert.False(model.RawData.ContainsKey("graid"));
        Assert.Null(model.Grclid);
        Assert.False(model.RawData.ContainsKey("grclid"));
        Assert.Null(model.ImRef);
        Assert.False(model.RawData.ContainsKey("im_ref"));
        Assert.Null(model.IP);
        Assert.False(model.RawData.ContainsKey("ip"));
        Assert.Null(model.Irclickid);
        Assert.False(model.RawData.ContainsKey("irclickid"));
        Assert.Null(model.IsBot);
        Assert.False(model.RawData.ContainsKey("is_bot"));
        Assert.Null(model.JobTitle);
        Assert.False(model.RawData.ContainsKey("job_title"));
        Assert.Null(model.KatalysOfferID);
        Assert.False(model.RawData.ContainsKey("katalys_offer_id"));
        Assert.Null(model.KatalysPublisherID);
        Assert.False(model.RawData.ContainsKey("katalys_publisher_id"));
        Assert.Null(model.KatalysTransactionID);
        Assert.False(model.RawData.ContainsKey("katalys_transaction_id"));
        Assert.Null(model.LastName);
        Assert.False(model.RawData.ContainsKey("last_name"));
        Assert.Null(model.LiFatID);
        Assert.False(model.RawData.ContainsKey("li_fat_id"));
        Assert.Null(model.Msclkid);
        Assert.False(model.RawData.ContainsKey("msclkid"));
        Assert.Null(model.Ndclid);
        Assert.False(model.RawData.ContainsKey("ndclid"));
        Assert.Null(model.ObClickID);
        Assert.False(model.RawData.ContainsKey("ob_click_id"));
        Assert.Null(model.Oppref);
        Assert.False(model.RawData.ContainsKey("oppref"));
        Assert.Null(model.PhoneNumber);
        Assert.False(model.RawData.ContainsKey("phone_number"));
        Assert.Null(model.Qclid);
        Assert.False(model.RawData.ContainsKey("qclid"));
        Assert.Null(model.RdtCid);
        Assert.False(model.RawData.ContainsKey("rdt_cid"));
        Assert.Null(model.Referrer);
        Assert.False(model.RawData.ContainsKey("referrer"));
        Assert.Null(model.ReferringDomain);
        Assert.False(model.RawData.ContainsKey("referring_domain"));
        Assert.Null(model.RenshuUid);
        Assert.False(model.RawData.ContainsKey("renshu_uid"));
        Assert.Null(model.Sacid);
        Assert.False(model.RawData.ContainsKey("sacid"));
        Assert.Null(model.Sccid);
        Assert.False(model.RawData.ContainsKey("sccid"));
        Assert.Null(model.Sid);
        Assert.False(model.RawData.ContainsKey("sid"));
        Assert.Null(model.State);
        Assert.False(model.RawData.ContainsKey("state"));
        Assert.Null(model.Ttclid);
        Assert.False(model.RawData.ContainsKey("ttclid"));
        Assert.Null(model.TtdImpressionID);
        Assert.False(model.RawData.ContainsKey("ttd_impression_id"));
        Assert.Null(model.Twclid);
        Assert.False(model.RawData.ContainsKey("twclid"));
        Assert.Null(model.UserAgent);
        Assert.False(model.RawData.ContainsKey("user_agent"));
        Assert.Null(model.UserAgentFullList);
        Assert.False(model.RawData.ContainsKey("user_agent_full_list"));
        Assert.Null(model.UtmCampaign);
        Assert.False(model.RawData.ContainsKey("utm_campaign"));
        Assert.Null(model.UtmContent);
        Assert.False(model.RawData.ContainsKey("utm_content"));
        Assert.Null(model.UtmMedium);
        Assert.False(model.RawData.ContainsKey("utm_medium"));
        Assert.Null(model.UtmName);
        Assert.False(model.RawData.ContainsKey("utm_name"));
        Assert.Null(model.UtmSource);
        Assert.False(model.RawData.ContainsKey("utm_source"));
        Assert.Null(model.UtmTerm);
        Assert.False(model.RawData.ContainsKey("utm_term"));
        Assert.Null(model.ViantClickID);
        Assert.False(model.RawData.ContainsKey("viant_click_id"));
        Assert.Null(model.ViantImpressionID);
        Assert.False(model.RawData.ContainsKey("viant_impression_id"));
        Assert.Null(model.Wbraid);
        Assert.False(model.RawData.ContainsKey("wbraid"));
        Assert.Null(model.Ylpcid);
        Assert.False(model.RawData.ContainsKey("ylpcid"));
        Assert.Null(model.Zip);
        Assert.False(model.RawData.ContainsKey("zip"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UserProperties { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UserProperties
        {
            _EfTransactionID = null,
            AdID = null,
            Adct = null,
            AdmitadUid = null,
            AdsetID = null,
            AffiliatlyV3 = null,
            Alart = null,
            Aleid = null,
            Axwrt = null,
            BasisCid = null,
            BeeswaxAuctionID = null,
            CampaignID = null,
            City = null,
            Clickid = null,
            Clid = null,
            CompanyName = null,
            Consent = null,
            Country = null,
            CustomProperties = null,
            DateOfBirth = null,
            Dclid = null,
            Email = null,
            Epik = null,
            ExternalID = null,
            Fbc = null,
            Fbclid = null,
            Fbp = null,
            FirstName = null,
            GadSource = null,
            Gbraid = null,
            GcRefID = null,
            Gclid = null,
            Gender = null,
            Graid = null,
            Grclid = null,
            ImRef = null,
            IP = null,
            Irclickid = null,
            IsBot = null,
            JobTitle = null,
            KatalysOfferID = null,
            KatalysPublisherID = null,
            KatalysTransactionID = null,
            LastName = null,
            LiFatID = null,
            Msclkid = null,
            Ndclid = null,
            ObClickID = null,
            Oppref = null,
            PhoneNumber = null,
            Qclid = null,
            RdtCid = null,
            Referrer = null,
            ReferringDomain = null,
            RenshuUid = null,
            Sacid = null,
            Sccid = null,
            Sid = null,
            State = null,
            Ttclid = null,
            TtdImpressionID = null,
            Twclid = null,
            UserAgent = null,
            UserAgentFullList = null,
            UtmCampaign = null,
            UtmContent = null,
            UtmMedium = null,
            UtmName = null,
            UtmSource = null,
            UtmTerm = null,
            ViantClickID = null,
            ViantImpressionID = null,
            Wbraid = null,
            Ylpcid = null,
            Zip = null,
        };

        Assert.Null(model._EfTransactionID);
        Assert.True(model.RawData.ContainsKey("_ef_transaction_id"));
        Assert.Null(model.AdID);
        Assert.True(model.RawData.ContainsKey("ad_id"));
        Assert.Null(model.Adct);
        Assert.True(model.RawData.ContainsKey("adct"));
        Assert.Null(model.AdmitadUid);
        Assert.True(model.RawData.ContainsKey("admitad_uid"));
        Assert.Null(model.AdsetID);
        Assert.True(model.RawData.ContainsKey("adset_id"));
        Assert.Null(model.AffiliatlyV3);
        Assert.True(model.RawData.ContainsKey("affiliatly_v3"));
        Assert.Null(model.Alart);
        Assert.True(model.RawData.ContainsKey("alart"));
        Assert.Null(model.Aleid);
        Assert.True(model.RawData.ContainsKey("aleid"));
        Assert.Null(model.Axwrt);
        Assert.True(model.RawData.ContainsKey("axwrt"));
        Assert.Null(model.BasisCid);
        Assert.True(model.RawData.ContainsKey("basis_cid"));
        Assert.Null(model.BeeswaxAuctionID);
        Assert.True(model.RawData.ContainsKey("beeswax_auction_id"));
        Assert.Null(model.CampaignID);
        Assert.True(model.RawData.ContainsKey("campaign_id"));
        Assert.Null(model.City);
        Assert.True(model.RawData.ContainsKey("city"));
        Assert.Null(model.Clickid);
        Assert.True(model.RawData.ContainsKey("clickid"));
        Assert.Null(model.Clid);
        Assert.True(model.RawData.ContainsKey("clid"));
        Assert.Null(model.CompanyName);
        Assert.True(model.RawData.ContainsKey("company_name"));
        Assert.Null(model.Consent);
        Assert.True(model.RawData.ContainsKey("consent"));
        Assert.Null(model.Country);
        Assert.True(model.RawData.ContainsKey("country"));
        Assert.Null(model.CustomProperties);
        Assert.True(model.RawData.ContainsKey("custom_properties"));
        Assert.Null(model.DateOfBirth);
        Assert.True(model.RawData.ContainsKey("date_of_birth"));
        Assert.Null(model.Dclid);
        Assert.True(model.RawData.ContainsKey("dclid"));
        Assert.Null(model.Email);
        Assert.True(model.RawData.ContainsKey("email"));
        Assert.Null(model.Epik);
        Assert.True(model.RawData.ContainsKey("epik"));
        Assert.Null(model.ExternalID);
        Assert.True(model.RawData.ContainsKey("external_id"));
        Assert.Null(model.Fbc);
        Assert.True(model.RawData.ContainsKey("fbc"));
        Assert.Null(model.Fbclid);
        Assert.True(model.RawData.ContainsKey("fbclid"));
        Assert.Null(model.Fbp);
        Assert.True(model.RawData.ContainsKey("fbp"));
        Assert.Null(model.FirstName);
        Assert.True(model.RawData.ContainsKey("first_name"));
        Assert.Null(model.GadSource);
        Assert.True(model.RawData.ContainsKey("gad_source"));
        Assert.Null(model.Gbraid);
        Assert.True(model.RawData.ContainsKey("gbraid"));
        Assert.Null(model.GcRefID);
        Assert.True(model.RawData.ContainsKey("gc_ref_id"));
        Assert.Null(model.Gclid);
        Assert.True(model.RawData.ContainsKey("gclid"));
        Assert.Null(model.Gender);
        Assert.True(model.RawData.ContainsKey("gender"));
        Assert.Null(model.Graid);
        Assert.True(model.RawData.ContainsKey("graid"));
        Assert.Null(model.Grclid);
        Assert.True(model.RawData.ContainsKey("grclid"));
        Assert.Null(model.ImRef);
        Assert.True(model.RawData.ContainsKey("im_ref"));
        Assert.Null(model.IP);
        Assert.True(model.RawData.ContainsKey("ip"));
        Assert.Null(model.Irclickid);
        Assert.True(model.RawData.ContainsKey("irclickid"));
        Assert.Null(model.IsBot);
        Assert.True(model.RawData.ContainsKey("is_bot"));
        Assert.Null(model.JobTitle);
        Assert.True(model.RawData.ContainsKey("job_title"));
        Assert.Null(model.KatalysOfferID);
        Assert.True(model.RawData.ContainsKey("katalys_offer_id"));
        Assert.Null(model.KatalysPublisherID);
        Assert.True(model.RawData.ContainsKey("katalys_publisher_id"));
        Assert.Null(model.KatalysTransactionID);
        Assert.True(model.RawData.ContainsKey("katalys_transaction_id"));
        Assert.Null(model.LastName);
        Assert.True(model.RawData.ContainsKey("last_name"));
        Assert.Null(model.LiFatID);
        Assert.True(model.RawData.ContainsKey("li_fat_id"));
        Assert.Null(model.Msclkid);
        Assert.True(model.RawData.ContainsKey("msclkid"));
        Assert.Null(model.Ndclid);
        Assert.True(model.RawData.ContainsKey("ndclid"));
        Assert.Null(model.ObClickID);
        Assert.True(model.RawData.ContainsKey("ob_click_id"));
        Assert.Null(model.Oppref);
        Assert.True(model.RawData.ContainsKey("oppref"));
        Assert.Null(model.PhoneNumber);
        Assert.True(model.RawData.ContainsKey("phone_number"));
        Assert.Null(model.Qclid);
        Assert.True(model.RawData.ContainsKey("qclid"));
        Assert.Null(model.RdtCid);
        Assert.True(model.RawData.ContainsKey("rdt_cid"));
        Assert.Null(model.Referrer);
        Assert.True(model.RawData.ContainsKey("referrer"));
        Assert.Null(model.ReferringDomain);
        Assert.True(model.RawData.ContainsKey("referring_domain"));
        Assert.Null(model.RenshuUid);
        Assert.True(model.RawData.ContainsKey("renshu_uid"));
        Assert.Null(model.Sacid);
        Assert.True(model.RawData.ContainsKey("sacid"));
        Assert.Null(model.Sccid);
        Assert.True(model.RawData.ContainsKey("sccid"));
        Assert.Null(model.Sid);
        Assert.True(model.RawData.ContainsKey("sid"));
        Assert.Null(model.State);
        Assert.True(model.RawData.ContainsKey("state"));
        Assert.Null(model.Ttclid);
        Assert.True(model.RawData.ContainsKey("ttclid"));
        Assert.Null(model.TtdImpressionID);
        Assert.True(model.RawData.ContainsKey("ttd_impression_id"));
        Assert.Null(model.Twclid);
        Assert.True(model.RawData.ContainsKey("twclid"));
        Assert.Null(model.UserAgent);
        Assert.True(model.RawData.ContainsKey("user_agent"));
        Assert.Null(model.UserAgentFullList);
        Assert.True(model.RawData.ContainsKey("user_agent_full_list"));
        Assert.Null(model.UtmCampaign);
        Assert.True(model.RawData.ContainsKey("utm_campaign"));
        Assert.Null(model.UtmContent);
        Assert.True(model.RawData.ContainsKey("utm_content"));
        Assert.Null(model.UtmMedium);
        Assert.True(model.RawData.ContainsKey("utm_medium"));
        Assert.Null(model.UtmName);
        Assert.True(model.RawData.ContainsKey("utm_name"));
        Assert.Null(model.UtmSource);
        Assert.True(model.RawData.ContainsKey("utm_source"));
        Assert.Null(model.UtmTerm);
        Assert.True(model.RawData.ContainsKey("utm_term"));
        Assert.Null(model.ViantClickID);
        Assert.True(model.RawData.ContainsKey("viant_click_id"));
        Assert.Null(model.ViantImpressionID);
        Assert.True(model.RawData.ContainsKey("viant_impression_id"));
        Assert.Null(model.Wbraid);
        Assert.True(model.RawData.ContainsKey("wbraid"));
        Assert.Null(model.Ylpcid);
        Assert.True(model.RawData.ContainsKey("ylpcid"));
        Assert.Null(model.Zip);
        Assert.True(model.RawData.ContainsKey("zip"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UserProperties
        {
            _EfTransactionID = null,
            AdID = null,
            Adct = null,
            AdmitadUid = null,
            AdsetID = null,
            AffiliatlyV3 = null,
            Alart = null,
            Aleid = null,
            Axwrt = null,
            BasisCid = null,
            BeeswaxAuctionID = null,
            CampaignID = null,
            City = null,
            Clickid = null,
            Clid = null,
            CompanyName = null,
            Consent = null,
            Country = null,
            CustomProperties = null,
            DateOfBirth = null,
            Dclid = null,
            Email = null,
            Epik = null,
            ExternalID = null,
            Fbc = null,
            Fbclid = null,
            Fbp = null,
            FirstName = null,
            GadSource = null,
            Gbraid = null,
            GcRefID = null,
            Gclid = null,
            Gender = null,
            Graid = null,
            Grclid = null,
            ImRef = null,
            IP = null,
            Irclickid = null,
            IsBot = null,
            JobTitle = null,
            KatalysOfferID = null,
            KatalysPublisherID = null,
            KatalysTransactionID = null,
            LastName = null,
            LiFatID = null,
            Msclkid = null,
            Ndclid = null,
            ObClickID = null,
            Oppref = null,
            PhoneNumber = null,
            Qclid = null,
            RdtCid = null,
            Referrer = null,
            ReferringDomain = null,
            RenshuUid = null,
            Sacid = null,
            Sccid = null,
            Sid = null,
            State = null,
            Ttclid = null,
            TtdImpressionID = null,
            Twclid = null,
            UserAgent = null,
            UserAgentFullList = null,
            UtmCampaign = null,
            UtmContent = null,
            UtmMedium = null,
            UtmName = null,
            UtmSource = null,
            UtmTerm = null,
            ViantClickID = null,
            ViantImpressionID = null,
            Wbraid = null,
            Ylpcid = null,
            Zip = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UserProperties
        {
            _EfTransactionID = "_ef_transaction_id",
            AdID = "ad_id",
            Adct = "adct",
            AdmitadUid = "admitad_uid",
            AdsetID = "adset_id",
            AffiliatlyV3 = "affiliatly_v3",
            Alart = "alart",
            Aleid = "aleid",
            Axwrt = "axwrt",
            BasisCid = "basis_cid",
            BeeswaxAuctionID = "beeswax_auction_id",
            CampaignID = "campaign_id",
            City = "city",
            Clickid = "clickid",
            Clid = "clid",
            CompanyName = "company_name",
            Consent = new Dictionary<string, Consent?>() { { "foo", "string" } },
            Country = "country",
            CustomProperties = new Dictionary<string, CustomProperty?>() { { "foo", "string" } },
            DateOfBirth = "date_of_birth",
            Dclid = "dclid",
            Email = "email",
            Epik = "epik",
            ExternalID = "external_id",
            Fbc = "fbc",
            Fbclid = "fbclid",
            Fbp = "fbp",
            FirstName = "first_name",
            GadSource = "gad_source",
            Gbraid = "gbraid",
            GcRefID = "gc_ref_id",
            Gclid = "gclid",
            Gender = "gender",
            Graid = "graid",
            Grclid = "grclid",
            ImRef = "im_ref",
            IP = "ip",
            Irclickid = "irclickid",
            IsBot = "string",
            JobTitle = "job_title",
            KatalysOfferID = "katalys_offer_id",
            KatalysPublisherID = "katalys_publisher_id",
            KatalysTransactionID = "katalys_transaction_id",
            LastName = "last_name",
            LiFatID = "li_fat_id",
            Msclkid = "msclkid",
            Ndclid = "ndclid",
            ObClickID = "ob_click_id",
            Oppref = "oppref",
            PhoneNumber = "string",
            Qclid = "qclid",
            RdtCid = "rdt_cid",
            Referrer = "referrer",
            ReferringDomain = "referring_domain",
            RenshuUid = "renshu_uid",
            Sacid = "sacid",
            Sccid = "sccid",
            Sid = "sid",
            State = "state",
            Ttclid = "ttclid",
            TtdImpressionID = "ttd_impression_id",
            Twclid = "twclid",
            UserAgent = "user_agent",
            UserAgentFullList = "user_agent_full_list",
            UtmCampaign = "utm_campaign",
            UtmContent = "utm_content",
            UtmMedium = "utm_medium",
            UtmName = "utm_name",
            UtmSource = "utm_source",
            UtmTerm = "utm_term",
            ViantClickID = "viant_click_id",
            ViantImpressionID = "viant_impression_id",
            Wbraid = "wbraid",
            Ylpcid = "ylpcid",
            Zip = "string",
        };

        UserProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ConsentTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        Consent value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        Consent value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        Consent value = true;
        value.Validate();
    }

    [Fact]
    public void ConsentJsonValuesValidationWorks()
    {
        Consent value = new([new ConsentJsonValue("string")]);
        value.Validate();
    }

    [Fact]
    public void ConsentUnionMember4ItemsValidationWorks()
    {
        Consent value = new(
            new Dictionary<string, ConsentUnionMember4Item?>() { { "foo", "string" } }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Consent value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Consent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Consent value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Consent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        Consent value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Consent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ConsentJsonValuesSerializationRoundtripWorks()
    {
        Consent value = new([new ConsentJsonValue("string")]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Consent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ConsentUnionMember4ItemsSerializationRoundtripWorks()
    {
        Consent value = new(
            new Dictionary<string, ConsentUnionMember4Item?>() { { "foo", "string" } }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Consent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ConsentJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ConsentJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        ConsentJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        ConsentJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        ConsentJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        ConsentJsonValue value = new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        ConsentJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        ConsentJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        ConsentJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        ConsentJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        ConsentJsonValue value = new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ConsentUnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ConsentUnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        ConsentUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        ConsentUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void ConsentUnionMember4ItemJsonValuesValidationWorks()
    {
        ConsentUnionMember4Item value = new([new ConsentUnionMember4ItemJsonValue("string")]);
        value.Validate();
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemsValidationWorks()
    {
        ConsentUnionMember4Item value = new(
            new Dictionary<string, ConsentUnionMember4ItemUnionMember4Item?>()
            {
                { "foo", "string" },
            }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        ConsentUnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        ConsentUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        ConsentUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ConsentUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        ConsentUnionMember4Item value = new([new ConsentUnionMember4ItemJsonValue("string")]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemsSerializationRoundtripWorks()
    {
        ConsentUnionMember4Item value = new(
            new Dictionary<string, ConsentUnionMember4ItemUnionMember4Item?>()
            {
                { "foo", "string" },
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ConsentUnionMember4ItemJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ConsentUnionMember4ItemJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        ConsentUnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        ConsentUnionMember4ItemJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        ConsentUnionMember4ItemJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        ConsentUnionMember4ItemJsonValue value = new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        ConsentUnionMember4ItemJsonValue value = new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ConsentUnionMember4ItemUnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemJsonValuesValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4Item value = new(
            [new ConsentUnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        value.Validate();
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemsValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4Item value = new(
            new Dictionary<string, ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item?>()
            {
                { "foo", "string" },
            }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4Item value = new(
            [new ConsentUnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemsSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4Item value = new(
            new Dictionary<string, ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item?>()
            {
                { "foo", "string" },
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ConsentUnionMember4ItemUnionMember4ItemJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        ConsentUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        ConsentUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [new ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        value.Validate();
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemsValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            new Dictionary<
                string,
                ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item?
            >()
            {
                { "foo", "string" },
            }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [new ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemsSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            new Dictionary<
                string,
                ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item?
            >()
            {
                { "foo", "string" },
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [
                new ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue(
                    "string"
                ),
            ]
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [
                new ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue(
                    "string"
                ),
            ]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValueTest
    : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ConsentUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class CustomPropertyTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        CustomProperty value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        CustomProperty value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        CustomProperty value = true;
        value.Validate();
    }

    [Fact]
    public void CustomPropertyJsonValuesValidationWorks()
    {
        CustomProperty value = new([new CustomPropertyJsonValue("string")]);
        value.Validate();
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemsValidationWorks()
    {
        CustomProperty value = new(
            new Dictionary<string, CustomPropertyUnionMember4Item?>() { { "foo", "string" } }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        CustomProperty value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomProperty>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        CustomProperty value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomProperty>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        CustomProperty value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomProperty>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomPropertyJsonValuesSerializationRoundtripWorks()
    {
        CustomProperty value = new([new CustomPropertyJsonValue("string")]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomProperty>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemsSerializationRoundtripWorks()
    {
        CustomProperty value = new(
            new Dictionary<string, CustomPropertyUnionMember4Item?>() { { "foo", "string" } }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomProperty>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CustomPropertyJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        CustomPropertyJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        CustomPropertyJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        CustomPropertyJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        CustomPropertyJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        CustomPropertyJsonValue value = new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        CustomPropertyJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        CustomPropertyJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        CustomPropertyJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        CustomPropertyJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        CustomPropertyJsonValue value = new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CustomPropertyUnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        CustomPropertyUnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        CustomPropertyUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        CustomPropertyUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemJsonValuesValidationWorks()
    {
        CustomPropertyUnionMember4Item value = new(
            [new CustomPropertyUnionMember4ItemJsonValue("string")]
        );
        value.Validate();
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemsValidationWorks()
    {
        CustomPropertyUnionMember4Item value = new(
            new Dictionary<string, CustomPropertyUnionMember4ItemUnionMember4Item?>()
            {
                { "foo", "string" },
            }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4Item value = new(
            [new CustomPropertyUnionMember4ItemJsonValue("string")]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemsSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4Item value = new(
            new Dictionary<string, CustomPropertyUnionMember4ItemUnionMember4Item?>()
            {
                { "foo", "string" },
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyUnionMember4Item>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CustomPropertyUnionMember4ItemJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        CustomPropertyUnionMember4ItemJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        CustomPropertyUnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        CustomPropertyUnionMember4ItemJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        CustomPropertyUnionMember4ItemJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        CustomPropertyUnionMember4ItemJsonValue value = new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        CustomPropertyUnionMember4ItemJsonValue value = new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemJsonValue>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CustomPropertyUnionMember4ItemUnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemJsonValuesValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4Item value = new(
            [new CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        value.Validate();
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemsValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4Item value = new(
            new Dictionary<
                string,
                CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item?
            >()
            {
                { "foo", "string" },
            }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4Item value = new(
            [new CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemsSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4Item value = new(
            new Dictionary<
                string,
                CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item?
            >()
            {
                { "foo", "string" },
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class CustomPropertyUnionMember4ItemUnionMember4ItemJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [new CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        value.Validate();
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemsValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            new Dictionary<
                string,
                CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item?
            >()
            {
                { "foo", "string" },
            }
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [new CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue("string")]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemsSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            new Dictionary<
                string,
                CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item?
            >()
            {
                { "foo", "string" },
            }
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValueTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value = new(
            new Dictionary<string, JsonElement>()
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemTest
    : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value =
            "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        value.Validate();
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [
                new CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue(
                    "string"
                ),
            ]
        );
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value =
            "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValuesSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item value = new(
            [
                new CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue(
                    "string"
                ),
            ]
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4Item>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValueTest
    : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue value =
            new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomPropertyUnionMember4ItemUnionMember4ItemUnionMember4ItemUnionMember4ItemJsonValue>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class UserPropertiesIsBotTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        UserPropertiesIsBot value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        UserPropertiesIsBot value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        UserPropertiesIsBot value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        UserPropertiesIsBot value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        UserPropertiesIsBot value = new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        UserPropertiesIsBot value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UserPropertiesIsBot>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        UserPropertiesIsBot value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UserPropertiesIsBot>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        UserPropertiesIsBot value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UserPropertiesIsBot>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        UserPropertiesIsBot value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UserPropertiesIsBot>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        UserPropertiesIsBot value = new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UserPropertiesIsBot>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PhoneNumberTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        PhoneNumber value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        PhoneNumber value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        PhoneNumber value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        PhoneNumber value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        PhoneNumber value = new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        PhoneNumber value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PhoneNumber>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        PhoneNumber value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PhoneNumber>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        PhoneNumber value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PhoneNumber>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        PhoneNumber value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PhoneNumber>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        PhoneNumber value = new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PhoneNumber>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ZipTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        Zip value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        Zip value = 0;
        value.Validate();
    }

    [Fact]
    public void BoolValidationWorks()
    {
        Zip value = true;
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks()
    {
        Zip value = new([]);
        value.Validate();
    }

    [Fact]
    public void JsonElementsValidationWorks1()
    {
        Zip value = new(new Dictionary<string, JsonElement>());
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        Zip value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Zip>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        Zip value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Zip>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BoolSerializationRoundtripWorks()
    {
        Zip value = true;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Zip>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks()
    {
        Zip value = new([]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Zip>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementsSerializationRoundtripWorks1()
    {
        Zip value = new(new Dictionary<string, JsonElement>());
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Zip>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
