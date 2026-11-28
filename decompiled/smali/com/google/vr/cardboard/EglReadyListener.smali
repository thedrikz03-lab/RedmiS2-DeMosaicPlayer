.class public Lcom/google/vr/cardboard/EglReadyListener;
.super Ljava/lang/Object;
.source "SourceFile"


# annotations
.annotation build Lcom/google/vr/cardboard/UsedByNative;
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/vr/cardboard/EglReadyListener$EventListener;
    }
.end annotation


# static fields
.field private static final DEFAULT_GL_MAJOR_VERSION:I = 0x2

.field private static final GL_CONTEXT_FLAGS:I = 0x821e

.field private static final TAG:Ljava/lang/String; = "EglReadyListener"


# instance fields
.field private final contextInfoLock:Ljava/lang/Object;

.field private volatile eglContext:Ljavax/microedition/khronos/egl/EGLContext;

.field private volatile eglContextFlags:I

.field private volatile glVersion:I

.field private volatile listener:Lcom/google/vr/cardboard/EglReadyListener$EventListener;

.field private final listenerLock:Ljava/lang/Object;


# direct methods
.method public constructor <init>()V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    const/4 v0, 0x2

    iput v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->glVersion:I

    .line 3
    new-instance v0, Ljava/lang/Object;

    invoke-direct {v0}, Ljava/lang/Object;-><init>()V

    iput-object v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->contextInfoLock:Ljava/lang/Object;

    .line 4
    new-instance v0, Ljava/lang/Object;

    invoke-direct {v0}, Ljava/lang/Object;-><init>()V

    iput-object v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->listenerLock:Ljava/lang/Object;

    return-void
.end method

.method public static parseVersionString(Ljava/lang/String;)I
    .locals 3

    .prologue
    const/4 v0, 0x2

    .line 34
    if-nez p0, :cond_0

    .line 35
    const-string v1, "EglReadyListener"

    const-string v2, "Unable to determine the OpenGL major version."

    invoke-static {v1, v2}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 45
    :goto_0
    return v0

    .line 37
    :cond_0
    const/16 v1, 0x2e

    invoke-virtual {p0, v1}, Ljava/lang/String;->indexOf(I)I

    move-result v1

    .line 38
    if-gtz v1, :cond_1

    .line 39
    const-string v1, "EglReadyListener"

    const-string v2, "Unable to determine the OpenGL major version."

    invoke-static {v1, v2}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0

    .line 41
    :cond_1
    add-int/lit8 v1, v1, -0x1

    invoke-virtual {p0, v1}, Ljava/lang/String;->charAt(I)C

    move-result v1

    invoke-static {v1}, Ljava/lang/Character;->getNumericValue(C)I

    move-result v1

    .line 42
    if-gez v1, :cond_2

    .line 43
    const-string v1, "EglReadyListener"

    const-string v2, "Unable to determine the OpenGL major version."

    invoke-static {v1, v2}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0

    :cond_2
    move v0, v1

    .line 45
    goto :goto_0
.end method


# virtual methods
.method public clearContext()V
    .locals 2

    .prologue
    .line 26
    iget-object v1, p0, Lcom/google/vr/cardboard/EglReadyListener;->contextInfoLock:Ljava/lang/Object;

    monitor-enter v1

    .line 27
    const/4 v0, 0x0

    :try_start_0
    iput-object v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->eglContext:Ljavax/microedition/khronos/egl/EGLContext;

    .line 28
    const/4 v0, 0x2

    iput v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->glVersion:I

    .line 29
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->eglContextFlags:I

    .line 30
    monitor-exit v1

    return-void

    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public getEGLContext()Ljavax/microedition/khronos/egl/EGLContext;
    .locals 1

    .prologue
    .line 31
    iget-object v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->eglContext:Ljavax/microedition/khronos/egl/EGLContext;

    return-object v0
.end method

.method public getEGLContextFlags()I
    .locals 1

    .prologue
    .line 32
    iget v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->eglContextFlags:I

    return v0
.end method

.method public getGLVersion()I
    .locals 1

    .prologue
    .line 33
    iget v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->glVersion:I

    return v0
.end method

.method public onEglReady()V
    .locals 4
    .annotation build Lcom/google/vr/cardboard/UsedByNative;
    .end annotation

    .prologue
    .line 11
    iget-object v1, p0, Lcom/google/vr/cardboard/EglReadyListener;->contextInfoLock:Ljava/lang/Object;

    monitor-enter v1

    .line 12
    :try_start_0
    invoke-static {}, Ljavax/microedition/khronos/egl/EGLContext;->getEGL()Ljavax/microedition/khronos/egl/EGL;

    move-result-object v0

    check-cast v0, Ljavax/microedition/khronos/egl/EGL10;

    invoke-interface {v0}, Ljavax/microedition/khronos/egl/EGL10;->eglGetCurrentContext()Ljavax/microedition/khronos/egl/EGLContext;

    move-result-object v0

    iput-object v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->eglContext:Ljavax/microedition/khronos/egl/EGLContext;

    .line 13
    iget-object v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->eglContext:Ljavax/microedition/khronos/egl/EGLContext;

    if-eqz v0, :cond_0

    iget-object v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->eglContext:Ljavax/microedition/khronos/egl/EGLContext;

    sget-object v2, Ljavax/microedition/khronos/egl/EGL10;->EGL_NO_CONTEXT:Ljavax/microedition/khronos/egl/EGLContext;

    if-ne v0, v2, :cond_1

    .line 14
    :cond_0
    const-string v0, "EglReadyListener"

    const-string v2, "Unable to obtain the application\'s OpenGL context."

    invoke-static {v0, v2}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 15
    :cond_1
    const/16 v0, 0x1f02

    invoke-static {v0}, Landroid/opengl/GLES20;->glGetString(I)Ljava/lang/String;

    move-result-object v0

    .line 16
    invoke-static {v0}, Lcom/google/vr/cardboard/EglReadyListener;->parseVersionString(Ljava/lang/String;)I

    move-result v0

    iput v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->glVersion:I

    .line 17
    const/4 v0, 0x1

    new-array v0, v0, [I

    .line 18
    const v2, 0x821e

    const/4 v3, 0x0

    invoke-static {v2, v0, v3}, Landroid/opengl/GLES20;->glGetIntegerv(I[II)V

    .line 19
    invoke-static {}, Landroid/opengl/GLES20;->glGetError()I

    .line 20
    const/4 v2, 0x0

    aget v0, v0, v2

    iput v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->eglContextFlags:I

    .line 21
    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 22
    iget-object v1, p0, Lcom/google/vr/cardboard/EglReadyListener;->listenerLock:Ljava/lang/Object;

    monitor-enter v1

    .line 23
    :try_start_1
    iget-object v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->listener:Lcom/google/vr/cardboard/EglReadyListener$EventListener;

    if-eqz v0, :cond_2

    .line 24
    iget-object v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->listener:Lcom/google/vr/cardboard/EglReadyListener$EventListener;

    invoke-interface {v0}, Lcom/google/vr/cardboard/EglReadyListener$EventListener;->onEglReady()V

    .line 25
    :cond_2
    monitor-exit v1
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_1

    return-void

    .line 21
    :catchall_0
    move-exception v0

    :try_start_2
    monitor-exit v1
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_0

    throw v0

    .line 25
    :catchall_1
    move-exception v0

    :try_start_3
    monitor-exit v1
    :try_end_3
    .catchall {:try_start_3 .. :try_end_3} :catchall_1

    throw v0
.end method

.method public releaseEventListener()V
    .locals 2

    .prologue
    .line 8
    iget-object v1, p0, Lcom/google/vr/cardboard/EglReadyListener;->listenerLock:Ljava/lang/Object;

    monitor-enter v1

    .line 9
    const/4 v0, 0x0

    :try_start_0
    iput-object v0, p0, Lcom/google/vr/cardboard/EglReadyListener;->listener:Lcom/google/vr/cardboard/EglReadyListener$EventListener;

    .line 10
    monitor-exit v1

    return-void

    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public setEventListener(Lcom/google/vr/cardboard/EglReadyListener$EventListener;)V
    .locals 2

    .prologue
    .line 5
    iget-object v1, p0, Lcom/google/vr/cardboard/EglReadyListener;->listenerLock:Ljava/lang/Object;

    monitor-enter v1

    .line 6
    :try_start_0
    iput-object p1, p0, Lcom/google/vr/cardboard/EglReadyListener;->listener:Lcom/google/vr/cardboard/EglReadyListener$EventListener;

    .line 7
    monitor-exit v1

    return-void

    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method
