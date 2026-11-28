.class public Lcom/applovin/mediation/AppLovinUtils;
.super Ljava/lang/Object;
.source "AppLovinUtils.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/applovin/mediation/AppLovinUtils$ServerParameterKeys;
    }
.end annotation


# static fields
.field private static final BANNER_HEIGHT_OFFSET_TOLERANCE:I = 0xa

.field private static final BANNER_STANDARD_HEIGHT:I = 0x32

.field private static final DEFAULT_ZONE:Ljava/lang/String; = ""


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 20
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static androidManifestHasValidSdkKey(Landroid/content/Context;)Z
    .locals 4
    .param p0, "context"    # Landroid/content/Context;

    .prologue
    const/4 v2, 0x0

    .line 61
    invoke-static {p0}, Lcom/applovin/mediation/AppLovinUtils;->retrieveMetadata(Landroid/content/Context;)Landroid/os/Bundle;

    move-result-object v0

    .line 62
    .local v0, "metaData":Landroid/os/Bundle;
    if-eqz v0, :cond_0

    .line 63
    const-string v3, "applovin.sdk.key"

    invoke-virtual {v0, v3}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    .line 64
    .local v1, "sdkKey":Ljava/lang/String;
    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v3

    if-nez v3, :cond_0

    const/4 v2, 0x1

    .line 67
    .end local v1    # "sdkKey":Ljava/lang/String;
    :cond_0
    return v2
.end method

.method public static appLovinAdSizeFromAdMobAdSize(Lcom/google/android/gms/ads/AdSize;)Lcom/applovin/sdk/AppLovinAdSize;
    .locals 4
    .param p0, "adSize"    # Lcom/google/android/gms/ads/AdSize;

    .prologue
    .line 134
    invoke-virtual {p0}, Lcom/google/android/gms/ads/AdSize;->getWidth()I

    move-result v2

    const/4 v3, -0x1

    if-ne v2, v3, :cond_1

    .line 135
    invoke-virtual {p0}, Lcom/google/android/gms/ads/AdSize;->getHeight()I

    move-result v2

    const/4 v3, -0x2

    if-ne v2, v3, :cond_1

    const/4 v0, 0x1

    .line 137
    .local v0, "isSmartBanner":Z
    :goto_0
    sget-object v2, Lcom/google/android/gms/ads/AdSize;->BANNER:Lcom/google/android/gms/ads/AdSize;

    invoke-virtual {v2, p0}, Lcom/google/android/gms/ads/AdSize;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-nez v2, :cond_0

    sget-object v2, Lcom/google/android/gms/ads/AdSize;->LARGE_BANNER:Lcom/google/android/gms/ads/AdSize;

    invoke-virtual {v2, p0}, Lcom/google/android/gms/ads/AdSize;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-nez v2, :cond_0

    if-eqz v0, :cond_2

    .line 138
    :cond_0
    sget-object v2, Lcom/applovin/sdk/AppLovinAdSize;->BANNER:Lcom/applovin/sdk/AppLovinAdSize;

    .line 150
    :goto_1
    return-object v2

    .line 135
    .end local v0    # "isSmartBanner":Z
    :cond_1
    const/4 v0, 0x0

    goto :goto_0

    .line 139
    .restart local v0    # "isSmartBanner":Z
    :cond_2
    sget-object v2, Lcom/google/android/gms/ads/AdSize;->MEDIUM_RECTANGLE:Lcom/google/android/gms/ads/AdSize;

    invoke-virtual {v2, p0}, Lcom/google/android/gms/ads/AdSize;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-eqz v2, :cond_3

    .line 140
    sget-object v2, Lcom/applovin/sdk/AppLovinAdSize;->MREC:Lcom/applovin/sdk/AppLovinAdSize;

    goto :goto_1

    .line 141
    :cond_3
    sget-object v2, Lcom/google/android/gms/ads/AdSize;->LEADERBOARD:Lcom/google/android/gms/ads/AdSize;

    invoke-virtual {v2, p0}, Lcom/google/android/gms/ads/AdSize;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-eqz v2, :cond_4

    .line 142
    sget-object v2, Lcom/applovin/sdk/AppLovinAdSize;->LEADER:Lcom/applovin/sdk/AppLovinAdSize;

    goto :goto_1

    .line 146
    :cond_4
    invoke-virtual {p0}, Lcom/google/android/gms/ads/AdSize;->getHeight()I

    move-result v2

    rsub-int/lit8 v2, v2, 0x32

    invoke-static {v2}, Ljava/lang/Math;->abs(I)I

    move-result v1

    .line 147
    .local v1, "offset":I
    const/16 v2, 0xa

    if-gt v1, v2, :cond_5

    .line 148
    sget-object v2, Lcom/applovin/sdk/AppLovinAdSize;->BANNER:Lcom/applovin/sdk/AppLovinAdSize;

    goto :goto_1

    .line 150
    :cond_5
    const/4 v2, 0x0

    goto :goto_1
.end method

.method private static retrieveMetadata(Landroid/content/Context;)Landroid/os/Bundle;
    .locals 4
    .param p0, "context"    # Landroid/content/Context;

    .prologue
    .line 72
    :try_start_0
    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v1

    .line 73
    .local v1, "pm":Landroid/content/pm/PackageManager;
    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v2

    const/16 v3, 0x80

    invoke-virtual {v1, v2, v3}, Landroid/content/pm/PackageManager;->getApplicationInfo(Ljava/lang/String;I)Landroid/content/pm/ApplicationInfo;

    move-result-object v0

    .line 76
    .local v0, "ai":Landroid/content/pm/ApplicationInfo;
    iget-object v2, v0, Landroid/content/pm/ApplicationInfo;->metaData:Landroid/os/Bundle;
    :try_end_0
    .catch Landroid/content/pm/PackageManager$NameNotFoundException; {:try_start_0 .. :try_end_0} :catch_0

    .line 80
    .end local v0    # "ai":Landroid/content/pm/ApplicationInfo;
    .end local v1    # "pm":Landroid/content/pm/PackageManager;
    :goto_0
    return-object v2

    .line 77
    :catch_0
    move-exception v2

    .line 80
    const/4 v2, 0x0

    goto :goto_0
.end method

.method public static retrievePlacement(Landroid/os/Bundle;)Ljava/lang/String;
    .locals 1
    .param p0, "serverParameters"    # Landroid/os/Bundle;

    .prologue
    .line 88
    const-string v0, "placement"

    invoke-virtual {p0, v0}, Landroid/os/Bundle;->containsKey(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 89
    const-string v0, "placement"

    invoke-virtual {p0, v0}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    .line 91
    :goto_0
    return-object v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public static retrieveSdk(Landroid/os/Bundle;Landroid/content/Context;)Lcom/applovin/sdk/AppLovinSdk;
    .locals 3
    .param p0, "serverParameters"    # Landroid/os/Bundle;
    .param p1, "context"    # Landroid/content/Context;

    .prologue
    .line 40
    if-eqz p0, :cond_0

    const-string v2, "sdkKey"

    .line 41
    invoke-virtual {p0, v2}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    .line 45
    .local v1, "sdkKey":Ljava/lang/String;
    :goto_0
    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v2

    if-nez v2, :cond_1

    .line 46
    new-instance v2, Lcom/applovin/sdk/AppLovinSdkSettings;

    invoke-direct {v2}, Lcom/applovin/sdk/AppLovinSdkSettings;-><init>()V

    invoke-static {v1, v2, p1}, Lcom/applovin/sdk/AppLovinSdk;->getInstance(Ljava/lang/String;Lcom/applovin/sdk/AppLovinSdkSettings;Landroid/content/Context;)Lcom/applovin/sdk/AppLovinSdk;

    move-result-object v0

    .line 51
    .local v0, "sdk":Lcom/applovin/sdk/AppLovinSdk;
    :goto_1
    const-string v2, "9.2.1.1"

    invoke-virtual {v0, v2}, Lcom/applovin/sdk/AppLovinSdk;->setPluginVersion(Ljava/lang/String;)V

    .line 52
    const-string v2, "admob"

    invoke-virtual {v0, v2}, Lcom/applovin/sdk/AppLovinSdk;->setMediationProvider(Ljava/lang/String;)V

    .line 54
    return-object v0

    .line 41
    .end local v0    # "sdk":Lcom/applovin/sdk/AppLovinSdk;
    .end local v1    # "sdkKey":Ljava/lang/String;
    :cond_0
    const/4 v1, 0x0

    goto :goto_0

    .line 48
    .restart local v1    # "sdkKey":Ljava/lang/String;
    :cond_1
    invoke-static {p1}, Lcom/applovin/sdk/AppLovinSdk;->getInstance(Landroid/content/Context;)Lcom/applovin/sdk/AppLovinSdk;

    move-result-object v0

    .restart local v0    # "sdk":Lcom/applovin/sdk/AppLovinSdk;
    goto :goto_1
.end method

.method public static retrieveZoneId(Landroid/os/Bundle;)Ljava/lang/String;
    .locals 1
    .param p0, "serverParameters"    # Landroid/os/Bundle;

    .prologue
    .line 100
    const-string v0, "zone_id"

    invoke-virtual {p0, v0}, Landroid/os/Bundle;->containsKey(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 101
    const-string v0, "zone_id"

    invoke-virtual {p0, v0}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    .line 103
    :goto_0
    return-object v0

    :cond_0
    const-string v0, ""

    goto :goto_0
.end method

.method public static shouldMuteAudio(Landroid/os/Bundle;)Z
    .locals 1
    .param p0, "networkExtras"    # Landroid/os/Bundle;

    .prologue
    .line 111
    if-eqz p0, :cond_0

    const-string v0, "mute_audio"

    invoke-virtual {p0, v0}, Landroid/os/Bundle;->getBoolean(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public static toAdMobErrorCode(I)I
    .locals 1
    .param p0, "applovinErrorCode"    # I

    .prologue
    .line 121
    const/16 v0, 0xcc

    if-ne p0, v0, :cond_0

    .line 122
    const/4 v0, 0x3

    .line 126
    :goto_0
    return v0

    .line 123
    :cond_0
    const/16 v0, -0x66

    if-ne p0, v0, :cond_1

    .line 124
    const/4 v0, 0x2

    goto :goto_0

    .line 126
    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method
