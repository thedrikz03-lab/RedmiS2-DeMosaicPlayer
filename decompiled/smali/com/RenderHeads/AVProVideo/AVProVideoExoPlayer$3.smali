.class final Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$3;
.super Ljava/lang/Object;
.source "AVProVideoExoPlayer.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->UpdateVideoMetadata()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;


# direct methods
.method constructor <init>(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)V
    .locals 0
    .param p1, "this$0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    .prologue
    .line 899
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$3;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .locals 4

    .prologue
    .line 903
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$3;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iget v1, v1, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_fSourceVideoFrameRate:F

    const/4 v2, 0x0

    cmpg-float v1, v1, v2

    if-gez v1, :cond_0

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$3;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v1}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v1

    if-eqz v1, :cond_0

    .line 905
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$3;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v1}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v1

    invoke-virtual {v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->getVideoFormat()Lcom/google/android/exoplayer2/Format;

    move-result-object v0

    .line 908
    .local v0, "videoFormat":Lcom/google/android/exoplayer2/Format;
    if-eqz v0, :cond_0

    .line 910
    sget-object v1, Ljava/lang/System;->out:Ljava/io/PrintStream;

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "AVProVideo frame rate "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v3, v0, Lcom/google/android/exoplayer2/Format;->sampleRate:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/io/PrintStream;->println(Ljava/lang/String;)V

    .line 911
    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$3;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iget v2, v0, Lcom/google/android/exoplayer2/Format;->frameRate:F

    iput v2, v1, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_fSourceVideoFrameRate:F

    .line 915
    .end local v0    # "videoFormat":Lcom/google/android/exoplayer2/Format;
    :cond_0
    return-void
.end method
