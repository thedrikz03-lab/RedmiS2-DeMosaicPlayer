.class public Lcom/yasirkula/unity/FileBrowser;
.super Ljava/lang/Object;
.source "FileBrowser.java"


# direct methods
.method public constructor <init>()V
    .locals 0

    .prologue
    .line 18
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static CheckPermission(Landroid/content/Context;)I
    .locals 2
    .param p0, "context"    # Landroid/content/Context;

    .prologue
    .line 95
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x17

    if-ge v0, v1, :cond_0

    .line 96
    const/4 v0, 0x1

    .line 98
    :goto_0
    return v0

    :cond_0
    invoke-static {p0}, Lcom/yasirkula/unity/FileBrowser;->CheckPermissionInternal(Landroid/content/Context;)I

    move-result v0

    goto :goto_0
.end method

.method private static CheckPermissionInternal(Landroid/content/Context;)I
    .locals 1
    .param p0, "context"    # Landroid/content/Context;
    .annotation build Landroid/annotation/TargetApi;
        value = 0x17
    .end annotation

    .prologue
    .line 105
    const-string v0, "android.permission.WRITE_EXTERNAL_STORAGE"

    invoke-virtual {p0, v0}, Landroid/content/Context;->checkSelfPermission(Ljava/lang/String;)I

    move-result v0

    if-nez v0, :cond_0

    const-string v0, "android.permission.READ_EXTERNAL_STORAGE"

    .line 106
    invoke-virtual {p0, v0}, Landroid/content/Context;->checkSelfPermission(Ljava/lang/String;)I

    move-result v0

    if-nez v0, :cond_0

    .line 107
    const/4 v0, 0x1

    .line 109
    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public static GetExternalDrives()Ljava/lang/String;
    .locals 19

    .prologue
    .line 22
    invoke-static {}, Landroid/os/Environment;->getExternalStorageDirectory()Ljava/io/File;

    move-result-object v8

    .line 23
    .local v8, "primary":Ljava/io/File;
    invoke-virtual {v8}, Ljava/io/File;->getAbsolutePath()Ljava/lang/String;

    move-result-object v9

    .line 25
    .local v9, "primaryPath":Ljava/lang/String;
    new-instance v13, Ljava/lang/StringBuilder;

    invoke-direct {v13}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v13, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v13

    const-string v14, ":"

    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v13

    invoke-virtual {v13}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v10

    .line 29
    .local v10, "result":Ljava/lang/String;
    const-string v13, "SECONDARY_STORAGE"

    invoke-static {v13}, Ljava/lang/System;->getenv(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v12

    .line 30
    .local v12, "strSDCardPath":Ljava/lang/String;
    if-eqz v12, :cond_0

    invoke-virtual {v12}, Ljava/lang/String;->length()I

    move-result v13

    if-nez v13, :cond_1

    .line 31
    :cond_0
    const-string v13, "EXTERNAL_SDCARD_STORAGE"

    invoke-static {v13}, Ljava/lang/System;->getenv(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v12

    .line 33
    :cond_1
    if-eqz v12, :cond_3

    invoke-virtual {v12}, Ljava/lang/String;->length()I

    move-result v13

    if-lez v13, :cond_3

    .line 35
    const-string v13, ":"

    invoke-virtual {v12, v13}, Ljava/lang/String;->split(Ljava/lang/String;)[Ljava/lang/String;

    move-result-object v2

    .line 36
    .local v2, "externalPaths":[Ljava/lang/String;
    const/4 v5, 0x0

    .local v5, "i":I
    :goto_0
    array-length v13, v2

    if-ge v5, v13, :cond_3

    .line 38
    aget-object v6, v2, v5

    .line 39
    .local v6, "path":Ljava/lang/String;
    if-eqz v6, :cond_2

    invoke-virtual {v6}, Ljava/lang/String;->length()I

    move-result v13

    if-lez v13, :cond_2

    .line 41
    new-instance v3, Ljava/io/File;

    invoke-direct {v3, v6}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    .line 42
    .local v3, "file":Ljava/io/File;
    invoke-virtual {v3}, Ljava/io/File;->exists()Z

    move-result v13

    if-eqz v13, :cond_2

    invoke-virtual {v3}, Ljava/io/File;->isDirectory()Z

    move-result v13

    if-eqz v13, :cond_2

    invoke-virtual {v3}, Ljava/io/File;->canRead()Z

    move-result v13

    if-eqz v13, :cond_2

    invoke-virtual {v3}, Ljava/io/File;->getAbsolutePath()Ljava/lang/String;

    move-result-object v13

    invoke-virtual {v13, v9}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v13

    if-nez v13, :cond_2

    .line 44
    new-instance v13, Ljava/lang/StringBuilder;

    invoke-direct {v13}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v3}, Ljava/io/File;->getAbsolutePath()Ljava/lang/String;

    move-result-object v14

    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v13

    sget-object v14, Ljava/io/File;->separator:Ljava/lang/String;

    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v13

    const-string v14, "Android"

    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v13

    invoke-virtual {v13}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 45
    .local v1, "absolutePath":Ljava/lang/String;
    new-instance v13, Ljava/io/File;

    invoke-direct {v13, v1}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    invoke-virtual {v13}, Ljava/io/File;->exists()Z

    move-result v13

    if-eqz v13, :cond_2

    .line 50
    :try_start_0
    invoke-virtual {v8}, Ljava/io/File;->getCanonicalPath()Ljava/lang/String;

    move-result-object v13

    invoke-virtual {v3}, Ljava/io/File;->getCanonicalPath()Ljava/lang/String;

    move-result-object v14

    invoke-virtual {v13, v14}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v13

    if-nez v13, :cond_2

    .line 51
    new-instance v13, Ljava/lang/StringBuilder;

    invoke-direct {v13}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v13, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v13

    invoke-virtual {v3}, Ljava/io/File;->getAbsolutePath()Ljava/lang/String;

    move-result-object v14

    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v13

    const-string v14, ":"

    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v13

    invoke-virtual {v13}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;
    :try_end_0
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_0} :catch_2

    move-result-object v10

    .line 36
    .end local v1    # "absolutePath":Ljava/lang/String;
    .end local v3    # "file":Ljava/io/File;
    :cond_2
    :goto_1
    add-int/lit8 v5, v5, 0x1

    goto/16 :goto_0

    .line 62
    .end local v2    # "externalPaths":[Ljava/lang/String;
    .end local v5    # "i":I
    .end local v6    # "path":Ljava/lang/String;
    :cond_3
    const/4 v13, 0x7

    new-array v7, v13, [Ljava/lang/String;

    const/4 v13, 0x0

    const-string v14, "/storage"

    aput-object v14, v7, v13

    const/4 v13, 0x1

    const-string v14, "/mnt"

    aput-object v14, v7, v13

    const/4 v13, 0x2

    const-string v14, "/storage/removable"

    aput-object v14, v7, v13

    const/4 v13, 0x3

    const-string v14, "/removable"

    aput-object v14, v7, v13

    const/4 v13, 0x4

    const-string v14, "/data"

    aput-object v14, v7, v13

    const/4 v13, 0x5

    const-string v14, "/mnt/media_rw"

    aput-object v14, v7, v13

    const/4 v13, 0x6

    const-string v14, "/mnt/sdcard0"

    aput-object v14, v7, v13

    .line 64
    .local v7, "possibleRoots":[Ljava/lang/String;
    array-length v15, v7

    const/4 v13, 0x0

    move v14, v13

    :goto_2
    if-ge v14, v15, :cond_6

    aget-object v11, v7, v14

    .line 68
    .local v11, "root":Ljava/lang/String;
    :try_start_1
    new-instance v13, Ljava/io/File;

    invoke-direct {v13, v11}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    invoke-virtual {v13}, Ljava/io/File;->listFiles()[Ljava/io/File;

    move-result-object v4

    .line 69
    .local v4, "fileList":[Ljava/io/File;
    array-length v0, v4

    move/from16 v16, v0

    const/4 v13, 0x0

    :goto_3
    move/from16 v0, v16

    if-ge v13, v0, :cond_5

    aget-object v3, v4, v13

    .line 71
    .restart local v3    # "file":Ljava/io/File;
    invoke-virtual {v3}, Ljava/io/File;->exists()Z

    move-result v17

    if-eqz v17, :cond_4

    invoke-virtual {v3}, Ljava/io/File;->isDirectory()Z

    move-result v17

    if-eqz v17, :cond_4

    invoke-virtual {v3}, Ljava/io/File;->canRead()Z

    move-result v17

    if-eqz v17, :cond_4

    invoke-virtual {v3}, Ljava/io/File;->getAbsolutePath()Ljava/lang/String;

    move-result-object v17

    move-object/from16 v0, v17

    invoke-virtual {v0, v9}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v17

    if-nez v17, :cond_4

    .line 73
    new-instance v17, Ljava/lang/StringBuilder;

    invoke-direct/range {v17 .. v17}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v3}, Ljava/io/File;->getAbsolutePath()Ljava/lang/String;

    move-result-object v18

    invoke-virtual/range {v17 .. v18}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v17

    sget-object v18, Ljava/io/File;->separator:Ljava/lang/String;

    invoke-virtual/range {v17 .. v18}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v17

    const-string v18, "Android"

    invoke-virtual/range {v17 .. v18}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v17

    invoke-virtual/range {v17 .. v17}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 74
    .restart local v1    # "absolutePath":Ljava/lang/String;
    new-instance v17, Ljava/io/File;

    move-object/from16 v0, v17

    invoke-direct {v0, v1}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    invoke-virtual/range {v17 .. v17}, Ljava/io/File;->exists()Z
    :try_end_1
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_1} :catch_0

    move-result v17

    if-eqz v17, :cond_4

    .line 79
    :try_start_2
    invoke-virtual {v8}, Ljava/io/File;->getCanonicalPath()Ljava/lang/String;

    move-result-object v17

    invoke-virtual {v3}, Ljava/io/File;->getCanonicalPath()Ljava/lang/String;

    move-result-object v18

    invoke-virtual/range {v17 .. v18}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v17

    if-nez v17, :cond_4

    .line 80
    new-instance v17, Ljava/lang/StringBuilder;

    invoke-direct/range {v17 .. v17}, Ljava/lang/StringBuilder;-><init>()V

    move-object/from16 v0, v17

    invoke-virtual {v0, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v17

    invoke-virtual {v3}, Ljava/io/File;->getAbsolutePath()Ljava/lang/String;

    move-result-object v18

    invoke-virtual/range {v17 .. v18}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v17

    const-string v18, ":"

    invoke-virtual/range {v17 .. v18}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v17

    invoke-virtual/range {v17 .. v17}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;
    :try_end_2
    .catch Ljava/lang/Exception; {:try_start_2 .. :try_end_2} :catch_1

    move-result-object v10

    .line 69
    .end local v1    # "absolutePath":Ljava/lang/String;
    :cond_4
    :goto_4
    add-int/lit8 v13, v13, 0x1

    goto :goto_3

    .line 87
    .end local v3    # "file":Ljava/io/File;
    .end local v4    # "fileList":[Ljava/io/File;
    :catch_0
    move-exception v13

    .line 64
    :cond_5
    add-int/lit8 v13, v14, 0x1

    move v14, v13

    goto/16 :goto_2

    .line 90
    .end local v11    # "root":Ljava/lang/String;
    :cond_6
    return-object v10

    .line 82
    .restart local v1    # "absolutePath":Ljava/lang/String;
    .restart local v3    # "file":Ljava/io/File;
    .restart local v4    # "fileList":[Ljava/io/File;
    .restart local v11    # "root":Ljava/lang/String;
    :catch_1
    move-exception v17

    goto :goto_4

    .line 53
    .end local v4    # "fileList":[Ljava/io/File;
    .end local v7    # "possibleRoots":[Ljava/lang/String;
    .end local v11    # "root":Ljava/lang/String;
    .restart local v2    # "externalPaths":[Ljava/lang/String;
    .restart local v5    # "i":I
    .restart local v6    # "path":Ljava/lang/String;
    :catch_2
    move-exception v13

    goto/16 :goto_1
.end method

.method public static RequestPermission(Landroid/content/Context;Lcom/yasirkula/unity/FileBrowserPermissionReceiver;I)V
    .locals 4
    .param p0, "context"    # Landroid/content/Context;
    .param p1, "permissionReceiver"    # Lcom/yasirkula/unity/FileBrowserPermissionReceiver;
    .param p2, "lastCheckResult"    # I

    .prologue
    const/4 v3, 0x1

    const/4 v2, 0x0

    .line 115
    invoke-static {p0}, Lcom/yasirkula/unity/FileBrowser;->CheckPermission(Landroid/content/Context;)I

    move-result v1

    if-ne v1, v3, :cond_0

    .line 117
    invoke-interface {p1, v3}, Lcom/yasirkula/unity/FileBrowserPermissionReceiver;->OnPermissionResult(I)V

    .line 129
    .end local p0    # "context":Landroid/content/Context;
    :goto_0
    return-void

    .line 121
    .restart local p0    # "context":Landroid/content/Context;
    :cond_0
    if-nez p2, :cond_1

    .line 123
    invoke-interface {p1, v2}, Lcom/yasirkula/unity/FileBrowserPermissionReceiver;->OnPermissionResult(I)V

    goto :goto_0

    .line 127
    :cond_1
    new-instance v0, Lcom/yasirkula/unity/FileBrowserPermissionFragment;

    invoke-direct {v0, p1}, Lcom/yasirkula/unity/FileBrowserPermissionFragment;-><init>(Lcom/yasirkula/unity/FileBrowserPermissionReceiver;)V

    .line 128
    .local v0, "request":Landroid/app/Fragment;
    check-cast p0, Landroid/app/Activity;

    .end local p0    # "context":Landroid/content/Context;
    invoke-virtual {p0}, Landroid/app/Activity;->getFragmentManager()Landroid/app/FragmentManager;

    move-result-object v1

    invoke-virtual {v1}, Landroid/app/FragmentManager;->beginTransaction()Landroid/app/FragmentTransaction;

    move-result-object v1

    invoke-virtual {v1, v2, v0}, Landroid/app/FragmentTransaction;->add(ILandroid/app/Fragment;)Landroid/app/FragmentTransaction;

    move-result-object v1

    invoke-virtual {v1}, Landroid/app/FragmentTransaction;->commit()I

    goto :goto_0
.end method
