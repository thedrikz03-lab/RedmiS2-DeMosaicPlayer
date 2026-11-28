.class public Lcom/google/vr/ndk/base/DefaultNativeLibraryLoader;
.super Ljava/lang/Object;
.source "SourceFile"


# static fields
.field private static volatile shouldIgnoreDefaultLibrary:Z


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 10
    const/4 v0, 0x0

    sput-boolean v0, Lcom/google/vr/ndk/base/DefaultNativeLibraryLoader;->shouldIgnoreDefaultLibrary:Z

    return-void
.end method

.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static ignoreDefaultLibrary()V
    .locals 1

    .prologue
    .line 8
    const/4 v0, 0x1

    sput-boolean v0, Lcom/google/vr/ndk/base/DefaultNativeLibraryLoader;->shouldIgnoreDefaultLibrary:Z

    .line 9
    return-void
.end method

.method public static maybeLoadDefaultLibrary()V
    .locals 1

    .prologue
    .line 2
    sget-boolean v0, Lcom/google/vr/ndk/base/DefaultNativeLibraryLoader;->shouldIgnoreDefaultLibrary:Z

    if-eqz v0, :cond_0

    .line 7
    :goto_0
    return-void

    .line 4
    :cond_0
    :try_start_0
    const-string v0, "gvr"

    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/UnsatisfiedLinkError; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_0

    .line 7
    :catch_0
    move-exception v0

    goto :goto_0
.end method
