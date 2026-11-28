.class Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerServiceListener;
.super Lcom/google/vr/vrcore/controller/api/IControllerServiceListener$Stub;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/vr/internal/controller/ControllerServiceBridge;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "ControllerServiceListener"
.end annotation


# instance fields
.field private final serviceBridge:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference",
            "<",
            "Lcom/google/vr/internal/controller/ControllerServiceBridge;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>(Lcom/google/vr/internal/controller/ControllerServiceBridge;)V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/vr/vrcore/controller/api/IControllerServiceListener$Stub;-><init>()V

    .line 2
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerServiceListener;->serviceBridge:Ljava/lang/ref/WeakReference;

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

.method public onControllerServiceEvent(I)V
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 5
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerServiceListener;->serviceBridge:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/vr/internal/controller/ControllerServiceBridge;

    .line 6
    if-nez v0, :cond_0

    .line 9
    :goto_0
    return-void

    .line 8
    :cond_0
    invoke-static {v0, p1}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->access$000(Lcom/google/vr/internal/controller/ControllerServiceBridge;I)V

    goto :goto_0
.end method
