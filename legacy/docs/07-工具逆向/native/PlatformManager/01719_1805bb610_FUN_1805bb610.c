
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805bb610(longlong param_1,undefined8 param_2,undefined8 *param_3,undefined4 *param_4)

{
  longlong *plVar1;
  int *piVar2;
  code *pcVar3;
  longlong lVar4;
  longlong *plVar5;
  int iVar6;
  int iVar7;
  longlong lVar8;
  undefined8 uVar9;
  int iVar10;
  undefined8 *puVar11;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar12;
  int aiStackX_8 [2];
  undefined8 uStackX_10;
  undefined4 auStackX_18 [2];
  undefined1 auStackX_20 [8];
  undefined *puStack_40;
  
  puStack_40 = &UNK_1805bb625;
  lVar8 = FUN_180746640();
  lVar8 = -lVar8;
  *(undefined8 *)(&stack0xfffffffffffffff8 + lVar8) = 0xfffffffffffffffe;
  *(ulonglong *)(&stack0x00002208 + lVar8) =
       _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffc8 + lVar8);
  iVar10 = 0;
  *(undefined4 *)((longlong)aiStackX_8 + lVar8) = 0;
  *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb669;
  func_0x000180746610((longlong)&uStackX_10 + lVar8,0,0x1190);
  *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb67e;
  func_0x000180746610(&stack0x000011ac + lVar8,0,0x1050);
  *(undefined4 *)(&stack0x000011a8 + lVar8) = 1;
  *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb6aa;
  _snprintf(&stack0x000011ac + lVar8,0x104,&UNK_1807cb88c,&UNK_1807cb890);
  puVar11 = (undefined8 *)(param_1 + 0x30);
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    puVar11 = (undefined8 *)*puVar11;
  }
  *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb6c0;
  uVar9 = func_0x000180577f10(param_2);
  uVar12 = extraout_XMM0_Da;
  if ((uRam00000001808793f0 & 1) == 0) {
    uRam00000001808793f0 = uRam00000001808793f0 | 1;
    *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb6dc;
    FUN_18057a640();
    *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb6e8;
    uVar12 = FUN_180745c88(&UNK_18075e4f0);
  }
  *(longlong *)(&stack0xffffffffffffffe8 + lVar8) = (longlong)aiStackX_8 + lVar8;
  *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb706;
  iVar6 = FUN_18057e440(uVar12,uVar9,puVar11,&stack0x000011a8 + lVar8);
  if (iVar6 == 0) {
    iVar6 = *(int *)((longlong)aiStackX_8 + lVar8);
    if (0 < iVar6) {
      do {
        *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb89e;
        iVar7 = func_0x0001807466d6(&UNK_1807cb890,auStackX_20 + (longlong)iVar10 * 0x118 + lVar8);
        if (iVar7 == 0) {
          *param_3 = *(undefined8 *)((longlong)&uStackX_10 + (longlong)iVar10 * 0x118 + lVar8);
          *param_4 = *(undefined4 *)((longlong)auStackX_18 + (longlong)iVar10 * 0x118 + lVar8);
          break;
        }
        iVar10 = iVar10 + 1;
      } while (iVar10 < iVar6);
    }
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      lRam0000000180879368 = 0;
      plRam0000000180879370 = (longlong *)0x0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb917;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar5 = plRam0000000180879370;
    lVar4 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          pcVar3 = *(code **)*plVar5;
          *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb94e;
          (*pcVar3)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            pcVar3 = *(code **)(*plVar5 + 8);
            *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb961;
            (*pcVar3)(plVar5);
          }
        }
      }
    }
    else {
      iVar10 = *(int *)(lVar4 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          pcVar3 = *(code **)*plVar5;
          *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb983;
          (*pcVar3)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            pcVar3 = *(code **)(*plVar5 + 8);
            *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb992;
            (*pcVar3)(plVar5);
          }
        }
      }
      if (iVar10 < 3) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb9eb;
          FUN_180745c88(&UNK_18075e4e0);
        }
        *(undefined4 *)(&stack0xffffffffffffffe8 + lVar8) = 0x71c;
        *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bba12;
        FUN_18057a4b0(0x180879360,2,&UNK_1807d0dc0,&UNK_1807d0ca8);
      }
    }
  }
  else {
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      lRam0000000180879368 = 0;
      plRam0000000180879370 = (longlong *)0x0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb765;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar5 = plRam0000000180879370;
    lVar4 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          pcVar3 = *(code **)*plVar5;
          *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb79c;
          (*pcVar3)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            pcVar3 = *(code **)(*plVar5 + 8);
            *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb7af;
            (*pcVar3)(plVar5);
          }
        }
      }
    }
    else {
      iVar10 = *(int *)(lVar4 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          pcVar3 = *(code **)*plVar5;
          *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb7d1;
          (*pcVar3)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            pcVar3 = *(code **)(*plVar5 + 8);
            *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb7e0;
            (*pcVar3)(plVar5);
          }
        }
      }
      if (iVar10 < 5) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb839;
          FUN_180745c88(&UNK_18075e4e0);
        }
        *(int *)(&stack0xfffffffffffffff0 + lVar8) = iVar6;
        *(undefined4 *)(&stack0xffffffffffffffe8 + lVar8) = 0x70e;
        *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bb864;
        FUN_18057a4b0(0x180879360,4,&UNK_1807d0d88,&UNK_1807d0ca8);
      }
    }
  }
  *(undefined **)((longlong)&puStack_40 + lVar8) = &UNK_1805bba24;
  FUN_180745b60(*(ulonglong *)(&stack0x00002208 + lVar8) ^
                (ulonglong)(&stack0xffffffffffffffc8 + lVar8));
  return;
}

