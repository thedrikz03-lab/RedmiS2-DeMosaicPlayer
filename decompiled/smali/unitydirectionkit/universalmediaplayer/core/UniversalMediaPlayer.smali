.class public Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;
.super Ljava/lang/Object;
.source "UniversalMediaPlayer.java"

# interfaces
.implements Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
.implements Landroid/graphics/SurfaceTexture$OnFrameAvailableListener;
.implements Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer$NativeCallEvents;
    }
.end annotation


# instance fields
.field private final PLAY_IN_BACKGROUND_KEY:Ljava/lang/String;

.field private mActivity:Landroid/app/Activity;

.field private mFramesCounter:I

.field private mIsStopped:Z

.field private mLifecycleFragment:Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;

.field private mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

.field private mNativeIndex:I

.field private mPlayInBackground:Z

.field private mPlayerState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

.field private mPlayerStates:Ljava/util/Queue;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Queue",
            "<",
            "Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;",
            ">;"
        }
    .end annotation
.end field

.field private mPlayingStateCache:Z

.field private mSurface:Landroid/view/Surface;

.field private mSurfaceTexture:Landroid/graphics/SurfaceTexture;

.field private mSurfaceTexturePointer:I

.field private mSurfaceTransformMatrix:[F

.field private mVideoPath:Landroid/net/Uri;


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 49
    const-string v0, "UniversalMediaPlayer"

    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V

    .line 50
    return-void
.end method

.method public constructor <init>(ILunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;Ljava/lang/String;)V
    .locals 6
    .param p1, "index"    # I
    .param p2, "player"    # Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;
    .param p3, "options"    # Ljava/lang/String;

    .prologue
    const/4 v5, 0x1

    const/4 v2, 0x0

    .line 91
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 23
    const-string v3, ":play-in-background"

    iput-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->PLAY_IN_BACKGROUND_KEY:Ljava/lang/String;

    .line 44
    iput-boolean v5, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mIsStopped:Z

    .line 92
    invoke-direct {p0}, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->nativeInit()V

    .line 94
    iput p1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mNativeIndex:I

    .line 95
    sget-object v3, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;

    iput-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mActivity:Landroid/app/Activity;

    .line 96
    const/16 v3, 0x10

    new-array v3, v3, [F

    iput-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTransformMatrix:[F

    .line 97
    new-instance v3, Ljava/util/LinkedList;

    invoke-direct {v3}, Ljava/util/LinkedList;-><init>()V

    iput-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    .line 98
    iput-object p2, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    .line 100
    if-eqz p3, :cond_1

    invoke-virtual {p3}, Ljava/lang/String;->isEmpty()Z

    move-result v3

    if-nez v3, :cond_1

    const-string v3, "\n"

    invoke-virtual {p3, v3}, Ljava/lang/String;->split(Ljava/lang/String;)[Ljava/lang/String;

    move-result-object v0

    .line 102
    .local v0, "mediaOptions":[Ljava/lang/String;
    :goto_0
    array-length v3, v0

    :goto_1
    if-ge v2, v3, :cond_0

    aget-object v1, v0, v2

    .line 103
    .local v1, "option":Ljava/lang/String;
    const-string v4, ":play-in-background"

    invoke-virtual {v1, v4}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v4

    if-eqz v4, :cond_2

    .line 104
    iput-boolean v5, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayInBackground:Z

    .line 109
    .end local v1    # "option":Ljava/lang/String;
    :cond_0
    iget-object v2, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v2, v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setOptions([Ljava/lang/String;)V

    .line 110
    iget-object v2, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v2, p0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setOnEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;)V

    .line 111
    return-void

    .line 100
    .end local v0    # "mediaOptions":[Ljava/lang/String;
    :cond_1
    new-array v0, v2, [Ljava/lang/String;

    goto :goto_0

    .line 102
    .restart local v0    # "mediaOptions":[Ljava/lang/String;
    .restart local v1    # "option":Ljava/lang/String;
    :cond_2
    add-int/lit8 v2, v2, 0x1

    goto :goto_1
.end method

.method private native clearMediaPlayerTexture(I)V
.end method

.method private native genSurfaceTexturePointer(I)I
.end method

.method private getSurfaceTexture(I)Landroid/graphics/SurfaceTexture;
    .locals 1
    .param p1, "surfacePointer"    # I

    .prologue
    .line 114
    new-instance v0, Landroid/graphics/SurfaceTexture;

    invoke-direct {v0, p1}, Landroid/graphics/SurfaceTexture;-><init>(I)V

    .line 115
    .local v0, "sTexture":Landroid/graphics/SurfaceTexture;
    invoke-virtual {v0, p0}, Landroid/graphics/SurfaceTexture;->setOnFrameAvailableListener(Landroid/graphics/SurfaceTexture$OnFrameAvailableListener;)V

    .line 116
    return-object v0
.end method

.method private native nativeInit()V
.end method

.method private native setSurfaceTextureMatrix(I[F)V
.end method


# virtual methods
.method public exportDuration()J
    .locals 2

    .prologue
    .line 237
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 238
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->duration()J

    move-result-wide v0

    .line 239
    :goto_0
    return-wide v0

    :cond_0
    const-wide/16 v0, 0x0

    goto :goto_0
.end method

.method public exportGetAudioTrack()I
    .locals 1

    .prologue
    .line 362
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 363
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getAudioTrack()I

    move-result v0

    .line 364
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportGetAudioTrackId(I)I
    .locals 1
    .param p1, "index"    # I

    .prologue
    .line 350
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 351
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getAudioTrackId(I)I

    move-result v0

    .line 352
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportGetAudioTrackName(I)Ljava/lang/String;
    .locals 1
    .param p1, "index"    # I

    .prologue
    .line 356
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 357
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getAudioTrackName(I)Ljava/lang/String;

    move-result-object v0

    .line 358
    :goto_0
    return-object v0

    :cond_0
    const-string v0, ""

    goto :goto_0
.end method

.method public exportGetAudioTracksLength()I
    .locals 1

    .prologue
    .line 344
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 345
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getAudioTracksLength()I

    move-result v0

    .line 346
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportGetPlaybackRate()F
    .locals 1

    .prologue
    .line 265
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 266
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getPlaybackRate()F

    move-result v0

    .line 267
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportGetPosition()F
    .locals 1

    .prologue
    .line 254
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 255
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getPosition()F

    move-result v0

    .line 256
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportGetSpuTrack()I
    .locals 1

    .prologue
    .line 393
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 394
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getSpuTrack()I

    move-result v0

    .line 395
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportGetSpuTrackId(I)I
    .locals 1
    .param p1, "index"    # I

    .prologue
    .line 381
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 382
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getSpuTrackId(I)I

    move-result v0

    .line 383
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportGetSpuTrackName(I)Ljava/lang/String;
    .locals 1
    .param p1, "index"    # I

    .prologue
    .line 387
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 388
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getSpuTrackName(I)Ljava/lang/String;

    move-result-object v0

    .line 389
    :goto_0
    return-object v0

    :cond_0
    const-string v0, ""

    goto :goto_0
.end method

.method public exportGetSpuTracksLength()I
    .locals 1

    .prologue
    .line 375
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 376
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getSpuTracksLength()I

    .line 377
    :cond_0
    const/4 v0, 0x0

    return v0
.end method

.method public exportGetState()I
    .locals 2

    .prologue
    .line 306
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    monitor-enter v1

    .line 307
    :try_start_0
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    invoke-interface {v0}, Ljava/util/Queue;->size()I

    move-result v0

    if-lez v0, :cond_0

    .line 308
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    invoke-interface {v0}, Ljava/util/Queue;->poll()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    iput-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    .line 309
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    invoke-virtual {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->GetState()Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    move-result-object v0

    invoke-virtual {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->ordinal()I

    move-result v0

    monitor-exit v1

    .line 311
    :goto_0
    return v0

    :cond_0
    sget-object v0, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Empty:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-virtual {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->ordinal()I

    move-result v0

    monitor-exit v1

    goto :goto_0

    .line 312
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public exportGetStateFloatValue()F
    .locals 2

    .prologue
    .line 316
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    monitor-enter v1

    .line 317
    :try_start_0
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    if-eqz v0, :cond_0

    .line 318
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    invoke-virtual {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->GetFloatValue()F

    move-result v0

    monitor-exit v1

    .line 320
    :goto_0
    return v0

    :cond_0
    const/high16 v0, -0x40800000    # -1.0f

    monitor-exit v1

    goto :goto_0

    .line 321
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public exportGetStateLongValue()J
    .locals 3

    .prologue
    .line 325
    iget-object v2, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    monitor-enter v2

    .line 326
    :try_start_0
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    if-eqz v0, :cond_0

    .line 327
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    invoke-virtual {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->GetLongValue()J

    move-result-wide v0

    monitor-exit v2

    .line 329
    :goto_0
    return-wide v0

    :cond_0
    const-wide/16 v0, -0x1

    monitor-exit v2

    goto :goto_0

    .line 330
    :catchall_0
    move-exception v0

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public exportGetStateStringValue()Ljava/lang/String;
    .locals 2

    .prologue
    .line 334
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    monitor-enter v1

    .line 335
    :try_start_0
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    if-eqz v0, :cond_0

    .line 336
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerState:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    invoke-virtual {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;->GetStringValue()Ljava/lang/String;

    move-result-object v0

    monitor-exit v1

    .line 338
    :goto_0
    return-object v0

    :cond_0
    const-string v0, ""

    monitor-exit v1

    goto :goto_0

    .line 339
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public exportGetTime()J
    .locals 2

    .prologue
    .line 243
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 244
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getTime()J

    move-result-wide v0

    .line 245
    :goto_0
    return-wide v0

    :cond_0
    const-wide/16 v0, 0x0

    goto :goto_0
.end method

.method public exportGetVolume()I
    .locals 1

    .prologue
    .line 276
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 277
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getVolume()I

    move-result v0

    .line 278
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportIsPlaying()Z
    .locals 1

    .prologue
    .line 213
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 214
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->isPlaying()Z

    move-result v0

    .line 215
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportIsReady()Z
    .locals 1

    .prologue
    .line 219
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 220
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->isReady()Z

    move-result v0

    .line 221
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportIsReleased()Z
    .locals 1

    .prologue
    .line 231
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 232
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->isReleased()Z

    move-result v0

    .line 233
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x1

    goto :goto_0
.end method

.method public exportIsSeekable()Z
    .locals 1

    .prologue
    .line 225
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 226
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->isSeekable()Z

    move-result v0

    .line 227
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportPause()V
    .locals 1

    .prologue
    .line 178
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->pause()V

    .line 179
    return-void
.end method

.method public exportPlay()Z
    .locals 5

    .prologue
    const/4 v2, 0x0

    .line 151
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mLifecycleFragment:Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;

    if-nez v3, :cond_0

    .line 152
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mActivity:Landroid/app/Activity;

    const v4, 0x1020002

    invoke-virtual {v3, v4}, Landroid/app/Activity;->findViewById(I)Landroid/view/View;

    move-result-object v1

    check-cast v1, Landroid/view/ViewGroup;

    .line 153
    .local v1, "rootView":Landroid/view/ViewGroup;
    new-instance v3, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;

    invoke-direct {v3}, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;-><init>()V

    iput-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mLifecycleFragment:Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;

    .line 154
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {v3}, Landroid/app/Activity;->getFragmentManager()Landroid/app/FragmentManager;

    move-result-object v3

    invoke-virtual {v3}, Landroid/app/FragmentManager;->beginTransaction()Landroid/app/FragmentTransaction;

    move-result-object v0

    .line 155
    .local v0, "fragmentTransaction":Landroid/app/FragmentTransaction;
    invoke-virtual {v1}, Landroid/view/ViewGroup;->getId()I

    move-result v3

    iget-object v4, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mLifecycleFragment:Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;

    invoke-virtual {v0, v3, v4}, Landroid/app/FragmentTransaction;->add(ILandroid/app/Fragment;)Landroid/app/FragmentTransaction;

    .line 156
    invoke-virtual {v0}, Landroid/app/FragmentTransaction;->commit()I

    .line 157
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mLifecycleFragment:Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;

    invoke-virtual {v3, p0}, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->AddLifecycleListener(Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;)V

    .line 160
    .end local v0    # "fragmentTransaction":Landroid/app/FragmentTransaction;
    .end local v1    # "rootView":Landroid/view/ViewGroup;
    :cond_0
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mVideoPath:Landroid/net/Uri;

    if-eqz v3, :cond_2

    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mVideoPath:Landroid/net/Uri;

    sget-object v4, Landroid/net/Uri;->EMPTY:Landroid/net/Uri;

    invoke-virtual {v3, v4}, Landroid/net/Uri;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-nez v3, :cond_2

    .line 161
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    if-nez v3, :cond_1

    .line 162
    iget v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mNativeIndex:I

    invoke-direct {p0, v3}, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->genSurfaceTexturePointer(I)I

    move-result v3

    iput v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexturePointer:I

    .line 163
    iget v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexturePointer:I

    invoke-direct {p0, v3}, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->getSurfaceTexture(I)Landroid/graphics/SurfaceTexture;

    move-result-object v3

    iput-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    .line 164
    new-instance v3, Landroid/view/Surface;

    iget-object v4, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-direct {v3, v4}, Landroid/view/Surface;-><init>(Landroid/graphics/SurfaceTexture;)V

    iput-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurface:Landroid/view/Surface;

    .line 166
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    iget-object v4, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurface:Landroid/view/Surface;

    invoke-interface {v3, v4}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setVideoSurface(Landroid/view/Surface;)V

    .line 167
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    iget-object v4, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mVideoPath:Landroid/net/Uri;

    invoke-interface {v3, v4}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setDataSource(Landroid/net/Uri;)V

    .line 170
    :cond_1
    iput-boolean v2, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mIsStopped:Z

    .line 171
    iget-object v2, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->play()Z

    .line 172
    const/4 v2, 0x1

    .line 174
    :cond_2
    return v2
.end method

.method public exportRelease()V
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 198
    invoke-virtual {p0}, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->exportStop()V

    .line 199
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->release()V

    .line 201
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    if-eqz v0, :cond_0

    .line 202
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v0}, Landroid/graphics/SurfaceTexture;->release()V

    .line 203
    iput-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    .line 206
    :cond_0
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurface:Landroid/view/Surface;

    if-eqz v0, :cond_1

    .line 207
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurface:Landroid/view/Surface;

    invoke-virtual {v0}, Landroid/view/Surface;->release()V

    .line 208
    iput-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurface:Landroid/view/Surface;

    .line 210
    :cond_1
    return-void
.end method

.method public exportSetAudioTrack(I)V
    .locals 1
    .param p1, "trackId"    # I

    .prologue
    .line 368
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 369
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setAudioTrack(I)V

    .line 370
    :cond_0
    return-void
.end method

.method public exportSetDataSource(Ljava/lang/String;)V
    .locals 1
    .param p1, "path"    # Ljava/lang/String;

    .prologue
    .line 147
    invoke-static {p1}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v0

    iput-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mVideoPath:Landroid/net/Uri;

    .line 148
    return-void
.end method

.method public exportSetPlaybackRate(F)V
    .locals 1
    .param p1, "value"    # F

    .prologue
    .line 271
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 272
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setPlaybackRate(F)V

    .line 273
    :cond_0
    return-void
.end method

.method public exportSetPosition(F)V
    .locals 1
    .param p1, "value"    # F

    .prologue
    .line 260
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 261
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setPosition(F)V

    .line 262
    :cond_0
    return-void
.end method

.method public exportSetSpuTrack(I)V
    .locals 1
    .param p1, "trackId"    # I

    .prologue
    .line 399
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 400
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setSpuTrack(I)V

    .line 401
    :cond_0
    return-void
.end method

.method public exportSetSubtitleFile(Ljava/lang/String;)Z
    .locals 1
    .param p1, "path"    # Ljava/lang/String;

    .prologue
    .line 404
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 405
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setSubtitleFile(Ljava/lang/String;)Z

    move-result v0

    .line 407
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportSetTime(J)V
    .locals 1
    .param p1, "value"    # J

    .prologue
    .line 249
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 250
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1, p2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setTime(J)V

    .line 251
    :cond_0
    return-void
.end method

.method public exportSetVolume(I)V
    .locals 1
    .param p1, "value"    # I

    .prologue
    .line 282
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 283
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->setVolume(I)V

    .line 284
    :cond_0
    return-void
.end method

.method public exportStop()V
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 182
    const/4 v0, 0x1

    iput-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mIsStopped:Z

    .line 183
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->stop()V

    .line 184
    const/4 v0, 0x0

    iput v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mFramesCounter:I

    .line 186
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    if-eqz v0, :cond_0

    .line 187
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v0}, Landroid/graphics/SurfaceTexture;->release()V

    .line 188
    iput-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    .line 191
    :cond_0
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurface:Landroid/view/Surface;

    if-eqz v0, :cond_1

    .line 192
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurface:Landroid/view/Surface;

    invoke-virtual {v0}, Landroid/view/Surface;->release()V

    .line 193
    iput-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurface:Landroid/view/Surface;

    .line 195
    :cond_1
    return-void
.end method

.method public exportUpdateSurfaceTexture()V
    .locals 2

    .prologue
    .line 136
    monitor-enter p0

    .line 137
    :try_start_0
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mIsStopped:Z

    if-eqz v0, :cond_0

    .line 138
    monitor-exit p0

    .line 144
    :goto_0
    return-void

    .line 140
    :cond_0
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v0}, Landroid/graphics/SurfaceTexture;->updateTexImage()V

    .line 141
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTexture:Landroid/graphics/SurfaceTexture;

    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTransformMatrix:[F

    invoke-virtual {v0, v1}, Landroid/graphics/SurfaceTexture;->getTransformMatrix([F)V

    .line 142
    iget v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mNativeIndex:I

    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mSurfaceTransformMatrix:[F

    invoke-direct {p0, v0, v1}, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->setSurfaceTextureMatrix(I[F)V

    .line 143
    monitor-exit p0

    goto :goto_0

    :catchall_0
    move-exception v0

    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public exportVideoFramesCounter()I
    .locals 1

    .prologue
    .line 299
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 300
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->onUpdate()V

    .line 302
    :cond_0
    iget v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mFramesCounter:I

    return v0
.end method

.method public exportVideoHeight()I
    .locals 1

    .prologue
    .line 293
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 294
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getVideoHeight()I

    move-result v0

    .line 295
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public exportVideoWidth()I
    .locals 1

    .prologue
    .line 287
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    .line 288
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->getVideoWidth()I

    move-result v0

    .line 289
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public nativeCallHandler(I)V
    .locals 3
    .param p1, "eventID"    # I

    .prologue
    .line 120
    monitor-enter p0

    .line 121
    :try_start_0
    invoke-static {}, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer$NativeCallEvents;->values()[Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer$NativeCallEvents;

    move-result-object v1

    aget-object v0, v1, p1

    .line 123
    .local v0, "event":Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer$NativeCallEvents;
    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer$1;->$SwitchMap$unitydirectionkit$universalmediaplayer$core$UniversalMediaPlayer$NativeCallEvents:[I

    invoke-virtual {v0}, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer$NativeCallEvents;->ordinal()I

    move-result v2

    aget v1, v1, v2

    packed-switch v1, :pswitch_data_0

    .line 132
    :goto_0
    monitor-exit p0

    .line 133
    return-void

    .line 125
    :pswitch_0
    invoke-virtual {p0}, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->exportUpdateSurfaceTexture()V

    goto :goto_0

    .line 132
    .end local v0    # "event":Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer$NativeCallEvents;
    :catchall_0
    move-exception v1

    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    .line 129
    .restart local v0    # "event":Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer$NativeCallEvents;
    :pswitch_1
    :try_start_1
    invoke-virtual {p0}, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->exportPlay()Z
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    goto :goto_0

    .line 123
    nop

    :pswitch_data_0
    .packed-switch 0x1
        :pswitch_0
        :pswitch_1
    .end packed-switch
.end method

.method public onDestroyed()V
    .locals 1

    .prologue
    .line 86
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->isReleased()Z

    move-result v0

    if-nez v0, :cond_0

    .line 87
    invoke-virtual {p0}, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->exportRelease()V

    .line 89
    :cond_0
    return-void
.end method

.method public onEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;Ljava/lang/Object;)V
    .locals 6
    .param p1, "eventType"    # Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;
    .param p2, "value"    # Ljava/lang/Object;

    .prologue
    const/high16 v0, -0x40800000    # -1.0f

    .line 424
    iget-object v2, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    monitor-enter v2

    .line 425
    :try_start_0
    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer$1;->$SwitchMap$unitydirectionkit$universalmediaplayer$core$MediaPlayerBase$PlayerStates:[I

    invoke-virtual {p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->ordinal()I

    move-result v3

    aget v1, v1, v3

    packed-switch v1, :pswitch_data_0

    .line 463
    .end local p2    # "value":Ljava/lang/Object;
    :cond_0
    :goto_0
    monitor-exit v2

    .line 464
    return-void

    .line 427
    .restart local p2    # "value":Ljava/lang/Object;
    :pswitch_0
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    new-instance v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    sget-object v3, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Opening:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-direct {v1, v3}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;-><init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;)V

    invoke-interface {v0, v1}, Ljava/util/Queue;->add(Ljava/lang/Object;)Z

    goto :goto_0

    .line 463
    .end local p2    # "value":Ljava/lang/Object;
    :catchall_0
    move-exception v0

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0

    .line 431
    .restart local p2    # "value":Ljava/lang/Object;
    :pswitch_1
    :try_start_1
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    new-instance v3, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    sget-object v4, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Buffering:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    if-eqz p2, :cond_1

    check-cast p2, Ljava/lang/Float;

    .end local p2    # "value":Ljava/lang/Object;
    invoke-virtual {p2}, Ljava/lang/Float;->floatValue()F

    move-result v0

    :cond_1
    invoke-direct {v3, v4, v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;-><init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;F)V

    invoke-interface {v1, v3}, Ljava/util/Queue;->add(Ljava/lang/Object;)Z

    goto :goto_0

    .line 439
    .restart local p2    # "value":Ljava/lang/Object;
    :pswitch_2
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    new-instance v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    sget-object v3, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Paused:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-direct {v1, v3}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;-><init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;)V

    invoke-interface {v0, v1}, Ljava/util/Queue;->add(Ljava/lang/Object;)Z

    goto :goto_0

    .line 443
    :pswitch_3
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mIsStopped:Z

    if-eqz v0, :cond_0

    .line 444
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    new-instance v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    sget-object v3, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Stopped:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-direct {v1, v3}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;-><init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;)V

    invoke-interface {v0, v1}, Ljava/util/Queue;->add(Ljava/lang/Object;)Z

    goto :goto_0

    .line 448
    :pswitch_4
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    new-instance v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    sget-object v3, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->EndReached:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-direct {v1, v3}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;-><init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;)V

    invoke-interface {v0, v1}, Ljava/util/Queue;->add(Ljava/lang/Object;)Z

    goto :goto_0

    .line 452
    :pswitch_5
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    new-instance v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    sget-object v3, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->EncounteredError:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-direct {v1, v3}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;-><init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;)V

    invoke-interface {v0, v1}, Ljava/util/Queue;->add(Ljava/lang/Object;)Z

    goto :goto_0

    .line 456
    :pswitch_6
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    new-instance v4, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    sget-object v5, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->TimeChanged:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    if-eqz p2, :cond_2

    check-cast p2, Ljava/lang/Long;

    .end local p2    # "value":Ljava/lang/Object;
    invoke-virtual {p2}, Ljava/lang/Long;->longValue()J

    move-result-wide v0

    :goto_1
    invoke-direct {v4, v5, v0, v1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;-><init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;J)V

    invoke-interface {v3, v4}, Ljava/util/Queue;->add(Ljava/lang/Object;)Z

    goto :goto_0

    .restart local p2    # "value":Ljava/lang/Object;
    :cond_2
    const-wide/16 v0, -0x1

    goto :goto_1

    .line 460
    :pswitch_7
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayerStates:Ljava/util/Queue;

    new-instance v3, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;

    sget-object v4, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->PositionChanged:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    if-eqz p2, :cond_3

    check-cast p2, Ljava/lang/Float;

    .end local p2    # "value":Ljava/lang/Object;
    invoke-virtual {p2}, Ljava/lang/Float;->floatValue()F

    move-result v0

    :cond_3
    invoke-direct {v3, v4, v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerState;-><init>(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;F)V

    invoke-interface {v1, v3}, Ljava/util/Queue;->add(Ljava/lang/Object;)Z
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    goto/16 :goto_0

    .line 425
    nop

    :pswitch_data_0
    .packed-switch 0x1
        :pswitch_0
        :pswitch_1
        :pswitch_2
        :pswitch_3
        :pswitch_4
        :pswitch_5
        :pswitch_6
        :pswitch_7
    .end packed-switch
.end method

.method public onFrameAvailable(Landroid/graphics/SurfaceTexture;)V
    .locals 1
    .param p1, "surfaceTexture"    # Landroid/graphics/SurfaceTexture;

    .prologue
    .line 413
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mIsStopped:Z

    if-nez v0, :cond_1

    .line 414
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->isReady()Z

    move-result v0

    if-nez v0, :cond_0

    .line 415
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0, p1}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->onInitFrame(Landroid/graphics/SurfaceTexture;)V

    .line 417
    :cond_0
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->isReady()Z

    move-result v0

    if-eqz v0, :cond_1

    .line 418
    iget v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mFramesCounter:I

    add-int/lit8 v0, v0, 0x1

    iput v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mFramesCounter:I

    .line 420
    :cond_1
    return-void
.end method

.method public onPaused()V
    .locals 1

    .prologue
    .line 73
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayInBackground:Z

    if-nez v0, :cond_0

    .line 74
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->isPlaying()Z

    move-result v0

    iput-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayingStateCache:Z

    .line 75
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->pause()V

    .line 77
    :cond_0
    return-void
.end method

.method public onResumed()V
    .locals 1

    .prologue
    .line 66
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    if-eqz v0, :cond_0

    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mPlayingStateCache:Z

    if-eqz v0, :cond_0

    .line 67
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/UniversalMediaPlayer;->mMediaPlayer:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;

    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;->play()Z

    .line 69
    :cond_0
    return-void
.end method

.method public onStarted()V
    .locals 0

    .prologue
    .line 62
    return-void
.end method

.method public onStopped()V
    .locals 0

    .prologue
    .line 82
    return-void
.end method
