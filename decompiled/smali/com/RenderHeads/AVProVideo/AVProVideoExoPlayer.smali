.class public Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
.super Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
.source "AVProVideoExoPlayer.java"

# interfaces
.implements Lcom/google/android/exoplayer2/Player$EventListener;
.implements Lcom/google/android/exoplayer2/SimpleExoPlayer$VideoListener;
.implements Lcom/google/android/exoplayer2/source/AdaptiveMediaSourceEventListener;
.implements Lcom/google/android/exoplayer2/source/ExtractorMediaSource$EventListener;


# static fields
.field private static final ADAPTIVE_TRACK_SELECTION_FACTORY:Lcom/google/android/exoplayer2/trackselection/AdaptiveTrackSelection$Factory;

.field private static final BANDWIDTH_METER:Lcom/google/android/exoplayer2/upstream/DefaultBandwidthMeter;

.field private static m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;


# instance fields
.field private m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

.field private m_EventLogger:Lcom/RenderHeads/AVProVideo/EventLogger;

.field private m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

.field private m_FilePath:Ljava/lang/String;

.field private m_MainHandler:Landroid/os/Handler;

.field private m_MediaDataSourceFactory:Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

.field private m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

.field private m_SpatialTrack:Lcom/twobigears/audio360exo/SpatialAudioTrack;

.field private m_Surface:Landroid/view/Surface;

.field private m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

.field private m_UserAgent:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .locals 2

    .prologue
    .line 65
    new-instance v0, Lcom/google/android/exoplayer2/upstream/DefaultBandwidthMeter;

    invoke-direct {v0}, Lcom/google/android/exoplayer2/upstream/DefaultBandwidthMeter;-><init>()V

    sput-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->BANDWIDTH_METER:Lcom/google/android/exoplayer2/upstream/DefaultBandwidthMeter;

    .line 66
    new-instance v0, Lcom/google/android/exoplayer2/trackselection/AdaptiveTrackSelection$Factory;

    sget-object v1, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->BANDWIDTH_METER:Lcom/google/android/exoplayer2/upstream/DefaultBandwidthMeter;

    invoke-direct {v0, v1}, Lcom/google/android/exoplayer2/trackselection/AdaptiveTrackSelection$Factory;-><init>(Lcom/google/android/exoplayer2/upstream/BandwidthMeter;)V

    sput-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->ADAPTIVE_TRACK_SELECTION_FACTORY:Lcom/google/android/exoplayer2/trackselection/AdaptiveTrackSelection$Factory;

    return-void
.end method

.method public constructor <init>(IZLjava/util/Random;)V
    .locals 1
    .param p1, "playerIndex"    # I
    .param p2, "watermarked"    # Z
    .param p3, "random"    # Ljava/util/Random;

    .prologue
    .line 115
    invoke-direct {p0, p1, p2, p3}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;-><init>(IZLjava/util/Random;)V

    .line 117
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    if-nez v0, :cond_0

    .line 119
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->initChannelMap()V

    .line 121
    :cond_0
    return-void
.end method

.method private BuildDataSourceFactory(Z)Lcom/google/android/exoplayer2/upstream/DataSource$Factory;
    .locals 4
    .param p1, "useBandwidthMeter"    # Z

    .prologue
    .line 369
    new-instance v1, Lcom/google/android/exoplayer2/upstream/DefaultDataSourceFactory;

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Context:Landroid/content/Context;

    if-eqz p1, :cond_0

    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->BANDWIDTH_METER:Lcom/google/android/exoplayer2/upstream/DefaultBandwidthMeter;

    .line 370
    :goto_0
    invoke-direct {p0, p1}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->BuildHttpDataSourceFactory(Z)Lcom/google/android/exoplayer2/upstream/HttpDataSource$Factory;

    move-result-object v3

    invoke-direct {v1, v2, v0, v3}, Lcom/google/android/exoplayer2/upstream/DefaultDataSourceFactory;-><init>(Landroid/content/Context;Lcom/google/android/exoplayer2/upstream/TransferListener;Lcom/google/android/exoplayer2/upstream/DataSource$Factory;)V

    .line 369
    return-object v1

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method private BuildHttpDataSourceFactory(Z)Lcom/google/android/exoplayer2/upstream/HttpDataSource$Factory;
    .locals 6
    .param p1, "useBandwidthMeter"    # Z

    .prologue
    const/16 v3, 0x1f40

    .line 363
    new-instance v0, Lcom/google/android/exoplayer2/upstream/DefaultHttpDataSourceFactory;

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_UserAgent:Ljava/lang/String;

    if-eqz p1, :cond_0

    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->BANDWIDTH_METER:Lcom/google/android/exoplayer2/upstream/DefaultBandwidthMeter;

    :goto_0
    const/4 v5, 0x1

    move v4, v3

    invoke-direct/range {v0 .. v5}, Lcom/google/android/exoplayer2/upstream/DefaultHttpDataSourceFactory;-><init>(Ljava/lang/String;Lcom/google/android/exoplayer2/upstream/TransferListener;IIZ)V

    return-object v0

    :cond_0
    const/4 v2, 0x0

    goto :goto_0
.end method

.method private BuildMediaSource(Ljava/lang/String;)Lcom/google/android/exoplayer2/source/MediaSource;
    .locals 7
    .param p1, "filepath"    # Ljava/lang/String;

    .prologue
    const/4 v2, 0x0

    .line 399
    invoke-static {p1}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v1

    .line 401
    .local v1, "uri":Landroid/net/Uri;
    const-string v0, "jar:"

    invoke-virtual {p1, v0}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_0

    const-string v0, ".zip!"

    invoke-virtual {p1, v0}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_0

    const-string v0, ".obb!"

    invoke-virtual {p1, v0}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v0

    if-eqz v0, :cond_1

    .line 403
    :cond_0
    new-instance v0, Lcom/google/android/exoplayer2/source/ExtractorMediaSource;

    new-instance v2, Lcom/RenderHeads/AVProVideo/JarDataSourceFactory;

    invoke-direct {v2, p1}, Lcom/RenderHeads/AVProVideo/JarDataSourceFactory;-><init>(Ljava/lang/String;)V

    new-instance v3, Lcom/google/android/exoplayer2/extractor/DefaultExtractorsFactory;

    invoke-direct {v3}, Lcom/google/android/exoplayer2/extractor/DefaultExtractorsFactory;-><init>()V

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_MainHandler:Landroid/os/Handler;

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_EventLogger:Lcom/RenderHeads/AVProVideo/EventLogger;

    invoke-direct/range {v0 .. v5}, Lcom/google/android/exoplayer2/source/ExtractorMediaSource;-><init>(Landroid/net/Uri;Lcom/google/android/exoplayer2/upstream/DataSource$Factory;Lcom/google/android/exoplayer2/extractor/ExtractorsFactory;Landroid/os/Handler;Lcom/google/android/exoplayer2/source/ExtractorMediaSource$EventListener;)V

    .line 421
    :goto_0
    return-object v0

    .line 408
    :cond_1
    invoke-static {v1}, Lcom/google/android/exoplayer2/util/Util;->inferContentType(Landroid/net/Uri;)I

    move-result v6

    .line 410
    .local v6, "type":I
    packed-switch v6, :pswitch_data_0

    .line 428
    new-instance v0, Ljava/lang/IllegalStateException;

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "Unsupported type: "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v2, v6}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-direct {v0, v2}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 412
    :pswitch_0
    new-instance v0, Lcom/google/android/exoplayer2/source/smoothstreaming/SsMediaSource;

    invoke-direct {p0, v2}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->BuildDataSourceFactory(Z)Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    move-result-object v2

    new-instance v3, Lcom/google/android/exoplayer2/source/smoothstreaming/DefaultSsChunkSource$Factory;

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_MediaDataSourceFactory:Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    invoke-direct {v3, v4}, Lcom/google/android/exoplayer2/source/smoothstreaming/DefaultSsChunkSource$Factory;-><init>(Lcom/google/android/exoplayer2/upstream/DataSource$Factory;)V

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_MainHandler:Landroid/os/Handler;

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_EventLogger:Lcom/RenderHeads/AVProVideo/EventLogger;

    invoke-direct/range {v0 .. v5}, Lcom/google/android/exoplayer2/source/smoothstreaming/SsMediaSource;-><init>(Landroid/net/Uri;Lcom/google/android/exoplayer2/upstream/DataSource$Factory;Lcom/google/android/exoplayer2/source/smoothstreaming/SsChunkSource$Factory;Landroid/os/Handler;Lcom/google/android/exoplayer2/source/AdaptiveMediaSourceEventListener;)V

    goto :goto_0

    .line 415
    :pswitch_1
    new-instance v0, Lcom/google/android/exoplayer2/source/dash/DashMediaSource;

    invoke-direct {p0, v2}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->BuildDataSourceFactory(Z)Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    move-result-object v2

    new-instance v3, Lcom/google/android/exoplayer2/source/dash/DefaultDashChunkSource$Factory;

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_MediaDataSourceFactory:Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    invoke-direct {v3, v4}, Lcom/google/android/exoplayer2/source/dash/DefaultDashChunkSource$Factory;-><init>(Lcom/google/android/exoplayer2/upstream/DataSource$Factory;)V

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_MainHandler:Landroid/os/Handler;

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_EventLogger:Lcom/RenderHeads/AVProVideo/EventLogger;

    invoke-direct/range {v0 .. v5}, Lcom/google/android/exoplayer2/source/dash/DashMediaSource;-><init>(Landroid/net/Uri;Lcom/google/android/exoplayer2/upstream/DataSource$Factory;Lcom/google/android/exoplayer2/source/dash/DashChunkSource$Factory;Landroid/os/Handler;Lcom/google/android/exoplayer2/source/AdaptiveMediaSourceEventListener;)V

    goto :goto_0

    .line 418
    :pswitch_2
    new-instance v0, Lcom/google/android/exoplayer2/source/hls/HlsMediaSource;

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_MediaDataSourceFactory:Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_MainHandler:Landroid/os/Handler;

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_EventLogger:Lcom/RenderHeads/AVProVideo/EventLogger;

    invoke-direct {v0, v1, v2, v3, v4}, Lcom/google/android/exoplayer2/source/hls/HlsMediaSource;-><init>(Landroid/net/Uri;Lcom/google/android/exoplayer2/upstream/DataSource$Factory;Landroid/os/Handler;Lcom/google/android/exoplayer2/source/AdaptiveMediaSourceEventListener;)V

    goto :goto_0

    .line 421
    :pswitch_3
    new-instance v0, Lcom/google/android/exoplayer2/source/ExtractorMediaSource;

    invoke-direct {p0, v2}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->BuildDataSourceFactory(Z)Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    move-result-object v2

    new-instance v3, Lcom/google/android/exoplayer2/extractor/DefaultExtractorsFactory;

    invoke-direct {v3}, Lcom/google/android/exoplayer2/extractor/DefaultExtractorsFactory;-><init>()V

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_MainHandler:Landroid/os/Handler;

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_EventLogger:Lcom/RenderHeads/AVProVideo/EventLogger;

    invoke-direct/range {v0 .. v5}, Lcom/google/android/exoplayer2/source/ExtractorMediaSource;-><init>(Landroid/net/Uri;Lcom/google/android/exoplayer2/upstream/DataSource$Factory;Lcom/google/android/exoplayer2/extractor/ExtractorsFactory;Landroid/os/Handler;Lcom/google/android/exoplayer2/source/ExtractorMediaSource$EventListener;)V

    goto :goto_0

    .line 410
    :pswitch_data_0
    .packed-switch 0x0
        :pswitch_1
        :pswitch_0
        :pswitch_2
        :pswitch_3
    .end packed-switch
.end method

.method static synthetic access$002(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Landroid/os/Handler;)Landroid/os/Handler;
    .locals 0
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .param p1, "x1"    # Landroid/os/Handler;

    .prologue
    .line 62
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_MainHandler:Landroid/os/Handler;

    return-object p1
.end method

.method static synthetic access$1000(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Landroid/view/Surface;
    .locals 1
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    .prologue
    .line 62
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Surface:Landroid/view/Surface;

    return-object v0
.end method

.method static synthetic access$1002(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Landroid/view/Surface;)Landroid/view/Surface;
    .locals 0
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .param p1, "x1"    # Landroid/view/Surface;

    .prologue
    .line 62
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Surface:Landroid/view/Surface;

    return-object p1
.end method

.method static synthetic access$102(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/google/android/exoplayer2/upstream/DataSource$Factory;)Lcom/google/android/exoplayer2/upstream/DataSource$Factory;
    .locals 0
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .param p1, "x1"    # Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    .prologue
    .line 62
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_MediaDataSourceFactory:Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    return-object p1
.end method

.method static synthetic access$200(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Z)Lcom/google/android/exoplayer2/upstream/DataSource$Factory;
    .locals 1
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .param p1, "x1"    # Z

    .prologue
    .line 62
    invoke-direct {p0, p1}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->BuildDataSourceFactory(Z)Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    move-result-object v0

    return-object v0
.end method

.method static synthetic access$300(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;
    .locals 1
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    .prologue
    .line 62
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    return-object v0
.end method

.method static synthetic access$302(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;)Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;
    .locals 0
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .param p1, "x1"    # Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    .prologue
    .line 62
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    return-object p1
.end method

.method static synthetic access$400()Lcom/google/android/exoplayer2/trackselection/AdaptiveTrackSelection$Factory;
    .locals 1

    .prologue
    .line 62
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->ADAPTIVE_TRACK_SELECTION_FACTORY:Lcom/google/android/exoplayer2/trackselection/AdaptiveTrackSelection$Factory;

    return-object v0
.end method

.method static synthetic access$500(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/RenderHeads/AVProVideo/EventLogger;
    .locals 1
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    .prologue
    .line 62
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_EventLogger:Lcom/RenderHeads/AVProVideo/EventLogger;

    return-object v0
.end method

.method static synthetic access$502(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/RenderHeads/AVProVideo/EventLogger;)Lcom/RenderHeads/AVProVideo/EventLogger;
    .locals 0
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .param p1, "x1"    # Lcom/RenderHeads/AVProVideo/EventLogger;

    .prologue
    .line 62
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_EventLogger:Lcom/RenderHeads/AVProVideo/EventLogger;

    return-object p1
.end method

.method static synthetic access$600(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/twobigears/audio360/AudioEngine;
    .locals 1
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    .prologue
    .line 62
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    return-object v0
.end method

.method static synthetic access$602(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/twobigears/audio360/AudioEngine;)Lcom/twobigears/audio360/AudioEngine;
    .locals 0
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .param p1, "x1"    # Lcom/twobigears/audio360/AudioEngine;

    .prologue
    .line 62
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    return-object p1
.end method

.method static synthetic access$700(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/twobigears/audio360/SpatDecoderQueue;
    .locals 1
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    .prologue
    .line 62
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    return-object v0
.end method

.method static synthetic access$702(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/twobigears/audio360/SpatDecoderQueue;)Lcom/twobigears/audio360/SpatDecoderQueue;
    .locals 0
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .param p1, "x1"    # Lcom/twobigears/audio360/SpatDecoderQueue;

    .prologue
    .line 62
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    return-object p1
.end method

.method static synthetic access$800(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/twobigears/audio360exo/SpatialAudioTrack;
    .locals 1
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    .prologue
    .line 62
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_SpatialTrack:Lcom/twobigears/audio360exo/SpatialAudioTrack;

    return-object v0
.end method

.method static synthetic access$802(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/twobigears/audio360exo/SpatialAudioTrack;)Lcom/twobigears/audio360exo/SpatialAudioTrack;
    .locals 0
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .param p1, "x1"    # Lcom/twobigears/audio360exo/SpatialAudioTrack;

    .prologue
    .line 62
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_SpatialTrack:Lcom/twobigears/audio360exo/SpatialAudioTrack;

    return-object p1
.end method

.method static synthetic access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;
    .locals 1
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    .prologue
    .line 62
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    return-object v0
.end method

.method static synthetic access$902(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/google/android/exoplayer2/SimpleExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;
    .locals 0
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .param p1, "x1"    # Lcom/google/android/exoplayer2/SimpleExoPlayer;

    .prologue
    .line 62
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    return-object p1
.end method

.method private initChannelMap()V
    .locals 3

    .prologue
    .line 85
    const/16 v0, 0x18

    new-array v0, v0, [Lcom/twobigears/audio360/ChannelMap;

    .line 87
    sput-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/4 v1, 0x0

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_8_2:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 88
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/4 v1, 0x1

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_8:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 89
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/4 v1, 0x2

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_6_2:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 90
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/4 v1, 0x3

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_6:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 91
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/4 v1, 0x4

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_4_2:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 92
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/4 v1, 0x5

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_4:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 93
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/4 v1, 0x6

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_8_PAIR0:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 94
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/4 v1, 0x7

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_8_PAIR1:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 95
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0x8

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_8_PAIR2:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 96
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0x9

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_8_PAIR3:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 97
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0xa

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_CHANNEL0:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 98
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0xb

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_CHANNEL1:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 99
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0xc

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_CHANNEL2:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 100
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0xd

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_CHANNEL3:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 101
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0xe

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_CHANNEL4:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 102
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0xf

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_CHANNEL5:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 103
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0x10

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_CHANNEL6:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 104
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0x11

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->TBE_CHANNEL7:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 105
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0x12

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->HEADLOCKED_STEREO:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 106
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0x13

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->HEADLOCKED_CHANNEL0:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 107
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0x14

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->HEADLOCKED_CHANNEL1:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 108
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0x15

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->AMBIX_4:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 109
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0x16

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->AMBIX_9:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 110
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    const/16 v1, 0x17

    sget-object v2, Lcom/twobigears/audio360/ChannelMap;->AMBIX_9_2:Lcom/twobigears/audio360/ChannelMap;

    aput-object v2, v0, v1

    .line 111
    return-void
.end method


# virtual methods
.method protected BindSurfaceToPlayer()V
    .locals 2

    .prologue
    .line 658
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v0, :cond_1

    .line 661
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Surface:Landroid/view/Surface;

    if-eqz v0, :cond_0

    .line 663
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setVideoSurface(Landroid/view/Surface;)V

    .line 664
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Surface:Landroid/view/Surface;

    invoke-virtual {v0}, Landroid/view/Surface;->release()V

    .line 667
    :cond_0
    new-instance v0, Landroid/view/Surface;

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-direct {v0, v1}, Landroid/view/Surface;-><init>(Landroid/graphics/SurfaceTexture;)V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Surface:Landroid/view/Surface;

    .line 668
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Surface:Landroid/view/Surface;

    invoke-virtual {v0, v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setVideoSurface(Landroid/view/Surface;)V

    .line 671
    :cond_1
    return-void
.end method

.method public CanPlay()Z
    .locals 2

    .prologue
    .line 355
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x6

    if-eq v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x7

    if-eq v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x5

    if-eq v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/16 v1, 0x8

    if-ne v0, v1, :cond_1

    :cond_0
    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method protected CloseVideoOnPlayer()V
    .locals 4

    .prologue
    const/4 v3, 0x0

    const/4 v2, 0x0

    .line 284
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x3

    if-lt v0, v1, :cond_1

    .line 286
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->_pause()V

    .line 289
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->_stop()V

    .line 291
    invoke-virtual {p0, v2}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->_seek(I)V

    .line 293
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    if-eqz v0, :cond_0

    .line 295
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    if-eqz v0, :cond_0

    .line 297
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    invoke-virtual {v0}, Lcom/twobigears/audio360/SpatDecoderQueue;->flushQueue()V

    .line 298
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_SpatialTrack:Lcom/twobigears/audio360exo/SpatialAudioTrack;

    invoke-virtual {v0}, Lcom/twobigears/audio360exo/SpatialAudioTrack;->reset()V

    .line 302
    :cond_0
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v0, v3}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setVideoSurface(Landroid/view/Surface;)V

    .line 303
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Surface:Landroid/view/Surface;

    if-eqz v0, :cond_1

    .line 305
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Surface:Landroid/view/Surface;

    invoke-virtual {v0}, Landroid/view/Surface;->release()V

    .line 306
    iput-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Surface:Landroid/view/Surface;

    .line 310
    :cond_1
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    .line 311
    return-void
.end method

.method protected DeinitializeVideoPlayer()V
    .locals 3

    .prologue
    const/4 v2, 0x0

    .line 315
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    .line 317
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v0, :cond_0

    .line 319
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v0}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->stop()V

    .line 320
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v0}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->release()V

    .line 321
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    .line 324
    :cond_0
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    if-eqz v0, :cond_1

    .line 326
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    invoke-virtual {v0, v1}, Lcom/twobigears/audio360/AudioEngine;->destroySpatDecoderQueue(Lcom/twobigears/audio360/SpatDecoderQueue;)V

    .line 327
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    .line 328
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    invoke-virtual {v0}, Lcom/twobigears/audio360/AudioEngine;->delete()V

    .line 329
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    .line 331
    :cond_1
    return-void
.end method

.method public GetBufferingProgressPercent()F
    .locals 1

    .prologue
    .line 125
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v0, :cond_0

    .line 127
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v0}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getBufferedPercentage()I

    move-result v0

    int-to-float v0, v0

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_fBufferingProgressPercent:F

    .line 128
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_fBufferingProgressPercent:F

    .line 131
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public GetCurrentTimeMs()J
    .locals 2

    .prologue
    .line 498
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-nez v0, :cond_0

    const-wide/16 v0, 0x0

    :goto_0
    return-wide v0

    :cond_0
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v0}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getCurrentPosition()J

    move-result-wide v0

    goto :goto_0
.end method

.method protected InitialisePlayer(ZI)Z
    .locals 8
    .param p1, "enableAudio360"    # Z
    .param p2, "audio360Channels"    # I

    .prologue
    const/4 v0, 0x0

    .line 218
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Context:Landroid/content/Context;

    if-nez v1, :cond_0

    .line 279
    :goto_0
    return v0

    .line 226
    :cond_0
    :try_start_0
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Context:Landroid/content/Context;

    invoke-virtual {v0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v6

    .line 227
    .local v6, "packageName":Ljava/lang/String;
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Context:Landroid/content/Context;

    invoke-virtual {v0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    const/4 v1, 0x0

    invoke-virtual {v0, v6, v1}, Landroid/content/pm/PackageManager;->getPackageInfo(Ljava/lang/String;I)Landroid/content/pm/PackageInfo;

    move-result-object v0

    .line 228
    iget-object v7, v0, Landroid/content/pm/PackageInfo;->versionName:Ljava/lang/String;
    :try_end_0
    .catch Landroid/content/pm/PackageManager$NameNotFoundException; {:try_start_0 .. :try_end_0} :catch_0

    .line 234
    .end local v6    # "packageName":Ljava/lang/String;
    .local v7, "version":Ljava/lang/String;
    :goto_1
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "AVProMobileVideo/"

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, " (Linux;Android "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    sget-object v1, Landroid/os/Build$VERSION;->RELEASE:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, ") ExoPlayerLib/2.5.4"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_UserAgent:Ljava/lang/String;

    .line 237
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Context:Landroid/content/Context;

    check-cast v0, Landroid/app/Activity;

    move-object v2, v0

    check-cast v2, Landroid/app/Activity;

    .line 238
    .local v2, "activity":Landroid/app/Activity;
    move-object v5, p0

    .line 241
    .local v5, "thisClass":Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    new-instance v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;

    move-object v1, p0

    move v3, p1

    move v4, p2

    invoke-direct/range {v0 .. v5}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;-><init>(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Landroid/app/Activity;ZILcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)V

    invoke-virtual {v2, v0}, Landroid/app/Activity;->runOnUiThread(Ljava/lang/Runnable;)V

    .line 279
    const/4 v0, 0x1

    goto :goto_0

    .line 232
    .end local v2    # "activity":Landroid/app/Activity;
    .end local v5    # "thisClass":Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;
    .end local v7    # "version":Ljava/lang/String;
    :catch_0
    move-exception v0

    const-string v7, "?"

    .restart local v7    # "version":Ljava/lang/String;
    goto :goto_1
.end method

.method public IsFinished()Z
    .locals 2

    .prologue
    .line 350
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/16 v1, 0x8

    if-ne v0, v1, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public IsPaused()Z
    .locals 2

    .prologue
    .line 340
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x7

    if-ne v0, v1, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public IsPlaying()Z
    .locals 2

    .prologue
    .line 335
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v0, :cond_1

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x5

    if-eq v0, v1, :cond_0

    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->IsSeeking()Z

    move-result v0

    if-eqz v0, :cond_1

    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v0}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getPlayWhenReady()Z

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

.method public IsSeeking()Z
    .locals 2

    .prologue
    .line 345
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x2

    if-eq v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x4

    if-ne v0, v1, :cond_1

    :cond_0
    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method protected OpenVideoFromFileInternal(Ljava/lang/String;JLjava/lang/String;)Z
    .locals 4
    .param p1, "filePath"    # Ljava/lang/String;
    .param p2, "fileOffset"    # J
    .param p4, "httpHeaderJson"    # Ljava/lang/String;

    .prologue
    const/4 v3, 0x2

    .line 436
    const/4 v1, 0x0

    .line 438
    .local v1, "success":Z
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v2, :cond_1

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    if-eq v2, v3, :cond_1

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    if-eqz v2, :cond_1

    .line 440
    invoke-direct {p0, p1}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->BuildMediaSource(Ljava/lang/String;)Lcom/google/android/exoplayer2/source/MediaSource;

    move-result-object v0

    .line 442
    .local v0, "mediaSource":Lcom/google/android/exoplayer2/source/MediaSource;
    if-eqz v0, :cond_0

    .line 444
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    .line 445
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Context:Landroid/content/Context;

    check-cast v2, Landroid/app/Activity;

    .line 447
    new-instance v3, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;

    invoke-direct {v3, p0, v0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;-><init>(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/google/android/exoplayer2/source/MediaSource;)V

    invoke-virtual {v2, v3}, Landroid/app/Activity;->runOnUiThread(Ljava/lang/Runnable;)V

    .line 468
    const/4 v1, 0x1

    .line 471
    :cond_0
    const/4 v2, 0x0

    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    .line 479
    .end local v0    # "mediaSource":Lcom/google/android/exoplayer2/source/MediaSource;
    :goto_0
    return v1

    .line 475
    :cond_1
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    .line 476
    const/4 v1, 0x1

    goto :goto_0
.end method

.method protected PlayerRenderUpdate()V
    .locals 5

    .prologue
    .line 385
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    if-eqz v1, :cond_0

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    invoke-virtual {v1}, Ljava/lang/String;->length()I

    move-result v1

    if-lez v1, :cond_0

    .line 387
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    const-wide/16 v2, 0x0

    const-string v4, ""

    invoke-virtual {p0, v1, v2, v3, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->OpenVideoFromFileInternal(Ljava/lang/String;JLjava/lang/String;)Z

    .line 390
    :cond_0
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v1, :cond_1

    .line 392
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getPlaybackParameters()Lcom/google/android/exoplayer2/PlaybackParameters;

    move-result-object v0

    .line 393
    .local v0, "currParams":Lcom/google/android/exoplayer2/PlaybackParameters;
    iget v1, v0, Lcom/google/android/exoplayer2/PlaybackParameters;->speed:F

    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_fPlaybackRate:F

    .line 395
    .end local v0    # "currParams":Lcom/google/android/exoplayer2/PlaybackParameters;
    :cond_1
    return-void
.end method

.method protected PlayerRendererSetup()V
    .locals 4

    .prologue
    .line 376
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    if-eqz v0, :cond_0

    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    invoke-virtual {v0}, Ljava/lang/String;->length()I

    move-result v0

    if-lez v0, :cond_0

    .line 378
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    const-wide/16 v2, 0x0

    const-string v1, ""

    invoke-virtual {p0, v0, v2, v3, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->OpenVideoFromFileInternal(Ljava/lang/String;JLjava/lang/String;)Z

    .line 380
    :cond_0
    return-void
.end method

.method public SetAudioTrack(I)V
    .locals 12
    .param p1, "iTrackIndex"    # I

    .prologue
    const/4 v11, 0x1

    .line 512
    iget-object v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v10, :cond_0

    iget v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_iNumberAudioTracks:I

    if-ge p1, v10, :cond_0

    iget v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_iCurrentAudioTrackIndex:I

    if-ne p1, v10, :cond_1

    .line 588
    :cond_0
    :goto_0
    return-void

    .line 517
    :cond_1
    const/4 v1, 0x0

    .local v1, "i":I
    :goto_1
    iget-object v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v10}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getRendererCount()I

    move-result v10

    if-ge v1, v10, :cond_3

    .line 519
    iget-object v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v10, v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getRendererType(I)I

    move-result v10

    if-ne v10, v11, :cond_2

    .line 521
    iget-object v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    invoke-virtual {v10, v1}, Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;->clearSelectionOverrides(I)V

    .line 522
    iget-object v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    invoke-virtual {v10, v1, v11}, Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;->setRendererDisabled(IZ)V

    .line 517
    :cond_2
    add-int/lit8 v1, v1, 0x1

    goto :goto_1

    .line 526
    :cond_3
    iget-object v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    invoke-virtual {v10}, Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;->getCurrentMappedTrackInfo()Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$MappedTrackInfo;

    move-result-object v4

    .line 527
    .local v4, "mappedTrackInfo":Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$MappedTrackInfo;
    if-eqz v4, :cond_0

    .line 532
    const/4 v0, 0x0

    .line 534
    .local v0, "audioTracksPassed":I
    const/4 v1, 0x0

    :goto_2
    iget v10, v4, Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$MappedTrackInfo;->length:I

    if-ge v1, v10, :cond_0

    .line 536
    iget-object v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v10, v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getRendererType(I)I

    move-result v10

    if-ne v10, v11, :cond_4

    .line 541
    invoke-virtual {v4, v1}, Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$MappedTrackInfo;->getTrackGroups(I)Lcom/google/android/exoplayer2/source/TrackGroupArray;

    move-result-object v8

    .line 542
    .local v8, "trackGroups":Lcom/google/android/exoplayer2/source/TrackGroupArray;
    if-eqz v8, :cond_4

    .line 547
    sub-int v2, p1, v0

    .line 549
    .local v2, "index":I
    iget v10, v8, Lcom/google/android/exoplayer2/source/TrackGroupArray;->length:I

    if-lt v2, v10, :cond_5

    .line 551
    iget v10, v8, Lcom/google/android/exoplayer2/source/TrackGroupArray;->length:I

    add-int/2addr v0, v10

    .line 534
    .end local v2    # "index":I
    .end local v8    # "trackGroups":Lcom/google/android/exoplayer2/source/TrackGroupArray;
    :cond_4
    add-int/lit8 v1, v1, 0x1

    goto :goto_2

    .line 555
    .restart local v2    # "index":I
    .restart local v8    # "trackGroups":Lcom/google/android/exoplayer2/source/TrackGroupArray;
    :cond_5
    invoke-virtual {v8, v2}, Lcom/google/android/exoplayer2/source/TrackGroupArray;->get(I)Lcom/google/android/exoplayer2/source/TrackGroup;

    move-result-object v7

    .line 557
    .local v7, "trackGroup":Lcom/google/android/exoplayer2/source/TrackGroup;
    new-instance v6, Ljava/util/ArrayList;

    invoke-direct {v6}, Ljava/util/ArrayList;-><init>()V

    .line 558
    .local v6, "supportedTracks":Ljava/util/ArrayList;, "Ljava/util/ArrayList<Ljava/lang/Integer;>;"
    const/4 v3, 0x0

    .local v3, "j":I
    :goto_3
    iget v10, v7, Lcom/google/android/exoplayer2/source/TrackGroup;->length:I

    if-ge v3, v10, :cond_7

    .line 560
    invoke-virtual {v4, v1, v2, v3}, Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$MappedTrackInfo;->getTrackFormatSupport(III)I

    move-result v10

    const/4 v11, 0x4

    if-ne v10, v11, :cond_6

    .line 562
    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v10

    invoke-virtual {v6, v10}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 558
    :cond_6
    add-int/lit8 v3, v3, 0x1

    goto :goto_3

    .line 566
    :cond_7
    invoke-virtual {v6}, Ljava/util/ArrayList;->size()I

    move-result v10

    if-eqz v10, :cond_0

    .line 571
    invoke-virtual {v6}, Ljava/util/ArrayList;->size()I

    move-result v10

    new-array v9, v10, [I

    .line 573
    .local v9, "tracks":[I
    const/4 v3, 0x0

    :goto_4
    invoke-virtual {v6}, Ljava/util/ArrayList;->size()I

    move-result v10

    if-ge v3, v10, :cond_8

    .line 575
    invoke-virtual {v6, v3}, Ljava/util/ArrayList;->get(I)Ljava/lang/Object;

    move-result-object v10

    check-cast v10, Ljava/lang/Integer;

    invoke-virtual {v10}, Ljava/lang/Integer;->intValue()I

    move-result v10

    aput v10, v9, v3

    .line 573
    add-int/lit8 v3, v3, 0x1

    goto :goto_4

    .line 578
    :cond_8
    new-instance v5, Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$SelectionOverride;

    sget-object v10, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->ADAPTIVE_TRACK_SELECTION_FACTORY:Lcom/google/android/exoplayer2/trackselection/AdaptiveTrackSelection$Factory;

    invoke-direct {v5, v10, v2, v9}, Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$SelectionOverride;-><init>(Lcom/google/android/exoplayer2/trackselection/TrackSelection$Factory;I[I)V

    .line 581
    .local v5, "selectionOverride":Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$SelectionOverride;
    iget-object v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    invoke-virtual {v10, v1, v8, v5}, Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;->setSelectionOverride(ILcom/google/android/exoplayer2/source/TrackGroupArray;Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$SelectionOverride;)V

    .line 582
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_iCurrentAudioTrackIndex:I

    .line 583
    iget-object v10, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    const/4 v11, 0x0

    invoke-virtual {v10, v1, v11}, Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;->setRendererDisabled(IZ)V

    goto/16 :goto_0
.end method

.method public SetFocusEnabled(Z)V
    .locals 2
    .param p1, "enabled"    # Z

    .prologue
    .line 173
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    if-eqz v0, :cond_0

    .line 175
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    const/4 v1, 0x1

    invoke-virtual {v0, p1, v1}, Lcom/twobigears/audio360/SpatDecoderQueue;->enableFocus(ZZ)V

    .line 177
    :cond_0
    return-void
.end method

.method public SetFocusProps(FF)V
    .locals 1
    .param p1, "offFocusLevel"    # F
    .param p2, "widthDegrees"    # F

    .prologue
    .line 155
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    if-eqz v0, :cond_0

    .line 157
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    invoke-virtual {v0, p1, p2}, Lcom/twobigears/audio360/SpatDecoderQueue;->setFocusProperties(FF)V

    .line 159
    :cond_0
    return-void
.end method

.method public SetFocusRotation(FFFF)V
    .locals 2
    .param p1, "x"    # F
    .param p2, "y"    # F
    .param p3, "z"    # F
    .param p4, "w"    # F

    .prologue
    .line 146
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    if-eqz v0, :cond_0

    .line 148
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    new-instance v1, Lcom/twobigears/audio360/TBQuat;

    invoke-direct {v1, p1, p2, p3, p4}, Lcom/twobigears/audio360/TBQuat;-><init>(FFFF)V

    invoke-virtual {v0, v1}, Lcom/twobigears/audio360/SpatDecoderQueue;->setFocusOrientationQuat(Lcom/twobigears/audio360/TBQuat;)V

    .line 150
    :cond_0
    return-void
.end method

.method public SetHeadRotation(FFFF)V
    .locals 2
    .param p1, "x"    # F
    .param p2, "y"    # F
    .param p3, "z"    # F
    .param p4, "w"    # F

    .prologue
    .line 137
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    if-eqz v0, :cond_0

    .line 139
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    new-instance v1, Lcom/twobigears/audio360/TBQuat;

    invoke-direct {v1, p1, p2, p3, p4}, Lcom/twobigears/audio360/TBQuat;-><init>(FFFF)V

    invoke-virtual {v0, v1}, Lcom/twobigears/audio360/AudioEngine;->setListenerRotation(Lcom/twobigears/audio360/TBQuat;)V

    .line 141
    :cond_0
    return-void
.end method

.method public SetLooping(Z)V
    .locals 2
    .param p1, "bLooping"    # Z

    .prologue
    .line 484
    iput-boolean p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_bLooping:Z

    .line 486
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v0, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x3

    if-lt v0, v1, :cond_0

    .line 488
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->UpdateLooping()V

    .line 494
    :goto_0
    return-void

    .line 492
    :cond_0
    sget v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->VideoCommand_SetLooping:I

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->AddVideoCommandInt(II)V

    goto :goto_0
.end method

.method public SetPlaybackRate(F)V
    .locals 4
    .param p1, "fRate"    # F

    .prologue
    .line 503
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v1, :cond_0

    .line 505
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getPlaybackParameters()Lcom/google/android/exoplayer2/PlaybackParameters;

    move-result-object v0

    .line 506
    .local v0, "currParams":Lcom/google/android/exoplayer2/PlaybackParameters;
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    new-instance v2, Lcom/google/android/exoplayer2/PlaybackParameters;

    iget v3, v0, Lcom/google/android/exoplayer2/PlaybackParameters;->pitch:F

    invoke-direct {v2, p1, v3}, Lcom/google/android/exoplayer2/PlaybackParameters;-><init>(FF)V

    invoke-virtual {v1, v2}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setPlaybackParameters(Lcom/google/android/exoplayer2/PlaybackParameters;)V

    .line 508
    .end local v0    # "currParams":Lcom/google/android/exoplayer2/PlaybackParameters;
    :cond_0
    return-void
.end method

.method public SetPositionTrackingEnabled(Z)V
    .locals 3
    .param p1, "enabled"    # Z

    .prologue
    const/4 v2, 0x0

    .line 164
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    if-eqz v0, :cond_0

    .line 166
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioEngine:Lcom/twobigears/audio360/AudioEngine;

    new-instance v1, Lcom/twobigears/audio360/TBVector;

    invoke-direct {v1, v2, v2, v2}, Lcom/twobigears/audio360/TBVector;-><init>(FFF)V

    invoke-virtual {v0, p1, v1}, Lcom/twobigears/audio360/AudioEngine;->enablePositionalTracking(ZLcom/twobigears/audio360/TBVector;)V

    .line 168
    :cond_0
    return-void
.end method

.method protected UpdateAudioVolumes()V
    .locals 2

    .prologue
    .line 636
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v1, :cond_1

    .line 638
    const/4 v0, 0x0

    .line 640
    .local v0, "volume":F
    iget-boolean v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioMuted:Z

    if-nez v1, :cond_0

    .line 642
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_AudioVolume:F

    .line 644
    :cond_0
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v1, v0}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setVolume(F)V

    .line 646
    .end local v0    # "volume":F
    :cond_1
    return-void
.end method

.method protected UpdateLooping()V
    .locals 2

    .prologue
    .line 650
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v0, :cond_0

    .line 652
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_bLooping:Z

    if-eqz v0, :cond_1

    const/4 v0, 0x2

    :goto_0
    invoke-virtual {v1, v0}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setRepeatMode(I)V

    .line 654
    :cond_0
    return-void

    .line 652
    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method

.method protected UpdateVideoMetadata()V
    .locals 2

    .prologue
    .line 890
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Context:Landroid/content/Context;

    if-nez v0, :cond_0

    .line 918
    :goto_0
    return-void

    .line 895
    :cond_0
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Context:Landroid/content/Context;

    check-cast v0, Landroid/app/Activity;

    .line 897
    new-instance v1, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$3;

    invoke-direct {v1, p0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$3;-><init>(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)V

    invoke-virtual {v0, v1}, Landroid/app/Activity;->runOnUiThread(Ljava/lang/Runnable;)V

    goto :goto_0
.end method

.method protected _pause()V
    .locals 2

    .prologue
    .line 601
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v0, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x6

    if-eq v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/16 v1, 0x8

    if-eq v0, v1, :cond_0

    .line 603
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setPlayWhenReady(Z)V

    .line 604
    const/4 v0, 0x7

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    .line 606
    :cond_0
    return-void
.end method

.method protected _play()V
    .locals 2

    .prologue
    .line 592
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v0, :cond_0

    .line 594
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setPlayWhenReady(Z)V

    .line 595
    const/4 v0, 0x5

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    .line 597
    :cond_0
    return-void
.end method

.method protected _seek(I)V
    .locals 4
    .param p1, "timeMs"    # I

    .prologue
    .line 623
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v0, :cond_0

    .line 625
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    int-to-long v2, p1

    invoke-virtual {v0, v2, v3}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->seekTo(J)V

    .line 627
    :cond_0
    return-void
.end method

.method protected _seekFast(I)V
    .locals 0
    .param p1, "timeMs"    # I

    .prologue
    .line 631
    invoke-virtual {p0, p1}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->_seek(I)V

    .line 632
    return-void
.end method

.method protected _stop()V
    .locals 1

    .prologue
    .line 610
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v0, :cond_0

    .line 612
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v0}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->stop()V

    .line 614
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    if-eqz v0, :cond_0

    .line 615
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Spat:Lcom/twobigears/audio360/SpatDecoderQueue;

    invoke-virtual {v0}, Lcom/twobigears/audio360/SpatDecoderQueue;->flushQueue()V

    .line 616
    const/4 v0, 0x6

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    .line 619
    :cond_0
    return-void
.end method

.method public getChannelMap(I)Lcom/twobigears/audio360/ChannelMap;
    .locals 1
    .param p1, "channelID"    # I

    .prologue
    .line 181
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    if-nez v0, :cond_0

    .line 183
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->initChannelMap()V

    .line 186
    :cond_0
    if-ltz p1, :cond_1

    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    array-length v0, v0

    if-lt p1, v0, :cond_2

    .line 188
    :cond_1
    sget-object v0, Lcom/twobigears/audio360/ChannelMap;->TBE_8_2:Lcom/twobigears/audio360/ChannelMap;

    .line 191
    :goto_0
    return-object v0

    :cond_2
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ChannelMap:[Lcom/twobigears/audio360/ChannelMap;

    aget-object v0, v0, p1

    goto :goto_0
.end method

.method public onDownstreamFormatChanged(ILcom/google/android/exoplayer2/Format;ILjava/lang/Object;J)V
    .locals 3
    .param p1, "trackType"    # I
    .param p2, "trackFormat"    # Lcom/google/android/exoplayer2/Format;
    .param p3, "trackSelectionReason"    # I
    .param p4, "trackSelectionData"    # Ljava/lang/Object;
    .param p5, "mediaTimeMs"    # J

    .prologue
    .line 873
    sget-object v0, Ljava/lang/System;->out:Ljava/io/PrintStream;

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "AVProVideo Track Changed FrameRate "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v2, p2, Lcom/google/android/exoplayer2/Format;->frameRate:F

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 874
    return-void
.end method

.method public onLoadCanceled(Lcom/google/android/exoplayer2/upstream/DataSpec;IILcom/google/android/exoplayer2/Format;ILjava/lang/Object;JJJJJ)V
    .locals 0
    .param p1, "dataSpec"    # Lcom/google/android/exoplayer2/upstream/DataSpec;
    .param p2, "dataType"    # I
    .param p3, "trackType"    # I
    .param p4, "trackFormat"    # Lcom/google/android/exoplayer2/Format;
    .param p5, "trackSelectionReason"    # I
    .param p6, "trackSelectionData"    # Ljava/lang/Object;
    .param p7, "mediaStartTimeMs"    # J
    .param p9, "mediaEndTimeMs"    # J
    .param p11, "elapsedRealtimeMs"    # J
    .param p13, "loadDurationMs"    # J
    .param p15, "bytesLoaded"    # J

    .prologue
    .line 855
    return-void
.end method

.method public onLoadCompleted(Lcom/google/android/exoplayer2/upstream/DataSpec;IILcom/google/android/exoplayer2/Format;ILjava/lang/Object;JJJJJ)V
    .locals 3
    .param p1, "dataSpec"    # Lcom/google/android/exoplayer2/upstream/DataSpec;
    .param p2, "dataType"    # I
    .param p3, "trackType"    # I
    .param p4, "trackFormat"    # Lcom/google/android/exoplayer2/Format;
    .param p5, "trackSelectionReason"    # I
    .param p6, "trackSelectionData"    # Ljava/lang/Object;
    .param p7, "mediaStartTimeMs"    # J
    .param p9, "mediaEndTimeMs"    # J
    .param p11, "elapsedRealtimeMs"    # J
    .param p13, "loadDurationMs"    # J
    .param p15, "bytesLoaded"    # J

    .prologue
    .line 862
    sget-object v0, Ljava/lang/System;->out:Ljava/io/PrintStream;

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "AVProVideo Load Completed FrameRate "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v2, p4, Lcom/google/android/exoplayer2/Format;->frameRate:F

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 863
    return-void
.end method

.method public onLoadError(Lcom/google/android/exoplayer2/upstream/DataSpec;IILcom/google/android/exoplayer2/Format;ILjava/lang/Object;JJJJJLjava/io/IOException;Z)V
    .locals 2
    .param p1, "dataSpec"    # Lcom/google/android/exoplayer2/upstream/DataSpec;
    .param p2, "dataType"    # I
    .param p3, "trackType"    # I
    .param p4, "trackFormat"    # Lcom/google/android/exoplayer2/Format;
    .param p5, "trackSelectionReason"    # I
    .param p6, "trackSelectionData"    # Ljava/lang/Object;
    .param p7, "mediaStartTimeMs"    # J
    .param p9, "mediaEndTimeMs"    # J
    .param p11, "elapsedRealtimeMs"    # J
    .param p13, "loadDurationMs"    # J
    .param p15, "bytesLoaded"    # J
    .param p17, "error"    # Ljava/io/IOException;
    .param p18, "wasCanceled"    # Z

    .prologue
    .line 844
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x5

    if-le v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    if-lez v0, :cond_0

    .line 846
    const/16 v0, 0x64

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_iLastError:I

    .line 848
    :cond_0
    return-void
.end method

.method public onLoadError(Ljava/io/IOException;)V
    .locals 2
    .param p1, "error"    # Ljava/io/IOException;

    .prologue
    .line 824
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x5

    if-le v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    if-lez v0, :cond_0

    .line 826
    const/16 v0, 0x64

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_iLastError:I

    .line 828
    :cond_0
    return-void
.end method

.method public onLoadStarted(Lcom/google/android/exoplayer2/upstream/DataSpec;IILcom/google/android/exoplayer2/Format;ILjava/lang/Object;JJJ)V
    .locals 3
    .param p1, "dataSpec"    # Lcom/google/android/exoplayer2/upstream/DataSpec;
    .param p2, "dataType"    # I
    .param p3, "trackType"    # I
    .param p4, "trackFormat"    # Lcom/google/android/exoplayer2/Format;
    .param p5, "trackSelectionReason"    # I
    .param p6, "trackSelectionData"    # Ljava/lang/Object;
    .param p7, "mediaStartTimeMs"    # J
    .param p9, "mediaEndTimeMs"    # J
    .param p11, "elapsedRealtimeMs"    # J

    .prologue
    .line 835
    sget-object v0, Ljava/lang/System;->out:Ljava/io/PrintStream;

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "AVProVideo Load Started FrameRate "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v2, p4, Lcom/google/android/exoplayer2/Format;->frameRate:F

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 836
    return-void
.end method

.method public onLoadingChanged(Z)V
    .locals 0
    .param p1, "isLoading"    # Z

    .prologue
    .line 769
    return-void
.end method

.method public onPlaybackParametersChanged(Lcom/google/android/exoplayer2/PlaybackParameters;)V
    .locals 0
    .param p1, "playbackParameters"    # Lcom/google/android/exoplayer2/PlaybackParameters;

    .prologue
    .line 880
    return-void
.end method

.method public onPlayerError(Lcom/google/android/exoplayer2/ExoPlaybackException;)V
    .locals 3
    .param p1, "e"    # Lcom/google/android/exoplayer2/ExoPlaybackException;

    .prologue
    .line 786
    sget-object v0, Ljava/lang/System;->out:Ljava/io/PrintStream;

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "AVProVideo error "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1}, Lcom/google/android/exoplayer2/ExoPlaybackException;->getMessage()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 787
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    const/4 v1, 0x5

    if-ge v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    if-lez v0, :cond_0

    .line 789
    const/16 v0, 0x64

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_iLastError:I

    .line 791
    :cond_0
    return-void
.end method

.method public onPlayerStateChanged(ZI)V
    .locals 8
    .param p1, "playWhenReady"    # Z
    .param p2, "state"    # I

    .prologue
    const/4 v5, 0x2

    const/4 v7, 0x1

    const/4 v6, 0x0

    .line 676
    packed-switch p2, :pswitch_data_0

    .line 763
    :cond_0
    :goto_0
    return-void

    .line 679
    :pswitch_0
    sget-object v3, Ljava/lang/System;->out:Ljava/io/PrintStream;

    const-string v4, "AVProVideo video state idle"

    invoke-virtual {v3, v4}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 680
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    if-eq v3, v5, :cond_0

    .line 682
    iput v6, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    goto :goto_0

    .line 687
    :pswitch_1
    sget-object v3, Ljava/lang/System;->out:Ljava/io/PrintStream;

    const-string v4, "AVProVideo video state buffering"

    invoke-virtual {v3, v4}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 688
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    if-eq v3, v5, :cond_1

    .line 690
    const/4 v3, 0x4

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    goto :goto_0

    .line 694
    :cond_1
    sget-object v3, Ljava/lang/System;->out:Ljava/io/PrintStream;

    const-string v4, "AVProVideo buffer preparing"

    invoke-virtual {v3, v4}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    goto :goto_0

    .line 700
    :pswitch_2
    sget-object v3, Ljava/lang/System;->out:Ljava/io/PrintStream;

    const-string v4, "AVProVideo video state ready"

    invoke-virtual {v3, v4}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 701
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    if-eqz v3, :cond_2

    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    invoke-virtual {v3}, Ljava/lang/String;->length()I

    move-result v3

    if-lez v3, :cond_2

    .line 703
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_FilePath:Ljava/lang/String;

    const-wide/16 v4, 0x0

    const-string v6, ""

    invoke-virtual {p0, v3, v4, v5, v6}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->OpenVideoFromFile(Ljava/lang/String;JLjava/lang/String;)Z

    goto :goto_0

    .line 707
    :cond_2
    const/4 v1, 0x0

    .line 708
    .local v1, "bDoSetup":Z
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    if-ne v3, v5, :cond_4

    .line 710
    const/4 v3, 0x3

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    .line 711
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v3}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getVideoFormat()Lcom/google/android/exoplayer2/Format;

    move-result-object v2

    .line 712
    .local v2, "videoFormat":Lcom/google/android/exoplayer2/Format;
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v3}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getAudioFormat()Lcom/google/android/exoplayer2/Format;

    move-result-object v0

    .line 714
    .local v0, "audioFormat":Lcom/google/android/exoplayer2/Format;
    sget-object v3, Ljava/lang/System;->out:Ljava/io/PrintStream;

    new-instance v4, Ljava/lang/StringBuilder;

    const-string v5, "AVProVideo "

    invoke-direct {v4, v5}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v4, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v4

    const-string v5, " Audio "

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v4

    invoke-virtual {v4, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v4

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 716
    if-eqz v2, :cond_5

    .line 718
    iget v3, v2, Lcom/google/android/exoplayer2/Format;->frameRate:F

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_fSourceVideoFrameRate:F

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_DisplayRate_FrameRate:F

    .line 720
    iget v3, v2, Lcom/google/android/exoplayer2/Format;->width:I

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Width:I

    .line 721
    iget v3, v2, Lcom/google/android/exoplayer2/Format;->height:I

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Height:I

    .line 722
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v3}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getDuration()J

    move-result-wide v4

    iput-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_DurationMs:J

    .line 723
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Width:I

    if-lez v3, :cond_3

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Height:I

    if-lez v3, :cond_3

    .line 725
    iput-boolean v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_bSourceHasVideo:Z

    .line 727
    iput-boolean v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_bVideo_CreateRenderSurface:Z

    .line 728
    iput-boolean v6, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_bVideo_DestroyRenderSurface:Z

    .line 731
    :cond_3
    const/4 v1, 0x1

    .line 744
    .end local v0    # "audioFormat":Lcom/google/android/exoplayer2/Format;
    .end local v2    # "videoFormat":Lcom/google/android/exoplayer2/Format;
    :cond_4
    :goto_1
    if-eqz v1, :cond_0

    .line 746
    iput-boolean v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_bVideo_AcceptCommands:Z

    .line 748
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v3}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getPlayWhenReady()Z

    move-result v3

    if-eqz v3, :cond_6

    const/4 v3, 0x5

    :goto_2
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    goto/16 :goto_0

    .line 733
    .restart local v0    # "audioFormat":Lcom/google/android/exoplayer2/Format;
    .restart local v2    # "videoFormat":Lcom/google/android/exoplayer2/Format;
    :cond_5
    if-eqz v0, :cond_4

    .line 735
    iget v3, v0, Lcom/google/android/exoplayer2/Format;->frameRate:F

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_fSourceVideoFrameRate:F

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_DisplayRate_FrameRate:F

    .line 737
    iput v6, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Width:I

    .line 738
    iput v6, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Height:I

    .line 739
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v3}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getDuration()J

    move-result-wide v4

    iput-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_DurationMs:J

    .line 740
    const/4 v1, 0x1

    goto :goto_1

    .line 748
    .end local v0    # "audioFormat":Lcom/google/android/exoplayer2/Format;
    .end local v2    # "videoFormat":Lcom/google/android/exoplayer2/Format;
    :cond_6
    const/4 v3, 0x6

    goto :goto_2

    .line 755
    .end local v1    # "bDoSetup":Z
    :pswitch_3
    sget-object v3, Ljava/lang/System;->out:Ljava/io/PrintStream;

    const-string v4, "AVProVideo state ended"

    invoke-virtual {v3, v4}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 756
    const/16 v3, 0x8

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_VideoState:I

    goto/16 :goto_0

    .line 676
    :pswitch_data_0
    .packed-switch 0x1
        :pswitch_0
        :pswitch_1
        :pswitch_2
        :pswitch_3
    .end packed-switch
.end method

.method public onPositionDiscontinuity()V
    .locals 0

    .prologue
    .line 775
    return-void
.end method

.method public onRenderedFirstFrame()V
    .locals 0

    .prologue
    .line 214
    return-void
.end method

.method public onRepeatModeChanged(I)V
    .locals 0
    .param p1, "repeatMode"    # I

    .prologue
    .line 886
    return-void
.end method

.method public onTimelineChanged(Lcom/google/android/exoplayer2/Timeline;Ljava/lang/Object;)V
    .locals 0
    .param p1, "timeline"    # Lcom/google/android/exoplayer2/Timeline;
    .param p2, "manifest"    # Ljava/lang/Object;

    .prologue
    .line 781
    return-void
.end method

.method public onTracksChanged(Lcom/google/android/exoplayer2/source/TrackGroupArray;Lcom/google/android/exoplayer2/trackselection/TrackSelectionArray;)V
    .locals 6
    .param p1, "ignored"    # Lcom/google/android/exoplayer2/source/TrackGroupArray;
    .param p2, "trackSelections"    # Lcom/google/android/exoplayer2/trackselection/TrackSelectionArray;

    .prologue
    const/4 v4, 0x0

    .line 796
    sget-object v3, Ljava/lang/System;->out:Ljava/io/PrintStream;

    const-string v5, "AVProVideo tracks changed"

    invoke-virtual {v3, v5}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 797
    iput v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_iNumberAudioTracks:I

    .line 799
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    if-eqz v3, :cond_0

    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    if-nez v3, :cond_1

    .line 819
    :cond_0
    return-void

    .line 804
    :cond_1
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_TrackSelector:Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    invoke-virtual {v3}, Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;->getCurrentMappedTrackInfo()Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$MappedTrackInfo;

    move-result-object v2

    .line 806
    .local v2, "trackinfo":Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$MappedTrackInfo;
    if-eqz v2, :cond_0

    .line 811
    const/4 v0, 0x0

    .local v0, "i":I
    :goto_0
    iget v3, v2, Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$MappedTrackInfo;->length:I

    if-ge v0, v3, :cond_0

    .line 813
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_ExoPlayer:Lcom/google/android/exoplayer2/SimpleExoPlayer;

    invoke-virtual {v3, v0}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getRendererType(I)I

    move-result v3

    const/4 v5, 0x1

    if-ne v3, v5, :cond_2

    .line 815
    invoke-virtual {v2, v0}, Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector$MappedTrackInfo;->getTrackGroups(I)Lcom/google/android/exoplayer2/source/TrackGroupArray;

    move-result-object v1

    .line 816
    .local v1, "trackGroups":Lcom/google/android/exoplayer2/source/TrackGroupArray;
    iget v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_iNumberAudioTracks:I

    if-eqz v1, :cond_3

    iget v3, v1, Lcom/google/android/exoplayer2/source/TrackGroupArray;->length:I

    :goto_1
    add-int/2addr v3, v5

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_iNumberAudioTracks:I

    .line 811
    .end local v1    # "trackGroups":Lcom/google/android/exoplayer2/source/TrackGroupArray;
    :cond_2
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .restart local v1    # "trackGroups":Lcom/google/android/exoplayer2/source/TrackGroupArray;
    :cond_3
    move v3, v4

    .line 816
    goto :goto_1
.end method

.method public onUpstreamDiscarded(IJJ)V
    .locals 0
    .param p1, "trackType"    # I
    .param p2, "mediaStartTimeMs"    # J
    .param p4, "mediaEndTimeMs"    # J

    .prologue
    .line 868
    return-void
.end method

.method public onVideoSizeChanged(IIIF)V
    .locals 4
    .param p1, "width"    # I
    .param p2, "height"    # I
    .param p3, "unappliedRotationDegrees"    # I
    .param p4, "pixelWidthHeightRatio"    # F

    .prologue
    const/4 v3, 0x1

    .line 197
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Width:I

    if-ne v0, p1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Height:I

    if-eq v0, p2, :cond_1

    .line 199
    :cond_0
    sget-object v0, Ljava/lang/System;->out:Ljava/io/PrintStream;

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "AVProVideo changing video size "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Width:I

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, "x"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Height:I

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, " to "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, "x"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 200
    iput p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Width:I

    .line 201
    iput p2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Height:I

    .line 203
    iput-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_bSourceHasVideo:Z

    .line 205
    iput-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_bVideo_CreateRenderSurface:Z

    .line 206
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_bVideo_DestroyRenderSurface:Z

    .line 208
    :cond_1
    return-void
.end method
