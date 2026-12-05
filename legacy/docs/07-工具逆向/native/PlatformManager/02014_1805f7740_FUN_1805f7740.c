
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f7740(longlong param_1)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  char cVar7;
  int iVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  longlong *plVar12;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar13;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined4 uStack_c0;
  undefined8 *puStack_b8;
  longlong *plStack_a8;
  undefined8 uStack_a0;
  longlong *plStack_98;
  undefined8 uStack_90;
  undefined8 *puStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 auStack_70 [3];
  ulonglong uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_a0 = 0;
  plStack_a8 = (longlong *)FUN_18058c5d0(param_1,0,0);
  plStack_98 = (longlong *)0x0;
  uStack_90 = 0;
  plStack_98 = (longlong *)FUN_18058c5d0(extraout_XMM0_Da,0,0);
  uVar13 = FUN_180699da0(param_1 + 0x7d490,&plStack_a8);
  plVar12 = plStack_a8;
  for (plVar11 = (longlong *)*plStack_a8; plVar11 != plVar12; plVar11 = (longlong *)*plVar11) {
    if ((char)((longlong *)plVar11[2])[0x42] == '\0') {
      cVar7 = FUN_18057a5b0(1);
      if (cVar7 != '\0') {
        plVar11 = (longlong *)plVar11[2];
        puVar9 = (undefined8 *)(**(code **)(*plVar11 + 0x100))(plVar11,auStack_70);
        if (0xf < (ulonglong)puVar9[3]) {
          puVar9 = (undefined8 *)*puVar9;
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
        uStack_c0 = (**(code **)(*plVar11 + 0x58))(plVar11);
        uStack_c8 = 0x25f0;
        puStack_b8 = puVar9;
        FUN_18057a4b0(0x180879360,1,&UNK_1807dbf60,&UNK_1807dbf88);
        if (0xf < uStack_58) {
          __3_YAXPEAX_Z(auStack_70[0]);
        }
      }
      goto code_r0x0001805f7b5c;
    }
    iVar8 = (**(code **)(*(longlong *)plVar11[2] + 0x68))();
    uVar13 = extraout_XMM0_Da_00;
    if (iVar8 == 0x14) {
      uVar13 = (**(code **)(*(longlong *)plVar11[2] + 0x150))((longlong *)plVar11[2],&plStack_98);
    }
  }
  uStack_80 = 0;
  puStack_88 = (undefined8 *)FUN_18058c5d0(uVar13,0,0);
  FUN_1805dd720(param_1,&puStack_88);
  puVar10 = puStack_88;
  for (puVar9 = (undefined8 *)*puStack_88; puVar9 != puVar10; puVar9 = (undefined8 *)*puVar9) {
    (**(code **)(*(longlong *)puVar9[2] + 0x150))((longlong *)puVar9[2],&plStack_98);
  }
  plVar11 = (longlong *)*plStack_98;
  do {
    if (plVar11 == plStack_98) {
code_r0x0001805f7aff:
      puVar9 = (undefined8 *)*puVar10;
      *puVar10 = puVar10;
      puVar10[1] = puVar10;
      if (puVar9 != puVar10) {
        do {
          puVar3 = (undefined8 *)*puVar9;
          plVar11 = (longlong *)puVar9[3];
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar12 = plVar11 + 1;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            puVar10 = puStack_88;
            if ((int)*plVar12 == 0) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar1 = (int *)((longlong)plVar11 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              puVar10 = puStack_88;
              if (*piVar1 == 0) {
                (**(code **)(*plVar11 + 8))(plVar11);
                puVar10 = puStack_88;
              }
            }
          }
          __3_YAXPEAX_Z(puVar9);
          plVar12 = plStack_a8;
          puVar9 = puVar3;
        } while (puVar3 != puVar10);
      }
      __3_YAXPEAX_Z(puVar10);
code_r0x0001805f7b5c:
      plVar11 = (longlong *)*plStack_98;
      *plStack_98 = (longlong)plStack_98;
      plStack_98[1] = (longlong)plStack_98;
      uStack_90 = 0;
      if (plVar11 != plStack_98) {
        do {
          plVar4 = (longlong *)*plVar11;
          plVar12 = (longlong *)plVar11[3];
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            plVar5 = plVar12 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*plVar12)(plVar12);
              LOCK();
              piVar1 = (int *)((longlong)plVar12 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar12 + 8))(plVar12);
              }
            }
          }
          __3_YAXPEAX_Z(plVar11);
          plVar11 = plVar4;
          plVar12 = plStack_a8;
        } while (plVar4 != plStack_98);
      }
      __3_YAXPEAX_Z();
      plVar11 = (longlong *)*plVar12;
      *plVar12 = (longlong)plVar12;
      plVar12[1] = (longlong)plVar12;
      if (plVar11 != plVar12) {
        do {
          plVar4 = (longlong *)*plVar11;
          plVar5 = (longlong *)plVar11[3];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar5 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar12 = plStack_a8;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar12 = plStack_a8;
              if (*piVar1 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
                plVar12 = plStack_a8;
              }
            }
          }
          __3_YAXPEAX_Z(plVar11);
          plVar11 = plVar4;
        } while (plVar4 != plVar12);
      }
      __3_YAXPEAX_Z(plVar12);
      FUN_180745b60(uStack_30 ^ (ulonglong)auStack_e8);
      return;
    }
    if (*(char *)(plVar11[2] + 0x210) == '\0') {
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
      plVar4 = plRam0000000180879370;
      lVar6 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
        puVar10 = puStack_88;
        plVar12 = plStack_a8;
      }
      if (lVar6 == 0) {
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar11 = plVar4 + 1;
          *(int *)plVar11 = (int)*plVar11 + -1;
          UNLOCK();
          puVar10 = puStack_88;
          plVar12 = plStack_a8;
          if ((int)*plVar11 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            puVar10 = puStack_88;
            plVar12 = plStack_a8;
            if (*piVar1 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
              puVar10 = puStack_88;
              plVar12 = plStack_a8;
            }
          }
        }
      }
      else {
        iVar8 = *(int *)(lVar6 + 0x40);
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar12 = plVar4 + 1;
          *(int *)plVar12 = (int)*plVar12 + -1;
          UNLOCK();
          if ((int)*plVar12 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
            }
          }
        }
        puVar10 = puStack_88;
        plVar12 = plStack_a8;
        if (iVar8 < 2) {
          plVar11 = (longlong *)plVar11[2];
          puVar9 = (undefined8 *)(**(code **)(*plVar11 + 0x100))(plVar11,auStack_50);
          if (0xf < (ulonglong)puVar9[3]) {
            puVar9 = (undefined8 *)*puVar9;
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
          uStack_c0 = (**(code **)(*plVar11 + 0x58))(plVar11);
          uStack_c8 = 0x2607;
          puStack_b8 = puVar9;
          FUN_18057a4b0(0x180879360,1,&UNK_1807dbf60,&UNK_1807dbf88);
          puVar10 = puStack_88;
          plVar12 = plStack_a8;
          if (0xf < uStack_38) {
            __3_YAXPEAX_Z(auStack_50[0]);
            puVar10 = puStack_88;
            plVar12 = plStack_a8;
          }
        }
      }
      goto code_r0x0001805f7aff;
    }
    plVar11 = (longlong *)*plVar11;
  } while( true );
}

