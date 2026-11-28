.class Lcom/applovin/mediation/AppLovinNativeAdListener;
.super Ljava/lang/Object;
.source "AppLovinNativeAdListener.java"

# interfaces
.implements Lcom/applovin/nativeAds/AppLovinNativeAdLoadListener;
.implements Lcom/applovin/nativeAds/AppLovinNativeAdPrecacheListener;


# instance fields
.field private final mAdapter:Lcom/applovin/mediation/AppLovinNativeAdapter;

.field private final mContextWeakReference:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference",
            "<",
            "Landroid/content/Context;",
            ">;"
        }
    .end annotation
.end field

.field private final mNativeListener:Lcom/google/android/gms/ads/mediation/MediationNativeListener;

.field private final mSdk:Lcom/applovin/sdk/AppLovinSdk;


# direct methods
.method constructor <init>(Lcom/applovin/mediation/AppLovinNativeAdapter;Lcom/google/android/gms/ads/mediation/MediationNativeListener;Lcom/applovin/sdk/AppLovinSdk;Landroid/content/Context;)V
    .locals 1
    .param p1, "adapter"    # Lcom/applovin/mediation/AppLovinNativeAdapter;
    .param p2, "nativeListener"    # Lcom/google/android/gms/ads/mediation/MediationNativeListener;
    .param p3, "sdk"    # Lcom/applovin/sdk/AppLovinSdk;
    .param p4, "context"    # Landroid/content/Context;

    .prologue
    .line 30
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 31
    iput-object p1, p0, Lcom/applovin/mediation/AppLovinNativeAdListener;->mAdapter:Lcom/applovin/mediation/AppLovinNativeAdapter;

    .line 32
    iput-object p2, p0, Lcom/applovin/mediation/AppLovinNativeAdListener;->mNativeListener:Lcom/google/android/gms/ads/mediation/MediationNativeListener;

    .line 33
    iput-object p3, p0, Lcom/applovin/mediation/AppLovinNativeAdListener;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    .line 34
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p4}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/applovin/mediation/AppLovinNativeAdListener;->mContextWeakReference:Ljava/lang/ref/WeakReference;

    .line 35
    return-void
.end method

.method static synthetic access$000(Lcom/applovin/mediation/AppLovinNativeAdListener;)Lcom/applovin/mediation/AppLovinNativeAdapter;
    .locals 1
    .param p0, "x0"    # Lcom/applovin/mediation/AppLovinNativeAdListener;

    .prologue
    .line 19
    iget-object v0, p0, Lcom/applovin/mediation/AppLovinNativeAdListener;->mAdapter:Lcom/applovin/mediation/AppLovinNativeAdapter;

    return-object v0
.end method

.method static synthetic access$100(Lcom/applovin/mediation/AppLovinNativeAdListener;)Lcom/google/android/gms/ads/mediation/MediationNativeListener;
    .locals 1
    .param p0, "x0"    # Lcom/applovin/mediation/AppLovinNativeAdListener;

    .prologue
    .line 19
    iget-object v0, p0, Lcom/applovin/mediation/AppLovinNativeAdListener;->mNativeListener:Lcom/google/android/gms/ads/mediation/MediationNativeListener;

    return-object v0
.end method

.method private static isValidNativeAd(Lcom/applovin/nativeAds/AppLovinNativeAd;)Z
    .locals 1
    .param p0, "nativeAd"    # Lcom/applovin/nativeAds/AppLovinNativeAd;

    .prologue
    .line 110
    invoke-interface {p0}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getImageUrl()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_0

    invoke-interface {p0}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getIconUrl()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_0

    .line 111
    invoke-interface {p0}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getTitle()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_0

    invoke-interface {p0}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getDescriptionText()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_0

    .line 112
    invoke-interface {p0}, Lcom/applovin/nativeAds/AppLovinNativeAd;->getCtaText()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method private notifyAdFailure(I)V
    .locals 1
    .param p1, "errorCode"    # I

    .prologue
    .line 95
    new-instance v0, Lcom/applovin/mediation/AppLovinNativeAdListener$2;

    invoke-direct {v0, p0, p1}, Lcom/applovin/mediation/AppLovinNativeAdListener$2;-><init>(Lcom/applovin/mediation/AppLovinNativeAdListener;I)V

    invoke-static {v0}, Lcom/applovin/sdk/AppLovinSdkUtils;->runOnUiThread(Ljava/lang/Runnable;)V

    .line 101
    return-void
.end method


# virtual methods
.method public onNativeAdImagePrecachingFailed(Lcom/applovin/nativeAds/AppLovinNativeAd;I)V
    .locals 3
    .param p1, "ad"    # Lcom/applovin/nativeAds/AppLovinNativeAd;
    .param p2, "errorCode"    # I

    .prologue
    .line 80
    sget-object v0, Lcom/applovin/mediation/AppLovinNativeAdapter;->TAG:Ljava/lang/String;

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Native ad failed to pre cache images "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 81
    invoke-static {p2}, Lcom/applovin/mediation/AppLovinUtils;->toAdMobErrorCode(I)I

    move-result v0

    invoke-direct {p0, v0}, Lcom/applovin/mediation/AppLovinNativeAdListener;->notifyAdFailure(I)V

    .line 82
    return-void
.end method

.method public onNativeAdImagesPrecached(Lcom/applovin/nativeAds/AppLovinNativeAd;)V
    .locals 4
    .param p1, "ad"    # Lcom/applovin/nativeAds/AppLovinNativeAd;

    .prologue
    .line 57
    iget-object v2, p0, Lcom/applovin/mediation/AppLovinNativeAdListener;->mContextWeakReference:Ljava/lang/ref/WeakReference;

    invoke-virtual {v2}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/content/Context;

    .line 58
    .local v0, "context":Landroid/content/Context;
    if-nez v0, :cond_0

    .line 59
    sget-object v2, Lcom/applovin/mediation/AppLovinNativeAdapter;->TAG:Ljava/lang/String;

    const-string v3, "Failed to create mapper. Context is null."

    invoke-static {v2, v3}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 60
    const/4 v2, 0x0

    invoke-direct {p0, v2}, Lcom/applovin/mediation/AppLovinNativeAdListener;->notifyAdFailure(I)V

    .line 71
    :goto_0
    return-void

    .line 63
    :cond_0
    new-instance v1, Lcom/applovin/mediation/AppLovinNativeAdMapper;

    invoke-direct {v1, p1, v0}, Lcom/applovin/mediation/AppLovinNativeAdMapper;-><init>(Lcom/applovin/nativeAds/AppLovinNativeAd;Landroid/content/Context;)V

    .line 64
    .local v1, "mapper":Lcom/applovin/mediation/AppLovinNativeAdMapper;
    sget-object v2, Lcom/applovin/mediation/AppLovinNativeAdapter;->TAG:Ljava/lang/String;

    const-string v3, "Native ad loaded."

    invoke-static {v2, v3}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 65
    new-instance v2, Lcom/applovin/mediation/AppLovinNativeAdListener$1;

    invoke-direct {v2, p0, v1}, Lcom/applovin/mediation/AppLovinNativeAdListener$1;-><init>(Lcom/applovin/mediation/AppLovinNativeAdListener;Lcom/applovin/mediation/AppLovinNativeAdMapper;)V

    invoke-static {v2}, Lcom/applovin/sdk/AppLovinSdkUtils;->runOnUiThread(Ljava/lang/Runnable;)V

    goto :goto_0
.end method

.method public onNativeAdVideoPrecachingFailed(Lcom/applovin/nativeAds/AppLovinNativeAd;I)V
    .locals 0
    .param p1, "ad"    # Lcom/applovin/nativeAds/AppLovinNativeAd;
    .param p2, "errorCode"    # I

    .prologue
    .line 87
    return-void
.end method

.method public onNativeAdVideoPreceached(Lcom/applovin/nativeAds/AppLovinNativeAd;)V
    .locals 0
    .param p1, "ad"    # Lcom/applovin/nativeAds/AppLovinNativeAd;

    .prologue
    .line 76
    return-void
.end method

.method public onNativeAdsFailedToLoad(I)V
    .locals 3
    .param p1, "errorCode"    # I

    .prologue
    .line 50
    sget-object v0, Lcom/applovin/mediation/AppLovinNativeAdapter;->TAG:Ljava/lang/String;

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Native ad failed to load "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 51
    invoke-static {p1}, Lcom/applovin/mediation/AppLovinUtils;->toAdMobErrorCode(I)I

    move-result v0

    invoke-direct {p0, v0}, Lcom/applovin/mediation/AppLovinNativeAdListener;->notifyAdFailure(I)V

    .line 52
    return-void
.end method

.method public onNativeAdsLoaded(Ljava/util/List;)V
    .locals 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List",
            "<",
            "Lcom/applovin/nativeAds/AppLovinNativeAd;",
            ">;)V"
        }
    .end annotation

    .prologue
    .local p1, "nativeAds":Ljava/util/List;, "Ljava/util/List<Lcom/applovin/nativeAds/AppLovinNativeAd;>;"
    const/4 v2, 0x0

    .line 39
    invoke-interface {p1}, Ljava/util/List;->size()I

    move-result v0

    if-lez v0, :cond_0

    invoke-interface {p1, v2}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/applovin/nativeAds/AppLovinNativeAd;

    invoke-static {v0}, Lcom/applovin/mediation/AppLovinNativeAdListener;->isValidNativeAd(Lcom/applovin/nativeAds/AppLovinNativeAd;)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 40
    iget-object v0, p0, Lcom/applovin/mediation/AppLovinNativeAdListener;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    invoke-virtual {v0}, Lcom/applovin/sdk/AppLovinSdk;->getNativeAdService()Lcom/applovin/nativeAds/AppLovinNativeAdService;

    move-result-object v1

    invoke-interface {p1, v2}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/applovin/nativeAds/AppLovinNativeAd;

    invoke-interface {v1, v0, p0}, Lcom/applovin/nativeAds/AppLovinNativeAdService;->precacheResources(Lcom/applovin/nativeAds/AppLovinNativeAd;Lcom/applovin/nativeAds/AppLovinNativeAdPrecacheListener;)V

    .line 46
    :goto_0
    return-void

    .line 42
    :cond_0
    sget-object v0, Lcom/applovin/mediation/AppLovinNativeAdapter;->TAG:Ljava/lang/String;

    const-string v1, "Ad from AppLovin doesn\'t have all assets required for the app install ad format"

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 44
    const/4 v0, 0x3

    invoke-direct {p0, v0}, Lcom/applovin/mediation/AppLovinNativeAdListener;->notifyAdFailure(I)V

    goto :goto_0
.end method
