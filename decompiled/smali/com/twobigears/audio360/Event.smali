.class public final enum Lcom/twobigears/audio360/Event;
.super Ljava/lang/Enum;
.source "Event.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/twobigears/audio360/Event$SwigNext;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum",
        "<",
        "Lcom/twobigears/audio360/Event;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/twobigears/audio360/Event;

.field public static final enum DECODER_INIT:Lcom/twobigears/audio360/Event;

.field public static final enum END_OF_STREAM:Lcom/twobigears/audio360/Event;

.field public static final enum ERROR_BUFFER_UNDERRUN:Lcom/twobigears/audio360/Event;

.field public static final enum ERROR_QUEUE_STARVATION:Lcom/twobigears/audio360/Event;

.field public static final enum INVALID:Lcom/twobigears/audio360/Event;


# instance fields
.field private final swigValue:I


# direct methods
.method static constructor <clinit>()V
    .locals 7

    .prologue
    const/4 v6, 0x4

    const/4 v5, 0x3

    const/4 v4, 0x2

    const/4 v3, 0x1

    const/4 v2, 0x0

    .line 12
    new-instance v0, Lcom/twobigears/audio360/Event;

    const-string v1, "ERROR_BUFFER_UNDERRUN"

    invoke-direct {v0, v1, v2}, Lcom/twobigears/audio360/Event;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/twobigears/audio360/Event;->ERROR_BUFFER_UNDERRUN:Lcom/twobigears/audio360/Event;

    .line 13
    new-instance v0, Lcom/twobigears/audio360/Event;

    const-string v1, "ERROR_QUEUE_STARVATION"

    invoke-direct {v0, v1, v3}, Lcom/twobigears/audio360/Event;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/twobigears/audio360/Event;->ERROR_QUEUE_STARVATION:Lcom/twobigears/audio360/Event;

    .line 14
    new-instance v0, Lcom/twobigears/audio360/Event;

    const-string v1, "DECODER_INIT"

    invoke-direct {v0, v1, v4}, Lcom/twobigears/audio360/Event;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/twobigears/audio360/Event;->DECODER_INIT:Lcom/twobigears/audio360/Event;

    .line 15
    new-instance v0, Lcom/twobigears/audio360/Event;

    const-string v1, "END_OF_STREAM"

    invoke-direct {v0, v1, v5}, Lcom/twobigears/audio360/Event;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/twobigears/audio360/Event;->END_OF_STREAM:Lcom/twobigears/audio360/Event;

    .line 16
    new-instance v0, Lcom/twobigears/audio360/Event;

    const-string v1, "INVALID"

    invoke-direct {v0, v1, v6}, Lcom/twobigears/audio360/Event;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/twobigears/audio360/Event;->INVALID:Lcom/twobigears/audio360/Event;

    .line 11
    const/4 v0, 0x5

    new-array v0, v0, [Lcom/twobigears/audio360/Event;

    sget-object v1, Lcom/twobigears/audio360/Event;->ERROR_BUFFER_UNDERRUN:Lcom/twobigears/audio360/Event;

    aput-object v1, v0, v2

    sget-object v1, Lcom/twobigears/audio360/Event;->ERROR_QUEUE_STARVATION:Lcom/twobigears/audio360/Event;

    aput-object v1, v0, v3

    sget-object v1, Lcom/twobigears/audio360/Event;->DECODER_INIT:Lcom/twobigears/audio360/Event;

    aput-object v1, v0, v4

    sget-object v1, Lcom/twobigears/audio360/Event;->END_OF_STREAM:Lcom/twobigears/audio360/Event;

    aput-object v1, v0, v5

    sget-object v1, Lcom/twobigears/audio360/Event;->INVALID:Lcom/twobigears/audio360/Event;

    aput-object v1, v0, v6

    sput-object v0, Lcom/twobigears/audio360/Event;->$VALUES:[Lcom/twobigears/audio360/Event;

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
    .line 33
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 34
    invoke-static {}, Lcom/twobigears/audio360/Event$SwigNext;->access$008()I

    move-result v0

    iput v0, p0, Lcom/twobigears/audio360/Event;->swigValue:I

    .line 35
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
    .line 38
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 39
    iput p3, p0, Lcom/twobigears/audio360/Event;->swigValue:I

    .line 40
    add-int/lit8 v0, p3, 0x1

    invoke-static {v0}, Lcom/twobigears/audio360/Event$SwigNext;->access$002(I)I

    .line 41
    return-void
.end method

.method private constructor <init>(Ljava/lang/String;ILcom/twobigears/audio360/Event;)V
    .locals 1
    .param p3, "swigEnum"    # Lcom/twobigears/audio360/Event;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/twobigears/audio360/Event;",
            ")V"
        }
    .end annotation

    .prologue
    .line 44
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 45
    iget v0, p3, Lcom/twobigears/audio360/Event;->swigValue:I

    iput v0, p0, Lcom/twobigears/audio360/Event;->swigValue:I

    .line 46
    iget v0, p0, Lcom/twobigears/audio360/Event;->swigValue:I

    add-int/lit8 v0, v0, 0x1

    invoke-static {v0}, Lcom/twobigears/audio360/Event$SwigNext;->access$002(I)I

    .line 47
    return-void
.end method

.method public static swigToEnum(I)Lcom/twobigears/audio360/Event;
    .locals 5
    .param p0, "swigValue"    # I

    .prologue
    .line 23
    const-class v2, Lcom/twobigears/audio360/Event;

    invoke-virtual {v2}, Ljava/lang/Class;->getEnumConstants()[Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [Lcom/twobigears/audio360/Event;

    .line 24
    .local v1, "swigValues":[Lcom/twobigears/audio360/Event;
    array-length v2, v1

    if-ge p0, v2, :cond_1

    if-ltz p0, :cond_1

    aget-object v2, v1, p0

    iget v2, v2, Lcom/twobigears/audio360/Event;->swigValue:I

    if-ne v2, p0, :cond_1

    .line 25
    aget-object v0, v1, p0

    .line 28
    :cond_0
    return-object v0

    .line 26
    :cond_1
    array-length v3, v1

    const/4 v2, 0x0

    :goto_0
    if-ge v2, v3, :cond_2

    aget-object v0, v1, v2

    .line 27
    .local v0, "swigEnum":Lcom/twobigears/audio360/Event;
    iget v4, v0, Lcom/twobigears/audio360/Event;->swigValue:I

    if-eq v4, p0, :cond_0

    .line 26
    add-int/lit8 v2, v2, 0x1

    goto :goto_0

    .line 29
    .end local v0    # "swigEnum":Lcom/twobigears/audio360/Event;
    :cond_2
    new-instance v2, Ljava/lang/IllegalArgumentException;

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "No enum "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    const-class v4, Lcom/twobigears/audio360/Event;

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

.method public static valueOf(Ljava/lang/String;)Lcom/twobigears/audio360/Event;
    .locals 1
    .param p0, "name"    # Ljava/lang/String;

    .prologue
    .line 11
    const-class v0, Lcom/twobigears/audio360/Event;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object v0

    check-cast v0, Lcom/twobigears/audio360/Event;

    return-object v0
.end method

.method public static values()[Lcom/twobigears/audio360/Event;
    .locals 1

    .prologue
    .line 11
    sget-object v0, Lcom/twobigears/audio360/Event;->$VALUES:[Lcom/twobigears/audio360/Event;

    invoke-virtual {v0}, [Lcom/twobigears/audio360/Event;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/twobigears/audio360/Event;

    return-object v0
.end method


# virtual methods
.method public final swigValue()I
    .locals 1

    .prologue
    .line 19
    iget v0, p0, Lcom/twobigears/audio360/Event;->swigValue:I

    return v0
.end method
