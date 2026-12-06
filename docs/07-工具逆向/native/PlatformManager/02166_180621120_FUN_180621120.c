
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180621120(undefined8 param_1,longlong param_2,int param_3,longlong *param_4,
                  longlong param_5,longlong param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  char cVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  int iVar8;
  longlong lVar9;
  undefined1 *puVar10;
  longlong lVar11;
  undefined4 uVar12;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_118 [32];
  undefined1 *puStack_f8;
  undefined8 *puStack_f0;
  undefined4 uStack_e8;
  undefined4 uStack_e4;
  undefined4 uStack_e0;
  undefined4 uStack_dc;
  undefined1 auStack_d8 [8];
  longlong *plStack_d0;
  undefined1 auStack_c8 [8];
  longlong *plStack_c0;
  undefined8 uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined8 auStack_70 [3];
  ulonglong uStack_58;
  undefined1 uStack_50;
  undefined8 uStack_4f;
  undefined4 uStack_47;
  undefined2 uStack_43;
  undefined1 uStack_41;
  ulonglong uStack_40;
  
  uStack_b8 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_f8 = (undefined1 *)CONCAT44(puStack_f8._4_4_,0x10fc);
    FUN_18057a4b0(uVar6,2,&UNK_1807d0080,&UNK_1807e0468);
  }
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  uVar12 = FUN_180577de0(&uStack_90,&UNK_1807c90ad,0);
  puVar7 = (undefined8 *)*param_4;
  if (0xf < (ulonglong)puVar7[3]) {
    puVar7 = (undefined8 *)*puVar7;
  }
  lVar11 = -1;
  lVar9 = -1;
  do {
    lVar9 = lVar9 + 1;
  } while (*(char *)((longlong)puVar7 + lVar9) != '\0');
  iVar8 = (int)lVar9 + 1;
  if ((param_2 == 0) || (param_3 <= iVar8)) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_f8 = (undefined1 *)CONCAT44(puStack_f8._4_4_,0x1105);
      FUN_18057a4b0(uVar6,4,&UNK_1807e0438,&UNK_1807e0468);
    }
    iVar8 = -0x1ffffef7;
  }
  else {
    param_2 = iVar8 + param_2;
    if ((uRam0000000180879458 & 1) == 0) {
      uRam0000000180879458 = uRam0000000180879458 | 1;
      uStack_e8 = 0xdabd8f1f;
      uStack_e4 = 0xcc1671b3;
      uStack_e0 = 0x52530baf;
      uStack_dc = 0xdc30d29f;
      uRam0000000180879448 = 0xdabd8f1f;
      uRam000000018087944c = 0xcc1671b3;
      uRam0000000180879450 = 0x52530baf;
      uRam0000000180879454 = 0xdc30d29f;
      uVar12 = FUN_180745c88(&UNK_18075e6c0);
    }
    cVar5 = FUN_1805904d0(uVar12,param_2,(longlong)(param_3 - iVar8));
    if (cVar5 == '\0') {
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      uVar12 = FUN_1805a8000(0x180879460,auStack_c8);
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
      lVar9 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar9 == 0) {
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
      }
      else {
        iVar8 = *(int *)(lVar9 + 0x40);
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
        if (iVar8 < 3) {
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
          puStack_f8 = (undefined1 *)CONCAT44(puStack_f8._4_4_,0x393);
          uVar12 = FUN_18057a4b0(0x180879360,2,&UNK_1807d0080,&UNK_1807d0110);
        }
      }
      if (param_2 == 0) {
        iVar8 = -0x1fffffff;
      }
      else {
        iVar8 = FUN_1805c9270(uVar12,param_2,&uStack_90);
      }
      if (plStack_c0 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_c0 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plStack_c0)(plStack_c0);
          LOCK();
          piVar2 = (int *)((longlong)plStack_c0 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_c0 + 8))(plStack_c0);
          }
        }
      }
    }
    else {
      uVar12 = extraout_XMM0_Da;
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
      lVar9 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar9 == 0) {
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
      }
      else {
        iVar4 = *(int *)(lVar9 + 0x40);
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
          puStack_f8 = (undefined1 *)CONCAT44(puStack_f8._4_4_,0x110d);
          uVar12 = FUN_18057a4b0(0x180879360,2,&UNK_1807e0418,&UNK_1807e0468);
        }
      }
      uStack_98 = 0xf;
      uStack_a0 = 0;
      uStack_b0 = 0;
      uStack_50 = 0;
      uStack_4f = 0;
      uStack_47 = 0;
      uStack_43 = 0;
      uStack_41 = 0;
      if ((uRam0000000180879458 & 1) == 0) {
        uRam0000000180879458 = uRam0000000180879458 | 1;
        uStack_e8 = 0xdabd8f1f;
        uStack_e4 = 0xcc1671b3;
        uStack_e0 = 0x52530baf;
        uStack_dc = 0xdc30d29f;
        uRam0000000180879448 = 0xdabd8f1f;
        uRam000000018087944c = 0xcc1671b3;
        uRam0000000180879450 = 0x52530baf;
        uRam0000000180879454 = 0xdc30d29f;
        uVar12 = FUN_180745c88(&UNK_18075e6c0);
      }
      puStack_f8 = &uStack_b0;
      iVar8 = FUN_1805907b0(uVar12,param_2,(longlong)(param_3 - iVar8),&uStack_50);
      if (iVar8 == 0) {
        if ((uRam0000000180879578 & 1) == 0) {
          uRam0000000180879578 = uRam0000000180879578 | 1;
          FUN_1805a6e80();
          FUN_180745c88(&UNK_18075e9f0);
        }
        uVar12 = FUN_1805a8000(0x180879460,auStack_d8);
        puVar10 = &uStack_b0;
        if (0xf < uStack_98) {
          puVar10 = (undefined1 *)CONCAT71(uStack_af,uStack_b0);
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
          uVar12 = FUN_180745c88(&UNK_18075e4e0);
        }
        plVar3 = plRam0000000180879370;
        lVar9 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar9 == 0) {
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
        }
        else {
          iVar8 = *(int *)(lVar9 + 0x40);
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
          if (iVar8 < 3) {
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
            puStack_f8 = (undefined1 *)CONCAT44(puStack_f8._4_4_,0x393);
            uVar12 = FUN_18057a4b0(0x180879360,2,&UNK_1807d0080,&UNK_1807d0110);
          }
        }
        if (puVar10 == (undefined1 *)0x0) {
          iVar8 = -0x1fffffff;
        }
        else {
          iVar8 = FUN_1805c9270(uVar12,puVar10,&uStack_90);
        }
        if (plStack_d0 != (longlong *)0x0) {
          LOCK();
          plVar3 = plStack_d0 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*plStack_d0)(plStack_d0);
            LOCK();
            piVar2 = (int *)((longlong)plStack_d0 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_d0 + 8))(plStack_d0);
            }
          }
        }
      }
      else {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar6 = FUN_18057a310();
          puStack_f8 = (undefined1 *)CONCAT44(puStack_f8._4_4_,0x1113);
          FUN_18057a4b0(uVar6,4,&UNK_1807e03f8,&UNK_1807e0468);
        }
      }
      if (0xf < uStack_98) {
        __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
      }
    }
  }
  puStack_f0 = (undefined8 *)FUN_1806ab720(auStack_70,&UNK_1807d25b8);
  if (0xf < (ulonglong)puStack_f0[3]) {
    puStack_f0 = (undefined8 *)*puStack_f0;
  }
  puStack_f8 = &uStack_90;
  if (0xf < uStack_78) {
    puStack_f8 = (undefined1 *)CONCAT71(uStack_8f,uStack_90);
  }
  _snprintf(param_5,param_6 + -1,&UNK_1807e0510,iVar8);
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(auStack_70[0]);
  }
  do {
    lVar11 = lVar11 + 1;
  } while (*(char *)(param_5 + lVar11) != '\0');
  *param_7 = lVar11;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_f8 = (undefined1 *)CONCAT44(puStack_f8._4_4_,0x1125);
    FUN_18057a4b0(uVar6,2,&UNK_1807e04e0,&UNK_1807e0468);
  }
  if (0xf < uStack_78) {
    __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_118);
  return;
}

