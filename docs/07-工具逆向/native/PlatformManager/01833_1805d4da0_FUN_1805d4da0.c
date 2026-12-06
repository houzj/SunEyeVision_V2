
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d4da0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  longlong *plVar5;
  ulonglong uVar6;
  char cVar7;
  uint uVar8;
  int iVar9;
  undefined8 uVar10;
  undefined1 *puVar11;
  undefined1 *puVar12;
  ulonglong uVar13;
  undefined1 auStack_118 [32];
  undefined4 uStack_f8;
  undefined1 *puStack_f0;
  int iStack_e8;
  undefined1 auStack_d8 [16];
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined1 auStack_b8 [16];
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined1 *puStack_98;
  undefined8 uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  ulonglong uStack_58;
  ulonglong uStack_50;
  undefined1 uStack_48;
  undefined7 uStack_47;
  ulonglong uStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  if (*(longlong *)(param_1 + 0x7d480) == 0) goto code_r0x0001805d518c;
  uStack_30 = 0xf;
  uStack_38 = 0;
  uStack_48 = 0;
  FUN_180577de0(&uStack_48,&UNK_1807c90ad,0);
  uStack_70 = 0xf;
  uStack_78 = 0;
  uStack_88 = 0;
  FUN_180577de0(&uStack_88,&UNK_1807d57c0,0x1e);
  puStack_98 = auStack_d8;
  uStack_c0 = 0xf;
  uStack_c8 = 0;
  auStack_d8[0] = 0;
  FUN_180577f30(auStack_d8,&uStack_48,0,0xffffffffffffffff);
  uStack_a0 = 0xf;
  uStack_a8 = 0;
  auStack_b8[0] = 0;
  FUN_180577f30(auStack_b8,&uStack_88,0,0xffffffffffffffff);
  FUN_1806a6c10(*(undefined8 *)(param_1 + 0x7d480),&uStack_68,auStack_b8,auStack_d8);
  uVar6 = uStack_38;
  puVar12 = &uStack_48;
  if (0xf < uStack_30) {
    puVar12 = (undefined1 *)CONCAT71(uStack_47,uStack_48);
  }
  puVar11 = &uStack_68;
  if (0xf < uStack_50) {
    puVar11 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
  }
  uVar13 = uStack_38;
  if (uStack_58 < uStack_38) {
    uVar13 = uStack_58;
  }
  if (uVar13 == 0) {
    uVar8 = 0;
  }
  else {
    uVar8 = func_0x00018074660a(puVar11,puVar12);
  }
  if (uVar8 == 0) {
    if (uVar6 <= uStack_58) {
      uVar8 = (uint)(uStack_58 != uVar6);
      goto code_r0x0001805d4ef3;
    }
  }
  else {
code_r0x0001805d4ef3:
    if (uVar8 == 0) {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        puVar12 = &uStack_88;
        if (0xf < uStack_70) {
          puVar12 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
        }
        uVar10 = FUN_18057a310();
        uStack_f8 = 0x242;
        puStack_f0 = puVar12;
        FUN_18057a4b0(uVar10,4,&UNK_1807d56b0,&UNK_1807d5788);
      }
      if (0xf < uStack_50) {
        __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
      }
      uStack_50 = 0xf;
      uStack_58 = 0;
      uStack_68 = 0;
      if (0xf < uStack_70) {
        __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
      }
      uStack_70 = 0xf;
      uStack_78 = 0;
      uStack_88 = 0;
      if (0xf < uStack_30) {
        __3_YAXPEAX_Z(CONCAT71(uStack_47,uStack_48));
      }
      goto code_r0x0001805d518c;
    }
  }
  puVar12 = &uStack_68;
  if (0xf < uStack_50) {
    puVar12 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
  }
  iVar9 = atoi(puVar12);
  if (100000 < iVar9) {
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
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar4 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (iVar3 < 5) {
        puVar12 = &uStack_88;
        if (0xf < uStack_70) {
          puVar12 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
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
        uStack_f8 = 0x24c;
        puStack_f0 = puVar12;
        iStack_e8 = iVar9;
        FUN_18057a4b0(0x180879360,4,&UNK_1807d5740,&UNK_1807d5788);
      }
    }
  }
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  if (0xf < uStack_70) {
    __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
  }
  uStack_70 = 0xf;
  uStack_78 = 0;
  uStack_88 = 0;
  if (0xf < uStack_30) {
    __3_YAXPEAX_Z(CONCAT71(uStack_47,uStack_48));
  }
code_r0x0001805d518c:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_118);
  return;
}

