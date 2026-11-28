.class Lcom/unity3d/unitygvr/GoogleVR$1;
.super Ljava/lang/Object;
.source "GoogleVR.java"

# interfaces
.implements Lcom/google/vr/ndk/base/GvrLayout$ExternalSurfaceListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/unitygvr/GoogleVR;->load(ZZZZZLjava/lang/Runnable;)J
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/unity3d/unitygvr/GoogleVR;


# direct methods
.method constructor <init>(Lcom/unity3d/unitygvr/GoogleVR;)V
    .locals 0
    .param p1, "this$0"    # Lcom/unity3d/unitygvr/GoogleVR;

    .prologue
    .line 107
    iput-object p1, p0, Lcom/unity3d/unitygvr/GoogleVR$1;->this$0:Lcom/unity3d/unitygvr/GoogleVR;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onFrameAvailable()V
    .locals 1

    .prologue
    .line 116
    iget-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR$1;->this$0:Lcom/unity3d/unitygvr/GoogleVR;

    invoke-static {v0}, Lcom/unity3d/unitygvr/GoogleVR;->access$200(Lcom/unity3d/unitygvr/GoogleVR;)V

    .line 117
    return-void
.end method

.method public onSurfaceAvailable(Landroid/view/Surface;)V
    .locals 1
    .param p1, "surface"    # Landroid/view/Surface;

    .prologue
    .line 110
    iget-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR$1;->this$0:Lcom/unity3d/unitygvr/GoogleVR;

    invoke-static {v0, p1}, Lcom/unity3d/unitygvr/GoogleVR;->access$002(Lcom/unity3d/unitygvr/GoogleVR;Landroid/view/Surface;)Landroid/view/Surface;

    .line 111
    iget-object v0, p0, Lcom/unity3d/unitygvr/GoogleVR$1;->this$0:Lcom/unity3d/unitygvr/GoogleVR;

    invoke-static {v0, p1}, Lcom/unity3d/unitygvr/GoogleVR;->access$100(Lcom/unity3d/unitygvr/GoogleVR;Landroid/view/Surface;)V

    .line 112
    return-void
.end method
