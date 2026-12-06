
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180623800(undefined8 param_1,longlong param_2,int param_3,longlong param_4,longlong param_5
                  ,longlong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined4 uVar12;
  undefined1 auStack_f8 [32];
  undefined4 uStack_d8;
  longlong lStack_d0;
  undefined8 *puStack_c8;
  undefined8 *puStack_c0;
  undefined8 uStack_b8;
  undefined1 auStack_b0 [8];
  longlong *plStack_a8;
  undefined8 uStack_a0;
  undefined4 uStack_98;
  undefined4 uStack_94;
  undefined8 auStack_90 [2];
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined8 auStack_70 [2];
  undefined8 uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_48;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_d8 = 0x1248;
    lStack_d0 = param_2;
    FUN_18057a4b0(uVar8,2,&UNK_1807e08d0,&UNK_1807e0900);
  }
  puStack_c8 = (undefined8 *)0x0;
  puStack_c0 = (undefined8 *)0x0;
  uStack_b8 = 0;
  iVar7 = FUN_18058ce70(param_2 + 5,param_3 + -5,&UNK_1807cc60c,&puStack_c8);
  puVar11 = puStack_c8;
  lVar10 = -1;
  if ((iVar7 == 0) && (((longlong)puStack_c0 - (longlong)puStack_c8 & 0xffffffffffffffe0U) == 0x80))
  {
    uStack_78 = 0xf;
    uStack_80 = 0;
    auStack_90[0]._0_1_ = 0;
    uStack_58 = 0xf;
    uStack_60 = 0;
    auStack_70[0]._0_1_ = 0;
    uStack_98 = 0;
    uStack_94 = 1;
    FUN_180577de0(auStack_90,&UNK_1807c90ad,0);
    FUN_180577de0(auStack_70,&UNK_1807c90ad,0);
    puVar9 = puVar11;
    if (0xf < (ulonglong)puVar11[3]) {
      puVar9 = (undefined8 *)*puVar11;
    }
    uStack_98 = atoi(puVar9);
    if (auStack_90 != puVar11 + 4) {
      FUN_180577f30(auStack_90,puVar11 + 4,0,0xffffffffffffffff);
    }
    if (auStack_70 != puVar11 + 8) {
      FUN_180577f30(auStack_70,puVar11 + 8,0,0xffffffffffffffff);
    }
    puVar9 = puVar11 + 0xc;
    if (0xf < (ulonglong)puVar11[0xf]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uStack_94 = atoi(puVar9);
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    uVar12 = FUN_1805a8000(0x180879460,auStack_b0);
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
      uVar12 = FUN_180745c88(&UNK_18075e4e0);
    }
    plVar3 = plRam0000000180879370;
    lVar5 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      puVar11 = puStack_c8;
    }
    if (lVar5 == 0) {
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar11 = puStack_c8;
        if ((int)*plVar1 == 0) {
          uVar12 = (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar11 = puStack_c8;
          if (*piVar2 == 0) {
            uVar12 = (**(code **)(*plVar3 + 8))(plVar3);
            puVar11 = puStack_c8;
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar5 + 0x40);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          uVar12 = (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            uVar12 = (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      puVar11 = puStack_c8;
      if (iVar7 < 3) {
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
        uStack_d8 = 0x3aa;
        uVar12 = FUN_18057a4b0(0x180879360,2,&UNK_1807d01a0,&UNK_1807d00b0);
        puVar11 = puStack_c8;
      }
    }
    iVar7 = FUN_1805c96f0(uVar12,&uStack_98);
    if (iVar7 != 0) {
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
        puVar11 = puStack_c8;
      }
      if (lVar5 == 0) {
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          puVar11 = puStack_c8;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            puVar11 = puStack_c8;
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
              puVar11 = puStack_c8;
            }
          }
        }
      }
      else {
        iVar4 = *(int *)(lVar5 + 0x40);
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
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
        puVar11 = puStack_c8;
        if (iVar4 < 5) {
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
          uStack_d8 = 0x3b1;
          FUN_18057a4b0(0x180879360,4,&UNK_1807d01c8,&UNK_1807d00b0);
          puVar11 = puStack_c8;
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
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar3 = plRam0000000180879370;
    lVar5 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      puVar11 = puStack_c8;
    }
    if (lVar5 == 0) {
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar11 = puStack_c8;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar11 = puStack_c8;
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
            puVar11 = puStack_c8;
          }
        }
      }
    }
    else {
      iVar4 = *(int *)(lVar5 + 0x40);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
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
      puVar11 = puStack_c8;
      if (iVar4 < 3) {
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
        uStack_d8 = 0x3b6;
        FUN_18057a4b0(0x180879360,2,&UNK_1807d0148,&UNK_1807d00b0);
        puVar11 = puStack_c8;
      }
    }
    if (plStack_a8 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_a8 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      puVar11 = puStack_c8;
      if ((int)*plVar3 == 0) {
        (**(code **)*plStack_a8)(plStack_a8);
        LOCK();
        piVar2 = (int *)((longlong)plStack_a8 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        puVar11 = puStack_c8;
        if (*piVar2 == 0) {
          (**(code **)(*plStack_a8 + 8))(plStack_a8);
          puVar11 = puStack_c8;
        }
      }
    }
    if (iVar7 != 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18057a310();
        uStack_d8 = 0x1269;
        FUN_18057a4b0(uVar8,4,&UNK_1807d01c8,&UNK_1807e0900);
      }
      if (0xf < uStack_58) {
        __3_YAXPEAX_Z(CONCAT71(auStack_70[0]._1_7_,(undefined1)auStack_70[0]));
      }
      uStack_58 = 0xf;
      uStack_60 = 0;
      auStack_70[0]._0_1_ = 0;
      if (0xf < uStack_78) {
        __3_YAXPEAX_Z(CONCAT71(auStack_90[0]._1_7_,(undefined1)auStack_90[0]));
      }
      uStack_78 = 0xf;
      uStack_80 = 0;
      auStack_90[0]._0_1_ = 0;
      puVar9 = puVar11;
      if (puVar11 != puStack_c0) {
        do {
          if (0xf < (ulonglong)puVar9[3]) {
            __3_YAXPEAX_Z(*puVar9);
          }
          puVar9[3] = 0xf;
          puVar9[2] = 0;
          *(undefined1 *)puVar9 = 0;
          puVar9 = puVar9 + 4;
        } while (puVar9 != puStack_c0);
      }
code_r0x000180623fb9:
      __3_YAXPEAX_Z(puVar11);
      goto code_r0x000180623fc2;
    }
    if (0xf < uStack_58) {
      __3_YAXPEAX_Z(CONCAT71(auStack_70[0]._1_7_,(undefined1)auStack_70[0]));
    }
    uStack_58 = 0xf;
    uStack_60 = 0;
    auStack_70[0]._0_1_ = 0;
    if (0xf < uStack_78) {
      __3_YAXPEAX_Z(CONCAT71(auStack_90[0]._1_7_,(undefined1)auStack_90[0]));
    }
    uStack_78 = 0xf;
    uStack_80 = 0;
    auStack_90[0]._0_1_ = 0;
    puVar9 = puVar11;
    if (puVar11 != puStack_c0) {
      do {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
        puVar9 = puVar9 + 4;
      } while (puVar9 != puStack_c0);
    }
    __3_YAXPEAX_Z(puVar11);
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_d8 = 0x1254;
      FUN_18057a4b0(uVar8,4,&UNK_1807e09e0,&UNK_1807e0900);
    }
    if (puVar11 != (undefined8 *)0x0) {
      puVar9 = puVar11;
      if (puVar11 != puStack_c0) {
        do {
          if (0xf < (ulonglong)puVar9[3]) {
            __3_YAXPEAX_Z(*puVar9);
          }
          puVar9[3] = 0xf;
          puVar9[2] = 0;
          *(undefined1 *)puVar9 = 0;
          puVar9 = puVar9 + 4;
        } while (puVar9 != puStack_c0);
      }
      goto code_r0x000180623fb9;
    }
code_r0x000180623fc2:
    if (iVar7 != 0) {
      _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar7);
      goto code_r0x000180624000;
    }
  }
  _snprintf(param_4,param_5 + -1,&UNK_1807d7774);
code_r0x000180624000:
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_4 + lVar10) != '\0');
  *param_6 = lVar10;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_d8 = 0x1271;
    FUN_18057a4b0(uVar8,2,&UNK_1807d0148,&UNK_1807e0900);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_f8);
  return;
}

