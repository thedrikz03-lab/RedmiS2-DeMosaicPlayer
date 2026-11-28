.class public abstract Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
.super Ljava/lang/Object;
.source "AVProVideoPlayer.java"

# interfaces
.implements Landroid/graphics/SurfaceTexture$OnFrameAvailableListener;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;
    }
.end annotation


# static fields
.field protected static final ErrorCode_DecodeFailed:I = 0xc8

.field protected static final ErrorCode_LoadFailed:I = 0x64

.field protected static final ErrorCode_None:I = 0x0

.field protected static VideoCommand_AudioVolumes:I = 0x0

.field protected static VideoCommand_Pause:I = 0x0

.field protected static VideoCommand_Play:I = 0x0

.field protected static VideoCommand_Seek:I = 0x0

.field protected static VideoCommand_SeekFast:I = 0x0

.field protected static VideoCommand_SetLooping:I = 0x0

.field protected static VideoCommand_Stop:I = 0x0

.field protected static final VideoState_Buffering:I = 0x4

.field protected static final VideoState_Finished:I = 0x8

.field protected static final VideoState_Idle:I = 0x0

.field protected static final VideoState_Opening:I = 0x1

.field protected static final VideoState_Paused:I = 0x7

.field protected static final VideoState_Playing:I = 0x5

.field protected static final VideoState_Prepared:I = 0x3

.field protected static final VideoState_Preparing:I = 0x2

.field protected static final VideoState_Stopped:I = 0x6

.field protected static s_bCompressedWatermarkDataGood:Z


# instance fields
.field protected final _mutex:Ljava/util/concurrent/locks/ReentrantLock;

.field protected m_AudioMuted:Z

.field protected m_AudioPan:F

.field protected m_AudioVolume:F

.field protected m_CommandQueue:Ljava/util/Queue;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Queue",
            "<",
            "Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;",
            ">;"
        }
    .end annotation
.end field

.field protected m_Context:Landroid/content/Context;

.field protected m_DisplayRate_FrameRate:F

.field protected m_DisplayRate_LastSystemTimeMS:J

.field protected m_DisplayRate_NumberFrames:J

.field protected m_DurationMs:J

.field protected m_ExtractWaitTimeout:I

.field protected m_Extracting:Ljava/util/concurrent/atomic/AtomicBoolean;

.field protected m_FrameArrivalThreadID:J

.field protected m_FrameCount:I

.field protected m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

.field protected m_GlRender_Watermark:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

.field protected m_Height:I

.field protected m_Random:Ljava/util/Random;

.field protected m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

.field protected m_TextureTimeStamp:J

.field protected m_VideoState:I

.field protected m_WatermarkPosition:Landroid/graphics/Point;

.field protected m_WatermarkPositionRunnable:Ljava/lang/Runnable;

.field protected m_WatermarkScale:F

.field protected m_WatermarkSizeHandler:Landroid/os/Handler;

.field protected m_Width:I

.field protected m_bCanUseGLBindVertexArray:Z

.field protected m_bDeinitialiseFlagged:Z

.field protected m_bDeinitialised:Z

.field protected m_bIsBuffering:Z

.field protected m_bIsStream:Z

.field protected m_bLooping:Z

.field protected m_bShowPosterFrame:Z

.field protected m_bSourceHasSubtitles:Z

.field protected m_bSourceHasTimedText:Z

.field protected m_bSourceHasVideo:Z

.field protected m_bUseFastOesPath:Z

.field protected m_bVideo_AcceptCommands:Z

.field protected m_bVideo_CreateRenderSurface:Z

.field protected m_bVideo_DestroyRenderSurface:Z

.field protected m_bVideo_RenderSurfaceCreated:Z

.field protected m_bWatermarkDataGood:Z

.field protected m_bWatermarked:Z

.field protected m_fBufferingProgressPercent:F

.field protected m_fPlaybackRate:F

.field protected m_fSourceVideoFrameRate:F

.field protected m_iCurrentAudioTrackIndex:I

.field protected m_iLastError:I

.field protected m_iNumberAudioTracks:I

.field protected m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

.field protected m_iOpenGLVersion:I

.field protected m_iPlayerIndex:I


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    const/4 v0, 0x0

    .line 21
    sput-boolean v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->s_bCompressedWatermarkDataGood:Z

    .line 62
    sput v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Play:I

    .line 63
    const/4 v0, 0x1

    sput v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Pause:I

    .line 64
    const/4 v0, 0x2

    sput v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Stop:I

    .line 65
    const/4 v0, 0x3

    sput v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Seek:I

    .line 66
    const/4 v0, 0x4

    sput v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_AudioVolumes:I

    .line 67
    const/4 v0, 0x5

    sput v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_SetLooping:I

    .line 68
    const/4 v0, 0x6

    sput v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_SeekFast:I

    return-void
.end method

.method public constructor <init>(IZLjava/util/Random;)V
    .locals 6
    .param p1, "playerIndex"    # I
    .param p2, "watermarked"    # Z
    .param p3, "random"    # Ljava/util/Random;

    .prologue
    const-wide/16 v4, 0x0

    const/high16 v1, 0x3f800000    # 1.0f

    const/4 v3, 0x0

    const/4 v2, 0x0

    .line 182
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 129
    new-instance v0, Ljava/util/concurrent/locks/ReentrantLock;

    invoke-direct {v0}, Ljava/util/concurrent/locks/ReentrantLock;-><init>()V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->_mutex:Ljava/util/concurrent/locks/ReentrantLock;

    .line 183
    iput-boolean p2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarked:Z

    .line 186
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarked:Z

    if-eqz v0, :cond_0

    .line 188
    sget-boolean v0, Lcom/RenderHeads/AVProVideo/AVProMobileWMImage;->s_bImagePrepared:Z

    if-nez v0, :cond_0

    .line 190
    invoke-static {}, Lcom/RenderHeads/AVProVideo/AVProMobileWMImage;->PrepareImage()Z

    move-result v0

    sput-boolean v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->s_bCompressedWatermarkDataGood:Z

    .line 194
    :cond_0
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarkDataGood:Z

    .line 196
    iput p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iPlayerIndex:I

    .line 198
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bUseFastOesPath:Z

    .line 199
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bShowPosterFrame:Z

    .line 201
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Width:I

    .line 202
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Height:I

    .line 203
    iput-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DurationMs:J

    .line 204
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bLooping:Z

    .line 205
    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_fPlaybackRate:F

    .line 207
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameCount:I

    .line 209
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bIsStream:Z

    .line 210
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bIsBuffering:Z

    .line 212
    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_AudioVolume:F

    .line 213
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_AudioPan:F

    .line 214
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_AudioMuted:Z

    .line 216
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_fBufferingProgressPercent:F

    .line 218
    new-instance v0, Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-direct {v0}, Ljava/util/concurrent/atomic/AtomicInteger;-><init>()V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

    .line 219
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v0, v2}, Ljava/util/concurrent/atomic/AtomicInteger;->set(I)V

    .line 221
    const-wide/high16 v0, -0x8000000000000000L

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_TextureTimeStamp:J

    .line 223
    new-instance v0, Ljava/util/LinkedList;

    invoke-direct {v0}, Ljava/util/LinkedList;-><init>()V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_CommandQueue:Ljava/util/Queue;

    .line 225
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_VideoState:I

    .line 227
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_CreateRenderSurface:Z

    .line 228
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_DestroyRenderSurface:Z

    .line 229
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_RenderSurfaceCreated:Z

    .line 230
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_AcceptCommands:Z

    .line 232
    const/4 v0, -0x1

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iCurrentAudioTrackIndex:I

    .line 234
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasVideo:Z

    .line 235
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberAudioTracks:I

    .line 236
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasTimedText:Z

    .line 237
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasSubtitles:Z

    .line 238
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_fSourceVideoFrameRate:F

    .line 240
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_FrameRate:F

    .line 241
    iput-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_NumberFrames:J

    .line 242
    invoke-static {}, Ljava/lang/System;->currentTimeMillis()J

    move-result-wide v0

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_LastSystemTimeMS:J

    .line 244
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bDeinitialiseFlagged:Z

    .line 245
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bDeinitialised:Z

    .line 247
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iLastError:I

    .line 249
    new-instance v0, Ljava/util/concurrent/atomic/AtomicBoolean;

    invoke-direct {v0, v2}, Ljava/util/concurrent/atomic/AtomicBoolean;-><init>(Z)V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Extracting:Ljava/util/concurrent/atomic/AtomicBoolean;

    .line 250
    const/16 v0, 0x32

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_ExtractWaitTimeout:I

    .line 251
    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameArrivalThreadID:J

    .line 253
    if-eqz p3, :cond_1

    new-instance p3, Ljava/util/Random;

    .end local p3    # "random":Ljava/util/Random;
    invoke-direct {p3}, Ljava/util/Random;-><init>()V

    :cond_1
    iput-object p3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Random:Ljava/util/Random;

    .line 254
    return-void
.end method

.method private ChangeWatermarkPosition()V
    .locals 4

    .prologue
    const/high16 v3, 0x40800000    # 4.0f

    .line 967
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkPosition:Landroid/graphics/Point;

    const/4 v1, 0x0

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Random:Ljava/util/Random;

    invoke-virtual {v2}, Ljava/util/Random;->nextFloat()F

    move-result v2

    mul-float/2addr v2, v3

    add-float/2addr v1, v2

    float-to-int v1, v1

    iput v1, v0, Landroid/graphics/Point;->x:I

    .line 968
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkPosition:Landroid/graphics/Point;

    const/high16 v1, 0x3f800000    # 1.0f

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Random:Ljava/util/Random;

    invoke-virtual {v2}, Ljava/util/Random;->nextFloat()F

    move-result v2

    mul-float/2addr v2, v3

    add-float/2addr v1, v2

    float-to-int v1, v1

    iput v1, v0, Landroid/graphics/Point;->y:I

    .line 969
    const/high16 v0, 0x40a00000    # 5.0f

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkScale:F

    .line 970
    return-void
.end method

.method private CreateAndBindSinkTexture(I)V
    .locals 1
    .param p1, "glTextureHandle"    # I

    .prologue
    .line 976
    new-instance v0, Landroid/graphics/SurfaceTexture;

    invoke-direct {v0, p1}, Landroid/graphics/SurfaceTexture;-><init>(I)V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    .line 980
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v0, p0}, Landroid/graphics/SurfaceTexture;->setOnFrameAvailableListener(Landroid/graphics/SurfaceTexture$OnFrameAvailableListener;)V

    .line 982
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->BindSurfaceToPlayer()V

    .line 983
    return-void
.end method

.method private UpdateCommandQueue()V
    .locals 3

    .prologue
    .line 917
    iget-boolean v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_AcceptCommands:Z

    if-eqz v1, :cond_7

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_CommandQueue:Ljava/util/Queue;

    if-eqz v1, :cond_7

    .line 921
    :cond_0
    :goto_0
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_CommandQueue:Ljava/util/Queue;

    invoke-interface {v1}, Ljava/util/Queue;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_7

    .line 923
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_CommandQueue:Ljava/util/Queue;

    invoke-interface {v1}, Ljava/util/Queue;->poll()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;

    .line 925
    .local v0, "videoCommand":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;
    iget v1, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_command:I

    sget v2, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Play:I

    if-ne v1, v2, :cond_1

    .line 927
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->_play()V

    goto :goto_0

    .line 929
    :cond_1
    iget v1, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_command:I

    sget v2, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Pause:I

    if-ne v1, v2, :cond_2

    .line 931
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->_pause()V

    goto :goto_0

    .line 933
    :cond_2
    iget v1, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_command:I

    sget v2, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Stop:I

    if-ne v1, v2, :cond_3

    .line 935
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->_stop()V

    goto :goto_0

    .line 937
    :cond_3
    iget v1, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_command:I

    sget v2, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Seek:I

    if-ne v1, v2, :cond_4

    .line 939
    iget v1, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_intValue:I

    invoke-virtual {p0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->_seek(I)V

    goto :goto_0

    .line 941
    :cond_4
    iget v1, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_command:I

    sget v2, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_SeekFast:I

    if-ne v1, v2, :cond_5

    .line 943
    iget v1, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_intValue:I

    invoke-virtual {p0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->_seekFast(I)V

    goto :goto_0

    .line 945
    :cond_5
    iget v1, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_command:I

    sget v2, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_AudioVolumes:I

    if-ne v1, v2, :cond_6

    .line 947
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->UpdateAudioVolumes()V

    goto :goto_0

    .line 949
    :cond_6
    iget v1, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_command:I

    sget v2, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_SetLooping:I

    if-ne v1, v2, :cond_0

    .line 951
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->UpdateLooping()V

    goto :goto_0

    .line 955
    .end local v0    # "videoCommand":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;
    :cond_7
    return-void
.end method

.method private UpdateDisplayFrameRate(I)V
    .locals 8
    .param p1, "iNumFrames"    # I

    .prologue
    .line 988
    invoke-static {}, Ljava/lang/System;->nanoTime()J

    move-result-wide v2

    .line 989
    .local v2, "systemTimeMS":J
    iget-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_LastSystemTimeMS:J

    sub-long v4, v2, v4

    const-wide/32 v6, 0xf4240

    div-long v0, v4, v6

    .line 991
    .local v0, "elapsedTime":J
    iget-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_NumberFrames:J

    int-to-long v6, p1

    add-long/2addr v4, v6

    iput-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_NumberFrames:J

    .line 993
    const-wide/16 v4, 0x1f4

    cmp-long v4, v0, v4

    if-ltz v4, :cond_0

    .line 995
    iget-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_NumberFrames:J

    long-to-float v4, v4

    long-to-float v5, v0

    const v6, 0x3a83126f    # 0.001f

    mul-float/2addr v5, v6

    div-float/2addr v4, v5

    iput v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_FrameRate:F

    .line 997
    const-wide/16 v4, 0x0

    iput-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_NumberFrames:J

    .line 998
    iput-wide v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_LastSystemTimeMS:J

    .line 1000
    :cond_0
    return-void
.end method

.method static synthetic access$000(Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;)V
    .locals 0
    .param p0, "x0"    # Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    .prologue
    .line 17
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->ChangeWatermarkPosition()V

    return-void
.end method


# virtual methods
.method protected AddVideoCommandInt(II)V
    .locals 2
    .param p1, "command"    # I
    .param p2, "intData"    # I

    .prologue
    .line 765
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->_mutex:Ljava/util/concurrent/locks/ReentrantLock;

    invoke-virtual {v1}, Ljava/util/concurrent/locks/ReentrantLock;->lock()V

    .line 766
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_CommandQueue:Ljava/util/Queue;

    if-eqz v1, :cond_0

    .line 768
    new-instance v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;

    invoke-direct {v0, p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;-><init>(Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;)V

    .line 769
    .local v0, "videoCommand":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;
    iput p1, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_command:I

    .line 770
    iput p2, v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;->_intValue:I

    .line 772
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_CommandQueue:Ljava/util/Queue;

    invoke-interface {v1, v0}, Ljava/util/Queue;->add(Ljava/lang/Object;)Z

    .line 774
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->UpdateCommandQueue()V

    .line 776
    .end local v0    # "videoCommand":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$VideoCommand;
    :cond_0
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->_mutex:Ljava/util/concurrent/locks/ReentrantLock;

    invoke-virtual {v1}, Ljava/util/concurrent/locks/ReentrantLock;->unlock()V

    .line 777
    return-void
.end method

.method protected abstract BindSurfaceToPlayer()V
.end method

.method public abstract CanPlay()Z
.end method

.method public CloseVideo()V
    .locals 4

    .prologue
    const/4 v3, 0x0

    const/4 v2, 0x0

    .line 389
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->CloseVideoOnPlayer()V

    .line 391
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_VideoState:I

    .line 393
    new-instance v0, Ljava/util/LinkedList;

    invoke-direct {v0}, Ljava/util/LinkedList;-><init>()V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_CommandQueue:Ljava/util/Queue;

    .line 394
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_AcceptCommands:Z

    .line 395
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Width:I

    .line 396
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Height:I

    .line 397
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DurationMs:J

    .line 398
    const/high16 v0, 0x3f800000    # 1.0f

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_fPlaybackRate:F

    .line 400
    const/4 v0, -0x1

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iCurrentAudioTrackIndex:I

    .line 402
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasVideo:Z

    .line 403
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberAudioTracks:I

    .line 404
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasTimedText:Z

    .line 405
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasSubtitles:Z

    .line 406
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_fSourceVideoFrameRate:F

    .line 408
    const-wide/high16 v0, -0x8000000000000000L

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_TextureTimeStamp:J

    .line 409
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameCount:I

    .line 411
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_fBufferingProgressPercent:F

    .line 413
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_RenderSurfaceCreated:Z

    if-eqz v0, :cond_0

    .line 415
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_DestroyRenderSurface:Z

    .line 417
    :cond_0
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_CreateRenderSurface:Z

    .line 419
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iLastError:I

    .line 420
    return-void
.end method

.method protected abstract CloseVideoOnPlayer()V
.end method

.method public Deinitialise()V
    .locals 3

    .prologue
    const/4 v2, 0x0

    .line 424
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->CloseVideo()V

    .line 425
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->DeinitializeVideoPlayer()V

    .line 427
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    if-eqz v0, :cond_0

    .line 429
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    invoke-virtual {v0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->Destroy()V

    .line 430
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    .line 433
    :cond_0
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Watermark:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    if-eqz v0, :cond_1

    .line 435
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Watermark:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    invoke-virtual {v0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->Destroy()V

    .line 436
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Watermark:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    .line 439
    :cond_1
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    if-eqz v0, :cond_2

    .line 441
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v0, v2}, Landroid/graphics/SurfaceTexture;->setOnFrameAvailableListener(Landroid/graphics/SurfaceTexture$OnFrameAvailableListener;)V

    .line 442
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v0}, Landroid/graphics/SurfaceTexture;->release()V

    .line 443
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    .line 446
    :cond_2
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_CommandQueue:Ljava/util/Queue;

    if-eqz v0, :cond_3

    .line 448
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_CommandQueue:Ljava/util/Queue;

    invoke-interface {v0}, Ljava/util/Queue;->clear()V

    .line 449
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_CommandQueue:Ljava/util/Queue;

    .line 452
    :cond_3
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkPosition:Landroid/graphics/Point;

    .line 454
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkSizeHandler:Landroid/os/Handler;

    if-eqz v0, :cond_4

    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkPositionRunnable:Ljava/lang/Runnable;

    if-eqz v0, :cond_4

    .line 456
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkSizeHandler:Landroid/os/Handler;

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkPositionRunnable:Ljava/lang/Runnable;

    invoke-virtual {v0, v1}, Landroid/os/Handler;->removeCallbacks(Ljava/lang/Runnable;)V

    .line 458
    :cond_4
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkSizeHandler:Landroid/os/Handler;

    .line 459
    iput-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkPositionRunnable:Ljava/lang/Runnable;

    .line 461
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bDeinitialised:Z

    .line 462
    return-void
.end method

.method protected abstract DeinitializeVideoPlayer()V
.end method

.method public GetAudioPan()F
    .locals 1

    .prologue
    .line 645
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_AudioPan:F

    return v0
.end method

.method public abstract GetBufferingProgressPercent()F
.end method

.method public GetCurrentAudioTrackIndex()I
    .locals 1

    .prologue
    .line 681
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iCurrentAudioTrackIndex:I

    return v0
.end method

.method public abstract GetCurrentTimeMs()J
.end method

.method public GetDeinitialised()Z
    .locals 1

    .prologue
    .line 384
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bDeinitialised:Z

    return v0
.end method

.method public GetDisplayRate()F
    .locals 1

    .prologue
    .line 597
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DisplayRate_FrameRate:F

    return v0
.end method

.method public GetDurationMs()J
    .locals 2

    .prologue
    .line 582
    iget-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DurationMs:J

    return-wide v0
.end method

.method public GetFrameCount()I
    .locals 1

    .prologue
    .line 577
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameCount:I

    return v0
.end method

.method public GetHeight()I
    .locals 1

    .prologue
    .line 592
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Height:I

    return v0
.end method

.method public GetLastErrorCode()I
    .locals 2

    .prologue
    .line 519
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iLastError:I

    .line 520
    .local v0, "iReturnError":I
    const/4 v1, 0x0

    iput v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iLastError:I

    .line 521
    return v0
.end method

.method public GetNumberAudioTracks()I
    .locals 1

    .prologue
    .line 687
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberAudioTracks:I

    return v0
.end method

.method public GetPlaybackRate()F
    .locals 1

    .prologue
    .line 603
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_fPlaybackRate:F

    return v0
.end method

.method public GetPlayerIndex()I
    .locals 1

    .prologue
    .line 505
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iPlayerIndex:I

    return v0
.end method

.method public GetSourceVideoFrameRate()F
    .locals 1

    .prologue
    .line 699
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_fSourceVideoFrameRate:F

    return v0
.end method

.method public GetTextureHandle()I
    .locals 2

    .prologue
    const/4 v0, 0x0

    .line 510
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    if-eqz v1, :cond_0

    iget-boolean v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_RenderSurfaceCreated:Z

    if-eqz v1, :cond_0

    iget-boolean v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_DestroyRenderSurface:Z

    if-eqz v1, :cond_1

    .line 514
    :cond_0
    :goto_0
    return v0

    :cond_1
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    invoke-virtual {v1, v0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->GetGlTextureHandle(Z)I

    move-result v0

    goto :goto_0
.end method

.method public GetTextureTimeStamp()J
    .locals 4

    .prologue
    .line 706
    iget-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_TextureTimeStamp:J

    const-wide/16 v2, 0x64

    div-long/2addr v0, v2

    return-wide v0
.end method

.method public GetVolume()F
    .locals 1

    .prologue
    .line 639
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_AudioVolume:F

    return v0
.end method

.method public GetWidth()I
    .locals 1

    .prologue
    .line 587
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Width:I

    return v0
.end method

.method public HasAudio()Z
    .locals 1

    .prologue
    .line 615
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberAudioTracks:I

    if-lez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public HasSubtitles()Z
    .locals 1

    .prologue
    .line 627
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasSubtitles:Z

    return v0
.end method

.method public HasTimedText()Z
    .locals 1

    .prologue
    .line 621
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasTimedText:Z

    return v0
.end method

.method public HasVideo()Z
    .locals 1

    .prologue
    .line 609
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasVideo:Z

    return v0
.end method

.method public Initialise(Landroid/content/Context;ZI)Z
    .locals 3
    .param p1, "context"    # Landroid/content/Context;
    .param p2, "enableAudio360"    # Z
    .param p3, "audio360Channels"    # I

    .prologue
    const/4 v1, 0x0

    .line 258
    iget-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarked:Z

    if-eqz v2, :cond_2

    .line 261
    sget-boolean v2, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->s_bCompressedWatermarkDataGood:Z

    if-nez v2, :cond_1

    .line 310
    :cond_0
    :goto_0
    return v1

    .line 267
    :cond_1
    invoke-static {}, Lcom/RenderHeads/AVProVideo/AVProMobileWMImage;->CheckWatermarkData()Z

    move-result v2

    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarkDataGood:Z

    .line 268
    iget-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarkDataGood:Z

    if-eqz v2, :cond_0

    .line 276
    :cond_2
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Context:Landroid/content/Context;

    .line 277
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Context:Landroid/content/Context;

    check-cast v1, Landroid/app/Activity;

    move-object v0, v1

    check-cast v0, Landroid/app/Activity;

    .line 279
    .local v0, "activity":Landroid/app/Activity;
    new-instance v1, Landroid/graphics/Point;

    invoke-direct {v1}, Landroid/graphics/Point;-><init>()V

    iput-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkPosition:Landroid/graphics/Point;

    .line 281
    iget-boolean v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarked:Z

    if-eqz v1, :cond_3

    .line 284
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->ChangeWatermarkPosition()V

    .line 289
    new-instance v1, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$1;

    invoke-direct {v1, p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer$1;-><init>(Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;)V

    invoke-virtual {v0, v1}, Landroid/app/Activity;->runOnUiThread(Ljava/lang/Runnable;)V

    .line 310
    :cond_3
    invoke-virtual {p0, p2, p3}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->InitialisePlayer(ZI)Z

    move-result v1

    goto :goto_0
.end method

.method protected abstract InitialisePlayer(ZI)Z
.end method

.method public IsBuffering()Z
    .locals 1

    .prologue
    .line 693
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bIsBuffering:Z

    return v0
.end method

.method public abstract IsFinished()Z
.end method

.method public IsLooping()Z
    .locals 1

    .prologue
    .line 572
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bLooping:Z

    return v0
.end method

.method public IsMuted()Z
    .locals 1

    .prologue
    .line 633
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_AudioMuted:Z

    return v0
.end method

.method public abstract IsPaused()Z
.end method

.method public abstract IsPlaying()Z
.end method

.method public abstract IsSeeking()Z
.end method

.method public MuteAudio(Z)V
    .locals 2
    .param p1, "muted"    # Z

    .prologue
    .line 714
    iput-boolean p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_AudioMuted:Z

    .line 715
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_VideoState:I

    const/4 v1, 0x3

    if-lt v0, v1, :cond_0

    .line 717
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->UpdateAudioVolumes()V

    .line 724
    :goto_0
    return-void

    .line 721
    :cond_0
    sget v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_AudioVolumes:I

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->AddVideoCommandInt(II)V

    goto :goto_0
.end method

.method public OpenVideoFromFile(Ljava/lang/String;JLjava/lang/String;)Z
    .locals 4
    .param p1, "filePath"    # Ljava/lang/String;
    .param p2, "fileOffset"    # J
    .param p4, "httpHeaderJson"    # Ljava/lang/String;

    .prologue
    const/4 v3, 0x0

    const/4 v2, 0x0

    .line 541
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->CloseVideo()V

    .line 544
    const/4 v0, 0x1

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_VideoState:I

    .line 546
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_CreateRenderSurface:Z

    .line 547
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_DestroyRenderSurface:Z

    .line 548
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_AcceptCommands:Z

    .line 550
    const/4 v0, -0x1

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iCurrentAudioTrackIndex:I

    .line 552
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasVideo:Z

    .line 553
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberAudioTracks:I

    .line 554
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasTimedText:Z

    .line 555
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bSourceHasSubtitles:Z

    .line 556
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_fSourceVideoFrameRate:F

    .line 558
    const-wide/16 v0, 0x0

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_DurationMs:J

    .line 559
    iput v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameCount:I

    .line 561
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bIsStream:Z

    .line 562
    iput-boolean v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bIsBuffering:Z

    .line 564
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_fBufferingProgressPercent:F

    .line 566
    invoke-virtual {p0, p1, p2, p3, p4}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->OpenVideoFromFileInternal(Ljava/lang/String;JLjava/lang/String;)Z

    move-result v0

    return v0
.end method

.method protected abstract OpenVideoFromFileInternal(Ljava/lang/String;JLjava/lang/String;)Z
.end method

.method public Pause()V
    .locals 2

    .prologue
    .line 657
    sget v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Pause:I

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->AddVideoCommandInt(II)V

    .line 658
    return-void
.end method

.method public Play()V
    .locals 2

    .prologue
    .line 651
    sget v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Play:I

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->AddVideoCommandInt(II)V

    .line 652
    return-void
.end method

.method protected PlayerRenderUpdate()V
    .locals 0

    .prologue
    .line 470
    return-void
.end method

.method protected PlayerRendererSetup()V
    .locals 0

    .prologue
    .line 466
    return-void
.end method

.method public Render()Z
    .locals 9

    .prologue
    const/4 v8, 0x3

    const/4 v7, 0x1

    const/4 v3, 0x0

    .line 781
    const/4 v2, 0x0

    .line 783
    .local v2, "result":Z
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->PlayerRenderUpdate()V

    .line 786
    iget-boolean v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bDeinitialiseFlagged:Z

    if-eqz v4, :cond_0

    .line 912
    :goto_0
    return v3

    .line 791
    :cond_0
    iget-boolean v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarked:Z

    if-eqz v4, :cond_1

    sget-boolean v4, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->s_bCompressedWatermarkDataGood:Z

    if-eqz v4, :cond_a

    iget-boolean v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarkDataGood:Z

    if-eqz v4, :cond_a

    .line 793
    :cond_1
    iget-boolean v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_DestroyRenderSurface:Z

    if-eqz v4, :cond_3

    .line 795
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    if-eqz v4, :cond_2

    .line 797
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    invoke-virtual {v4}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->DestroyRenderTarget()V

    .line 799
    :cond_2
    iput-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_DestroyRenderSurface:Z

    .line 800
    iput-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_RenderSurfaceCreated:Z

    .line 802
    :cond_3
    iget-boolean v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_CreateRenderSurface:Z

    if-eqz v4, :cond_6

    .line 804
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    if-eqz v4, :cond_4

    .line 806
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    invoke-virtual {v4}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->DestroyRenderTarget()V

    .line 807
    iget-boolean v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bUseFastOesPath:Z

    if-nez v4, :cond_4

    .line 809
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    iget v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Width:I

    iget v6, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Height:I

    invoke-virtual {v4, v5, v6}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->CreateRenderTarget(II)V

    .line 813
    :cond_4
    iput-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_DestroyRenderSurface:Z

    .line 814
    iput-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_CreateRenderSurface:Z

    .line 815
    iput-boolean v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_RenderSurfaceCreated:Z

    .line 818
    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bIsStream:Z

    if-nez v3, :cond_5

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_VideoState:I

    if-lt v3, v8, :cond_5

    .line 820
    iput-boolean v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_AcceptCommands:Z

    .line 821
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_VideoState:I

    const/4 v4, 0x5

    if-eq v3, v4, :cond_5

    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_VideoState:I

    const/4 v4, 0x4

    if-eq v3, v4, :cond_5

    .line 824
    const/4 v3, 0x6

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_VideoState:I

    .line 829
    :cond_5
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_AudioVolume:F

    invoke-virtual {p0, v3}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->SetVolume(F)V

    .line 840
    :goto_1
    monitor-enter p0

    .line 842
    :try_start_0
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v3}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v3

    if-lez v3, :cond_9

    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bVideo_RenderSurfaceCreated:Z

    if-eqz v3, :cond_9

    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    if-eqz v3, :cond_9

    .line 846
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v3}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v0

    .line 848
    .local v0, "iNumFramesAvailable":I
    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bUseFastOesPath:Z

    if-eqz v3, :cond_b

    .line 850
    :goto_2
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v3}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v3

    if-lez v3, :cond_7

    .line 853
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v3}, Landroid/graphics/SurfaceTexture;->updateTexImage()V

    .line 855
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-virtual {v3}, Landroid/graphics/SurfaceTexture;->getTimestamp()J

    move-result-wide v4

    iput-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_TextureTimeStamp:J

    .line 857
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v3}, Ljava/util/concurrent/atomic/AtomicInteger;->decrementAndGet()I

    goto :goto_2

    .line 909
    .end local v0    # "iNumFramesAvailable":I
    :catchall_0
    move-exception v3

    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v3

    .line 833
    :cond_6
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->_mutex:Ljava/util/concurrent/locks/ReentrantLock;

    invoke-virtual {v3}, Ljava/util/concurrent/locks/ReentrantLock;->lock()V

    .line 834
    invoke-direct {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->UpdateCommandQueue()V

    .line 835
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->_mutex:Ljava/util/concurrent/locks/ReentrantLock;

    invoke-virtual {v3}, Ljava/util/concurrent/locks/ReentrantLock;->unlock()V

    goto :goto_1

    .line 859
    .restart local v0    # "iNumFramesAvailable":I
    :cond_7
    :try_start_1
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

    const/4 v4, 0x0

    invoke-virtual {v3, v4}, Ljava/util/concurrent/atomic/AtomicInteger;->set(I)V

    .line 901
    :goto_3
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Width:I

    if-lez v3, :cond_8

    .line 903
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameCount:I

    add-int/2addr v3, v0

    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameCount:I

    .line 904
    invoke-direct {p0, v0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->UpdateDisplayFrameRate(I)V

    .line 907
    :cond_8
    const/4 v2, 0x1

    .line 909
    .end local v0    # "iNumFramesAvailable":I
    :cond_9
    monitor-exit p0

    :cond_a
    move v3, v2

    .line 912
    goto/16 :goto_0

    .line 864
    .restart local v0    # "iNumFramesAvailable":I
    :cond_b
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    invoke-virtual {v3}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->StartRender()V

    .line 867
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

    const/4 v6, 0x0

    invoke-virtual {v5, v6}, Ljava/util/concurrent/atomic/AtomicInteger;->getAndSet(I)I

    move-result v5

    const/4 v6, 0x0

    invoke-virtual {v3, v4, v5, v6}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->Blit(Landroid/graphics/SurfaceTexture;I[F)J

    move-result-wide v4

    iput-wide v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_TextureTimeStamp:J

    .line 872
    iget-boolean v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarked:Z

    if-eqz v3, :cond_c

    .line 874
    const/16 v3, 0x10

    new-array v1, v3, [F

    .line 875
    .local v1, "mtxWM":[F
    const/4 v3, 0x0

    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkScale:F

    aput v4, v1, v3

    .line 876
    const/4 v3, 0x1

    const/4 v4, 0x0

    aput v4, v1, v3

    .line 877
    const/4 v3, 0x2

    const/4 v4, 0x0

    aput v4, v1, v3

    .line 878
    const/4 v3, 0x3

    const/4 v4, 0x0

    aput v4, v1, v3

    .line 879
    const/4 v3, 0x4

    const/4 v4, 0x0

    aput v4, v1, v3

    .line 880
    const/4 v3, 0x5

    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkScale:F

    neg-float v4, v4

    aput v4, v1, v3

    .line 881
    const/4 v3, 0x6

    const/4 v4, 0x0

    aput v4, v1, v3

    .line 882
    const/4 v3, 0x7

    const/4 v4, 0x0

    aput v4, v1, v3

    .line 883
    const/16 v3, 0x8

    const/4 v4, 0x0

    aput v4, v1, v3

    .line 884
    const/16 v3, 0x9

    const/4 v4, 0x0

    aput v4, v1, v3

    .line 885
    const/16 v3, 0xa

    const/high16 v4, 0x3f800000    # 1.0f

    aput v4, v1, v3

    .line 886
    const/16 v3, 0xb

    const/4 v4, 0x0

    aput v4, v1, v3

    .line 887
    const/16 v3, 0xc

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkPosition:Landroid/graphics/Point;

    iget v4, v4, Landroid/graphics/Point;->x:I

    neg-int v4, v4

    int-to-float v4, v4

    aput v4, v1, v3

    .line 888
    const/16 v3, 0xd

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_WatermarkPosition:Landroid/graphics/Point;

    iget v4, v4, Landroid/graphics/Point;->y:I

    int-to-float v4, v4

    aput v4, v1, v3

    .line 889
    const/16 v3, 0xe

    const/4 v4, 0x0

    aput v4, v1, v3

    .line 890
    const/16 v3, 0xf

    const/high16 v4, 0x3f800000    # 1.0f

    aput v4, v1, v3

    .line 892
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Watermark:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    const/4 v4, 0x0

    const/4 v5, 0x0

    invoke-virtual {v3, v4, v5, v1}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->Blit(Landroid/graphics/SurfaceTexture;I[F)J

    .line 896
    .end local v1    # "mtxWM":[F
    :cond_c
    iget-object v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    invoke-virtual {v3}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->EndRender()V
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    goto/16 :goto_3
.end method

.method public RendererSetup(I)V
    .locals 9
    .param p1, "glesVersion"    # I

    .prologue
    const/4 v4, 0x1

    const/4 v1, 0x0

    .line 476
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bDeinitialiseFlagged:Z

    if-eqz v0, :cond_0

    .line 500
    :goto_0
    return-void

    .line 481
    :cond_0
    iput p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iOpenGLVersion:I

    .line 482
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iOpenGLVersion:I

    const/4 v2, 0x2

    if-le v0, v2, :cond_3

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v2, 0x12

    if-lt v0, v2, :cond_3

    move v0, v4

    :goto_1
    iput-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bCanUseGLBindVertexArray:Z

    .line 485
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    if-nez v0, :cond_1

    .line 488
    new-instance v0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    invoke-direct {v0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;-><init>()V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    .line 489
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    const/4 v3, 0x0

    iget-boolean v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bCanUseGLBindVertexArray:Z

    iget-boolean v6, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bUseFastOesPath:Z

    move v2, v1

    invoke-virtual/range {v0 .. v6}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->Setup(II[BZZZ)V

    .line 490
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Video:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    invoke-virtual {v0, v4}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->GetGlTextureHandle(Z)I

    move-result v0

    invoke-direct {p0, v0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->CreateAndBindSinkTexture(I)V

    .line 493
    :cond_1
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarked:Z

    if-eqz v0, :cond_2

    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Watermark:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    if-nez v0, :cond_2

    .line 495
    new-instance v0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    invoke-direct {v0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;-><init>()V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Watermark:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    .line 496
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_GlRender_Watermark:Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;

    const/16 v3, 0xfe

    const/16 v4, 0x8d

    sget-object v5, Lcom/RenderHeads/AVProVideo/AVProMobileWMImage;->s_aImageData:[B

    iget-boolean v7, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bCanUseGLBindVertexArray:Z

    move v6, v1

    move v8, v1

    invoke-virtual/range {v2 .. v8}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo_GlRender;->Setup(II[BZZZ)V

    .line 499
    :cond_2
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->PlayerRendererSetup()V

    goto :goto_0

    :cond_3
    move v0, v1

    .line 482
    goto :goto_1
.end method

.method public Seek(I)V
    .locals 1
    .param p1, "timeMs"    # I

    .prologue
    .line 669
    sget v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Seek:I

    invoke-virtual {p0, v0, p1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->AddVideoCommandInt(II)V

    .line 670
    return-void
.end method

.method public SeekFast(I)V
    .locals 1
    .param p1, "timeMs"    # I

    .prologue
    .line 675
    sget v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_SeekFast:I

    invoke-virtual {p0, v0, p1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->AddVideoCommandInt(II)V

    .line 676
    return-void
.end method

.method public SetAudioPan(F)V
    .locals 2
    .param p1, "pan"    # F

    .prologue
    .line 747
    const/high16 v0, 0x3f800000    # 1.0f

    invoke-static {p1, v0}, Ljava/lang/Math;->min(FF)F

    move-result v0

    const/high16 v1, -0x40800000    # -1.0f

    invoke-static {v0, v1}, Ljava/lang/Math;->max(FF)F

    move-result p1

    .line 750
    iput p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_AudioPan:F

    .line 752
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_VideoState:I

    const/4 v1, 0x3

    if-lt v0, v1, :cond_0

    .line 754
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->UpdateAudioVolumes()V

    .line 761
    :goto_0
    return-void

    .line 758
    :cond_0
    sget v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_AudioVolumes:I

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->AddVideoCommandInt(II)V

    goto :goto_0
.end method

.method public abstract SetAudioTrack(I)V
.end method

.method public SetDeinitialiseFlagged()V
    .locals 1

    .prologue
    .line 377
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bDeinitialiseFlagged:Z

    .line 378
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bDeinitialised:Z

    .line 379
    return-void
.end method

.method public abstract SetFocusEnabled(Z)V
.end method

.method public abstract SetFocusProps(FF)V
.end method

.method public abstract SetFocusRotation(FFFF)V
.end method

.method public abstract SetHeadRotation(FFFF)V
.end method

.method public abstract SetLooping(Z)V
.end method

.method public abstract SetPlaybackRate(F)V
.end method

.method public SetPlayerOptions(ZZ)V
    .locals 1
    .param p1, "useFastOesPath"    # Z
    .param p2, "showPosterFrame"    # Z

    .prologue
    .line 528
    iget-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bWatermarked:Z

    if-nez v0, :cond_0

    .line 530
    iput-boolean p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bUseFastOesPath:Z

    .line 533
    :cond_0
    iput-boolean p2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_bShowPosterFrame:Z

    .line 534
    return-void
.end method

.method public abstract SetPositionTrackingEnabled(Z)V
.end method

.method public SetVolume(F)V
    .locals 2
    .param p1, "volume"    # F

    .prologue
    .line 729
    const/high16 v0, 0x3f800000    # 1.0f

    invoke-static {p1, v0}, Ljava/lang/Math;->min(FF)F

    move-result v0

    const/4 v1, 0x0

    invoke-static {v0, v1}, Ljava/lang/Math;->max(FF)F

    move-result p1

    .line 732
    iput p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_AudioVolume:F

    .line 733
    iget v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_VideoState:I

    const/4 v1, 0x3

    if-lt v0, v1, :cond_0

    .line 735
    invoke-virtual {p0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->UpdateAudioVolumes()V

    .line 742
    :goto_0
    return-void

    .line 739
    :cond_0
    sget v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_AudioVolumes:I

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->AddVideoCommandInt(II)V

    goto :goto_0
.end method

.method public StartExtractFrame()Z
    .locals 6

    .prologue
    const/4 v0, 0x1

    .line 316
    iget-wide v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameArrivalThreadID:J

    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/Thread;->getId()J

    move-result-wide v4

    cmp-long v1, v2, v4

    if-nez v1, :cond_1

    .line 318
    const/4 v0, 0x0

    .line 328
    :cond_0
    :goto_0
    return v0

    .line 321
    :cond_1
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Extracting:Ljava/util/concurrent/atomic/AtomicBoolean;

    invoke-virtual {v1}, Ljava/util/concurrent/atomic/AtomicBoolean;->get()Z

    move-result v1

    if-nez v1, :cond_0

    .line 326
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Extracting:Ljava/util/concurrent/atomic/AtomicBoolean;

    invoke-virtual {v1, v0}, Ljava/util/concurrent/atomic/AtomicBoolean;->set(Z)V

    goto :goto_0
.end method

.method public Stop()V
    .locals 2

    .prologue
    .line 663
    sget v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->VideoCommand_Stop:I

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->AddVideoCommandInt(II)V

    .line 664
    return-void
.end method

.method protected abstract UpdateAudioVolumes()V
.end method

.method protected abstract UpdateLooping()V
.end method

.method protected abstract UpdateVideoMetadata()V
.end method

.method public WaitForExtract()V
    .locals 4

    .prologue
    .line 334
    const/4 v0, 0x0

    .line 336
    .local v0, "iterations":I
    :goto_0
    add-int/lit8 v1, v0, 0x1

    .end local v0    # "iterations":I
    .local v1, "iterations":I
    iget v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_ExtractWaitTimeout:I

    if-ge v0, v2, :cond_0

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Extracting:Ljava/util/concurrent/atomic/AtomicBoolean;

    invoke-virtual {v2}, Ljava/util/concurrent/atomic/AtomicBoolean;->get()Z

    move-result v2

    if-eqz v2, :cond_0

    .line 340
    const-wide/16 v2, 0xa

    :try_start_0
    invoke-static {v2, v3}, Ljava/lang/Thread;->sleep(J)V
    :try_end_0
    .catch Ljava/lang/InterruptedException; {:try_start_0 .. :try_end_0} :catch_0

    move v0, v1

    .line 345
    .end local v1    # "iterations":I
    .restart local v0    # "iterations":I
    goto :goto_0

    .end local v0    # "iterations":I
    .restart local v1    # "iterations":I
    :catch_0
    move-exception v2

    .line 348
    :cond_0
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Extracting:Ljava/util/concurrent/atomic/AtomicBoolean;

    const/4 v3, 0x0

    invoke-virtual {v2, v3}, Ljava/util/concurrent/atomic/AtomicBoolean;->set(Z)V

    .line 349
    return-void
.end method

.method public WaitForNewFrame()V
    .locals 6

    .prologue
    .line 353
    iget v3, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameCount:I

    .line 354
    .local v3, "lastFrameCount":I
    const/4 v1, 0x0

    .line 355
    .local v1, "iterations":I
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v4}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v0

    .line 357
    .local v0, "framesAvailable":I
    :goto_0
    add-int v4, v3, v0

    iget v5, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameCount:I

    if-lt v4, v5, :cond_1

    add-int/lit8 v2, v1, 0x1

    .end local v1    # "iterations":I
    .local v2, "iterations":I
    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_ExtractWaitTimeout:I

    if-ge v1, v4, :cond_0

    .line 359
    iget v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iPlayerIndex:I

    invoke-static {v4}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->RenderPlayer(I)V

    .line 363
    const-wide/16 v4, 0xa

    :try_start_0
    invoke-static {v4, v5}, Ljava/lang/Thread;->sleep(J)V
    :try_end_0
    .catch Ljava/lang/InterruptedException; {:try_start_0 .. :try_end_0} :catch_0

    move v1, v2

    .line 368
    .end local v2    # "iterations":I
    .restart local v1    # "iterations":I
    goto :goto_0

    .end local v1    # "iterations":I
    .restart local v2    # "iterations":I
    :catch_0
    move-exception v4

    :cond_0
    move v1, v2

    .line 371
    .end local v2    # "iterations":I
    .restart local v1    # "iterations":I
    :cond_1
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_Extracting:Ljava/util/concurrent/atomic/AtomicBoolean;

    const/4 v5, 0x0

    invoke-virtual {v4, v5}, Ljava/util/concurrent/atomic/AtomicBoolean;->set(Z)V

    .line 372
    return-void
.end method

.method protected abstract _pause()V
.end method

.method protected abstract _play()V
.end method

.method protected abstract _seek(I)V
.end method

.method protected abstract _seekFast(I)V
.end method

.method protected abstract _stop()V
.end method

.method public onFrameAvailable(Landroid/graphics/SurfaceTexture;)V
    .locals 2
    .param p1, "surfaceTexture"    # Landroid/graphics/SurfaceTexture;

    .prologue
    .line 1008
    monitor-enter p0

    .line 1010
    :try_start_0
    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/Thread;->getId()J

    move-result-wide v0

    iput-wide v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_FrameArrivalThreadID:J

    .line 1011
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->m_iNumberFramesAvailable:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v0}, Ljava/util/concurrent/atomic/AtomicInteger;->incrementAndGet()I

    .line 1012
    monitor-exit p0

    return-void

    :catchall_0
    move-exception v0

    monitor-exit p0
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method
