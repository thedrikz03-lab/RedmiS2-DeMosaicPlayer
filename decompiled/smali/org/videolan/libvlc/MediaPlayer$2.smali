.class Lorg/videolan/libvlc/MediaPlayer$2;
.super Landroid/content/BroadcastReceiver;
.source "MediaPlayer.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lorg/videolan/libvlc/MediaPlayer;->createAudioPlugReceiver()Landroid/content/BroadcastReceiver;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lorg/videolan/libvlc/MediaPlayer;


# direct methods
.method constructor <init>(Lorg/videolan/libvlc/MediaPlayer;)V
    .locals 0
    .param p1, "this$0"    # Lorg/videolan/libvlc/MediaPlayer;

    .prologue
    .line 438
    iput-object p1, p0, Lorg/videolan/libvlc/MediaPlayer$2;->this$0:Lorg/videolan/libvlc/MediaPlayer;

    invoke-direct {p0}, Landroid/content/BroadcastReceiver;-><init>()V

    return-void
.end method


# virtual methods
.method public onReceive(Landroid/content/Context;Landroid/content/Intent;)V
    .locals 6
    .param p1, "context"    # Landroid/content/Context;
    .param p2, "intent"    # Landroid/content/Intent;

    .prologue
    const/4 v1, 0x1

    const/4 v4, 0x0

    .line 441
    invoke-virtual {p2}, Landroid/content/Intent;->getAction()Ljava/lang/String;

    move-result-object v0

    .line 442
    .local v0, "action":Ljava/lang/String;
    if-nez v0, :cond_1

    .line 450
    :cond_0
    :goto_0
    return-void

    .line 444
    :cond_1
    const-string v5, "android.media.action.HDMI_AUDIO_PLUG"

    invoke-virtual {v0, v5}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v5

    if-eqz v5, :cond_0

    .line 445
    const-string v5, "android.media.extra.AUDIO_PLUG_STATE"

    invoke-virtual {p2, v5, v4}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result v5

    if-ne v5, v1, :cond_2

    .line 446
    .local v1, "hasHdmi":Z
    :goto_1
    if-nez v1, :cond_3

    const-wide/16 v2, 0x0

    .line 448
    .local v2, "encodingFlags":J
    :goto_2
    iget-object v4, p0, Lorg/videolan/libvlc/MediaPlayer$2;->this$0:Lorg/videolan/libvlc/MediaPlayer;

    const-string v5, "stereo"

    invoke-static {v4, v2, v3, v5}, Lorg/videolan/libvlc/MediaPlayer;->access$600(Lorg/videolan/libvlc/MediaPlayer;JLjava/lang/String;)V

    goto :goto_0

    .end local v1    # "hasHdmi":Z
    .end local v2    # "encodingFlags":J
    :cond_2
    move v1, v4

    .line 445
    goto :goto_1

    .line 446
    .restart local v1    # "hasHdmi":Z
    :cond_3
    iget-object v4, p0, Lorg/videolan/libvlc/MediaPlayer$2;->this$0:Lorg/videolan/libvlc/MediaPlayer;

    const-string v5, "android.media.extra.ENCODINGS"

    .line 447
    invoke-virtual {p2, v5}, Landroid/content/Intent;->getIntArrayExtra(Ljava/lang/String;)[I

    move-result-object v5

    invoke-static {v4, v5}, Lorg/videolan/libvlc/MediaPlayer;->access$500(Lorg/videolan/libvlc/MediaPlayer;[I)J

    move-result-wide v2

    goto :goto_2
.end method
