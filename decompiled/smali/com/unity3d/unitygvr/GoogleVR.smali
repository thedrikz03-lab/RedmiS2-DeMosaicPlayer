.class public Lcom/unity3d/unitygvr/GoogleVR;
.super Ljava/lang/Object;
.source "GoogleVR.java"


# static fields
.field private static final FRAME_AVAILABLE:I = 0x7ffffffd

.field private static final GOOGLE_VR_MESSAGE:I = 0x2121f

.field private static final SURFACE_AVAILABLE:I = 0x7ffffffe

.field private static final TAG:Ljava/lang/String; = "Unity"


# instance fields
.field private mActivity:Landroid/app/Activity;

.field private mContext:Landroid/content/Context;

.field private mDispatchHandler:Landroid/os/Handler;

.field private mGvrApi:Lcom/google/vr/ndk/base/GvrApi;

.field private mGvrGlView:Landroid/view/SurfaceView;

.field private mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

.field private mGvrLoaded:Z

.field private mGvrUiLayout:Lcom/google/vr/ndk/base/GvrUiLayout;

.field private mGvrVideoSurface:Landroid/view/Surface;

.field private mIsDaydream:Z


# direct methods
.method public constructor <init>()V
    .locals 2

    .prologue
    const/4 v1, 0x0

    const/4 v0, 0x0

    .line 45
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 27
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrApi:Lcom/google/vr/ndk/base/GvrApi;

    .line 28
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    .line 29
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrUiLayout:Lcom/google/vr/ndk/base/GvrUiLayout;

    .line 30
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrGlView:Landroid/view/SurfaceView;

    .line 31
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrVideoSurface:Landroid/view/Surface;

    .line 33
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mActivity:Landroid/app/Activity;

    .line 34
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mContext:Landroid/content/Context;

    .line 35
    iput-boolean v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLoaded:Z

    .line 36
    iput-boolean v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mIsDaydream:Z

    .line 38
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mDispatchHandler:Landroid/os/Handler;

    .line 46
    return-void
.end method

.method static synthetic access$002(Lcom/unity3d/unitygvr/GoogleVR;Landroid/view/Surface;)Landroid/view/Surface;
    .locals 0
    .param p0, "x0"    # Lcom/unity3d/unitygvr/GoogleVR;
    .param p1, "x1"    # Landroid/view/Surface;

    .prologue
    .line 23
    iput-object p1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrVideoSurface:Landroid/view/Surface;

    return-object p1
.end method

.method static synthetic access$100(Lcom/unity3d/unitygvr/GoogleVR;Landroid/view/Surface;)V
    .locals 0
    .param p0, "x0"    # Lcom/unity3d/unitygvr/GoogleVR;
    .param p1, "x1"    # Landroid/view/Surface;

    .prologue
    .line 23
    invoke-direct {p0, p1}, Lcom/unity3d/unitygvr/GoogleVR;->notifySurfaceAvaialble(Landroid/view/Surface;)V

    return-void
.end method

.method static synthetic access$200(Lcom/unity3d/unitygvr/GoogleVR;)V
    .locals 0
    .param p0, "x0"    # Lcom/unity3d/unitygvr/GoogleVR;

    .prologue
    .line 23
    invoke-direct {p0}, Lcom/unity3d/unitygvr/GoogleVR;->notifyFrameAvaialable()V

    return-void
.end method

.method private loadGvrLibrary()Z
    .locals 2

    .prologue
    .line 223
    iget-boolean v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLoaded:Z

    if-nez v0, :cond_0

    .line 225
    const-string v0, "gvr"

    invoke-direct {p0, v0}, Lcom/unity3d/unitygvr/GoogleVR;->loadLibrary(Ljava/lang/String;)Z

    move-result v0

    iput-boolean v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLoaded:Z

    .line 226
    iget-boolean v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLoaded:Z

    if-nez v0, :cond_0

    .line 227
    const-string v0, "Unity"

    const-string v1, "Unable to load Google GVR Library."

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 230
    :cond_0
    iget-boolean v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLoaded:Z

    return v0
.end method

.method private loadLibrary(Ljava/lang/String;)Z
    .locals 1
    .param p1, "libName"    # Ljava/lang/String;

    .prologue
    .line 218
    invoke-static {p1}, Lcom/unity3d/unitygvr/GoogleVR;->loadLibraryStatic(Ljava/lang/String;)Z

    move-result v0

    return v0
.end method

.method private static loadLibraryStatic(Ljava/lang/String;)Z
    .locals 5
    .param p0, "libName"    # Ljava/lang/String;

    .prologue
    const/4 v1, 0x0

    .line 201
    :try_start_0
    invoke-static {p0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/UnsatisfiedLinkError; {:try_start_0 .. :try_end_0} :catch_0
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_0} :catch_1

    .line 213
    const/4 v1, 0x1

    :goto_0
    return v1

    .line 203
    :catch_0
    move-exception v0

    .line 205
    .local v0, "ex":Ljava/lang/UnsatisfiedLinkError;
    const-string v2, "Unity"

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Unable to find "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-static {v2, v3}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0

    .line 208
    .end local v0    # "ex":Ljava/lang/UnsatisfiedLinkError;
    :catch_1
    move-exception v0

    .line 210
    .local v0, "ex":Ljava/lang/Exception;
    const-string v2, "Unity"

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Unknown error "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-static {v2, v3}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0
.end method

.method private notifyFrameAvaialable()V
    .locals 5

    .prologue
    .line 244
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mDispatchHandler:Landroid/os/Handler;

    if-eqz v1, :cond_0

    .line 246
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mDispatchHandler:Landroid/os/Handler;

    const v2, 0x2121f

    const v3, 0x7ffffffd

    const/4 v4, 0x0

    invoke-virtual {v1, v2, v3, v4}, Landroid/os/Handler;->obtainMessage(III)Landroid/os/Message;

    move-result-object v0

    .line 247
    .local v0, "msg":Landroid/os/Message;
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mDispatchHandler:Landroid/os/Handler;

    invoke-virtual {v1, v0}, Landroid/os/Handler;->sendMessage(Landroid/os/Message;)Z

    .line 249
    .end local v0    # "msg":Landroid/os/Message;
    :cond_0
    return-void
.end method

.method private notifySurfaceAvaialble(Landroid/view/Surface;)V
    .locals 5
    .param p1, "surface"    # Landroid/view/Surface;

    .prologue
    .line 235
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mDispatchHandler:Landroid/os/Handler;

    if-eqz v1, :cond_0

    .line 237
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mDispatchHandler:Landroid/os/Handler;

    const v2, 0x2121f

    const v3, 0x7ffffffe

    const/4 v4, 0x0

    invoke-virtual {v1, v2, v3, v4, p1}, Landroid/os/Handler;->obtainMessage(IIILjava/lang/Object;)Landroid/os/Message;

    move-result-object v0

    .line 238
    .local v0, "msg":Landroid/os/Message;
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mDispatchHandler:Landroid/os/Handler;

    invoke-virtual {v1, v0}, Landroid/os/Handler;->sendMessage(Landroid/os/Message;)Z

    .line 240
    .end local v0    # "msg":Landroid/os/Message;
    :cond_0
    return-void
.end method


# virtual methods
.method public deinitialize()V
    .locals 2

    .prologue
    const/4 v1, 0x0

    const/4 v0, 0x0

    .line 75
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrApi:Lcom/google/vr/ndk/base/GvrApi;

    .line 76
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    .line 77
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrUiLayout:Lcom/google/vr/ndk/base/GvrUiLayout;

    .line 78
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrGlView:Landroid/view/SurfaceView;

    .line 80
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mActivity:Landroid/app/Activity;

    .line 81
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mContext:Landroid/content/Context;

    .line 82
    iput-boolean v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLoaded:Z

    .line 83
    iput-boolean v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mIsDaydream:Z

    .line 84
    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrVideoSurface:Landroid/view/Surface;

    .line 85
    return-void
.end method

.method public enable(Z)Z
    .locals 2
    .param p1, "enabled"    # Z

    .prologue
    .line 163
    iget-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mContext:Landroid/content/Context;

    if-nez v0, :cond_0

    .line 165
    const-string v0, "Unity"

    const-string v1, "Google VR is in an invalid state. Failing enable."

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 166
    const/4 v0, 0x0

    .line 171
    :goto_0
    return v0

    .line 169
    :cond_0
    iget-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mActivity:Landroid/app/Activity;

    invoke-static {v0, p1}, Lcom/google/vr/ndk/base/AndroidCompat;->setVrModeEnabled(Landroid/app/Activity;Z)Z

    .line 171
    const/4 v0, 0x1

    goto :goto_0
.end method

.method public getGvrLayout()Lcom/google/vr/ndk/base/GvrLayout;
    .locals 1

    .prologue
    .line 50
    iget-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    return-object v0
.end method

.method public getVideoSurface()Landroid/view/Surface;
    .locals 1

    .prologue
    .line 194
    iget-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrVideoSurface:Landroid/view/Surface;

    return-object v0
.end method

.method public getVideoSurfaceId()I
    .locals 2

    .prologue
    .line 182
    const/4 v0, -0x1

    .line 184
    .local v0, "ret":I
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    if-eqz v1, :cond_0

    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrVideoSurface:Landroid/view/Surface;

    if-eqz v1, :cond_0

    .line 186
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    invoke-virtual {v1}, Lcom/google/vr/ndk/base/GvrLayout;->getAsyncReprojectionVideoSurfaceId()I

    move-result v0

    .line 189
    :cond_0
    return v0
.end method

.method public initialize(Landroid/app/Activity;Landroid/content/Context;Landroid/view/SurfaceView;ZLandroid/os/Handler;)Z
    .locals 2
    .param p1, "activity"    # Landroid/app/Activity;
    .param p2, "context"    # Landroid/content/Context;
    .param p3, "glView"    # Landroid/view/SurfaceView;
    .param p4, "isDaydream"    # Z
    .param p5, "dispatchHandler"    # Landroid/os/Handler;

    .prologue
    .line 55
    iget-boolean v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLoaded:Z

    if-eqz v0, :cond_0

    .line 56
    const/4 v0, 0x1

    .line 70
    :goto_0
    return v0

    .line 58
    :cond_0
    if-eqz p1, :cond_1

    if-eqz p2, :cond_1

    if-nez p3, :cond_2

    .line 60
    :cond_1
    const-string v0, "Unity"

    const-string v1, "One or more parameters were invalid when trying to initialize GoogleVR."

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 61
    const/4 v0, 0x0

    goto :goto_0

    .line 64
    :cond_2
    iput-object p1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mActivity:Landroid/app/Activity;

    .line 65
    iput-object p2, p0, Lcom/unity3d/unitygvr/GoogleVR;->mContext:Landroid/content/Context;

    .line 66
    iput-object p3, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrGlView:Landroid/view/SurfaceView;

    .line 67
    iput-boolean p4, p0, Lcom/unity3d/unitygvr/GoogleVR;->mIsDaydream:Z

    .line 68
    iput-object p5, p0, Lcom/unity3d/unitygvr/GoogleVR;->mDispatchHandler:Landroid/os/Handler;

    .line 70
    invoke-direct {p0}, Lcom/unity3d/unitygvr/GoogleVR;->loadGvrLibrary()Z

    move-result v0

    goto :goto_0
.end method

.method public load(ZZZZZLjava/lang/Runnable;)J
    .locals 7
    .param p1, "enableAsynchronousProjection"    # Z
    .param p2, "enableSustainedPerformanceMode"    # Z
    .param p3, "enableTransitionView"    # Z
    .param p4, "enableVideoLayer"    # Z
    .param p5, "useProtectedMemory"    # Z
    .param p6, "closeButtonHandler"    # Ljava/lang/Runnable;

    .prologue
    const/4 v6, 0x1

    const-wide/16 v2, 0x0

    .line 89
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mActivity:Landroid/app/Activity;

    if-eqz v1, :cond_0

    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mContext:Landroid/content/Context;

    if-nez v1, :cond_2

    .line 91
    :cond_0
    const-string v1, "Unity"

    const-string v4, "Google VR is in an invalid state. Failing load"

    invoke-static {v1, v4}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 146
    :cond_1
    :goto_0
    return-wide v2

    .line 96
    :cond_2
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    if-nez v1, :cond_1

    .line 99
    new-instance v1, Lcom/google/vr/ndk/base/GvrLayout;

    iget-object v4, p0, Lcom/unity3d/unitygvr/GoogleVR;->mContext:Landroid/content/Context;

    invoke-direct {v1, v4}, Lcom/google/vr/ndk/base/GvrLayout;-><init>(Landroid/content/Context;)V

    iput-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    .line 100
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    iget-object v4, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrGlView:Landroid/view/SurfaceView;

    invoke-virtual {v1, v4}, Lcom/google/vr/ndk/base/GvrLayout;->setPresentationView(Landroid/view/View;)V

    .line 102
    if-eqz p1, :cond_5

    .line 104
    if-eqz p4, :cond_3

    .line 106
    new-instance v0, Lcom/unity3d/unitygvr/GoogleVR$1;

    invoke-direct {v0, p0}, Lcom/unity3d/unitygvr/GoogleVR$1;-><init>(Lcom/unity3d/unitygvr/GoogleVR;)V

    .line 120
    .local v0, "videoSurfaceListener":Lcom/google/vr/ndk/base/GvrLayout$ExternalSurfaceListener;
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    new-instance v4, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v5

    invoke-direct {v4, v5}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    invoke-virtual {v1, v0, v4, p5}, Lcom/google/vr/ndk/base/GvrLayout;->enableAsyncReprojectionVideoSurface(Lcom/google/vr/ndk/base/GvrLayout$ExternalSurfaceListener;Landroid/os/Handler;Z)Z

    .line 123
    .end local v0    # "videoSurfaceListener":Lcom/google/vr/ndk/base/GvrLayout$ExternalSurfaceListener;
    :cond_3
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    invoke-virtual {v1, v6}, Lcom/google/vr/ndk/base/GvrLayout;->setAsyncReprojectionEnabled(Z)Z

    move-result v1

    if-nez v1, :cond_4

    .line 125
    const-string v1, "Unity"

    const-string v4, "Error Enabling Async Projection. Aborting load operation."

    invoke-static {v1, v4}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0

    .line 129
    :cond_4
    if-eqz p2, :cond_5

    .line 131
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mActivity:Landroid/app/Activity;

    invoke-static {v1, v6}, Lcom/google/vr/ndk/base/AndroidCompat;->setSustainedPerformanceMode(Landroid/app/Activity;Z)V

    .line 135
    :cond_5
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    invoke-virtual {v1}, Lcom/google/vr/ndk/base/GvrLayout;->getUiLayout()Lcom/google/vr/ndk/base/GvrUiLayout;

    move-result-object v1

    iput-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrUiLayout:Lcom/google/vr/ndk/base/GvrUiLayout;

    .line 137
    if-eqz p6, :cond_6

    .line 138
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrUiLayout:Lcom/google/vr/ndk/base/GvrUiLayout;

    invoke-virtual {v1, p6}, Lcom/google/vr/ndk/base/GvrUiLayout;->setCloseButtonListener(Ljava/lang/Runnable;)V

    .line 140
    :cond_6
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrUiLayout:Lcom/google/vr/ndk/base/GvrUiLayout;

    invoke-virtual {v1, p3}, Lcom/google/vr/ndk/base/GvrUiLayout;->setTransitionViewEnabled(Z)V

    .line 142
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    invoke-virtual {v1}, Lcom/google/vr/ndk/base/GvrLayout;->getGvrApi()Lcom/google/vr/ndk/base/GvrApi;

    move-result-object v1

    iput-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrApi:Lcom/google/vr/ndk/base/GvrApi;

    .line 143
    iget-object v1, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrApi:Lcom/google/vr/ndk/base/GvrApi;

    invoke-virtual {v1}, Lcom/google/vr/ndk/base/GvrApi;->getNativeGvrContext()J

    move-result-wide v2

    goto :goto_0
.end method

.method public pause()V
    .locals 1

    .prologue
    .line 151
    iget-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    invoke-virtual {v0}, Lcom/google/vr/ndk/base/GvrLayout;->onPause()V

    .line 152
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrVideoSurface:Landroid/view/Surface;

    .line 154
    return-void
.end method

.method public resume()V
    .locals 1

    .prologue
    .line 158
    iget-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    invoke-virtual {v0}, Lcom/google/vr/ndk/base/GvrLayout;->onResume()V

    .line 159
    return-void
.end method

.method public unload()Z
    .locals 1

    .prologue
    .line 176
    iget-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR;->mGvrLayout:Lcom/google/vr/ndk/base/GvrLayout;

    invoke-virtual {v0}, Lcom/google/vr/ndk/base/GvrLayout;->shutdown()V

    .line 177
    const/4 v0, 0x1

    return v0
.end method
