
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180627410(undefined8 param_1,longlong *param_2,longlong param_3,ulonglong param_4,
                  ulonglong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  char cVar8;
  int iVar9;
  undefined8 uVar10;
  longlong *plVar11;
  ulonglong uVar12;
  undefined1 *puVar13;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  longlong *plStack_a0;
  longlong lStack_98;
  ulonglong *puStack_88;
  undefined8 *puStack_80;
  undefined8 *puStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  longlong lStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  puStack_88 = param_5;
  uVar12 = 0xffffffffffffffff;
  if ((param_2[1] - *param_2 & 0xffffffffffffffe0U) == 0x40) {
    puStack_80 = (undefined8 *)0x0;
    puStack_78 = (undefined8 *)0x0;
    uStack_70 = 0;
    FUN_18058cf50(*param_2 + 0x20,&UNK_1807db468,&puStack_80);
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
    plVar11 = plRam0000000180879370;
    lVar3 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar11 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
    }
    else {
      iVar9 = *(int *)(lVar3 + 0x40);
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar11 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
      param_5 = puStack_88;
      if (iVar9 < 3) {
        plVar11 = (longlong *)(*param_2 + 0x20);
        if (0xf < *(ulonglong *)(*param_2 + 0x38)) {
          plVar11 = (longlong *)*plVar11;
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
        uStack_a8 = 0x14a1;
        plStack_a0 = plVar11;
        FUN_18057a4b0(0x180879360,2,&UNK_1807e10d8,&UNK_1807e10f0);
        param_5 = puStack_88;
      }
    }
    uStack_48 = 0xf;
    lStack_50 = 0;
    uStack_60 = 0;
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar9 = FUN_1805e7420(0x180879580,&puStack_80,&uStack_60);
    if (iVar9 != 0) {
      cVar8 = FUN_18057a5b0(4);
      if (cVar8 != '\0') {
        uVar10 = FUN_18057a310();
        uStack_a8 = 0x14a6;
        FUN_18057a4b0(uVar10,4,&UNK_1807e11a8,&UNK_1807e10f0);
      }
      if (0xf < uStack_48) {
        __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
      }
      puVar7 = puStack_78;
      puVar6 = puStack_80;
      uStack_48 = 0xf;
      lStack_50 = 0;
      uStack_60 = 0;
      puVar5 = puStack_80;
      if (puStack_80 != (undefined8 *)0x0) {
        for (; puVar5 != puVar7; puVar5 = puVar5 + 4) {
          if (0xf < (ulonglong)puVar5[3]) {
            __3_YAXPEAX_Z(*puVar5);
          }
          puVar5[3] = 0xf;
          puVar5[2] = 0;
          *(undefined1 *)puVar5 = 0;
        }
        __3_YAXPEAX_Z(puVar6);
      }
      goto code_r0x000180627755;
    }
    *param_5 = lStack_50 + 1U;
    if (param_4 < lStack_50 + 1U) {
      cVar8 = FUN_18057a5b0(4);
      if (cVar8 != '\0') {
        uVar10 = FUN_18057a310();
        uStack_a8 = 0x14ad;
        FUN_18057a4b0(uVar10,4,&UNK_1807e1188,&UNK_1807e10f0);
      }
      if (0xf < uStack_48) {
        __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
      }
      puVar7 = puStack_78;
      puVar6 = puStack_80;
      uStack_48 = 0xf;
      lStack_50 = 0;
      uStack_60 = 0;
      puVar5 = puStack_80;
      if (puStack_80 != (undefined8 *)0x0) {
        for (; puVar5 != puVar7; puVar5 = puVar5 + 4) {
          if (0xf < (ulonglong)puVar5[3]) {
            __3_YAXPEAX_Z(*puVar5);
          }
          puVar5[3] = 0xf;
          puVar5[2] = 0;
          *(undefined1 *)puVar5 = 0;
        }
        __3_YAXPEAX_Z(puVar6);
      }
      goto code_r0x000180627a36;
    }
    puVar13 = &uStack_60;
    if (0xf < uStack_48) {
      puVar13 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
    }
    _snprintf(param_3,param_4 - 1,&UNK_1807cb88c,puVar13);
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
    plVar11 = plRam0000000180879370;
    lVar3 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar11 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
    }
    else {
      iVar9 = *(int *)(lVar3 + 0x40);
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar11 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
      if (iVar9 < 2) {
        plVar11 = (longlong *)&uStack_60;
        if (0xf < uStack_48) {
          plVar11 = (longlong *)CONCAT71(uStack_5f,uStack_60);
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
        uStack_a8 = 0x14b1;
        plStack_a0 = plVar11;
        FUN_18057a4b0(0x180879360,1,&UNK_1807e1170,&UNK_1807e10f0);
      }
    }
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
    }
    puVar7 = puStack_78;
    puVar6 = puStack_80;
    uStack_48 = 0xf;
    lStack_50 = 0;
    uStack_60 = 0;
    puVar5 = puStack_80;
    if (puStack_80 != (undefined8 *)0x0) {
      for (; puVar5 != puVar7; puVar5 = puVar5 + 4) {
        if (0xf < (ulonglong)puVar5[3]) {
          __3_YAXPEAX_Z(*puVar5);
        }
        puVar5[3] = 0xf;
        puVar5[2] = 0;
        *(undefined1 *)puVar5 = 0;
      }
      __3_YAXPEAX_Z(puVar6);
    }
  }
  else {
    iVar9 = -0x1ffffef7;
    cVar8 = FUN_18057a5b0(4);
    if (cVar8 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar10 = FUN_18057a310();
      plStack_a0 = (longlong *)CONCAT44(plStack_a0._4_4_,2);
      uStack_a8 = 0x149e;
      lStack_98 = lVar3 - lVar4 >> 5;
      FUN_18057a4b0(uVar10,4,&UNK_1807deda0,&UNK_1807e10f0);
    }
code_r0x000180627755:
    _snprintf(param_3,param_4 - 1,&UNK_1807d7c04,iVar9);
  }
  do {
    uVar12 = uVar12 + 1;
  } while (*(char *)(param_3 + uVar12) != '\0');
  *puStack_88 = uVar12;
code_r0x000180627a36:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_c8);
  return;
}

