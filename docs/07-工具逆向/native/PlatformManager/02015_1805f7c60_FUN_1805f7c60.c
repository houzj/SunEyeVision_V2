
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f7c60(undefined8 param_1,undefined4 param_2)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  longlong *plVar11;
  undefined4 uVar12;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined4 uStack_c0;
  undefined8 *puStack_b8;
  longlong *plStack_a8;
  undefined8 uStack_a0;
  longlong *plStack_98;
  undefined8 uStack_90;
  longlong *plStack_88;
  longlong *plStack_80;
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
  uVar12 = FUN_1805d8420(param_1,param_2,&plStack_a8);
  plStack_98 = (longlong *)0x0;
  uStack_90 = 0;
  plStack_98 = (longlong *)FUN_18058c5d0(uVar12,0,0);
  FUN_1805dd580(param_1,&plStack_88,param_2);
  plVar11 = plStack_a8;
  if (plStack_88 == (longlong *)0x0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_c8 = 0x261a;
      uStack_c0 = param_2;
      FUN_18057a4b0(uVar8,4,&UNK_1807dc070,&UNK_1807dc098);
    }
  }
  else {
    (**(code **)(*plStack_88 + 0x150))(plStack_88,&plStack_98);
    for (plVar10 = (longlong *)*plVar11; plVar10 != plVar11; plVar10 = (longlong *)*plVar10) {
      if ((char)((longlong *)plVar10[2])[0x42] == '\0') {
        cVar6 = FUN_18057a5b0(1);
        if (cVar6 != '\0') {
          plVar10 = (longlong *)plVar10[2];
          puStack_b8 = (undefined8 *)(**(code **)(*plVar10 + 0x100))(plVar10,auStack_70);
          if (0xf < (ulonglong)puStack_b8[3]) {
            puStack_b8 = (undefined8 *)*puStack_b8;
          }
          uVar12 = (**(code **)(*plVar10 + 0x58))(plVar10);
          uVar8 = FUN_18057a310();
          uStack_c8 = 0x2624;
          uStack_c0 = uVar12;
          FUN_18057a4b0(uVar8,1,&UNK_1807dbf60,&UNK_1807dc098);
          if (0xf < uStack_58) {
            __3_YAXPEAX_Z(auStack_70[0]);
          }
        }
        goto code_r0x0001805f7fe6;
      }
      iVar7 = (**(code **)(*(longlong *)plVar10[2] + 0x68))();
      if (iVar7 == 0x14) {
        (**(code **)(*(longlong *)plVar10[2] + 0x150))((longlong *)plVar10[2],&plStack_98);
      }
    }
    for (plVar10 = (longlong *)*plStack_98; plVar10 != plStack_98; plVar10 = (longlong *)*plVar10) {
      if (*(char *)(plVar10[2] + 0x210) == '\0') {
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
          plVar11 = plStack_a8;
        }
        if (lVar5 == 0) {
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar10 = plVar3 + 1;
            *(int *)plVar10 = (int)*plVar10 + -1;
            UNLOCK();
            plVar11 = plStack_a8;
            if ((int)*plVar10 == 0) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar1 = (int *)((longlong)plVar3 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar11 = plStack_a8;
              if (*piVar1 == 0) {
                (**(code **)(*plVar3 + 8))(plVar3);
                plVar11 = plStack_a8;
              }
            }
          }
        }
        else {
          iVar7 = *(int *)(lVar5 + 0x40);
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar3 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar1 = (int *)((longlong)plVar3 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar3 + 8))(plVar3);
              }
            }
          }
          plVar11 = plStack_a8;
          if (iVar7 < 2) {
            plVar11 = (longlong *)plVar10[2];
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
            uStack_c8 = 0x2633;
            puStack_b8 = puVar9;
            FUN_18057a4b0(0x180879360,1,&UNK_1807dbf60,&UNK_1807dc098);
            plVar11 = plStack_a8;
            if (0xf < uStack_38) {
              __3_YAXPEAX_Z(auStack_50[0]);
              plVar11 = plStack_a8;
            }
          }
        }
        break;
      }
    }
  }
code_r0x0001805f7fe6:
  plVar10 = plStack_80;
  if (plStack_80 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_80 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    plVar11 = plStack_a8;
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_80)(plStack_80);
      LOCK();
      piVar1 = (int *)((longlong)plVar10 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      plVar11 = plStack_a8;
      if (*piVar1 == 0) {
        (**(code **)(*plStack_80 + 8))();
        plVar11 = plStack_a8;
      }
    }
  }
  plVar10 = (longlong *)*plStack_98;
  *plStack_98 = (longlong)plStack_98;
  plStack_98[1] = (longlong)plStack_98;
  uStack_90 = 0;
  if (plVar10 != plStack_98) {
    do {
      plVar3 = (longlong *)*plVar10;
      plVar11 = (longlong *)plVar10[3];
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar11 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar1 = (int *)((longlong)plVar11 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
      __3_YAXPEAX_Z(plVar10);
      plVar10 = plVar3;
      plVar11 = plStack_a8;
    } while (plVar3 != plStack_98);
  }
  __3_YAXPEAX_Z();
  plVar10 = (longlong *)*plVar11;
  *plVar11 = (longlong)plVar11;
  plVar11[1] = (longlong)plVar11;
  if (plVar10 != plVar11) {
    do {
      plVar3 = (longlong *)*plVar10;
      plVar4 = (longlong *)plVar10[3];
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar4 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar11 = plStack_a8;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar11 = plStack_a8;
          if (*piVar1 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            plVar11 = plStack_a8;
          }
        }
      }
      __3_YAXPEAX_Z(plVar10);
      plVar10 = plVar3;
    } while (plVar3 != plVar11);
  }
  __3_YAXPEAX_Z(plVar11);
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_e8);
  return;
}

