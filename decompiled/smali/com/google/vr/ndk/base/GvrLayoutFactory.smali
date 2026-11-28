.class public Lcom/google/vr/ndk/base/GvrLayoutFactory;
.super Ljava/lang/Object;
.source "SourceFile"


# static fields
.field static final MIN_VRCORE_API_VERSION:I = 0x11

.field private static final TAG:Ljava/lang/String; = "GvrLayoutFactory"


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static create(Landroid/content/Context;)Lcom/google/vr/vrcore/library/api/IGvrLayout;
    .locals 3

    .prologue
    .line 2
    invoke-static {p0}, Lcom/google/vr/ndk/base/GvrLayoutFactory;->tryCreateFromVrCorePackage(Landroid/content/Context;)Lcom/google/vr/vrcore/library/api/IGvrLayout;

    move-result-object v0

    .line 3
    if-nez v0, :cond_1

    .line 4
    invoke-static {}, Lcom/google/vr/ndk/base/GvrApi;->usingShimLibrary()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 5
    new-instance v0, Ljava/lang/IllegalStateException;

    const-string v1, "Client shim failed to load GvrLayout from VrCore."

    invoke-direct {v0, v1}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 6
    :cond_0
    invoke-static {p0}, Lcom/google/vr/ndk/base/GvrLayoutFactory;->createFromCurrentPackage(Landroid/content/Context;)Lcom/google/vr/vrcore/library/api/IGvrLayout;

    move-result-object v0

    .line 7
    const-string v1, "GvrLayoutFactory"

    const-string v2, "Loaded GvrLayout from SDK."

    invoke-static {v1, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 8
    :cond_1
    return-object v0
.end method

.method private static createFromCurrentPackage(Landroid/content/Context;)Lcom/google/vr/vrcore/library/api/IGvrLayout;
    .locals 2

    .prologue
    .line 10
    new-instance v0, Lcom/google/vr/ndk/base/GvrLayoutImplWrapper;

    new-instance v1, Lcom/google/vr/ndk/base/GvrLayoutImpl;

    invoke-direct {v1, p0}, Lcom/google/vr/ndk/base/GvrLayoutImpl;-><init>(Landroid/content/Context;)V

    invoke-direct {v0, v1}, Lcom/google/vr/ndk/base/GvrLayoutImplWrapper;-><init>(Lcom/google/vr/ndk/base/GvrLayoutImpl;)V

    return-object v0
.end method

.method public static createFromCurrentPackageWithExtensions(Landroid/content/Context;Lcom/google/vr/ndk/base/ExtensionManager;)Lcom/google/vr/vrcore/library/api/IGvrLayout;
    .locals 2

    .prologue
    .line 9
    new-instance v0, Lcom/google/vr/ndk/base/GvrLayoutImplWrapper;

    new-instance v1, Lcom/google/vr/ndk/base/GvrLayoutImpl;

    invoke-direct {v1, p0, p1}, Lcom/google/vr/ndk/base/GvrLayoutImpl;-><init>(Landroid/content/Context;Lcom/google/vr/ndk/base/ExtensionManager;)V

    invoke-direct {v0, v1}, Lcom/google/vr/ndk/base/GvrLayoutImplWrapper;-><init>(Lcom/google/vr/ndk/base/GvrLayoutImpl;)V

    return-object v0
.end method

.method private static tryCreateFromVrCorePackage(Landroid/content/Context;)Lcom/google/vr/vrcore/library/api/IGvrLayout;
    .locals 5

    .prologue
    const/4 v0, 0x0

    .line 11
    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Lcom/google/vr/vrcore/base/api/VrCoreUtils;->isVrCorePackage(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_0

    .line 12
    invoke-static {p0}, Lcom/google/vr/ndk/base/GvrLayoutFactory;->createFromCurrentPackage(Landroid/content/Context;)Lcom/google/vr/vrcore/library/api/IGvrLayout;

    move-result-object v0

    .line 42
    :goto_0
    return-object v0

    .line 13
    :cond_0
    instance-of v1, p0, Lcom/google/vr/cardboard/VrContextWrapper;

    if-eqz v1, :cond_1

    .line 14
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "VrContextWrapper only supported within VrCore."

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 15
    :cond_1
    invoke-static {p0}, Lcom/google/vr/ndk/base/GvrApi;->usingDynamicLibrary(Landroid/content/Context;)Z

    move-result v1

    if-nez v1, :cond_2

    .line 16
    const-string v1, "GvrLayoutFactory"

    const-string v2, "Dynamic library loading disabled, using built-in GvrLayout implementation."

    invoke-static {v1, v2}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0

    .line 18
    :cond_2
    invoke-static {p0}, Lcom/google/vr/ndk/base/SdkConfigurationReader;->getParams(Landroid/content/Context;)Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;

    move-result-object v1

    .line 19
    iget-object v2, v1, Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;->allowDynamicJavaLibraryLoading:Ljava/lang/Boolean;

    if-eqz v2, :cond_3

    iget-object v1, v1, Lcom/google/common/logging/nano/Vr$VREvent$SdkConfigurationParams;->allowDynamicJavaLibraryLoading:Ljava/lang/Boolean;

    .line 20
    invoke-virtual {v1}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v1

    if-nez v1, :cond_4

    .line 21
    :cond_3
    invoke-static {}, Lcom/google/vr/ndk/base/GvrApi;->usingShimLibrary()Z

    move-result v1

    if-nez v1, :cond_4

    .line 22
    const-string v1, "GvrLayoutFactory"

    const-string v2, "Dynamic Java library loading disabled, using built-in GvrLayout implementation."

    invoke-static {v1, v2}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0

    .line 24
    :cond_4
    :try_start_0
    invoke-static {p0}, Lcom/google/vr/vrcore/base/api/VrCoreUtils;->getVrCoreClientApiVersion(Landroid/content/Context;)I

    move-result v1

    const/16 v2, 0x11

    if-ge v1, v2, :cond_5

    .line 25
    const-string v1, "GvrLayoutFactory"

    const-string v2, "VrCore outdated, using built-in GvrLayout implementation."

    invoke-static {v1, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_0
    .catch Lcom/google/vr/vrcore/base/api/VrCoreNotAvailableException; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_0

    .line 29
    :catch_0
    move-exception v1

    const-string v1, "GvrLayoutFactory"

    const-string v2, "VrCore unavailable, using built-in GvrLayout implementation."

    invoke-static {v1, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0

    .line 31
    :cond_5
    :try_start_1
    invoke-static {p0}, Lcom/google/vr/vrcore/library/api/VrCoreLoader;->getRemoteContext(Landroid/content/Context;)Landroid/content/Context;

    move-result-object v1

    .line 32
    invoke-static {p0}, Lcom/google/vr/vrcore/library/api/VrCoreLoader;->getRemoteCreator(Landroid/content/Context;)Lcom/google/vr/vrcore/library/api/IVrCreator;

    move-result-object v2

    .line 34
    invoke-static {v1}, Lcom/google/vr/vrcore/library/api/ObjectWrapper;->wrap(Ljava/lang/Object;)Lcom/google/vr/vrcore/library/api/IObjectWrapper;

    move-result-object v1

    invoke-static {p0}, Lcom/google/vr/vrcore/library/api/ObjectWrapper;->wrap(Ljava/lang/Object;)Lcom/google/vr/vrcore/library/api/IObjectWrapper;

    move-result-object v3

    .line 35
    invoke-interface {v2, v1, v3}, Lcom/google/vr/vrcore/library/api/IVrCreator;->newGvrLayout(Lcom/google/vr/vrcore/library/api/IObjectWrapper;Lcom/google/vr/vrcore/library/api/IObjectWrapper;)Lcom/google/vr/vrcore/library/api/IGvrLayout;

    move-result-object v1

    .line 36
    if-eqz v1, :cond_6

    .line 37
    const-string v2, "GvrLayoutFactory"

    const-string v3, "Successfully loaded GvrLayout from VrCore."

    invoke-static {v2, v3}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    :goto_1
    move-object v0, v1

    .line 39
    goto :goto_0

    .line 38
    :cond_6
    const-string v2, "GvrLayoutFactory"

    const-string v3, "GvrLayout creation from VrCore failed."

    invoke-static {v2, v3}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_1
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_1} :catch_1

    goto :goto_1

    .line 40
    :catch_1
    move-exception v1

    .line 41
    const-string v2, "GvrLayoutFactory"

    invoke-static {v1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/String;->length()I

    move-result v3

    add-int/lit8 v3, v3, 0x28

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4, v3}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v3, "Failed to load GvrLayout from VrCore:\n  "

    invoke-virtual {v4, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v2, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    goto/16 :goto_0
.end method
