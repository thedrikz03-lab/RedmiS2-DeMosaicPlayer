.class public Lcom/applovin/mediation/ApplovinAdapter;
.super Lcom/google/ads/mediation/applovin/AppLovinMediationAdapter;
.source "ApplovinAdapter.java"

# interfaces
.implements Lcom/google/android/gms/ads/mediation/MediationBannerAdapter;
.implements Lcom/google/android/gms/ads/mediation/MediationInterstitialAdapter;
.implements Lcom/google/android/gms/ads/mediation/OnContextChangedListener;
.implements Lcom/google/android/gms/ads/mediation/MediationRewardedAd;


# static fields
.field private static final BANNER_HEIGHT_OFFSET_TOLERANCE:I = 0xa

.field private static final BANNER_STANDARD_HEIGHT:I = 0x32

.field private static final INTERSTITIAL_AD_QUEUES:Ljava/util/HashMap;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/HashMap",
            "<",
            "Ljava/lang/String;",
            "Ljava/util/Queue",
            "<",
            "Lcom/applovin/sdk/AppLovinAd;",
            ">;>;"
        }
    .end annotation
.end field

.field private static final INTERSTITIAL_AD_QUEUES_LOCK:Ljava/lang/Object;

.field private static final LOGGING_ENABLED:Z = true


# instance fields
.field private mAdView:Lcom/applovin/adview/AppLovinAdView;

.field private mContext:Landroid/content/Context;

.field private mMediationInterstitialListener:Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;

.field private mNetworkExtras:Landroid/os/Bundle;

.field private mPlacement:Ljava/lang/String;

.field private mSdk:Lcom/applovin/sdk/AppLovinSdk;

.field private mZoneId:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 54
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    sput-object v0, Lcom/applovin/mediation/ApplovinAdapter;->INTERSTITIAL_AD_QUEUES:Ljava/util/HashMap;

    .line 56
    new-instance v0, Ljava/lang/Object;

    invoke-direct {v0}, Ljava/lang/Object;-><init>()V

    sput-object v0, Lcom/applovin/mediation/ApplovinAdapter;->INTERSTITIAL_AD_QUEUES_LOCK:Ljava/lang/Object;

    return-void
.end method

.method public constructor <init>()V
    .locals 0

    .prologue
    .line 45
    invoke-direct {p0}, Lcom/google/ads/mediation/applovin/AppLovinMediationAdapter;-><init>()V

    return-void
.end method

.method static synthetic access$000(Lcom/applovin/mediation/ApplovinAdapter;)Ljava/lang/String;
    .locals 1
    .param p0, "x0"    # Lcom/applovin/mediation/ApplovinAdapter;

    .prologue
    .line 45
    iget-object v0, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    return-object v0
.end method

.method static synthetic access$100(Lcom/applovin/mediation/ApplovinAdapter;)Ljava/lang/String;
    .locals 1
    .param p0, "x0"    # Lcom/applovin/mediation/ApplovinAdapter;

    .prologue
    .line 45
    iget-object v0, p0, Lcom/applovin/mediation/ApplovinAdapter;->mPlacement:Ljava/lang/String;

    return-object v0
.end method

.method static synthetic access$200()Ljava/lang/Object;
    .locals 1

    .prologue
    .line 45
    sget-object v0, Lcom/applovin/mediation/ApplovinAdapter;->INTERSTITIAL_AD_QUEUES_LOCK:Ljava/lang/Object;

    return-object v0
.end method

.method static synthetic access$300()Ljava/util/HashMap;
    .locals 1

    .prologue
    .line 45
    sget-object v0, Lcom/applovin/mediation/ApplovinAdapter;->INTERSTITIAL_AD_QUEUES:Ljava/util/HashMap;

    return-object v0
.end method

.method static synthetic access$400(Lcom/applovin/mediation/ApplovinAdapter;)Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;
    .locals 1
    .param p0, "x0"    # Lcom/applovin/mediation/ApplovinAdapter;

    .prologue
    .line 45
    iget-object v0, p0, Lcom/applovin/mediation/ApplovinAdapter;->mMediationInterstitialListener:Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;

    return-object v0
.end method

.method private appLovinAdSizeFromAdMobAdSize(Lcom/google/android/gms/ads/AdSize;)Lcom/applovin/sdk/AppLovinAdSize;
    .locals 4
    .param p1, "adSize"    # Lcom/google/android/gms/ads/AdSize;

    .prologue
    .line 247
    invoke-virtual {p1}, Lcom/google/android/gms/ads/AdSize;->getWidth()I

    move-result v2

    const/4 v3, -0x1

    if-ne v2, v3, :cond_1

    .line 248
    invoke-virtual {p1}, Lcom/google/android/gms/ads/AdSize;->getHeight()I

    move-result v2

    const/4 v3, -0x2

    if-ne v2, v3, :cond_1

    const/4 v0, 0x1

    .line 250
    .local v0, "isSmartBanner":Z
    :goto_0
    sget-object v2, Lcom/google/android/gms/ads/AdSize;->BANNER:Lcom/google/android/gms/ads/AdSize;

    invoke-virtual {v2, p1}, Lcom/google/android/gms/ads/AdSize;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-nez v2, :cond_0

    sget-object v2, Lcom/google/android/gms/ads/AdSize;->LARGE_BANNER:Lcom/google/android/gms/ads/AdSize;

    invoke-virtual {v2, p1}, Lcom/google/android/gms/ads/AdSize;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-nez v2, :cond_0

    if-eqz v0, :cond_2

    .line 251
    :cond_0
    sget-object v2, Lcom/applovin/sdk/AppLovinAdSize;->BANNER:Lcom/applovin/sdk/AppLovinAdSize;

    .line 264
    :goto_1
    return-object v2

    .line 248
    .end local v0    # "isSmartBanner":Z
    :cond_1
    const/4 v0, 0x0

    goto :goto_0

    .line 252
    .restart local v0    # "isSmartBanner":Z
    :cond_2
    sget-object v2, Lcom/google/android/gms/ads/AdSize;->MEDIUM_RECTANGLE:Lcom/google/android/gms/ads/AdSize;

    invoke-virtual {v2, p1}, Lcom/google/android/gms/ads/AdSize;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-eqz v2, :cond_3

    .line 253
    sget-object v2, Lcom/applovin/sdk/AppLovinAdSize;->MREC:Lcom/applovin/sdk/AppLovinAdSize;

    goto :goto_1

    .line 254
    :cond_3
    sget-object v2, Lcom/google/android/gms/ads/AdSize;->LEADERBOARD:Lcom/google/android/gms/ads/AdSize;

    invoke-virtual {v2, p1}, Lcom/google/android/gms/ads/AdSize;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-eqz v2, :cond_4

    .line 255
    sget-object v2, Lcom/applovin/sdk/AppLovinAdSize;->LEADER:Lcom/applovin/sdk/AppLovinAdSize;

    goto :goto_1

    .line 259
    :cond_4
    invoke-virtual {p1}, Lcom/google/android/gms/ads/AdSize;->getHeight()I

    move-result v2

    rsub-int/lit8 v2, v2, 0x32

    invoke-static {v2}, Ljava/lang/Math;->abs(I)I

    move-result v1

    .line 260
    .local v1, "offset":I
    const/16 v2, 0xa

    if-gt v1, v2, :cond_5

    .line 261
    sget-object v2, Lcom/applovin/sdk/AppLovinAdSize;->BANNER:Lcom/applovin/sdk/AppLovinAdSize;

    goto :goto_1

    .line 264
    :cond_5
    const/4 v2, 0x0

    goto :goto_1
.end method

.method public static log(ILjava/lang/String;)V
    .locals 1
    .param p0, "priority"    # I
    .param p1, "message"    # Ljava/lang/String;

    .prologue
    .line 293
    const-string v0, "AppLovinAdapter"

    invoke-static {p0, v0, p1}, Landroid/util/Log;->println(ILjava/lang/String;Ljava/lang/String;)I

    .line 295
    return-void
.end method


# virtual methods
.method public getBannerView()Landroid/view/View;
    .locals 1

    .prologue
    .line 242
    iget-object v0, p0, Lcom/applovin/mediation/ApplovinAdapter;->mAdView:Lcom/applovin/adview/AppLovinAdView;

    return-object v0
.end method

.method public onContextChanged(Landroid/content/Context;)V
    .locals 3
    .param p1, "context"    # Landroid/content/Context;

    .prologue
    .line 284
    if-eqz p1, :cond_0

    .line 285
    const/4 v0, 0x3

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Context changed: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/applovin/mediation/ApplovinAdapter;->log(ILjava/lang/String;)V

    .line 286
    iput-object p1, p0, Lcom/applovin/mediation/ApplovinAdapter;->mContext:Landroid/content/Context;

    .line 288
    :cond_0
    return-void
.end method

.method public onDestroy()V
    .locals 0

    .prologue
    .line 278
    return-void
.end method

.method public onPause()V
    .locals 0

    .prologue
    .line 270
    return-void
.end method

.method public onResume()V
    .locals 0

    .prologue
    .line 274
    return-void
.end method

.method public requestBannerAd(Landroid/content/Context;Lcom/google/android/gms/ads/mediation/MediationBannerListener;Landroid/os/Bundle;Lcom/google/android/gms/ads/AdSize;Lcom/google/android/gms/ads/mediation/MediationAdRequest;Landroid/os/Bundle;)V
    .locals 5
    .param p1, "context"    # Landroid/content/Context;
    .param p2, "mediationBannerListener"    # Lcom/google/android/gms/ads/mediation/MediationBannerListener;
    .param p3, "serverParameters"    # Landroid/os/Bundle;
    .param p4, "adSize"    # Lcom/google/android/gms/ads/AdSize;
    .param p5, "mediationAdRequest"    # Lcom/google/android/gms/ads/mediation/MediationAdRequest;
    .param p6, "networkExtras"    # Landroid/os/Bundle;

    .prologue
    .line 203
    invoke-static {p3, p1}, Lcom/applovin/mediation/AppLovinUtils;->retrieveSdk(Landroid/os/Bundle;Landroid/content/Context;)Lcom/applovin/sdk/AppLovinSdk;

    move-result-object v2

    iput-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    .line 205
    invoke-static {p3}, Lcom/applovin/mediation/AppLovinUtils;->retrievePlacement(Landroid/os/Bundle;)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mPlacement:Ljava/lang/String;

    .line 206
    invoke-static {p3}, Lcom/applovin/mediation/AppLovinUtils;->retrieveZoneId(Landroid/os/Bundle;)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    .line 208
    const/4 v2, 0x3

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Requesting banner of size "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, p4}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v3

    const-string v4, " for zone: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    const-string v4, " and placement: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mPlacement:Ljava/lang/String;

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-static {v2, v3}, Lcom/applovin/mediation/ApplovinAdapter;->log(ILjava/lang/String;)V

    .line 212
    invoke-direct {p0, p4}, Lcom/applovin/mediation/ApplovinAdapter;->appLovinAdSizeFromAdMobAdSize(Lcom/google/android/gms/ads/AdSize;)Lcom/applovin/sdk/AppLovinAdSize;

    move-result-object v0

    .line 213
    .local v0, "appLovinAdSize":Lcom/applovin/sdk/AppLovinAdSize;
    if-eqz v0, :cond_1

    .line 214
    new-instance v2, Lcom/applovin/adview/AppLovinAdView;

    iget-object v3, p0, Lcom/applovin/mediation/ApplovinAdapter;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    invoke-direct {v2, v3, v0, p1}, Lcom/applovin/adview/AppLovinAdView;-><init>(Lcom/applovin/sdk/AppLovinSdk;Lcom/applovin/sdk/AppLovinAdSize;Landroid/content/Context;)V

    iput-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mAdView:Lcom/applovin/adview/AppLovinAdView;

    .line 216
    new-instance v1, Lcom/applovin/mediation/AppLovinBannerAdListener;

    iget-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    iget-object v3, p0, Lcom/applovin/mediation/ApplovinAdapter;->mAdView:Lcom/applovin/adview/AppLovinAdView;

    invoke-direct {v1, v2, v3, p0, p2}, Lcom/applovin/mediation/AppLovinBannerAdListener;-><init>(Ljava/lang/String;Lcom/applovin/adview/AppLovinAdView;Lcom/applovin/mediation/ApplovinAdapter;Lcom/google/android/gms/ads/mediation/MediationBannerListener;)V

    .line 218
    .local v1, "listener":Lcom/applovin/mediation/AppLovinBannerAdListener;
    iget-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mAdView:Lcom/applovin/adview/AppLovinAdView;

    invoke-virtual {v2, v1}, Lcom/applovin/adview/AppLovinAdView;->setAdDisplayListener(Lcom/applovin/sdk/AppLovinAdDisplayListener;)V

    .line 219
    iget-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mAdView:Lcom/applovin/adview/AppLovinAdView;

    invoke-virtual {v2, v1}, Lcom/applovin/adview/AppLovinAdView;->setAdClickListener(Lcom/applovin/sdk/AppLovinAdClickListener;)V

    .line 220
    iget-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mAdView:Lcom/applovin/adview/AppLovinAdView;

    invoke-virtual {v2, v1}, Lcom/applovin/adview/AppLovinAdView;->setAdViewEventListener(Lcom/applovin/adview/AppLovinAdViewEventListener;)V

    .line 222
    iget-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    invoke-static {v2}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v2

    if-nez v2, :cond_0

    .line 223
    iget-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    invoke-virtual {v2}, Lcom/applovin/sdk/AppLovinSdk;->getAdService()Lcom/applovin/sdk/AppLovinAdService;

    move-result-object v2

    iget-object v3, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    invoke-interface {v2, v3, v1}, Lcom/applovin/sdk/AppLovinAdService;->loadNextAdForZoneId(Ljava/lang/String;Lcom/applovin/sdk/AppLovinAdLoadListener;)V

    .line 238
    .end local v1    # "listener":Lcom/applovin/mediation/AppLovinBannerAdListener;
    :goto_0
    return-void

    .line 225
    .restart local v1    # "listener":Lcom/applovin/mediation/AppLovinBannerAdListener;
    :cond_0
    iget-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    invoke-virtual {v2}, Lcom/applovin/sdk/AppLovinSdk;->getAdService()Lcom/applovin/sdk/AppLovinAdService;

    move-result-object v2

    invoke-interface {v2, v0, v1}, Lcom/applovin/sdk/AppLovinAdService;->loadNextAd(Lcom/applovin/sdk/AppLovinAdSize;Lcom/applovin/sdk/AppLovinAdLoadListener;)V

    goto :goto_0

    .line 228
    .end local v1    # "listener":Lcom/applovin/mediation/AppLovinBannerAdListener;
    :cond_1
    const/4 v2, 0x6

    const-string v3, "Failed to request banner with unsupported size"

    invoke-static {v2, v3}, Lcom/applovin/mediation/ApplovinAdapter;->log(ILjava/lang/String;)V

    .line 230
    new-instance v2, Lcom/applovin/mediation/ApplovinAdapter$3;

    invoke-direct {v2, p0, p2}, Lcom/applovin/mediation/ApplovinAdapter$3;-><init>(Lcom/applovin/mediation/ApplovinAdapter;Lcom/google/android/gms/ads/mediation/MediationBannerListener;)V

    invoke-static {v2}, Lcom/applovin/sdk/AppLovinSdkUtils;->runOnUiThread(Ljava/lang/Runnable;)V

    goto :goto_0
.end method

.method public requestInterstitialAd(Landroid/content/Context;Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;Landroid/os/Bundle;Lcom/google/android/gms/ads/mediation/MediationAdRequest;Landroid/os/Bundle;)V
    .locals 5
    .param p1, "context"    # Landroid/content/Context;
    .param p2, "interstitialListener"    # Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;
    .param p3, "serverParameters"    # Landroid/os/Bundle;
    .param p4, "mediationAdRequest"    # Lcom/google/android/gms/ads/mediation/MediationAdRequest;
    .param p5, "networkExtras"    # Landroid/os/Bundle;

    .prologue
    const/4 v4, 0x3

    .line 81
    invoke-static {p3, p1}, Lcom/applovin/mediation/AppLovinUtils;->retrieveSdk(Landroid/os/Bundle;Landroid/content/Context;)Lcom/applovin/sdk/AppLovinSdk;

    move-result-object v2

    iput-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    .line 82
    iput-object p1, p0, Lcom/applovin/mediation/ApplovinAdapter;->mContext:Landroid/content/Context;

    .line 83
    iput-object p5, p0, Lcom/applovin/mediation/ApplovinAdapter;->mNetworkExtras:Landroid/os/Bundle;

    .line 84
    iput-object p2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mMediationInterstitialListener:Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;

    .line 86
    invoke-static {p3}, Lcom/applovin/mediation/AppLovinUtils;->retrievePlacement(Landroid/os/Bundle;)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mPlacement:Ljava/lang/String;

    .line 87
    invoke-static {p3}, Lcom/applovin/mediation/AppLovinUtils;->retrieveZoneId(Landroid/os/Bundle;)Ljava/lang/String;

    move-result-object v2

    iput-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    .line 89
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Requesting interstitial for zone: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget-object v3, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, " and placement: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget-object v3, p0, Lcom/applovin/mediation/ApplovinAdapter;->mPlacement:Ljava/lang/String;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v4, v2}, Lcom/applovin/mediation/ApplovinAdapter;->log(ILjava/lang/String;)V

    .line 93
    new-instance v0, Lcom/applovin/mediation/ApplovinAdapter$1;

    invoke-direct {v0, p0}, Lcom/applovin/mediation/ApplovinAdapter$1;-><init>(Lcom/applovin/mediation/ApplovinAdapter;)V

    .line 131
    .local v0, "adLoadListener":Lcom/applovin/sdk/AppLovinAdLoadListener;
    sget-object v3, Lcom/applovin/mediation/ApplovinAdapter;->INTERSTITIAL_AD_QUEUES_LOCK:Ljava/lang/Object;

    monitor-enter v3

    .line 132
    :try_start_0
    sget-object v2, Lcom/applovin/mediation/ApplovinAdapter;->INTERSTITIAL_AD_QUEUES:Ljava/util/HashMap;

    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    invoke-virtual {v2, v4}, Ljava/util/HashMap;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/util/Queue;

    .line 133
    .local v1, "queue":Ljava/util/Queue;, "Ljava/util/Queue<Lcom/applovin/sdk/AppLovinAd;>;"
    if-eqz v1, :cond_0

    if-eqz v1, :cond_2

    invoke-interface {v1}, Ljava/util/Queue;->isEmpty()Z

    move-result v2

    if-eqz v2, :cond_2

    .line 136
    :cond_0
    iget-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    invoke-static {v2}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v2

    if-nez v2, :cond_1

    .line 137
    iget-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    invoke-virtual {v2}, Lcom/applovin/sdk/AppLovinSdk;->getAdService()Lcom/applovin/sdk/AppLovinAdService;

    move-result-object v2

    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    invoke-interface {v2, v4, v0}, Lcom/applovin/sdk/AppLovinAdService;->loadNextAdForZoneId(Ljava/lang/String;Lcom/applovin/sdk/AppLovinAdLoadListener;)V

    .line 151
    :goto_0
    monitor-exit v3

    .line 152
    return-void

    .line 139
    :cond_1
    iget-object v2, p0, Lcom/applovin/mediation/ApplovinAdapter;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    invoke-virtual {v2}, Lcom/applovin/sdk/AppLovinSdk;->getAdService()Lcom/applovin/sdk/AppLovinAdService;

    move-result-object v2

    sget-object v4, Lcom/applovin/sdk/AppLovinAdSize;->INTERSTITIAL:Lcom/applovin/sdk/AppLovinAdSize;

    invoke-interface {v2, v4, v0}, Lcom/applovin/sdk/AppLovinAdService;->loadNextAd(Lcom/applovin/sdk/AppLovinAdSize;Lcom/applovin/sdk/AppLovinAdLoadListener;)V

    goto :goto_0

    .line 151
    .end local v1    # "queue":Ljava/util/Queue;, "Ljava/util/Queue<Lcom/applovin/sdk/AppLovinAd;>;"
    :catchall_0
    move-exception v2

    monitor-exit v3
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v2

    .line 142
    .restart local v1    # "queue":Ljava/util/Queue;, "Ljava/util/Queue<Lcom/applovin/sdk/AppLovinAd;>;"
    :cond_2
    const/4 v2, 0x3

    :try_start_1
    const-string v4, "Enqueued interstitial found. Finishing load..."

    invoke-static {v2, v4}, Lcom/applovin/mediation/ApplovinAdapter;->log(ILjava/lang/String;)V

    .line 144
    new-instance v2, Lcom/applovin/mediation/ApplovinAdapter$2;

    invoke-direct {v2, p0}, Lcom/applovin/mediation/ApplovinAdapter$2;-><init>(Lcom/applovin/mediation/ApplovinAdapter;)V

    invoke-static {v2}, Lcom/applovin/sdk/AppLovinSdkUtils;->runOnUiThread(Ljava/lang/Runnable;)V
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    goto :goto_0
.end method

.method public showInterstitial()V
    .locals 8

    .prologue
    .line 156
    sget-object v5, Lcom/applovin/mediation/ApplovinAdapter;->INTERSTITIAL_AD_QUEUES_LOCK:Ljava/lang/Object;

    monitor-enter v5

    .line 158
    :try_start_0
    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    invoke-virtual {v4}, Lcom/applovin/sdk/AppLovinSdk;->getSettings()Lcom/applovin/sdk/AppLovinSdkSettings;

    move-result-object v4

    iget-object v6, p0, Lcom/applovin/mediation/ApplovinAdapter;->mNetworkExtras:Landroid/os/Bundle;

    invoke-static {v6}, Lcom/applovin/mediation/AppLovinUtils;->shouldMuteAudio(Landroid/os/Bundle;)Z

    move-result v6

    invoke-virtual {v4, v6}, Lcom/applovin/sdk/AppLovinSdkSettings;->setMuted(Z)V

    .line 160
    sget-object v4, Lcom/applovin/mediation/ApplovinAdapter;->INTERSTITIAL_AD_QUEUES:Ljava/util/HashMap;

    iget-object v6, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    invoke-virtual {v4, v6}, Ljava/util/HashMap;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v3

    check-cast v3, Ljava/util/Queue;

    .line 161
    .local v3, "queue":Ljava/util/Queue;, "Ljava/util/Queue<Lcom/applovin/sdk/AppLovinAd;>;"
    if-eqz v3, :cond_0

    invoke-interface {v3}, Ljava/util/Queue;->poll()Ljava/lang/Object;

    move-result-object v4

    check-cast v4, Lcom/applovin/sdk/AppLovinAd;

    move-object v0, v4

    .line 163
    .local v0, "dequeuedAd":Lcom/applovin/sdk/AppLovinAd;
    :goto_0
    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mSdk:Lcom/applovin/sdk/AppLovinSdk;

    iget-object v6, p0, Lcom/applovin/mediation/ApplovinAdapter;->mContext:Landroid/content/Context;

    .line 164
    invoke-static {v4, v6}, Lcom/applovin/adview/AppLovinInterstitialAd;->create(Lcom/applovin/sdk/AppLovinSdk;Landroid/content/Context;)Lcom/applovin/adview/AppLovinInterstitialAdDialog;

    move-result-object v1

    .line 166
    .local v1, "interstitialAd":Lcom/applovin/adview/AppLovinInterstitialAdDialog;
    new-instance v2, Lcom/applovin/mediation/AppLovinInterstitialAdListener;

    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mMediationInterstitialListener:Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;

    invoke-direct {v2, p0, v4}, Lcom/applovin/mediation/AppLovinInterstitialAdListener;-><init>(Lcom/applovin/mediation/ApplovinAdapter;Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;)V

    .line 168
    .local v2, "listener":Lcom/applovin/mediation/AppLovinInterstitialAdListener;
    invoke-interface {v1, v2}, Lcom/applovin/adview/AppLovinInterstitialAdDialog;->setAdDisplayListener(Lcom/applovin/sdk/AppLovinAdDisplayListener;)V

    .line 169
    invoke-interface {v1, v2}, Lcom/applovin/adview/AppLovinInterstitialAdDialog;->setAdClickListener(Lcom/applovin/sdk/AppLovinAdClickListener;)V

    .line 170
    invoke-interface {v1, v2}, Lcom/applovin/adview/AppLovinInterstitialAdDialog;->setAdVideoPlaybackListener(Lcom/applovin/sdk/AppLovinAdVideoPlaybackListener;)V

    .line 172
    if-eqz v0, :cond_1

    .line 173
    const/4 v4, 0x3

    new-instance v6, Ljava/lang/StringBuilder;

    invoke-direct {v6}, Ljava/lang/StringBuilder;-><init>()V

    const-string v7, "Showing interstitial for zone: "

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    iget-object v7, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    const-string v7, " placement: "

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    iget-object v7, p0, Lcom/applovin/mediation/ApplovinAdapter;->mPlacement:Ljava/lang/String;

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    invoke-virtual {v6}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v6

    invoke-static {v4, v6}, Lcom/applovin/mediation/ApplovinAdapter;->log(ILjava/lang/String;)V

    .line 175
    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mPlacement:Ljava/lang/String;

    invoke-interface {v1, v0, v4}, Lcom/applovin/adview/AppLovinInterstitialAdDialog;->showAndRender(Lcom/applovin/sdk/AppLovinAd;Ljava/lang/String;)V

    .line 190
    :goto_1
    monitor-exit v5

    .line 191
    return-void

    .line 161
    .end local v0    # "dequeuedAd":Lcom/applovin/sdk/AppLovinAd;
    .end local v1    # "interstitialAd":Lcom/applovin/adview/AppLovinInterstitialAdDialog;
    .end local v2    # "listener":Lcom/applovin/mediation/AppLovinInterstitialAdListener;
    :cond_0
    const/4 v0, 0x0

    goto :goto_0

    .line 177
    .restart local v0    # "dequeuedAd":Lcom/applovin/sdk/AppLovinAd;
    .restart local v1    # "interstitialAd":Lcom/applovin/adview/AppLovinInterstitialAdDialog;
    .restart local v2    # "listener":Lcom/applovin/mediation/AppLovinInterstitialAdListener;
    :cond_1
    const/4 v4, 0x3

    const-string v6, "Attempting to show interstitial before one was loaded"

    invoke-static {v4, v6}, Lcom/applovin/mediation/ApplovinAdapter;->log(ILjava/lang/String;)V

    .line 180
    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mZoneId:Ljava/lang/String;

    invoke-static {v4}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v4

    if-eqz v4, :cond_2

    invoke-interface {v1}, Lcom/applovin/adview/AppLovinInterstitialAdDialog;->isAdReadyToDisplay()Z

    move-result v4

    if-eqz v4, :cond_2

    .line 181
    const/4 v4, 0x3

    const-string v6, "Showing interstitial preloaded by SDK"

    invoke-static {v4, v6}, Lcom/applovin/mediation/ApplovinAdapter;->log(ILjava/lang/String;)V

    .line 182
    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mPlacement:Ljava/lang/String;

    invoke-interface {v1, v4}, Lcom/applovin/adview/AppLovinInterstitialAdDialog;->show(Ljava/lang/String;)V

    goto :goto_1

    .line 190
    .end local v0    # "dequeuedAd":Lcom/applovin/sdk/AppLovinAd;
    .end local v1    # "interstitialAd":Lcom/applovin/adview/AppLovinInterstitialAdDialog;
    .end local v2    # "listener":Lcom/applovin/mediation/AppLovinInterstitialAdListener;
    .end local v3    # "queue":Ljava/util/Queue;, "Ljava/util/Queue<Lcom/applovin/sdk/AppLovinAd;>;"
    :catchall_0
    move-exception v4

    monitor-exit v5
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v4

    .line 186
    .restart local v0    # "dequeuedAd":Lcom/applovin/sdk/AppLovinAd;
    .restart local v1    # "interstitialAd":Lcom/applovin/adview/AppLovinInterstitialAdDialog;
    .restart local v2    # "listener":Lcom/applovin/mediation/AppLovinInterstitialAdListener;
    .restart local v3    # "queue":Ljava/util/Queue;, "Ljava/util/Queue<Lcom/applovin/sdk/AppLovinAd;>;"
    :cond_2
    :try_start_1
    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mMediationInterstitialListener:Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;

    invoke-interface {v4, p0}, Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;->onAdOpened(Lcom/google/android/gms/ads/mediation/MediationInterstitialAdapter;)V

    .line 187
    iget-object v4, p0, Lcom/applovin/mediation/ApplovinAdapter;->mMediationInterstitialListener:Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;

    invoke-interface {v4, p0}, Lcom/google/android/gms/ads/mediation/MediationInterstitialListener;->onAdClosed(Lcom/google/android/gms/ads/mediation/MediationInterstitialAdapter;)V
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    goto :goto_1
.end method
