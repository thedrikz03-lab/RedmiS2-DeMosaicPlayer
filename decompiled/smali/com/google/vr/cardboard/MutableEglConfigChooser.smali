.class public Lcom/google/vr/cardboard/MutableEglConfigChooser;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Landroid/opengl/GLSurfaceView$EGLConfigChooser;


# static fields
.field private static final EGL_MUTABLE_RENDER_BUFFER_BIT:I = 0x1000

.field private static final EGL_OPENGL_ES3_BIT_KHR:I = 0x40

.field private static final IS_EMULATOR:Z


# instance fields
.field private forceMutableBuffer:Z


# direct methods
.method static constructor <clinit>()V
    .locals 2

    .prologue
    .line 42
    sget-object v0, Landroid/os/Build;->FINGERPRINT:Ljava/lang/String;

    const-string v1, "generic_x86"

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v0

    sput-boolean v0, Lcom/google/vr/cardboard/MutableEglConfigChooser;->IS_EMULATOR:Z

    return-void
.end method

.method public constructor <init>()V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/vr/cardboard/MutableEglConfigChooser;->forceMutableBuffer:Z

    .line 3
    return-void
.end method

.method public constructor <init>(Z)V
    .locals 1

    .prologue
    .line 4
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 5
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/vr/cardboard/MutableEglConfigChooser;->forceMutableBuffer:Z

    .line 6
    iput-boolean p1, p0, Lcom/google/vr/cardboard/MutableEglConfigChooser;->forceMutableBuffer:Z

    .line 7
    return-void
.end method

.method private static chooseConfig(Ljavax/microedition/khronos/egl/EGL10;Ljavax/microedition/khronos/egl/EGLDisplay;[Ljavax/microedition/khronos/egl/EGLConfig;Z)Ljavax/microedition/khronos/egl/EGLConfig;
    .locals 11

    .prologue
    const/16 v10, 0x8

    const/4 v2, 0x0

    .line 25
    sget-boolean v0, Lcom/google/vr/cardboard/MutableEglConfigChooser;->IS_EMULATOR:Z

    if-eqz v0, :cond_1

    .line 26
    aget-object v0, p2, v2

    .line 37
    :cond_0
    :goto_0
    return-object v0

    .line 27
    :cond_1
    array-length v3, p2

    move v1, v2

    :goto_1
    if-ge v1, v3, :cond_3

    aget-object v0, p2, v1

    .line 28
    const/16 v4, 0x3025

    invoke-static {p0, p1, v0, v4, v2}, Lcom/google/vr/cardboard/MutableEglConfigChooser;->findConfigAttrib(Ljavax/microedition/khronos/egl/EGL10;Ljavax/microedition/khronos/egl/EGLDisplay;Ljavax/microedition/khronos/egl/EGLConfig;II)I

    move-result v4

    .line 29
    const/16 v5, 0x3026

    invoke-static {p0, p1, v0, v5, v2}, Lcom/google/vr/cardboard/MutableEglConfigChooser;->findConfigAttrib(Ljavax/microedition/khronos/egl/EGL10;Ljavax/microedition/khronos/egl/EGLDisplay;Ljavax/microedition/khronos/egl/EGLConfig;II)I

    move-result v5

    .line 30
    const/16 v6, 0x3024

    invoke-static {p0, p1, v0, v6, v2}, Lcom/google/vr/cardboard/MutableEglConfigChooser;->findConfigAttrib(Ljavax/microedition/khronos/egl/EGL10;Ljavax/microedition/khronos/egl/EGLDisplay;Ljavax/microedition/khronos/egl/EGLConfig;II)I

    move-result v6

    .line 31
    const/16 v7, 0x3023

    invoke-static {p0, p1, v0, v7, v2}, Lcom/google/vr/cardboard/MutableEglConfigChooser;->findConfigAttrib(Ljavax/microedition/khronos/egl/EGL10;Ljavax/microedition/khronos/egl/EGLDisplay;Ljavax/microedition/khronos/egl/EGLConfig;II)I

    move-result v7

    .line 32
    const/16 v8, 0x3022

    invoke-static {p0, p1, v0, v8, v2}, Lcom/google/vr/cardboard/MutableEglConfigChooser;->findConfigAttrib(Ljavax/microedition/khronos/egl/EGL10;Ljavax/microedition/khronos/egl/EGLDisplay;Ljavax/microedition/khronos/egl/EGLConfig;II)I

    move-result v8

    .line 33
    const/16 v9, 0x3033

    invoke-static {p0, p1, v0, v9, v2}, Lcom/google/vr/cardboard/MutableEglConfigChooser;->findConfigAttrib(Ljavax/microedition/khronos/egl/EGL10;Ljavax/microedition/khronos/egl/EGLDisplay;Ljavax/microedition/khronos/egl/EGLConfig;II)I

    move-result v9

    .line 34
    if-ne v6, v10, :cond_2

    if-ne v7, v10, :cond_2

    if-ne v8, v10, :cond_2

    if-nez v4, :cond_2

    if-nez v5, :cond_2

    if-eqz p3, :cond_0

    and-int/lit16 v4, v9, 0x1000

    if-nez v4, :cond_0

    .line 36
    :cond_2
    add-int/lit8 v0, v1, 0x1

    move v1, v0

    goto :goto_1

    .line 37
    :cond_3
    const/4 v0, 0x0

    goto :goto_0
.end method

.method private static findConfigAttrib(Ljavax/microedition/khronos/egl/EGL10;Ljavax/microedition/khronos/egl/EGLDisplay;Ljavax/microedition/khronos/egl/EGLConfig;II)I
    .locals 2

    .prologue
    .line 38
    const/4 v0, 0x1

    new-array v0, v0, [I

    .line 39
    invoke-interface {p0, p1, p2, p3, v0}, Ljavax/microedition/khronos/egl/EGL10;->eglGetConfigAttrib(Ljavax/microedition/khronos/egl/EGLDisplay;Ljavax/microedition/khronos/egl/EGLConfig;I[I)Z

    move-result v1

    if-eqz v1, :cond_0

    .line 40
    const/4 v1, 0x0

    aget p4, v0, v1

    .line 41
    :cond_0
    return p4
.end method


# virtual methods
.method public chooseConfig(Ljavax/microedition/khronos/egl/EGL10;Ljavax/microedition/khronos/egl/EGLDisplay;)Ljavax/microedition/khronos/egl/EGLConfig;
    .locals 6

    .prologue
    const/4 v3, 0x0

    const/4 v4, 0x0

    .line 8
    const/16 v0, 0x11

    new-array v2, v0, [I

    fill-array-data v2, :array_0

    .line 9
    const/4 v0, 0x1

    new-array v5, v0, [I

    move-object v0, p1

    move-object v1, p2

    .line 10
    invoke-interface/range {v0 .. v5}, Ljavax/microedition/khronos/egl/EGL10;->eglChooseConfig(Ljavax/microedition/khronos/egl/EGLDisplay;[I[Ljavax/microedition/khronos/egl/EGLConfig;I[I)Z

    move-result v0

    if-nez v0, :cond_0

    iget-boolean v0, p0, Lcom/google/vr/cardboard/MutableEglConfigChooser;->forceMutableBuffer:Z

    if-eqz v0, :cond_0

    sget-boolean v0, Lcom/google/vr/cardboard/MutableEglConfigChooser;->IS_EMULATOR:Z

    if-nez v0, :cond_0

    .line 11
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "eglChooseConfig failed"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 12
    :cond_0
    const/16 v0, 0xf

    const/4 v1, 0x4

    aput v1, v2, v0

    move-object v0, p1

    move-object v1, p2

    .line 13
    invoke-interface/range {v0 .. v5}, Ljavax/microedition/khronos/egl/EGL10;->eglChooseConfig(Ljavax/microedition/khronos/egl/EGLDisplay;[I[Ljavax/microedition/khronos/egl/EGLConfig;I[I)Z

    move-result v0

    if-nez v0, :cond_1

    .line 14
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "eglChooseConfig failed"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 15
    :cond_1
    aget v4, v5, v4

    .line 16
    if-gtz v4, :cond_2

    .line 17
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "No configs match configSpec"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 18
    :cond_2
    new-array v3, v4, [Ljavax/microedition/khronos/egl/EGLConfig;

    move-object v0, p1

    move-object v1, p2

    .line 19
    invoke-interface/range {v0 .. v5}, Ljavax/microedition/khronos/egl/EGL10;->eglChooseConfig(Ljavax/microedition/khronos/egl/EGLDisplay;[I[Ljavax/microedition/khronos/egl/EGLConfig;I[I)Z

    move-result v0

    if-nez v0, :cond_3

    .line 20
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "eglChooseConfig#2 failed"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 21
    :cond_3
    iget-boolean v0, p0, Lcom/google/vr/cardboard/MutableEglConfigChooser;->forceMutableBuffer:Z

    invoke-static {p1, p2, v3, v0}, Lcom/google/vr/cardboard/MutableEglConfigChooser;->chooseConfig(Ljavax/microedition/khronos/egl/EGL10;Ljavax/microedition/khronos/egl/EGLDisplay;[Ljavax/microedition/khronos/egl/EGLConfig;Z)Ljavax/microedition/khronos/egl/EGLConfig;

    move-result-object v0

    .line 22
    if-nez v0, :cond_4

    .line 23
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "No config chosen"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 24
    :cond_4
    return-object v0

    .line 8
    :array_0
    .array-data 4
        0x3024
        0x8
        0x3023
        0x8
        0x3022
        0x8
        0x3021
        0x0
        0x3025
        0x0
        0x3026
        0x0
        0x3040
        0x40
        0x3033
        0x1004
        0x3038
    .end array-data
.end method
