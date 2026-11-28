.class public Lcom/google/vr/cardboard/ContextUtils;
.super Ljava/lang/Object;
.source "SourceFile"


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static canGetActivity(Landroid/content/Context;)Z
    .locals 1

    .prologue
    .line 11
    invoke-static {p0}, Lcom/google/vr/cardboard/ContextUtils;->getActivity(Landroid/content/Context;)Landroid/app/Activity;

    move-result-object v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public static getActivity(Landroid/content/Context;)Landroid/app/Activity;
    .locals 3

    .prologue
    const/4 v2, 0x0

    .line 2
    move-object v0, p0

    :goto_0
    if-nez v0, :cond_0

    move-object v0, v2

    .line 10
    :goto_1
    return-object v0

    .line 4
    :cond_0
    instance-of v1, v0, Landroid/app/Activity;

    if-eqz v1, :cond_1

    .line 5
    check-cast v0, Landroid/app/Activity;

    goto :goto_1

    .line 6
    :cond_1
    instance-of v1, v0, Landroid/content/ContextWrapper;

    if-eqz v1, :cond_2

    move-object v1, v0

    .line 7
    check-cast v1, Landroid/content/ContextWrapper;

    invoke-virtual {v1}, Landroid/content/ContextWrapper;->getBaseContext()Landroid/content/Context;

    move-result-object p0

    .line 8
    if-eq p0, v0, :cond_2

    move-object v0, p0

    .line 9
    goto :goto_0

    :cond_2
    move-object v0, v2

    .line 10
    goto :goto_1
.end method

.method public static getComponentName(Landroid/content/Context;)Landroid/content/ComponentName;
    .locals 1

    .prologue
    .line 12
    instance-of v0, p0, Lcom/google/vr/cardboard/VrContextWrapper;

    if-eqz v0, :cond_0

    .line 13
    check-cast p0, Lcom/google/vr/cardboard/VrContextWrapper;

    invoke-virtual {p0}, Lcom/google/vr/cardboard/VrContextWrapper;->getVrComponent()Landroid/content/ComponentName;

    move-result-object v0

    .line 17
    :goto_0
    return-object v0

    .line 14
    :cond_0
    invoke-static {p0}, Lcom/google/vr/cardboard/ContextUtils;->getActivity(Landroid/content/Context;)Landroid/app/Activity;

    move-result-object v0

    .line 15
    if-eqz v0, :cond_1

    .line 16
    invoke-virtual {v0}, Landroid/app/Activity;->getComponentName()Landroid/content/ComponentName;

    move-result-object v0

    goto :goto_0

    .line 17
    :cond_1
    const/4 v0, 0x0

    goto :goto_0
.end method
