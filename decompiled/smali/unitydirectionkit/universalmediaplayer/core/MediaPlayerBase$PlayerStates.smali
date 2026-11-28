.class public final enum Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;
.super Ljava/lang/Enum;
.source "MediaPlayerBase.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "PlayerStates"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum",
        "<",
        "Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum Buffering:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum Empty:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum EncounteredError:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum EndReached:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum ImageReady:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum Opening:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum Paused:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum Playing:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum PositionChanged:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum Prepared:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum SnapshotTaken:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum Stopped:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field public static final enum TimeChanged:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;


# direct methods
.method static constructor <clinit>()V
    .locals 8

    .prologue
    const/4 v7, 0x4

    const/4 v6, 0x3

    const/4 v5, 0x2

    const/4 v4, 0x1

    const/4 v3, 0x0

    .line 12
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "Empty"

    invoke-direct {v0, v1, v3}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Empty:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 13
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "Opening"

    invoke-direct {v0, v1, v4}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Opening:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 14
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "Buffering"

    invoke-direct {v0, v1, v5}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Buffering:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 15
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "ImageReady"

    invoke-direct {v0, v1, v6}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->ImageReady:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 16
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "Prepared"

    invoke-direct {v0, v1, v7}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Prepared:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 17
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "Playing"

    const/4 v2, 0x5

    invoke-direct {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Playing:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 18
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "Paused"

    const/4 v2, 0x6

    invoke-direct {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Paused:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 19
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "Stopped"

    const/4 v2, 0x7

    invoke-direct {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Stopped:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 20
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "EndReached"

    const/16 v2, 0x8

    invoke-direct {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->EndReached:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 21
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "EncounteredError"

    const/16 v2, 0x9

    invoke-direct {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->EncounteredError:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 22
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "TimeChanged"

    const/16 v2, 0xa

    invoke-direct {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->TimeChanged:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 23
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "PositionChanged"

    const/16 v2, 0xb

    invoke-direct {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->PositionChanged:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 24
    new-instance v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    const-string v1, "SnapshotTaken"

    const/16 v2, 0xc

    invoke-direct {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->SnapshotTaken:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 11
    const/16 v0, 0xd

    new-array v0, v0, [Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Empty:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v1, v0, v3

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Opening:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v1, v0, v4

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Buffering:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v1, v0, v5

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->ImageReady:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v1, v0, v6

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Prepared:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v1, v0, v7

    const/4 v1, 0x5

    sget-object v2, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Playing:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v2, v0, v1

    const/4 v1, 0x6

    sget-object v2, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Paused:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v2, v0, v1

    const/4 v1, 0x7

    sget-object v2, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Stopped:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v2, v0, v1

    const/16 v1, 0x8

    sget-object v2, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->EndReached:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v2, v0, v1

    const/16 v1, 0x9

    sget-object v2, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->EncounteredError:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v2, v0, v1

    const/16 v1, 0xa

    sget-object v2, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->TimeChanged:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v2, v0, v1

    const/16 v1, 0xb

    sget-object v2, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->PositionChanged:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v2, v0, v1

    const/16 v1, 0xc

    sget-object v2, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->SnapshotTaken:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    aput-object v2, v0, v1

    sput-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->$VALUES:[Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .locals 0
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()V"
        }
    .end annotation

    .prologue
    .line 11
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;
    .locals 1
    .param p0, "name"    # Ljava/lang/String;

    .prologue
    .line 11
    const-class v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object v0

    check-cast v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    return-object v0
.end method

.method public static values()[Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;
    .locals 1

    .prologue
    .line 11
    sget-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->$VALUES:[Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-virtual {v0}, [Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    return-object v0
.end method
