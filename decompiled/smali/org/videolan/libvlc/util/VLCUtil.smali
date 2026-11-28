.class public Lorg/videolan/libvlc/util/VLCUtil;
.super Ljava/lang/Object;
.source "VLCUtil.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lorg/videolan/libvlc/util/VLCUtil$ElfData;,
        Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;
    }
.end annotation


# static fields
.field private static final CPU_archs:[Ljava/lang/String;

.field private static final ELF_HEADER_SIZE:I = 0x34

.field private static final EM_386:I = 0x3

.field private static final EM_AARCH64:I = 0xb7

.field private static final EM_ARM:I = 0x28

.field private static final EM_MIPS:I = 0x8

.field private static final EM_X86_64:I = 0x3e

.field private static final SECTION_HEADER_SIZE:I = 0x28

.field private static final SHT_ARM_ATTRIBUTES:I = 0x70000003

.field public static final TAG:Ljava/lang/String; = "VLC/LibVLC/Util"

.field private static final URI_AUTHORIZED_CHARS:Ljava/lang/String; = "\'()*"

.field private static errorMsg:Ljava/lang/String;

.field private static isCompatible:Z

.field private static machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;


# direct methods
.method static constructor <clinit>()V
    .locals 3

    .prologue
    const/4 v0, 0x0

    const/4 v2, 0x0

    .line 48
    sput-object v0, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    .line 49
    sput-boolean v2, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    .line 266
    sput-object v0, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    .line 330
    const/16 v0, 0xf

    new-array v0, v0, [Ljava/lang/String;

    const-string v1, "*Pre-v4"

    aput-object v1, v0, v2

    const/4 v1, 0x1

    const-string v2, "*v4"

    aput-object v2, v0, v1

    const/4 v1, 0x2

    const-string v2, "*v4T"

    aput-object v2, v0, v1

    const/4 v1, 0x3

    const-string v2, "v5T"

    aput-object v2, v0, v1

    const/4 v1, 0x4

    const-string v2, "v5TE"

    aput-object v2, v0, v1

    const/4 v1, 0x5

    const-string v2, "v5TEJ"

    aput-object v2, v0, v1

    const/4 v1, 0x6

    const-string v2, "v6"

    aput-object v2, v0, v1

    const/4 v1, 0x7

    const-string v2, "v6KZ"

    aput-object v2, v0, v1

    const/16 v1, 0x8

    const-string v2, "v6T2"

    aput-object v2, v0, v1

    const/16 v1, 0x9

    const-string v2, "v6K"

    aput-object v2, v0, v1

    const/16 v1, 0xa

    const-string v2, "v7"

    aput-object v2, v0, v1

    const/16 v1, 0xb

    const-string v2, "*v6-M"

    aput-object v2, v0, v1

    const/16 v1, 0xc

    const-string v2, "*v6S-M"

    aput-object v2, v0, v1

    const/16 v1, 0xd

    const-string v2, "*v7E-M"

    aput-object v2, v0, v1

    const/16 v1, 0xe

    const-string v2, "*v8"

    aput-object v2, v0, v1

    sput-object v0, Lorg/videolan/libvlc/util/VLCUtil;->CPU_archs:[Ljava/lang/String;

    return-void
.end method

.method public constructor <init>()V
    .locals 0

    .prologue
    .line 45
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static UriFromMrl(Ljava/lang/String;)Landroid/net/Uri;
    .locals 8
    .param p0, "mrl"    # Ljava/lang/String;

    .prologue
    .line 511
    invoke-virtual {p0}, Ljava/lang/String;->toCharArray()[C

    move-result-object v0

    .line 512
    .local v0, "array":[C
    new-instance v4, Ljava/lang/StringBuilder;

    array-length v5, v0

    mul-int/lit8 v5, v5, 0x2

    invoke-direct {v4, v5}, Ljava/lang/StringBuilder;-><init>(I)V

    .line 513
    .local v4, "sb":Ljava/lang/StringBuilder;
    const/4 v3, 0x0

    .local v3, "i":I
    :goto_0
    array-length v5, v0

    if-ge v3, v5, :cond_1

    .line 514
    aget-char v1, v0, v3

    .line 515
    .local v1, "c":C
    const/16 v5, 0x25

    if-ne v1, v5, :cond_0

    .line 516
    array-length v5, v0

    sub-int/2addr v5, v3

    const/4 v6, 0x3

    if-lt v5, v6, :cond_0

    .line 518
    :try_start_0
    new-instance v5, Ljava/lang/String;

    add-int/lit8 v6, v3, 0x1

    const/4 v7, 0x2

    invoke-direct {v5, v0, v6, v7}, Ljava/lang/String;-><init>([CII)V

    const/16 v6, 0x10

    invoke-static {v5, v6}, Ljava/lang/Integer;->parseInt(Ljava/lang/String;I)I

    move-result v2

    .line 519
    .local v2, "hex":I
    const-string v5, "\'()*"

    invoke-virtual {v5, v2}, Ljava/lang/String;->indexOf(I)I

    move-result v5

    const/4 v6, -0x1

    if-eq v5, v6, :cond_0

    .line 520
    int-to-char v5, v2

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;
    :try_end_0
    .catch Ljava/lang/NumberFormatException; {:try_start_0 .. :try_end_0} :catch_0

    .line 521
    add-int/lit8 v3, v3, 0x2

    .line 513
    .end local v2    # "hex":I
    :goto_1
    add-int/lit8 v3, v3, 0x1

    goto :goto_0

    .line 524
    :catch_0
    move-exception v5

    .line 528
    :cond_0
    invoke-virtual {v4, v1}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    goto :goto_1

    .line 531
    .end local v1    # "c":C
    :cond_1
    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    invoke-static {v5}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v5

    return-object v5
.end method

.method private static close(Ljava/io/Closeable;)V
    .locals 1
    .param p0, "closeable"    # Ljava/io/Closeable;

    .prologue
    .line 578
    if-eqz p0, :cond_0

    .line 580
    :try_start_0
    invoke-interface {p0}, Ljava/io/Closeable;->close()V
    :try_end_0
    .catch Ljava/io/IOException; {:try_start_0 .. :try_end_0} :catch_0

    .line 582
    :cond_0
    :goto_0
    return-void

    .line 581
    :catch_0
    move-exception v0

    goto :goto_0
.end method

.method public static encodeVLCString(Ljava/lang/String;)Ljava/lang/String;
    .locals 7
    .param p0, "mrl"    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .prologue
    .line 543
    invoke-virtual {p0}, Ljava/lang/String;->toCharArray()[C

    move-result-object v0

    .line 544
    .local v0, "array":[C
    new-instance v2, Ljava/lang/StringBuilder;

    array-length v3, v0

    mul-int/lit8 v3, v3, 0x2

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(I)V

    .line 546
    .local v2, "sb":Ljava/lang/StringBuilder;
    array-length v4, v0

    const/4 v3, 0x0

    :goto_0
    if-ge v3, v4, :cond_1

    aget-char v1, v0, v3

    .line 547
    .local v1, "c":C
    const-string v5, "\'()*"

    invoke-virtual {v5, v1}, Ljava/lang/String;->indexOf(I)I

    move-result v5

    const/4 v6, -0x1

    if-eq v5, v6, :cond_0

    .line 548
    const-string v5, "%"

    invoke-virtual {v2, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-static {v1}, Ljava/lang/Integer;->toHexString(I)Ljava/lang/String;

    move-result-object v6

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 546
    :goto_1
    add-int/lit8 v3, v3, 0x1

    goto :goto_0

    .line 550
    :cond_0
    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    goto :goto_1

    .line 552
    .end local v1    # "c":C
    :cond_1
    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    return-object v3
.end method

.method public static encodeVLCUri(Landroid/net/Uri;)Ljava/lang/String;
    .locals 1
    .param p0, "uri"    # Landroid/net/Uri;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .prologue
    .line 535
    invoke-virtual {p0}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Lorg/videolan/libvlc/util/VLCUtil;->encodeVLCString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public static getABIList()[Ljava/lang/String;
    .locals 3

    .prologue
    .line 65
    const/4 v1, 0x2

    new-array v0, v1, [Ljava/lang/String;

    .line 66
    .local v0, "abis":[Ljava/lang/String;
    const/4 v1, 0x0

    sget-object v2, Landroid/os/Build;->CPU_ABI:Ljava/lang/String;

    aput-object v2, v0, v1

    .line 67
    const/4 v1, 0x1

    sget-object v2, Landroid/os/Build;->CPU_ABI2:Ljava/lang/String;

    aput-object v2, v0, v1

    .line 68
    return-object v0
.end method

.method public static getABIList21()[Ljava/lang/String;
    .locals 2
    .annotation build Landroid/annotation/TargetApi;
        value = 0x15
    .end annotation

    .prologue
    .line 57
    sget-object v0, Landroid/os/Build;->SUPPORTED_ABIS:[Ljava/lang/String;

    .line 58
    .local v0, "abis":[Ljava/lang/String;
    if-eqz v0, :cond_0

    array-length v1, v0

    if-nez v1, :cond_1

    .line 59
    :cond_0
    invoke-static {}, Lorg/videolan/libvlc/util/VLCUtil;->getABIList()[Ljava/lang/String;

    move-result-object v0

    .line 60
    .end local v0    # "abis":[Ljava/lang/String;
    :cond_1
    return-object v0
.end method

.method public static getErrorMsg()Ljava/lang/String;
    .locals 1

    .prologue
    .line 52
    sget-object v0, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    return-object v0
.end method

.method public static getMachineSpecs()Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;
    .locals 1

    .prologue
    .line 263
    sget-object v0, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    return-object v0
.end method

.method private static getString(Ljava/nio/ByteBuffer;)Ljava/lang/String;
    .locals 3
    .param p0, "buffer"    # Ljava/nio/ByteBuffer;

    .prologue
    .line 482
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-virtual {p0}, Ljava/nio/ByteBuffer;->limit()I

    move-result v2

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(I)V

    .line 483
    .local v1, "sb":Ljava/lang/StringBuilder;
    :goto_0
    invoke-virtual {p0}, Ljava/nio/ByteBuffer;->remaining()I

    move-result v2

    if-lez v2, :cond_0

    .line 484
    invoke-virtual {p0}, Ljava/nio/ByteBuffer;->get()B

    move-result v2

    int-to-char v0, v2

    .line 485
    .local v0, "c":C
    if-nez v0, :cond_1

    .line 489
    .end local v0    # "c":C
    :cond_0
    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    return-object v2

    .line 487
    .restart local v0    # "c":C
    :cond_1
    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    goto :goto_0
.end method

.method public static getThumbnail(Lorg/videolan/libvlc/LibVLC;Landroid/net/Uri;II)[B
    .locals 4
    .param p0, "libVLC"    # Lorg/videolan/libvlc/LibVLC;
    .param p1, "uri"    # Landroid/net/Uri;
    .param p2, "i_width"    # I
    .param p3, "i_height"    # I

    .prologue
    .line 561
    invoke-virtual {p1}, Landroid/net/Uri;->getLastPathSegment()Ljava/lang/String;

    move-result-object v2

    const-string v3, ".iso"

    invoke-virtual {v2, v3}, Ljava/lang/String;->endsWith(Ljava/lang/String;)Z

    move-result v2

    if-eqz v2, :cond_0

    .line 562
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "dvdsimple://"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {p1}, Landroid/net/Uri;->getEncodedPath()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v2}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object p1

    .line 563
    :cond_0
    new-instance v1, Lorg/videolan/libvlc/Media;

    invoke-direct {v1, p0, p1}, Lorg/videolan/libvlc/Media;-><init>(Lorg/videolan/libvlc/LibVLC;Landroid/net/Uri;)V

    .line 564
    .local v1, "media":Lorg/videolan/libvlc/Media;
    invoke-static {v1, p2, p3}, Lorg/videolan/libvlc/util/VLCUtil;->getThumbnail(Lorg/videolan/libvlc/Media;II)[B

    move-result-object v0

    .line 565
    .local v0, "bytes":[B
    invoke-virtual {v1}, Lorg/videolan/libvlc/Media;->release()V

    .line 566
    return-object v0
.end method

.method public static getThumbnail(Lorg/videolan/libvlc/Media;II)[B
    .locals 1
    .param p0, "media"    # Lorg/videolan/libvlc/Media;
    .param p1, "i_width"    # I
    .param p2, "i_height"    # I

    .prologue
    .line 570
    const-string v0, ":no-audio"

    invoke-virtual {p0, v0}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    .line 571
    const-string v0, ":no-spu"

    invoke-virtual {p0, v0}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    .line 572
    const-string v0, ":no-osd"

    invoke-virtual {p0, v0}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    .line 573
    const-string v0, ":input-fast-seek"

    invoke-virtual {p0, v0}, Lorg/videolan/libvlc/Media;->addOption(Ljava/lang/String;)V

    .line 574
    invoke-static {p0, p1, p2}, Lorg/videolan/libvlc/util/VLCUtil;->nativeGetThumbnail(Lorg/videolan/libvlc/Media;II)[B

    move-result-object v0

    return-object v0
.end method

.method private static getUleb128(Ljava/nio/ByteBuffer;)I
    .locals 3
    .param p0, "buffer"    # Ljava/nio/ByteBuffer;

    .prologue
    .line 493
    const/4 v1, 0x0

    .line 496
    .local v1, "ret":I
    :cond_0
    shl-int/lit8 v1, v1, 0x7

    .line 497
    invoke-virtual {p0}, Ljava/nio/ByteBuffer;->get()B

    move-result v0

    .line 498
    .local v0, "c":I
    and-int/lit8 v2, v0, 0x7f

    or-int/2addr v1, v2

    .line 499
    and-int/lit16 v2, v0, 0x80

    if-gtz v2, :cond_0

    .line 501
    return v1
.end method

.method public static hasCompatibleCPU(Landroid/content/Context;)Z
    .locals 33
    .param p0, "context"    # Landroid/content/Context;

    .prologue
    .line 73
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    if-nez v30, :cond_0

    sget-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    if-eqz v30, :cond_1

    :cond_0
    sget-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    .line 259
    :goto_0
    return v30

    .line 75
    :cond_1
    const/16 v22, 0x0

    .local v22, "hasNeon":Z
    const/16 v20, 0x0

    .local v20, "hasFpu":Z
    const/16 v18, 0x0

    .local v18, "hasArmV6":Z
    const/16 v23, 0x0

    .line 76
    .local v23, "hasPlaceHolder":Z
    const/16 v19, 0x0

    .local v19, "hasArmV7":Z
    const/16 v21, 0x0

    .local v21, "hasMips":Z
    const/16 v24, 0x0

    .local v24, "hasX86":Z
    const/16 v25, 0x0

    .local v25, "is64bits":Z
    const/16 v26, 0x0

    .line 77
    .local v26, "isIntel":Z
    const/high16 v4, -0x40800000    # -1.0f

    .line 78
    .local v4, "bogoMIPS":F
    const/16 v29, 0x0

    .line 82
    .local v29, "processors":I
    sget v30, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v31, 0x15

    move/from16 v0, v30

    move/from16 v1, v31

    if-lt v0, v1, :cond_3

    .line 83
    invoke-static {}, Lorg/videolan/libvlc/util/VLCUtil;->getABIList21()[Ljava/lang/String;

    move-result-object v3

    .line 87
    .local v3, "abis":[Ljava/lang/String;
    :goto_1
    array-length v0, v3

    move/from16 v31, v0

    const/16 v30, 0x0

    :goto_2
    move/from16 v0, v30

    move/from16 v1, v31

    if-ge v0, v1, :cond_8

    aget-object v2, v3, v30

    .line 88
    .local v2, "abi":Ljava/lang/String;
    const-string v32, "x86"

    move-object/from16 v0, v32

    invoke-virtual {v2, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v32

    if-eqz v32, :cond_4

    .line 89
    const/16 v24, 0x1

    .line 87
    :cond_2
    :goto_3
    add-int/lit8 v30, v30, 0x1

    goto :goto_2

    .line 85
    .end local v2    # "abi":Ljava/lang/String;
    .end local v3    # "abis":[Ljava/lang/String;
    :cond_3
    invoke-static {}, Lorg/videolan/libvlc/util/VLCUtil;->getABIList()[Ljava/lang/String;

    move-result-object v3

    .restart local v3    # "abis":[Ljava/lang/String;
    goto :goto_1

    .line 90
    .restart local v2    # "abi":Ljava/lang/String;
    :cond_4
    const-string v32, "x86_64"

    move-object/from16 v0, v32

    invoke-virtual {v2, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v32

    if-eqz v32, :cond_5

    .line 91
    const/16 v24, 0x1

    .line 92
    const/16 v25, 0x1

    goto :goto_3

    .line 93
    :cond_5
    const-string v32, "armeabi-v7a"

    move-object/from16 v0, v32

    invoke-virtual {v2, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v32

    if-eqz v32, :cond_6

    .line 94
    const/16 v19, 0x1

    .line 95
    const/16 v18, 0x1

    goto :goto_3

    .line 96
    :cond_6
    const-string v32, "armeabi"

    move-object/from16 v0, v32

    invoke-virtual {v2, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v32

    if-eqz v32, :cond_7

    .line 97
    const/16 v18, 0x1

    goto :goto_3

    .line 98
    :cond_7
    const-string v32, "arm64-v8a"

    move-object/from16 v0, v32

    invoke-virtual {v2, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v32

    if-eqz v32, :cond_2

    .line 99
    const/16 v22, 0x1

    .line 100
    const/16 v18, 0x1

    .line 101
    const/16 v19, 0x1

    .line 102
    const/16 v25, 0x1

    goto :goto_3

    .line 107
    .end local v2    # "abi":Ljava/lang/String;
    :cond_8
    const/4 v9, 0x0

    .line 108
    .local v9, "elf":Lorg/videolan/libvlc/util/VLCUtil$ElfData;
    const/4 v12, 0x0

    .line 109
    .local v12, "elfHasX86":Z
    const/4 v10, 0x0

    .line 110
    .local v10, "elfHasArm":Z
    const/4 v11, 0x0

    .line 111
    .local v11, "elfHasMips":Z
    const/4 v13, 0x0

    .line 112
    .local v13, "elfIs64bits":Z
    invoke-virtual/range {p0 .. p0}, Landroid/content/Context;->getApplicationInfo()Landroid/content/pm/ApplicationInfo;

    move-result-object v30

    invoke-static/range {v30 .. v30}, Lorg/videolan/libvlc/util/VLCUtil;->searchLibrary(Landroid/content/pm/ApplicationInfo;)Ljava/io/File;

    move-result-object v27

    .line 113
    .local v27, "lib":Ljava/io/File;
    if-eqz v27, :cond_18

    invoke-static/range {v27 .. v27}, Lorg/videolan/libvlc/util/VLCUtil;->readLib(Ljava/io/File;)Lorg/videolan/libvlc/util/VLCUtil$ElfData;

    move-result-object v9

    if-eqz v9, :cond_18

    .line 114
    iget v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_machine:I

    move/from16 v30, v0

    const/16 v31, 0x3

    move/from16 v0, v30

    move/from16 v1, v31

    if-eq v0, v1, :cond_9

    iget v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_machine:I

    move/from16 v30, v0

    const/16 v31, 0x3e

    move/from16 v0, v30

    move/from16 v1, v31

    if-ne v0, v1, :cond_12

    :cond_9
    const/4 v12, 0x1

    .line 115
    :goto_4
    iget v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_machine:I

    move/from16 v30, v0

    const/16 v31, 0x28

    move/from16 v0, v30

    move/from16 v1, v31

    if-eq v0, v1, :cond_a

    iget v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_machine:I

    move/from16 v30, v0

    const/16 v31, 0xb7

    move/from16 v0, v30

    move/from16 v1, v31

    if-ne v0, v1, :cond_13

    :cond_a
    const/4 v10, 0x1

    .line 116
    :goto_5
    iget v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_machine:I

    move/from16 v30, v0

    const/16 v31, 0x8

    move/from16 v0, v30

    move/from16 v1, v31

    if-ne v0, v1, :cond_14

    const/4 v11, 0x1

    .line 117
    :goto_6
    iget-boolean v13, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->is64bits:Z

    .line 119
    const-string v31, "VLC/LibVLC/Util"

    new-instance v30, Ljava/lang/StringBuilder;

    invoke-direct/range {v30 .. v30}, Ljava/lang/StringBuilder;-><init>()V

    const-string v32, "ELF ABI = "

    move-object/from16 v0, v30

    move-object/from16 v1, v32

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v32

    if-eqz v10, :cond_15

    const-string v30, "arm"

    :goto_7
    move-object/from16 v0, v32

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v30

    const-string v32, ", "

    move-object/from16 v0, v30

    move-object/from16 v1, v32

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v32

    if-eqz v13, :cond_17

    const-string v30, "64bits"

    :goto_8
    move-object/from16 v0, v32

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v30

    invoke-virtual/range {v30 .. v30}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v30

    move-object/from16 v0, v31

    move-object/from16 v1, v30

    invoke-static {v0, v1}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 121
    const-string v30, "VLC/LibVLC/Util"

    new-instance v31, Ljava/lang/StringBuilder;

    invoke-direct/range {v31 .. v31}, Ljava/lang/StringBuilder;-><init>()V

    const-string v32, "ELF arch = "

    invoke-virtual/range {v31 .. v32}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v31

    iget-object v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->att_arch:Ljava/lang/String;

    move-object/from16 v32, v0

    invoke-virtual/range {v31 .. v32}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v31

    invoke-virtual/range {v31 .. v31}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v31

    invoke-static/range {v30 .. v31}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 122
    const-string v30, "VLC/LibVLC/Util"

    new-instance v31, Ljava/lang/StringBuilder;

    invoke-direct/range {v31 .. v31}, Ljava/lang/StringBuilder;-><init>()V

    const-string v32, "ELF fpu = "

    invoke-virtual/range {v31 .. v32}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v31

    iget-boolean v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->att_fpu:Z

    move/from16 v32, v0

    invoke-virtual/range {v31 .. v32}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    move-result-object v31

    invoke-virtual/range {v31 .. v31}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v31

    invoke-static/range {v30 .. v31}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 128
    :goto_9
    const/4 v15, 0x0

    .line 129
    .local v15, "fileReader":Ljava/io/FileReader;
    const/4 v6, 0x0

    .line 131
    .local v6, "br":Ljava/io/BufferedReader;
    :try_start_0
    new-instance v16, Ljava/io/FileReader;

    const-string v30, "/proc/cpuinfo"

    move-object/from16 v0, v16

    move-object/from16 v1, v30

    invoke-direct {v0, v1}, Ljava/io/FileReader;-><init>(Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/io/IOException; {:try_start_0 .. :try_end_0} :catch_1
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 132
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .local v16, "fileReader":Ljava/io/FileReader;
    :try_start_1
    new-instance v7, Ljava/io/BufferedReader;

    move-object/from16 v0, v16

    invoke-direct {v7, v0}, Ljava/io/BufferedReader;-><init>(Ljava/io/Reader;)V
    :try_end_1
    .catch Ljava/io/IOException; {:try_start_1 .. :try_end_1} :catch_8
    .catchall {:try_start_1 .. :try_end_1} :catchall_4

    .line 134
    .end local v6    # "br":Ljava/io/BufferedReader;
    .local v7, "br":Ljava/io/BufferedReader;
    :cond_b
    :goto_a
    :try_start_2
    invoke-virtual {v7}, Ljava/io/BufferedReader;->readLine()Ljava/lang/String;

    move-result-object v28

    .local v28, "line":Ljava/lang/String;
    if-eqz v28, :cond_20

    .line 135
    const-string v30, "AArch64"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_19

    .line 136
    const/16 v19, 0x1

    .line 137
    const/16 v18, 0x1

    .line 157
    :cond_c
    :goto_b
    const-string v30, "neon"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-nez v30, :cond_d

    const-string v30, "asimd"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_e

    .line 158
    :cond_d
    const/16 v22, 0x1

    .line 159
    :cond_e
    const-string v30, "vfp"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-nez v30, :cond_f

    const-string v30, "Features"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_10

    const-string v30, "fp"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_10

    .line 160
    :cond_f
    const/16 v20, 0x1

    .line 161
    :cond_10
    const-string v30, "processor"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v30

    if-eqz v30, :cond_11

    .line 162
    add-int/lit8 v29, v29, 0x1

    .line 163
    :cond_11
    const/16 v30, 0x0

    cmpg-float v30, v4, v30

    if-gez v30, :cond_b

    sget-object v30, Ljava/util/Locale;->ENGLISH:Ljava/util/Locale;

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->toLowerCase(Ljava/util/Locale;)Ljava/lang/String;

    move-result-object v30

    const-string v31, "bogomips"

    invoke-virtual/range {v30 .. v31}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_b

    .line 164
    const-string v30, ":"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->split(Ljava/lang/String;)[Ljava/lang/String;
    :try_end_2
    .catch Ljava/io/IOException; {:try_start_2 .. :try_end_2} :catch_9
    .catchall {:try_start_2 .. :try_end_2} :catchall_5

    move-result-object v5

    .line 166
    .local v5, "bogo_parts":[Ljava/lang/String;
    const/16 v30, 0x1

    :try_start_3
    aget-object v30, v5, v30

    invoke-virtual/range {v30 .. v30}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v30

    invoke-static/range {v30 .. v30}, Ljava/lang/Float;->parseFloat(Ljava/lang/String;)F
    :try_end_3
    .catch Ljava/lang/NumberFormatException; {:try_start_3 .. :try_end_3} :catch_0
    .catch Ljava/io/IOException; {:try_start_3 .. :try_end_3} :catch_9
    .catchall {:try_start_3 .. :try_end_3} :catchall_5

    move-result v4

    goto/16 :goto_a

    .line 114
    .end local v5    # "bogo_parts":[Ljava/lang/String;
    .end local v7    # "br":Ljava/io/BufferedReader;
    .end local v16    # "fileReader":Ljava/io/FileReader;
    .end local v28    # "line":Ljava/lang/String;
    :cond_12
    const/4 v12, 0x0

    goto/16 :goto_4

    .line 115
    :cond_13
    const/4 v10, 0x0

    goto/16 :goto_5

    .line 116
    :cond_14
    const/4 v11, 0x0

    goto/16 :goto_6

    .line 119
    :cond_15
    if-eqz v12, :cond_16

    const-string v30, "x86"

    goto/16 :goto_7

    :cond_16
    const-string v30, "mips"

    goto/16 :goto_7

    :cond_17
    const-string v30, "32bits"

    goto/16 :goto_8

    .line 124
    :cond_18
    const-string v30, "VLC/LibVLC/Util"

    const-string v31, "WARNING: Unable to read libvlcjni.so; cannot check device ABI!"

    invoke-static/range {v30 .. v31}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto/16 :goto_9

    .line 138
    .restart local v7    # "br":Ljava/io/BufferedReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v28    # "line":Ljava/lang/String;
    :cond_19
    :try_start_4
    const-string v30, "ARMv7"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_1a

    .line 139
    const/16 v19, 0x1

    .line 140
    const/16 v18, 0x1

    goto/16 :goto_b

    .line 141
    :cond_1a
    const-string v30, "ARMv6"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_1b

    .line 142
    const/16 v18, 0x1

    goto/16 :goto_b

    .line 145
    :cond_1b
    const-string v30, "clflush size"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_1c

    .line 146
    const/16 v24, 0x1

    goto/16 :goto_b

    .line 147
    :cond_1c
    const-string v30, "GenuineIntel"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_1d

    .line 148
    const/16 v24, 0x1

    goto/16 :goto_b

    .line 149
    :cond_1d
    const-string v30, "placeholder"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_1e

    .line 150
    const/16 v23, 0x1

    goto/16 :goto_b

    .line 151
    :cond_1e
    const-string v30, "CPU implementer"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_1f

    const-string v30, "0x69"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v30

    if-eqz v30, :cond_1f

    .line 152
    const/16 v26, 0x1

    goto/16 :goto_b

    .line 155
    :cond_1f
    const-string v30, "microsecond timers"

    move-object/from16 v0, v28

    move-object/from16 v1, v30

    invoke-virtual {v0, v1}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z
    :try_end_4
    .catch Ljava/io/IOException; {:try_start_4 .. :try_end_4} :catch_9
    .catchall {:try_start_4 .. :try_end_4} :catchall_5

    move-result v30

    if-eqz v30, :cond_c

    .line 156
    const/16 v21, 0x1

    goto/16 :goto_b

    .line 167
    .restart local v5    # "bogo_parts":[Ljava/lang/String;
    :catch_0
    move-exception v8

    .line 168
    .local v8, "e":Ljava/lang/NumberFormatException;
    const/high16 v4, -0x40800000    # -1.0f

    goto/16 :goto_a

    .line 174
    .end local v5    # "bogo_parts":[Ljava/lang/String;
    .end local v8    # "e":Ljava/lang/NumberFormatException;
    :cond_20
    invoke-static {v7}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    .line 175
    invoke-static/range {v16 .. v16}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    move-object v6, v7

    .end local v7    # "br":Ljava/io/BufferedReader;
    .restart local v6    # "br":Ljava/io/BufferedReader;
    move-object/from16 v15, v16

    .line 177
    .end local v16    # "fileReader":Ljava/io/FileReader;
    .end local v28    # "line":Ljava/lang/String;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    :goto_c
    if-nez v29, :cond_21

    .line 178
    const/16 v29, 0x1

    .line 180
    :cond_21
    const/16 v30, 0x1

    sput-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    .line 182
    if-eqz v9, :cond_26

    .line 184
    if-eqz v12, :cond_29

    if-nez v24, :cond_29

    .line 187
    if-eqz v23, :cond_28

    if-eqz v26, :cond_28

    .line 188
    const-string v30, "VLC/LibVLC/Util"

    const-string v31, "Emulated armv7 detected, trying to launch x86 libraries"

    invoke-static/range {v30 .. v31}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 198
    :cond_22
    :goto_d
    if-eqz v11, :cond_2a

    if-nez v21, :cond_2a

    .line 199
    const-string v30, "MIPS build on non-MIPS device"

    sput-object v30, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    .line 200
    const/16 v30, 0x0

    sput-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    .line 206
    :cond_23
    :goto_e
    iget v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_machine:I

    move/from16 v30, v0

    const/16 v31, 0x28

    move/from16 v0, v30

    move/from16 v1, v31

    if-ne v0, v1, :cond_24

    iget-object v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->att_arch:Ljava/lang/String;

    move-object/from16 v30, v0

    const-string v31, "v7"

    invoke-virtual/range {v30 .. v31}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v30

    if-eqz v30, :cond_24

    if-nez v19, :cond_24

    .line 207
    const-string v30, "ARMv7 build on non-ARMv7 device"

    sput-object v30, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    .line 208
    const/16 v30, 0x0

    sput-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    .line 210
    :cond_24
    iget v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_machine:I

    move/from16 v30, v0

    const/16 v31, 0x28

    move/from16 v0, v30

    move/from16 v1, v31

    if-ne v0, v1, :cond_25

    .line 211
    iget-object v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->att_arch:Ljava/lang/String;

    move-object/from16 v30, v0

    const-string v31, "v6"

    invoke-virtual/range {v30 .. v31}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v30

    if-eqz v30, :cond_2b

    if-nez v18, :cond_2b

    .line 212
    const-string v30, "ARMv6 build on non-ARMv6 device"

    sput-object v30, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    .line 213
    const/16 v30, 0x0

    sput-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    .line 219
    :cond_25
    :goto_f
    if-eqz v13, :cond_26

    if-nez v25, :cond_26

    .line 220
    const-string v30, "64bits build on 32bits device"

    sput-object v30, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    .line 221
    const/16 v30, 0x0

    sput-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    .line 225
    :cond_26
    const/high16 v17, -0x40800000    # -1.0f

    .line 226
    .local v17, "frequency":F
    const/4 v15, 0x0

    .line 227
    const/4 v6, 0x0

    .line 228
    const-string v28, ""

    .line 230
    .restart local v28    # "line":Ljava/lang/String;
    :try_start_5
    new-instance v16, Ljava/io/FileReader;

    const-string v30, "/sys/devices/system/cpu/cpu0/cpufreq/cpuinfo_max_freq"

    move-object/from16 v0, v16

    move-object/from16 v1, v30

    invoke-direct {v0, v1}, Ljava/io/FileReader;-><init>(Ljava/lang/String;)V
    :try_end_5
    .catch Ljava/io/IOException; {:try_start_5 .. :try_end_5} :catch_2
    .catch Ljava/lang/NumberFormatException; {:try_start_5 .. :try_end_5} :catch_3
    .catchall {:try_start_5 .. :try_end_5} :catchall_1

    .line 231
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :try_start_6
    new-instance v7, Ljava/io/BufferedReader;

    move-object/from16 v0, v16

    invoke-direct {v7, v0}, Ljava/io/BufferedReader;-><init>(Ljava/io/Reader;)V
    :try_end_6
    .catch Ljava/io/IOException; {:try_start_6 .. :try_end_6} :catch_6
    .catch Ljava/lang/NumberFormatException; {:try_start_6 .. :try_end_6} :catch_4
    .catchall {:try_start_6 .. :try_end_6} :catchall_2

    .line 232
    .end local v6    # "br":Ljava/io/BufferedReader;
    .restart local v7    # "br":Ljava/io/BufferedReader;
    :try_start_7
    invoke-virtual {v7}, Ljava/io/BufferedReader;->readLine()Ljava/lang/String;

    move-result-object v28

    .line 233
    if-eqz v28, :cond_27

    .line 234
    invoke-static/range {v28 .. v28}, Ljava/lang/Float;->parseFloat(Ljava/lang/String;)F
    :try_end_7
    .catch Ljava/io/IOException; {:try_start_7 .. :try_end_7} :catch_7
    .catch Ljava/lang/NumberFormatException; {:try_start_7 .. :try_end_7} :catch_5
    .catchall {:try_start_7 .. :try_end_7} :catchall_3

    move-result v30

    const/high16 v31, 0x447a0000    # 1000.0f

    div-float v17, v30, v31

    .line 241
    :cond_27
    invoke-static {v7}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    .line 242
    invoke-static/range {v16 .. v16}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    move-object v6, v7

    .end local v7    # "br":Ljava/io/BufferedReader;
    .restart local v6    # "br":Ljava/io/BufferedReader;
    move-object/from16 v15, v16

    .line 246
    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    :goto_10
    new-instance v30, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    invoke-direct/range {v30 .. v30}, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;-><init>()V

    sput-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    .line 247
    const-string v30, "VLC/LibVLC/Util"

    new-instance v31, Ljava/lang/StringBuilder;

    invoke-direct/range {v31 .. v31}, Ljava/lang/StringBuilder;-><init>()V

    const-string v32, "machineSpecs: hasArmV6: "

    invoke-virtual/range {v31 .. v32}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v31

    move-object/from16 v0, v31

    move/from16 v1, v18

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    move-result-object v31

    const-string v32, ", hasArmV7: "

    invoke-virtual/range {v31 .. v32}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v31

    move-object/from16 v0, v31

    move/from16 v1, v19

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    move-result-object v31

    const-string v32, ", hasX86: "

    invoke-virtual/range {v31 .. v32}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v31

    move-object/from16 v0, v31

    move/from16 v1, v24

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    move-result-object v31

    const-string v32, ", is64bits: "

    invoke-virtual/range {v31 .. v32}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v31

    move-object/from16 v0, v31

    move/from16 v1, v25

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    move-result-object v31

    invoke-virtual/range {v31 .. v31}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v31

    invoke-static/range {v30 .. v31}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 249
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    move/from16 v0, v18

    move-object/from16 v1, v30

    iput-boolean v0, v1, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;->hasArmV6:Z

    .line 250
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    move/from16 v0, v19

    move-object/from16 v1, v30

    iput-boolean v0, v1, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;->hasArmV7:Z

    .line 251
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    move/from16 v0, v20

    move-object/from16 v1, v30

    iput-boolean v0, v1, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;->hasFpu:Z

    .line 252
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    move/from16 v0, v21

    move-object/from16 v1, v30

    iput-boolean v0, v1, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;->hasMips:Z

    .line 253
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    move/from16 v0, v22

    move-object/from16 v1, v30

    iput-boolean v0, v1, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;->hasNeon:Z

    .line 254
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    move/from16 v0, v24

    move-object/from16 v1, v30

    iput-boolean v0, v1, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;->hasX86:Z

    .line 255
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    move/from16 v0, v25

    move-object/from16 v1, v30

    iput-boolean v0, v1, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;->is64bits:Z

    .line 256
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    move-object/from16 v0, v30

    iput v4, v0, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;->bogoMIPS:F

    .line 257
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    move/from16 v0, v29

    move-object/from16 v1, v30

    iput v0, v1, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;->processors:I

    .line 258
    sget-object v30, Lorg/videolan/libvlc/util/VLCUtil;->machineSpecs:Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;

    move/from16 v0, v17

    move-object/from16 v1, v30

    iput v0, v1, Lorg/videolan/libvlc/util/VLCUtil$MachineSpecs;->frequency:F

    .line 259
    sget-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    goto/16 :goto_0

    .line 172
    .end local v17    # "frequency":F
    .end local v28    # "line":Ljava/lang/String;
    :catch_1
    move-exception v30

    .line 174
    :goto_11
    invoke-static {v6}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    .line 175
    invoke-static {v15}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    goto/16 :goto_c

    .line 174
    :catchall_0
    move-exception v30

    :goto_12
    invoke-static {v6}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    .line 175
    invoke-static {v15}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    throw v30

    .line 190
    :cond_28
    const-string v30, "x86 build on non-x86 device"

    sput-object v30, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    .line 191
    const/16 v30, 0x0

    sput-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    goto/16 :goto_d

    .line 193
    :cond_29
    if-eqz v10, :cond_22

    if-nez v18, :cond_22

    .line 194
    const-string v30, "ARM build on non ARM device"

    sput-object v30, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    .line 195
    const/16 v30, 0x0

    sput-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    goto/16 :goto_d

    .line 201
    :cond_2a
    if-eqz v10, :cond_23

    if-eqz v21, :cond_23

    .line 202
    const-string v30, "ARM build on MIPS device"

    sput-object v30, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    .line 203
    const/16 v30, 0x0

    sput-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    goto/16 :goto_e

    .line 214
    :cond_2b
    iget-boolean v0, v9, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->att_fpu:Z

    move/from16 v30, v0

    if-eqz v30, :cond_25

    if-nez v20, :cond_25

    .line 215
    const-string v30, "FPU-enabled build on non-FPU device"

    sput-object v30, Lorg/videolan/libvlc/util/VLCUtil;->errorMsg:Ljava/lang/String;

    .line 216
    const/16 v30, 0x0

    sput-boolean v30, Lorg/videolan/libvlc/util/VLCUtil;->isCompatible:Z

    goto/16 :goto_f

    .line 235
    .restart local v17    # "frequency":F
    .restart local v28    # "line":Ljava/lang/String;
    :catch_2
    move-exception v14

    .line 236
    .local v14, "ex":Ljava/io/IOException;
    :goto_13
    :try_start_8
    const-string v30, "VLC/LibVLC/Util"

    const-string v31, "Could not find maximum CPU frequency!"

    invoke-static/range {v30 .. v31}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_8
    .catchall {:try_start_8 .. :try_end_8} :catchall_1

    .line 241
    invoke-static {v6}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    .line 242
    invoke-static {v15}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    goto/16 :goto_10

    .line 237
    .end local v14    # "ex":Ljava/io/IOException;
    :catch_3
    move-exception v8

    .line 238
    .restart local v8    # "e":Ljava/lang/NumberFormatException;
    :goto_14
    :try_start_9
    const-string v30, "VLC/LibVLC/Util"

    const-string v31, "Could not parse maximum CPU frequency!"

    invoke-static/range {v30 .. v31}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 239
    const-string v30, "VLC/LibVLC/Util"

    new-instance v31, Ljava/lang/StringBuilder;

    invoke-direct/range {v31 .. v31}, Ljava/lang/StringBuilder;-><init>()V

    const-string v32, "Failed to parse: "

    invoke-virtual/range {v31 .. v32}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v31

    move-object/from16 v0, v31

    move-object/from16 v1, v28

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v31

    invoke-virtual/range {v31 .. v31}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v31

    invoke-static/range {v30 .. v31}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_9
    .catchall {:try_start_9 .. :try_end_9} :catchall_1

    .line 241
    invoke-static {v6}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    .line 242
    invoke-static {v15}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    goto/16 :goto_10

    .line 241
    .end local v8    # "e":Ljava/lang/NumberFormatException;
    :catchall_1
    move-exception v30

    :goto_15
    invoke-static {v6}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    .line 242
    invoke-static {v15}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    throw v30

    .line 241
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :catchall_2
    move-exception v30

    move-object/from16 v15, v16

    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    goto :goto_15

    .end local v6    # "br":Ljava/io/BufferedReader;
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .restart local v7    # "br":Ljava/io/BufferedReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :catchall_3
    move-exception v30

    move-object v6, v7

    .end local v7    # "br":Ljava/io/BufferedReader;
    .restart local v6    # "br":Ljava/io/BufferedReader;
    move-object/from16 v15, v16

    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    goto :goto_15

    .line 237
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :catch_4
    move-exception v8

    move-object/from16 v15, v16

    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    goto :goto_14

    .end local v6    # "br":Ljava/io/BufferedReader;
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .restart local v7    # "br":Ljava/io/BufferedReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :catch_5
    move-exception v8

    move-object v6, v7

    .end local v7    # "br":Ljava/io/BufferedReader;
    .restart local v6    # "br":Ljava/io/BufferedReader;
    move-object/from16 v15, v16

    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    goto :goto_14

    .line 235
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :catch_6
    move-exception v14

    move-object/from16 v15, v16

    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    goto :goto_13

    .end local v6    # "br":Ljava/io/BufferedReader;
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .restart local v7    # "br":Ljava/io/BufferedReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :catch_7
    move-exception v14

    move-object v6, v7

    .end local v7    # "br":Ljava/io/BufferedReader;
    .restart local v6    # "br":Ljava/io/BufferedReader;
    move-object/from16 v15, v16

    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    goto :goto_13

    .line 174
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .end local v17    # "frequency":F
    .end local v28    # "line":Ljava/lang/String;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :catchall_4
    move-exception v30

    move-object/from16 v15, v16

    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    goto/16 :goto_12

    .end local v6    # "br":Ljava/io/BufferedReader;
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .restart local v7    # "br":Ljava/io/BufferedReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :catchall_5
    move-exception v30

    move-object v6, v7

    .end local v7    # "br":Ljava/io/BufferedReader;
    .restart local v6    # "br":Ljava/io/BufferedReader;
    move-object/from16 v15, v16

    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    goto/16 :goto_12

    .line 172
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :catch_8
    move-exception v30

    move-object/from16 v15, v16

    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    goto/16 :goto_11

    .end local v6    # "br":Ljava/io/BufferedReader;
    .end local v15    # "fileReader":Ljava/io/FileReader;
    .restart local v7    # "br":Ljava/io/BufferedReader;
    .restart local v16    # "fileReader":Ljava/io/FileReader;
    :catch_9
    move-exception v30

    move-object v6, v7

    .end local v7    # "br":Ljava/io/BufferedReader;
    .restart local v6    # "br":Ljava/io/BufferedReader;
    move-object/from16 v15, v16

    .end local v16    # "fileReader":Ljava/io/FileReader;
    .restart local v15    # "fileReader":Ljava/io/FileReader;
    goto/16 :goto_11
.end method

.method private static native nativeGetThumbnail(Lorg/videolan/libvlc/Media;II)[B
.end method

.method private static readArmAttributes(Ljava/io/RandomAccessFile;Lorg/videolan/libvlc/util/VLCUtil$ElfData;)Z
    .locals 13
    .param p0, "in"    # Ljava/io/RandomAccessFile;
    .param p1, "elf"    # Lorg/videolan/libvlc/util/VLCUtil$ElfData;
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/16 v12, 0x20

    const/4 v9, 0x1

    .line 424
    iget v10, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->sh_size:I

    new-array v2, v10, [B

    .line 425
    .local v2, "bytes":[B
    iget v10, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->sh_offset:I

    int-to-long v10, v10

    invoke-virtual {p0, v10, v11}, Ljava/io/RandomAccessFile;->seek(J)V

    .line 426
    invoke-virtual {p0, v2}, Ljava/io/RandomAccessFile;->readFully([B)V

    .line 429
    invoke-static {v2}, Ljava/nio/ByteBuffer;->wrap([B)Ljava/nio/ByteBuffer;

    move-result-object v1

    .line 430
    .local v1, "buffer":Ljava/nio/ByteBuffer;
    iget-object v10, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->order:Ljava/nio/ByteOrder;

    invoke-virtual {v1, v10}, Ljava/nio/ByteBuffer;->order(Ljava/nio/ByteOrder;)Ljava/nio/ByteBuffer;

    .line 434
    invoke-virtual {v1}, Ljava/nio/ByteBuffer;->get()B

    move-result v10

    const/16 v11, 0x41

    if-eq v10, v11, :cond_1

    .line 435
    const/4 v9, 0x0

    .line 478
    :cond_0
    return v9

    .line 438
    :cond_1
    invoke-virtual {v1}, Ljava/nio/ByteBuffer;->remaining()I

    move-result v10

    if-lez v10, :cond_0

    .line 439
    invoke-virtual {v1}, Ljava/nio/ByteBuffer;->position()I

    move-result v6

    .line 440
    .local v6, "start_section":I
    invoke-virtual {v1}, Ljava/nio/ByteBuffer;->getInt()I

    move-result v3

    .line 441
    .local v3, "length":I
    invoke-static {v1}, Lorg/videolan/libvlc/util/VLCUtil;->getString(Ljava/nio/ByteBuffer;)Ljava/lang/String;

    move-result-object v8

    .line 442
    .local v8, "vendor":Ljava/lang/String;
    const-string v10, "aeabi"

    invoke-virtual {v8, v10}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v10

    if-eqz v10, :cond_1

    .line 444
    :cond_2
    :goto_0
    invoke-virtual {v1}, Ljava/nio/ByteBuffer;->position()I

    move-result v10

    add-int v11, v6, v3

    if-ge v10, v11, :cond_0

    .line 445
    invoke-virtual {v1}, Ljava/nio/ByteBuffer;->position()I

    move-result v5

    .line 446
    .local v5, "start":I
    invoke-virtual {v1}, Ljava/nio/ByteBuffer;->get()B

    move-result v7

    .line 447
    .local v7, "tag":I
    invoke-virtual {v1}, Ljava/nio/ByteBuffer;->getInt()I

    move-result v4

    .line 449
    .local v4, "size":I
    if-eq v7, v9, :cond_3

    .line 450
    add-int v10, v5, v4

    invoke-virtual {v1, v10}, Ljava/nio/ByteBuffer;->position(I)Ljava/nio/Buffer;

    goto :goto_0

    .line 455
    :cond_3
    :goto_1
    invoke-virtual {v1}, Ljava/nio/ByteBuffer;->position()I

    move-result v10

    add-int v11, v5, v4

    if-ge v10, v11, :cond_2

    .line 456
    invoke-static {v1}, Lorg/videolan/libvlc/util/VLCUtil;->getUleb128(Ljava/nio/ByteBuffer;)I

    move-result v7

    .line 457
    const/4 v10, 0x6

    if-ne v7, v10, :cond_4

    .line 458
    invoke-static {v1}, Lorg/videolan/libvlc/util/VLCUtil;->getUleb128(Ljava/nio/ByteBuffer;)I

    move-result v0

    .line 459
    .local v0, "arch":I
    sget-object v10, Lorg/videolan/libvlc/util/VLCUtil;->CPU_archs:[Ljava/lang/String;

    aget-object v10, v10, v0

    iput-object v10, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->att_arch:Ljava/lang/String;

    goto :goto_1

    .line 460
    .end local v0    # "arch":I
    :cond_4
    const/16 v10, 0x1b

    if-ne v7, v10, :cond_5

    .line 461
    invoke-static {v1}, Lorg/videolan/libvlc/util/VLCUtil;->getUleb128(Ljava/nio/ByteBuffer;)I

    .line 462
    iput-boolean v9, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->att_fpu:Z

    goto :goto_1

    .line 467
    :cond_5
    rem-int/lit16 v7, v7, 0x80

    .line 468
    const/4 v10, 0x4

    if-eq v7, v10, :cond_6

    const/4 v10, 0x5

    if-eq v7, v10, :cond_6

    if-eq v7, v12, :cond_6

    if-le v7, v12, :cond_7

    and-int/lit8 v10, v7, 0x1

    if-eqz v10, :cond_7

    .line 469
    :cond_6
    invoke-static {v1}, Lorg/videolan/libvlc/util/VLCUtil;->getString(Ljava/nio/ByteBuffer;)Ljava/lang/String;

    goto :goto_1

    .line 471
    :cond_7
    invoke-static {v1}, Lorg/videolan/libvlc/util/VLCUtil;->getUleb128(Ljava/nio/ByteBuffer;)I

    goto :goto_1
.end method

.method private static readHeader(Ljava/io/RandomAccessFile;Lorg/videolan/libvlc/util/VLCUtil$ElfData;)Z
    .locals 8
    .param p0, "in"    # Ljava/io/RandomAccessFile;
    .param p1, "elf"    # Lorg/videolan/libvlc/util/VLCUtil$ElfData;
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    const/4 v7, 0x4

    const/4 v6, 0x2

    const/4 v2, 0x0

    const/4 v3, 0x1

    .line 374
    const/16 v4, 0x34

    new-array v1, v4, [B

    .line 375
    .local v1, "bytes":[B
    invoke-virtual {p0, v1}, Ljava/io/RandomAccessFile;->readFully([B)V

    .line 376
    aget-byte v4, v1, v2

    const/16 v5, 0x7f

    if-ne v4, v5, :cond_0

    aget-byte v4, v1, v3

    const/16 v5, 0x45

    if-ne v4, v5, :cond_0

    aget-byte v4, v1, v6

    const/16 v5, 0x4c

    if-ne v4, v5, :cond_0

    const/4 v4, 0x3

    aget-byte v4, v1, v4

    const/16 v5, 0x46

    if-ne v4, v5, :cond_0

    aget-byte v4, v1, v7

    if-eq v4, v3, :cond_1

    aget-byte v4, v1, v7

    if-eq v4, v6, :cond_1

    .line 381
    :cond_0
    const-string v3, "VLC/LibVLC/Util"

    const-string v4, "ELF header invalid"

    invoke-static {v3, v4}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    move v3, v2

    .line 397
    :goto_0
    return v3

    .line 385
    :cond_1
    aget-byte v4, v1, v7

    if-ne v4, v6, :cond_2

    move v2, v3

    :cond_2
    iput-boolean v2, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->is64bits:Z

    .line 386
    const/4 v2, 0x5

    aget-byte v2, v1, v2

    if-ne v2, v3, :cond_3

    sget-object v2, Ljava/nio/ByteOrder;->LITTLE_ENDIAN:Ljava/nio/ByteOrder;

    :goto_1
    iput-object v2, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->order:Ljava/nio/ByteOrder;

    .line 391
    invoke-static {v1}, Ljava/nio/ByteBuffer;->wrap([B)Ljava/nio/ByteBuffer;

    move-result-object v0

    .line 392
    .local v0, "buffer":Ljava/nio/ByteBuffer;
    iget-object v2, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->order:Ljava/nio/ByteOrder;

    invoke-virtual {v0, v2}, Ljava/nio/ByteBuffer;->order(Ljava/nio/ByteOrder;)Ljava/nio/ByteBuffer;

    .line 394
    const/16 v2, 0x12

    invoke-virtual {v0, v2}, Ljava/nio/ByteBuffer;->getShort(I)S

    move-result v2

    iput v2, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_machine:I

    .line 395
    const/16 v2, 0x20

    invoke-virtual {v0, v2}, Ljava/nio/ByteBuffer;->getInt(I)I

    move-result v2

    iput v2, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_shoff:I

    .line 396
    const/16 v2, 0x30

    invoke-virtual {v0, v2}, Ljava/nio/ByteBuffer;->getShort(I)S

    move-result v2

    iput v2, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_shnum:I

    goto :goto_0

    .line 386
    .end local v0    # "buffer":Ljava/nio/ByteBuffer;
    :cond_3
    sget-object v2, Ljava/nio/ByteOrder;->BIG_ENDIAN:Ljava/nio/ByteOrder;

    goto :goto_1
.end method

.method private static readLib(Ljava/io/File;)Lorg/videolan/libvlc/util/VLCUtil$ElfData;
    .locals 6
    .param p0, "file"    # Ljava/io/File;

    .prologue
    const/4 v4, 0x0

    .line 336
    const/4 v2, 0x0

    .line 338
    .local v2, "in":Ljava/io/RandomAccessFile;
    :try_start_0
    new-instance v3, Ljava/io/RandomAccessFile;

    const-string v5, "r"

    invoke-direct {v3, p0, v5}, Ljava/io/RandomAccessFile;-><init>(Ljava/io/File;Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/io/IOException; {:try_start_0 .. :try_end_0} :catch_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 340
    .end local v2    # "in":Ljava/io/RandomAccessFile;
    .local v3, "in":Ljava/io/RandomAccessFile;
    :try_start_1
    new-instance v1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;

    const/4 v5, 0x0

    invoke-direct {v1, v5}, Lorg/videolan/libvlc/util/VLCUtil$ElfData;-><init>(Lorg/videolan/libvlc/util/VLCUtil$1;)V

    .line 341
    .local v1, "elf":Lorg/videolan/libvlc/util/VLCUtil$ElfData;
    invoke-static {v3, v1}, Lorg/videolan/libvlc/util/VLCUtil;->readHeader(Ljava/io/RandomAccessFile;Lorg/videolan/libvlc/util/VLCUtil$ElfData;)Z
    :try_end_1
    .catch Ljava/io/IOException; {:try_start_1 .. :try_end_1} :catch_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_1

    move-result v5

    if-nez v5, :cond_0

    .line 367
    invoke-static {v3}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    move-object v2, v3

    .end local v3    # "in":Ljava/io/RandomAccessFile;
    .restart local v2    # "in":Ljava/io/RandomAccessFile;
    move-object v1, v4

    .line 369
    .end local v1    # "elf":Lorg/videolan/libvlc/util/VLCUtil$ElfData;
    :goto_0
    return-object v1

    .line 344
    .end local v2    # "in":Ljava/io/RandomAccessFile;
    .restart local v1    # "elf":Lorg/videolan/libvlc/util/VLCUtil$ElfData;
    .restart local v3    # "in":Ljava/io/RandomAccessFile;
    :cond_0
    :try_start_2
    iget v5, v1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_machine:I
    :try_end_2
    .catch Ljava/io/IOException; {:try_start_2 .. :try_end_2} :catch_1
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    sparse-switch v5, :sswitch_data_0

    .line 367
    invoke-static {v3}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    move-object v2, v3

    .end local v3    # "in":Ljava/io/RandomAccessFile;
    .restart local v2    # "in":Ljava/io/RandomAccessFile;
    move-object v1, v4

    .line 361
    goto :goto_0

    .line 367
    .end local v2    # "in":Ljava/io/RandomAccessFile;
    .restart local v3    # "in":Ljava/io/RandomAccessFile;
    :sswitch_0
    invoke-static {v3}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    move-object v2, v3

    .line 349
    .end local v3    # "in":Ljava/io/RandomAccessFile;
    .restart local v2    # "in":Ljava/io/RandomAccessFile;
    goto :goto_0

    .line 351
    .end local v2    # "in":Ljava/io/RandomAccessFile;
    .restart local v3    # "in":Ljava/io/RandomAccessFile;
    :sswitch_1
    :try_start_3
    invoke-virtual {v3}, Ljava/io/RandomAccessFile;->close()V

    .line 352
    new-instance v2, Ljava/io/RandomAccessFile;

    const-string v5, "r"

    invoke-direct {v2, p0, v5}, Ljava/io/RandomAccessFile;-><init>(Ljava/io/File;Ljava/lang/String;)V
    :try_end_3
    .catch Ljava/io/IOException; {:try_start_3 .. :try_end_3} :catch_1
    .catchall {:try_start_3 .. :try_end_3} :catchall_1

    .line 353
    .end local v3    # "in":Ljava/io/RandomAccessFile;
    .restart local v2    # "in":Ljava/io/RandomAccessFile;
    :try_start_4
    invoke-static {v2, v1}, Lorg/videolan/libvlc/util/VLCUtil;->readSection(Ljava/io/RandomAccessFile;Lorg/videolan/libvlc/util/VLCUtil$ElfData;)Z
    :try_end_4
    .catch Ljava/io/IOException; {:try_start_4 .. :try_end_4} :catch_0
    .catchall {:try_start_4 .. :try_end_4} :catchall_0

    move-result v5

    if-nez v5, :cond_1

    .line 367
    invoke-static {v2}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    move-object v1, v4

    .line 354
    goto :goto_0

    .line 355
    :cond_1
    :try_start_5
    invoke-virtual {v2}, Ljava/io/RandomAccessFile;->close()V

    .line 356
    new-instance v3, Ljava/io/RandomAccessFile;

    const-string v5, "r"

    invoke-direct {v3, p0, v5}, Ljava/io/RandomAccessFile;-><init>(Ljava/io/File;Ljava/lang/String;)V
    :try_end_5
    .catch Ljava/io/IOException; {:try_start_5 .. :try_end_5} :catch_0
    .catchall {:try_start_5 .. :try_end_5} :catchall_0

    .line 357
    .end local v2    # "in":Ljava/io/RandomAccessFile;
    .restart local v3    # "in":Ljava/io/RandomAccessFile;
    :try_start_6
    invoke-static {v3, v1}, Lorg/videolan/libvlc/util/VLCUtil;->readArmAttributes(Ljava/io/RandomAccessFile;Lorg/videolan/libvlc/util/VLCUtil$ElfData;)Z
    :try_end_6
    .catch Ljava/io/IOException; {:try_start_6 .. :try_end_6} :catch_1
    .catchall {:try_start_6 .. :try_end_6} :catchall_1

    move-result v5

    if-nez v5, :cond_2

    .line 367
    invoke-static {v3}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    move-object v2, v3

    .end local v3    # "in":Ljava/io/RandomAccessFile;
    .restart local v2    # "in":Ljava/io/RandomAccessFile;
    move-object v1, v4

    .line 358
    goto :goto_0

    .line 367
    .end local v2    # "in":Ljava/io/RandomAccessFile;
    .restart local v3    # "in":Ljava/io/RandomAccessFile;
    :cond_2
    invoke-static {v3}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    move-object v2, v3

    .line 363
    .end local v3    # "in":Ljava/io/RandomAccessFile;
    .restart local v2    # "in":Ljava/io/RandomAccessFile;
    goto :goto_0

    .line 364
    .end local v1    # "elf":Lorg/videolan/libvlc/util/VLCUtil$ElfData;
    :catch_0
    move-exception v0

    .line 365
    .local v0, "e":Ljava/io/IOException;
    :goto_1
    :try_start_7
    invoke-virtual {v0}, Ljava/io/IOException;->printStackTrace()V
    :try_end_7
    .catchall {:try_start_7 .. :try_end_7} :catchall_0

    .line 367
    invoke-static {v2}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    move-object v1, v4

    .line 369
    goto :goto_0

    .line 367
    .end local v0    # "e":Ljava/io/IOException;
    :catchall_0
    move-exception v4

    :goto_2
    invoke-static {v2}, Lorg/videolan/libvlc/util/VLCUtil;->close(Ljava/io/Closeable;)V

    throw v4

    .end local v2    # "in":Ljava/io/RandomAccessFile;
    .restart local v3    # "in":Ljava/io/RandomAccessFile;
    :catchall_1
    move-exception v4

    move-object v2, v3

    .end local v3    # "in":Ljava/io/RandomAccessFile;
    .restart local v2    # "in":Ljava/io/RandomAccessFile;
    goto :goto_2

    .line 364
    .end local v2    # "in":Ljava/io/RandomAccessFile;
    .restart local v3    # "in":Ljava/io/RandomAccessFile;
    :catch_1
    move-exception v0

    move-object v2, v3

    .end local v3    # "in":Ljava/io/RandomAccessFile;
    .restart local v2    # "in":Ljava/io/RandomAccessFile;
    goto :goto_1

    .line 344
    nop

    :sswitch_data_0
    .sparse-switch
        0x3 -> :sswitch_0
        0x8 -> :sswitch_0
        0x28 -> :sswitch_1
        0x3e -> :sswitch_0
        0xb7 -> :sswitch_0
    .end sparse-switch
.end method

.method private static readSection(Ljava/io/RandomAccessFile;Lorg/videolan/libvlc/util/VLCUtil$ElfData;)Z
    .locals 6
    .param p0, "in"    # Ljava/io/RandomAccessFile;
    .param p1, "elf"    # Lorg/videolan/libvlc/util/VLCUtil$ElfData;
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 401
    const/16 v4, 0x28

    new-array v1, v4, [B

    .line 402
    .local v1, "bytes":[B
    iget v4, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_shoff:I

    int-to-long v4, v4

    invoke-virtual {p0, v4, v5}, Ljava/io/RandomAccessFile;->seek(J)V

    .line 404
    const/4 v2, 0x0

    .local v2, "i":I
    :goto_0
    iget v4, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->e_shnum:I

    if-ge v2, v4, :cond_1

    .line 405
    invoke-virtual {p0, v1}, Ljava/io/RandomAccessFile;->readFully([B)V

    .line 408
    invoke-static {v1}, Ljava/nio/ByteBuffer;->wrap([B)Ljava/nio/ByteBuffer;

    move-result-object v0

    .line 409
    .local v0, "buffer":Ljava/nio/ByteBuffer;
    iget-object v4, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->order:Ljava/nio/ByteOrder;

    invoke-virtual {v0, v4}, Ljava/nio/ByteBuffer;->order(Ljava/nio/ByteOrder;)Ljava/nio/ByteBuffer;

    .line 411
    const/4 v4, 0x4

    invoke-virtual {v0, v4}, Ljava/nio/ByteBuffer;->getInt(I)I

    move-result v3

    .line 412
    .local v3, "sh_type":I
    const v4, 0x70000003

    if-eq v3, v4, :cond_0

    .line 404
    add-int/lit8 v2, v2, 0x1

    goto :goto_0

    .line 415
    :cond_0
    const/16 v4, 0x10

    invoke-virtual {v0, v4}, Ljava/nio/ByteBuffer;->getInt(I)I

    move-result v4

    iput v4, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->sh_offset:I

    .line 416
    const/16 v4, 0x14

    invoke-virtual {v0, v4}, Ljava/nio/ByteBuffer;->getInt(I)I

    move-result v4

    iput v4, p1, Lorg/videolan/libvlc/util/VLCUtil$ElfData;->sh_size:I

    .line 417
    const/4 v4, 0x1

    .line 420
    .end local v0    # "buffer":Ljava/nio/ByteBuffer;
    .end local v3    # "sh_type":I
    :goto_1
    return v4

    :cond_1
    const/4 v4, 0x0

    goto :goto_1
.end method

.method private static searchLibrary(Landroid/content/pm/ApplicationInfo;)Ljava/io/File;
    .locals 8
    .param p0, "applicationInfo"    # Landroid/content/pm/ApplicationInfo;
    .annotation build Landroid/annotation/TargetApi;
        value = 0x9
    .end annotation

    .prologue
    const/4 v4, 0x0

    const/4 v5, 0x0

    .line 306
    iget v6, p0, Landroid/content/pm/ApplicationInfo;->flags:I

    and-int/lit8 v6, v6, 0x1

    if-eqz v6, :cond_1

    .line 307
    const-string v6, "java.library.path"

    invoke-static {v6}, Ljava/lang/System;->getProperty(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    .line 308
    .local v3, "property":Ljava/lang/String;
    const-string v6, ":"

    invoke-virtual {v3, v6}, Ljava/lang/String;->split(Ljava/lang/String;)[Ljava/lang/String;

    move-result-object v2

    .line 313
    .end local v3    # "property":Ljava/lang/String;
    .local v2, "libraryPaths":[Ljava/lang/String;
    :goto_0
    aget-object v6, v2, v5

    if-nez v6, :cond_2

    .line 314
    const-string v5, "VLC/LibVLC/Util"

    const-string v6, "can\'t find library path"

    invoke-static {v5, v6}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    move-object v0, v4

    .line 326
    :cond_0
    :goto_1
    return-object v0

    .line 310
    .end local v2    # "libraryPaths":[Ljava/lang/String;
    :cond_1
    const/4 v6, 0x1

    new-array v2, v6, [Ljava/lang/String;

    .line 311
    .restart local v2    # "libraryPaths":[Ljava/lang/String;
    iget-object v6, p0, Landroid/content/pm/ApplicationInfo;->nativeLibraryDir:Ljava/lang/String;

    aput-object v6, v2, v5

    goto :goto_0

    .line 320
    :cond_2
    array-length v6, v2

    :goto_2
    if-ge v5, v6, :cond_4

    aget-object v1, v2, v5

    .line 321
    .local v1, "libraryPath":Ljava/lang/String;
    new-instance v0, Ljava/io/File;

    const-string v7, "libvlcjni.so"

    invoke-direct {v0, v1, v7}, Ljava/io/File;-><init>(Ljava/lang/String;Ljava/lang/String;)V

    .line 322
    .local v0, "lib":Ljava/io/File;
    invoke-virtual {v0}, Ljava/io/File;->exists()Z

    move-result v7

    if-eqz v7, :cond_3

    invoke-virtual {v0}, Ljava/io/File;->canRead()Z

    move-result v7

    if-nez v7, :cond_0

    .line 320
    :cond_3
    add-int/lit8 v5, v5, 0x1

    goto :goto_2

    .line 325
    .end local v0    # "lib":Ljava/io/File;
    .end local v1    # "libraryPath":Ljava/lang/String;
    :cond_4
    const-string v5, "VLC/LibVLC/Util"

    const-string v6, "WARNING: Can\'t find shared library"

    invoke-static {v5, v6}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    move-object v0, v4

    .line 326
    goto :goto_1
.end method
