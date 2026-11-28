.class public Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;
.super Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
.source "AVProVideoMediaPlayer.java"

# interfaces
.implements Landroid/media/MediaPlayer$OnBufferingUpdateListener;
.implements Landroid/media/MediaPlayer$OnCompletionListener;
.implements Landroid/media/MediaPlayer$OnErrorListener;
.implements Landroid/media/MediaPlayer$OnInfoListener;
.implements Landroid/media/MediaPlayer$OnPreparedListener;
.implements Landroid/media/MediaPlayer$OnVideoSizeChangedListener;


# instance fields
.field private m_MediaExtractor:Landroid/media/MediaExtractor;

.field private m_MediaPlayer:Landroid/media/MediaPlayer;

.field private m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;


# direct methods
.method public constructor <init>(IZLjava/util/Random;)V
    .locals 1
    .param p1, "playerIndex"    # I
    .param p2, "watermarked"    # Z
    .param p3, "random"    # Ljava/util/Random;

    .prologue
    .line 43
    invoke-direct {p0, p1, p2, p3}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;-><init>(IZLjava/util/Random;)V

    .line 44
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;

    .line 45
    return-void
.end method

.method private static GetJsonAsMap(Ljava/lang/String;)Ljava/util/Map;
    .locals 9
    .param p0, "json"    # Ljava/lang/String;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/String;",
            ")",
            "Ljava/util/Map",
            "<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation

    .prologue
    .line 128
    new-instance v4, Ljava/util/HashMap;

    invoke-direct {v4}, Ljava/util/HashMap;-><init>()V

    .line 131
    .local v4, "result":Ljava/util/HashMap;, "Ljava/util/HashMap<Ljava/lang/String;Ljava/lang/String;>;"
    :try_start_0
    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1, p0}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V

    .line 132
    .local v1, "jsonObj":Lorg/json/JSONObject;
    invoke-virtual {v1}, Lorg/json/JSONObject;->keys()Ljava/util/Iterator;

    move-result-object v3

    .line 133
    .local v3, "keyIt":Ljava/util/Iterator;, "Ljava/util/Iterator<Ljava/lang/String;>;"
    :goto_0
    invoke-interface {v3}, Ljava/util/Iterator;->hasNext()Z

    move-result v6

    if-eqz v6, :cond_0

    .line 135
    invoke-interface {v3}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    .line 136
    .local v2, "key":Ljava/lang/String;
    invoke-virtual {v1, v2}, Lorg/json/JSONObject;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v5

    .line 137
    .local v5, "val":Ljava/lang/String;
    invoke-virtual {v4, v2, v5}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;
    :try_end_0
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_0

    .line 142
    .end local v1    # "jsonObj":Lorg/json/JSONObject;
    .end local v2    # "key":Ljava/lang/String;
    .end local v3    # "keyIt":Ljava/util/Iterator;, "Ljava/util/Iterator<Ljava/lang/String;>;"
    .end local v5    # "val":Ljava/lang/String;
    :catch_0
    move-exception v0

    .line 144
    .local v0, "e":Ljava/lang/Exception;
    new-instance v6, Ljava/lang/RuntimeException;

    new-instance v7, Ljava/lang/StringBuilder;

    const-string v8, "Couldn\'t parse json:"

    invoke-direct {v7, v8}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v7, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v7

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-direct {v6, v7, v0}, Ljava/lang/RuntimeException;-><init>(Ljava/lang/String;Ljava/lang/Throwable;)V

    throw v6

    .line 140
    .end local v0    # "e":Ljava/lang/Exception;
    .restart local v1    # "jsonObj":Lorg/json/JSONObject;
    .restart local v3    # "keyIt":Ljava/util/Iterator;, "Ljava/util/Iterator<Ljava/lang/String;>;"
    :cond_0
    return-object v4
.end method

.method private ResetPlaybackFrameRate()V
    .locals 2

    .prologue
    .line 440
    const/4 v0, 0x0

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_DisplayRate_FrameRate:F

    .line 441
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_DisplayRate_NumberFrames:J

    .line 443
    invoke-static {}, Ljava/lang/System;->nanoTime()J

    move-result-wide v0

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_DisplayRate_LastSystemTimeMS:J

    .line 444
    return-void
.end method

.method private UpdateGetDuration()V
    .locals 4

    .prologue
    .line 644
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_0

    .line 646
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->getDuration()I

    move-result v0

    int-to-long v0, v0

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_DurationMs:J

    .line 648
    :cond_0
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "Video duration is: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-wide v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_DurationMs:J

    invoke-virtual {v0, v2, v3}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, "ms"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 649
    return-void
.end method

.method private setMediaPlayerDataSourceFromZip(Ljava/lang/String;Ljava/lang/String;)V
    .locals 9
    .param p1, "zipFileName"    # Ljava/lang/String;
    .param p2, "fileNameInZip"    # Ljava/lang/String;
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 601
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-nez v0, :cond_0

    .line 633
    :goto_0
    return-void

    .line 606
    :cond_0
    new-instance v8, Lcom/android/vending/expansion/zipfile/ZipResourceFile;

    invoke-direct {v8, p1}, Lcom/android/vending/expansion/zipfile/ZipResourceFile;-><init>(Ljava/lang/String;)V

    .line 607
    .local v8, "zip":Lcom/android/vending/expansion/zipfile/ZipResourceFile;
    new-instance v7, Ljava/io/FileInputStream;

    invoke-direct {v7, p1}, Ljava/io/FileInputStream;-><init>(Ljava/lang/String;)V

    .line 610
    .local v7, "fis":Ljava/io/FileInputStream;
    :try_start_0
    invoke-virtual {v7}, Ljava/io/FileInputStream;->getFD()Ljava/io/FileDescriptor;

    move-result-object v1

    .line 612
    .local v1, "zipfd":Ljava/io/FileDescriptor;
    invoke-static {v8, p2}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->zipFindFile(Lcom/android/vending/expansion/zipfile/ZipResourceFile;Ljava/lang/String;)Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;

    move-result-object v6

    .line 613
    .local v6, "entry":Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    iget-wide v2, v6, Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;->mOffset:J

    iget-wide v4, v6, Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;->mUncompressedLength:J

    invoke-virtual/range {v0 .. v5}, Landroid/media/MediaPlayer;->setDataSource(Ljava/io/FileDescriptor;JJ)V

    .line 615
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v2, 0xf

    if-le v0, v2, :cond_1

    .line 617
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    if-eqz v0, :cond_1

    .line 621
    :try_start_1
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    iget-wide v2, v6, Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;->mOffset:J

    iget-wide v4, v6, Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;->mUncompressedLength:J

    invoke-virtual/range {v0 .. v5}, Landroid/media/MediaExtractor;->setDataSource(Ljava/io/FileDescriptor;JJ)V
    :try_end_1
    .catch Ljava/io/IOException; {:try_start_1 .. :try_end_1} :catch_0
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 632
    :cond_1
    :goto_1
    invoke-virtual {v7}, Ljava/io/FileInputStream;->close()V

    goto :goto_0

    .line 624
    :catch_0
    move-exception v0

    :try_start_2
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual {v0}, Landroid/media/MediaExtractor;->release()V

    .line 625
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_0

    goto :goto_1

    .line 632
    .end local v1    # "zipfd":Ljava/io/FileDescriptor;
    .end local v6    # "entry":Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;
    :catchall_0
    move-exception v0

    invoke-virtual {v7}, Ljava/io/FileInputStream;->close()V

    throw v0
.end method

.method private static zipFindFile(Lcom/android/vending/expansion/zipfile/ZipResourceFile;Ljava/lang/String;)Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;
    .locals 6
    .param p0, "zip"    # Lcom/android/vending/expansion/zipfile/ZipResourceFile;
    .param p1, "fileNameInZip"    # Ljava/lang/String;

    .prologue
    const/4 v2, 0x0

    .line 588
    invoke-virtual {p0}, Lcom/android/vending/expansion/zipfile/ZipResourceFile;->getAllEntries()[Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;

    move-result-object v3

    array-length v4, v3

    move v1, v2

    :goto_0
    if-ge v1, v4, :cond_1

    aget-object v0, v3, v1

    .line 590
    .local v0, "entry":Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;
    iget-object v5, v0, Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;->mFileName:Ljava/lang/String;

    invoke-virtual {v5, p1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v5

    if-eqz v5, :cond_0

    .line 592
    return-object v0

    .line 588
    :cond_0
    add-int/lit8 v1, v1, 0x1

    goto :goto_0

    .line 595
    .end local v0    # "entry":Lcom/android/vending/expansion/zipfile/ZipResourceFile$ZipEntryRO;
    :cond_1
    new-instance v1, Ljava/lang/RuntimeException;

    const-string v3, "File \"%s\"not found in zip"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    aput-object p1, v4, v2

    invoke-static {v3, v4}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    invoke-direct {v1, v2}, Ljava/lang/RuntimeException;-><init>(Ljava/lang/String;)V

    throw v1
.end method


# virtual methods
.method protected BindSurfaceToPlayer()V
    .locals 2

    .prologue
    .line 577
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v1, :cond_0

    .line 580
    new-instance v0, Landroid/view/Surface;

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-direct {v0, v1}, Landroid/view/Surface;-><init>(Landroid/graphics/SurfaceTexture;)V

    .line 581
    .local v0, "surface":Landroid/view/Surface;
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v1, v0}, Landroid/media/MediaPlayer;->setSurface(Landroid/view/Surface;)V

    .line 582
    invoke-virtual {v0}, Landroid/view/Surface;->release()V

    .line 584
    .end local v0    # "surface":Landroid/view/Surface;
    :cond_0
    return-void
.end method

.method public CanPlay()Z
    .locals 2

    .prologue
    .line 120
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x6

    if-eq v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x7

    if-eq v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x5

    if-eq v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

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
    .locals 3

    .prologue
    const/4 v2, 0x0

    .line 56
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x3

    if-lt v0, v1, :cond_0

    .line 58
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->_pause()V

    .line 61
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->_stop()V

    .line 68
    :cond_0
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0xf

    if-le v0, v1, :cond_1

    .line 70
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    if-eqz v0, :cond_1

    .line 72
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual {v0}, Landroid/media/MediaExtractor;->release()V

    .line 73
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    .line 77
    :cond_1
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;

    .line 79
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_2

    .line 82
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->reset()V

    .line 84
    :cond_2
    return-void
.end method

.method protected DeinitializeVideoPlayer()V
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 88
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_0

    .line 90
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0, v1}, Landroid/media/MediaPlayer;->setSurface(Landroid/view/Surface;)V

    .line 91
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->stop()V

    .line 92
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->reset()V

    .line 93
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->release()V

    .line 94
    iput-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    .line 96
    :cond_0
    return-void
.end method

.method public GetBufferingProgressPercent()F
    .locals 1

    .prologue
    .line 879
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_fBufferingProgressPercent:F

    return v0
.end method

.method public GetCurrentTimeMs()J
    .locals 6

    .prologue
    .line 372
    const-wide/16 v0, 0x0

    .line 374
    .local v0, "result":J
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v2, :cond_0

    .line 376
    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v3, 0x3

    if-lt v2, v3, :cond_0

    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/16 v3, 0x8

    if-gt v2, v3, :cond_0

    .line 378
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v2}, Landroid/media/MediaPlayer;->getCurrentPosition()I

    move-result v2

    int-to-long v0, v2

    .line 381
    iget-wide v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_DurationMs:J

    cmp-long v2, v0, v2

    if-lez v2, :cond_0

    iget-wide v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_DurationMs:J

    const-wide/16 v4, 0x0

    cmp-long v2, v2, v4

    if-lez v2, :cond_0

    .line 383
    iget-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_DurationMs:J

    .line 388
    :cond_0
    return-wide v0
.end method

.method protected InitialisePlayer(ZI)Z
    .locals 1
    .param p1, "enableAudio360"    # Z
    .param p2, "audio360Channels"    # I

    .prologue
    .line 49
    new-instance v0, Landroid/media/MediaPlayer;

    invoke-direct {v0}, Landroid/media/MediaPlayer;-><init>()V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    .line 50
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;

    .line 51
    const/4 v0, 0x1

    return v0
.end method

.method public IsFinished()Z
    .locals 2

    .prologue
    .line 115
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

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
    .line 105
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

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
    .line 100
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x5

    if-ne v0, v1, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public IsSeeking()Z
    .locals 2

    .prologue
    .line 110
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x2

    if-eq v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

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
    .locals 22
    .param p1, "filePath"    # Ljava/lang/String;
    .param p2, "fileOffset"    # J
    .param p4, "httpHeaderJson"    # Ljava/lang/String;

    .prologue
    .line 168
    const/4 v12, 0x0

    .line 170
    .local v12, "bReturn":Z
    const/4 v4, 0x0

    move-object/from16 v0, p0

    iput-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;

    .line 172
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v4, :cond_2

    .line 174
    const/4 v11, 0x1

    .line 179
    .local v11, "bFileGood":Z
    :try_start_0
    invoke-virtual/range {p1 .. p1}, Ljava/lang/String;->toLowerCase()Ljava/lang/String;

    move-result-object v4

    const-string v6, "http://"

    invoke-virtual {v4, v6}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v4

    if-nez v4, :cond_0

    .line 180
    invoke-virtual/range {p1 .. p1}, Ljava/lang/String;->toLowerCase()Ljava/lang/String;

    move-result-object v4

    const-string v6, "https://"

    invoke-virtual {v4, v6}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v4

    if-nez v4, :cond_0

    .line 181
    invoke-virtual/range {p1 .. p1}, Ljava/lang/String;->toLowerCase()Ljava/lang/String;

    move-result-object v4

    const-string v6, "rtsp://"

    invoke-virtual {v4, v6}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v4

    if-eqz v4, :cond_4

    .line 184
    :cond_0
    invoke-static/range {p1 .. p1}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v19

    .line 187
    .local v19, "uri":Landroid/net/Uri;
    if-eqz p4, :cond_3

    invoke-virtual/range {p4 .. p4}, Ljava/lang/String;->isEmpty()Z

    move-result v4

    if-nez v4, :cond_3

    .line 190
    invoke-static/range {p4 .. p4}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->GetJsonAsMap(Ljava/lang/String;)Ljava/util/Map;

    move-result-object v15

    .line 191
    .local v15, "httpHeaderMap":Ljava/util/Map;, "Ljava/util/Map<Ljava/lang/String;Ljava/lang/String;>;"
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    move-object/from16 v0, p0

    iget-object v6, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_Context:Landroid/content/Context;

    move-object/from16 v0, v19

    invoke-virtual {v4, v6, v0, v15}, Landroid/media/MediaPlayer;->setDataSource(Landroid/content/Context;Landroid/net/Uri;Ljava/util/Map;)V

    .line 198
    .end local v15    # "httpHeaderMap":Ljava/util/Map;, "Ljava/util/Map<Ljava/lang/String;Ljava/lang/String;>;"
    :goto_0
    const/4 v4, 0x1

    move-object/from16 v0, p0

    iput-boolean v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bIsStream:Z
    :try_end_0
    .catch Ljava/io/IOException; {:try_start_0 .. :try_end_0} :catch_0

    .line 328
    .end local v19    # "uri":Landroid/net/Uri;
    :cond_1
    :goto_1
    if-eqz v11, :cond_7

    .line 330
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    move-object/from16 v0, p0

    invoke-virtual {v4, v0}, Landroid/media/MediaPlayer;->setOnPreparedListener(Landroid/media/MediaPlayer$OnPreparedListener;)V

    .line 331
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    move-object/from16 v0, p0

    invoke-virtual {v4, v0}, Landroid/media/MediaPlayer;->setOnVideoSizeChangedListener(Landroid/media/MediaPlayer$OnVideoSizeChangedListener;)V

    .line 332
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    move-object/from16 v0, p0

    invoke-virtual {v4, v0}, Landroid/media/MediaPlayer;->setOnErrorListener(Landroid/media/MediaPlayer$OnErrorListener;)V

    .line 333
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    move-object/from16 v0, p0

    invoke-virtual {v4, v0}, Landroid/media/MediaPlayer;->setOnCompletionListener(Landroid/media/MediaPlayer$OnCompletionListener;)V

    .line 334
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    move-object/from16 v0, p0

    invoke-virtual {v4, v0}, Landroid/media/MediaPlayer;->setOnBufferingUpdateListener(Landroid/media/MediaPlayer$OnBufferingUpdateListener;)V

    .line 335
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    move-object/from16 v0, p0

    invoke-virtual {v4, v0}, Landroid/media/MediaPlayer;->setOnInfoListener(Landroid/media/MediaPlayer$OnInfoListener;)V

    .line 336
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    move-object/from16 v0, p0

    iget-boolean v6, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bLooping:Z

    invoke-virtual {v4, v6}, Landroid/media/MediaPlayer;->setLooping(Z)V

    .line 342
    const/4 v4, 0x2

    move-object/from16 v0, p0

    iput v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    .line 343
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v4}, Landroid/media/MediaPlayer;->prepareAsync()V

    .line 350
    :goto_2
    move v12, v11

    .line 353
    .end local v11    # "bFileGood":Z
    :cond_2
    return v12

    .line 195
    .restart local v11    # "bFileGood":Z
    .restart local v19    # "uri":Landroid/net/Uri;
    :cond_3
    :try_start_1
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    move-object/from16 v0, p0

    iget-object v6, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_Context:Landroid/content/Context;

    move-object/from16 v0, v19

    invoke-virtual {v4, v6, v0}, Landroid/media/MediaPlayer;->setDataSource(Landroid/content/Context;Landroid/net/Uri;)V
    :try_end_1
    .catch Ljava/io/IOException; {:try_start_1 .. :try_end_1} :catch_0

    goto :goto_0

    .line 322
    .end local v19    # "uri":Landroid/net/Uri;
    :catch_0
    move-exception v13

    .line 324
    .local v13, "e":Ljava/io/IOException;
    new-instance v4, Ljava/lang/StringBuilder;

    const-string v6, "Failed to open video file: "

    invoke-direct {v4, v6}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v4, v13}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    .line 325
    const/4 v11, 0x0

    goto :goto_1

    .line 204
    .end local v13    # "e":Ljava/io/IOException;
    :cond_4
    :try_start_2
    const-string v18, ".obb!/"

    .line 205
    .local v18, "lookFor":Ljava/lang/String;
    move-object/from16 v0, p1

    move-object/from16 v1, v18

    invoke-virtual {v0, v1}, Ljava/lang/String;->lastIndexOf(Ljava/lang/String;)I

    move-result v16

    .line 206
    .local v16, "iIndexIntoString":I
    if-ltz v16, :cond_5

    .line 208
    const/16 v4, 0xb

    invoke-virtual/range {v18 .. v18}, Ljava/lang/String;->length()I

    move-result v6

    add-int v6, v6, v16

    add-int/lit8 v6, v6, -0x2

    move-object/from16 v0, p1

    invoke-virtual {v0, v4, v6}, Ljava/lang/String;->substring(II)Ljava/lang/String;

    move-result-object v21

    .line 209
    .local v21, "zipPathName":Ljava/lang/String;
    invoke-virtual/range {v18 .. v18}, Ljava/lang/String;->length()I

    move-result v4

    add-int v4, v4, v16

    move-object/from16 v0, p1

    invoke-virtual {v0, v4}, Ljava/lang/String;->substring(I)Ljava/lang/String;

    move-result-object v20

    .line 214
    .local v20, "zipFileName":Ljava/lang/String;
    move-object/from16 v0, p0

    move-object/from16 v1, v21

    move-object/from16 v2, v20

    invoke-direct {v0, v1, v2}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->setMediaPlayerDataSourceFromZip(Ljava/lang/String;Ljava/lang/String;)V
    :try_end_2
    .catch Ljava/io/IOException; {:try_start_2 .. :try_end_2} :catch_1

    goto/16 :goto_1

    .end local v16    # "iIndexIntoString":I
    .end local v18    # "lookFor":Ljava/lang/String;
    .end local v20    # "zipFileName":Ljava/lang/String;
    .end local v21    # "zipPathName":Ljava/lang/String;
    :catch_1
    move-exception v4

    .line 228
    :try_start_3
    const-string v4, "/assets/"

    move-object/from16 v0, p1

    invoke-virtual {v0, v4}, Ljava/lang/String;->lastIndexOf(Ljava/lang/String;)I

    move-result v4

    add-int/lit8 v4, v4, 0x8

    move-object/from16 v0, p1

    invoke-virtual {v0, v4}, Ljava/lang/String;->substring(I)Ljava/lang/String;

    move-result-object v14

    .line 229
    .local v14, "fileName":Ljava/lang/String;
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_Context:Landroid/content/Context;

    invoke-virtual {v4}, Landroid/content/Context;->getAssets()Landroid/content/res/AssetManager;

    move-result-object v4

    invoke-virtual {v4, v14}, Landroid/content/res/AssetManager;->openFd(Ljava/lang/String;)Landroid/content/res/AssetFileDescriptor;

    move-result-object v10

    .line 230
    .local v10, "assetFileDesc":Landroid/content/res/AssetFileDescriptor;
    if-eqz v10, :cond_1

    .line 233
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v10}, Landroid/content/res/AssetFileDescriptor;->getFileDescriptor()Ljava/io/FileDescriptor;

    move-result-object v5

    invoke-virtual {v10}, Landroid/content/res/AssetFileDescriptor;->getStartOffset()J

    move-result-wide v6

    add-long v6, v6, p2

    invoke-virtual {v10}, Landroid/content/res/AssetFileDescriptor;->getLength()J

    move-result-wide v8

    sub-long v8, v8, p2

    invoke-virtual/range {v4 .. v9}, Landroid/media/MediaPlayer;->setDataSource(Ljava/io/FileDescriptor;JJ)V

    .line 235
    sget v4, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v6, 0xf

    if-le v4, v6, :cond_1

    .line 237
    new-instance v4, Landroid/media/MediaExtractor;

    invoke-direct {v4}, Landroid/media/MediaExtractor;-><init>()V

    move-object/from16 v0, p0

    iput-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_3
    .catch Ljava/io/IOException; {:try_start_3 .. :try_end_3} :catch_3

    .line 240
    :try_start_4
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual {v10}, Landroid/content/res/AssetFileDescriptor;->getFileDescriptor()Ljava/io/FileDescriptor;

    move-result-object v5

    invoke-virtual {v10}, Landroid/content/res/AssetFileDescriptor;->getStartOffset()J

    move-result-wide v6

    add-long v6, v6, p2

    invoke-virtual {v10}, Landroid/content/res/AssetFileDescriptor;->getLength()J

    move-result-wide v8

    sub-long v8, v8, p2

    invoke-virtual/range {v4 .. v9}, Landroid/media/MediaExtractor;->setDataSource(Ljava/io/FileDescriptor;JJ)V
    :try_end_4
    .catch Ljava/io/IOException; {:try_start_4 .. :try_end_4} :catch_2

    goto/16 :goto_1

    .line 243
    :catch_2
    move-exception v4

    :try_start_5
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual {v4}, Landroid/media/MediaExtractor;->release()V

    .line 244
    const/4 v4, 0x0

    move-object/from16 v0, p0

    iput-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_5
    .catch Ljava/io/IOException; {:try_start_5 .. :try_end_5} :catch_3

    goto/16 :goto_1

    .end local v10    # "assetFileDesc":Landroid/content/res/AssetFileDescriptor;
    .end local v14    # "fileName":Ljava/lang/String;
    :catch_3
    move-exception v4

    .line 255
    const-wide/16 v6, 0x0

    cmp-long v4, p2, v6

    if-nez v4, :cond_6

    .line 258
    :try_start_6
    new-instance v4, Ljava/io/FileInputStream;

    move-object/from16 v0, p1

    invoke-direct {v4, v0}, Ljava/io/FileInputStream;-><init>(Ljava/lang/String;)V

    .line 259
    invoke-virtual {v4}, Ljava/io/FileInputStream;->getFD()Ljava/io/FileDescriptor;

    move-result-object v5

    .line 261
    .local v5, "fileDescriptor":Ljava/io/FileDescriptor;
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v4, v5}, Landroid/media/MediaPlayer;->setDataSource(Ljava/io/FileDescriptor;)V

    .line 263
    sget v4, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v6, 0xf

    if-le v4, v6, :cond_1

    .line 265
    new-instance v4, Landroid/media/MediaExtractor;

    invoke-direct {v4}, Landroid/media/MediaExtractor;-><init>()V

    move-object/from16 v0, p0

    iput-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_6
    .catch Ljava/io/IOException; {:try_start_6 .. :try_end_6} :catch_5

    .line 268
    :try_start_7
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual {v4, v5}, Landroid/media/MediaExtractor;->setDataSource(Ljava/io/FileDescriptor;)V
    :try_end_7
    .catch Ljava/io/IOException; {:try_start_7 .. :try_end_7} :catch_4

    goto/16 :goto_1

    .line 271
    :catch_4
    move-exception v4

    :try_start_8
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual {v4}, Landroid/media/MediaExtractor;->release()V

    .line 272
    const/4 v4, 0x0

    move-object/from16 v0, p0

    iput-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_8
    .catch Ljava/io/IOException; {:try_start_8 .. :try_end_8} :catch_5

    goto/16 :goto_1

    .line 302
    .end local v5    # "fileDescriptor":Ljava/io/FileDescriptor;
    :catch_5
    move-exception v4

    :try_start_9
    new-instance v4, Ljava/lang/StringBuilder;

    const-string v6, "file://"

    invoke-direct {v4, v6}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    move-object/from16 v0, p1

    invoke-virtual {v4, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v4

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v4

    invoke-static {v4}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v19

    .line 303
    .restart local v19    # "uri":Landroid/net/Uri;
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    move-object/from16 v0, p0

    iget-object v6, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_Context:Landroid/content/Context;

    move-object/from16 v0, v19

    invoke-virtual {v4, v6, v0}, Landroid/media/MediaPlayer;->setDataSource(Landroid/content/Context;Landroid/net/Uri;)V

    .line 305
    sget v4, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v6, 0xf

    if-le v4, v6, :cond_1

    .line 307
    new-instance v4, Landroid/media/MediaExtractor;

    invoke-direct {v4}, Landroid/media/MediaExtractor;-><init>()V

    move-object/from16 v0, p0

    iput-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_9
    .catch Ljava/io/IOException; {:try_start_9 .. :try_end_9} :catch_0

    .line 310
    :try_start_a
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    move-object/from16 v0, p0

    iget-object v6, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_Context:Landroid/content/Context;

    const/4 v7, 0x0

    move-object/from16 v0, v19

    invoke-virtual {v4, v6, v0, v7}, Landroid/media/MediaExtractor;->setDataSource(Landroid/content/Context;Landroid/net/Uri;Ljava/util/Map;)V
    :try_end_a
    .catch Ljava/io/IOException; {:try_start_a .. :try_end_a} :catch_6

    goto/16 :goto_1

    .line 313
    :catch_6
    move-exception v4

    :try_start_b
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual {v4}, Landroid/media/MediaExtractor;->release()V

    .line 314
    const/4 v4, 0x0

    move-object/from16 v0, p0

    iput-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_b
    .catch Ljava/io/IOException; {:try_start_b .. :try_end_b} :catch_0

    goto/16 :goto_1

    .line 218
    .end local v19    # "uri":Landroid/net/Uri;
    .restart local v16    # "iIndexIntoString":I
    .restart local v18    # "lookFor":Ljava/lang/String;
    :cond_5
    :try_start_c
    new-instance v4, Ljava/io/IOException;

    const-string v6, "Not an obb file"

    invoke-direct {v4, v6}, Ljava/io/IOException;-><init>(Ljava/lang/String;)V

    throw v4
    :try_end_c
    .catch Ljava/io/IOException; {:try_start_c .. :try_end_c} :catch_1

    .line 278
    .end local v16    # "iIndexIntoString":I
    .end local v18    # "lookFor":Ljava/lang/String;
    :cond_6
    :try_start_d
    new-instance v17, Ljava/io/FileInputStream;

    move-object/from16 v0, v17

    move-object/from16 v1, p1

    invoke-direct {v0, v1}, Ljava/io/FileInputStream;-><init>(Ljava/lang/String;)V

    .line 279
    .local v17, "inputStream":Ljava/io/FileInputStream;
    invoke-virtual/range {v17 .. v17}, Ljava/io/FileInputStream;->getFD()Ljava/io/FileDescriptor;

    move-result-object v5

    .line 281
    .restart local v5    # "fileDescriptor":Ljava/io/FileDescriptor;
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual/range {v17 .. v17}, Ljava/io/FileInputStream;->getChannel()Ljava/nio/channels/FileChannel;

    move-result-object v6

    invoke-virtual {v6}, Ljava/nio/channels/FileChannel;->size()J

    move-result-wide v6

    sub-long v8, v6, p2

    move-wide/from16 v6, p2

    invoke-virtual/range {v4 .. v9}, Landroid/media/MediaPlayer;->setDataSource(Ljava/io/FileDescriptor;JJ)V

    .line 283
    sget v4, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v6, 0xf

    if-le v4, v6, :cond_1

    .line 285
    new-instance v4, Landroid/media/MediaExtractor;

    invoke-direct {v4}, Landroid/media/MediaExtractor;-><init>()V

    move-object/from16 v0, p0

    iput-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_d
    .catch Ljava/io/IOException; {:try_start_d .. :try_end_d} :catch_5

    .line 288
    :try_start_e
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual/range {v17 .. v17}, Ljava/io/FileInputStream;->getChannel()Ljava/nio/channels/FileChannel;

    move-result-object v6

    invoke-virtual {v6}, Ljava/nio/channels/FileChannel;->size()J

    move-result-wide v6

    sub-long v8, v6, p2

    move-wide/from16 v6, p2

    invoke-virtual/range {v4 .. v9}, Landroid/media/MediaExtractor;->setDataSource(Ljava/io/FileDescriptor;JJ)V
    :try_end_e
    .catch Ljava/io/IOException; {:try_start_e .. :try_end_e} :catch_7

    goto/16 :goto_1

    .line 291
    :catch_7
    move-exception v4

    :try_start_f
    move-object/from16 v0, p0

    iget-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual {v4}, Landroid/media/MediaExtractor;->release()V

    .line 292
    const/4 v4, 0x0

    move-object/from16 v0, p0

    iput-object v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_f
    .catch Ljava/io/IOException; {:try_start_f .. :try_end_f} :catch_5

    goto/16 :goto_1

    .line 347
    .end local v5    # "fileDescriptor":Ljava/io/FileDescriptor;
    .end local v17    # "inputStream":Ljava/io/FileInputStream;
    :cond_7
    const/16 v4, 0x64

    move-object/from16 v0, p0

    iput v4, v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iLastError:I

    goto/16 :goto_2
.end method

.method public SetAudioTrack(I)V
    .locals 8
    .param p1, "iTrackIndex"    # I

    .prologue
    .line 410
    sget v3, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v4, 0xf

    if-le v3, v4, :cond_0

    .line 412
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v3, :cond_0

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iNumberAudioTracks:I

    if-ge p1, v3, :cond_0

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iCurrentAudioTrackIndex:I

    if-eq p1, v3, :cond_0

    .line 416
    const/4 v0, 0x0

    .line 417
    .local v0, "iAudioTrack":I
    const/4 v1, 0x0

    .line 418
    .local v1, "iTrack":I
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;

    array-length v5, v4

    const/4 v3, 0x0

    :goto_0
    if-ge v3, v5, :cond_0

    aget-object v2, v4, v3

    .line 420
    .local v2, "info":Landroid/media/MediaPlayer$TrackInfo;
    if-eqz v2, :cond_2

    invoke-virtual {v2}, Landroid/media/MediaPlayer$TrackInfo;->getTrackType()I

    move-result v6

    const/4 v7, 0x2

    if-ne v6, v7, :cond_2

    .line 422
    if-ne v0, p1, :cond_1

    .line 424
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v3, v1}, Landroid/media/MediaPlayer;->selectTrack(I)V

    .line 426
    iput p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iCurrentAudioTrackIndex:I

    .line 436
    .end local v0    # "iAudioTrack":I
    .end local v1    # "iTrack":I
    .end local v2    # "info":Landroid/media/MediaPlayer$TrackInfo;
    :cond_0
    return-void

    .line 430
    .restart local v0    # "iAudioTrack":I
    .restart local v1    # "iTrack":I
    .restart local v2    # "info":Landroid/media/MediaPlayer$TrackInfo;
    :cond_1
    add-int/lit8 v0, v0, 0x1

    .line 432
    :cond_2
    add-int/lit8 v1, v1, 0x1

    .line 418
    add-int/lit8 v3, v3, 0x1

    goto :goto_0
.end method

.method public SetFocusEnabled(Z)V
    .locals 0
    .param p1, "enabled"    # Z

    .prologue
    .line 164
    return-void
.end method

.method public SetFocusProps(FF)V
    .locals 0
    .param p1, "offFocusLevel"    # F
    .param p2, "widthDegrees"    # F

    .prologue
    .line 158
    return-void
.end method

.method public SetFocusRotation(FFFF)V
    .locals 0
    .param p1, "x"    # F
    .param p2, "y"    # F
    .param p3, "z"    # F
    .param p4, "w"    # F

    .prologue
    .line 155
    return-void
.end method

.method public SetHeadRotation(FFFF)V
    .locals 0
    .param p1, "x"    # F
    .param p2, "y"    # F
    .param p3, "z"    # F
    .param p4, "w"    # F

    .prologue
    .line 152
    return-void
.end method

.method public SetLooping(Z)V
    .locals 2
    .param p1, "bLooping"    # Z

    .prologue
    .line 358
    iput-boolean p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bLooping:Z

    .line 360
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x3

    if-lt v0, v1, :cond_0

    .line 362
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->UpdateLooping()V

    .line 368
    :goto_0
    return-void

    .line 366
    :cond_0
    sget v0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->VideoCommand_SetLooping:I

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->AddVideoCommandInt(II)V

    goto :goto_0
.end method

.method public SetPlaybackRate(F)V
    .locals 3
    .param p1, "fRate"    # F

    .prologue
    .line 393
    sget v1, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v2, 0x16

    if-le v1, v2, :cond_1

    .line 395
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v1, :cond_1

    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v2, 0x3

    if-lt v1, v2, :cond_1

    .line 397
    new-instance v0, Landroid/media/PlaybackParams;

    invoke-direct {v0}, Landroid/media/PlaybackParams;-><init>()V

    .line 399
    .local v0, "playbackParams":Landroid/media/PlaybackParams;
    const v1, 0x3c23d70a    # 0.01f

    cmpg-float v1, p1, v1

    if-gez v1, :cond_0

    const p1, 0x3c23d70a    # 0.01f

    .line 401
    :cond_0
    invoke-virtual {v0, p1}, Landroid/media/PlaybackParams;->setSpeed(F)Landroid/media/PlaybackParams;

    .line 402
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v1, v0}, Landroid/media/MediaPlayer;->setPlaybackParams(Landroid/media/PlaybackParams;)V

    .line 403
    iput p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_fPlaybackRate:F

    .line 406
    .end local v0    # "playbackParams":Landroid/media/PlaybackParams;
    :cond_1
    return-void
.end method

.method public SetPositionTrackingEnabled(Z)V
    .locals 0
    .param p1, "enabled"    # Z

    .prologue
    .line 161
    return-void
.end method

.method protected UpdateAudioVolumes()V
    .locals 7

    .prologue
    const/4 v6, 0x0

    const/high16 v5, 0x3f800000    # 1.0f

    .line 527
    const/4 v1, 0x0

    .line 528
    .local v1, "leftVolume":F
    const/4 v3, 0x0

    .line 530
    .local v3, "rightVolume":F
    iget-boolean v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_AudioMuted:Z

    if-nez v4, :cond_1

    .line 544
    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_AudioPan:F

    sub-float/2addr v4, v5

    invoke-static {v4}, Ljava/lang/Math;->abs(F)F

    move-result v4

    invoke-static {v4, v5}, Ljava/lang/Math;->min(FF)F

    move-result v4

    invoke-static {v4, v6}, Ljava/lang/Math;->max(FF)F

    move-result v0

    .line 545
    .local v0, "leftPan":F
    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_AudioPan:F

    add-float/2addr v4, v5

    invoke-static {v4, v5}, Ljava/lang/Math;->min(FF)F

    move-result v4

    invoke-static {v4, v6}, Ljava/lang/Math;->max(FF)F

    move-result v2

    .line 547
    .local v2, "rightPan":F
    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_AudioVolume:F

    mul-float v1, v4, v0

    .line 548
    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_AudioVolume:F

    mul-float v3, v4, v2

    .line 550
    cmpl-float v4, v1, v5

    if-lez v4, :cond_0

    .line 552
    const/high16 v1, 0x3f800000    # 1.0f

    .line 554
    :cond_0
    cmpl-float v4, v3, v5

    if-lez v4, :cond_1

    .line 556
    const/high16 v3, 0x3f800000    # 1.0f

    .line 560
    .end local v0    # "leftPan":F
    .end local v2    # "rightPan":F
    :cond_1
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v4, :cond_2

    .line 563
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v4, v1, v3}, Landroid/media/MediaPlayer;->setVolume(FF)V

    .line 565
    :cond_2
    return-void
.end method

.method protected UpdateLooping()V
    .locals 2

    .prologue
    .line 569
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_0

    .line 571
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    iget-boolean v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bLooping:Z

    invoke-virtual {v0, v1}, Landroid/media/MediaPlayer;->setLooping(Z)V

    .line 573
    :cond_0
    return-void
.end method

.method protected UpdateVideoMetadata()V
    .locals 0

    .prologue
    .line 908
    return-void
.end method

.method protected _pause()V
    .locals 2

    .prologue
    .line 464
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x4

    if-le v0, v1, :cond_1

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x6

    if-eq v0, v1, :cond_1

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/16 v1, 0x8

    if-eq v0, v1, :cond_1

    .line 466
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_0

    .line 468
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->pause()V

    .line 471
    :cond_0
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->ResetPlaybackFrameRate()V

    .line 473
    const/4 v0, 0x7

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    .line 475
    :cond_1
    return-void
.end method

.method protected _play()V
    .locals 1

    .prologue
    .line 450
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_0

    .line 452
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->start()V

    .line 455
    :cond_0
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->ResetPlaybackFrameRate()V

    .line 457
    const/4 v0, 0x5

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    .line 458
    return-void
.end method

.method protected _seek(I)V
    .locals 4
    .param p1, "timeMs"    # I

    .prologue
    .line 496
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_0

    .line 499
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x1a

    if-lt v0, v1, :cond_1

    .line 501
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    int-to-long v2, p1

    const/4 v1, 0x3

    invoke-virtual {v0, v2, v3, v1}, Landroid/media/MediaPlayer;->seekTo(JI)V

    .line 508
    :cond_0
    :goto_0
    return-void

    .line 505
    :cond_1
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p1}, Landroid/media/MediaPlayer;->seekTo(I)V

    goto :goto_0
.end method

.method protected _seekFast(I)V
    .locals 4
    .param p1, "timeMs"    # I

    .prologue
    .line 512
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_0

    .line 514
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x1a

    if-lt v0, v1, :cond_1

    .line 516
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    int-to-long v2, p1

    const/4 v1, 0x0

    invoke-virtual {v0, v2, v3, v1}, Landroid/media/MediaPlayer;->seekTo(JI)V

    .line 523
    :cond_0
    :goto_0
    return-void

    .line 520
    :cond_1
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p1}, Landroid/media/MediaPlayer;->seekTo(I)V

    goto :goto_0
.end method

.method protected _stop()V
    .locals 2

    .prologue
    .line 481
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x4

    if-le v0, v1, :cond_1

    .line 483
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_0

    .line 485
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->stop()V

    .line 488
    :cond_0
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->ResetPlaybackFrameRate()V

    .line 490
    const/4 v0, 0x6

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    .line 492
    :cond_1
    return-void
.end method

.method public onBufferingUpdate(Landroid/media/MediaPlayer;I)V
    .locals 1
    .param p1, "mp"    # Landroid/media/MediaPlayer;
    .param p2, "percent"    # I

    .prologue
    .line 886
    int-to-float v0, p2

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_fBufferingProgressPercent:F

    .line 887
    return-void
.end method

.method public onCompletion(Landroid/media/MediaPlayer;)V
    .locals 3
    .param p1, "mp"    # Landroid/media/MediaPlayer;

    .prologue
    const/16 v2, 0x8

    .line 867
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bLooping:Z

    if-nez v0, :cond_0

    .line 869
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v1, 0x3

    if-lt v0, v1, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    if-ge v0, v2, :cond_0

    .line 871
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    .line 874
    :cond_0
    return-void
.end method

.method public onError(Landroid/media/MediaPlayer;II)Z
    .locals 3
    .param p1, "mp"    # Landroid/media/MediaPlayer;
    .param p2, "what"    # I
    .param p3, "extra"    # I

    .prologue
    .line 818
    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "onError what("

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, "), extra("

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v2, ")"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 822
    const/4 v0, 0x0

    .line 824
    .local v0, "result":Z
    iget v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    packed-switch v1, :pswitch_data_0

    .line 855
    :goto_0
    :pswitch_0
    return v0

    .line 833
    :pswitch_1
    const/16 v1, 0x64

    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iLastError:I

    .line 834
    const/4 v0, 0x1

    .line 836
    goto :goto_0

    .line 841
    :pswitch_2
    const/16 v1, 0xc8

    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iLastError:I

    .line 842
    const/4 v0, 0x1

    goto :goto_0

    .line 824
    nop

    :pswitch_data_0
    .packed-switch 0x0
        :pswitch_0
        :pswitch_1
        :pswitch_1
        :pswitch_0
        :pswitch_1
        :pswitch_2
    .end packed-switch
.end method

.method public onInfo(Landroid/media/MediaPlayer;II)Z
    .locals 2
    .param p1, "mp"    # Landroid/media/MediaPlayer;
    .param p2, "what"    # I
    .param p3, "extra"    # I

    .prologue
    const/4 v1, 0x0

    .line 893
    packed-switch p2, :pswitch_data_0

    .line 902
    :goto_0
    return v1

    .line 896
    :pswitch_0
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bIsBuffering:Z

    goto :goto_0

    .line 899
    :pswitch_1
    iput-boolean v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bIsBuffering:Z

    goto :goto_0

    .line 893
    :pswitch_data_0
    .packed-switch 0x2bd
        :pswitch_0
        :pswitch_1
    .end packed-switch
.end method

.method public onPrepared(Landroid/media/MediaPlayer;)V
    .locals 12
    .param p1, "mp"    # Landroid/media/MediaPlayer;

    .prologue
    const/16 v11, 0xf

    const/4 v10, 0x0

    const/4 v4, 0x0

    const/4 v9, 0x1

    .line 656
    const/4 v3, 0x3

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    .line 659
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->UpdateGetDuration()V

    .line 662
    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bIsStream:Z

    if-eqz v3, :cond_0

    .line 664
    iput v9, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iNumberAudioTracks:I

    .line 669
    :cond_0
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    if-eqz v3, :cond_4

    .line 672
    sget v3, Landroid/os/Build$VERSION;->SDK_INT:I

    if-le v3, v11, :cond_4

    .line 676
    :try_start_0
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaPlayer:Landroid/media/MediaPlayer;

    invoke-virtual {v3}, Landroid/media/MediaPlayer;->getTrackInfo()[Landroid/media/MediaPlayer$TrackInfo;

    move-result-object v3

    iput-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;

    .line 677
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;

    if-eqz v3, :cond_4

    .line 679
    new-instance v3, Ljava/lang/StringBuilder;

    const-string v5, "Source has "

    invoke-direct {v3, v5}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;

    array-length v5, v5

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v3

    const-string v5, " tracks"

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 681
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;

    array-length v3, v3

    if-lez v3, :cond_4

    .line 683
    const/4 v3, 0x0

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iNumberAudioTracks:I

    .line 684
    const/4 v0, 0x0

    .line 685
    .local v0, "iTrack":I
    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_aTrackInfo:[Landroid/media/MediaPlayer$TrackInfo;

    array-length v6, v5

    move v3, v4

    :goto_0
    if-ge v3, v6, :cond_9

    aget-object v1, v5, v3

    .line 687
    .local v1, "info":Landroid/media/MediaPlayer$TrackInfo;
    if-eqz v1, :cond_1

    .line 689
    invoke-virtual {v1}, Landroid/media/MediaPlayer$TrackInfo;->getTrackType()I

    move-result v7

    packed-switch v7, :pswitch_data_0

    .line 741
    :cond_1
    :goto_1
    add-int/lit8 v0, v0, 0x1

    .line 685
    add-int/lit8 v3, v3, 0x1

    goto :goto_0

    .line 693
    :pswitch_0
    const/4 v7, 0x1

    iput-boolean v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bSourceHasVideo:Z

    .line 696
    iget v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_fSourceVideoFrameRate:F

    cmpl-float v7, v7, v10

    if-nez v7, :cond_2

    .line 698
    sget v7, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v8, 0x13

    if-lt v7, v8, :cond_2

    .line 700
    invoke-virtual {v1}, Landroid/media/MediaPlayer$TrackInfo;->getFormat()Landroid/media/MediaFormat;

    move-result-object v2

    .line 701
    .local v2, "mediaFormat":Landroid/media/MediaFormat;
    if-eqz v2, :cond_2

    .line 703
    const-string v7, "frame-rate"

    invoke-virtual {v2, v7}, Landroid/media/MediaFormat;->getInteger(Ljava/lang/String;)I

    move-result v7

    int-to-float v7, v7

    iput v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_fSourceVideoFrameRate:F

    .line 708
    .end local v2    # "mediaFormat":Landroid/media/MediaFormat;
    :cond_2
    sget v7, Landroid/os/Build$VERSION;->SDK_INT:I

    if-le v7, v11, :cond_1

    .line 710
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    if-eqz v7, :cond_1

    .line 712
    iget v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_fSourceVideoFrameRate:F

    cmpl-float v7, v7, v10

    if-nez v7, :cond_3

    .line 714
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual {v7, v0}, Landroid/media/MediaExtractor;->getTrackFormat(I)Landroid/media/MediaFormat;

    move-result-object v2

    .line 716
    .restart local v2    # "mediaFormat":Landroid/media/MediaFormat;
    const-string v7, "frame-rate"

    invoke-virtual {v2, v7}, Landroid/media/MediaFormat;->getInteger(Ljava/lang/String;)I

    move-result v7

    int-to-float v7, v7

    iput v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_fSourceVideoFrameRate:F

    .line 717
    new-instance v7, Ljava/lang/StringBuilder;

    const-string v8, "Source video frame rate: "

    invoke-direct {v7, v8}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v8, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_fSourceVideoFrameRate:F

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    .line 720
    .end local v2    # "mediaFormat":Landroid/media/MediaFormat;
    :cond_3
    iget-object v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;

    invoke-virtual {v7}, Landroid/media/MediaExtractor;->release()V

    .line 721
    const/4 v7, 0x0

    iput-object v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_MediaExtractor:Landroid/media/MediaExtractor;
    :try_end_0
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_1

    .end local v0    # "iTrack":I
    .end local v1    # "info":Landroid/media/MediaPlayer$TrackInfo;
    :catch_0
    move-exception v3

    .line 760
    :cond_4
    :goto_2
    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bIsStream:Z

    if-nez v3, :cond_5

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iNumberAudioTracks:I

    if-gtz v3, :cond_5

    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bVideo_RenderSurfaceCreated:Z

    if-eqz v3, :cond_6

    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bVideo_DestroyRenderSurface:Z

    if-nez v3, :cond_6

    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bVideo_CreateRenderSurface:Z

    if-nez v3, :cond_6

    .line 765
    :cond_5
    iput-boolean v9, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bVideo_AcceptCommands:Z

    .line 766
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v5, 0x5

    if-eq v3, v5, :cond_6

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    const/4 v5, 0x4

    if-eq v3, v5, :cond_6

    .line 769
    const/4 v3, 0x6

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_VideoState:I

    .line 777
    :cond_6
    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bIsStream:Z

    if-eqz v3, :cond_7

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_Width:I

    if-lez v3, :cond_8

    .line 783
    :cond_7
    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bShowPosterFrame:Z

    if-eqz v3, :cond_8

    .line 785
    invoke-virtual {p0, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->_seek(I)V

    .line 788
    :cond_8
    return-void

    .line 728
    .restart local v0    # "iTrack":I
    .restart local v1    # "info":Landroid/media/MediaPlayer$TrackInfo;
    :pswitch_1
    const/4 v7, 0x1

    :try_start_1
    iput-boolean v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bSourceHasTimedText:Z

    goto/16 :goto_1

    .line 732
    :pswitch_2
    const/4 v7, 0x1

    iput-boolean v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bSourceHasSubtitles:Z

    goto/16 :goto_1

    .line 736
    :pswitch_3
    iget v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iNumberAudioTracks:I

    add-int/lit8 v7, v7, 0x1

    iput v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iNumberAudioTracks:I

    goto/16 :goto_1

    .line 743
    .end local v1    # "info":Landroid/media/MediaPlayer$TrackInfo;
    :cond_9
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iNumberAudioTracks:I

    if-lez v3, :cond_a

    .line 745
    const/4 v3, 0x0

    invoke-virtual {p0, v3}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->SetAudioTrack(I)V

    .line 747
    :cond_a
    new-instance v3, Ljava/lang/StringBuilder;

    const-string v5, "Number of audio tracks in source: "

    invoke-direct {v3, v5}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_iNumberAudioTracks:I

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;
    :try_end_1
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_1} :catch_0

    goto :goto_2

    .line 689
    :pswitch_data_0
    .packed-switch 0x1
        :pswitch_0
        :pswitch_3
        :pswitch_1
        :pswitch_2
    .end packed-switch
.end method

.method public onRenderersError(Ljava/lang/Exception;)V
    .locals 2
    .param p1, "e"    # Ljava/lang/Exception;

    .prologue
    .line 639
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "ERROR - onRenderersError: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    .line 640
    return-void
.end method

.method public onVideoSizeChanged(Landroid/media/MediaPlayer;II)V
    .locals 3
    .param p1, "mp"    # Landroid/media/MediaPlayer;
    .param p2, "width"    # I
    .param p3, "height"    # I

    .prologue
    const/4 v2, 0x1

    .line 795
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_Width:I

    if-ne v0, p2, :cond_0

    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_Height:I

    if-eq v0, p3, :cond_1

    .line 797
    :cond_0
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "onVideoSizeChanged : New size: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, " x "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0, p3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    .line 799
    iput p2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_Width:I

    .line 800
    iput p3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_Height:I

    .line 802
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bSourceHasVideo:Z

    .line 804
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bVideo_CreateRenderSurface:Z

    .line 805
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;->m_bVideo_DestroyRenderSurface:Z

    .line 811
    :cond_1
    return-void
.end method
