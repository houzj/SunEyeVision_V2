
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805943e0(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  undefined1 *puVar3;
  code *pcVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  longlong lVar8;
  undefined8 uVar9;
  longlong *plVar10;
  int iVar11;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar12;
  undefined8 uStackX_18;
  int aiStackX_20 [2];
  undefined *puStack_38;
  
  puStack_38 = &UNK_1805943f4;
  lVar8 = FUN_180746640();
  lVar8 = -lVar8;
  *(undefined8 *)((longlong)&uStackX_18 + lVar8) = 0xfffffffffffffffe;
  *(ulonglong *)(&stack0x00002220 + lVar8) =
       _DAT_1808559e0 ^ (ulonglong)(&stack0xffffffffffffffd0 + lVar8);
  puVar3 = *(undefined1 **)(&stack0x00002290 + lVar8);
  *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594430;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594439;
    uVar9 = FUN_18057a310();
    *(undefined4 *)(&stack0xfffffffffffffff0 + lVar8) = 0x74;
    *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_18059445c;
    FUN_18057a4b0(uVar9,2,&UNK_1807cbd08,&UNK_1807cbd30);
  }
  *puVar3 = 0;
  iVar11 = 0;
  *(undefined4 *)((longlong)aiStackX_20 + lVar8) = 0;
  *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594479;
  func_0x000180746610(&stack0x00000028 + lVar8,0,0x1190);
  *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_18059448f;
  func_0x000180746610(&stack0x000011c4 + lVar8,0,0x1050);
  *(undefined4 *)(&stack0x000011c0 + lVar8) = 1;
  *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_1805944b7;
  _snprintf(&stack0x000011c4 + lVar8,0x104,&UNK_1807cb88c,param_3);
  plVar10 = (longlong *)(param_1 + 0x30);
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    plVar10 = (longlong *)*plVar10;
  }
  *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_1805944cd;
  uVar9 = func_0x000180577f10(param_2);
  uVar12 = extraout_XMM0_Da;
  if ((uRam00000001808793f0 & 1) == 0) {
    uRam00000001808793f0 = uRam00000001808793f0 | 1;
    *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_1805944e9;
    FUN_18057a640();
    *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_1805944f5;
    uVar12 = FUN_180745c88(&UNK_18075e4f0);
  }
  *(longlong *)(&stack0xfffffffffffffff0 + lVar8) = (longlong)aiStackX_20 + lVar8;
  *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594513;
  iVar7 = FUN_18057e440(uVar12,uVar9,plVar10,&stack0x000011c0 + lVar8);
  if ((iVar7 == 0) && (*(longlong *)(&stack0x00000028 + lVar8) != 0)) {
    *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594530;
    FUN_180577de0(param_4,*(longlong *)(&stack0x00000028 + lVar8),
                  *(undefined8 *)(&stack0x00000030 + lVar8));
    iVar7 = *(int *)((longlong)aiStackX_20 + lVar8);
    if (0 < iVar7) {
      plVar10 = (longlong *)(&stack0x00000028 + lVar8);
      do {
        if (*plVar10 != 0) {
          *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_18059454e;
          ___V_YAXPEAX_Z();
          *plVar10 = 0;
          iVar7 = *(int *)((longlong)aiStackX_20 + lVar8);
        }
        iVar11 = iVar11 + 1;
        plVar10 = plVar10 + 0x23;
      } while (iVar11 < iVar7);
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
      *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_1805945bc;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar10 = plRam0000000180879370;
    lVar5 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar5 == 0) {
      if (plVar10 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar10 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          pcVar4 = *(code **)*plVar10;
          *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_1805945f6;
          (*pcVar4)(plVar10);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            pcVar4 = *(code **)(*plVar10 + 8);
            *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594609;
            (*pcVar4)(plVar10);
          }
        }
      }
    }
    else {
      iVar11 = *(int *)(lVar5 + 0x40);
      if (plVar10 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar10 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          pcVar4 = *(code **)*plVar10;
          *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_18059462e;
          (*pcVar4)(plVar10);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            pcVar4 = *(code **)(*plVar10 + 8);
            *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_18059463d;
            (*pcVar4)(plVar10);
          }
        }
      }
      if (iVar11 < 5) {
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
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
          *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_1805946a4;
          FUN_180745c88(&UNK_18075e4e0);
        }
        *(int *)((longlong)aiStackX_20 + lVar8 + -0x20) = iVar7;
        *(undefined8 **)(&stack0xfffffffffffffff8 + lVar8) = param_2;
        *(undefined4 *)(&stack0xfffffffffffffff0 + lVar8) = 0x86;
        *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_1805946d4;
        FUN_18057a4b0(0x180879360,4,&UNK_1807cbd80,&UNK_1807cbd30);
      }
    }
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
    *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594737;
    FUN_180745c88(&UNK_18075e4e0);
  }
  plVar10 = plRam0000000180879370;
  lVar5 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar5 == 0) {
    if (plVar10 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar10 + 1;
      lVar5 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar5 == 1) {
        pcVar4 = *(code **)*plVar10;
        *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594773;
        (*pcVar4)(plVar10);
        LOCK();
        piVar2 = (int *)((longlong)plVar10 + 0xc);
        iVar11 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar11 == 1) {
          pcVar4 = *(code **)(*plVar10 + 8);
          *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594789;
          (*pcVar4)(plVar10);
        }
      }
    }
  }
  else {
    iVar11 = *(int *)(lVar5 + 0x40);
    if (plVar10 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar10 + 1;
      lVar5 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar5 == 1) {
        pcVar4 = *(code **)*plVar10;
        *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_1805947b0;
        (*pcVar4)(plVar10);
        LOCK();
        piVar2 = (int *)((longlong)plVar10 + 0xc);
        iVar7 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar7 == 1) {
          pcVar4 = *(code **)(*plVar10 + 8);
          *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_1805947c2;
          (*pcVar4)(plVar10);
        }
      }
    }
    if (iVar11 < 3) {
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
        *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_18059481b;
        FUN_180745c88(&UNK_18075e4e0);
      }
      *(undefined4 *)(&stack0xfffffffffffffff0 + lVar8) = 0xc4;
      *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594842;
      FUN_18057a4b0(0x180879360,2,&UNK_1807cbd58,&UNK_1807cbd30);
    }
  }
  *(undefined **)((longlong)&puStack_38 + lVar8) = &UNK_180594854;
  FUN_180745b60(*(ulonglong *)(&stack0x00002220 + lVar8) ^
                (ulonglong)(&stack0xffffffffffffffd0 + lVar8));
  return;
}

