.class public Lcom/google/vr/ndk/base/DaydreamUtils;
.super Ljava/lang/Object;
.source "SourceFile"


# static fields
.field static final INTENT_CATEGORY_CARDBOARD:Ljava/lang/String; = "com.google.intent.category.CARDBOARD"

.field static final INTENT_CATEGORY_DAYDREAM:Ljava/lang/String; = "com.google.intent.category.DAYDREAM"

.field static final INTENT_CATEGORY_DAYDREAM_CONTROLLER_OPTIONAL:Ljava/lang/String; = "com.google.intent.category.DAYDREAM_CONTROLLER_OPTIONAL"

.field private static final TAG:Ljava/lang/String; = "DaydreamUtils"

.field private static sDaydreamPhoneOverrideForTesting:Z


# direct methods
.method protected constructor <init>()V
    .locals 0

    .prologue
    .line 47
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method private static canResolveIntent(Landroid/content/pm/PackageManager;Landroid/content/ComponentName;Landroid/content/Intent;)Z
    .locals 3

    .prologue
    .line 38
    const/16 v0, 0x80

    .line 39
    invoke-virtual {p0, p2, v0}, Landroid/content/pm/PackageManager;->queryIntentActivities(Landroid/content/Intent;I)Ljava/util/List;

    move-result-object v0

    .line 40
    if-eqz v0, :cond_1

    .line 41
    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :cond_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v0

    if-eqz v0, :cond_1

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/content/pm/ResolveInfo;

    .line 42
    if-eqz v0, :cond_0

    iget-object v2, v0, Landroid/content/pm/ResolveInfo;->activityInfo:Landroid/content/pm/ActivityInfo;

    if-eqz v2, :cond_0

    iget-object v2, v0, Landroid/content/pm/ResolveInfo;->activityInfo:Landroid/content/pm/ActivityInfo;

    iget-object v2, v2, Landroid/content/pm/ActivityInfo;->name:Ljava/lang/String;

    if-eqz v2, :cond_0

    iget-object v0, v0, Landroid/content/pm/ResolveInfo;->activityInfo:Landroid/content/pm/ActivityInfo;

    iget-object v0, v0, Landroid/content/pm/ActivityInfo;->name:Ljava/lang/String;

    .line 43
    invoke-virtual {p1}, Landroid/content/ComponentName;->getClassName()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v2}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 44
    const/4 v0, 0x1

    .line 46
    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method private static checkHeadsetCompatibility(Landroid/content/pm/PackageManager;Landroid/content/ComponentName;Ljava/lang/String;)Z
    .locals 2

    .prologue
    .line 34
    new-instance v0, Landroid/content/Intent;

    invoke-direct {v0}, Landroid/content/Intent;-><init>()V

    .line 35
    invoke-virtual {p1}, Landroid/content/ComponentName;->getPackageName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/content/Intent;->setPackage(Ljava/lang/String;)Landroid/content/Intent;

    .line 36
    invoke-virtual {v0, p2}, Landroid/content/Intent;->addCategory(Ljava/lang/String;)Landroid/content/Intent;

    .line 37
    invoke-static {p0, p1, v0}, Lcom/google/vr/ndk/base/DaydreamUtils;->canResolveIntent(Landroid/content/pm/PackageManager;Landroid/content/ComponentName;Landroid/content/Intent;)Z

    move-result v0

    return v0
.end method

.method public static getComponentDaydreamCompatibility(Landroid/content/Context;Landroid/content/ComponentName;)Lcom/google/vr/ndk/base/DaydreamCompatibility;
    .locals 1

    .prologue
    .line 10
    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    invoke-static {v0, p1}, Lcom/google/vr/ndk/base/DaydreamUtils;->getComponentDaydreamCompatibility(Landroid/content/pm/PackageManager;Landroid/content/ComponentName;)Lcom/google/vr/ndk/base/DaydreamCompatibility;

    move-result-object v0

    return-object v0
.end method

.method static getComponentDaydreamCompatibility(Landroid/content/pm/PackageManager;Landroid/content/ComponentName;)Lcom/google/vr/ndk/base/DaydreamCompatibility;
    .locals 2

    .prologue
    .line 26
    const/4 v0, 0x0

    .line 27
    const-string v1, "com.google.intent.category.DAYDREAM"

    invoke-static {p0, p1, v1}, Lcom/google/vr/ndk/base/DaydreamUtils;->checkHeadsetCompatibility(Landroid/content/pm/PackageManager;Landroid/content/ComponentName;Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_0

    .line 28
    const/4 v0, 0x1

    .line 29
    :cond_0
    const-string v1, "com.google.intent.category.CARDBOARD"

    invoke-static {p0, p1, v1}, Lcom/google/vr/ndk/base/DaydreamUtils;->checkHeadsetCompatibility(Landroid/content/pm/PackageManager;Landroid/content/ComponentName;Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_1

    .line 30
    or-int/lit8 v0, v0, 0x2

    .line 31
    :cond_1
    const-string v1, "com.google.intent.category.DAYDREAM_CONTROLLER_OPTIONAL"

    invoke-static {p0, p1, v1}, Lcom/google/vr/ndk/base/DaydreamUtils;->checkHeadsetCompatibility(Landroid/content/pm/PackageManager;Landroid/content/ComponentName;Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_2

    .line 32
    or-int/lit8 v0, v0, 0x4

    .line 33
    :cond_2
    new-instance v1, Lcom/google/vr/ndk/base/DaydreamCompatibility;

    invoke-direct {v1, v0}, Lcom/google/vr/ndk/base/DaydreamCompatibility;-><init>(I)V

    return-object v1
.end method

.method public static getDeviceParamsDisplayedName(Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;)Ljava/lang/String;
    .locals 2

    .prologue
    .line 13
    if-nez p0, :cond_0

    .line 14
    const-string v0, "DaydreamUtils"

    const-string v1, "Null params in getDeviceParamsDisplayedName"

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 15
    const-string v0, ""

    .line 16
    :goto_0
    return-object v0

    :cond_0
    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;->getVendor()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p0}, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;->getModel()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/google/vr/ndk/base/DaydreamUtils;->getDeviceParamsDisplayedName(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    goto :goto_0
.end method

.method public static getDeviceParamsDisplayedName(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;
    .locals 2

    .prologue
    .line 17
    if-eqz p0, :cond_0

    if-nez p1, :cond_3

    .line 18
    :cond_0
    const-string v0, "DaydreamUtils"

    const-string v1, "Null vendor/model in getDeviceParamsDisplayedName"

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 19
    if-eqz p1, :cond_2

    .line 25
    :cond_1
    :goto_0
    return-object p1

    .line 19
    :cond_2
    const-string p1, ""

    goto :goto_0

    .line 20
    :cond_3
    const-string v0, "Google, Inc."

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_4

    const-string v0, "Google"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_1

    .line 21
    :cond_4
    const/4 v0, -0x1

    invoke-virtual {p1}, Ljava/lang/String;->hashCode()I

    move-result v1

    sparse-switch v1, :sswitch_data_0

    :cond_5
    :goto_1
    packed-switch v0, :pswitch_data_0

    goto :goto_0

    .line 22
    :pswitch_0
    const-string p1, "Google Cardboard (I/O 2015)"

    goto :goto_0

    .line 21
    :sswitch_0
    const-string v1, "Cardboard"

    invoke-virtual {p1, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_5

    const/4 v0, 0x0

    goto :goto_1

    :sswitch_1
    const-string v1, "Cardboard v1"

    invoke-virtual {p1, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_5

    const/4 v0, 0x1

    goto :goto_1

    .line 23
    :pswitch_1
    const-string p1, "Google Cardboard"

    goto :goto_0

    .line 21
    nop

    :sswitch_data_0
    .sparse-switch
        -0x7e68dadb -> :sswitch_1
        0x68fefdb6 -> :sswitch_0
    .end sparse-switch

    :pswitch_data_0
    .packed-switch 0x0
        :pswitch_0
        :pswitch_1
    .end packed-switch
.end method

.method public static isDaydreamPhone(Landroid/content/Context;)Z
    .locals 2

    .prologue
    .line 1
    sget-boolean v0, Lcom/google/vr/ndk/base/DaydreamUtils;->sDaydreamPhoneOverrideForTesting:Z

    if-eqz v0, :cond_0

    .line 2
    const/4 v0, 0x1

    .line 8
    :goto_0
    return v0

    .line 3
    :cond_0
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x18

    if-ge v0, v1, :cond_1

    .line 4
    const/4 v0, 0x0

    goto :goto_0

    .line 6
    :cond_1
    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    const-string v1, "android.hardware.vr.high_performance"

    .line 7
    invoke-virtual {v0, v1}, Landroid/content/pm/PackageManager;->hasSystemFeature(Ljava/lang/String;)Z

    move-result v0

    goto :goto_0
.end method

.method public static isDaydreamViewer(Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;)Z
    .locals 1

    .prologue
    .line 9
    if-eqz p0, :cond_0

    iget-object v0, p0, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;->daydreamInternal:Lcom/google/vr/sdk/proto/nano/CardboardDevice$DaydreamInternalParams;

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public static setIsDaydreamPhoneForTesting(Z)V
    .locals 0

    .prologue
    .line 11
    sput-boolean p0, Lcom/google/vr/ndk/base/DaydreamUtils;->sDaydreamPhoneOverrideForTesting:Z

    .line 12
    return-void
.end method
