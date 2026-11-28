.class final Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;
.super Ljava/lang/Object;
.source "AVProVideoExoPlayer.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->OpenVideoFromFileInternal(Ljava/lang/String;JLjava/lang/String;)Z
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

.field final synthetic val$mediaSource:Lcom/google/android/exoplayer2/source/MediaSource;


# direct methods
.method constructor <init>(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Lcom/google/android/exoplayer2/source/MediaSource;)V
    .locals 0
    .param p1, "this$0"    # Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    .prologue
    .line 449
    iput-object p1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iput-object p2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->val$mediaSource:Lcom/google/android/exoplayer2/source/MediaSource;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .locals 4

    .prologue
    const/4 v3, 0x0

    .line 453
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$1000(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Landroid/view/Surface;

    move-result-object v0

    if-eqz v0, :cond_0

    .line 455
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v0

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setVideoSurface(Landroid/view/Surface;)V

    .line 456
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$1000(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Landroid/view/Surface;

    move-result-object v0

    invoke-virtual {v0}, Landroid/view/Surface;->release()V

    .line 459
    :cond_0
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    new-instance v1, Landroid/view/Surface;

    iget-object v2, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    iget-object v2, v2, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->m_SurfaceTexture:Landroid/graphics/SurfaceTexture;

    invoke-direct {v1, v2}, Landroid/view/Surface;-><init>(Landroid/graphics/SurfaceTexture;)V

    invoke-static {v0, v1}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$1002(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;Landroid/view/Surface;)Landroid/view/Surface;

    .line 460
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v0

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v1}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$1000(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Landroid/view/Surface;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setVideoSurface(Landroid/view/Surface;)V

    .line 462
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v0

    invoke-virtual {v0, v3}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->setPlayWhenReady(Z)V

    .line 463
    iget-object v0, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->this$0:Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;

    invoke-static {v0}, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;->access$900(Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer;)Lcom/google/android/exoplayer2/SimpleExoPlayer;

    move-result-object v0

    iget-object v1, p0, Lcom/RenderHeads/AVProVideo/AVProVideoExoPlayer$2;->val$mediaSource:Lcom/google/android/exoplayer2/source/MediaSource;

    const/4 v2, 0x1

    invoke-virtual {v0, v1, v3, v2}, Lcom/google/android/exoplayer2/SimpleExoPlayer;->prepare(Lcom/google/android/exoplayer2/source/MediaSource;ZZ)V

    .line 464
    return-void
.end method
