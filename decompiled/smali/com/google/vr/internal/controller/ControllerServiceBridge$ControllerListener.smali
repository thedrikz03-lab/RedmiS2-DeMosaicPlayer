.class Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerListener;
.super Lcom/google/vr/vrcore/controller/api/IControllerListener$Stub;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/vr/internal/controller/ControllerServiceBridge;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "ControllerListener"
.end annotation


# instance fields
.field private final listener:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference",
            "<",
            "Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>(Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;)V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/vr/vrcore/controller/api/IControllerListener$Stub;-><init>()V

    .line 2
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerListener;->listener:Ljava/lang/ref/WeakReference;

    .line 3
    return-void
.end method


# virtual methods
.method public getApiVersion()I
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 4
    const/16 v0, 0x16

    return v0
.end method

.method public getOptions()Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 5
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerListener;->listener:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    .line 6
    if-nez v0, :cond_0

    const/4 v0, 0x0

    :goto_0
    return-object v0

    :cond_0
    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->options:Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;

    goto :goto_0
.end method

.method public onControllerEventPacket(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;)V
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 12
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerListener;->listener:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    .line 13
    if-nez v0, :cond_0

    .line 18
    :goto_0
    return-void

    .line 15
    :cond_0
    iget v1, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->controllerIndex:I

    invoke-virtual {p1, v1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->setEventsControllerIndex(I)V

    .line 16
    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0, p1}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onControllerEventPacket(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;)V

    .line 17
    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket;->recycle()V

    goto :goto_0
.end method

.method public onControllerEventPacket2(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;)V
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 19
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerListener;->listener:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    .line 20
    if-nez v0, :cond_0

    .line 26
    :goto_0
    return-void

    .line 22
    :cond_0
    invoke-static {p1}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->access$100(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;)V

    .line 23
    iget v1, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->controllerIndex:I

    invoke-virtual {p1, v1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;->setEventsControllerIndex(I)V

    .line 24
    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0, p1}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onControllerEventPacket2(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;)V

    .line 25
    invoke-virtual {p1}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;->recycle()V

    goto :goto_0
.end method

.method public onControllerRecentered(Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;)V
    .locals 2

    .prologue
    .line 27
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerListener;->listener:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    .line 28
    if-nez v0, :cond_0

    .line 32
    :goto_0
    return-void

    .line 30
    :cond_0
    iget v1, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->controllerIndex:I

    iput v1, p1, Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;->controllerId:I

    .line 31
    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0, p1}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onControllerRecentered(Lcom/google/vr/vrcore/controller/api/ControllerOrientationEvent;)V

    goto :goto_0
.end method

.method public onControllerStateChanged(II)V
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 7
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerListener;->listener:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    .line 8
    if-nez v0, :cond_0

    .line 11
    :goto_0
    return-void

    .line 10
    :cond_0
    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0, p1, p2}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onControllerStateChanged(II)V

    goto :goto_0
.end method
