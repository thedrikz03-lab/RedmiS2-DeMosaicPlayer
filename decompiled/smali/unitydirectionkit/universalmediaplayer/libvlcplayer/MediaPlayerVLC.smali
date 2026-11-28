.class public Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;
.super Ljava/lang/Object;
.source "MediaPlayerVLC.java"

# interfaces
.implements Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase;
.implements Lorg/videolan/libvlc/MediaPlayer$EventListener;
.implements Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;


# static fields
.field private static final HW_ACCELERATION_AUTOMATIC:Ljava/lang/String; = "-1"

.field private static final HW_ACCELERATION_DECODING:Ljava/lang/String; = "1"

.field private static final HW_ACCELERATION_DISABLED:Ljava/lang/String; = "0"

.field private static final HW_ACCELERATION_STATE_KEY:Ljava/lang/String; = "hw-state"

.field private static final VIDEO_CHROMA_KEY:Ljava/lang/String; = "android-display-chroma"


# instance fields
.field private final DEFINED_LIB_OPTIONS:[Ljava/lang/String;

.field private mActivity:Landroid/app/Activity;

.field private mBuffering:F

.field private mDataPath:Landroid/net/Uri;

.field private mIsReady:Z

.field private mLibVLC:Lorg/videolan/libvlc/LibVLC;

.field private mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

.field private mOnEventListener:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

.field private mOptions:[Ljava/lang/String;

.field private mPlaybackRate:F

.field private mSurface:Landroid/view/Surface;

.field private mVideoHeight:I

.field private mVideoWidth:I

.field private mVolume:I


# direct methods
.method public constructor <init>()V
    .locals 3

    .prologue
    .line 54
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 32
    const/4 v0, 0x1

    new-array v0, v0, [Ljava/lang/String;

    const/4 v1, 0x0

    const-string v2, "--aout=opensles"

    aput-object v2, v0, v1

    iput-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->DEFINED_LIB_OPTIONS:[Ljava/lang/String;

    .line 55
    sget-object v0, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;

    iput-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mActivity:Landroid/app/Activity;

    .line 56
    return-void
.end method

.method private initLibVLC([Ljava/lang/String;)Lorg/videolan/libvlc/LibVLC;
    .locals 9
    .param p1, "options"    # [Ljava/lang/String;

    .prologue
    const/4 v8, 0x1

    const/4 v5, 0x0

    .line 60
    :try_start_0
    new-instance v2, Ljava/util/ArrayList;

    invoke-direct {v2}, Ljava/util/ArrayList;-><init>()V

    .line 61
    .local v2, "libOptions":Ljava/util/ArrayList;, "Ljava/util/ArrayList<Ljava/lang/String;>;"
    iget-object v6, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->DEFINED_LIB_OPTIONS:[Ljava/lang/String;

    invoke-static {v6}, Ljava/util/Arrays;->asList([Ljava/lang/Object;)Ljava/util/List;

    move-result-object v6

    invoke-virtual {v2, v6}, Ljava/util/ArrayList;->addAll(Ljava/util/Collection;)Z

    .line 63
    array-length v6, p1

    :goto_0
    if-ge v5, v6, :cond_2

    aget-object v4, p1, v5

    .line 64
    .local v4, "option":Ljava/lang/String;
    const-string v7, "--"

    invoke-virtual {v4, v7}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v7

    if-eqz v7, :cond_0

    .line 65
    const-string v7, "android-display-chroma"

    invoke-virtual {v4, v7}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v7

    if-eqz v7, :cond_1

    .line 66
    const-string v7, "="

    invoke-virtual {v4, v7}, Ljava/lang/String;->split(Ljava/lang/String;)[Ljava/lang/String;

    move-result-object v0

    .line 67
    .local v0, "chromaValue":[Ljava/lang/String;
    array-length v7, v0

    if-le v7, v8, :cond_0

    .line 68
    const/4 v7, 0x0

    aget-object v7, v0, v7

    invoke-virtual {v2, v7}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 69
    const/4 v7, 0x1

    aget-object v7, v0, v7

    invoke-virtual {v2, v7}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 63
    .end local v0    # "chromaValue":[Ljava/lang/String;
    :cond_0
    :goto_1
    add-int/lit8 v5, v5, 0x1

    goto :goto_0

    .line 73
    :cond_1
    invoke-virtual {v2, v4}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z
    :try_end_0
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_1

    .line 82
    .end local v2    # "libOptions":Ljava/util/ArrayList;, "Ljava/util/ArrayList<Ljava/lang/String;>;"
    .end local v4    # "option":Ljava/lang/String;
    :catch_0
    move-exception v1

    .line 83
    .local v1, "e":Ljava/lang/Exception;
    const-string v5, "Unity"

    new-instance v6, Ljava/lang/StringBuilder;

    invoke-direct {v6}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v7

    invoke-virtual {v7}, Ljava/lang/Class;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    const-string v7, "Can\'t initialize the new instance of \'LibVLC\' class: "

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    invoke-virtual {v1}, Ljava/lang/Exception;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    invoke-virtual {v6}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v6

    invoke-static {v5, v6}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 86
    const/4 v3, 0x0

    .end local v1    # "e":Ljava/lang/Exception;
    :goto_2
    return-object v3

    .line 77
    .restart local v2    # "libOptions":Ljava/util/ArrayList;, "Ljava/util/ArrayList<Ljava/lang/String;>;"
    :cond_2
    :try_start_1
    new-instance v3, Lorg/videolan/libvlc/LibVLC;

    iget-object v5, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mActivity:Landroid/app/Activity;

    invoke-direct {v3, v5, v2}, Lorg/videolan/libvlc/LibVLC;-><init>(Landroid/content/Context;Ljava/util/ArrayList;)V

    .line 78
    .local v3, "libVLC":Lorg/videolan/libvlc/LibVLC;
    invoke-virtual {v2}, Ljava/util/ArrayList;->clear()V

    .line 80
    const-string v5, "Unity"

    new-instance v6, Ljava/lang/StringBuilder;

    invoke-direct {v6}, Ljava/lang/StringBuilder;-><init>()V

    const-string v7, "LibVLC Version: "

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    invoke-virtual {v3}, Lorg/videolan/libvlc/LibVLC;->version()Ljava/lang/String;

    move-result-object v7

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    invoke-virtual {v6}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v6

    invoke-static {v5, v6}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_1
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_1} :catch_0

    goto :goto_2
.end method

.method private initMedia(Landroid/net/Uri;[Ljava/lang/String;)Lorg/videolan/libvlc/Media;
    .locals 7
    .param p1, "path"    # Landroid/net/Uri;
    .param p2, "options"    # [Ljava/lang/String;

    .prologue
    const/4 v6, 0x1

    const/4 v3, 0x0

    .line 91
    new-instance v0, Lorg/videolan/libvlc/Media;

    iget-object v2, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mLibVLC:Lorg/videolan/libvlc/LibVLC;

    invoke-direct {v0, v2, p1}, Lorg/videolan/libvlc/Media;-><init>(Lorg/videolan/libvlc/LibVLC;Landroid/net/Uri;)V

    .line 93
    .local v0, "media":Lorg/videolan/libvlc/Media;
    array-length v4, p2

    move v2, v3

    :goto_0
    if-ge v2, v4, :cond_3

    aget-object v1, p2, v2

    .line 94
    .local v1, "option":Ljava/lang/String;
    const-string v5, "hw-state"

    invoke-virtual {v1, v5}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v5

    if-eqz v5, :cond_2

    .line 95
    const-string v5, "0"

    invoke-virtual {v1, v5}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v5

    if-eqz v5, :cond_1

    .line 96
    invoke-virtual {v0, v3, v3}, Lorg/videolan/libvlc/Media;->setHWDecoderEnabled(ZZ)V

    .line 93
    :cond_0
    :goto_1
    add-int/lit8 v2, v2, 0x1

    goto :goto_0

    .line 98
    :cond_1
    const-string v5, "-1"

    invoke-virtual {v1, v5}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v5

    if-nez v5, :cond_0

    .line 99
    invoke-virtual {v0, v6, v6}, Lorg/videolan/libvlc/Media;->setHWDecoderEnabled(ZZ)V

    .line 101
    const-string v5, "1"

    invoke-virtual {v1, v5}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v5

    if-eqz v5, :cond_0

    .line 103
    const-string v5, ":no-omxil-dr"

    invoke-virtual {v0, v5}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    goto :goto_1

    .line 110
    :cond_2
    invoke-virtual {v0, v1}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    goto :goto_1

    .line 112
    .end local v1    # "option":Ljava/lang/String;
    :cond_3
    return-object v0
.end method


# virtual methods
.method public duration()J
    .locals 2

    .prologue
    .line 198
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 199
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getLength()J

    move-result-wide v0

    .line 200
    :goto_0
    return-wide v0

    :cond_0
    const-wide/16 v0, 0x0

    goto :goto_0
.end method

.method public expandedGetMediaStats()Ljava/lang/String;
    .locals 4

    .prologue
    .line 459
    iget-boolean v2, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v2, :cond_0

    .line 460
    iget-object v2, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v2}, Lorg/videolan/libvlc/MediaPlayer;->getMedia()Lorg/videolan/libvlc/Media;

    move-result-object v2

    invoke-virtual {v2}, Lorg/videolan/libvlc/Media;->getStats()Lorg/videolan/libvlc/Media$Stats;

    move-result-object v0

    .line 462
    .local v0, "stats":Lorg/videolan/libvlc/Media$Stats;
    if-eqz v0, :cond_0

    .line 463
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->readBytes:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 464
    .local v1, "statsResult":Ljava/lang/String;
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->inputBitrate:F

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 465
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->demuxReadBytes:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 466
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->demuxBitrate:F

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 467
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->demuxCorrupted:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 468
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->demuxDiscontinuity:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 469
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->decodedVideo:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 470
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->decodedAudio:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 471
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->displayedPictures:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 472
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->lostPictures:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 473
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->playedAbuffers:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 474
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->lostAbuffers:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 475
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->sentPackets:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 476
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->sentBytes:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "@"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 477
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    iget v3, v0, Lorg/videolan/libvlc/Media$Stats;->sendBitrate:F

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 482
    .end local v0    # "stats":Lorg/videolan/libvlc/Media$Stats;
    .end local v1    # "statsResult":Ljava/lang/String;
    :goto_0
    return-object v1

    :cond_0
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public getAudioTrack()I
    .locals 1

    .prologue
    .line 245
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 246
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getAudioTrack()I

    move-result v0

    .line 247
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getAudioTrackId(I)I
    .locals 1
    .param p1, "index"    # I

    .prologue
    .line 231
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 232
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getAudioTracks()[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;

    move-result-object v0

    aget-object v0, v0, p1

    iget v0, v0, Lorg/videolan/libvlc/MediaPlayer$TrackDescription;->id:I

    .line 233
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getAudioTrackName(I)Ljava/lang/String;
    .locals 1
    .param p1, "index"    # I

    .prologue
    .line 238
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 239
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getAudioTracks()[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;

    move-result-object v0

    aget-object v0, v0, p1

    iget-object v0, v0, Lorg/videolan/libvlc/MediaPlayer$TrackDescription;->name:Ljava/lang/String;

    .line 240
    :goto_0
    return-object v0

    :cond_0
    const-string v0, ""

    goto :goto_0
.end method

.method public getAudioTracksLength()I
    .locals 2

    .prologue
    .line 218
    iget-boolean v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v1, :cond_0

    .line 220
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v1}, Lorg/videolan/libvlc/MediaPlayer;->getAudioTracks()[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;

    move-result-object v0

    .line 222
    .local v0, "track":[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;
    if-eqz v0, :cond_0

    .line 223
    array-length v1, v0

    .line 226
    .end local v0    # "track":[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;
    :goto_0
    return v1

    :cond_0
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public getPlaybackRate()F
    .locals 1

    .prologue
    .line 357
    iget v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mPlaybackRate:F

    return v0
.end method

.method public getPlayer()Ljava/lang/Object;
    .locals 0

    .prologue
    .line 117
    return-object p0
.end method

.method public getPosition()F
    .locals 1

    .prologue
    .line 322
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 323
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getPosition()F

    move-result v0

    .line 324
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getSpuTrack()I
    .locals 1

    .prologue
    .line 283
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 284
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getSpuTrack()I

    move-result v0

    .line 285
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getSpuTrackId(I)I
    .locals 1
    .param p1, "index"    # I

    .prologue
    .line 269
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 270
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getSpuTracks()[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;

    move-result-object v0

    aget-object v0, v0, p1

    iget v0, v0, Lorg/videolan/libvlc/MediaPlayer$TrackDescription;->id:I

    .line 271
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public getSpuTrackName(I)Ljava/lang/String;
    .locals 1
    .param p1, "index"    # I

    .prologue
    .line 276
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 277
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getSpuTracks()[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;

    move-result-object v0

    aget-object v0, v0, p1

    iget-object v0, v0, Lorg/videolan/libvlc/MediaPlayer$TrackDescription;->name:Ljava/lang/String;

    .line 278
    :goto_0
    return-object v0

    :cond_0
    const-string v0, ""

    goto :goto_0
.end method

.method public getSpuTracksLength()I
    .locals 2

    .prologue
    .line 258
    iget-boolean v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v1, :cond_0

    .line 260
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v1}, Lorg/videolan/libvlc/MediaPlayer;->getSpuTracks()[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;

    move-result-object v0

    .line 261
    .local v0, "track":[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;
    if-eqz v0, :cond_0

    .line 262
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v1}, Lorg/videolan/libvlc/MediaPlayer;->getSpuTracks()[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;

    move-result-object v1

    array-length v1, v1

    .line 264
    .end local v0    # "track":[Lorg/videolan/libvlc/MediaPlayer$TrackDescription;
    :goto_0
    return v1

    :cond_0
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public getTime()J
    .locals 2

    .prologue
    .line 309
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 310
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getTime()J

    move-result-wide v0

    .line 311
    :goto_0
    return-wide v0

    :cond_0
    const-wide/16 v0, 0x0

    goto :goto_0
.end method

.method public getVideoHeight()I
    .locals 1

    .prologue
    .line 367
    iget v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoHeight:I

    return v0
.end method

.method public getVideoWidth()I
    .locals 1

    .prologue
    .line 362
    iget v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoWidth:I

    return v0
.end method

.method public getVolume()I
    .locals 1

    .prologue
    .line 213
    iget v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVolume:I

    return v0
.end method

.method public isPlaying()Z
    .locals 1

    .prologue
    .line 329
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    if-eqz v0, :cond_0

    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->isPlaying()Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public isReady()Z
    .locals 1

    .prologue
    .line 334
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    if-eqz v0, :cond_0

    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public isReleased()Z
    .locals 1

    .prologue
    .line 344
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    if-eqz v0, :cond_0

    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->isReleased()Z

    move-result v0

    if-eqz v0, :cond_1

    :cond_0
    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public isSeekable()Z
    .locals 1

    .prologue
    .line 339
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    if-eqz v0, :cond_0

    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->isSeekable()Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public onEvent(Lorg/videolan/libvlc/MediaPlayer$Event;)V
    .locals 4
    .param p1, "event"    # Lorg/videolan/libvlc/MediaPlayer$Event;

    .prologue
    const/4 v2, 0x0

    .line 417
    iget v0, p1, Lorg/videolan/libvlc/MediaPlayer$Event;->type:I

    packed-switch v0, :pswitch_data_0

    .line 455
    :goto_0
    :pswitch_0
    return-void

    .line 419
    :pswitch_1
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOnEventListener:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Opening:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-interface {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;->onEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;Ljava/lang/Object;)V

    goto :goto_0

    .line 423
    :pswitch_2
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOnEventListener:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Buffering:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-virtual {p1}, Lorg/videolan/libvlc/MediaPlayer$Event;->getBuffering()F

    move-result v2

    invoke-static {v2}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;->onEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;Ljava/lang/Object;)V

    .line 424
    invoke-virtual {p1}, Lorg/videolan/libvlc/MediaPlayer$Event;->getBuffering()F

    move-result v0

    iput v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mBuffering:F

    goto :goto_0

    .line 432
    :pswitch_3
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOnEventListener:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Paused:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-interface {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;->onEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;Ljava/lang/Object;)V

    goto :goto_0

    .line 436
    :pswitch_4
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOnEventListener:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->Stopped:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-interface {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;->onEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;Ljava/lang/Object;)V

    goto :goto_0

    .line 440
    :pswitch_5
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOnEventListener:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->EndReached:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-interface {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;->onEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;Ljava/lang/Object;)V

    goto :goto_0

    .line 444
    :pswitch_6
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOnEventListener:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->EncounteredError:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-interface {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;->onEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;Ljava/lang/Object;)V

    goto :goto_0

    .line 448
    :pswitch_7
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOnEventListener:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->TimeChanged:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-virtual {p1}, Lorg/videolan/libvlc/MediaPlayer$Event;->getTimeChanged()J

    move-result-wide v2

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;->onEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;Ljava/lang/Object;)V

    goto :goto_0

    .line 452
    :pswitch_8
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOnEventListener:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

    sget-object v1, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;->PositionChanged:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;

    invoke-virtual {p1}, Lorg/videolan/libvlc/MediaPlayer$Event;->getPositionChanged()F

    move-result v2

    invoke-static {v2}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;->onEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$PlayerStates;Ljava/lang/Object;)V

    goto :goto_0

    .line 417
    nop

    :pswitch_data_0
    .packed-switch 0x102
        :pswitch_1
        :pswitch_2
        :pswitch_0
        :pswitch_3
        :pswitch_4
        :pswitch_0
        :pswitch_0
        :pswitch_5
        :pswitch_6
        :pswitch_7
        :pswitch_8
    .end packed-switch
.end method

.method public bridge synthetic onEvent(Lorg/videolan/libvlc/VLCEvent;)V
    .locals 0

    .prologue
    .line 28
    check-cast p1, Lorg/videolan/libvlc/MediaPlayer$Event;

    invoke-virtual {p0, p1}, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->onEvent(Lorg/videolan/libvlc/MediaPlayer$Event;)V

    return-void
.end method

.method public onInitFrame(Landroid/graphics/SurfaceTexture;)V
    .locals 3
    .param p1, "surfaceTexture"    # Landroid/graphics/SurfaceTexture;

    .prologue
    .line 377
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    iget v2, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVolume:I

    invoke-virtual {v1, v2}, Lorg/videolan/libvlc/MediaPlayer;->setVolume(I)I

    .line 378
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    iget v2, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mPlaybackRate:F

    invoke-virtual {v1, v2}, Lorg/videolan/libvlc/MediaPlayer;->setRate(F)V

    .line 379
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v1}, Lorg/videolan/libvlc/MediaPlayer;->getCurrentVideoTrack()Lorg/videolan/libvlc/Media$VideoTrack;

    move-result-object v0

    .line 381
    .local v0, "videoTrack":Lorg/videolan/libvlc/Media$VideoTrack;
    if-eqz v0, :cond_1

    .line 382
    iget v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoWidth:I

    if-gtz v1, :cond_0

    .line 383
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v1}, Lorg/videolan/libvlc/MediaPlayer;->getCurrentVideoTrack()Lorg/videolan/libvlc/Media$VideoTrack;

    move-result-object v1

    iget v1, v1, Lorg/videolan/libvlc/Media$VideoTrack;->width:I

    iput v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoWidth:I

    .line 385
    :cond_0
    iget v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoHeight:I

    if-gtz v1, :cond_1

    .line 386
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v1}, Lorg/videolan/libvlc/MediaPlayer;->getCurrentVideoTrack()Lorg/videolan/libvlc/Media$VideoTrack;

    move-result-object v1

    iget v1, v1, Lorg/videolan/libvlc/Media$VideoTrack;->height:I

    iput v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoHeight:I

    .line 389
    :cond_1
    iget v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoWidth:I

    if-lez v1, :cond_2

    iget v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoHeight:I

    if-lez v1, :cond_2

    .line 390
    iget v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoWidth:I

    iget v2, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoHeight:I

    invoke-virtual {p1, v1, v2}, Landroid/graphics/SurfaceTexture;->setDefaultBufferSize(II)V

    .line 391
    const/4 v1, 0x1

    iput-boolean v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    .line 393
    :cond_2
    return-void
.end method

.method public onNewVideoLayout(Lorg/videolan/libvlc/IVLCVout;IIIIII)V
    .locals 0
    .param p1, "vlcVout"    # Lorg/videolan/libvlc/IVLCVout;
    .param p2, "width"    # I
    .param p3, "height"    # I
    .param p4, "visibleWidth"    # I
    .param p5, "visibleHeight"    # I
    .param p6, "sarNum"    # I
    .param p7, "sarDen"    # I

    .prologue
    .line 411
    iput p2, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoWidth:I

    .line 412
    iput p3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoHeight:I

    .line 413
    return-void
.end method

.method public onUpdate()V
    .locals 2

    .prologue
    .line 397
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    if-eqz v0, :cond_0

    .line 398
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-nez v0, :cond_0

    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getAudioTracksCount()I

    move-result v0

    if-lez v0, :cond_0

    .line 399
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    iget v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mPlaybackRate:F

    invoke-virtual {v0, v1}, Lorg/videolan/libvlc/MediaPlayer;->setRate(F)V

    .line 400
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    iget v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVolume:I

    invoke-virtual {v0, v1}, Lorg/videolan/libvlc/MediaPlayer;->setVolume(I)I

    .line 402
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getVideoTracksCount()I

    move-result v0

    if-gtz v0, :cond_0

    iget v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mBuffering:F

    const/high16 v1, 0x42c80000    # 100.0f

    cmpl-float v0, v0, v1

    if-ltz v0, :cond_0

    .line 403
    const/4 v0, 0x1

    iput-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    .line 407
    :cond_0
    return-void
.end method

.method public pause()V
    .locals 1

    .prologue
    .line 167
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    if-eqz v0, :cond_0

    .line 168
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->pause()V

    .line 169
    :cond_0
    return-void
.end method

.method public play()Z
    .locals 6

    .prologue
    .line 137
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    if-nez v3, :cond_1

    .line 139
    :try_start_0
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mLibVLC:Lorg/videolan/libvlc/LibVLC;

    if-nez v3, :cond_0

    .line 140
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOptions:[Ljava/lang/String;

    invoke-direct {p0, v3}, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->initLibVLC([Ljava/lang/String;)Lorg/videolan/libvlc/LibVLC;

    move-result-object v3

    iput-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mLibVLC:Lorg/videolan/libvlc/LibVLC;

    .line 143
    :cond_0
    new-instance v3, Lorg/videolan/libvlc/MediaPlayer;

    iget-object v4, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mLibVLC:Lorg/videolan/libvlc/LibVLC;

    invoke-direct {v3, v4}, Lorg/videolan/libvlc/MediaPlayer;-><init>(Lorg/videolan/libvlc/LibVLC;)V

    iput-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    .line 144
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v3, p0}, Lorg/videolan/libvlc/MediaPlayer;->setEventListener(Lorg/videolan/libvlc/MediaPlayer$EventListener;)V

    .line 146
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v3}, Lorg/videolan/libvlc/MediaPlayer;->getVLCVout()Lorg/videolan/libvlc/IVLCVout;

    move-result-object v2

    .line 147
    .local v2, "vout":Lorg/videolan/libvlc/IVLCVout;
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mSurface:Landroid/view/Surface;

    const/4 v4, 0x0

    invoke-interface {v2, v3, v4}, Lorg/videolan/libvlc/IVLCVout;->setVideoSurface(Landroid/view/Surface;Landroid/view/SurfaceHolder;)V

    .line 148
    invoke-interface {v2, p0}, Lorg/videolan/libvlc/IVLCVout;->attachViews(Lorg/videolan/libvlc/IVLCVout$OnNewVideoLayoutListener;)V

    .line 150
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mDataPath:Landroid/net/Uri;

    iget-object v4, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOptions:[Ljava/lang/String;

    invoke-direct {p0, v3, v4}, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->initMedia(Landroid/net/Uri;[Ljava/lang/String;)Lorg/videolan/libvlc/Media;

    move-result-object v1

    .line 151
    .local v1, "media":Lorg/videolan/libvlc/Media;
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v3, v1}, Lorg/videolan/libvlc/MediaPlayer;->setMedia(Lorg/videolan/libvlc/Media;)V

    .line 152
    invoke-virtual {v1}, Lorg/videolan/libvlc/Media;->release()V
    :try_end_0
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_0} :catch_0

    .line 161
    .end local v1    # "media":Lorg/videolan/libvlc/Media;
    .end local v2    # "vout":Lorg/videolan/libvlc/IVLCVout;
    :cond_1
    iget-object v3, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v3}, Lorg/videolan/libvlc/MediaPlayer;->play()V

    .line 162
    const/4 v3, 0x1

    :goto_0
    return v3

    .line 155
    :catch_0
    move-exception v0

    .line 156
    .local v0, "e":Ljava/lang/Exception;
    const-string v3, "Unity"

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v5

    invoke-virtual {v5}, Ljava/lang/Class;->toString()Ljava/lang/String;

    move-result-object v5

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v4

    const-string v5, "Can\'t initialize the new instance of \'MediaPlayer\' class: "

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v4

    invoke-virtual {v0}, Ljava/lang/Exception;->toString()Ljava/lang/String;

    move-result-object v5

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v4

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v4

    invoke-static {v3, v4}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 157
    const/4 v3, 0x0

    goto :goto_0
.end method

.method public release()V
    .locals 1

    .prologue
    .line 188
    invoke-virtual {p0}, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->stop()V

    .line 190
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mLibVLC:Lorg/videolan/libvlc/LibVLC;

    if-eqz v0, :cond_0

    .line 191
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mLibVLC:Lorg/videolan/libvlc/LibVLC;

    invoke-virtual {v0}, Lorg/videolan/libvlc/LibVLC;->release()V

    .line 192
    const/4 v0, 0x0

    iput-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mLibVLC:Lorg/videolan/libvlc/LibVLC;

    .line 194
    :cond_0
    return-void
.end method

.method public setAudioTrack(I)V
    .locals 1
    .param p1, "trackId"    # I

    .prologue
    .line 252
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 253
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0, p1}, Lorg/videolan/libvlc/MediaPlayer;->setAudioTrack(I)Z

    .line 254
    :cond_0
    return-void
.end method

.method public setDataSource(Landroid/net/Uri;)V
    .locals 0
    .param p1, "path"    # Landroid/net/Uri;

    .prologue
    .line 132
    iput-object p1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mDataPath:Landroid/net/Uri;

    .line 133
    return-void
.end method

.method public setOnEventListener(Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;)V
    .locals 0
    .param p1, "listener"    # Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

    .prologue
    .line 372
    iput-object p1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOnEventListener:Lunitydirectionkit/universalmediaplayer/core/MediaPlayerBase$OnEventListener;

    .line 373
    return-void
.end method

.method public setOptions([Ljava/lang/String;)V
    .locals 0
    .param p1, "options"    # [Ljava/lang/String;

    .prologue
    .line 122
    iput-object p1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mOptions:[Ljava/lang/String;

    .line 123
    return-void
.end method

.method public setPlaybackRate(F)V
    .locals 2
    .param p1, "value"    # F

    .prologue
    .line 349
    iput p1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mPlaybackRate:F

    .line 351
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 352
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    iget v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mPlaybackRate:F

    invoke-virtual {v0, v1}, Lorg/videolan/libvlc/MediaPlayer;->setRate(F)V

    .line 353
    :cond_0
    return-void
.end method

.method public setPosition(F)V
    .locals 1
    .param p1, "value"    # F

    .prologue
    .line 316
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 317
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0, p1}, Lorg/videolan/libvlc/MediaPlayer;->setPosition(F)V

    .line 318
    :cond_0
    return-void
.end method

.method public setSpuTrack(I)V
    .locals 1
    .param p1, "trackId"    # I

    .prologue
    .line 290
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 291
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0, p1}, Lorg/videolan/libvlc/MediaPlayer;->setSpuTrack(I)Z

    .line 292
    :cond_0
    return-void
.end method

.method public setSubtitleFile(Ljava/lang/String;)Z
    .locals 4
    .param p1, "path"    # Ljava/lang/String;

    .prologue
    const/4 v0, 0x0

    .line 296
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    if-eqz v1, :cond_0

    .line 297
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-static {p1}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v2

    const/4 v3, 0x1

    invoke-virtual {v1, v0, v2, v3}, Lorg/videolan/libvlc/MediaPlayer;->addSlave(ILandroid/net/Uri;Z)Z

    move-result v0

    .line 298
    :cond_0
    return v0
.end method

.method public setTime(J)V
    .locals 1
    .param p1, "value"    # J

    .prologue
    .line 303
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 304
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0, p1, p2}, Lorg/videolan/libvlc/MediaPlayer;->setTime(J)J

    .line 305
    :cond_0
    return-void
.end method

.method public setVideoSurface(Landroid/view/Surface;)V
    .locals 0
    .param p1, "surface"    # Landroid/view/Surface;

    .prologue
    .line 127
    iput-object p1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mSurface:Landroid/view/Surface;

    .line 128
    return-void
.end method

.method public setVolume(I)V
    .locals 2
    .param p1, "value"    # I

    .prologue
    .line 205
    iput p1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVolume:I

    .line 207
    iget-boolean v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    if-eqz v0, :cond_0

    .line 208
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    iget v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVolume:I

    invoke-virtual {v0, v1}, Lorg/videolan/libvlc/MediaPlayer;->setVolume(I)I

    .line 209
    :cond_0
    return-void
.end method

.method public stop()V
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 173
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    if-eqz v0, :cond_0

    .line 174
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->stop()V

    .line 175
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->getVLCVout()Lorg/videolan/libvlc/IVLCVout;

    move-result-object v0

    invoke-interface {v0}, Lorg/videolan/libvlc/IVLCVout;->detachViews()V

    .line 176
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaPlayer;->release()V

    .line 177
    const/4 v0, 0x0

    iput-object v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mMediaPlayer:Lorg/videolan/libvlc/MediaPlayer;

    .line 180
    :cond_0
    iput v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoWidth:I

    .line 181
    iput v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mVideoHeight:I

    .line 182
    const/4 v0, 0x0

    iput v0, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mBuffering:F

    .line 183
    iput-boolean v1, p0, Lunitydirectionkit/universalmediaplayer/libvlcplayer/MediaPlayerVLC;->mIsReady:Z

    .line 184
    return-void
.end method
