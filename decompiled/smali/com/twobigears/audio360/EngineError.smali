.class public final enum Lcom/twobigears/audio360/EngineError;
.super Ljava/lang/Enum;
.source "EngineError.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/twobigears/audio360/EngineError$SwigNext;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum",
        "<",
        "Lcom/twobigears/audio360/EngineError;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/twobigears/audio360/EngineError;

.field public static final enum CANNOT_ALLOCATE_MEMORY:Lcom/twobigears/audio360/EngineError;

.field public static final enum CANNOT_CREATE_AUDIO_DEVICE:Lcom/twobigears/audio360/EngineError;

.field public static final enum CANNOT_INITIALISE_CORE:Lcom/twobigears/audio360/EngineError;

.field public static final enum CANNOT_INIT_DECODER:Lcom/twobigears/audio360/EngineError;

.field public static final enum COULD_NOT_CONNECT:Lcom/twobigears/audio360/EngineError;

.field public static final enum CURL_FAIL:Lcom/twobigears/audio360/EngineError;

.field public static final enum ERROR_OPENING_FILE:Lcom/twobigears/audio360/EngineError;

.field public static final enum ERROR_OPENING_TEMP_FILE:Lcom/twobigears/audio360/EngineError;

.field public static final enum FAIL:Lcom/twobigears/audio360/EngineError;

.field public static final enum INVALID_BUFFER_SIZE:Lcom/twobigears/audio360/EngineError;

.field public static final enum INVALID_FILE_CHANNELS:Lcom/twobigears/audio360/EngineError;

.field public static final enum INVALID_HEADER:Lcom/twobigears/audio360/EngineError;

.field public static final enum INVALID_SAMPLE_RATE:Lcom/twobigears/audio360/EngineError;

.field public static final enum INVALID_URL_FORMAT:Lcom/twobigears/audio360/EngineError;

.field public static final enum MEMORY_MAP_FAIL:Lcom/twobigears/audio360/EngineError;

.field public static final enum NOT_SUPPORTED:Lcom/twobigears/audio360/EngineError;

.field public static final enum NO_ASSET:Lcom/twobigears/audio360/EngineError;

.field public static final enum NO_AUDIO_DEVICE:Lcom/twobigears/audio360/EngineError;

.field public static final enum NO_OBJECTS_IN_POOL:Lcom/twobigears/audio360/EngineError;

.field public static final enum OK:Lcom/twobigears/audio360/EngineError;


# instance fields
.field private final swigValue:I


# direct methods
.method static constructor <clinit>()V
    .locals 9

    .prologue
    const/4 v8, 0x4

    const/4 v7, 0x3

    const/4 v6, 0x2

    const/4 v5, 0x1

    const/4 v4, 0x0

    .line 12
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "NOT_SUPPORTED"

    const/16 v2, -0x13

    invoke-direct {v0, v1, v4, v2}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->NOT_SUPPORTED:Lcom/twobigears/audio360/EngineError;

    .line 13
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "NO_AUDIO_DEVICE"

    const/16 v2, -0x12

    invoke-direct {v0, v1, v5, v2}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->NO_AUDIO_DEVICE:Lcom/twobigears/audio360/EngineError;

    .line 14
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "COULD_NOT_CONNECT"

    const/16 v2, -0x11

    invoke-direct {v0, v1, v6, v2}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->COULD_NOT_CONNECT:Lcom/twobigears/audio360/EngineError;

    .line 15
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "MEMORY_MAP_FAIL"

    const/16 v2, -0x10

    invoke-direct {v0, v1, v7, v2}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->MEMORY_MAP_FAIL:Lcom/twobigears/audio360/EngineError;

    .line 16
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "INVALID_URL_FORMAT"

    const/16 v2, -0xf

    invoke-direct {v0, v1, v8, v2}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->INVALID_URL_FORMAT:Lcom/twobigears/audio360/EngineError;

    .line 17
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "ERROR_OPENING_TEMP_FILE"

    const/4 v2, 0x5

    const/16 v3, -0xe

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->ERROR_OPENING_TEMP_FILE:Lcom/twobigears/audio360/EngineError;

    .line 18
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "INVALID_HEADER"

    const/4 v2, 0x6

    const/16 v3, -0xd

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->INVALID_HEADER:Lcom/twobigears/audio360/EngineError;

    .line 19
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "CURL_FAIL"

    const/4 v2, 0x7

    const/16 v3, -0xc

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->CURL_FAIL:Lcom/twobigears/audio360/EngineError;

    .line 20
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "INVALID_FILE_CHANNELS"

    const/16 v2, 0x8

    const/16 v3, -0xb

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->INVALID_FILE_CHANNELS:Lcom/twobigears/audio360/EngineError;

    .line 21
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "CANNOT_INIT_DECODER"

    const/16 v2, 0x9

    const/16 v3, -0xa

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->CANNOT_INIT_DECODER:Lcom/twobigears/audio360/EngineError;

    .line 22
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "ERROR_OPENING_FILE"

    const/16 v2, 0xa

    const/16 v3, -0x9

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->ERROR_OPENING_FILE:Lcom/twobigears/audio360/EngineError;

    .line 23
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "NO_ASSET"

    const/16 v2, 0xb

    const/4 v3, -0x8

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->NO_ASSET:Lcom/twobigears/audio360/EngineError;

    .line 24
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "CANNOT_ALLOCATE_MEMORY"

    const/16 v2, 0xc

    const/4 v3, -0x7

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->CANNOT_ALLOCATE_MEMORY:Lcom/twobigears/audio360/EngineError;

    .line 25
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "CANNOT_CREATE_AUDIO_DEVICE"

    const/16 v2, 0xd

    const/4 v3, -0x6

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->CANNOT_CREATE_AUDIO_DEVICE:Lcom/twobigears/audio360/EngineError;

    .line 26
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "CANNOT_INITIALISE_CORE"

    const/16 v2, 0xe

    const/4 v3, -0x5

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->CANNOT_INITIALISE_CORE:Lcom/twobigears/audio360/EngineError;

    .line 27
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "INVALID_BUFFER_SIZE"

    const/16 v2, 0xf

    const/4 v3, -0x4

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->INVALID_BUFFER_SIZE:Lcom/twobigears/audio360/EngineError;

    .line 28
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "INVALID_SAMPLE_RATE"

    const/16 v2, 0x10

    const/4 v3, -0x3

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->INVALID_SAMPLE_RATE:Lcom/twobigears/audio360/EngineError;

    .line 29
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "NO_OBJECTS_IN_POOL"

    const/16 v2, 0x11

    const/4 v3, -0x2

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->NO_OBJECTS_IN_POOL:Lcom/twobigears/audio360/EngineError;

    .line 30
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "FAIL"

    const/16 v2, 0x12

    const/4 v3, -0x1

    invoke-direct {v0, v1, v2, v3}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->FAIL:Lcom/twobigears/audio360/EngineError;

    .line 31
    new-instance v0, Lcom/twobigears/audio360/EngineError;

    const-string v1, "OK"

    const/16 v2, 0x13

    invoke-direct {v0, v1, v2, v4}, Lcom/twobigears/audio360/EngineError;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/twobigears/audio360/EngineError;->OK:Lcom/twobigears/audio360/EngineError;

    .line 11
    const/16 v0, 0x14

    new-array v0, v0, [Lcom/twobigears/audio360/EngineError;

    sget-object v1, Lcom/twobigears/audio360/EngineError;->NOT_SUPPORTED:Lcom/twobigears/audio360/EngineError;

    aput-object v1, v0, v4

    sget-object v1, Lcom/twobigears/audio360/EngineError;->NO_AUDIO_DEVICE:Lcom/twobigears/audio360/EngineError;

    aput-object v1, v0, v5

    sget-object v1, Lcom/twobigears/audio360/EngineError;->COULD_NOT_CONNECT:Lcom/twobigears/audio360/EngineError;

    aput-object v1, v0, v6

    sget-object v1, Lcom/twobigears/audio360/EngineError;->MEMORY_MAP_FAIL:Lcom/twobigears/audio360/EngineError;

    aput-object v1, v0, v7

    sget-object v1, Lcom/twobigears/audio360/EngineError;->INVALID_URL_FORMAT:Lcom/twobigears/audio360/EngineError;

    aput-object v1, v0, v8

    const/4 v1, 0x5

    sget-object v2, Lcom/twobigears/audio360/EngineError;->ERROR_OPENING_TEMP_FILE:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/4 v1, 0x6

    sget-object v2, Lcom/twobigears/audio360/EngineError;->INVALID_HEADER:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/4 v1, 0x7

    sget-object v2, Lcom/twobigears/audio360/EngineError;->CURL_FAIL:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0x8

    sget-object v2, Lcom/twobigears/audio360/EngineError;->INVALID_FILE_CHANNELS:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0x9

    sget-object v2, Lcom/twobigears/audio360/EngineError;->CANNOT_INIT_DECODER:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0xa

    sget-object v2, Lcom/twobigears/audio360/EngineError;->ERROR_OPENING_FILE:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0xb

    sget-object v2, Lcom/twobigears/audio360/EngineError;->NO_ASSET:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0xc

    sget-object v2, Lcom/twobigears/audio360/EngineError;->CANNOT_ALLOCATE_MEMORY:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0xd

    sget-object v2, Lcom/twobigears/audio360/EngineError;->CANNOT_CREATE_AUDIO_DEVICE:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0xe

    sget-object v2, Lcom/twobigears/audio360/EngineError;->CANNOT_INITIALISE_CORE:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0xf

    sget-object v2, Lcom/twobigears/audio360/EngineError;->INVALID_BUFFER_SIZE:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0x10

    sget-object v2, Lcom/twobigears/audio360/EngineError;->INVALID_SAMPLE_RATE:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0x11

    sget-object v2, Lcom/twobigears/audio360/EngineError;->NO_OBJECTS_IN_POOL:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0x12

    sget-object v2, Lcom/twobigears/audio360/EngineError;->FAIL:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    const/16 v1, 0x13

    sget-object v2, Lcom/twobigears/audio360/EngineError;->OK:Lcom/twobigears/audio360/EngineError;

    aput-object v2, v0, v1

    sput-object v0, Lcom/twobigears/audio360/EngineError;->$VALUES:[Lcom/twobigears/audio360/EngineError;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()V"
        }
    .end annotation

    .prologue
    .line 48
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 49
    invoke-static {}, Lcom/twobigears/audio360/EngineError$SwigNext;->access$008()I

    move-result v0

    iput v0, p0, Lcom/twobigears/audio360/EngineError;->swigValue:I

    .line 50
    return-void
.end method

.method private constructor <init>(Ljava/lang/String;II)V
    .locals 1
    .param p3, "swigValue"    # I
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(I)V"
        }
    .end annotation

    .prologue
    .line 53
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 54
    iput p3, p0, Lcom/twobigears/audio360/EngineError;->swigValue:I

    .line 55
    add-int/lit8 v0, p3, 0x1

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError$SwigNext;->access$002(I)I

    .line 56
    return-void
.end method

.method private constructor <init>(Ljava/lang/String;ILcom/twobigears/audio360/EngineError;)V
    .locals 1
    .param p3, "swigEnum"    # Lcom/twobigears/audio360/EngineError;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/twobigears/audio360/EngineError;",
            ")V"
        }
    .end annotation

    .prologue
    .line 59
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 60
    iget v0, p3, Lcom/twobigears/audio360/EngineError;->swigValue:I

    iput v0, p0, Lcom/twobigears/audio360/EngineError;->swigValue:I

    .line 61
    iget v0, p0, Lcom/twobigears/audio360/EngineError;->swigValue:I

    add-int/lit8 v0, v0, 0x1

    invoke-static {v0}, Lcom/twobigears/audio360/EngineError$SwigNext;->access$002(I)I

    .line 62
    return-void
.end method

.method public static swigToEnum(I)Lcom/twobigears/audio360/EngineError;
    .locals 5
    .param p0, "swigValue"    # I

    .prologue
    .line 38
    const-class v2, Lcom/twobigears/audio360/EngineError;

    invoke-virtual {v2}, Ljava/lang/Class;->getEnumConstants()[Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [Lcom/twobigears/audio360/EngineError;

    .line 39
    .local v1, "swigValues":[Lcom/twobigears/audio360/EngineError;
    array-length v2, v1

    if-ge p0, v2, :cond_1

    if-ltz p0, :cond_1

    aget-object v2, v1, p0

    iget v2, v2, Lcom/twobigears/audio360/EngineError;->swigValue:I

    if-ne v2, p0, :cond_1

    .line 40
    aget-object v0, v1, p0

    .line 43
    :cond_0
    return-object v0

    .line 41
    :cond_1
    array-length v3, v1

    const/4 v2, 0x0

    :goto_0
    if-ge v2, v3, :cond_2

    aget-object v0, v1, v2

    .line 42
    .local v0, "swigEnum":Lcom/twobigears/audio360/EngineError;
    iget v4, v0, Lcom/twobigears/audio360/EngineError;->swigValue:I

    if-eq v4, p0, :cond_0

    .line 41
    add-int/lit8 v2, v2, 0x1

    goto :goto_0

    .line 44
    .end local v0    # "swigEnum":Lcom/twobigears/audio360/EngineError;
    :cond_2
    new-instance v2, Ljava/lang/IllegalArgumentException;

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "No enum "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    const-class v4, Lcom/twobigears/audio360/EngineError;

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v3

    const-string v4, " with value "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-direct {v2, v3}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v2
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/twobigears/audio360/EngineError;
    .locals 1
    .param p0, "name"    # Ljava/lang/String;

    .prologue
    .line 11
    const-class v0, Lcom/twobigears/audio360/EngineError;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object v0

    check-cast v0, Lcom/twobigears/audio360/EngineError;

    return-object v0
.end method

.method public static values()[Lcom/twobigears/audio360/EngineError;
    .locals 1

    .prologue
    .line 11
    sget-object v0, Lcom/twobigears/audio360/EngineError;->$VALUES:[Lcom/twobigears/audio360/EngineError;

    invoke-virtual {v0}, [Lcom/twobigears/audio360/EngineError;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/twobigears/audio360/EngineError;

    return-object v0
.end method


# virtual methods
.method public final swigValue()I
    .locals 1

    .prologue
    .line 34
    iget v0, p0, Lcom/twobigears/audio360/EngineError;->swigValue:I

    return v0
.end method
