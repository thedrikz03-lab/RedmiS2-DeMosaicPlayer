.class public Lcom/google/vr/cardboard/TransitionView;
.super Landroid/widget/FrameLayout;
.source "SourceFile"

# interfaces
.implements Landroid/view/View$OnTouchListener;


# static fields
.field public static final ALREADY_LANDSCAPE_LEFT_TRANSITION_DELAY_MS:I = 0x7d0

.field private static final LANDSCAPE_TOLERANCE_DEGREES:I = 0x5

.field private static final PORTRAIT_TOLERANCE_DEGREES:I = 0x2d

.field public static final TRANSITION_ANIMATION_DURATION_MS:I = 0x1f4

.field public static final TRANSITION_BACKGROUND_COLOR:I = -0xbaa59c

.field private static final VIEW_CORRECTION_ROTATION_DEGREES:I = 0x5a


# instance fields
.field private backButton:Landroid/widget/ImageButton;

.field private backButtonListener:Ljava/lang/Runnable;

.field private orientation:I

.field private orientationEventListener:Landroid/view/OrientationEventListener;

.field private rotationChecked:Z

.field private transitionListener:Ljava/lang/Runnable;


# direct methods
.method public constructor <init>(Landroid/content/Context;)V
    .locals 2

    .prologue
    .line 1
    invoke-direct {p0, p1}, Landroid/widget/FrameLayout;-><init>(Landroid/content/Context;)V

    .line 2
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientation:I

    .line 3
    invoke-virtual {p0, p0}, Lcom/google/vr/cardboard/TransitionView;->setOnTouchListener(Landroid/view/View$OnTouchListener;)V

    .line 4
    new-instance v0, Landroid/graphics/drawable/ColorDrawable;

    const v1, -0xbaa59c

    invoke-direct {v0, v1}, Landroid/graphics/drawable/ColorDrawable;-><init>(I)V

    invoke-virtual {p0, v0}, Lcom/google/vr/cardboard/TransitionView;->setBackground(Landroid/graphics/drawable/Drawable;)V

    .line 5
    sget v0, Lcom/google/vr/cardboard/R$layout;->transition_view:I

    invoke-direct {p0, v0}, Lcom/google/vr/cardboard/TransitionView;->inflateContentView(I)V

    .line 6
    const/16 v0, 0x8

    invoke-super {p0, v0}, Landroid/widget/FrameLayout;->setVisibility(I)V

    .line 7
    return-void
.end method

.method static synthetic access$000(Lcom/google/vr/cardboard/TransitionView;Z)V
    .locals 0

    .prologue
    .line 114
    invoke-direct {p0, p1}, Lcom/google/vr/cardboard/TransitionView;->fadeOutAndRemove(Z)V

    return-void
.end method

.method static synthetic access$102(Lcom/google/vr/cardboard/TransitionView;I)I
    .locals 0

    .prologue
    .line 115
    iput p1, p0, Lcom/google/vr/cardboard/TransitionView;->orientation:I

    return p1
.end method

.method static synthetic access$200(Lcom/google/vr/cardboard/TransitionView;)Z
    .locals 1

    .prologue
    .line 116
    iget-boolean v0, p0, Lcom/google/vr/cardboard/TransitionView;->rotationChecked:Z

    return v0
.end method

.method static synthetic access$300(Lcom/google/vr/cardboard/TransitionView;)V
    .locals 0

    .prologue
    .line 117
    invoke-direct {p0}, Lcom/google/vr/cardboard/TransitionView;->rotateViewIfNeeded()V

    return-void
.end method

.method static synthetic access$400(I)Z
    .locals 1

    .prologue
    .line 118
    invoke-static {p0}, Lcom/google/vr/cardboard/TransitionView;->isLandscapeLeft(I)Z

    move-result v0

    return v0
.end method

.method static synthetic access$500(I)Z
    .locals 1

    .prologue
    .line 119
    invoke-static {p0}, Lcom/google/vr/cardboard/TransitionView;->isLandscapeRight(I)Z

    move-result v0

    return v0
.end method

.method static synthetic access$600(Lcom/google/vr/cardboard/TransitionView;)Ljava/lang/Runnable;
    .locals 1

    .prologue
    .line 120
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->transitionListener:Ljava/lang/Runnable;

    return-object v0
.end method

.method static synthetic access$700(Lcom/google/vr/cardboard/TransitionView;)Ljava/lang/Runnable;
    .locals 1

    .prologue
    .line 121
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->backButtonListener:Ljava/lang/Runnable;

    return-object v0
.end method

.method private fadeOutAndRemove(Z)V
    .locals 6

    .prologue
    .line 84
    invoke-direct {p0}, Lcom/google/vr/cardboard/TransitionView;->stopOrientationMonitor()V

    .line 85
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getAnimation()Landroid/view/animation/Animation;

    move-result-object v0

    .line 86
    if-eqz v0, :cond_2

    .line 87
    if-nez p1, :cond_0

    invoke-virtual {v0}, Landroid/view/animation/Animation;->getStartOffset()J

    move-result-wide v2

    const-wide/16 v4, 0x0

    cmp-long v1, v2, v4

    if-nez v1, :cond_1

    .line 99
    :cond_0
    :goto_0
    return-void

    .line 89
    :cond_1
    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/view/animation/Animation;->setAnimationListener(Landroid/view/animation/Animation$AnimationListener;)V

    .line 90
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->clearAnimation()V

    .line 91
    :cond_2
    new-instance v0, Landroid/view/animation/AlphaAnimation;

    const/high16 v1, 0x3f800000    # 1.0f

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Landroid/view/animation/AlphaAnimation;-><init>(FF)V

    .line 92
    new-instance v1, Landroid/view/animation/AccelerateInterpolator;

    invoke-direct {v1}, Landroid/view/animation/AccelerateInterpolator;-><init>()V

    invoke-virtual {v0, v1}, Landroid/view/animation/Animation;->setInterpolator(Landroid/view/animation/Interpolator;)V

    .line 93
    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/view/animation/Animation;->setRepeatCount(I)V

    .line 94
    const-wide/16 v2, 0x1f4

    invoke-virtual {v0, v2, v3}, Landroid/view/animation/Animation;->setDuration(J)V

    .line 95
    if-eqz p1, :cond_3

    .line 96
    const-wide/16 v2, 0x7d0

    invoke-virtual {v0, v2, v3}, Landroid/view/animation/Animation;->setStartOffset(J)V

    .line 97
    :cond_3
    new-instance v1, Lcom/google/vr/cardboard/TransitionView$4;

    invoke-direct {v1, p0}, Lcom/google/vr/cardboard/TransitionView$4;-><init>(Lcom/google/vr/cardboard/TransitionView;)V

    invoke-virtual {v0, v1}, Landroid/view/animation/Animation;->setAnimationListener(Landroid/view/animation/Animation$AnimationListener;)V

    .line 98
    invoke-virtual {p0, v0}, Lcom/google/vr/cardboard/TransitionView;->startAnimation(Landroid/view/animation/Animation;)V

    goto :goto_0
.end method

.method private inflateContentView(I)V
    .locals 2

    .prologue
    .line 8
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->removeAllViews()V

    .line 9
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Landroid/view/LayoutInflater;->from(Landroid/content/Context;)Landroid/view/LayoutInflater;

    move-result-object v0

    const/4 v1, 0x1

    invoke-virtual {v0, p1, p0, v1}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    .line 10
    sget v0, Lcom/google/vr/cardboard/R$id;->transition_switch_action:I

    invoke-virtual {p0, v0}, Lcom/google/vr/cardboard/TransitionView;->findViewById(I)Landroid/view/View;

    move-result-object v0

    .line 11
    new-instance v1, Lcom/google/vr/cardboard/TransitionView$1;

    invoke-direct {v1, p0}, Lcom/google/vr/cardboard/TransitionView$1;-><init>(Lcom/google/vr/cardboard/TransitionView;)V

    invoke-virtual {v0, v1}, Landroid/view/View;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    .line 12
    sget v0, Lcom/google/vr/cardboard/R$id;->transition_icon:I

    invoke-virtual {p0, v0}, Lcom/google/vr/cardboard/TransitionView;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/widget/ImageView;

    .line 13
    new-instance v1, Lcom/google/vr/cardboard/TransitionView$2;

    invoke-direct {v1, p0}, Lcom/google/vr/cardboard/TransitionView$2;-><init>(Lcom/google/vr/cardboard/TransitionView;)V

    invoke-virtual {v0, v1}, Landroid/widget/ImageView;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    .line 14
    invoke-direct {p0}, Lcom/google/vr/cardboard/TransitionView;->updateBackButtonVisibility()V

    .line 15
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/res/Resources;->getConfiguration()Landroid/content/res/Configuration;

    move-result-object v0

    iget v0, v0, Landroid/content/res/Configuration;->orientation:I

    const/4 v1, 0x2

    if-ne v0, v1, :cond_0

    .line 16
    sget v0, Lcom/google/vr/cardboard/R$id;->transition_bottom_frame:I

    invoke-virtual {p0, v0}, Lcom/google/vr/cardboard/TransitionView;->findViewById(I)Landroid/view/View;

    move-result-object v0

    const/16 v1, 0x8

    invoke-virtual {v0, v1}, Landroid/view/View;->setVisibility(I)V

    .line 17
    :cond_0
    return-void
.end method

.method private static isLandscapeLeft(I)Z
    .locals 2

    .prologue
    .line 112
    add-int/lit16 v0, p0, -0x10e

    invoke-static {v0}, Ljava/lang/Math;->abs(I)I

    move-result v0

    const/4 v1, 0x5

    if-ge v0, v1, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method private static isLandscapeRight(I)Z
    .locals 2

    .prologue
    .line 113
    add-int/lit8 v0, p0, -0x5a

    invoke-static {v0}, Ljava/lang/Math;->abs(I)I

    move-result v0

    const/4 v1, 0x5

    if-ge v0, v1, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method private static isPortrait(I)Z
    .locals 2

    .prologue
    .line 111
    add-int/lit16 v0, p0, -0xb4

    invoke-static {v0}, Ljava/lang/Math;->abs(I)I

    move-result v0

    const/16 v1, 0x87

    if-le v0, v1, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method private rotateViewIfNeeded()V
    .locals 9

    .prologue
    const/4 v2, 0x0

    const/4 v1, 0x1

    .line 56
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getWidth()I

    move-result v0

    if-lez v0, :cond_0

    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getHeight()I

    move-result v0

    if-lez v0, :cond_0

    iget v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientation:I

    const/4 v3, -0x1

    if-eq v0, v3, :cond_0

    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    if-eqz v0, :cond_0

    iget-boolean v0, p0, Lcom/google/vr/cardboard/TransitionView;->rotationChecked:Z

    if-eqz v0, :cond_1

    .line 83
    :cond_0
    :goto_0
    return-void

    .line 58
    :cond_1
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getWidth()I

    move-result v0

    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getHeight()I

    move-result v3

    if-ge v0, v3, :cond_4

    move v0, v1

    .line 59
    :goto_1
    iget v3, p0, Lcom/google/vr/cardboard/TransitionView;->orientation:I

    invoke-static {v3}, Lcom/google/vr/cardboard/TransitionView;->isPortrait(I)Z

    move-result v3

    .line 60
    if-eq v0, v3, :cond_3

    .line 61
    sget v4, Lcom/google/vr/cardboard/R$id;->transition_frame:I

    invoke-virtual {p0, v4}, Lcom/google/vr/cardboard/TransitionView;->findViewById(I)Landroid/view/View;

    move-result-object v4

    .line 62
    invoke-virtual {v4}, Landroid/view/View;->getWidth()I

    move-result v5

    .line 63
    invoke-virtual {v4}, Landroid/view/View;->getHeight()I

    move-result v6

    .line 64
    sget v7, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v8, 0x11

    if-lt v7, v8, :cond_2

    .line 65
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getLayoutDirection()I

    move-result v7

    if-ne v7, v1, :cond_2

    .line 66
    int-to-float v7, v6

    invoke-virtual {v4}, Landroid/view/View;->getPivotX()F

    move-result v8

    sub-float/2addr v7, v8

    invoke-virtual {v4, v7}, Landroid/view/View;->setPivotX(F)V

    .line 67
    int-to-float v7, v5

    invoke-virtual {v4}, Landroid/view/View;->getPivotY()F

    move-result v8

    sub-float/2addr v7, v8

    invoke-virtual {v4, v7}, Landroid/view/View;->setPivotY(F)V

    .line 68
    :cond_2
    if-eqz v0, :cond_5

    .line 69
    const/high16 v0, 0x42b40000    # 90.0f

    invoke-virtual {v4, v0}, Landroid/view/View;->setRotation(F)V

    .line 71
    :goto_2
    sub-int v0, v5, v6

    div-int/lit8 v0, v0, 0x2

    int-to-float v0, v0

    invoke-virtual {v4, v0}, Landroid/view/View;->setTranslationX(F)V

    .line 72
    sub-int v0, v6, v5

    div-int/lit8 v0, v0, 0x2

    int-to-float v0, v0

    invoke-virtual {v4, v0}, Landroid/view/View;->setTranslationY(F)V

    .line 73
    invoke-virtual {v4}, Landroid/view/View;->getLayoutParams()Landroid/view/ViewGroup$LayoutParams;

    move-result-object v0

    .line 74
    iput v5, v0, Landroid/view/ViewGroup$LayoutParams;->height:I

    .line 75
    iput v6, v0, Landroid/view/ViewGroup$LayoutParams;->width:I

    .line 76
    invoke-virtual {v4}, Landroid/view/View;->requestLayout()V

    .line 77
    :cond_3
    if-nez v3, :cond_6

    .line 78
    sget v0, Lcom/google/vr/cardboard/R$id;->transition_bottom_frame:I

    invoke-virtual {p0, v0}, Lcom/google/vr/cardboard/TransitionView;->findViewById(I)Landroid/view/View;

    move-result-object v0

    const/16 v2, 0x8

    invoke-virtual {v0, v2}, Landroid/view/View;->setVisibility(I)V

    .line 80
    :goto_3
    iput-boolean v1, p0, Lcom/google/vr/cardboard/TransitionView;->rotationChecked:Z

    .line 81
    iget v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientation:I

    invoke-static {v0}, Lcom/google/vr/cardboard/TransitionView;->isLandscapeLeft(I)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 82
    invoke-direct {p0, v1}, Lcom/google/vr/cardboard/TransitionView;->fadeOutAndRemove(Z)V

    goto :goto_0

    :cond_4
    move v0, v2

    .line 58
    goto :goto_1

    .line 70
    :cond_5
    const/high16 v0, -0x3d4c0000    # -90.0f

    invoke-virtual {v4, v0}, Landroid/view/View;->setRotation(F)V

    goto :goto_2

    .line 79
    :cond_6
    sget v0, Lcom/google/vr/cardboard/R$id;->transition_bottom_frame:I

    invoke-virtual {p0, v0}, Lcom/google/vr/cardboard/TransitionView;->findViewById(I)Landroid/view/View;

    move-result-object v0

    invoke-virtual {v0, v2}, Landroid/view/View;->setVisibility(I)V

    goto :goto_3
.end method

.method private startOrientationMonitor()V
    .locals 2

    .prologue
    .line 35
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    if-eqz v0, :cond_0

    .line 39
    :goto_0
    return-void

    .line 37
    :cond_0
    new-instance v0, Lcom/google/vr/cardboard/TransitionView$3;

    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getContext()Landroid/content/Context;

    move-result-object v1

    invoke-direct {v0, p0, v1}, Lcom/google/vr/cardboard/TransitionView$3;-><init>(Lcom/google/vr/cardboard/TransitionView;Landroid/content/Context;)V

    iput-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    .line 38
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    invoke-virtual {v0}, Landroid/view/OrientationEventListener;->enable()V

    goto :goto_0
.end method

.method private stopOrientationMonitor()V
    .locals 1

    .prologue
    .line 40
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    if-nez v0, :cond_0

    .line 45
    :goto_0
    return-void

    .line 42
    :cond_0
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientation:I

    .line 43
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    invoke-virtual {v0}, Landroid/view/OrientationEventListener;->disable()V

    .line 44
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    goto :goto_0
.end method

.method private updateBackButtonVisibility()V
    .locals 3

    .prologue
    const/4 v2, 0x0

    .line 101
    sget v0, Lcom/google/vr/cardboard/R$id;->transition_frame:I

    invoke-virtual {p0, v0}, Lcom/google/vr/cardboard/TransitionView;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/view/ViewGroup;

    .line 102
    sget v1, Lcom/google/vr/cardboard/R$id;->back_button:I

    invoke-virtual {v0, v1}, Landroid/view/ViewGroup;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/widget/ImageButton;

    iput-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->backButton:Landroid/widget/ImageButton;

    .line 103
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->backButtonListener:Ljava/lang/Runnable;

    if-nez v0, :cond_0

    .line 104
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->backButton:Landroid/widget/ImageButton;

    const/16 v1, 0x8

    invoke-virtual {v0, v1}, Landroid/widget/ImageButton;->setVisibility(I)V

    .line 105
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->backButton:Landroid/widget/ImageButton;

    invoke-virtual {v0, v2}, Landroid/widget/ImageButton;->setTag(Ljava/lang/Object;)V

    .line 106
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->backButton:Landroid/widget/ImageButton;

    invoke-virtual {v0, v2}, Landroid/widget/ImageButton;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    .line 110
    :goto_0
    return-void

    .line 107
    :cond_0
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->backButton:Landroid/widget/ImageButton;

    iget-object v1, p0, Lcom/google/vr/cardboard/TransitionView;->backButtonListener:Ljava/lang/Runnable;

    invoke-virtual {v0, v1}, Landroid/widget/ImageButton;->setTag(Ljava/lang/Object;)V

    .line 108
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->backButton:Landroid/widget/ImageButton;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/widget/ImageButton;->setVisibility(I)V

    .line 109
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->backButton:Landroid/widget/ImageButton;

    new-instance v1, Lcom/google/vr/cardboard/TransitionView$5;

    invoke-direct {v1, p0}, Lcom/google/vr/cardboard/TransitionView$5;-><init>(Lcom/google/vr/cardboard/TransitionView;)V

    invoke-virtual {v0, v1}, Landroid/widget/ImageButton;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    goto :goto_0
.end method


# virtual methods
.method protected onAttachedToWindow()V
    .locals 1

    .prologue
    .line 46
    invoke-super {p0}, Landroid/widget/FrameLayout;->onAttachedToWindow()V

    .line 47
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    if-eqz v0, :cond_0

    .line 48
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    invoke-virtual {v0}, Landroid/view/OrientationEventListener;->enable()V

    .line 49
    :cond_0
    invoke-direct {p0}, Lcom/google/vr/cardboard/TransitionView;->rotateViewIfNeeded()V

    .line 50
    return-void
.end method

.method protected onDetachedFromWindow()V
    .locals 1

    .prologue
    .line 51
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    if-eqz v0, :cond_0

    .line 52
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientation:I

    .line 53
    iget-object v0, p0, Lcom/google/vr/cardboard/TransitionView;->orientationEventListener:Landroid/view/OrientationEventListener;

    invoke-virtual {v0}, Landroid/view/OrientationEventListener;->disable()V

    .line 54
    :cond_0
    invoke-super {p0}, Landroid/widget/FrameLayout;->onDetachedFromWindow()V

    .line 55
    return-void
.end method

.method public onTouch(Landroid/view/View;Landroid/view/MotionEvent;)Z
    .locals 1

    .prologue
    .line 100
    const/4 v0, 0x1

    return v0
.end method

.method public setBackButtonListener(Ljava/lang/Runnable;)V
    .locals 0

    .prologue
    .line 23
    iput-object p1, p0, Lcom/google/vr/cardboard/TransitionView;->backButtonListener:Ljava/lang/Runnable;

    .line 24
    invoke-direct {p0}, Lcom/google/vr/cardboard/TransitionView;->updateBackButtonVisibility()V

    .line 25
    return-void
.end method

.method public setTransitionListener(Ljava/lang/Runnable;)V
    .locals 0

    .prologue
    .line 33
    iput-object p1, p0, Lcom/google/vr/cardboard/TransitionView;->transitionListener:Ljava/lang/Runnable;

    .line 34
    return-void
.end method

.method public setViewerName(Ljava/lang/String;)V
    .locals 5

    .prologue
    .line 18
    sget v0, Lcom/google/vr/cardboard/R$id;->transition_text:I

    invoke-virtual {p0, v0}, Lcom/google/vr/cardboard/TransitionView;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/widget/TextView;

    .line 19
    if-eqz p1, :cond_0

    .line 20
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getContext()Landroid/content/Context;

    move-result-object v1

    sget v2, Lcom/google/vr/cardboard/R$string;->place_your_viewer_into_viewer_format:I

    const/4 v3, 0x1

    new-array v3, v3, [Ljava/lang/Object;

    const/4 v4, 0x0

    aput-object p1, v3, v4

    invoke-virtual {v1, v2, v3}, Landroid/content/Context;->getString(I[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    .line 22
    :goto_0
    return-void

    .line 21
    :cond_0
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getContext()Landroid/content/Context;

    move-result-object v1

    sget v2, Lcom/google/vr/cardboard/R$string;->place_your_phone_into_cardboard:I

    invoke-virtual {v1, v2}, Landroid/content/Context;->getString(I)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    goto :goto_0
.end method

.method public setVisibility(I)V
    .locals 1

    .prologue
    .line 26
    invoke-virtual {p0}, Lcom/google/vr/cardboard/TransitionView;->getVisibility()I

    move-result v0

    .line 27
    invoke-super {p0, p1}, Landroid/widget/FrameLayout;->setVisibility(I)V

    .line 28
    if-eq v0, p1, :cond_0

    .line 29
    if-nez p1, :cond_1

    .line 30
    invoke-direct {p0}, Lcom/google/vr/cardboard/TransitionView;->startOrientationMonitor()V

    .line 32
    :cond_0
    :goto_0
    return-void

    .line 31
    :cond_1
    invoke-direct {p0}, Lcom/google/vr/cardboard/TransitionView;->stopOrientationMonitor()V

    goto :goto_0
.end method
