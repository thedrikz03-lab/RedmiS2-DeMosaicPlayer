.class public Lcom/google/vr/internal/controller/ControllerServiceBridge;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Landroid/content/ServiceConnection;


# annotations
.annotation build Lcom/google/vr/cardboard/annotations/UsedByNative;
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerListener;,
        Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerServiceListener;,
        Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;,
        Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;
    }
.end annotation


# static fields
.field private static final DEBUG:Z = false

.field public static final FLAG_SUPPORTS_RECENTER:I = 0x1

.field static final MIN_API_VERSION_FOR_SERVICE_CALLBACKS:I = 0x15

.field static final TAG:Ljava/lang/String; = "VrCtl.ServiceBridge"

.field public static final TARGET_SERVICE_API_VERSION:I = 0x16

.field private static final UNIQUE_INT:Ljava/util/concurrent/atomic/AtomicInteger;


# instance fields
.field private final context:Landroid/content/Context;

.field private final controllerListenerMap:Landroid/util/SparseArray;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/util/SparseArray",
            "<",
            "Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;",
            ">;"
        }
    .end annotation
.end field

.field private defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

.field private final defaultServiceListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerServiceListener;

.field private isBound:Z

.field final listenerKey:Ljava/lang/String;

.field private final mainThreadHandler:Landroid/os/Handler;

.field private service:Lcom/google/vr/vrcore/controller/api/IControllerService;

.field private final vrcoreApiVersion:I


# direct methods
.method static constructor <clinit>()V
    .locals 2

    .prologue
    .line 176
    new-instance v0, Ljava/util/concurrent/atomic/AtomicInteger;

    const/4 v1, -0x1

    invoke-direct {v0, v1}, Ljava/util/concurrent/atomic/AtomicInteger;-><init>(I)V

    sput-object v0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->UNIQUE_INT:Ljava/util/concurrent/atomic/AtomicInteger;

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;)V
    .locals 1

    .prologue
    .line 3
    const/4 v0, 0x0

    invoke-direct {p0, p1, p2, v0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;-><init>(Landroid/content/Context;Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;)V

    .line 4
    return-void
.end method

.method public constructor <init>(Landroid/content/Context;Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;I)V
    .locals 1
    .annotation build Lcom/google/vr/cardboard/annotations/UsedByNative;
    .end annotation

    .prologue
    .line 1
    new-instance v0, Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;

    invoke-direct {v0, p3}, Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;-><init>(I)V

    invoke-direct {p0, p1, p2, v0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;-><init>(Landroid/content/Context;Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;)V

    .line 2
    return-void
.end method

.method private constructor <init>(Landroid/content/Context;Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;)V
    .locals 2

    .prologue
    .line 5
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 6
    new-instance v0, Landroid/util/SparseArray;

    invoke-direct {v0}, Landroid/util/SparseArray;-><init>()V

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->controllerListenerMap:Landroid/util/SparseArray;

    .line 7
    invoke-virtual {p1}, Landroid/content/Context;->getApplicationContext()Landroid/content/Context;

    move-result-object v0

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->context:Landroid/content/Context;

    .line 8
    invoke-direct {p0, p2, p3}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->initializeDefaultListener(Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;)V

    .line 9
    new-instance v0, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v1

    invoke-direct {v0, v1}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->mainThreadHandler:Landroid/os/Handler;

    .line 10
    new-instance v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerServiceListener;

    invoke-direct {v0, p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerServiceListener;-><init>(Lcom/google/vr/internal/controller/ControllerServiceBridge;)V

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultServiceListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerServiceListener;

    .line 11
    invoke-static {p1}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->getVrCoreApiVersion(Landroid/content/Context;)I

    move-result v0

    iput v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->vrcoreApiVersion:I

    .line 12
    invoke-static {}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->createListenerKey()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->listenerKey:Ljava/lang/String;

    .line 13
    return-void
.end method

.method static synthetic access$000(Lcom/google/vr/internal/controller/ControllerServiceBridge;I)V
    .locals 0

    .prologue
    .line 174
    invoke-direct {p0, p1}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->handleServiceEvent(I)V

    return-void
.end method

.method static synthetic access$100(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;)V
    .locals 0

    .prologue
    .line 175
    invoke-static {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->logIfControllerPacketLags(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;)V

    return-void
.end method

.method private createAndConnectControllerInternal(ILcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;)Z
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    const/4 v0, 0x0

    .line 153
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->ensureOnMainThread()V

    .line 154
    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    if-nez v1, :cond_0

    .line 165
    :goto_0
    return v0

    .line 156
    :cond_0
    new-instance v1, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    invoke-direct {v1, p2, p3, p1}, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;-><init>(Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;I)V

    .line 157
    iget v2, v1, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->controllerIndex:I

    invoke-direct {p0, v2, v1}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->registerListener(ILcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;)Z

    move-result v2

    if-eqz v2, :cond_2

    .line 158
    iget v0, v1, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->controllerIndex:I

    if-nez v0, :cond_1

    .line 159
    iput-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    .line 160
    :cond_1
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->controllerListenerMap:Landroid/util/SparseArray;

    invoke-virtual {v0, p1, v1}, Landroid/util/SparseArray;->put(ILjava/lang/Object;)V

    .line 161
    const/4 v0, 0x1

    goto :goto_0

    .line 162
    :cond_2
    if-nez p1, :cond_3

    .line 163
    const-string v1, "VrCtl.ServiceBridge"

    const/16 v2, 0x29

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3, v2}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v2, "Failed to connect controller "

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v3, "."

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v1, v2}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 164
    :cond_3
    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->controllerListenerMap:Landroid/util/SparseArray;

    invoke-virtual {v1, p1}, Landroid/util/SparseArray;->remove(I)V

    goto :goto_0
.end method

.method private static createListenerKey()Ljava/lang/String;
    .locals 3

    .prologue
    .line 172
    sget-object v0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->UNIQUE_INT:Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v0}, Ljava/util/concurrent/atomic/AtomicInteger;->incrementAndGet()I

    move-result v0

    const/16 v1, 0x1e

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2, v1}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v1, "VrCtl.ServiceBridge"

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method private ensureOnMainThread()V
    .locals 2

    .prologue
    .line 116
    invoke-static {}, Landroid/os/Looper;->myLooper()Landroid/os/Looper;

    move-result-object v0

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v1

    if-eq v0, v1, :cond_0

    .line 117
    new-instance v0, Ljava/lang/IllegalStateException;

    const-string v1, "This should be running on the main thread."

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 118
    :cond_0
    return-void
.end method

.method private static getVrCoreApiVersion(Landroid/content/Context;)I
    .locals 1

    .prologue
    .line 141
    :try_start_0
    invoke-static {p0}, Lcom/google/vr/vrcore/base/api/VrCoreUtils;->getVrCoreClientApiVersion(Landroid/content/Context;)I
    :try_end_0
    .catch Lcom/google/vr/vrcore/base/api/VrCoreNotAvailableException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    .line 143
    :goto_0
    return v0

    :catch_0
    move-exception v0

    const/4 v0, 0x0

    goto :goto_0
.end method

.method private handleAvailableControllersChanged()V
    .locals 4

    .prologue
    const/4 v2, 0x0

    .line 122
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->ensureOnMainThread()V

    .line 123
    invoke-virtual {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->getNumOfControllers()I

    move-result v0

    if-lez v0, :cond_1

    .line 124
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->isBound:Z

    if-eqz v0, :cond_0

    .line 125
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->setupAndBindDefaultControllerListener()V

    .line 134
    :cond_0
    :goto_0
    return-void

    .line 126
    :cond_1
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->controllerListenerMap:Landroid/util/SparseArray;

    invoke-virtual {v0}, Landroid/util/SparseArray;->size()I

    move-result v3

    move v1, v2

    .line 127
    :goto_1
    if-ge v1, v3, :cond_3

    .line 128
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->controllerListenerMap:Landroid/util/SparseArray;

    invoke-virtual {v0, v1}, Landroid/util/SparseArray;->valueAt(I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    .line 129
    if-eqz v0, :cond_2

    .line 130
    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0, v1, v2}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onControllerStateChanged(II)V

    .line 131
    :cond_2
    add-int/lit8 v0, v1, 0x1

    move v1, v0

    goto :goto_1

    .line 132
    :cond_3
    invoke-virtual {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->clearControllers()V

    .line 133
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onServiceDisconnected()V

    goto :goto_0
.end method

.method private handleServiceEvent(I)V
    .locals 2

    .prologue
    .line 119
    const/4 v0, 0x1

    if-ne p1, v0, :cond_0

    .line 120
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->mainThreadHandler:Landroid/os/Handler;

    new-instance v1, Lcom/google/vr/internal/controller/ControllerServiceBridge$$Lambda$3;

    invoke-direct {v1, p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge$$Lambda$3;-><init>(Lcom/google/vr/internal/controller/ControllerServiceBridge;)V

    invoke-virtual {v0, v1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    .line 121
    :cond_0
    return-void
.end method

.method private initializeDefaultListener(Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;)V
    .locals 3

    .prologue
    .line 150
    new-instance v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    const/4 v1, 0x0

    invoke-direct {v0, p1, p2, v1}, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;-><init>(Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;I)V

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    .line 151
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->controllerListenerMap:Landroid/util/SparseArray;

    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget v1, v1, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->controllerIndex:I

    iget-object v2, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    invoke-virtual {v0, v1, v2}, Landroid/util/SparseArray;->put(ILjava/lang/Object;)V

    .line 152
    return-void
.end method

.method private static logIfControllerPacketLags(Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;)V
    .locals 5

    .prologue
    .line 144
    invoke-virtual {p0}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;->getTimestampMillis()J

    move-result-wide v0

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-nez v0, :cond_1

    .line 149
    :cond_0
    :goto_0
    return-void

    .line 146
    :cond_1
    invoke-static {}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;->getSystemTimeMillis()J

    move-result-wide v0

    invoke-virtual {p0}, Lcom/google/vr/vrcore/controller/api/ControllerEventPacket2;->getTimestampMillis()J

    move-result-wide v2

    sub-long/2addr v0, v2

    .line 147
    const-wide/16 v2, 0x12c

    cmp-long v2, v0, v2

    if-lez v2, :cond_0

    .line 148
    const-string v2, "VrCtl.ServiceBridge"

    const/16 v3, 0x7a

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4, v3}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v3, "Experiencing large controller packet delivery time between service and  client: timestamp diff in ms: "

    invoke-virtual {v4, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v0, v1}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v2, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0
.end method

.method private registerListener(ILcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;)Z
    .locals 3

    .prologue
    .line 166
    :try_start_0
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->listenerKey:Ljava/lang/String;

    new-instance v2, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerListener;

    invoke-direct {v2, p2}, Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerListener;-><init>(Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;)V

    invoke-interface {v0, p1, v1, v2}, Lcom/google/vr/vrcore/controller/api/IControllerService;->registerListener(ILjava/lang/String;Lcom/google/vr/vrcore/controller/api/IControllerListener;)Z
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    if-eqz v0, :cond_0

    .line 167
    const/4 v0, 0x1

    .line 171
    :goto_0
    return v0

    .line 169
    :catch_0
    move-exception v0

    .line 170
    const-string v1, "VrCtl.ServiceBridge"

    const-string v2, "RemoteException while registering listener."

    invoke-static {v1, v2, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    .line 171
    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method private setupAndBindDefaultControllerListener()V
    .locals 3

    .prologue
    .line 103
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    const/4 v1, 0x1

    invoke-interface {v0, v1}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onServiceConnected(I)V

    .line 104
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->controllerIndex:I

    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    invoke-direct {p0, v0, v1}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->registerListener(ILcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;)Z

    move-result v0

    if-nez v0, :cond_0

    .line 105
    const-string v0, "VrCtl.ServiceBridge"

    const-string v1, "Failed to register service listener."

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 106
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onServiceFailed()V

    .line 107
    invoke-virtual {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->doUnbind()V

    .line 111
    :goto_0
    return-void

    .line 109
    :cond_0
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->controllerListenerMap:Landroid/util/SparseArray;

    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget v1, v1, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->controllerIndex:I

    iget-object v2, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    invoke-virtual {v0, v1, v2}, Landroid/util/SparseArray;->put(ILjava/lang/Object;)V

    .line 110
    const-string v0, "VrCtl.ServiceBridge"

    const-string v1, "Successfully registered service listener."

    invoke-static {v0, v1}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0
.end method

.method private vibrateControllerInternal(ILcom/google/vr/vrcore/controller/api/ControllerRequest;)V
    .locals 3

    .prologue
    .line 69
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->ensureOnMainThread()V

    .line 70
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    if-nez v0, :cond_0

    .line 71
    const-string v0, "VrCtl.ServiceBridge"

    const-string v1, "Vibration cancelled: service not connected"

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 77
    :goto_0
    return-void

    .line 73
    :cond_0
    :try_start_0
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    invoke-interface {v0, p1, p2}, Lcom/google/vr/vrcore/controller/api/IControllerService;->request(ILcom/google/vr/vrcore/controller/api/ControllerRequest;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_0

    .line 75
    :catch_0
    move-exception v0

    .line 76
    const-string v1, "VrCtl.ServiceBridge"

    const-string v2, "RemoteException while vibrating the controller."

    invoke-static {v1, v2, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    goto :goto_0
.end method


# virtual methods
.method final synthetic bridge$lambda$0$ControllerServiceBridge()V
    .locals 0

    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->handleAvailableControllersChanged()V

    return-void
.end method

.method public clearControllers()V
    .locals 1

    .prologue
    .line 47
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->ensureOnMainThread()V

    .line 48
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->controllerListenerMap:Landroid/util/SparseArray;

    invoke-virtual {v0}, Landroid/util/SparseArray;->clear()V

    .line 49
    return-void
.end method

.method public createAndConnectController(ILcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;)Z
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 51
    new-instance v0, Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;

    invoke-direct {v0}, Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;-><init>()V

    invoke-direct {p0, p1, p2, v0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->createAndConnectControllerInternal(ILcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;)Z

    move-result v0

    return v0
.end method

.method public createAndConnectController(ILcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;I)Z
    .locals 1
    .annotation build Lcom/google/vr/cardboard/annotations/UsedByNative;
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 50
    new-instance v0, Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;

    invoke-direct {v0, p3}, Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;-><init>(I)V

    invoke-direct {p0, p1, p2, v0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->createAndConnectControllerInternal(ILcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;Lcom/google/vr/vrcore/controller/api/ControllerListenerOptions;)Z

    move-result v0

    return v0
.end method

.method public doBind()V
    .locals 3

    .prologue
    const/4 v2, 0x1

    .line 18
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->ensureOnMainThread()V

    .line 19
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->isBound:Z

    if-eqz v0, :cond_0

    .line 20
    const-string v0, "VrCtl.ServiceBridge"

    const-string v1, "Service is already bound."

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 28
    :goto_0
    return-void

    .line 22
    :cond_0
    new-instance v0, Landroid/content/Intent;

    const-string v1, "com.google.vr.vrcore.controller.BIND"

    invoke-direct {v0, v1}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    .line 23
    const-string v1, "com.google.vr.vrcore"

    invoke-virtual {v0, v1}, Landroid/content/Intent;->setPackage(Ljava/lang/String;)Landroid/content/Intent;

    .line 24
    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->context:Landroid/content/Context;

    invoke-virtual {v1, v0, p0, v2}, Landroid/content/Context;->bindService(Landroid/content/Intent;Landroid/content/ServiceConnection;I)Z

    move-result v0

    if-nez v0, :cond_1

    .line 25
    const-string v0, "VrCtl.ServiceBridge"

    const-string v1, "Bind failed. Service is not available."

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 26
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onServiceUnavailable()V

    .line 27
    :cond_1
    iput-boolean v2, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->isBound:Z

    goto :goto_0
.end method

.method public doUnbind()V
    .locals 4

    .prologue
    .line 29
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->ensureOnMainThread()V

    .line 30
    iget-boolean v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->isBound:Z

    if-nez v0, :cond_0

    .line 31
    const-string v0, "VrCtl.ServiceBridge"

    const-string v1, "Service is already unbound."

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 43
    :goto_0
    return-void

    .line 33
    :cond_0
    invoke-virtual {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->unregisterListeners()V

    .line 34
    iget v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->vrcoreApiVersion:I

    const/16 v1, 0x15

    if-lt v0, v1, :cond_1

    .line 35
    :try_start_0
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    if-eqz v0, :cond_1

    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultServiceListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerServiceListener;

    invoke-interface {v0, v1}, Lcom/google/vr/vrcore/controller/api/IControllerService;->unregisterServiceListener(Lcom/google/vr/vrcore/controller/api/IControllerServiceListener;)Z

    move-result v0

    if-nez v0, :cond_1

    .line 36
    const-string v0, "VrCtl.ServiceBridge"

    const-string v1, "Failed to unregister remote service listener."

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 40
    :cond_1
    :goto_1
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->context:Landroid/content/Context;

    invoke-virtual {v0, p0}, Landroid/content/Context;->unbindService(Landroid/content/ServiceConnection;)V

    .line 41
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    .line 42
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->isBound:Z

    goto :goto_0

    .line 38
    :catch_0
    move-exception v0

    .line 39
    const-string v1, "VrCtl.ServiceBridge"

    invoke-static {v0}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/String;->length()I

    move-result v2

    add-int/lit8 v2, v2, 0x37

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3, v2}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v2, "Exception while unregistering remote service listener: "

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v1, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_1
.end method

.method public getControllerCallbacks(I)Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;
    .locals 1

    .prologue
    .line 44
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->ensureOnMainThread()V

    .line 45
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->controllerListenerMap:Landroid/util/SparseArray;

    invoke-virtual {v0, p1}, Landroid/util/SparseArray;->get(I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    .line 46
    if-nez v0, :cond_0

    const/4 v0, 0x0

    :goto_0
    return-object v0

    :cond_0
    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    goto :goto_0
.end method

.method public getNumOfControllers()I
    .locals 5

    .prologue
    const/4 v0, 0x0

    .line 135
    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    if-nez v1, :cond_0

    .line 140
    :goto_0
    return v0

    .line 137
    :cond_0
    :try_start_0
    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    invoke-interface {v1}, Lcom/google/vr/vrcore/controller/api/IControllerService;->getNumberOfControllers()I
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    goto :goto_0

    .line 138
    :catch_0
    move-exception v1

    .line 139
    const-string v2, "VrCtl.ServiceBridge"

    invoke-static {v1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/String;->length()I

    move-result v3

    add-int/lit8 v3, v3, 0x36

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4, v3}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v3, "Remote exception while getting number of controllers: "

    invoke-virtual {v4, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v2, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0
.end method

.method final synthetic lambda$vibrateController$0$ControllerServiceBridge(ILcom/google/vr/vrcore/controller/api/ControllerRequest;)V
    .locals 0

    .prologue
    .line 173
    invoke-direct {p0, p1, p2}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->vibrateControllerInternal(ILcom/google/vr/vrcore/controller/api/ControllerRequest;)V

    return-void
.end method

.method public onServiceConnected(Landroid/content/ComponentName;Landroid/os/IBinder;)V
    .locals 5

    .prologue
    .line 78
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->ensureOnMainThread()V

    .line 79
    invoke-static {p2}, Lcom/google/vr/vrcore/controller/api/IControllerService$Stub;->asInterface(Landroid/os/IBinder;)Lcom/google/vr/vrcore/controller/api/IControllerService;

    move-result-object v0

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    .line 80
    :try_start_0
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    const/16 v1, 0x16

    invoke-interface {v0, v1}, Lcom/google/vr/vrcore/controller/api/IControllerService;->initialize(I)I
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v1

    .line 87
    if-eqz v1, :cond_1

    .line 88
    const-string v2, "VrCtl.ServiceBridge"

    const-string v3, "initialize() returned error: "

    invoke-static {v1}, Lcom/google/vr/vrcore/controller/api/ControllerInitResults;->toString(I)Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/String;->length()I

    move-result v4

    if-eqz v4, :cond_0

    invoke-virtual {v3, v0}, Ljava/lang/String;->concat(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    :goto_0
    invoke-static {v2, v0}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 89
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0, v1}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onServiceInitFailed(I)V

    .line 90
    invoke-virtual {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->doUnbind()V

    .line 102
    :goto_1
    return-void

    .line 82
    :catch_0
    move-exception v0

    .line 83
    const-string v1, "VrCtl.ServiceBridge"

    const-string v2, "Failed to call initialize() on controller service (RemoteException)."

    invoke-static {v1, v2, v0}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    .line 84
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onServiceFailed()V

    .line 85
    invoke-virtual {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->doUnbind()V

    goto :goto_1

    .line 88
    :cond_0
    new-instance v0, Ljava/lang/String;

    invoke-direct {v0, v3}, Ljava/lang/String;-><init>(Ljava/lang/String;)V

    goto :goto_0

    .line 92
    :cond_1
    iget v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->vrcoreApiVersion:I

    const/16 v2, 0x15

    if-lt v0, v2, :cond_2

    .line 93
    :try_start_1
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    iget-object v2, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultServiceListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$ControllerServiceListener;

    invoke-interface {v0, v2}, Lcom/google/vr/vrcore/controller/api/IControllerService;->registerServiceListener(Lcom/google/vr/vrcore/controller/api/IControllerServiceListener;)Z

    move-result v0

    if-nez v0, :cond_2

    .line 94
    const-string v0, "VrCtl.ServiceBridge"

    const-string v2, "Failed to register remote service listener."

    invoke-static {v0, v2}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 95
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0, v1}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onServiceInitFailed(I)V

    .line 96
    invoke-virtual {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->doUnbind()V
    :try_end_1
    .catch Landroid/os/RemoteException; {:try_start_1 .. :try_end_1} :catch_1

    goto :goto_1

    .line 99
    :catch_1
    move-exception v0

    .line 100
    const-string v1, "VrCtl.ServiceBridge"

    invoke-static {v0}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/String;->length()I

    move-result v2

    add-int/lit8 v2, v2, 0x35

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3, v2}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v2, "Exception while registering remote service listener: "

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v1, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 101
    :cond_2
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->setupAndBindDefaultControllerListener()V

    goto :goto_1
.end method

.method public onServiceDisconnected(Landroid/content/ComponentName;)V
    .locals 1

    .prologue
    .line 112
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->ensureOnMainThread()V

    .line 113
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    .line 114
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->defaultListener:Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;

    iget-object v0, v0, Lcom/google/vr/internal/controller/ControllerServiceBridge$LocalControllerListener;->callbacks:Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;

    invoke-interface {v0}, Lcom/google/vr/internal/controller/ControllerServiceBridge$Callbacks;->onServiceDisconnected()V

    .line 115
    return-void
.end method

.method public requestBind()V
    .locals 2
    .annotation build Lcom/google/vr/cardboard/annotations/UsedByNative;
    .end annotation

    .prologue
    .line 14
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->mainThreadHandler:Landroid/os/Handler;

    new-instance v1, Lcom/google/vr/internal/controller/ControllerServiceBridge$$Lambda$0;

    invoke-direct {v1, p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge$$Lambda$0;-><init>(Lcom/google/vr/internal/controller/ControllerServiceBridge;)V

    invoke-virtual {v0, v1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    .line 15
    return-void
.end method

.method public requestUnbind()V
    .locals 2
    .annotation build Lcom/google/vr/cardboard/annotations/UsedByNative;
    .end annotation

    .prologue
    .line 16
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->mainThreadHandler:Landroid/os/Handler;

    new-instance v1, Lcom/google/vr/internal/controller/ControllerServiceBridge$$Lambda$1;

    invoke-direct {v1, p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge$$Lambda$1;-><init>(Lcom/google/vr/internal/controller/ControllerServiceBridge;)V

    invoke-virtual {v0, v1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    .line 17
    return-void
.end method

.method public unregisterListeners()V
    .locals 3

    .prologue
    .line 52
    invoke-direct {p0}, Lcom/google/vr/internal/controller/ControllerServiceBridge;->ensureOnMainThread()V

    .line 53
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    if-nez v0, :cond_0

    .line 59
    :goto_0
    return-void

    .line 55
    :cond_0
    :try_start_0
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->service:Lcom/google/vr/vrcore/controller/api/IControllerService;

    iget-object v1, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->listenerKey:Ljava/lang/String;

    invoke-interface {v0, v1}, Lcom/google/vr/vrcore/controller/api/IControllerService;->unregisterListener(Ljava/lang/String;)Z
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_0

    .line 57
    :catch_0
    move-exception v0

    .line 58
    const-string v1, "VrCtl.ServiceBridge"

    const-string v2, "RemoteException while unregistering listeners."

    invoke-static {v1, v2, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    goto :goto_0
.end method

.method public vibrateController(IIII)V
    .locals 3
    .annotation build Lcom/google/vr/cardboard/annotations/UsedByNative;
    .end annotation

    .prologue
    .line 60
    new-instance v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request;

    invoke-direct {v0}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request;-><init>()V

    .line 61
    new-instance v1, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    invoke-direct {v1}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;-><init>()V

    .line 62
    invoke-virtual {v1, p2}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->setFrequencyHz(I)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    move-result-object v1

    .line 63
    invoke-virtual {v1, p3}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->setVolumePercentage(I)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    move-result-object v1

    .line 64
    invoke-virtual {v1, p4}, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;->setDurationMs(I)Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    move-result-object v1

    iput-object v1, v0, Lcom/google/vr/vrcore/controller/api/nano/Proto$Request;->vibration:Lcom/google/vr/vrcore/controller/api/nano/Proto$Request$Vibration;

    .line 65
    new-instance v1, Lcom/google/vr/vrcore/controller/api/ControllerRequest;

    invoke-direct {v1}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;-><init>()V

    .line 66
    invoke-virtual {v1, v0}, Lcom/google/vr/vrcore/controller/api/ControllerRequest;->setFromProto(Lcom/google/protobuf/nano/MessageNano;)V

    .line 67
    iget-object v0, p0, Lcom/google/vr/internal/controller/ControllerServiceBridge;->mainThreadHandler:Landroid/os/Handler;

    new-instance v2, Lcom/google/vr/internal/controller/ControllerServiceBridge$$Lambda$2;

    invoke-direct {v2, p0, p1, v1}, Lcom/google/vr/internal/controller/ControllerServiceBridge$$Lambda$2;-><init>(Lcom/google/vr/internal/controller/ControllerServiceBridge;ILcom/google/vr/vrcore/controller/api/ControllerRequest;)V

    invoke-virtual {v0, v2}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    .line 68
    return-void
.end method
