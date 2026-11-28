.class public Lcom/yasirkula/unity/FileBrowserPermissionFragment;
.super Landroid/app/Fragment;
.source "FileBrowserPermissionFragment.java"


# annotations
.annotation build Landroid/annotation/TargetApi;
    value = 0x17
.end annotation


# static fields
.field private static final PERMISSIONS_REQUEST_CODE:I = 0x1e2fd


# instance fields
.field private final permissionReceiver:Lcom/yasirkula/unity/FileBrowserPermissionReceiver;


# direct methods
.method public constructor <init>()V
    .locals 1

    .prologue
    .line 31
    invoke-direct {p0}, Landroid/app/Fragment;-><init>()V

    .line 32
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/yasirkula/unity/FileBrowserPermissionFragment;->permissionReceiver:Lcom/yasirkula/unity/FileBrowserPermissionReceiver;

    .line 33
    return-void
.end method

.method public constructor <init>(Lcom/yasirkula/unity/FileBrowserPermissionReceiver;)V
    .locals 0
    .param p1, "permissionReceiver"    # Lcom/yasirkula/unity/FileBrowserPermissionReceiver;

    .prologue
    .line 36
    invoke-direct {p0}, Landroid/app/Fragment;-><init>()V

    .line 37
    iput-object p1, p0, Lcom/yasirkula/unity/FileBrowserPermissionFragment;->permissionReceiver:Lcom/yasirkula/unity/FileBrowserPermissionReceiver;

    .line 38
    return-void
.end method


# virtual methods
.method public onCreate(Landroid/os/Bundle;)V
    .locals 3
    .param p1, "savedInstanceState"    # Landroid/os/Bundle;

    .prologue
    .line 43
    invoke-super {p0, p1}, Landroid/app/Fragment;->onCreate(Landroid/os/Bundle;)V

    .line 44
    iget-object v0, p0, Lcom/yasirkula/unity/FileBrowserPermissionFragment;->permissionReceiver:Lcom/yasirkula/unity/FileBrowserPermissionReceiver;

    if-nez v0, :cond_0

    .line 46
    invoke-virtual {p0}, Lcom/yasirkula/unity/FileBrowserPermissionFragment;->getFragmentManager()Landroid/app/FragmentManager;

    move-result-object v0

    invoke-virtual {v0}, Landroid/app/FragmentManager;->beginTransaction()Landroid/app/FragmentTransaction;

    move-result-object v0

    invoke-virtual {v0, p0}, Landroid/app/FragmentTransaction;->remove(Landroid/app/Fragment;)Landroid/app/FragmentTransaction;

    move-result-object v0

    invoke-virtual {v0}, Landroid/app/FragmentTransaction;->commit()I

    .line 54
    :goto_0
    return-void

    .line 50
    :cond_0
    const/4 v0, 0x2

    new-array v0, v0, [Ljava/lang/String;

    const/4 v1, 0x0

    const-string v2, "android.permission.WRITE_EXTERNAL_STORAGE"

    aput-object v2, v0, v1

    const/4 v1, 0x1

    const-string v2, "android.permission.READ_EXTERNAL_STORAGE"

    aput-object v2, v0, v1

    const v1, 0x1e2fd

    invoke-virtual {p0, v0, v1}, Lcom/yasirkula/unity/FileBrowserPermissionFragment;->requestPermissions([Ljava/lang/String;I)V

    goto :goto_0
.end method

.method public onRequestPermissionsResult(I[Ljava/lang/String;[I)V
    .locals 4
    .param p1, "requestCode"    # I
    .param p2, "permissions"    # [Ljava/lang/String;
    .param p3, "grantResults"    # [I

    .prologue
    .line 59
    const v2, 0x1e2fd

    if-eq p1, v2, :cond_0

    .line 87
    :goto_0
    return-void

    .line 65
    :cond_0
    const/4 v1, 0x1

    .line 66
    .local v1, "result":I
    array-length v2, p2

    if-eqz v2, :cond_1

    array-length v2, p3

    if-nez v2, :cond_3

    .line 67
    :cond_1
    const/4 v1, 0x2

    .line 85
    :cond_2
    :goto_1
    iget-object v2, p0, Lcom/yasirkula/unity/FileBrowserPermissionFragment;->permissionReceiver:Lcom/yasirkula/unity/FileBrowserPermissionReceiver;

    invoke-interface {v2, v1}, Lcom/yasirkula/unity/FileBrowserPermissionReceiver;->OnPermissionResult(I)V

    .line 86
    invoke-virtual {p0}, Lcom/yasirkula/unity/FileBrowserPermissionFragment;->getFragmentManager()Landroid/app/FragmentManager;

    move-result-object v2

    invoke-virtual {v2}, Landroid/app/FragmentManager;->beginTransaction()Landroid/app/FragmentTransaction;

    move-result-object v2

    invoke-virtual {v2, p0}, Landroid/app/FragmentTransaction;->remove(Landroid/app/Fragment;)Landroid/app/FragmentTransaction;

    move-result-object v2

    invoke-virtual {v2}, Landroid/app/FragmentTransaction;->commit()I

    goto :goto_0

    .line 70
    :cond_3
    const/4 v0, 0x0

    .local v0, "i":I
    :goto_2
    array-length v2, p2

    if-ge v0, v2, :cond_2

    array-length v2, p3

    if-ge v0, v2, :cond_2

    .line 72
    aget v2, p3, v0

    const/4 v3, -0x1

    if-ne v2, v3, :cond_5

    .line 74
    aget-object v2, p2, v0

    invoke-virtual {p0, v2}, Lcom/yasirkula/unity/FileBrowserPermissionFragment;->shouldShowRequestPermissionRationale(Ljava/lang/String;)Z

    move-result v2

    if-nez v2, :cond_4

    .line 76
    const/4 v1, 0x0

    .line 77
    goto :goto_1

    .line 80
    :cond_4
    const/4 v1, 0x2

    .line 70
    :cond_5
    add-int/lit8 v0, v0, 0x1

    goto :goto_2
.end method
