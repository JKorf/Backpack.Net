using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Fiat asset
/// </summary>
[JsonConverter(typeof(EnumConverter<FiatAsset>))]
public enum FiatAsset
{
    /// <summary>
    /// ["<c>AED</c>"] AED fiat asset
    /// </summary>
    [Map("AED")]
    AED,
    /// <summary>
    /// ["<c>AUD</c>"] AUD fiat asset
    /// </summary>
    [Map("AUD")]
    AUD,
    /// <summary>
    /// ["<c>BGN</c>"] BGN fiat asset
    /// </summary>
    [Map("BGN")]
    BGN,
    /// <summary>
    /// ["<c>BHD</c>"] BHD fiat asset
    /// </summary>
    [Map("BHD")]
    BHD,
    /// <summary>
    /// ["<c>CAD</c>"] CAD fiat asset
    /// </summary>
    [Map("CAD")]
    CAD,
    /// <summary>
    /// ["<c>CHF</c>"] CHF fiat asset
    /// </summary>
    [Map("CHF")]
    CHF,
    /// <summary>
    /// ["<c>CNH</c>"] CNH fiat asset
    /// </summary>
    [Map("CNH")]
    CNH,
    /// <summary>
    /// ["<c>CNY</c>"] CNY fiat asset
    /// </summary>
    [Map("CNY")]
    CNY,
    /// <summary>
    /// ["<c>CZK</c>"] CZK fiat asset
    /// </summary>
    [Map("CZK")]
    CZK,
    /// <summary>
    /// ["<c>DKK</c>"] DKK fiat asset
    /// </summary>
    [Map("DKK")]
    DKK,
    /// <summary>
    /// ["<c>EUR</c>"] EUR fiat asset
    /// </summary>
    [Map("EUR")]
    EUR,
    /// <summary>
    /// ["<c>GBP</c>"] GBP fiat asset
    /// </summary>
    [Map("GBP")]
    GBP,
    /// <summary>
    /// ["<c>HKD</c>"] HKD fiat asset
    /// </summary>
    [Map("HKD")]
    HKD,
    /// <summary>
    /// ["<c>HUF</c>"] HUF fiat asset
    /// </summary>
    [Map("HUF")]
    HUF,
    /// <summary>
    /// ["<c>ILS</c>"] ILS fiat asset
    /// </summary>
    [Map("ILS")]
    ILS,
    /// <summary>
    /// ["<c>JOD</c>"] JOD fiat asset
    /// </summary>
    [Map("JOD")]
    JOD,
    /// <summary>
    /// ["<c>JPY</c>"] JPY fiat asset
    /// </summary>
    [Map("JPY")]
    JPY,
    /// <summary>
    /// ["<c>KES</c>"] KES fiat asset
    /// </summary>
    [Map("KES")]
    KES,
    /// <summary>
    /// ["<c>KRW</c>"] KRW fiat asset
    /// </summary>
    [Map("KRW")]
    KRW,
    /// <summary>
    /// ["<c>KWD</c>"] KWD fiat asset
    /// </summary>
    [Map("KWD")]
    KWD,
    /// <summary>
    /// ["<c>MUR</c>"] MUR fiat asset
    /// </summary>
    [Map("MUR")]
    MUR,
    /// <summary>
    /// ["<c>MXN</c>"] MXN fiat asset
    /// </summary>
    [Map("MXN")]
    MXN,
    /// <summary>
    /// ["<c>NOK</c>"] NOK fiat asset
    /// </summary>
    [Map("NOK")]
    NOK,
    /// <summary>
    /// ["<c>NZD</c>"] NZD fiat asset
    /// </summary>
    [Map("NZD")]
    NZD,
    /// <summary>
    /// ["<c>OMR</c>"] OMR fiat asset
    /// </summary>
    [Map("OMR")]
    OMR,
    /// <summary>
    /// ["<c>PLN</c>"] PLN fiat asset
    /// </summary>
    [Map("PLN")]
    PLN,
    /// <summary>
    /// ["<c>QAR</c>"] QAR fiat asset
    /// </summary>
    [Map("QAR")]
    QAR,
    /// <summary>
    /// ["<c>RON</c>"] RON fiat asset
    /// </summary>
    [Map("RON")]
    RON,
    /// <summary>
    /// ["<c>SAR</c>"] SAR fiat asset
    /// </summary>
    [Map("SAR")]
    SAR,
    /// <summary>
    /// ["<c>SEK</c>"] SEK fiat asset
    /// </summary>
    [Map("SEK")]
    SEK,
    /// <summary>
    /// ["<c>SGD</c>"] SGD fiat asset
    /// </summary>
    [Map("SGD")]
    SGD,
    /// <summary>
    /// ["<c>THB</c>"] THB fiat asset
    /// </summary>
    [Map("THB")]
    THB,
    /// <summary>
    /// ["<c>TND</c>"] TND fiat asset
    /// </summary>
    [Map("TND")]
    TND,
    /// <summary>
    /// ["<c>TRY</c>"] TRY fiat asset
    /// </summary>
    [Map("TRY")]
    TRY,
    /// <summary>
    /// ["<c>USD</c>"] USD fiat asset
    /// </summary>
    [Map("USD")]
    USD,
    /// <summary>
    /// ["<c>ZAR</c>"] ZAR fiat asset
    /// </summary>
    [Map("ZAR")]
    ZAR,
    /// <summary>
    /// ["<c>ZMW</c>"] ZMW fiat asset
    /// </summary>
    [Map("ZMW")]
    ZMW,
}
