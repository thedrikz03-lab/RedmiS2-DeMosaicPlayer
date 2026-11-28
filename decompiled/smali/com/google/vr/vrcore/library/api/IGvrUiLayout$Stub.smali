.class public abstract Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;
.super Lcom/google/vr/sdk/common/deps/b;
.source "SourceFile"

# interfaces
.implements Lcom/google/vr/vrcore/library/api/IGvrUiLayout;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/vr/vrcore/library/api/IGvrUiLayout;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x409
    name = "Stub"
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub$Proxy;
    }
.end annotation


# static fields
.field private static final DESCRIPTOR:Ljava/lang/String; = "com.google.vr.vrcore.library.api.IGvrUiLayout"

.field static final TRANSACTION_getRootView:I = 0x2

.field static final TRANSACTION_isEnabled:I = 0x4

.field static final TRANSACTION_setCloseButtonListener:I = 0x5

.field static final TRANSACTION_setEnabled:I = 0x3

.field static final TRANSACTION_setSettingsButtonEnabled:I = 0x8

.field static final TRANSACTION_setSettingsButtonListener:I = 0x9

.field static final TRANSACTION_setTransitionViewEnabled:I = 0x6

.field static final TRANSACTION_setTransitionViewListener:I = 0x7

.field static final TRANSACTION_setViewerName:I = 0xa


# direct methods
.method public constructor <init>()V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/vr/sdk/common/deps/b;-><init>()V

    .line 2
    const-string v0, "com.google.vr.vrcore.library.api.IGvrUiLayout"

    invoke-virtual {p0, p0, v0}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->attachInterface(Landroid/os/IInterface;Ljava/lang/String;)V

    .line 3
    return-void
.end method

.method public static asInterface(Landroid/os/IBinder;)Lcom/google/vr/vrcore/library/api/IGvrUiLayout;
    .locals 2

    .prologue
    .line 4
    if-nez p0, :cond_0

    .line 5
    const/4 v0, 0x0

    .line 9
    :goto_0
    return-object v0

    .line 6
    :cond_0
    const-string v0, "com.google.vr.vrcore.library.api.IGvrUiLayout"

    invoke-interface {p0, v0}, Landroid/os/IBinder;->queryLocalInterface(Ljava/lang/String;)Landroid/os/IInterface;

    move-result-object v0

    .line 7
    instance-of v1, v0, Lcom/google/vr/vrcore/library/api/IGvrUiLayout;

    if-eqz v1, :cond_1

    .line 8
    check-cast v0, Lcom/google/vr/vrcore/library/api/IGvrUiLayout;

    goto :goto_0

    .line 9
    :cond_1
    new-instance v0, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub$Proxy;

    invoke-direct {v0, p0}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub$Proxy;-><init>(Landroid/os/IBinder;)V

    goto :goto_0
.end method


# virtual methods
.method public onTransact(ILandroid/os/Parcel;Landroid/os/Parcel;I)Z
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    const/4 v0, 0x1

    .line 10
    invoke-virtual {p0, p1, p2, p3, p4}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->routeToSuperOrEnforceInterface(ILandroid/os/Parcel;Landroid/os/Parcel;I)Z

    move-result v1

    if-eqz v1, :cond_0

    .line 50
    :goto_0
    return v0

    .line 12
    :cond_0
    packed-switch p1, :pswitch_data_0

    .line 49
    const/4 v0, 0x0

    goto :goto_0

    .line 13
    :pswitch_0
    invoke-virtual {p0}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->getRootView()Lcom/google/vr/vrcore/library/api/IObjectWrapper;

    move-result-object v1

    .line 14
    invoke-virtual {p3}, Landroid/os/Parcel;->writeNoException()V

    .line 15
    invoke-static {p3, v1}, Lcom/google/vr/sdk/common/deps/c;->a(Landroid/os/Parcel;Landroid/os/IInterface;)V

    goto :goto_0

    .line 17
    :pswitch_1
    invoke-static {p2}, Lcom/google/vr/sdk/common/deps/c;->a(Landroid/os/Parcel;)Z

    move-result v1

    .line 18
    invoke-virtual {p0, v1}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->setEnabled(Z)V

    .line 19
    invoke-virtual {p3}, Landroid/os/Parcel;->writeNoException()V

    goto :goto_0

    .line 21
    :pswitch_2
    invoke-virtual {p0}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->isEnabled()Z

    move-result v1

    .line 22
    invoke-virtual {p3}, Landroid/os/Parcel;->writeNoException()V

    .line 23
    invoke-static {p3, v1}, Lcom/google/vr/sdk/common/deps/c;->a(Landroid/os/Parcel;Z)V

    goto :goto_0

    .line 25
    :pswitch_3
    invoke-virtual {p2}, Landroid/os/Parcel;->readStrongBinder()Landroid/os/IBinder;

    move-result-object v1

    invoke-static {v1}, Lcom/google/vr/vrcore/library/api/IObjectWrapper$Stub;->asInterface(Landroid/os/IBinder;)Lcom/google/vr/vrcore/library/api/IObjectWrapper;

    move-result-object v1

    .line 26
    invoke-virtual {p0, v1}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->setCloseButtonListener(Lcom/google/vr/vrcore/library/api/IObjectWrapper;)V

    .line 27
    invoke-virtual {p3}, Landroid/os/Parcel;->writeNoException()V

    goto :goto_0

    .line 29
    :pswitch_4
    invoke-static {p2}, Lcom/google/vr/sdk/common/deps/c;->a(Landroid/os/Parcel;)Z

    move-result v1

    .line 30
    invoke-virtual {p0, v1}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->setTransitionViewEnabled(Z)V

    .line 31
    invoke-virtual {p3}, Landroid/os/Parcel;->writeNoException()V

    goto :goto_0

    .line 33
    :pswitch_5
    invoke-virtual {p2}, Landroid/os/Parcel;->readStrongBinder()Landroid/os/IBinder;

    move-result-object v1

    invoke-static {v1}, Lcom/google/vr/vrcore/library/api/IObjectWrapper$Stub;->asInterface(Landroid/os/IBinder;)Lcom/google/vr/vrcore/library/api/IObjectWrapper;

    move-result-object v1

    .line 34
    invoke-virtual {p0, v1}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->setTransitionViewListener(Lcom/google/vr/vrcore/library/api/IObjectWrapper;)V

    .line 35
    invoke-virtual {p3}, Landroid/os/Parcel;->writeNoException()V

    goto :goto_0

    .line 37
    :pswitch_6
    invoke-static {p2}, Lcom/google/vr/sdk/common/deps/c;->a(Landroid/os/Parcel;)Z

    move-result v1

    .line 38
    invoke-virtual {p0, v1}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->setSettingsButtonEnabled(Z)V

    .line 39
    invoke-virtual {p3}, Landroid/os/Parcel;->writeNoException()V

    goto :goto_0

    .line 41
    :pswitch_7
    invoke-virtual {p2}, Landroid/os/Parcel;->readStrongBinder()Landroid/os/IBinder;

    move-result-object v1

    invoke-static {v1}, Lcom/google/vr/vrcore/library/api/IObjectWrapper$Stub;->asInterface(Landroid/os/IBinder;)Lcom/google/vr/vrcore/library/api/IObjectWrapper;

    move-result-object v1

    .line 42
    invoke-virtual {p0, v1}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->setSettingsButtonListener(Lcom/google/vr/vrcore/library/api/IObjectWrapper;)V

    .line 43
    invoke-virtual {p3}, Landroid/os/Parcel;->writeNoException()V

    goto :goto_0

    .line 45
    :pswitch_8
    invoke-virtual {p2}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v1

    .line 46
    invoke-virtual {p0, v1}, Lcom/google/vr/vrcore/library/api/IGvrUiLayout$Stub;->setViewerName(Ljava/lang/String;)V

    .line 47
    invoke-virtual {p3}, Landroid/os/Parcel;->writeNoException()V

    goto :goto_0

    .line 12
    :pswitch_data_0
    .packed-switch 0x2
        :pswitch_0
        :pswitch_1
        :pswitch_2
        :pswitch_3
        :pswitch_4
        :pswitch_5
        :pswitch_6
        :pswitch_7
        :pswitch_8
    .end packed-switch
.end method
