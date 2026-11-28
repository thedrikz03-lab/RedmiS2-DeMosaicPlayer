.class public Lorg/videolan/libvlc/Media;
.super Lorg/videolan/libvlc/VLCObject;
.source "Media.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lorg/videolan/libvlc/Media$Stats;,
        Lorg/videolan/libvlc/Media$Slave;,
        Lorg/videolan/libvlc/Media$UnknownTrack;,
        Lorg/videolan/libvlc/Media$SubtitleTrack;,
        Lorg/videolan/libvlc/Media$VideoTrack;,
        Lorg/videolan/libvlc/Media$AudioTrack;,
        Lorg/videolan/libvlc/Media$Track;,
        Lorg/videolan/libvlc/Media$ParsedStatus;,
        Lorg/videolan/libvlc/Media$Parse;,
        Lorg/videolan/libvlc/Media$State;,
        Lorg/videolan/libvlc/Media$Meta;,
        Lorg/videolan/libvlc/Media$Type;,
        Lorg/videolan/libvlc/Media$EventListener;,
        Lorg/videolan/libvlc/Media$Event;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lorg/videolan/libvlc/VLCObject",
        "<",
        "Lorg/videolan/libvlc/Media$Event;",
        ">;"
    }
.end annotation


# static fields
.field private static final PARSE_STATUS_INIT:I = 0x0

.field private static final PARSE_STATUS_PARSED:I = 0x2

.field private static final PARSE_STATUS_PARSING:I = 0x1

.field private static final TAG:Ljava/lang/String; = "LibVLC/Media"


# instance fields
.field private mCodecOptionSet:Z

.field private mDuration:J

.field private mFileCachingSet:Z

.field private final mNativeMetas:[Ljava/lang/String;

.field private mNativeTracks:[Lorg/videolan/libvlc/Media$Track;

.field private mNetworkCachingSet:Z

.field private mParseStatus:I

.field private mState:I

.field private mSubItems:Lorg/videolan/libvlc/MediaList;

.field private mType:I

.field private mUri:Landroid/net/Uri;


# direct methods
.method public constructor <init>(Lorg/videolan/libvlc/LibVLC;Landroid/net/Uri;)V
    .locals 4
    .param p1, "libVLC"    # Lorg/videolan/libvlc/LibVLC;
    .param p2, "uri"    # Landroid/net/Uri;

    .prologue
    const/4 v3, -0x1

    const/4 v1, 0x0

    const/4 v2, 0x0

    .line 443
    invoke-direct {p0, p1}, Lorg/videolan/libvlc/VLCObject;-><init>(Lorg/videolan/libvlc/LibVLC;)V

    .line 411
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    .line 412
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    .line 413
    iput v2, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    .line 414
    const/16 v0, 0x19

    new-array v0, v0, [Ljava/lang/String;

    iput-object v0, p0, Lorg/videolan/libvlc/Media;->mNativeMetas:[Ljava/lang/String;

    .line 415
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeTracks:[Lorg/videolan/libvlc/Media$Track;

    .line 416
    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lorg/videolan/libvlc/Media;->mDuration:J

    .line 417
    iput v3, p0, Lorg/videolan/libvlc/Media;->mState:I

    .line 418
    iput v3, p0, Lorg/videolan/libvlc/Media;->mType:I

    .line 419
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mCodecOptionSet:Z

    .line 420
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mFileCachingSet:Z

    .line 421
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mNetworkCachingSet:Z

    .line 444
    invoke-static {p2}, Lorg/videolan/libvlc/util/VLCUtil;->encodeVLCUri(Landroid/net/Uri;)Ljava/lang/String;

    move-result-object v0

    invoke-direct {p0, p1, v0}, Lorg/videolan/libvlc/Media;->nativeNewFromLocation(Lorg/videolan/libvlc/LibVLC;Ljava/lang/String;)V

    .line 445
    iput-object p2, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    .line 446
    return-void
.end method

.method public constructor <init>(Lorg/videolan/libvlc/LibVLC;Ljava/io/FileDescriptor;)V
    .locals 4
    .param p1, "libVLC"    # Lorg/videolan/libvlc/LibVLC;
    .param p2, "fd"    # Ljava/io/FileDescriptor;

    .prologue
    const/4 v3, -0x1

    const/4 v1, 0x0

    const/4 v2, 0x0

    .line 455
    invoke-direct {p0, p1}, Lorg/videolan/libvlc/VLCObject;-><init>(Lorg/videolan/libvlc/LibVLC;)V

    .line 411
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    .line 412
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    .line 413
    iput v2, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    .line 414
    const/16 v0, 0x19

    new-array v0, v0, [Ljava/lang/String;

    iput-object v0, p0, Lorg/videolan/libvlc/Media;->mNativeMetas:[Ljava/lang/String;

    .line 415
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeTracks:[Lorg/videolan/libvlc/Media$Track;

    .line 416
    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lorg/videolan/libvlc/Media;->mDuration:J

    .line 417
    iput v3, p0, Lorg/videolan/libvlc/Media;->mState:I

    .line 418
    iput v3, p0, Lorg/videolan/libvlc/Media;->mType:I

    .line 419
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mCodecOptionSet:Z

    .line 420
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mFileCachingSet:Z

    .line 421
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mNetworkCachingSet:Z

    .line 456
    invoke-direct {p0, p1, p2}, Lorg/videolan/libvlc/Media;->nativeNewFromFd(Lorg/videolan/libvlc/LibVLC;Ljava/io/FileDescriptor;)V

    .line 457
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeGetMrl()Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Lorg/videolan/libvlc/util/VLCUtil;->UriFromMrl(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    .line 458
    return-void
.end method

.method public constructor <init>(Lorg/videolan/libvlc/LibVLC;Ljava/lang/String;)V
    .locals 4
    .param p1, "libVLC"    # Lorg/videolan/libvlc/LibVLC;
    .param p2, "path"    # Ljava/lang/String;

    .prologue
    const/4 v3, -0x1

    const/4 v1, 0x0

    const/4 v2, 0x0

    .line 431
    invoke-direct {p0, p1}, Lorg/videolan/libvlc/VLCObject;-><init>(Lorg/videolan/libvlc/LibVLC;)V

    .line 411
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    .line 412
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    .line 413
    iput v2, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    .line 414
    const/16 v0, 0x19

    new-array v0, v0, [Ljava/lang/String;

    iput-object v0, p0, Lorg/videolan/libvlc/Media;->mNativeMetas:[Ljava/lang/String;

    .line 415
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeTracks:[Lorg/videolan/libvlc/Media$Track;

    .line 416
    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lorg/videolan/libvlc/Media;->mDuration:J

    .line 417
    iput v3, p0, Lorg/videolan/libvlc/Media;->mState:I

    .line 418
    iput v3, p0, Lorg/videolan/libvlc/Media;->mType:I

    .line 419
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mCodecOptionSet:Z

    .line 420
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mFileCachingSet:Z

    .line 421
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mNetworkCachingSet:Z

    .line 432
    invoke-direct {p0, p1, p2}, Lorg/videolan/libvlc/Media;->nativeNewFromPath(Lorg/videolan/libvlc/LibVLC;Ljava/lang/String;)V

    .line 433
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeGetMrl()Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Lorg/videolan/libvlc/util/VLCUtil;->UriFromMrl(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    .line 434
    return-void
.end method

.method protected constructor <init>(Lorg/videolan/libvlc/MediaList;I)V
    .locals 4
    .param p1, "ml"    # Lorg/videolan/libvlc/MediaList;
    .param p2, "index"    # I

    .prologue
    const/4 v3, -0x1

    const/4 v1, 0x0

    const/4 v2, 0x0

    .line 466
    invoke-direct {p0, p1}, Lorg/videolan/libvlc/VLCObject;-><init>(Lorg/videolan/libvlc/VLCObject;)V

    .line 411
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    .line 412
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    .line 413
    iput v2, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    .line 414
    const/16 v0, 0x19

    new-array v0, v0, [Ljava/lang/String;

    iput-object v0, p0, Lorg/videolan/libvlc/Media;->mNativeMetas:[Ljava/lang/String;

    .line 415
    iput-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeTracks:[Lorg/videolan/libvlc/Media$Track;

    .line 416
    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lorg/videolan/libvlc/Media;->mDuration:J

    .line 417
    iput v3, p0, Lorg/videolan/libvlc/Media;->mState:I

    .line 418
    iput v3, p0, Lorg/videolan/libvlc/Media;->mType:I

    .line 419
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mCodecOptionSet:Z

    .line 420
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mFileCachingSet:Z

    .line 421
    iput-boolean v2, p0, Lorg/videolan/libvlc/Media;->mNetworkCachingSet:Z

    .line 467
    if-eqz p1, :cond_0

    invoke-virtual {p1}, Lorg/videolan/libvlc/MediaList;->isReleased()Z

    move-result v0

    if-eqz v0, :cond_1

    .line 468
    :cond_0
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "MediaList is null or released"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 469
    :cond_1
    invoke-virtual {p1}, Lorg/videolan/libvlc/MediaList;->isLocked()Z

    move-result v0

    if-nez v0, :cond_2

    .line 470
    new-instance v0, Ljava/lang/IllegalStateException;

    const-string v1, "MediaList should be locked"

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 471
    :cond_2
    invoke-direct {p0, p1, p2}, Lorg/videolan/libvlc/Media;->nativeNewFromMediaList(Lorg/videolan/libvlc/MediaList;I)V

    .line 472
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeGetMrl()Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Lorg/videolan/libvlc/util/VLCUtil;->UriFromMrl(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v0

    iput-object v0, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    .line 473
    return-void
.end method

.method private static createAudioTrackFromNative(Ljava/lang/String;Ljava/lang/String;IIIILjava/lang/String;Ljava/lang/String;II)Lorg/videolan/libvlc/Media$Track;
    .locals 12
    .param p0, "codec"    # Ljava/lang/String;
    .param p1, "originalCodec"    # Ljava/lang/String;
    .param p2, "id"    # I
    .param p3, "profile"    # I
    .param p4, "level"    # I
    .param p5, "bitrate"    # I
    .param p6, "language"    # Ljava/lang/String;
    .param p7, "description"    # Ljava/lang/String;
    .param p8, "channels"    # I
    .param p9, "rate"    # I

    .prologue
    .line 202
    new-instance v0, Lorg/videolan/libvlc/Media$AudioTrack;

    const/4 v11, 0x0

    move-object v1, p0

    move-object v2, p1

    move v3, p2

    move v4, p3

    move/from16 v5, p4

    move/from16 v6, p5

    move-object/from16 v7, p6

    move-object/from16 v8, p7

    move/from16 v9, p8

    move/from16 v10, p9

    invoke-direct/range {v0 .. v11}, Lorg/videolan/libvlc/Media$AudioTrack;-><init>(Ljava/lang/String;Ljava/lang/String;IIIILjava/lang/String;Ljava/lang/String;IILorg/videolan/libvlc/Media$1;)V

    return-object v0
.end method

.method private static createSlaveFromNative(IILjava/lang/String;)Lorg/videolan/libvlc/Media$Slave;
    .locals 1
    .param p0, "type"    # I
    .param p1, "priority"    # I
    .param p2, "uri"    # Ljava/lang/String;

    .prologue
    .line 336
    new-instance v0, Lorg/videolan/libvlc/Media$Slave;

    invoke-direct {v0, p0, p1, p2}, Lorg/videolan/libvlc/Media$Slave;-><init>(IILjava/lang/String;)V

    return-object v0
.end method

.method private static createStatsFromNative(IFIFIIIIIIIIIIF)Lorg/videolan/libvlc/Media$Stats;
    .locals 16
    .param p0, "readBytes"    # I
    .param p1, "inputBitrate"    # F
    .param p2, "demuxReadBytes"    # I
    .param p3, "demuxBitrates"    # F
    .param p4, "demuxCorrupted"    # I
    .param p5, "demuxDiscontinuity"    # I
    .param p6, "decodedVideo"    # I
    .param p7, "decodedAudio"    # I
    .param p8, "displayedPictures"    # I
    .param p9, "lostPictures"    # I
    .param p10, "playedAbuffers"    # I
    .param p11, "lostAbuffers"    # I
    .param p12, "sentPackets"    # I
    .param p13, "sentBytes"    # I
    .param p14, "sendBitrate"    # F

    .prologue
    .line 400
    new-instance v0, Lorg/videolan/libvlc/Media$Stats;

    move/from16 v1, p0

    move/from16 v2, p1

    move/from16 v3, p2

    move/from16 v4, p3

    move/from16 v5, p4

    move/from16 v6, p5

    move/from16 v7, p6

    move/from16 v8, p7

    move/from16 v9, p8

    move/from16 v10, p9

    move/from16 v11, p10

    move/from16 v12, p11

    move/from16 v13, p12

    move/from16 v14, p13

    move/from16 v15, p14

    invoke-direct/range {v0 .. v15}, Lorg/videolan/libvlc/Media$Stats;-><init>(IFIFIIIIIIIIIIF)V

    return-object v0
.end method

.method private static createSubtitleTrackFromNative(Ljava/lang/String;Ljava/lang/String;IIIILjava/lang/String;Ljava/lang/String;Ljava/lang/String;)Lorg/videolan/libvlc/Media$Track;
    .locals 11
    .param p0, "codec"    # Ljava/lang/String;
    .param p1, "originalCodec"    # Ljava/lang/String;
    .param p2, "id"    # I
    .param p3, "profile"    # I
    .param p4, "level"    # I
    .param p5, "bitrate"    # I
    .param p6, "language"    # Ljava/lang/String;
    .param p7, "description"    # Ljava/lang/String;
    .param p8, "encoding"    # Ljava/lang/String;

    .prologue
    .line 290
    new-instance v0, Lorg/videolan/libvlc/Media$SubtitleTrack;

    const/4 v10, 0x0

    move-object v1, p0

    move-object v2, p1

    move v3, p2

    move v4, p3

    move v5, p4

    move/from16 v6, p5

    move-object/from16 v7, p6

    move-object/from16 v8, p7

    move-object/from16 v9, p8

    invoke-direct/range {v0 .. v10}, Lorg/videolan/libvlc/Media$SubtitleTrack;-><init>(Ljava/lang/String;Ljava/lang/String;IIIILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Lorg/videolan/libvlc/Media$1;)V

    return-object v0
.end method

.method private static createUnknownTrackFromNative(Ljava/lang/String;Ljava/lang/String;IIIILjava/lang/String;Ljava/lang/String;)Lorg/videolan/libvlc/Media$Track;
    .locals 10
    .param p0, "codec"    # Ljava/lang/String;
    .param p1, "originalCodec"    # Ljava/lang/String;
    .param p2, "id"    # I
    .param p3, "profile"    # I
    .param p4, "level"    # I
    .param p5, "bitrate"    # I
    .param p6, "language"    # Ljava/lang/String;
    .param p7, "description"    # Ljava/lang/String;

    .prologue
    .line 308
    new-instance v0, Lorg/videolan/libvlc/Media$UnknownTrack;

    const/4 v9, 0x0

    move-object v1, p0

    move-object v2, p1

    move v3, p2

    move v4, p3

    move v5, p4

    move v6, p5

    move-object/from16 v7, p6

    move-object/from16 v8, p7

    invoke-direct/range {v0 .. v9}, Lorg/videolan/libvlc/Media$UnknownTrack;-><init>(Ljava/lang/String;Ljava/lang/String;IIIILjava/lang/String;Ljava/lang/String;Lorg/videolan/libvlc/Media$1;)V

    return-object v0
.end method

.method private static createVideoTrackFromNative(Ljava/lang/String;Ljava/lang/String;IIIILjava/lang/String;Ljava/lang/String;IIIIIIII)Lorg/videolan/libvlc/Media$Track;
    .locals 18
    .param p0, "codec"    # Ljava/lang/String;
    .param p1, "originalCodec"    # Ljava/lang/String;
    .param p2, "id"    # I
    .param p3, "profile"    # I
    .param p4, "level"    # I
    .param p5, "bitrate"    # I
    .param p6, "language"    # Ljava/lang/String;
    .param p7, "description"    # Ljava/lang/String;
    .param p8, "height"    # I
    .param p9, "width"    # I
    .param p10, "sarNum"    # I
    .param p11, "sarDen"    # I
    .param p12, "frameRateNum"    # I
    .param p13, "frameRateDen"    # I
    .param p14, "orientation"    # I
    .param p15, "projection"    # I

    .prologue
    .line 267
    new-instance v0, Lorg/videolan/libvlc/Media$VideoTrack;

    const/16 v17, 0x0

    move-object/from16 v1, p0

    move-object/from16 v2, p1

    move/from16 v3, p2

    move/from16 v4, p3

    move/from16 v5, p4

    move/from16 v6, p5

    move-object/from16 v7, p6

    move-object/from16 v8, p7

    move/from16 v9, p8

    move/from16 v10, p9

    move/from16 v11, p10

    move/from16 v12, p11

    move/from16 v13, p12

    move/from16 v14, p13

    move/from16 v15, p14

    move/from16 v16, p15

    invoke-direct/range {v0 .. v17}, Lorg/videolan/libvlc/Media$VideoTrack;-><init>(Ljava/lang/String;Ljava/lang/String;IIIILjava/lang/String;Ljava/lang/String;IIIIIIIILorg/videolan/libvlc/Media$1;)V

    return-object v0
.end method

.method private static getMediaCodecModule()Ljava/lang/String;
    .locals 1

    .prologue
    .line 731
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isLolliPopOrLater:Z

    if-eqz v0, :cond_0

    const-string v0, "mediacodec_ndk"

    :goto_0
    return-object v0

    :cond_0
    const-string v0, "mediacodec_jni"

    goto :goto_0
.end method

.method private getTracks()[Lorg/videolan/libvlc/Media$Track;
    .locals 2

    .prologue
    .line 669
    monitor-enter p0

    .line 670
    :try_start_0
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeTracks:[Lorg/videolan/libvlc/Media$Track;

    if-eqz v1, :cond_0

    .line 671
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeTracks:[Lorg/videolan/libvlc/Media$Track;

    monitor-exit p0

    .line 678
    :goto_0
    return-object v1

    .line 672
    :cond_0
    invoke-virtual {p0}, Lorg/videolan/libvlc/Media;->isReleased()Z

    move-result v1

    if-eqz v1, :cond_1

    .line 673
    const/4 v1, 0x0

    monitor-exit p0

    goto :goto_0

    .line 674
    :catchall_0
    move-exception v1

    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_1
    :try_start_1
    monitor-exit p0
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 675
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeGetTracks()[Lorg/videolan/libvlc/Media$Track;

    move-result-object v0

    .line 676
    .local v0, "tracks":[Lorg/videolan/libvlc/Media$Track;
    monitor-enter p0

    .line 677
    :try_start_2
    iput-object v0, p0, Lorg/videolan/libvlc/Media;->mNativeTracks:[Lorg/videolan/libvlc/Media$Track;

    .line 678
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeTracks:[Lorg/videolan/libvlc/Media$Track;

    monitor-exit p0

    goto :goto_0

    .line 679
    :catchall_1
    move-exception v1

    monitor-exit p0
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    throw v1
.end method

.method private native nativeAddOption(Ljava/lang/String;)V
.end method

.method private native nativeAddSlave(IILjava/lang/String;)V
.end method

.method private native nativeClearSlaves()V
.end method

.method private native nativeGetDuration()J
.end method

.method private native nativeGetMeta(I)Ljava/lang/String;
.end method

.method private native nativeGetMrl()Ljava/lang/String;
.end method

.method private native nativeGetSlaves()[Lorg/videolan/libvlc/Media$Slave;
.end method

.method private native nativeGetState()I
.end method

.method private native nativeGetStats()Lorg/videolan/libvlc/Media$Stats;
.end method

.method private native nativeGetTracks()[Lorg/videolan/libvlc/Media$Track;
.end method

.method private native nativeGetType()I
.end method

.method private native nativeNewFromFd(Lorg/videolan/libvlc/LibVLC;Ljava/io/FileDescriptor;)V
.end method

.method private native nativeNewFromLocation(Lorg/videolan/libvlc/LibVLC;Ljava/lang/String;)V
.end method

.method private native nativeNewFromMediaList(Lorg/videolan/libvlc/MediaList;I)V
.end method

.method private native nativeNewFromPath(Lorg/videolan/libvlc/LibVLC;Ljava/lang/String;)V
.end method

.method private native nativeParse(I)Z
.end method

.method private native nativeParseAsync(II)Z
.end method

.method private native nativeRelease()V
.end method

.method private declared-synchronized postParse()V
    .locals 2

    .prologue
    .line 566
    monitor-enter p0

    :try_start_0
    iget v0, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    and-int/lit8 v0, v0, 0x2

    if-eqz v0, :cond_0

    .line 574
    :goto_0
    monitor-exit p0

    return-void

    .line 568
    :cond_0
    :try_start_1
    iget v0, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    and-int/lit8 v0, v0, -0x2

    iput v0, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    .line 569
    iget v0, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    or-int/lit8 v0, v0, 0x2

    iput v0, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    .line 570
    const/4 v0, 0x0

    iput-object v0, p0, Lorg/videolan/libvlc/Media;->mNativeTracks:[Lorg/videolan/libvlc/Media$Track;

    .line 571
    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lorg/videolan/libvlc/Media;->mDuration:J

    .line 572
    const/4 v0, -0x1

    iput v0, p0, Lorg/videolan/libvlc/Media;->mState:I

    .line 573
    const/4 v0, -0x1

    iput v0, p0, Lorg/videolan/libvlc/Media;->mType:I
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    goto :goto_0

    .line 566
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method


# virtual methods
.method public addOption(Ljava/lang/String;)V
    .locals 1
    .param p1, "option"    # Ljava/lang/String;

    .prologue
    .line 802
    monitor-enter p0

    .line 803
    :try_start_0
    iget-boolean v0, p0, Lorg/videolan/libvlc/Media;->mCodecOptionSet:Z

    if-nez v0, :cond_0

    const-string v0, ":codec="

    invoke-virtual {p1, v0}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 804
    const/4 v0, 0x1

    iput-boolean v0, p0, Lorg/videolan/libvlc/Media;->mCodecOptionSet:Z

    .line 805
    :cond_0
    iget-boolean v0, p0, Lorg/videolan/libvlc/Media;->mNetworkCachingSet:Z

    if-nez v0, :cond_1

    const-string v0, ":network-caching="

    invoke-virtual {p1, v0}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_1

    .line 806
    const/4 v0, 0x1

    iput-boolean v0, p0, Lorg/videolan/libvlc/Media;->mNetworkCachingSet:Z

    .line 807
    :cond_1
    iget-boolean v0, p0, Lorg/videolan/libvlc/Media;->mFileCachingSet:Z

    if-nez v0, :cond_2

    const-string v0, ":file-caching="

    invoke-virtual {p1, v0}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_2

    .line 808
    const/4 v0, 0x1

    iput-boolean v0, p0, Lorg/videolan/libvlc/Media;->mFileCachingSet:Z

    .line 809
    :cond_2
    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 810
    invoke-direct {p0, p1}, Lorg/videolan/libvlc/Media;->nativeAddOption(Ljava/lang/String;)V

    .line 811
    return-void

    .line 809
    :catchall_0
    move-exception v0

    :try_start_1
    monitor-exit p0
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v0
.end method

.method public addSlave(Lorg/videolan/libvlc/Media$Slave;)V
    .locals 3
    .param p1, "slave"    # Lorg/videolan/libvlc/Media$Slave;

    .prologue
    .line 824
    iget v0, p1, Lorg/videolan/libvlc/Media$Slave;->type:I

    iget v1, p1, Lorg/videolan/libvlc/Media$Slave;->priority:I

    iget-object v2, p1, Lorg/videolan/libvlc/Media$Slave;->uri:Ljava/lang/String;

    invoke-direct {p0, v0, v1, v2}, Lorg/videolan/libvlc/Media;->nativeAddSlave(IILjava/lang/String;)V

    .line 825
    return-void
.end method

.method public clearSlaves()V
    .locals 0

    .prologue
    .line 831
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeClearSlaves()V

    .line 832
    return-void
.end method

.method public getDuration()J
    .locals 6

    .prologue
    .line 512
    monitor-enter p0

    .line 513
    :try_start_0
    iget-wide v2, p0, Lorg/videolan/libvlc/Media;->mDuration:J

    const-wide/16 v4, -0x1

    cmp-long v2, v2, v4

    if-eqz v2, :cond_0

    .line 514
    iget-wide v2, p0, Lorg/videolan/libvlc/Media;->mDuration:J

    monitor-exit p0

    .line 521
    :goto_0
    return-wide v2

    .line 515
    :cond_0
    invoke-virtual {p0}, Lorg/videolan/libvlc/Media;->isReleased()Z

    move-result v2

    if-eqz v2, :cond_1

    .line 516
    const-wide/16 v2, 0x0

    monitor-exit p0

    goto :goto_0

    .line 517
    :catchall_0
    move-exception v2

    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v2

    :cond_1
    :try_start_1
    monitor-exit p0
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 518
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeGetDuration()J

    move-result-wide v0

    .line 519
    .local v0, "duration":J
    monitor-enter p0

    .line 520
    :try_start_2
    iput-wide v0, p0, Lorg/videolan/libvlc/Media;->mDuration:J

    .line 521
    iget-wide v2, p0, Lorg/videolan/libvlc/Media;->mDuration:J

    monitor-exit p0

    goto :goto_0

    .line 522
    :catchall_1
    move-exception v2

    monitor-exit p0
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    throw v2
.end method

.method public getMeta(I)Ljava/lang/String;
    .locals 2
    .param p1, "id"    # I

    .prologue
    const/4 v0, 0x0

    .line 712
    if-ltz p1, :cond_0

    const/16 v1, 0x19

    if-lt p1, v1, :cond_1

    .line 725
    :cond_0
    :goto_0
    return-object v0

    .line 715
    :cond_1
    monitor-enter p0

    .line 716
    :try_start_0
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeMetas:[Ljava/lang/String;

    aget-object v1, v1, p1

    if-eqz v1, :cond_2

    .line 717
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeMetas:[Ljava/lang/String;

    aget-object v0, v1, p1

    monitor-exit p0

    goto :goto_0

    .line 720
    :catchall_0
    move-exception v1

    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    .line 718
    :cond_2
    :try_start_1
    invoke-virtual {p0}, Lorg/videolan/libvlc/Media;->isReleased()Z

    move-result v1

    if-eqz v1, :cond_3

    .line 719
    monitor-exit p0

    goto :goto_0

    .line 720
    :cond_3
    monitor-exit p0
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 722
    invoke-direct {p0, p1}, Lorg/videolan/libvlc/Media;->nativeGetMeta(I)Ljava/lang/String;

    move-result-object v0

    .line 723
    .local v0, "meta":Ljava/lang/String;
    monitor-enter p0

    .line 724
    :try_start_2
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeMetas:[Ljava/lang/String;

    aput-object v0, v1, p1

    .line 725
    monitor-exit p0

    goto :goto_0

    .line 726
    :catchall_1
    move-exception v1

    monitor-exit p0
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    throw v1
.end method

.method public getSlaves()[Lorg/videolan/libvlc/Media$Slave;
    .locals 1
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .prologue
    .line 843
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeGetSlaves()[Lorg/videolan/libvlc/Media$Slave;

    move-result-object v0

    return-object v0
.end method

.method public getState()I
    .locals 3

    .prologue
    .line 531
    monitor-enter p0

    .line 532
    :try_start_0
    iget v1, p0, Lorg/videolan/libvlc/Media;->mState:I

    const/4 v2, -0x1

    if-eq v1, v2, :cond_0

    .line 533
    iget v1, p0, Lorg/videolan/libvlc/Media;->mState:I

    monitor-exit p0

    .line 540
    :goto_0
    return v1

    .line 534
    :cond_0
    invoke-virtual {p0}, Lorg/videolan/libvlc/Media;->isReleased()Z

    move-result v1

    if-eqz v1, :cond_1

    .line 535
    const/4 v1, 0x7

    monitor-exit p0

    goto :goto_0

    .line 536
    :catchall_0
    move-exception v1

    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_1
    :try_start_1
    monitor-exit p0
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 537
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeGetState()I

    move-result v0

    .line 538
    .local v0, "state":I
    monitor-enter p0

    .line 539
    :try_start_2
    iput v0, p0, Lorg/videolan/libvlc/Media;->mState:I

    .line 540
    iget v1, p0, Lorg/videolan/libvlc/Media;->mState:I

    monitor-exit p0

    goto :goto_0

    .line 541
    :catchall_1
    move-exception v1

    monitor-exit p0
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    throw v1
.end method

.method public getStats()Lorg/videolan/libvlc/Media$Stats;
    .locals 1
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .prologue
    .line 851
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeGetStats()Lorg/videolan/libvlc/Media$Stats;

    move-result-object v0

    return-object v0
.end method

.method public getTrack(I)Lorg/videolan/libvlc/Media$Track;
    .locals 2
    .param p1, "idx"    # I

    .prologue
    .line 699
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->getTracks()[Lorg/videolan/libvlc/Media$Track;

    move-result-object v0

    .line 700
    .local v0, "tracks":[Lorg/videolan/libvlc/Media$Track;
    if-eqz v0, :cond_0

    if-ltz p1, :cond_0

    array-length v1, v0

    if-lt p1, v1, :cond_1

    .line 701
    :cond_0
    const/4 v1, 0x0

    .line 702
    :goto_0
    return-object v1

    :cond_1
    aget-object v1, v0, p1

    goto :goto_0
.end method

.method public getTrackCount()I
    .locals 2

    .prologue
    .line 686
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->getTracks()[Lorg/videolan/libvlc/Media$Track;

    move-result-object v0

    .line 687
    .local v0, "tracks":[Lorg/videolan/libvlc/Media$Track;
    if-eqz v0, :cond_0

    array-length v1, v0

    :goto_0
    return v1

    :cond_0
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public getType()I
    .locals 3

    .prologue
    .line 655
    monitor-enter p0

    .line 656
    :try_start_0
    iget v1, p0, Lorg/videolan/libvlc/Media;->mType:I

    const/4 v2, -0x1

    if-eq v1, v2, :cond_0

    .line 657
    iget v1, p0, Lorg/videolan/libvlc/Media;->mType:I

    monitor-exit p0

    .line 664
    :goto_0
    return v1

    .line 658
    :cond_0
    invoke-virtual {p0}, Lorg/videolan/libvlc/Media;->isReleased()Z

    move-result v1

    if-eqz v1, :cond_1

    .line 659
    const/4 v1, 0x0

    monitor-exit p0

    goto :goto_0

    .line 660
    :catchall_0
    move-exception v1

    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    :cond_1
    :try_start_1
    monitor-exit p0
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 661
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeGetType()I

    move-result v0

    .line 662
    .local v0, "type":I
    monitor-enter p0

    .line 663
    :try_start_2
    iput v0, p0, Lorg/videolan/libvlc/Media;->mType:I

    .line 664
    iget v1, p0, Lorg/videolan/libvlc/Media;->mType:I

    monitor-exit p0

    goto :goto_0

    .line 665
    :catchall_1
    move-exception v1

    monitor-exit p0
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    throw v1
.end method

.method public declared-synchronized getUri()Landroid/net/Uri;
    .locals 1

    .prologue
    .line 505
    monitor-enter p0

    :try_start_0
    iget-object v0, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    monitor-exit p0

    return-object v0

    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public declared-synchronized isParsed()Z
    .locals 1

    .prologue
    .line 646
    monitor-enter p0

    :try_start_0
    iget v0, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    and-int/lit8 v0, v0, 0x2

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    monitor-exit p0

    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0

    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public bridge synthetic isReleased()Z
    .locals 1

    .prologue
    .line 32
    invoke-super {p0}, Lorg/videolan/libvlc/VLCObject;->isReleased()Z

    move-result v0

    return v0
.end method

.method protected declared-synchronized onEventNative(IJJF)Lorg/videolan/libvlc/Media$Event;
    .locals 4
    .param p1, "eventType"    # I
    .param p2, "arg1"    # J
    .param p4, "arg2"    # J
    .param p6, "argf1"    # F

    .prologue
    .line 481
    monitor-enter p0

    packed-switch p1, :pswitch_data_0

    .line 498
    :goto_0
    :pswitch_0
    :try_start_0
    new-instance v1, Lorg/videolan/libvlc/Media$Event;

    invoke-direct {v1, p1}, Lorg/videolan/libvlc/Media$Event;-><init>(I)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    :goto_1
    monitor-exit p0

    return-object v1

    .line 484
    :pswitch_1
    long-to-int v0, p2

    .line 485
    .local v0, "id":I
    if-ltz v0, :cond_0

    const/16 v1, 0x19

    if-ge v0, v1, :cond_0

    .line 486
    :try_start_1
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mNativeMetas:[Ljava/lang/String;

    const/4 v2, 0x0

    aput-object v2, v1, v0

    .line 487
    :cond_0
    new-instance v1, Lorg/videolan/libvlc/Media$Event;

    invoke-direct {v1, p1, p2, p3}, Lorg/videolan/libvlc/Media$Event;-><init>(IJ)V
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    goto :goto_1

    .line 481
    .end local v0    # "id":I
    :catchall_0
    move-exception v1

    monitor-exit p0

    throw v1

    .line 489
    :pswitch_2
    const-wide/16 v2, -0x1

    :try_start_2
    iput-wide v2, p0, Lorg/videolan/libvlc/Media;->mDuration:J

    goto :goto_0

    .line 492
    :pswitch_3
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->postParse()V

    .line 493
    new-instance v1, Lorg/videolan/libvlc/Media$Event;

    invoke-direct {v1, p1, p2, p3}, Lorg/videolan/libvlc/Media$Event;-><init>(IJ)V

    goto :goto_1

    .line 495
    :pswitch_4
    const/4 v1, -0x1

    iput v1, p0, Lorg/videolan/libvlc/Media;->mState:I
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_0

    goto :goto_0

    .line 481
    :pswitch_data_0
    .packed-switch 0x0
        :pswitch_1
        :pswitch_0
        :pswitch_2
        :pswitch_3
        :pswitch_0
        :pswitch_4
    .end packed-switch
.end method

.method protected bridge synthetic onEventNative(IJJF)Lorg/videolan/libvlc/VLCEvent;
    .locals 2

    .prologue
    .line 32
    invoke-virtual/range {p0 .. p6}, Lorg/videolan/libvlc/Media;->onEventNative(IJJF)Lorg/videolan/libvlc/Media$Event;

    move-result-object v0

    return-object v0
.end method

.method protected onReleaseNative()V
    .locals 1

    .prologue
    .line 856
    iget-object v0, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    if-eqz v0, :cond_0

    .line 857
    iget-object v0, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    invoke-virtual {v0}, Lorg/videolan/libvlc/MediaList;->release()V

    .line 858
    :cond_0
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->nativeRelease()V

    .line 859
    return-void
.end method

.method public parse()Z
    .locals 1

    .prologue
    .line 603
    const/4 v0, 0x2

    invoke-virtual {p0, v0}, Lorg/videolan/libvlc/Media;->parse(I)Z

    move-result v0

    return v0
.end method

.method public parse(I)Z
    .locals 2
    .param p1, "flags"    # I

    .prologue
    .line 583
    const/4 v0, 0x0

    .line 584
    .local v0, "parse":Z
    monitor-enter p0

    .line 585
    :try_start_0
    iget v1, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    and-int/lit8 v1, v1, 0x3

    if-nez v1, :cond_0

    .line 586
    iget v1, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    or-int/lit8 v1, v1, 0x1

    iput v1, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    .line 587
    const/4 v0, 0x1

    .line 589
    :cond_0
    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 590
    if-eqz v0, :cond_1

    invoke-direct {p0, p1}, Lorg/videolan/libvlc/Media;->nativeParse(I)Z

    move-result v1

    if-eqz v1, :cond_1

    .line 591
    invoke-direct {p0}, Lorg/videolan/libvlc/Media;->postParse()V

    .line 592
    const/4 v1, 0x1

    .line 594
    :goto_0
    return v1

    .line 589
    :catchall_0
    move-exception v1

    :try_start_1
    monitor-exit p0
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v1

    .line 594
    :cond_1
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public parseAsync()Z
    .locals 1

    .prologue
    .line 639
    const/4 v0, 0x2

    invoke-virtual {p0, v0}, Lorg/videolan/libvlc/Media;->parseAsync(I)Z

    move-result v0

    return v0
.end method

.method public parseAsync(I)Z
    .locals 1
    .param p1, "flags"    # I

    .prologue
    .line 630
    const/4 v0, -0x1

    invoke-virtual {p0, p1, v0}, Lorg/videolan/libvlc/Media;->parseAsync(II)Z

    move-result v0

    return v0
.end method

.method public parseAsync(II)Z
    .locals 2
    .param p1, "flags"    # I
    .param p2, "timeout"    # I

    .prologue
    .line 619
    const/4 v0, 0x0

    .line 620
    .local v0, "parse":Z
    monitor-enter p0

    .line 621
    :try_start_0
    iget v1, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    and-int/lit8 v1, v1, 0x3

    if-nez v1, :cond_0

    .line 622
    iget v1, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    or-int/lit8 v1, v1, 0x1

    iput v1, p0, Lorg/videolan/libvlc/Media;->mParseStatus:I

    .line 623
    const/4 v0, 0x1

    .line 625
    :cond_0
    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 626
    if-eqz v0, :cond_1

    invoke-direct {p0, p1, p2}, Lorg/videolan/libvlc/Media;->nativeParseAsync(II)Z

    move-result v1

    if-eqz v1, :cond_1

    const/4 v1, 0x1

    :goto_0
    return v1

    .line 625
    :catchall_0
    move-exception v1

    :try_start_1
    monitor-exit p0
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v1

    .line 626
    :cond_1
    const/4 v1, 0x0

    goto :goto_0
.end method

.method protected setDefaultMediaPlayerOptions()V
    .locals 3

    .prologue
    const/4 v2, 0x1

    .line 783
    monitor-enter p0

    .line 784
    :try_start_0
    iget-boolean v0, p0, Lorg/videolan/libvlc/Media;->mCodecOptionSet:Z

    .line 785
    .local v0, "codecOptionSet":Z
    const/4 v1, 0x1

    iput-boolean v1, p0, Lorg/videolan/libvlc/Media;->mCodecOptionSet:Z

    .line 786
    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 787
    if-nez v0, :cond_0

    .line 788
    const/4 v1, 0x0

    invoke-virtual {p0, v2, v1}, Lorg/videolan/libvlc/Media;->setHWDecoderEnabled(ZZ)V

    .line 791
    :cond_0
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    if-eqz v1, :cond_1

    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    invoke-virtual {v1}, Landroid/net/Uri;->getScheme()Ljava/lang/String;

    move-result-object v1

    if-eqz v1, :cond_1

    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    invoke-virtual {v1}, Landroid/net/Uri;->getScheme()Ljava/lang/String;

    move-result-object v1

    const-string v2, "file"

    invoke-virtual {v1, v2}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v1

    if-nez v1, :cond_1

    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    .line 792
    invoke-virtual {v1}, Landroid/net/Uri;->getLastPathSegment()Ljava/lang/String;

    move-result-object v1

    if-eqz v1, :cond_1

    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mUri:Landroid/net/Uri;

    invoke-virtual {v1}, Landroid/net/Uri;->getLastPathSegment()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/String;->toLowerCase()Ljava/lang/String;

    move-result-object v1

    const-string v2, ".iso"

    invoke-virtual {v1, v2}, Ljava/lang/String;->endsWith(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_1

    .line 793
    const-string v1, ":demux=dvdnav,any"

    invoke-virtual {p0, v1}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    .line 794
    :cond_1
    return-void

    .line 786
    .end local v0    # "codecOptionSet":Z
    :catchall_0
    move-exception v1

    :try_start_1
    monitor-exit p0
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v1
.end method

.method public setEventListener(Lorg/videolan/libvlc/Media$EventListener;)V
    .locals 0
    .param p1, "listener"    # Lorg/videolan/libvlc/Media$EventListener;

    .prologue
    .line 476
    invoke-super {p0, p1}, Lorg/videolan/libvlc/VLCObject;->setEventListener(Lorg/videolan/libvlc/VLCEvent$Listener;)V

    .line 477
    return-void
.end method

.method public setHWDecoderEnabled(ZZ)V
    .locals 4
    .param p1, "enabled"    # Z
    .param p2, "force"    # Z

    .prologue
    .line 741
    if-eqz p1, :cond_2

    .line 742
    invoke-static {}, Lorg/videolan/libvlc/util/HWDecoderUtil;->getDecoderFromDevice()Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;

    move-result-object v0

    .line 746
    .local v0, "decoder":Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;
    :goto_0
    sget-object v2, Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;->UNKNOWN:Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;

    if-ne v0, v2, :cond_0

    if-eqz p2, :cond_0

    .line 747
    sget-object v0, Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;->ALL:Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;

    .line 749
    :cond_0
    sget-object v2, Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;->NONE:Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;

    if-eq v0, v2, :cond_1

    sget-object v2, Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;->UNKNOWN:Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;

    if-ne v0, v2, :cond_3

    .line 750
    :cond_1
    const-string v2, ":codec=all"

    invoke-virtual {p0, v2}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    .line 776
    :goto_1
    return-void

    .line 742
    .end local v0    # "decoder":Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;
    :cond_2
    sget-object v0, Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;->NONE:Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;

    goto :goto_0

    .line 763
    .restart local v0    # "decoder":Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;
    :cond_3
    iget-boolean v2, p0, Lorg/videolan/libvlc/Media;->mFileCachingSet:Z

    if-nez v2, :cond_4

    .line 764
    const-string v2, ":file-caching=1500"

    invoke-virtual {p0, v2}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    .line 765
    :cond_4
    iget-boolean v2, p0, Lorg/videolan/libvlc/Media;->mNetworkCachingSet:Z

    if-nez v2, :cond_5

    .line 766
    const-string v2, ":network-caching=1500"

    invoke-virtual {p0, v2}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    .line 768
    :cond_5
    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, ":codec="

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    .line 769
    .local v1, "sb":Ljava/lang/StringBuilder;
    sget-object v2, Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;->MEDIACODEC:Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;

    if-eq v0, v2, :cond_6

    sget-object v2, Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;->ALL:Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;

    if-ne v0, v2, :cond_7

    .line 770
    :cond_6
    invoke-static {}, Lorg/videolan/libvlc/Media;->getMediaCodecModule()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, ","

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 771
    :cond_7
    if-eqz p2, :cond_9

    sget-object v2, Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;->OMX:Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;

    if-eq v0, v2, :cond_8

    sget-object v2, Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;->ALL:Lorg/videolan/libvlc/util/HWDecoderUtil$Decoder;

    if-ne v0, v2, :cond_9

    .line 772
    :cond_8
    const-string v2, "iomx,"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 773
    :cond_9
    const-string v2, "all"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 775
    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {p0, v2}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    goto :goto_1
.end method

.method public subItems()Lorg/videolan/libvlc/MediaList;
    .locals 2

    .prologue
    .line 550
    monitor-enter p0

    .line 551
    :try_start_0
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    if-eqz v1, :cond_0

    .line 552
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    invoke-virtual {v1}, Lorg/videolan/libvlc/MediaList;->retain()Z

    .line 553
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    monitor-exit p0

    .line 560
    :goto_0
    return-object v1

    .line 555
    :cond_0
    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_1

    .line 556
    new-instance v0, Lorg/videolan/libvlc/MediaList;

    invoke-direct {v0, p0}, Lorg/videolan/libvlc/MediaList;-><init>(Lorg/videolan/libvlc/Media;)V

    .line 557
    .local v0, "subItems":Lorg/videolan/libvlc/MediaList;
    monitor-enter p0

    .line 558
    :try_start_1
    iput-object v0, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    .line 559
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    invoke-virtual {v1}, Lorg/videolan/libvlc/MediaList;->retain()Z

    .line 560
    iget-object v1, p0, Lorg/videolan/libvlc/Media;->mSubItems:Lorg/videolan/libvlc/MediaList;

    monitor-exit p0

    goto :goto_0

    .line 561
    :catchall_0
    move-exception v1

    monitor-exit p0
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v1

    .line 555
    .end local v0    # "subItems":Lorg/videolan/libvlc/MediaList;
    :catchall_1
    move-exception v1

    :try_start_2
    monitor-exit p0
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    throw v1
.end method
