.class final Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;
.super Ljava/lang/Object;
.source "AVProVideoExoPlayer.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->InitialisePlayer(ZI)Z
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

.field final synthetic val$activity:Landroid/app/Activity;

.field final synthetic val$channelID:I

.field final synthetic val$enableSurround:Z

.field final synthetic val$thisClass:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;


# direct methods
.method constructor <init>(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Landroid/app/Activity;ZILcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)V
    .locals 0
    .param p1, "this$0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    .prologue
    .line 243
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iput-object p2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->val$activity:Landroid/app/Activity;

    iput-boolean p3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->val$enableSurround:Z

    iput p4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->val$channelID:I

    iput-object p5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->val$thisClass:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .locals 7

    .prologue
    const/4 v6, 0x1

    .line 247
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    new-instance v4, Landroid/os/Handler;

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->val$activity:Landroid/app/Activity;

    invoke-virtual {v5}, Landroid/app/Activity;->getMainLooper()Landroid/os/Looper;

    move-result-object v5

    invoke-direct {v4, v5}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    invoke-static {v3, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$002(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Landroid/os/Handler;)Landroid/os/Handler;

    .line 248
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v4, v6}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$200(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Z)Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    move-result-object v4

    invoke-static {v3, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$102(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/google/android/exoplayer2/upstream/DataSource$Factory;)Lcom/google/android/exoplayer2/upstream/DataSource$Factory;

    .line 249
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    new-instance v4, Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    invoke-static {}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$400()Lcom/google/android/exoplayer2/trackselection/AdaptiveTrackSelection$Factory;

    move-result-object v5

    invoke-direct {v4, v5}, Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;-><init>(Lcom/google/android/exoplayer2/trackselection/TrackSelection$Factory;)V

    invoke-static {v3, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$302(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;)Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    .line 250
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    new-instance v4, Lcom/RenderHeads/AVProVideo/EventLogger;

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v5}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$300(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    move-result-object v5

    invoke-direct {v4, v5}, Lcom/RenderHeads/AVProVideo/EventLogger;-><init>(Lcom/google/android/exoplayer2/trackselection/MappingTrackSelector;)V

    invoke-static {v3, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$502(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/RenderHeads/AVProVideo/EventLogger;)Lcom/RenderHeads/AVProVideo/EventLogger;

    .line 252
    new-instance v1, Lcom/google/android/exoplayer2/DefaultRenderersFactory;

    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iget-object v3, v3, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Context:Landroid/content/Context;

    const/4 v4, 0x0

    invoke-direct {v1, v3, v4, v6}, Lcom/google/android/exoplayer2/DefaultRenderersFactory;-><init>(Landroid/content/Context;Lcom/google/android/exoplayer2/drm/DrmSessionManager;I)V

    .line 253
    .local v1, "defaultRenderersFactory":Lcom/google/android/exoplayer2/DefaultRenderersFactory;
    move-object v2, v1

    .line 254
    .local v2, "rFactory":Lcom/google/android/exoplayer2/RenderersFactory;
    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->val$enableSurround:Z

    if-eqz v3, :cond_0

    .line 256
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    const v4, 0x473b8000    # 48000.0f

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iget-object v5, v5, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_Context:Landroid/content/Context;

    invoke-static {v4, v5}, Lcom/twobigears/audio360/AudioEngine;->create(FLandroid/content/Context;)Lcom/twobigears/audio360/AudioEngine;

    move-result-object v4

    invoke-static {v3, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$602(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/twobigears/audio360/AudioEngine;)Lcom/twobigears/audio360/AudioEngine;

    .line 257
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$600(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/twobigears/audio360/AudioEngine;

    move-result-object v4

    invoke-virtual {v4}, Lcom/twobigears/audio360/AudioEngine;->createSpatDecoderQueue()Lcom/twobigears/audio360/SpatDecoderQueue;

    move-result-object v4

    invoke-static {v3, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$702(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/twobigears/audio360/SpatDecoderQueue;)Lcom/twobigears/audio360/SpatDecoderQueue;

    .line 258
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v3}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$600(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/twobigears/audio360/AudioEngine;

    move-result-object v3

    invoke-virtual {v3}, Lcom/twobigears/audio360/AudioEngine;->start()Lcom/twobigears/audio360/EngineError;

    .line 260
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->val$channelID:I

    invoke-virtual {v3, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->getChannelMap(I)Lcom/twobigears/audio360/ChannelMap;

    move-result-object v0

    .line 261
    .local v0, "channelMap":Lcom/twobigears/audio360/ChannelMap;
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    new-instance v4, Lcom/twobigears/audio360exo/SpatialAudioTrack;

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v5}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$700(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/twobigears/audio360/SpatDecoderQueue;

    move-result-object v5

    invoke-direct {v4, v5, v0}, Lcom/twobigears/audio360exo/SpatialAudioTrack;-><init>(Lcom/twobigears/audio360/SpatDecoderQueue;Lcom/twobigears/audio360/ChannelMap;)V

    invoke-static {v3, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$802(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/twobigears/audio360exo/SpatialAudioTrack;)Lcom/twobigears/audio360exo/SpatialAudioTrack;

    .line 263
    new-instance v2, Lcom/RenderHeads/AVProVideo/OpusRenderersFactory;

    .end local v2    # "rFactory":Lcom/google/android/exoplayer2/RenderersFactory;
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v3}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$700(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/twobigears/audio360/SpatDecoderQueue;

    move-result-object v3

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$800(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/twobigears/audio360exo/SpatialAudioTrack;

    move-result-object v4

    invoke-direct {v2, v3, v1, v4}, Lcom/RenderHeads/AVProVideo/OpusRenderersFactory;-><init>(Lcom/twobigears/audio360/SpatDecoderQueue;Lcom/google/android/exoplayer2/DefaultRenderersFactory;Lcom/twobigears/audio360exo/SpatialAudioTrack;)V

    .line 267
    .end local v0    # "channelMap":Lcom/twobigears/audio360/ChannelMap;
    .restart local v2    # "rFactory":Lcom/google/android/exoplayer2/RenderersFactory;
    :cond_0
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$300(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/trackselection/DefaultTrackSelector;

    move-result-object v4

    invoke-static {v2, v4}, Lcom/google/android/exoplayer2/ExoPlayerFactory;->newSimpleInstance(Lcom/google/android/exoplayer2/RenderersFactory;Lcom/google/android/exoplayer2/trackselection/TrackSelector;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v4

    invoke-static {v3, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$902(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/google/android/exoplayer2/SimpleExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    .line 269
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v3}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v3

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$500(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/RenderHeads/AVProVideo/EventLogger;

    move-result-object v4

    invoke-virtual {v3, v4}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->addListener(Lcom/google/android/exoplayer2/Player$EventListener;)V

    .line 270
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v3}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v3

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->val$thisClass:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-virtual {v3, v4}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->addListener(Lcom/google/android/exoplayer2/Player$EventListener;)V

    .line 271
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v3}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v3

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$500(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/RenderHeads/AVProVideo/EventLogger;

    move-result-object v4

    invoke-virtual {v3, v4}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setAudioDebugListener(Lcom/google/android/exoplayer2/audio/AudioRendererEventListener;)V

    .line 272
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v3}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v3

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$500(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/RenderHeads/AVProVideo/EventLogger;

    move-result-object v4

    invoke-virtual {v3, v4}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setVideoDebugListener(Lcom/google/android/exoplayer2/video/VideoRendererEventListener;)V

    .line 273
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v3}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v3

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$500(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/RenderHeads/AVProVideo/EventLogger;

    move-result-object v4

    invoke-virtual {v3, v4}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setMetadataOutput(Lcom/google/android/exoplayer2/metadata/MetadataRenderer$Output;)V

    .line 274
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v3}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v3

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$1;->val$thisClass:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-virtual {v3, v4}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setVideoListener(Lcom/google/android/exoplayer2/SimpleExoPlayer$VideoListener;)V

    .line 275
    return-void
.end method
