.class public Lorg/videolan/libvlc/util/AndroidUtil;
.super Ljava/lang/Object;
.source "AndroidUtil.java"


# static fields
.field public static final isHoneycombMr1OrLater:Z

.field public static final isHoneycombMr2OrLater:Z

.field public static final isHoneycombOrLater:Z

.field public static final isICSOrLater:Z

.field public static final isJellyBeanMR1OrLater:Z

.field public static final isJellyBeanMR2OrLater:Z

.field public static final isJellyBeanOrLater:Z

.field public static final isKitKatOrLater:Z

.field public static final isLolliPopOrLater:Z

.field public static final isMarshMallowOrLater:Z

.field public static final isNougatOrLater:Z

.field public static final isOOrLater:Z


# direct methods
.method static constructor <clinit>()V
    .locals 4

    .prologue
    const/4 v1, 0x1

    const/4 v2, 0x0

    .line 30
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x1a

    if-lt v0, v3, :cond_c

    move v0, v1

    :goto_0
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isOOrLater:Z

    .line 31
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isOOrLater:Z

    if-nez v0, :cond_0

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x18

    if-lt v0, v3, :cond_d

    :cond_0
    move v0, v1

    :goto_1
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isNougatOrLater:Z

    .line 32
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isNougatOrLater:Z

    if-nez v0, :cond_1

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x17

    if-lt v0, v3, :cond_e

    :cond_1
    move v0, v1

    :goto_2
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isMarshMallowOrLater:Z

    .line 33
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isMarshMallowOrLater:Z

    if-nez v0, :cond_2

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x15

    if-lt v0, v3, :cond_f

    :cond_2
    move v0, v1

    :goto_3
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isLolliPopOrLater:Z

    .line 34
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isLolliPopOrLater:Z

    if-nez v0, :cond_3

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x13

    if-lt v0, v3, :cond_10

    :cond_3
    move v0, v1

    :goto_4
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isKitKatOrLater:Z

    .line 35
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isKitKatOrLater:Z

    if-nez v0, :cond_4

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x12

    if-lt v0, v3, :cond_11

    :cond_4
    move v0, v1

    :goto_5
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isJellyBeanMR2OrLater:Z

    .line 36
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isJellyBeanMR2OrLater:Z

    if-nez v0, :cond_5

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x11

    if-lt v0, v3, :cond_12

    :cond_5
    move v0, v1

    :goto_6
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isJellyBeanMR1OrLater:Z

    .line 37
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isJellyBeanMR1OrLater:Z

    if-nez v0, :cond_6

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x10

    if-lt v0, v3, :cond_13

    :cond_6
    move v0, v1

    :goto_7
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isJellyBeanOrLater:Z

    .line 38
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isJellyBeanOrLater:Z

    if-nez v0, :cond_7

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0xe

    if-lt v0, v3, :cond_14

    :cond_7
    move v0, v1

    :goto_8
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isICSOrLater:Z

    .line 39
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isICSOrLater:Z

    if-nez v0, :cond_8

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0xd

    if-lt v0, v3, :cond_15

    :cond_8
    move v0, v1

    :goto_9
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isHoneycombMr2OrLater:Z

    .line 40
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isHoneycombMr2OrLater:Z

    if-nez v0, :cond_9

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0xc

    if-lt v0, v3, :cond_16

    :cond_9
    move v0, v1

    :goto_a
    sput-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isHoneycombMr1OrLater:Z

    .line 41
    sget-boolean v0, Lorg/videolan/libvlc/util/AndroidUtil;->isHoneycombMr1OrLater:Z

    if-nez v0, :cond_a

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0xb

    if-lt v0, v3, :cond_b

    :cond_a
    move v2, v1

    :cond_b
    sput-boolean v2, Lorg/videolan/libvlc/util/AndroidUtil;->isHoneycombOrLater:Z

    return-void

    :cond_c
    move v0, v2

    .line 30
    goto/16 :goto_0

    :cond_d
    move v0, v2

    .line 31
    goto/16 :goto_1

    :cond_e
    move v0, v2

    .line 32
    goto :goto_2

    :cond_f
    move v0, v2

    .line 33
    goto :goto_3

    :cond_10
    move v0, v2

    .line 34
    goto :goto_4

    :cond_11
    move v0, v2

    .line 35
    goto :goto_5

    :cond_12
    move v0, v2

    .line 36
    goto :goto_6

    :cond_13
    move v0, v2

    .line 37
    goto :goto_7

    :cond_14
    move v0, v2

    .line 38
    goto :goto_8

    :cond_15
    move v0, v2

    .line 39
    goto :goto_9

    :cond_16
    move v0, v2

    .line 40
    goto :goto_a
.end method

.method public constructor <init>()V
    .locals 0

    .prologue
    .line 28
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static FileToUri(Ljava/io/File;)Landroid/net/Uri;
    .locals 1
    .param p0, "file"    # Ljava/io/File;

    .prologue
    .line 65
    invoke-static {p0}, Landroid/net/Uri;->fromFile(Ljava/io/File;)Landroid/net/Uri;

    move-result-object v0

    return-object v0
.end method

.method public static LocationToUri(Ljava/lang/String;)Landroid/net/Uri;
    .locals 3
    .param p0, "location"    # Ljava/lang/String;

    .prologue
    .line 58
    invoke-static {p0}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v0

    .line 59
    .local v0, "uri":Landroid/net/Uri;
    invoke-virtual {v0}, Landroid/net/Uri;->getScheme()Ljava/lang/String;

    move-result-object v1

    if-nez v1, :cond_0

    .line 60
    new-instance v1, Ljava/lang/IllegalArgumentException;

    const-string v2, "location has no scheme"

    invoke-direct {v1, v2}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v1

    .line 61
    :cond_0
    return-object v0
.end method

.method public static PathToUri(Ljava/lang/String;)Landroid/net/Uri;
    .locals 1
    .param p0, "path"    # Ljava/lang/String;

    .prologue
    .line 54
    new-instance v0, Ljava/io/File;

    invoke-direct {v0, p0}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    invoke-static {v0}, Landroid/net/Uri;->fromFile(Ljava/io/File;)Landroid/net/Uri;

    move-result-object v0

    return-object v0
.end method

.method public static UriToFile(Landroid/net/Uri;)Ljava/io/File;
    .locals 4
    .param p0, "uri"    # Landroid/net/Uri;

    .prologue
    .line 44
    new-instance v0, Ljava/io/File;

    invoke-virtual {p0}, Landroid/net/Uri;->getPath()Ljava/lang/String;

    move-result-object v1

    const-string v2, "file://"

    const-string v3, ""

    invoke-virtual {v1, v2, v3}, Ljava/lang/String;->replaceFirst(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    return-object v0
.end method
