.class public Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;
.super Ljava/lang/Object;
.source "MediaPlayerBase.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "PlayerState"
.end annotation


# instance fields
.field private mState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

.field private mValueFloat:F

.field private mValueLong:J

.field private mValueString:Ljava/lang/String;


# direct methods
.method public constructor <init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;)V
    .locals 2
    .param p1, "state"    # Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .prologue
    .line 33
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 34
    iput-object p1, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 35
    const/high16 v0, -0x40800000    # -1.0f

    iput v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueFloat:F

    .line 36
    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueLong:J

    .line 37
    const-string v0, ""

    iput-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueString:Ljava/lang/String;

    .line 38
    return-void
.end method

.method public constructor <init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;F)V
    .locals 2
    .param p1, "state"    # Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;
    .param p2, "floatValue"    # F

    .prologue
    .line 40
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 41
    iput-object p1, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 42
    iput p2, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueFloat:F

    .line 43
    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueLong:J

    .line 44
    const-string v0, ""

    iput-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueString:Ljava/lang/String;

    .line 45
    return-void
.end method

.method public constructor <init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;J)V
    .locals 2
    .param p1, "state"    # Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;
    .param p2, "longValue"    # J

    .prologue
    .line 47
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 48
    iput-object p1, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 49
    const/high16 v0, -0x40800000    # -1.0f

    iput v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueFloat:F

    .line 50
    iput-wide p2, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueLong:J

    .line 51
    const-string v0, ""

    iput-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueString:Ljava/lang/String;

    .line 52
    return-void
.end method

.method public constructor <init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;Ljava/lang/String;)V
    .locals 2
    .param p1, "state"    # Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;
    .param p2, "stringValue"    # Ljava/lang/String;

    .prologue
    .line 54
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 55
    iput-object p1, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    .line 56
    const/high16 v0, -0x40800000    # -1.0f

    iput v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueFloat:F

    .line 57
    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueLong:J

    .line 58
    iput-object p2, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueString:Ljava/lang/String;

    .line 59
    return-void
.end method


# virtual methods
.method public GetFloatValue()F
    .locals 1

    .prologue
    .line 66
    iget v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueFloat:F

    return v0
.end method

.method public GetLongValue()J
    .locals 2

    .prologue
    .line 70
    iget-wide v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueLong:J

    return-wide v0
.end method

.method public GetState()Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;
    .locals 1

    .prologue
    .line 62
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    return-object v0
.end method

.method public GetStringValue()Ljava/lang/String;
    .locals 1

    .prologue
    .line 74
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->mValueString:Ljava/lang/String;

    return-object v0
.end method
