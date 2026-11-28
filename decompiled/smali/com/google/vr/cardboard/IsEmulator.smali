.class public Lcom/google/vr/cardboard/IsEmulator;
.super Ljava/lang/Object;
.source "SourceFile"


# static fields
.field private static final EMULATOR_HARDWARE_GOLDFISH:Ljava/lang/String; = "goldfish"

.field private static final EMULATOR_HARDWARE_RANCHU:Ljava/lang/String; = "ranchu"


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static isEmulator()Z
    .locals 2

    .prologue
    .line 2
    const-string v0, "goldfish"

    sget-object v1, Landroid/os/Build;->HARDWARE:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_0

    const-string v0, "ranchu"

    sget-object v1, Landroid/os/Build;->HARDWARE:Ljava/lang/String;

    .line 3
    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_1

    :cond_0
    const/4 v0, 0x1

    .line 4
    :goto_0
    return v0

    .line 3
    :cond_1
    const/4 v0, 0x0

    .line 4
    goto :goto_0
.end method
