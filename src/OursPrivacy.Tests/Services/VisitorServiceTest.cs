using System.Collections.Generic;
using System.Threading.Tasks;
using OursPrivacy.Models.Visitor;

namespace OursPrivacy.Tests.Services;

public class VisitorServiceTest : TestBase
{
    [Fact]
    public async Task Upsert_Works()
    {
        var response = await this.client.Visitor.Upsert(
            new()
            {
                Token = "P",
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
            },
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }
}
