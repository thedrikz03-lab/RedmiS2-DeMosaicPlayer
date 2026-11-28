.class public Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;
.super Landroid/app/Fragment;
.source "LifecycleFragment.java"


# instance fields
.field private mCallbacks:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List",
            "<",
            "Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>()V
    .locals 1

    .prologue
    .line 14
    invoke-direct {p0}, Landroid/app/Fragment;-><init>()V

    .line 15
    new-instance v0, Ljava/util/LinkedList;

    invoke-direct {v0}, Ljava/util/LinkedList;-><init>()V

    iput-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    .line 16
    return-void
.end method


# virtual methods
.method public AddLifecycleListener(Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;)V
    .locals 1
    .param p1, "callbacks"    # Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;

    .prologue
    .line 19
    iget-object v0, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v0, p1}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 20
    return-void
.end method

.method public onDestroy()V
    .locals 3

    .prologue
    .line 64
    invoke-super {p0}, Landroid/app/Fragment;->onDestroy()V

    .line 65
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    if-eqz v1, :cond_0

    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 66
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;

    .line 67
    .local v0, "listener":Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;->onDestroyed()V

    goto :goto_0

    .line 70
    .end local v0    # "listener":Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
    :cond_0
    return-void
.end method

.method public onPause()V
    .locals 3

    .prologue
    .line 44
    invoke-super {p0}, Landroid/app/Fragment;->onPause()V

    .line 45
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    if-eqz v1, :cond_0

    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 46
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;

    .line 47
    .local v0, "listener":Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;->onPaused()V

    goto :goto_0

    .line 50
    .end local v0    # "listener":Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
    :cond_0
    return-void
.end method

.method public onResume()V
    .locals 3

    .prologue
    .line 34
    invoke-super {p0}, Landroid/app/Fragment;->onResume()V

    .line 35
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    if-eqz v1, :cond_0

    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 36
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;

    .line 37
    .local v0, "listener":Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;->onResumed()V

    goto :goto_0

    .line 40
    .end local v0    # "listener":Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
    :cond_0
    return-void
.end method

.method public onStart()V
    .locals 3

    .prologue
    .line 24
    invoke-super {p0}, Landroid/app/Fragment;->onStart()V

    .line 25
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    if-eqz v1, :cond_0

    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 26
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;

    .line 27
    .local v0, "listener":Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;->onStarted()V

    goto :goto_0

    .line 30
    .end local v0    # "listener":Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
    :cond_0
    return-void
.end method

.method public onStop()V
    .locals 3

    .prologue
    .line 54
    invoke-super {p0}, Landroid/app/Fragment;->onStop()V

    .line 55
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    if-eqz v1, :cond_0

    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_0

    .line 56
    iget-object v1, p0, Lunitydirectionkit/universalmediaplayer/core/LifecycleFragment;->mCallbacks:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_0

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;

    .line 57
    .local v0, "listener":Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
    invoke-interface {v0}, Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;->onStopped()V

    goto :goto_0

    .line 60
    .end local v0    # "listener":Lunitydirectionkit/universalmediaplayer/core/CustomLifecycleCallbacks;
    :cond_0
    return-void
.end method
