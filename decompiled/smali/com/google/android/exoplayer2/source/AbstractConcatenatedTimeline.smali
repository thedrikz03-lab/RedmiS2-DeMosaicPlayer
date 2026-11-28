.class abstract Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;
.super Lcom/google/android/exoplayer2/Timeline;
.source "AbstractConcatenatedTimeline.java"


# instance fields
.field private final childCount:I


# direct methods
.method public constructor <init>(I)V
    .locals 0
    .param p1, "childCount"    # I

    .prologue
    .line 30
    invoke-direct {p0}, Lcom/google/android/exoplayer2/Timeline;-><init>()V

    .line 31
    iput p1, p0, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->childCount:I

    .line 32
    return-void
.end method


# virtual methods
.method protected abstract getChildIndexByChildUid(Ljava/lang/Object;)I
.end method

.method protected abstract getChildIndexByPeriodIndex(I)I
.end method

.method protected abstract getChildIndexByWindowIndex(I)I
.end method

.method protected abstract getChildUidByChildIndex(I)Ljava/lang/Object;
.end method

.method protected abstract getFirstPeriodIndexByChildIndex(I)I
.end method

.method protected abstract getFirstWindowIndexByChildIndex(I)I
.end method

.method public final getIndexOfPeriod(Ljava/lang/Object;)I
    .locals 7
    .param p1, "uid"    # Ljava/lang/Object;

    .prologue
    const/4 v5, -0x1

    .line 104
    instance-of v6, p1, Landroid/util/Pair;

    if-nez v6, :cond_1

    .line 116
    :cond_0
    :goto_0
    return v5

    :cond_1
    move-object v2, p1

    .line 107
    check-cast v2, Landroid/util/Pair;

    .line 108
    .local v2, "childUidAndPeriodUid":Landroid/util/Pair;, "Landroid/util/Pair<**>;"
    iget-object v1, v2, Landroid/util/Pair;->first:Ljava/lang/Object;

    .line 109
    .local v1, "childUid":Ljava/lang/Object;
    iget-object v4, v2, Landroid/util/Pair;->second:Ljava/lang/Object;

    .line 110
    .local v4, "periodUid":Ljava/lang/Object;
    invoke-virtual {p0, v1}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getChildIndexByChildUid(Ljava/lang/Object;)I

    move-result v0

    .line 111
    .local v0, "childIndex":I
    if-eq v0, v5, :cond_0

    .line 114
    invoke-virtual {p0, v0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getTimelineByChildIndex(I)Lcom/google/android/exoplayer2/Timeline;

    move-result-object v6

    invoke-virtual {v6, v4}, Lcom/google/android/exoplayer2/Timeline;->getIndexOfPeriod(Ljava/lang/Object;)I

    move-result v3

    .line 115
    .local v3, "periodIndexInChild":I
    if-eq v3, v5, :cond_0

    .line 116
    invoke-virtual {p0, v0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getFirstPeriodIndexByChildIndex(I)I

    move-result v5

    add-int/2addr v5, v3

    goto :goto_0
.end method

.method public getNextWindowIndex(II)I
    .locals 10
    .param p1, "windowIndex"    # I
    .param p2, "repeatMode"    # I

    .prologue
    const/4 v9, 0x2

    const/4 v5, 0x0

    const/4 v6, -0x1

    .line 36
    invoke-virtual {p0, p1}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getChildIndexByWindowIndex(I)I

    move-result v0

    .line 37
    .local v0, "childIndex":I
    invoke-virtual {p0, v0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getFirstWindowIndexByChildIndex(I)I

    move-result v1

    .line 38
    .local v1, "firstWindowIndexInChild":I
    invoke-virtual {p0, v0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getTimelineByChildIndex(I)Lcom/google/android/exoplayer2/Timeline;

    move-result-object v7

    sub-int v8, p1, v1

    if-ne p2, v9, :cond_1

    move v4, v5

    :goto_0
    invoke-virtual {v7, v8, v4}, Lcom/google/android/exoplayer2/Timeline;->getNextWindowIndex(II)I

    move-result v3

    .line 41
    .local v3, "nextWindowIndexInChild":I
    if-eq v3, v6, :cond_2

    .line 42
    add-int v5, v1, v3

    .line 50
    :cond_0
    :goto_1
    return v5

    .end local v3    # "nextWindowIndexInChild":I
    :cond_1
    move v4, p2

    .line 38
    goto :goto_0

    .line 44
    .restart local v3    # "nextWindowIndexInChild":I
    :cond_2
    add-int/lit8 v2, v0, 0x1

    .line 45
    .local v2, "nextChildIndex":I
    iget v4, p0, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->childCount:I

    if-ge v2, v4, :cond_3

    .line 46
    invoke-virtual {p0, v2}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getFirstWindowIndexByChildIndex(I)I

    move-result v5

    goto :goto_1

    .line 47
    :cond_3
    if-eq p2, v9, :cond_0

    move v5, v6

    .line 50
    goto :goto_1
.end method

.method public final getPeriod(ILcom/google/android/exoplayer2/Timeline$Period;Z)Lcom/google/android/exoplayer2/Timeline$Period;
    .locals 5
    .param p1, "periodIndex"    # I
    .param p2, "period"    # Lcom/google/android/exoplayer2/Timeline$Period;
    .param p3, "setIds"    # Z

    .prologue
    .line 90
    invoke-virtual {p0, p1}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getChildIndexByPeriodIndex(I)I

    move-result v0

    .line 91
    .local v0, "childIndex":I
    invoke-virtual {p0, v0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getFirstWindowIndexByChildIndex(I)I

    move-result v2

    .line 92
    .local v2, "firstWindowIndexInChild":I
    invoke-virtual {p0, v0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getFirstPeriodIndexByChildIndex(I)I

    move-result v1

    .line 93
    .local v1, "firstPeriodIndexInChild":I
    invoke-virtual {p0, v0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getTimelineByChildIndex(I)Lcom/google/android/exoplayer2/Timeline;

    move-result-object v3

    sub-int v4, p1, v1

    invoke-virtual {v3, v4, p2, p3}, Lcom/google/android/exoplayer2/Timeline;->getPeriod(ILcom/google/android/exoplayer2/Timeline$Period;Z)Lcom/google/android/exoplayer2/Timeline$Period;

    .line 95
    iget v3, p2, Lcom/google/android/exoplayer2/Timeline$Period;->windowIndex:I

    add-int/2addr v3, v2

    iput v3, p2, Lcom/google/android/exoplayer2/Timeline$Period;->windowIndex:I

    .line 96
    if-eqz p3, :cond_0

    .line 97
    invoke-virtual {p0, v0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getChildUidByChildIndex(I)Ljava/lang/Object;

    move-result-object v3

    iget-object v4, p2, Lcom/google/android/exoplayer2/Timeline$Period;->uid:Ljava/lang/Object;

    invoke-static {v3, v4}, Landroid/util/Pair;->create(Ljava/lang/Object;Ljava/lang/Object;)Landroid/util/Pair;

    move-result-object v3

    iput-object v3, p2, Lcom/google/android/exoplayer2/Timeline$Period;->uid:Ljava/lang/Object;

    .line 99
    :cond_0
    return-object p2
.end method

.method public getPreviousWindowIndex(II)I
    .locals 8
    .param p1, "windowIndex"    # I
    .param p2, "repeatMode"    # I

    .prologue
    const/4 v7, 0x2

    const/4 v4, -0x1

    .line 57
    invoke-virtual {p0, p1}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getChildIndexByWindowIndex(I)I

    move-result v0

    .line 58
    .local v0, "childIndex":I
    invoke-virtual {p0, v0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getFirstWindowIndexByChildIndex(I)I

    move-result v1

    .line 59
    .local v1, "firstWindowIndexInChild":I
    invoke-virtual {p0, v0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getTimelineByChildIndex(I)Lcom/google/android/exoplayer2/Timeline;

    move-result-object v5

    sub-int v6, p1, v1

    if-ne p2, v7, :cond_0

    const/4 v3, 0x0

    :goto_0
    invoke-virtual {v5, v6, v3}, Lcom/google/android/exoplayer2/Timeline;->getPreviousWindowIndex(II)I

    move-result v2

    .line 62
    .local v2, "previousWindowIndexInChild":I
    if-eq v2, v4, :cond_1

    .line 63
    add-int v3, v1, v2

    .line 70
    :goto_1
    return v3

    .end local v2    # "previousWindowIndexInChild":I
    :cond_0
    move v3, p2

    .line 59
    goto :goto_0

    .line 65
    .restart local v2    # "previousWindowIndexInChild":I
    :cond_1
    if-lez v1, :cond_2

    .line 66
    add-int/lit8 v3, v1, -0x1

    goto :goto_1

    .line 67
    :cond_2
    if-ne p2, v7, :cond_3

    .line 68
    invoke-virtual {p0}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getWindowCount()I

    move-result v3

    add-int/lit8 v3, v3, -0x1

    goto :goto_1

    :cond_3
    move v3, v4

    .line 70
    goto :goto_1
.end method

.method protected abstract getTimelineByChildIndex(I)Lcom/google/android/exoplayer2/Timeline;
.end method

.method public final getWindow(ILcom/google/android/exoplayer2/Timeline$Window;ZJ)Lcom/google/android/exoplayer2/Timeline$Window;
    .locals 10
    .param p1, "windowIndex"    # I
    .param p2, "window"    # Lcom/google/android/exoplayer2/Timeline$Window;
    .param p3, "setIds"    # Z
    .param p4, "defaultPositionProjectionUs"    # J

    .prologue
    .line 78
    invoke-virtual {p0, p1}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getChildIndexByWindowIndex(I)I

    move-result v6

    .line 79
    .local v6, "childIndex":I
    invoke-virtual {p0, v6}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getFirstWindowIndexByChildIndex(I)I

    move-result v8

    .line 80
    .local v8, "firstWindowIndexInChild":I
    invoke-virtual {p0, v6}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getFirstPeriodIndexByChildIndex(I)I

    move-result v7

    .line 81
    .local v7, "firstPeriodIndexInChild":I
    invoke-virtual {p0, v6}, Lcom/google/android/exoplayer2/source/AbstractConcatenatedTimeline;->getTimelineByChildIndex(I)Lcom/google/android/exoplayer2/Timeline;

    move-result-object v0

    sub-int v1, p1, v8

    move-object v2, p2

    move v3, p3

    move-wide v4, p4

    invoke-virtual/range {v0 .. v5}, Lcom/google/android/exoplayer2/Timeline;->getWindow(ILcom/google/android/exoplayer2/Timeline$Window;ZJ)Lcom/google/android/exoplayer2/Timeline$Window;

    .line 83
    iget v0, p2, Lcom/google/android/exoplayer2/Timeline$Window;->firstPeriodIndex:I

    add-int/2addr v0, v7

    iput v0, p2, Lcom/google/android/exoplayer2/Timeline$Window;->firstPeriodIndex:I

    .line 84
    iget v0, p2, Lcom/google/android/exoplayer2/Timeline$Window;->lastPeriodIndex:I

    add-int/2addr v0, v7

    iput v0, p2, Lcom/google/android/exoplayer2/Timeline$Window;->lastPeriodIndex:I

    .line 85
    return-object p2
.end method
