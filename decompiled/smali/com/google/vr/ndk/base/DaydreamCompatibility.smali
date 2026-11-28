.class public Lcom/google/vr/ndk/base/DaydreamCompatibility;
.super Ljava/lang/Object;
.source "SourceFile"


# static fields
.field public static final DAYDREAM_NOT_SUPPORTED:I = 0x1

.field public static final DAYDREAM_OPTIONAL:I = 0x2

.field public static final DAYDREAM_REQUIRED:I = 0x3

.field public static final SUPPORTS_CARDBOARD:I = 0x2

.field public static final SUPPORTS_CONTROLLERLESS_DAYDREAM:I = 0x4

.field public static final SUPPORTS_DAYDREAM:I = 0x1

.field private static final TAG:Ljava/lang/String; = "DaydreamCompatibility"


# instance fields
.field private final supportedHeadsets:I


# direct methods
.method public constructor <init>()V
    .locals 1

    .prologue
    .line 4
    const/4 v0, 0x0

    invoke-direct {p0, v0}, Lcom/google/vr/ndk/base/DaydreamCompatibility;-><init>(I)V

    .line 5
    return-void
.end method

.method public constructor <init>(I)V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    iput p1, p0, Lcom/google/vr/ndk/base/DaydreamCompatibility;->supportedHeadsets:I

    .line 3
    return-void
.end method

.method public static fromDeprecated(I)Lcom/google/vr/ndk/base/DaydreamCompatibility;
    .locals 4

    .prologue
    .line 15
    const/4 v0, 0x0

    .line 16
    packed-switch p0, :pswitch_data_0

    .line 22
    const-string v1, "DaydreamCompatibility"

    const/16 v2, 0x2f

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3, v2}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v2, "Invalid deprecated daydream compat: "

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v1, v2}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 23
    :goto_0
    :pswitch_0
    new-instance v1, Lcom/google/vr/ndk/base/DaydreamCompatibility;

    invoke-direct {v1, v0}, Lcom/google/vr/ndk/base/DaydreamCompatibility;-><init>(I)V

    return-object v1

    .line 17
    :pswitch_1
    const/4 v0, 0x1

    .line 18
    goto :goto_0

    .line 19
    :pswitch_2
    const/4 v0, 0x3

    .line 20
    goto :goto_0

    .line 16
    :pswitch_data_0
    .packed-switch 0x1
        :pswitch_0
        :pswitch_2
        :pswitch_1
    .end packed-switch
.end method

.method private supportsCardboard()Z
    .locals 1

    .prologue
    .line 24
    iget v0, p0, Lcom/google/vr/ndk/base/DaydreamCompatibility;->supportedHeadsets:I

    and-int/lit8 v0, v0, 0x2

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method


# virtual methods
.method public getSupportedHeadsets()I
    .locals 1

    .prologue
    .line 6
    iget v0, p0, Lcom/google/vr/ndk/base/DaydreamCompatibility;->supportedHeadsets:I

    return v0
.end method

.method public requiresDaydream()Z
    .locals 1

    .prologue
    .line 9
    invoke-virtual {p0}, Lcom/google/vr/ndk/base/DaydreamCompatibility;->supportsDaydream()Z

    move-result v0

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lcom/google/vr/ndk/base/DaydreamCompatibility;->supportsCardboard()Z

    move-result v0

    if-nez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public supportsControllerlessDaydream()Z
    .locals 1

    .prologue
    .line 8
    iget v0, p0, Lcom/google/vr/ndk/base/DaydreamCompatibility;->supportedHeadsets:I

    and-int/lit8 v0, v0, 0x4

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public supportsDaydream()Z
    .locals 1

    .prologue
    .line 7
    iget v0, p0, Lcom/google/vr/ndk/base/DaydreamCompatibility;->supportedHeadsets:I

    and-int/lit8 v0, v0, 0x5

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public toDeprecated()I
    .locals 1

    .prologue
    .line 10
    invoke-virtual {p0}, Lcom/google/vr/ndk/base/DaydreamCompatibility;->requiresDaydream()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 11
    const/4 v0, 0x3

    .line 14
    :goto_0
    return v0

    .line 12
    :cond_0
    invoke-virtual {p0}, Lcom/google/vr/ndk/base/DaydreamCompatibility;->supportsDaydream()Z

    move-result v0

    if-eqz v0, :cond_1

    .line 13
    const/4 v0, 0x2

    goto :goto_0

    .line 14
    :cond_1
    const/4 v0, 0x1

    goto :goto_0
.end method
