.class public Lcom/twobigears/audio360exo/OpusJNI;
.super Ljava/lang/Object;
.source "OpusJNI.java"


# static fields
.field public static final IS_AVAILABLE:Z


# direct methods
.method static constructor <clinit>()V
    .locals 3

    .prologue
    .line 11
    :try_start_0
    const-string v2, "opus"

    invoke-static {v2}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V

    .line 12
    const-string v2, "opusJNI"

    invoke-static {v2}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/UnsatisfiedLinkError; {:try_start_0 .. :try_end_0} :catch_0

    .line 13
    const/4 v1, 0x1

    .line 17
    .local v1, "isAvailable":Z
    :goto_0
    sput-boolean v1, Lcom/twobigears/audio360exo/OpusJNI;->IS_AVAILABLE:Z

    .line 18
    return-void

    .line 14
    .end local v1    # "isAvailable":Z
    :catch_0
    move-exception v0

    .line 15
    .local v0, "exception":Ljava/lang/UnsatisfiedLinkError;
    const/4 v1, 0x0

    .restart local v1    # "isAvailable":Z
    goto :goto_0
.end method

.method public constructor <init>()V
    .locals 0

    .prologue
    .line 5
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static native opusClose(J)V
.end method

.method public static native opusDecode(JJLjava/nio/ByteBuffer;ILjava/lang/Object;II)I
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "<T:",
            "Ljava/lang/Object;",
            ">(JJ",
            "Ljava/nio/ByteBuffer;",
            "ITT;II)I"
        }
    .end annotation
.end method

.method public static native opusInit(IIIII[B)J
.end method

.method public static native opusReset(J)V
.end method
