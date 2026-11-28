.class public Lcom/google/vr/cardboard/PpiOverrides;
.super Ljava/lang/Object;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;
    }
.end annotation


# static fields
.field private static final DEBUG:Z

.field private static final PPI_OVERRIDES:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List",
            "<",
            "Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;",
            ">;"
        }
    .end annotation
.end field

.field private static final TAG:Ljava/lang/String;

.field private static supportedDisplaySizes:Ljava/util/ArrayList;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/ArrayList",
            "<",
            "Landroid/util/Size;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method static constructor <clinit>()V
    .locals 15

    .prologue
    const v14, 0x43dcdeb8    # 441.74f

    const v13, 0x44114000    # 581.0f

    const/high16 v12, 0x44110000    # 580.0f

    const v11, 0x44074000    # 541.0f

    const/4 v2, 0x0

    .line 55
    const-class v0, Lcom/google/vr/cardboard/PpiOverrides;

    invoke-virtual {v0}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/google/vr/cardboard/PpiOverrides;->TAG:Ljava/lang/String;

    .line 56
    sput-object v2, Lcom/google/vr/cardboard/PpiOverrides;->supportedDisplaySizes:Ljava/util/ArrayList;

    .line 57
    const/16 v0, 0x19

    new-array v10, v0, [Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const/4 v7, 0x0

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "Micromax"

    const-string v3, "4560MMX"

    const/high16 v5, 0x43590000    # 217.0f

    const/high16 v6, 0x43590000    # 217.0f

    move-object v4, v2

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/4 v0, 0x1

    new-instance v3, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v4, "HTC"

    const-string v5, "endeavoru"

    const-string v6, "HTC One X"

    const/high16 v8, 0x439c0000    # 312.0f

    const/high16 v9, 0x439c0000    # 312.0f

    move-object v7, v2

    invoke-direct/range {v3 .. v9}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v3, v10, v0

    const/4 v7, 0x2

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-G920P"

    const v5, 0x440fc000    # 575.0f

    const v6, 0x440fc000    # 575.0f

    move-object v4, v2

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/4 v7, 0x3

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-G930"

    move-object v4, v2

    move v5, v13

    move v6, v12

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/4 v7, 0x4

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-G9300"

    move-object v4, v2

    move v5, v13

    move v6, v12

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/4 v7, 0x5

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-G930A"

    move-object v4, v2

    move v5, v13

    move v6, v12

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/4 v7, 0x6

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-G930F"

    move-object v4, v2

    move v5, v13

    move v6, v12

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/4 v7, 0x7

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-G930P"

    move-object v4, v2

    move v5, v13

    move v6, v12

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0x8

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-G930R4"

    move-object v4, v2

    move v5, v13

    move v6, v12

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0x9

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-G930T"

    move-object v4, v2

    move v5, v13

    move v6, v12

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0xa

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-G930V"

    move-object v4, v2

    move v5, v13

    move v6, v12

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0xb

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-G930W8"

    move-object v4, v2

    move v5, v13

    move v6, v12

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0xc

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-N915FY"

    move-object v4, v2

    move v5, v11

    move v6, v11

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0xd

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-N915A"

    move-object v4, v2

    move v5, v11

    move v6, v11

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0xe

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-N915T"

    move-object v4, v2

    move v5, v11

    move v6, v11

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0xf

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-N915K"

    move-object v4, v2

    move v5, v11

    move v6, v11

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0x10

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-N915T"

    move-object v4, v2

    move v5, v11

    move v6, v11

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0x11

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-N915G"

    move-object v4, v2

    move v5, v11

    move v6, v11

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v7, 0x12

    new-instance v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v1, "samsung"

    const-string v3, "SM-N915D"

    move-object v4, v2

    move v5, v11

    move v6, v11

    invoke-direct/range {v0 .. v6}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v0, v10, v7

    const/16 v0, 0x13

    new-instance v3, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v4, "BLU"

    const-string v5, "BLU"

    const-string v6, "Studio 5.0 HD LTE"

    const-string v7, "qcom"

    const/high16 v8, 0x43930000    # 294.0f

    const/high16 v9, 0x43930000    # 294.0f

    invoke-direct/range {v3 .. v9}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v3, v10, v0

    const/16 v0, 0x14

    new-instance v3, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v4, "OnePlus"

    const-string v5, "A0001"

    const-string v6, "A0001"

    const-string v7, "bacon"

    const v8, 0x43c88000    # 401.0f

    const v9, 0x43c88000    # 401.0f

    invoke-direct/range {v3 .. v9}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v3, v10, v0

    const/16 v0, 0x15

    new-instance v3, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v4, "THL"

    const-string v5, "THL"

    const-string v6, "thl 5000"

    const-string v7, "mt6592"

    const v8, 0x43dc8000    # 441.0f

    const v9, 0x43dc8000    # 441.0f

    invoke-direct/range {v3 .. v9}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v3, v10, v0

    const/16 v0, 0x16

    new-instance v3, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v4, "Google"

    const-string v5, "sailfish"

    const-string v6, "Pixel"

    const-string v7, "sailfish"

    move v8, v14

    move v9, v14

    invoke-direct/range {v3 .. v9}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v3, v10, v0

    const/16 v0, 0x17

    new-instance v3, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v4, "Google"

    const-string v5, "marlin"

    const-string v6, "Pixel XL"

    const-string v7, "marlin"

    const v8, 0x4406647b    # 537.57f

    const v9, 0x4406647b    # 537.57f

    invoke-direct/range {v3 .. v9}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v3, v10, v0

    const/16 v0, 0x18

    new-instance v3, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    const-string v4, "Google"

    const-string v5, "walleye"

    const-string v7, "walleye"

    move-object v6, v2

    move v8, v14

    move v9, v14

    invoke-direct/range {v3 .. v9}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;FF)V

    aput-object v3, v10, v0

    invoke-static {v10}, Ljava/util/Arrays;->asList([Ljava/lang/Object;)Ljava/util/List;

    move-result-object v0

    sput-object v0, Lcom/google/vr/cardboard/PpiOverrides;->PPI_OVERRIDES:Ljava/util/List;

    return-void
.end method

.method private constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static getPpiOverride(Landroid/content/Context;)Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;
    .locals 8

    .prologue
    .line 12
    new-instance v5, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;

    invoke-direct {v5}, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;-><init>()V

    .line 13
    sget-object v0, Lcom/google/vr/cardboard/PpiOverrides;->PPI_OVERRIDES:Ljava/util/List;

    sget-object v1, Landroid/os/Build;->MANUFACTURER:Ljava/lang/String;

    sget-object v2, Landroid/os/Build;->DEVICE:Ljava/lang/String;

    sget-object v3, Landroid/os/Build;->MODEL:Ljava/lang/String;

    sget-object v4, Landroid/os/Build;->HARDWARE:Ljava/lang/String;

    invoke-static/range {v0 .. v5}, Lcom/google/vr/cardboard/PpiOverrides;->getPpiOverride(Ljava/util/List;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;)Z

    move-result v0

    if-eqz v0, :cond_2

    .line 14
    const-string v0, "samsung"

    sget-object v1, Landroid/os/Build;->MANUFACTURER:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_1

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x17

    if-lt v0, v1, :cond_1

    .line 15
    const-string v0, "window"

    .line 16
    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/view/WindowManager;

    .line 17
    invoke-interface {v0}, Landroid/view/WindowManager;->getDefaultDisplay()Landroid/view/Display;

    move-result-object v0

    .line 18
    invoke-static {v0}, Lcom/google/vr/cardboard/DisplayUtils;->getDisplayMetricsLandscape(Landroid/view/Display;)Landroid/util/DisplayMetrics;

    move-result-object v4

    .line 19
    iget v2, v4, Landroid/util/DisplayMetrics;->widthPixels:I

    .line 20
    invoke-static {v0}, Lcom/google/vr/cardboard/PpiOverrides;->getSupportedDisplaySizes(Landroid/view/Display;)Ljava/util/ArrayList;

    move-result-object v0

    .line 21
    if-eqz v0, :cond_1

    .line 22
    check-cast v0, Ljava/util/ArrayList;

    invoke-virtual {v0}, Ljava/util/ArrayList;->size()I

    move-result v6

    const/4 v1, 0x0

    move v3, v2

    move v2, v1

    :goto_0
    if-ge v2, v6, :cond_0

    invoke-virtual {v0, v2}, Ljava/util/ArrayList;->get(I)Ljava/lang/Object;

    move-result-object v1

    add-int/lit8 v2, v2, 0x1

    check-cast v1, Landroid/util/Size;

    .line 24
    invoke-virtual {v1}, Landroid/util/Size;->getWidth()I

    move-result v7

    invoke-virtual {v1}, Landroid/util/Size;->getHeight()I

    move-result v1

    invoke-static {v7, v1}, Ljava/lang/Math;->max(II)I

    move-result v1

    invoke-static {v3, v1}, Ljava/lang/Math;->max(II)I

    move-result v1

    move v3, v1

    .line 25
    goto :goto_0

    .line 26
    :cond_0
    iget v0, v4, Landroid/util/DisplayMetrics;->widthPixels:I

    if-eq v0, v3, :cond_1

    .line 27
    iget v0, v4, Landroid/util/DisplayMetrics;->widthPixels:I

    int-to-float v0, v0

    int-to-float v1, v3

    div-float/2addr v0, v1

    .line 28
    sget-object v1, Lcom/google/vr/cardboard/PpiOverrides;->TAG:Ljava/lang/String;

    const/16 v2, 0x3d

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3, v2}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v2, "Non-native screen resolution; scaling DPI by: "

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v1, v2}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 29
    invoke-virtual {v5}, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;->getXPpi()F

    move-result v1

    mul-float/2addr v1, v0

    invoke-virtual {v5, v1}, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;->setXPpi(F)Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;

    .line 30
    invoke-virtual {v5}, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;->getYPpi()F

    move-result v1

    mul-float/2addr v0, v1

    invoke-virtual {v5, v0}, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;->setYPpi(F)Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;

    .line 32
    :cond_1
    :goto_1
    return-object v5

    :cond_2
    const/4 v5, 0x0

    goto :goto_1
.end method

.method static getPpiOverride(Ljava/util/List;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;)Z
    .locals 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List",
            "<",
            "Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;",
            ">;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;",
            ")Z"
        }
    .end annotation

    .prologue
    const/4 v1, 0x1

    const/4 v2, 0x0

    .line 2
    invoke-interface {p0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v3

    :cond_0
    invoke-interface {v3}, Ljava/util/Iterator;->hasNext()Z

    move-result v0

    if-eqz v0, :cond_1

    invoke-interface {v3}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;

    .line 3
    invoke-virtual {v0, p1, p2, p3, p4}, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->isMatching(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Z

    move-result v4

    if-eqz v4, :cond_0

    .line 4
    sget-object v3, Lcom/google/vr/cardboard/PpiOverrides;->TAG:Ljava/lang/String;

    const-string v4, "Found override: {MANUFACTURER=%s, DEVICE=%s, MODEL=%s, HARDWARE=%s} : x_ppi=%f, y_ppi=%f"

    const/4 v5, 0x6

    new-array v5, v5, [Ljava/lang/Object;

    iget-object v6, v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->manufacturer:Ljava/lang/String;

    aput-object v6, v5, v2

    iget-object v2, v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->device:Ljava/lang/String;

    aput-object v2, v5, v1

    const/4 v2, 0x2

    iget-object v6, v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->model:Ljava/lang/String;

    aput-object v6, v5, v2

    const/4 v2, 0x3

    iget-object v6, v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->hardware:Ljava/lang/String;

    aput-object v6, v5, v2

    const/4 v2, 0x4

    iget v6, v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->xPpi:F

    .line 5
    invoke-static {v6}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v6

    aput-object v6, v5, v2

    const/4 v2, 0x5

    iget v6, v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->yPpi:F

    invoke-static {v6}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v6

    aput-object v6, v5, v2

    .line 6
    invoke-static {v4, v5}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    invoke-static {v3, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 7
    iget v2, v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->xPpi:F

    invoke-virtual {p5, v2}, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;->setXPpi(F)Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;

    .line 8
    iget v0, v0, Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;->yPpi:F

    invoke-virtual {p5, v0}, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;->setYPpi(F)Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;

    move v0, v1

    .line 11
    :goto_0
    return v0

    :cond_1
    move v0, v2

    goto :goto_0
.end method

.method private static getSupportedDisplaySizes(Landroid/view/Display;)Ljava/util/ArrayList;
    .locals 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/view/Display;",
            ")",
            "Ljava/util/ArrayList",
            "<",
            "Landroid/util/Size;",
            ">;"
        }
    .end annotation

    .prologue
    .line 44
    if-nez p0, :cond_0

    .line 45
    const/4 v0, 0x0

    .line 54
    :goto_0
    return-object v0

    .line 46
    :cond_0
    sget-object v0, Lcom/google/vr/cardboard/PpiOverrides;->supportedDisplaySizes:Ljava/util/ArrayList;

    if-eqz v0, :cond_1

    .line 47
    sget-object v0, Lcom/google/vr/cardboard/PpiOverrides;->supportedDisplaySizes:Ljava/util/ArrayList;

    goto :goto_0

    .line 48
    :cond_1
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    sput-object v0, Lcom/google/vr/cardboard/PpiOverrides;->supportedDisplaySizes:Ljava/util/ArrayList;

    .line 49
    invoke-virtual {p0}, Landroid/view/Display;->getSupportedModes()[Landroid/view/Display$Mode;

    move-result-object v1

    .line 50
    if-eqz v1, :cond_2

    .line 51
    array-length v2, v1

    const/4 v0, 0x0

    :goto_1
    if-ge v0, v2, :cond_2

    aget-object v3, v1, v0

    .line 52
    sget-object v4, Lcom/google/vr/cardboard/PpiOverrides;->supportedDisplaySizes:Ljava/util/ArrayList;

    new-instance v5, Landroid/util/Size;

    invoke-virtual {v3}, Landroid/view/Display$Mode;->getPhysicalWidth()I

    move-result v6

    invoke-virtual {v3}, Landroid/view/Display$Mode;->getPhysicalHeight()I

    move-result v3

    invoke-direct {v5, v6, v3}, Landroid/util/Size;-><init>(II)V

    invoke-virtual {v4, v5}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 53
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    .line 54
    :cond_2
    sget-object v0, Lcom/google/vr/cardboard/PpiOverrides;->supportedDisplaySizes:Ljava/util/ArrayList;

    goto :goto_0
.end method

.method public static registerOverrides()V
    .locals 5

    .prologue
    .line 40
    sget-object v0, Lcom/google/vr/cardboard/PpiOverrides;->PPI_OVERRIDES:Ljava/util/List;

    sget-object v1, Landroid/os/Build;->MANUFACTURER:Ljava/lang/String;

    sget-object v2, Landroid/os/Build;->DEVICE:Ljava/lang/String;

    sget-object v3, Landroid/os/Build;->MODEL:Ljava/lang/String;

    sget-object v4, Landroid/os/Build;->HARDWARE:Ljava/lang/String;

    invoke-static {v0, v1, v2, v3, v4}, Lcom/google/vr/cardboard/PpiOverrides;->registerOverridesInternal(Ljava/util/List;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    .line 41
    return-void
.end method

.method static registerOverridesInternal(Ljava/util/List;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .locals 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List",
            "<",
            "Lcom/google/vr/cardboard/PpiOverrides$PpiOverride;",
            ">;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .prologue
    .line 33
    invoke-static {}, Lcom/google/vr/cardboard/ConfigUtils;->readDisplayParamsFromExternalStorage()Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;

    move-result-object v6

    .line 34
    if-nez v6, :cond_1

    new-instance v5, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;

    invoke-direct {v5}, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;-><init>()V

    :goto_0
    move-object v0, p0

    move-object v1, p1

    move-object v2, p2

    move-object v3, p3

    move-object v4, p4

    .line 35
    invoke-static/range {v0 .. v5}, Lcom/google/vr/cardboard/PpiOverrides;->getPpiOverride(Ljava/util/List;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 36
    invoke-static {v6, v5}, Lcom/google/protobuf/nano/MessageNano;->messageNanoEquals(Lcom/google/protobuf/nano/MessageNano;Lcom/google/protobuf/nano/MessageNano;)Z

    move-result v0

    if-nez v0, :cond_0

    .line 37
    sget-object v0, Lcom/google/vr/cardboard/PpiOverrides;->TAG:Ljava/lang/String;

    const-string v1, "Applying display param override."

    invoke-static {v0, v1}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 38
    invoke-static {v5}, Lcom/google/vr/cardboard/ConfigUtils;->writeDisplayParamsToExternalStorage(Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;)Z

    .line 39
    :cond_0
    return-void

    .line 34
    :cond_1
    invoke-virtual {v6}, Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;->clone()Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;

    move-result-object v5

    goto :goto_0
.end method

.method public static setSupportedDisplaySizesForTesting(Ljava/util/ArrayList;)V
    .locals 0
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/ArrayList",
            "<",
            "Landroid/util/Size;",
            ">;)V"
        }
    .end annotation

    .prologue
    .line 42
    sput-object p0, Lcom/google/vr/cardboard/PpiOverrides;->supportedDisplaySizes:Ljava/util/ArrayList;

    .line 43
    return-void
.end method
