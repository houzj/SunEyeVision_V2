
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069aac0(undefined8 param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined4 uStack_c0;
  undefined8 *puStack_b8;
  longlong *plStack_a8;
  longlong *plStack_a0;
  longlong *plStack_98;
  undefined8 uStack_90;
  longlong *plStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 auStack_70 [3];
  ulonglong uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  plStack_88 = (longlong *)0x0;
  uStack_80 = 0;
  plStack_88 = (longlong *)FUN_18058c5d0(param_1,0,0);
  plStack_98 = (longlong *)0x0;
  uStack_90 = 0;
  plStack_98 = (longlong *)FUN_1805a18b0(extraout_XMM0_Da,0,0);
  FUN_18069a3d0(param_1,param_2,&plStack_98);
  plVar3 = plStack_98;
  for (plVar11 = (longlong *)*plStack_98; plVar11 != plVar3; plVar11 = (longlong *)*plVar11) {
    FUN_1806985d0(param_1,&plStack_a8,(int)plVar11[2]);
    plVar4 = plStack_a8;
    if (plStack_a8 != (longlong *)0x0) {
      if ((char)plStack_a8[0x42] == '\0') {
        cVar6 = FUN_18057a5b0(1);
        if (cVar6 != '\0') {
          puStack_b8 = (undefined8 *)(**(code **)(*plStack_a8 + 0x100))(plStack_a8,auStack_70);
          if (0xf < (ulonglong)puStack_b8[3]) {
            puStack_b8 = (undefined8 *)*puStack_b8;
          }
          uVar8 = (**(code **)(*plStack_a8 + 0x58))(plStack_a8);
          uVar9 = FUN_18057a310();
          uStack_c8 = 0x294;
          uStack_c0 = uVar8;
          FUN_18057a4b0(uVar9,1,&UNK_1807dbf60,&UNK_1807ea008);
          if (0xf < uStack_58) {
            __3_YAXPEAX_Z(auStack_70[0]);
          }
        }
        plVar11 = plStack_a0;
        if (plStack_a0 != (longlong *)0x0) {
          LOCK();
          plVar3 = plStack_a0 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*plStack_a0)(plStack_a0);
            LOCK();
            piVar2 = (int *)((longlong)plVar11 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_a0 + 8))();
            }
          }
        }
        goto code_r0x00018069ae4a;
      }
      iVar7 = (**(code **)(*plStack_a8 + 0x68))(plStack_a8);
      if (iVar7 == 0x14) {
        (**(code **)(*plVar4 + 0x150))(plVar4,&plStack_88);
      }
    }
    plVar4 = plStack_a0;
    if (plStack_a0 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_a0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_a0)(plStack_a0);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_a0 + 8))();
        }
      }
    }
  }
  plVar11 = (longlong *)*plStack_88;
  do {
    if (plVar11 == plStack_88) {
code_r0x00018069ae4a:
      plVar11 = (longlong *)*plStack_98;
      *plStack_98 = (longlong)plStack_98;
      plStack_98[1] = (longlong)plStack_98;
      uStack_90 = 0;
      if (plVar11 != plStack_98) {
        do {
          plVar11 = (longlong *)*plVar11;
          __3_YAXPEAX_Z();
        } while (plVar11 != plStack_98);
      }
      __3_YAXPEAX_Z(plStack_98);
      plVar11 = (longlong *)*plStack_88;
      *plStack_88 = (longlong)plStack_88;
      plStack_88[1] = (longlong)plStack_88;
      uStack_80 = 0;
      if (plVar11 != plStack_88) {
        do {
          plVar3 = (longlong *)*plVar11;
          plVar4 = (longlong *)plVar11[3];
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar4 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
          __3_YAXPEAX_Z(plVar11);
          plVar11 = plVar3;
        } while (plVar3 != plStack_88);
      }
      __3_YAXPEAX_Z();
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
      plVar3 = plRam0000000180879370;
      lVar5 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar5 == 0) {
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar11 = plVar3 + 1;
          *(int *)plVar11 = (int)*plVar11 + -1;
          UNLOCK();
          if ((int)*plVar11 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
      }
      else {
        iVar7 = *(int *)(lVar5 + 0x40);
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar3 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)*plVar4 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
        if (iVar7 < 2) {
          plVar11 = (longlong *)plVar11[2];
          puVar10 = (undefined8 *)(**(code **)(*plVar11 + 0x100))(plVar11,auStack_50);
          if (0xf < (ulonglong)puVar10[3]) {
            puVar10 = (undefined8 *)*puVar10;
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
          uStack_c8 = 0x2a4;
          puStack_b8 = puVar10;
          FUN_18057a4b0(0x180879360,1,&UNK_1807e9fe0,&UNK_1807ea008);
          if (0xf < uStack_38) {
            __3_YAXPEAX_Z(auStack_50[0]);
          }
        }
      }
      goto code_r0x00018069ae4a;
    }
    plVar11 = (longlong *)*plVar11;
  } while( true );
}

