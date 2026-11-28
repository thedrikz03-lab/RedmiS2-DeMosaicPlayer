.class public Lcom/RenderHeads/AVProVideo/AVProMobileVideo;
.super Ljava/lang/Object;
.source "AVProMobileVideo.java"


# static fields
.field public static final EXOPLAYER:I = 0x2

.field public static final MEDIAPLAYER:I = 0x1

.field public static final kUnityGfxRendererOpenGLES20:I = 0x8

.field public static final kUnityGfxRendererOpenGLES30:I = 0xb

.field private static s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

.field private static s_PreviousContextFail:Z

.field private static s_PreviousDeviceIndex:I


# instance fields
.field private m_Context:Landroid/content/Context;

.field private m_Players:Ljava/util/Map;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Map",
            "<",
            "Ljava/lang/Integer;",
            "Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;",
            ">;"
        }
    .end annotation
.end field

.field private m_Random:Ljava/util/Random;

.field private final m_bWatermarked:Z

.field private m_iOpenGLVersion:I


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 26
    const/4 v0, 0x0

    sput-boolean v0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_PreviousContextFail:Z

    .line 27
    const/4 v0, -0x1

    sput v0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_PreviousDeviceIndex:I

    .line 37
    const/4 v0, 0x0

    sput-object v0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    .line 451
    const-string v0, "AVProLocal"

    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V

    .line 453
    invoke-static {}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->nativeInit()V

    .line 454
    return-void
.end method

.method public constructor <init>()V
    .locals 1

    .prologue
    .line 40
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 29
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_bWatermarked:Z

    .line 41
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Players:Ljava/util/Map;

    .line 43
    new-instance v0, Ljava/util/Random;

    invoke-direct {v0}, Ljava/util/Random;-><init>()V

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Random:Ljava/util/Random;

    .line 44
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Context:Landroid/content/Context;

    .line 45
    const/4 v0, -0x1

    iput v0, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_iOpenGLVersion:I

    .line 47
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v0, :cond_0

    .line 49
    sput-object p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    .line 51
    :cond_0
    return-void
.end method

.method private GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    .locals 3
    .param p1, "playerIndex"    # I

    .prologue
    .line 125
    const/4 v0, 0x0

    .line 126
    .local v0, "returnPlayerClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Players:Ljava/util/Map;

    if-eqz v1, :cond_1

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Players:Ljava/util/Map;

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-interface {v1, v2}, Ljava/util/Map;->containsKey(Ljava/lang/Object;)Z

    move-result v1

    .line 127
    :goto_0
    if-eqz v1, :cond_0

    .line 129
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Players:Ljava/util/Map;

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-interface {v1, v2}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    .end local v0    # "returnPlayerClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    check-cast v0, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    .line 132
    .restart local v0    # "returnPlayerClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    :cond_0
    return-object v0

    .line 126
    :cond_1
    const/4 v1, 0x0

    goto :goto_0
.end method

.method public static RenderPlayer(I)V
    .locals 3
    .param p0, "playerIndex"    # I

    .prologue
    .line 139
    sget-object v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v1, :cond_1

    .line 161
    :cond_0
    :goto_0
    return-void

    .line 144
    :cond_1
    invoke-static {}, Ljavax/microedition/khronos/egl/EGLContext;->getEGL()Ljavax/microedition/khronos/egl/EGL;

    move-result-object v1

    check-cast v1, Ljavax/microedition/khronos/egl/EGL10;

    invoke-interface {v1}, Ljavax/microedition/khronos/egl/EGL10;->eglGetCurrentContext()Ljavax/microedition/khronos/egl/EGLContext;

    move-result-object v1

    sget-object v2, Ljavax/microedition/khronos/egl/EGL10;->EGL_NO_CONTEXT:Ljavax/microedition/khronos/egl/EGLContext;

    invoke-virtual {v1, v2}, Ljava/lang/Object;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_2

    .line 146
    const/4 v1, 0x1

    sput-boolean v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_PreviousContextFail:Z

    goto :goto_0

    .line 149
    :cond_2
    sget-boolean v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_PreviousContextFail:Z

    if-eqz v1, :cond_3

    sget v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_PreviousDeviceIndex:I

    if-ltz v1, :cond_3

    .line 151
    sget v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_PreviousDeviceIndex:I

    invoke-static {v1}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->RendererReset(I)V

    .line 153
    const/4 v1, 0x0

    sput-boolean v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_PreviousContextFail:Z

    .line 156
    :cond_3
    sget-object v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v1, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v0

    .line 157
    .local v0, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v0, :cond_0

    .line 159
    invoke-virtual {v0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->Render()Z

    goto :goto_0
.end method

.method public static RendererDestroyPlayer(I)V
    .locals 2
    .param p0, "playerIndex"    # I

    .prologue
    .line 208
    sget-object v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v1, :cond_1

    .line 218
    :cond_0
    :goto_0
    return-void

    .line 213
    :cond_1
    sget-object v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v1, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v0

    .line 214
    .local v0, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v0, :cond_0

    .line 216
    invoke-virtual {v0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->Deinitialise()V

    goto :goto_0
.end method

.method public static RendererReset(I)V
    .locals 2
    .param p0, "deviceIndex"    # I

    .prologue
    .line 374
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v0, :cond_1

    .line 382
    :cond_0
    return-void

    .line 379
    :cond_1
    sget-object v0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    iget-object v0, v0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Players:Ljava/util/Map;

    invoke-interface {v0}, Ljava/util/Map;->entrySet()Ljava/util/Set;

    move-result-object v0

    invoke-interface {v0}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v0

    if-eqz v0, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/util/Map$Entry;

    .line 380
    invoke-interface {v0}, Ljava/util/Map$Entry;->getKey()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Integer;

    invoke-virtual {v0}, Ljava/lang/Integer;->intValue()I

    move-result v0

    invoke-static {v0, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->RendererSetupPlayer(II)V

    goto :goto_0
.end method

.method public static RendererSetupPlayer(II)V
    .locals 4
    .param p0, "playerIndex"    # I
    .param p1, "iDeviceIndex"    # I

    .prologue
    .line 181
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v2, :cond_1

    .line 201
    :cond_0
    :goto_0
    return-void

    .line 186
    :cond_1
    sput p1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_PreviousDeviceIndex:I

    .line 187
    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "RendererSetupPlayer called with index: "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, " | iDeviceIndex: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    .line 189
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v2, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v1

    .line 190
    .local v1, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v1, :cond_0

    .line 192
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    iget v0, v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_iOpenGLVersion:I

    .line 195
    .local v0, "glesVersion":I
    const/16 v2, 0x8

    if-ne p1, v2, :cond_3

    const/4 v0, 0x2

    .line 199
    :cond_2
    :goto_1
    invoke-virtual {v1, v0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->RendererSetup(I)V

    goto :goto_0

    .line 196
    :cond_3
    const/16 v2, 0xb

    if-ne p1, v2, :cond_2

    const/4 v0, 0x3

    goto :goto_1
.end method

.method public static WaitForNewFramePlayer(I)V
    .locals 2
    .param p0, "playerIndex"    # I

    .prologue
    .line 166
    sget-object v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v1, :cond_1

    .line 176
    :cond_0
    :goto_0
    return-void

    .line 171
    :cond_1
    sget-object v1, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v1, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v0

    .line 172
    .local v0, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v0, :cond_0

    .line 174
    invoke-virtual {v0}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->WaitForNewFrame()V

    goto :goto_0
.end method

.method public static _CanPlay(I)Z
    .locals 3
    .param p0, "playerIndex"    # I

    .prologue
    .line 356
    const/4 v0, 0x0

    .line 358
    .local v0, "bReturn":Z
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v2, :cond_0

    .line 360
    const/4 v2, 0x0

    .line 369
    :goto_0
    return v2

    .line 363
    :cond_0
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v2, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v1

    .line 364
    .local v1, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v1, :cond_1

    .line 366
    invoke-virtual {v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->CanPlay()Z

    move-result v0

    :cond_1
    move v2, v0

    .line 369
    goto :goto_0
.end method

.method public static _GetDuration(I)J
    .locals 6
    .param p0, "playerIndex"    # I

    .prologue
    .line 280
    const-wide/16 v0, 0x0

    .line 282
    .local v0, "iReturn":J
    sget-object v3, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v3, :cond_0

    .line 284
    const-wide/16 v4, 0x0

    .line 293
    :goto_0
    return-wide v4

    .line 287
    :cond_0
    sget-object v3, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v3, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v2

    .line 288
    .local v2, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v2, :cond_1

    .line 290
    invoke-virtual {v2}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->GetDurationMs()J

    move-result-wide v0

    :cond_1
    move-wide v4, v0

    .line 293
    goto :goto_0
.end method

.method public static _GetFrameCount(I)I
    .locals 3
    .param p0, "playerIndex"    # I

    .prologue
    .line 318
    const/4 v0, 0x0

    .line 320
    .local v0, "iReturn":I
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v2, :cond_0

    .line 322
    const/4 v2, 0x0

    .line 331
    :goto_0
    return v2

    .line 325
    :cond_0
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v2, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v1

    .line 326
    .local v1, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v1, :cond_1

    .line 328
    invoke-virtual {v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->GetFrameCount()I

    move-result v0

    :cond_1
    move v2, v0

    .line 331
    goto :goto_0
.end method

.method public static _GetHeight(I)I
    .locals 3
    .param p0, "playerIndex"    # I

    .prologue
    .line 242
    const/4 v0, 0x0

    .line 244
    .local v0, "iReturn":I
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v2, :cond_0

    .line 246
    const/4 v2, 0x0

    .line 255
    :goto_0
    return v2

    .line 249
    :cond_0
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v2, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v1

    .line 250
    .local v1, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v1, :cond_1

    .line 252
    invoke-virtual {v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->GetHeight()I

    move-result v0

    :cond_1
    move v2, v0

    .line 255
    goto :goto_0
.end method

.method public static _GetLastErrorCode(I)I
    .locals 3
    .param p0, "playerIndex"    # I

    .prologue
    .line 299
    const/4 v0, 0x0

    .line 301
    .local v0, "iReturn":I
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v2, :cond_0

    .line 303
    const/4 v2, 0x0

    .line 312
    :goto_0
    return v2

    .line 306
    :cond_0
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v2, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v1

    .line 307
    .local v1, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v1, :cond_1

    .line 309
    invoke-virtual {v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->GetLastErrorCode()I

    move-result v0

    :cond_1
    move v2, v0

    .line 312
    goto :goto_0
.end method

.method public static _GetTextureHandle(I)I
    .locals 3
    .param p0, "playerIndex"    # I

    .prologue
    .line 261
    const/4 v0, 0x0

    .line 263
    .local v0, "iReturn":I
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v2, :cond_0

    .line 265
    const/4 v2, 0x0

    .line 274
    :goto_0
    return v2

    .line 268
    :cond_0
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v2, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v1

    .line 269
    .local v1, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v1, :cond_1

    .line 271
    invoke-virtual {v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->GetTextureHandle()I

    move-result v0

    :cond_1
    move v2, v0

    .line 274
    goto :goto_0
.end method

.method public static _GetVideoDisplayRate(I)F
    .locals 3
    .param p0, "playerIndex"    # I

    .prologue
    .line 337
    const/4 v0, 0x0

    .line 339
    .local v0, "fReturn":F
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v2, :cond_0

    .line 341
    const/4 v2, 0x0

    .line 350
    :goto_0
    return v2

    .line 344
    :cond_0
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v2, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v1

    .line 345
    .local v1, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v1, :cond_1

    .line 347
    invoke-virtual {v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->GetDisplayRate()F

    move-result v0

    :cond_1
    move v2, v0

    .line 350
    goto :goto_0
.end method

.method public static _GetWidth(I)I
    .locals 3
    .param p0, "playerIndex"    # I

    .prologue
    .line 223
    const/4 v0, 0x0

    .line 225
    .local v0, "iReturn":I
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-nez v2, :cond_0

    .line 227
    const/4 v2, 0x0

    .line 236
    :goto_0
    return v2

    .line 230
    :cond_0
    sget-object v2, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    invoke-direct {v2, p0}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->GetAVProClassForPlayerIndex(I)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    move-result-object v1

    .line 231
    .local v1, "theClass":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    if-eqz v1, :cond_1

    .line 233
    invoke-virtual {v1}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->GetWidth()I

    move-result v0

    :cond_1
    move v2, v0

    .line 236
    goto :goto_0
.end method

.method private static getGlVersionFromDeviceConfig(Landroid/content/Context;)I
    .locals 5
    .param p0, "context"    # Landroid/content/Context;

    .prologue
    .line 386
    const/4 v2, 0x1

    .line 388
    .local v2, "iReturn":I
    if-eqz p0, :cond_0

    .line 390
    const-string v3, "activity"

    invoke-virtual {p0, v3}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    check-cast v3, Landroid/app/ActivityManager;

    move-object v0, v3

    check-cast v0, Landroid/app/ActivityManager;

    .line 391
    .local v0, "activityManager":Landroid/app/ActivityManager;
    if-eqz v0, :cond_0

    .line 393
    invoke-virtual {v0}, Landroid/app/ActivityManager;->getDeviceConfigurationInfo()Landroid/content/pm/ConfigurationInfo;

    move-result-object v1

    .line 394
    .local v1, "configInfo":Landroid/content/pm/ConfigurationInfo;
    if-eqz v1, :cond_0

    .line 396
    iget v3, v1, Landroid/content/pm/ConfigurationInfo;->reqGlEsVersion:I

    const/high16 v4, 0x30000

    if-lt v3, v4, :cond_1

    .line 398
    const/4 v2, 0x3

    .line 408
    .end local v0    # "activityManager":Landroid/app/ActivityManager;
    .end local v1    # "configInfo":Landroid/content/pm/ConfigurationInfo;
    :cond_0
    :goto_0
    return v2

    .line 400
    .restart local v0    # "activityManager":Landroid/app/ActivityManager;
    .restart local v1    # "configInfo":Landroid/content/pm/ConfigurationInfo;
    :cond_1
    iget v3, v1, Landroid/content/pm/ConfigurationInfo;->reqGlEsVersion:I

    const/high16 v4, 0x20000

    if-lt v3, v4, :cond_0

    .line 402
    const/4 v2, 0x2

    goto :goto_0
.end method

.method private static getMajorVersion(I)I
    .locals 1
    .param p0, "glEsVersion"    # I

    .prologue
    .line 442
    const/high16 v0, -0x10000

    and-int/2addr v0, p0

    shr-int/lit8 v0, v0, 0x10

    return v0
.end method

.method private static getVersionFromPackageManager(Landroid/content/Context;)I
    .locals 6
    .param p0, "context"    # Landroid/content/Context;

    .prologue
    const/4 v2, 0x1

    .line 413
    if-eqz p0, :cond_0

    .line 415
    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v3

    .line 416
    invoke-virtual {v3}, Landroid/content/pm/PackageManager;->getSystemAvailableFeatures()[Landroid/content/pm/FeatureInfo;

    move-result-object v1

    .line 417
    .local v1, "featureInfos":[Landroid/content/pm/FeatureInfo;
    if-eqz v1, :cond_0

    array-length v3, v1

    if-lez v3, :cond_0

    .line 419
    array-length v4, v1

    const/4 v3, 0x0

    :goto_0
    if-ge v3, v4, :cond_0

    aget-object v0, v1, v3

    .line 422
    .local v0, "featureInfo":Landroid/content/pm/FeatureInfo;
    iget-object v5, v0, Landroid/content/pm/FeatureInfo;->name:Ljava/lang/String;

    if-nez v5, :cond_1

    .line 424
    iget v3, v0, Landroid/content/pm/FeatureInfo;->reqGlEsVersion:I

    if-eqz v3, :cond_0

    .line 426
    iget v2, v0, Landroid/content/pm/FeatureInfo;->reqGlEsVersion:I

    invoke-static {v2}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->getMajorVersion(I)I

    move-result v2

    .line 437
    .end local v0    # "featureInfo":Landroid/content/pm/FeatureInfo;
    .end local v1    # "featureInfos":[Landroid/content/pm/FeatureInfo;
    :cond_0
    return v2

    .line 419
    .restart local v0    # "featureInfo":Landroid/content/pm/FeatureInfo;
    .restart local v1    # "featureInfos":[Landroid/content/pm/FeatureInfo;
    :cond_1
    add-int/lit8 v3, v3, 0x1

    goto :goto_0
.end method

.method private static native nativeInit()V
.end method


# virtual methods
.method public CreatePlayer(IZI)Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    .locals 8
    .param p1, "api"    # I
    .param p2, "enableAudio360"    # Z
    .param p3, "audio360Channels"    # I

    .prologue
    const/4 v7, 0x0

    const/4 v4, 0x0

    .line 85
    sget-object v5, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->s_Interface:Lcom/RenderHeads/AVProVideo/AVProMobileVideo;

    if-eq v5, p0, :cond_1

    .line 117
    :cond_0
    :goto_0
    return-object v4

    .line 90
    :cond_1
    const/4 v2, -0x1

    .line 92
    .local v2, "index":I
    const/4 v1, 0x0

    .local v1, "i":I
    :goto_1
    const/16 v5, 0x100

    if-ge v1, v5, :cond_2

    .line 93
    iget-object v5, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Players:Ljava/util/Map;

    invoke-static {v1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v6

    invoke-interface {v5, v6}, Ljava/util/Map;->containsKey(Ljava/lang/Object;)Z

    move-result v5

    if-nez v5, :cond_3

    .line 94
    move v2, v1

    .line 99
    :cond_2
    if-ltz v2, :cond_0

    .line 104
    packed-switch p1, :pswitch_data_0

    goto :goto_0

    .line 107
    :pswitch_0
    new-instance v3, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Random:Ljava/util/Random;

    invoke-direct {v3, v2, v7, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoMediaPlayer;-><init>(IZLjava/util/Random;)V

    .line 108
    .local v3, "mediaplayer":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Context:Landroid/content/Context;

    invoke-virtual {v3, v4, p2, p3}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->Initialise(Landroid/content/Context;ZI)Z

    .line 109
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Players:Ljava/util/Map;

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v5

    invoke-interface {v4, v5, v3}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 110
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Players:Ljava/util/Map;

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v5

    invoke-interface {v4, v5}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v4

    check-cast v4, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    goto :goto_0

    .line 92
    .end local v3    # "mediaplayer":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    :cond_3
    add-int/lit8 v1, v1, 0x1

    goto :goto_1

    .line 112
    :pswitch_1
    new-instance v0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Random:Ljava/util/Random;

    invoke-direct {v0, v2, v7, v4}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;-><init>(IZLjava/util/Random;)V

    .line 113
    .local v0, "exoplayer":Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Context:Landroid/content/Context;

    invoke-virtual {v0, v4, p2, p3}, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;->Initialise(Landroid/content/Context;ZI)Z

    .line 114
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Players:Ljava/util/Map;

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v5

    invoke-interface {v4, v5, v0}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 115
    iget-object v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Players:Ljava/util/Map;

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v5

    invoke-interface {v4, v5}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v4

    check-cast v4, Lcom/RenderHeads/AVProVideo/AVProVideoPlayer;

    goto :goto_0

    .line 104
    nop

    :pswitch_data_0
    .packed-switch 0x1
        :pswitch_0
        :pswitch_1
    .end packed-switch
.end method

.method public GetPluginVersion()Ljava/lang/String;
    .locals 1

    .prologue
    .line 74
    const-string v0, "1.7.2"

    .line 79
    return-object v0
.end method

.method public SetContext(Landroid/content/Context;)V
    .locals 5
    .param p1, "context"    # Landroid/content/Context;

    .prologue
    const/4 v4, 0x3

    const/4 v3, 0x2

    .line 56
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Context:Landroid/content/Context;

    .line 58
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Context:Landroid/content/Context;

    invoke-static {v2}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->getVersionFromPackageManager(Landroid/content/Context;)I

    move-result v1

    .line 59
    .local v1, "iPackageManagerOpenGLESVersion":I
    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_Context:Landroid/content/Context;

    invoke-static {v2}, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->getGlVersionFromDeviceConfig(Landroid/content/Context;)I

    move-result v0

    .line 60
    .local v0, "iDeviceInfoOpenGLESVersion":I
    if-lt v1, v4, :cond_1

    if-lt v0, v4, :cond_1

    .line 62
    iput v4, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_iOpenGLVersion:I

    .line 69
    :cond_0
    :goto_0
    return-void

    .line 64
    :cond_1
    if-lt v1, v3, :cond_0

    if-lt v0, v3, :cond_0

    .line 66
    iput v3, p0, Lcom/RenderHeads/AVProVideo/AVProMobileVideo;->m_iOpenGLVersion:I

    goto :goto_0
.end method
