.class public final Lcom/google/vr/cardboard/LegacyVrParamsProvider;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Lcom/google/vr/cardboard/VrParamsProvider;


# static fields
.field private static final TAG:Ljava/lang/String;


# instance fields
.field private final context:Landroid/content/Context;


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 16
    const-class v0, Lcom/google/vr/cardboard/LegacyVrParamsProvider;

    invoke-virtual {v0}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/google/vr/cardboard/LegacyVrParamsProvider;->TAG:Ljava/lang/String;

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;)V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    invoke-virtual {p1}, Landroid/content/Context;->getApplicationContext()Landroid/content/Context;

    move-result-object v0

    iput-object v0, p0, Lcom/google/vr/cardboard/LegacyVrParamsProvider;->context:Landroid/content/Context;

    .line 3
    return-void
.end method


# virtual methods
.method public final close()V
    .locals 0

    .prologue
    .line 15
    return-void
.end method

.method public final readDeviceParams()Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;
    .locals 1

    .prologue
    .line 4
    invoke-static {}, Lcom/google/vr/cardboard/ConfigUtils;->readDeviceParamsFromExternalStorage()Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;

    move-result-object v0

    return-object v0
.end method

.method public final readDisplayParams()Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;
    .locals 1

    .prologue
    .line 8
    invoke-static {}, Lcom/google/vr/cardboard/ConfigUtils;->readDisplayParamsFromExternalStorage()Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;

    move-result-object v0

    .line 9
    if-nez v0, :cond_0

    .line 10
    iget-object v0, p0, Lcom/google/vr/cardboard/LegacyVrParamsProvider;->context:Landroid/content/Context;

    invoke-static {v0}, Lcom/google/vr/cardboard/PpiOverrides;->getPpiOverride(Landroid/content/Context;)Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;

    move-result-object v0

    .line 11
    :cond_0
    return-object v0
.end method

.method public final readSdkConfigurationParams(Lcom/google/vr/sdk/proto/nano/SdkConfiguration$SdkConfigurationRequest;)Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;
    .locals 1

    .prologue
    .line 14
    const/4 v0, 0x0

    return-object v0
.end method

.method public final readUserPrefs()Lcom/google/vr/sdk/proto/nano/Preferences$UserPrefs;
    .locals 1

    .prologue
    .line 12
    const/4 v0, 0x0

    return-object v0
.end method

.method public final updateUserPrefs(Lcom/google/vr/sdk/proto/nano/Preferences$UserPrefs;)Z
    .locals 1

    .prologue
    .line 13
    const/4 v0, 0x0

    return v0
.end method

.method public final writeDeviceParams(Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;)Z
    .locals 1

    .prologue
    .line 5
    if-nez p1, :cond_0

    .line 6
    invoke-static {}, Lcom/google/vr/cardboard/ConfigUtils;->removeDeviceParamsFromExternalStorage()Z

    move-result v0

    .line 7
    :goto_0
    return v0

    :cond_0
    invoke-static {p1}, Lcom/google/vr/cardboard/ConfigUtils;->writeDeviceParamsToExternalStorage(Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;)Z

    move-result v0

    goto :goto_0
.end method
