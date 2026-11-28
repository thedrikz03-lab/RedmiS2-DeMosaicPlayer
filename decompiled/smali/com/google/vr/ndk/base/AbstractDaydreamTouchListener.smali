.class public abstract Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;
.super Ljava/lang/Object;
.source "SourceFile"


# static fields
.field static final ANGLE_SAMPLE_TO_LOG:I = 0xc8

.field static final MAX_TOUCH_DISTANCE_METERS:D = 0.015


# instance fields
.field private angleSamplesReceived:I

.field private borderSizeMeters:F

.field private currentMarkerBestDists:[D

.field private displayMetrics:Landroid/util/DisplayMetrics;

.field private enabled:Z

.field private lastMotionEventInHeadset:Z

.field private lastTranslation:[F

.field private final logTag:Ljava/lang/String;

.field private markerBestTouch:[I

.field private markersInPixels:[[F

.field private mostTouchesSeen:I

.field private pixelTranslation:[F

.field private rotation:F

.field private touchBestMarker:[I

.field private translation:[F

.field private useRotationalAlignmentCorrection:Z

.field private xMetersPerPixel:F

.field private yMetersPerPixel:F


# direct methods
.method public constructor <init>()V
    .locals 2

    .prologue
    const/4 v1, 0x2

    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logTag:Ljava/lang/String;

    .line 3
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->angleSamplesReceived:I

    .line 4
    new-array v0, v1, [F

    iput-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    .line 5
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->enabled:Z

    .line 6
    new-array v0, v1, [F

    iput-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->lastTranslation:[F

    .line 7
    new-array v0, v1, [F

    iput-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->translation:[F

    return-void
.end method

.method private logPhoneAlignment(Landroid/view/MotionEvent;FF)V
    .locals 9

    .prologue
    const/16 v8, 0x31

    const/4 v6, 0x2

    const/4 v7, 0x1

    const/4 v1, 0x0

    .line 161
    invoke-virtual {p1}, Landroid/view/MotionEvent;->getPointerCount()I

    move-result v2

    .line 162
    new-instance v3, Lcom/google/common/logging/nano/Vr$VREvent;

    invoke-direct {v3}, Lcom/google/common/logging/nano/Vr$VREvent;-><init>()V

    .line 163
    new-instance v0, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    invoke-direct {v0}, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;-><init>()V

    iput-object v0, v3, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    .line 164
    iget-object v0, v3, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    new-array v4, v2, [Lcom/google/common/logging/nano/Vr$VREvent$Vector2;

    iput-object v4, v0, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;->touchLocations:[Lcom/google/common/logging/nano/Vr$VREvent$Vector2;

    move v0, v1

    .line 165
    :goto_0
    if-ge v0, v2, :cond_0

    .line 166
    iget-object v4, v3, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    iget-object v4, v4, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;->touchLocations:[Lcom/google/common/logging/nano/Vr$VREvent$Vector2;

    new-instance v5, Lcom/google/common/logging/nano/Vr$VREvent$Vector2;

    invoke-direct {v5}, Lcom/google/common/logging/nano/Vr$VREvent$Vector2;-><init>()V

    aput-object v5, v4, v0

    .line 167
    iget-object v4, v3, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    iget-object v4, v4, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;->touchLocations:[Lcom/google/common/logging/nano/Vr$VREvent$Vector2;

    aget-object v4, v4, v0

    invoke-virtual {p1, v0}, Landroid/view/MotionEvent;->getX(I)F

    move-result v5

    add-float/2addr v5, p2

    invoke-static {v5}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v5

    iput-object v5, v4, Lcom/google/common/logging/nano/Vr$VREvent$Vector2;->x:Ljava/lang/Float;

    .line 168
    iget-object v4, v3, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    iget-object v4, v4, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;->touchLocations:[Lcom/google/common/logging/nano/Vr$VREvent$Vector2;

    aget-object v4, v4, v0

    invoke-virtual {p1, v0}, Landroid/view/MotionEvent;->getY(I)F

    move-result v5

    add-float/2addr v5, p3

    invoke-static {v5}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v5

    iput-object v5, v4, Lcom/google/common/logging/nano/Vr$VREvent$Vector2;->y:Ljava/lang/Float;

    .line 169
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 170
    :cond_0
    iget-object v0, v3, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    new-instance v4, Lcom/google/common/logging/nano/Vr$VREvent$Vector2;

    invoke-direct {v4}, Lcom/google/common/logging/nano/Vr$VREvent$Vector2;-><init>()V

    iput-object v4, v0, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;->lensOffset:Lcom/google/common/logging/nano/Vr$VREvent$Vector2;

    .line 171
    iget-object v0, v3, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    iget-object v0, v0, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;->lensOffset:Lcom/google/common/logging/nano/Vr$VREvent$Vector2;

    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    aget v4, v4, v1

    invoke-static {v4}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v4

    iput-object v4, v0, Lcom/google/common/logging/nano/Vr$VREvent$Vector2;->x:Ljava/lang/Float;

    .line 172
    iget-object v0, v3, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    iget-object v0, v0, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;->lensOffset:Lcom/google/common/logging/nano/Vr$VREvent$Vector2;

    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    aget v4, v4, v7

    invoke-static {v4}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v4

    iput-object v4, v0, Lcom/google/common/logging/nano/Vr$VREvent$Vector2;->y:Ljava/lang/Float;

    .line 173
    if-ne v2, v6, :cond_1

    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    array-length v0, v0

    if-ne v0, v6, :cond_1

    .line 174
    invoke-virtual {p0, p1}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->getRotationRadians(Landroid/view/MotionEvent;)F

    move-result v0

    float-to-double v4, v0

    invoke-static {v4, v5}, Ljava/lang/Math;->toDegrees(D)D

    move-result-wide v4

    .line 175
    iget-object v0, v3, Lcom/google/common/logging/nano/Vr$VREvent;->phoneAlignment:Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;

    double-to-float v2, v4

    invoke-static {v2}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v2

    iput-object v2, v0, Lcom/google/common/logging/nano/Vr$VREvent$PhoneAlignment;->angleDegrees:Ljava/lang/Float;

    .line 176
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logTag:Ljava/lang/String;

    const/16 v2, 0x3a

    new-instance v6, Ljava/lang/StringBuilder;

    invoke-direct {v6, v2}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v2, "Phone angle in headset (degrees): "

    invoke-virtual {v6, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, v4, v5}, Ljava/lang/StringBuilder;->append(D)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v0, v2}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 177
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logTag:Ljava/lang/String;

    invoke-virtual {p1, v1}, Landroid/view/MotionEvent;->getX(I)F

    move-result v2

    add-float/2addr v2, p2

    invoke-virtual {p1, v1}, Landroid/view/MotionEvent;->getY(I)F

    move-result v1

    add-float/2addr v1, p3

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4, v8}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v5, "  Touch point 1: "

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v4

    invoke-virtual {v4, v2}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v2

    const-string v4, ", "

    invoke-virtual {v2, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 178
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logTag:Ljava/lang/String;

    invoke-virtual {p1, v7}, Landroid/view/MotionEvent;->getX(I)F

    move-result v1

    add-float/2addr v1, p2

    invoke-virtual {p1, v7}, Landroid/view/MotionEvent;->getY(I)F

    move-result v2

    add-float/2addr v2, p3

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4, v8}, Ljava/lang/StringBuilder;-><init>(I)V

    const-string v5, "  Touch point 2: "

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v4

    invoke-virtual {v4, v1}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v1

    const-string v4, ", "

    invoke-virtual {v1, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 179
    :cond_1
    const/16 v0, 0x7dc

    invoke-virtual {p0, v0, v3}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logEvent(ILcom/google/common/logging/nano/Vr$VREvent;)V

    .line 180
    return-void
.end method

.method private resetTrackingState()V
    .locals 4

    .prologue
    const/4 v3, 0x0

    const/4 v2, 0x0

    .line 155
    iput-boolean v3, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->lastMotionEventInHeadset:Z

    .line 156
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    aput v2, v0, v3

    .line 157
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    const/4 v1, 0x1

    aput v2, v0, v1

    .line 158
    iput v2, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->rotation:F

    .line 159
    iput v3, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->mostTouchesSeen:I

    .line 160
    return-void
.end method


# virtual methods
.method public getBoundingRect(Landroid/util/DisplayMetrics;)Landroid/graphics/Rect;
    .locals 18

    .prologue
    .line 22
    move-object/from16 v0, p0

    iget-object v2, v0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    if-eqz v2, :cond_0

    move-object/from16 v0, p0

    iget-object v2, v0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    array-length v2, v2

    if-nez v2, :cond_1

    .line 23
    :cond_0
    move-object/from16 v0, p0

    iget-object v2, v0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logTag:Ljava/lang/String;

    const-string v3, "No touch markers, so there\'s no bounding rect."

    invoke-static {v2, v3}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 24
    const/4 v2, 0x0

    .line 42
    :goto_0
    return-object v2

    .line 25
    :cond_1
    const-wide v2, 0x3f8eb851eb851eb8L    # 0.015

    move-object/from16 v0, p0

    iget v4, v0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->xMetersPerPixel:F

    float-to-double v4, v4

    div-double v8, v2, v4

    .line 26
    const-wide v2, 0x3f8eb851eb851eb8L    # 0.015

    move-object/from16 v0, p0

    iget v4, v0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->yMetersPerPixel:F

    float-to-double v4, v4

    div-double v10, v2, v4

    .line 27
    move-object/from16 v0, p1

    iget v6, v0, Landroid/util/DisplayMetrics;->widthPixels:I

    .line 28
    const/4 v5, 0x0

    .line 29
    move-object/from16 v0, p1

    iget v4, v0, Landroid/util/DisplayMetrics;->heightPixels:I

    .line 30
    const/4 v3, 0x0

    .line 31
    const/4 v2, 0x0

    :goto_1
    move-object/from16 v0, p0

    iget-object v7, v0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    array-length v7, v7

    if-ge v2, v7, :cond_2

    .line 32
    move-object/from16 v0, p0

    iget-object v7, v0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v7, v7, v2

    .line 33
    int-to-double v12, v6

    const/4 v6, 0x0

    aget v6, v7, v6

    float-to-double v14, v6

    sub-double/2addr v14, v8

    invoke-static {v12, v13, v14, v15}, Ljava/lang/Math;->min(DD)D

    move-result-wide v12

    double-to-int v6, v12

    .line 34
    int-to-double v12, v5

    const/4 v5, 0x0

    aget v5, v7, v5

    float-to-double v14, v5

    add-double/2addr v14, v8

    const-wide/high16 v16, 0x3ff0000000000000L    # 1.0

    add-double v14, v14, v16

    invoke-static {v12, v13, v14, v15}, Ljava/lang/Math;->max(DD)D

    move-result-wide v12

    double-to-int v5, v12

    .line 35
    int-to-double v12, v4

    const/4 v4, 0x1

    aget v4, v7, v4

    float-to-double v14, v4

    sub-double/2addr v14, v10

    invoke-static {v12, v13, v14, v15}, Ljava/lang/Math;->min(DD)D

    move-result-wide v12

    double-to-int v4, v12

    .line 36
    int-to-double v12, v3

    const/4 v3, 0x1

    aget v3, v7, v3

    float-to-double v14, v3

    add-double/2addr v14, v10

    const-wide/high16 v16, 0x3ff0000000000000L    # 1.0

    add-double v14, v14, v16

    invoke-static {v12, v13, v14, v15}, Ljava/lang/Math;->max(DD)D

    move-result-wide v12

    double-to-int v3, v12

    .line 37
    add-int/lit8 v2, v2, 0x1

    goto :goto_1

    .line 38
    :cond_2
    const/4 v2, 0x0

    invoke-static {v6, v2}, Ljava/lang/Math;->max(II)I

    move-result v6

    .line 39
    move-object/from16 v0, p1

    iget v2, v0, Landroid/util/DisplayMetrics;->widthPixels:I

    invoke-static {v5, v2}, Ljava/lang/Math;->min(II)I

    move-result v5

    .line 40
    const/4 v2, 0x0

    invoke-static {v4, v2}, Ljava/lang/Math;->max(II)I

    move-result v4

    .line 41
    move-object/from16 v0, p1

    iget v2, v0, Landroid/util/DisplayMetrics;->heightPixels:I

    invoke-static {v3, v2}, Ljava/lang/Math;->min(II)I

    move-result v3

    .line 42
    new-instance v2, Landroid/graphics/Rect;

    invoke-direct {v2, v6, v4, v5, v3}, Landroid/graphics/Rect;-><init>(IIII)V

    goto/16 :goto_0
.end method

.method getRotationRadians(Landroid/view/MotionEvent;)F
    .locals 7

    .prologue
    const v6, 0x40490fdb    # (float)Math.PI

    const/4 v5, 0x1

    const/4 v4, 0x0

    .line 140
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    if-eqz v0, :cond_0

    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    array-length v0, v0

    const/4 v1, 0x2

    if-eq v0, v1, :cond_2

    .line 141
    :cond_0
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logTag:Ljava/lang/String;

    const-string v1, "No touch markers or the wrong number of touch markers."

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 142
    const/4 v0, 0x0

    .line 154
    :cond_1
    :goto_0
    return v0

    .line 143
    :cond_2
    invoke-virtual {p1, v4}, Landroid/view/MotionEvent;->getX(I)F

    move-result v0

    invoke-virtual {p1, v5}, Landroid/view/MotionEvent;->getX(I)F

    move-result v1

    sub-float/2addr v0, v1

    .line 144
    invoke-virtual {p1, v4}, Landroid/view/MotionEvent;->getY(I)F

    move-result v1

    invoke-virtual {p1, v5}, Landroid/view/MotionEvent;->getY(I)F

    move-result v2

    sub-float/2addr v1, v2

    .line 145
    float-to-double v2, v1

    float-to-double v0, v0

    invoke-static {v2, v3, v0, v1}, Ljava/lang/Math;->atan2(DD)D

    move-result-wide v0

    .line 146
    iget-object v2, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v2, v2, v4

    aget v2, v2, v4

    iget-object v3, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v3, v3, v5

    aget v3, v3, v4

    sub-float/2addr v2, v3

    .line 147
    iget-object v3, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v3, v3, v4

    aget v3, v3, v5

    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v4, v4, v5

    aget v4, v4, v5

    sub-float/2addr v3, v4

    .line 148
    float-to-double v4, v3

    float-to-double v2, v2

    invoke-static {v4, v5, v2, v3}, Ljava/lang/Math;->atan2(DD)D

    move-result-wide v2

    .line 149
    sub-double/2addr v0, v2

    double-to-float v0, v0

    .line 150
    float-to-double v2, v0

    const-wide v4, 0x3ff921fb54442d18L    # 1.5707963267948966

    cmpl-double v1, v2, v4

    if-lez v1, :cond_3

    .line 151
    sub-float/2addr v0, v6

    .line 152
    :cond_3
    float-to-double v2, v0

    const-wide v4, -0x4006de04abbbd2e8L    # -1.5707963267948966

    cmpg-double v1, v2, v4

    if-gez v1, :cond_1

    .line 153
    add-float/2addr v0, v6

    goto :goto_0
.end method

.method getTranslationInPixels([F)V
    .locals 4

    .prologue
    const/4 v3, 0x1

    const/4 v2, 0x0

    .line 79
    array-length v0, p1

    const/4 v1, 0x2

    if-ge v0, v1, :cond_0

    .line 80
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Translation array too small"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 81
    :cond_0
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    aget v0, v0, v2

    aput v0, p1, v2

    .line 82
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    aget v0, v0, v3

    aput v0, p1, v3

    .line 83
    return-void
.end method

.method public getTranslationInScreenSpace([F)V
    .locals 4

    .prologue
    const/4 v3, 0x1

    const/4 v2, 0x0

    .line 12
    array-length v0, p1

    const/4 v1, 0x2

    if-ge v0, v1, :cond_0

    .line 13
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Translation array too small"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 14
    :cond_0
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->displayMetrics:Landroid/util/DisplayMetrics;

    if-nez v0, :cond_1

    .line 15
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logTag:Ljava/lang/String;

    const-string v1, "displayMetrics must be set before calling getTranslationInScreenSpace."

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 21
    :goto_0
    return-void

    .line 17
    :cond_1
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    aget v0, v0, v2

    iget-object v1, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->displayMetrics:Landroid/util/DisplayMetrics;

    iget v1, v1, Landroid/util/DisplayMetrics;->widthPixels:I

    int-to-float v1, v1

    div-float/2addr v0, v1

    aput v0, p1, v2

    .line 18
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    aget v0, v0, v3

    iget-object v1, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->displayMetrics:Landroid/util/DisplayMetrics;

    iget v1, v1, Landroid/util/DisplayMetrics;->heightPixels:I

    int-to-float v1, v1

    div-float/2addr v0, v1

    aput v0, p1, v3

    .line 19
    aget v0, p1, v2

    const/high16 v1, 0x40000000    # 2.0f

    mul-float/2addr v0, v1

    aput v0, p1, v2

    .line 20
    aget v0, p1, v3

    const/high16 v1, -0x40000000    # -2.0f

    mul-float/2addr v0, v1

    aput v0, p1, v3

    goto :goto_0
.end method

.method protected final handleTouch(Landroid/view/MotionEvent;FF)Z
    .locals 4

    .prologue
    const/4 v1, 0x1

    const/4 v0, 0x0

    .line 43
    invoke-virtual {p0, p1, p2, p3}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->processMotionEvent(Landroid/view/MotionEvent;FF)Z

    move-result v2

    if-nez v2, :cond_0

    .line 50
    :goto_0
    return v0

    .line 45
    :cond_0
    iget-object v2, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->translation:[F

    invoke-virtual {p0, v2}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->getTranslationInScreenSpace([F)V

    .line 46
    iget-object v2, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->translation:[F

    aget v2, v2, v0

    iget-object v3, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->lastTranslation:[F

    aget v3, v3, v0

    cmpl-float v2, v2, v3

    if-nez v2, :cond_1

    iget-object v2, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->translation:[F

    aget v2, v2, v1

    iget-object v3, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->lastTranslation:[F

    aget v3, v3, v1

    cmpl-float v2, v2, v3

    if-eqz v2, :cond_2

    .line 47
    :cond_1
    iget-object v2, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->lastTranslation:[F

    iget-object v3, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->translation:[F

    aget v3, v3, v0

    aput v3, v2, v0

    .line 48
    iget-object v2, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->lastTranslation:[F

    iget-object v3, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->translation:[F

    aget v3, v3, v1

    aput v3, v2, v1

    .line 49
    iget-object v2, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->translation:[F

    aget v0, v2, v0

    iget-object v2, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->translation:[F

    aget v2, v2, v1

    iget v3, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->rotation:F

    invoke-virtual {p0, v0, v2, v3}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->setLensOffset(FFF)V

    :cond_2
    move v0, v1

    .line 50
    goto :goto_0
.end method

.method protected final initWithDisplayParams(Landroid/util/DisplayMetrics;Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;)V
    .locals 1

    .prologue
    .line 51
    iput-object p1, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->displayMetrics:Landroid/util/DisplayMetrics;

    .line 52
    invoke-static {p2}, Lcom/google/vr/cardboard/DisplayUtils;->getBorderSizeMeters(Lcom/google/vr/sdk/proto/nano/Display$DisplayParams;)F

    move-result v0

    iput v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->borderSizeMeters:F

    .line 53
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->displayMetrics:Landroid/util/DisplayMetrics;

    iget v0, v0, Landroid/util/DisplayMetrics;->xdpi:F

    invoke-static {v0}, Lcom/google/vr/cardboard/DisplayUtils;->getMetersPerPixelFromDotsPerInch(F)F

    move-result v0

    iput v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->xMetersPerPixel:F

    .line 54
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->displayMetrics:Landroid/util/DisplayMetrics;

    iget v0, v0, Landroid/util/DisplayMetrics;->ydpi:F

    invoke-static {v0}, Lcom/google/vr/cardboard/DisplayUtils;->getMetersPerPixelFromDotsPerInch(F)F

    move-result v0

    iput v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->yMetersPerPixel:F

    .line 55
    invoke-direct {p0}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->resetTrackingState()V

    .line 56
    return-void
.end method

.method protected abstract isDaydreamImageAlignmentEnabled()Z
.end method

.method protected abstract logEvent(ILcom/google/common/logging/nano/Vr$VREvent;)V
.end method

.method processMotionEvent(Landroid/view/MotionEvent;FF)Z
    .locals 10

    .prologue
    .line 86
    invoke-virtual {p0}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->viewerNeedsTouchProcessing()Z

    move-result v0

    if-nez v0, :cond_0

    .line 87
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->lastMotionEventInHeadset:Z

    .line 88
    const/4 v0, 0x0

    .line 139
    :goto_0
    return v0

    .line 89
    :cond_0
    invoke-virtual {p0}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->isDaydreamImageAlignmentEnabled()Z

    move-result v0

    if-nez v0, :cond_1

    .line 90
    const/4 v0, 0x1

    goto :goto_0

    .line 91
    :cond_1
    invoke-virtual {p1}, Landroid/view/MotionEvent;->getPointerCount()I

    move-result v6

    .line 92
    iget v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->mostTouchesSeen:I

    if-le v6, v0, :cond_2

    .line 93
    new-array v0, v6, [I

    iput-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->touchBestMarker:[I

    .line 94
    iput v6, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->mostTouchesSeen:I

    .line 95
    :cond_2
    const/4 v0, 0x0

    :goto_1
    iget-object v1, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    array-length v1, v1

    if-ge v0, v1, :cond_3

    .line 96
    iget-object v1, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markerBestTouch:[I

    const/4 v2, -0x1

    aput v2, v1, v0

    .line 97
    iget-object v1, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->currentMarkerBestDists:[D

    const-wide v2, 0x3f2d7dbf487fcb92L    # 2.25E-4

    aput-wide v2, v1, v0

    .line 98
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    .line 99
    :cond_3
    const/4 v0, 0x0

    move v1, v0

    :goto_2
    if-ge v1, v6, :cond_7

    .line 100
    const-wide v2, 0x3f2d7dbf487fcb92L    # 2.25E-4

    .line 101
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->touchBestMarker:[I

    const/4 v4, -0x1

    aput v4, v0, v1

    .line 102
    const/4 v0, 0x0

    :goto_3
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    array-length v4, v4

    if-ge v0, v4, :cond_6

    .line 103
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v4, v4, v0

    const/4 v5, 0x0

    aget v4, v4, v5

    invoke-virtual {p1, v1}, Landroid/view/MotionEvent;->getX(I)F

    move-result v5

    add-float/2addr v5, p2

    sub-float/2addr v4, v5

    iget v5, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->xMetersPerPixel:F

    mul-float/2addr v4, v5

    .line 104
    iget-object v5, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v5, v5, v0

    const/4 v7, 0x1

    aget v5, v5, v7

    invoke-virtual {p1, v1}, Landroid/view/MotionEvent;->getY(I)F

    move-result v7

    add-float/2addr v7, p3

    sub-float/2addr v5, v7

    iget v7, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->yMetersPerPixel:F

    mul-float/2addr v5, v7

    .line 105
    mul-float/2addr v4, v4

    mul-float/2addr v5, v5

    add-float/2addr v4, v5

    float-to-double v4, v4

    .line 106
    cmpg-double v7, v4, v2

    if-gez v7, :cond_4

    .line 108
    iget-object v2, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->touchBestMarker:[I

    aput v0, v2, v1

    move-wide v2, v4

    .line 109
    :cond_4
    iget-object v7, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->currentMarkerBestDists:[D

    aget-wide v8, v7, v0

    cmpg-double v7, v4, v8

    if-gez v7, :cond_5

    .line 110
    iget-object v7, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->currentMarkerBestDists:[D

    aput-wide v4, v7, v0

    .line 111
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markerBestTouch:[I

    aput v1, v4, v0

    .line 112
    :cond_5
    add-int/lit8 v0, v0, 0x1

    goto :goto_3

    .line 113
    :cond_6
    add-int/lit8 v0, v1, 0x1

    move v1, v0

    goto :goto_2

    .line 114
    :cond_7
    const/4 v3, 0x0

    .line 115
    const/4 v2, 0x0

    .line 116
    const/4 v1, 0x0

    .line 117
    const/4 v0, 0x0

    :goto_4
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markerBestTouch:[I

    array-length v4, v4

    if-ge v0, v4, :cond_a

    .line 118
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markerBestTouch:[I

    aget v4, v4, v0

    const/4 v5, -0x1

    if-eq v4, v5, :cond_8

    .line 119
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->touchBestMarker:[I

    iget-object v5, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markerBestTouch:[I

    aget v5, v5, v0

    aget v4, v4, v5

    if-eq v4, v0, :cond_9

    .line 120
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markerBestTouch:[I

    const/4 v5, -0x1

    aput v5, v4, v0

    .line 124
    :cond_8
    :goto_5
    add-int/lit8 v0, v0, 0x1

    goto :goto_4

    .line 121
    :cond_9
    add-int/lit8 v1, v1, 0x1

    .line 122
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markerBestTouch:[I

    aget v4, v4, v0

    invoke-virtual {p1, v4}, Landroid/view/MotionEvent;->getX(I)F

    move-result v4

    add-float/2addr v4, p2

    iget-object v5, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v5, v5, v0

    const/4 v7, 0x0

    aget v5, v5, v7

    sub-float/2addr v4, v5

    add-float/2addr v3, v4

    .line 123
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markerBestTouch:[I

    aget v4, v4, v0

    invoke-virtual {p1, v4}, Landroid/view/MotionEvent;->getY(I)F

    move-result v4

    add-float/2addr v4, p3

    iget-object v5, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v5, v5, v0

    const/4 v7, 0x1

    aget v5, v5, v7

    sub-float/2addr v4, v5

    add-float/2addr v2, v4

    goto :goto_5

    .line 125
    :cond_a
    if-lez v1, :cond_c

    .line 126
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->lastMotionEventInHeadset:Z

    .line 127
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    const/4 v4, 0x0

    int-to-float v5, v1

    div-float/2addr v3, v5

    aput v3, v0, v4

    .line 128
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    const/4 v3, 0x1

    int-to-float v4, v1

    div-float/2addr v2, v4

    aput v2, v0, v3

    .line 132
    :goto_6
    const/4 v0, 0x2

    if-ne v1, v0, :cond_d

    iget-boolean v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->useRotationalAlignmentCorrection:Z

    if-eqz v0, :cond_d

    .line 133
    invoke-virtual {p0, p1}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->getRotationRadians(Landroid/view/MotionEvent;)F

    move-result v0

    iput v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->rotation:F

    .line 135
    :goto_7
    if-lez v6, :cond_b

    .line 136
    iget v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->angleSamplesReceived:I

    add-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->angleSamplesReceived:I

    .line 137
    iget v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->angleSamplesReceived:I

    const/16 v1, 0xc8

    if-ne v0, v1, :cond_b

    .line 138
    invoke-direct {p0, p1, p2, p3}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logPhoneAlignment(Landroid/view/MotionEvent;FF)V

    .line 139
    :cond_b
    const/4 v0, 0x1

    goto/16 :goto_0

    .line 129
    :cond_c
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->lastMotionEventInHeadset:Z

    .line 130
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    const/4 v2, 0x0

    const/4 v3, 0x0

    aput v3, v0, v2

    .line 131
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->pixelTranslation:[F

    const/4 v2, 0x1

    const/4 v3, 0x0

    aput v3, v0, v2

    goto :goto_6

    .line 134
    :cond_d
    const/4 v0, 0x0

    iput v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->rotation:F

    goto :goto_7
.end method

.method protected final setDeviceParams(Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;)V
    .locals 8

    .prologue
    const/4 v1, 0x0

    .line 57
    if-eqz p1, :cond_0

    iget-object v0, p1, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;->daydreamInternal:Lcom/google/vr/sdk/proto/nano/CardboardDevice$DaydreamInternalParams;

    if-eqz v0, :cond_0

    iget-object v0, p1, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;->daydreamInternal:Lcom/google/vr/sdk/proto/nano/CardboardDevice$DaydreamInternalParams;

    iget-object v0, v0, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DaydreamInternalParams;->alignmentMarkers:[Lcom/google/vr/sdk/proto/nano/CardboardDevice$ScreenAlignmentMarker;

    if-nez v0, :cond_1

    .line 58
    :cond_0
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logTag:Ljava/lang/String;

    const-string v1, "Null deviceParams or no alignment markers found."

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 59
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    .line 78
    :goto_0
    return-void

    .line 61
    :cond_1
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->displayMetrics:Landroid/util/DisplayMetrics;

    if-nez v0, :cond_2

    .line 62
    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->logTag:Ljava/lang/String;

    const-string v1, "displayMetrics must be set before calling setDeviceParams."

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_0

    .line 64
    :cond_2
    iget-object v0, p1, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;->daydreamInternal:Lcom/google/vr/sdk/proto/nano/CardboardDevice$DaydreamInternalParams;

    iget-object v2, v0, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DaydreamInternalParams;->alignmentMarkers:[Lcom/google/vr/sdk/proto/nano/CardboardDevice$ScreenAlignmentMarker;

    .line 65
    array-length v0, v2

    new-array v0, v0, [[F

    iput-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    .line 66
    array-length v0, v2

    new-array v0, v0, [D

    iput-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->currentMarkerBestDists:[D

    .line 67
    array-length v0, v2

    new-array v0, v0, [I

    iput-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markerBestTouch:[I

    move v0, v1

    .line 68
    :goto_1
    array-length v3, v2

    if-ge v0, v3, :cond_3

    .line 69
    aget-object v3, v2, v0

    .line 70
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    const/4 v5, 0x2

    new-array v5, v5, [F

    aput-object v5, v4, v0

    .line 71
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v4, v4, v0

    iget-object v5, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->displayMetrics:Landroid/util/DisplayMetrics;

    iget v5, v5, Landroid/util/DisplayMetrics;->widthPixels:I

    div-int/lit8 v5, v5, 0x2

    int-to-float v5, v5

    .line 72
    invoke-virtual {v3}, Lcom/google/vr/sdk/proto/nano/CardboardDevice$ScreenAlignmentMarker;->getHorizontal()F

    move-result v6

    iget v7, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->xMetersPerPixel:F

    div-float/2addr v6, v7

    add-float/2addr v5, v6

    aput v5, v4, v1

    .line 73
    iget-object v4, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    aget-object v4, v4, v0

    const/4 v5, 0x1

    iget-object v6, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->displayMetrics:Landroid/util/DisplayMetrics;

    iget v6, v6, Landroid/util/DisplayMetrics;->heightPixels:I

    int-to-float v6, v6

    .line 74
    invoke-virtual {v3}, Lcom/google/vr/sdk/proto/nano/CardboardDevice$ScreenAlignmentMarker;->getVertical()F

    move-result v3

    invoke-virtual {p1}, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;->getTrayToLensDistance()F

    move-result v7

    add-float/2addr v3, v7

    iget v7, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->borderSizeMeters:F

    sub-float/2addr v3, v7

    iget v7, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->yMetersPerPixel:F

    div-float/2addr v3, v7

    sub-float v3, v6, v3

    aput v3, v4, v5

    .line 75
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    .line 76
    :cond_3
    iget-object v0, p1, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DeviceParams;->daydreamInternal:Lcom/google/vr/sdk/proto/nano/CardboardDevice$DaydreamInternalParams;

    .line 77
    invoke-virtual {v0}, Lcom/google/vr/sdk/proto/nano/CardboardDevice$DaydreamInternalParams;->getUseRotationalAlignmentCorrection()Z

    move-result v0

    iput-boolean v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->useRotationalAlignmentCorrection:Z

    goto :goto_0
.end method

.method public setEnabled(Z)V
    .locals 0

    .prologue
    .line 8
    iput-boolean p1, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->enabled:Z

    .line 9
    if-nez p1, :cond_0

    .line 10
    invoke-direct {p0}, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->resetTrackingState()V

    .line 11
    :cond_0
    return-void
.end method

.method protected abstract setLensOffset(FFF)V
.end method

.method viewerNeedsTouchProcessing()Z
    .locals 1

    .prologue
    .line 84
    iget-boolean v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->enabled:Z

    if-eqz v0, :cond_0

    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    if-eqz v0, :cond_0

    iget-object v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->markersInPixels:[[F

    array-length v0, v0

    if-lez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method wasLastMotionEventInViewer()Z
    .locals 1

    .prologue
    .line 85
    iget-boolean v0, p0, Lcom/google/vr/ndk/base/AbstractDaydreamTouchListener;->lastMotionEventInHeadset:Z

    return v0
.end method
