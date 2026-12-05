
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180654310(longlong param_1,longlong *param_2)

{
  int *piVar1;
  longlong lVar2;
  int iVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined8 ***pppuVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined1 auStack_f8 [32];
  undefined4 uStack_d8;
  undefined4 uStack_d0;
  undefined8 **ppuStack_c8;
  undefined8 uStack_b8;
  longlong lStack_b0;
  undefined8 **appuStack_a8 [2];
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  ulonglong uStack_38;
  
  uStack_b8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  plVar8 = (longlong *)*param_2;
  plVar7 = (longlong *)*plVar8;
  *plVar8 = (longlong)plVar8;
  *(longlong *)(*param_2 + 8) = *param_2;
  param_2[1] = 0;
  if (plVar7 != (longlong *)*param_2) {
    do {
      plVar7 = (longlong *)*plVar7;
      __3_YAXPEAX_Z();
    } while (plVar7 != (longlong *)*param_2);
  }
  lVar2 = param_1 + 0x140;
  lStack_b0 = lVar2;
  if (lVar2 != 0) {
    EnterCriticalSection(lVar2);
  }
  if (param_2 != (longlong *)(param_1 + 0x130)) {
    puVar4 = *(undefined8 **)(param_1 + 0x130);
    FUN_1805a2030(param_2,*puVar4,puVar4);
  }
  if (lVar2 != 0) {
    LeaveCriticalSection(lVar2);
  }
  puStack_90 = (undefined8 **)0xf;
  puStack_98 = (undefined8 **)0x0;
  appuStack_a8[0] = (undefined8 **)((ulonglong)appuStack_a8[0] & 0xffffffffffffff00);
  FUN_180577de0(appuStack_a8,&UNK_1807c90ad,0);
  uStack_48 = 0;
  uStack_40 = 0;
  plVar8 = *(longlong **)*param_2;
  if (plVar8 != (longlong *)*param_2) {
    do {
      _snprintf(&uStack_48,0xf,&UNK_1807c90b0,(int)plVar8[2]);
      uVar5 = FUN_180583670(auStack_68,appuStack_a8,&uStack_48);
      pppuVar6 = (undefined8 ***)FUN_180583260(&uStack_88,uVar5,&UNK_1807db468);
      if (appuStack_a8 != pppuVar6) {
        if ((undefined8 **)0xf < puStack_90) {
          __3_YAXPEAX_Z(appuStack_a8[0]);
        }
        puStack_90 = (undefined8 *)0xf;
        puStack_98 = (undefined8 *)0x0;
        appuStack_a8[0] = (undefined8 **)((ulonglong)appuStack_a8[0] & 0xffffffffffffff00);
        if (pppuVar6[3] < (undefined8 **)0x10) {
          if (pppuVar6[2] != (undefined8 **)0xffffffffffffffff) {
            memmove(appuStack_a8,pppuVar6);
          }
        }
        else {
          appuStack_a8[0] = *pppuVar6;
          *pppuVar6 = (undefined8 **)0x0;
        }
        puStack_98 = pppuVar6[2];
        puStack_90 = pppuVar6[3];
        pppuVar6[3] = (undefined8 **)0xf;
        pppuVar6[2] = (undefined8 **)0x0;
        *(undefined1 *)pppuVar6 = 0;
      }
      if (0xf < uStack_70) {
        __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
      }
      uStack_70 = 0xf;
      uStack_78 = 0;
      uStack_88 = 0;
      if (0xf < uStack_50) {
        __3_YAXPEAX_Z(auStack_68[0]);
      }
      plVar8 = (longlong *)*plVar8;
    } while (plVar8 != (longlong *)*param_2);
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
    FUN_180745c88(&UNK_18075e4e0);
  }
  plVar8 = plRam0000000180879370;
  lVar2 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar2 == 0) {
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar7 = plVar8 + 1;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)*plVar7 == 0) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar1 = (int *)((longlong)plVar8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
  }
  else {
    iVar3 = *(int *)(lVar2 + 0x40);
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar7 = plVar8 + 1;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)*plVar7 == 0) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar1 = (int *)((longlong)plVar8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
    if (iVar3 < 2) {
      pppuVar6 = appuStack_a8;
      if ((undefined8 **)0xf < puStack_90) {
        pppuVar6 = (undefined8 ***)appuStack_a8[0];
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
        FUN_180745c88(&UNK_18075e4e0);
      }
      uStack_d0 = *(undefined4 *)(param_1 + 0x50);
      uStack_d8 = 0x147;
      ppuStack_c8 = pppuVar6;
      FUN_18057a4b0(0x180879360,1,&UNK_1807e5e78,&UNK_1807e5ca8);
    }
  }
  if ((undefined8 **)0xf < puStack_90) {
    __3_YAXPEAX_Z(appuStack_a8[0]);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_f8);
  return;
}

