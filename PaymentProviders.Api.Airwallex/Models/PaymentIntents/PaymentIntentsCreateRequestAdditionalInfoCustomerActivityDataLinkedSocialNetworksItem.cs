using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequestAdditionalInfoCustomerActivityDataLinkedSocialNetworksItem
{
    /// <summary>The customer's email address on the social network.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The social network used by the customer. Can be one of: <c>FACEBOOK</c>, <c>GOOGLE</c>, <c>TWITTER</c>, <c>REDDIT</c>, <c>PINTEREST</c>, <c>WECHAT</c>, <c>QQ</c>, <c>TWITCH</c>, <c>APPLE</c>, <c>DRIBBBLE</c>, <c>GITHUB</c>, <c>LINKEDIN</c>, <c>MAKER_STUDIOS</c>, <c>STACK_EXCHANGE</c>, <c>VIMEO</c>, <c>STEAM</c>, <c>OTHER</c>, <c>KAKAO</c>, <c>NAVER</c>, <c>GRAB</c>, <c>JKOPAY</c>, <c>LINE</c>, <c>OTHER</c>.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The customer's profile unique identifier on the social network.</summary>
    [JsonProperty("profile_id")]
    public string? ProfileId { get; set; }
}
