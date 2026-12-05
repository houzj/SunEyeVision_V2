
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069ce50(undefined8 *param_1,undefined8 param_2,undefined4 param_3,longlong *param_4,
                  undefined4 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined4 *puVar5;
  ulonglong uVar6;
  char cVar7;
  int iVar8;
  uint uVar9;
  undefined4 uVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  ulonglong uVar13;
  longlong *plVar14;
  longlong *plVar15;
  ulonglong uVar16;
  ulonglong uVar17;
  undefined1 auStack_108 [32];
  undefined4 uStack_e8;
  longlong *plStack_e0;
  undefined4 uStack_d8;
  longlong *plStack_c8;
  undefined8 uStack_c0;
  undefined4 uStack_b8;
  longlong *plStack_b0;
  longlong lStack_a8;
  undefined4 *puStack_a0;
  undefined8 *puStack_98;
  undefined8 uStack_90;
  longlong alStack_88 [2];
  ulonglong uStack_78;
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  puStack_a0 = param_5;
  uVar10 = 1;
  uStack_b8 = param_3;
  puStack_98 = param_1;
  if ((ulonglong)(param_4[1] - *param_4 >> 5) < 2) {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar11 = FUN_18057a310();
      uStack_e8 = 0x1a1;
      FUN_18057a4b0(uVar11,4,&UNK_1807e6a28,&UNK_1807ea1b8);
    }
  }
  else {
    uVar17 = 1;
    plStack_c8 = (longlong *)0x0;
    uStack_c0 = 0;
    plStack_c8 = (longlong *)FUN_18058c5d0(param_1,0,0);
    uStack_70 = 0xf;
    uStack_78 = 0;
    alStack_88[0]._0_1_ = 0;
    FUN_180577de0(alStack_88,&UNK_1807c90ad,0);
    do {
      plVar15 = (longlong *)(uVar17 * 0x20 + *param_4);
      if (alStack_88 != plVar15) {
        FUN_180577f30(alStack_88,plVar15,0,0xffffffffffffffff);
      }
      plVar15 = (longlong *)*plStack_c8;
      *plStack_c8 = (longlong)plStack_c8;
      plStack_c8[1] = (longlong)plStack_c8;
      uStack_c0 = 0;
      if (plVar15 != plStack_c8) {
        do {
          plVar14 = (longlong *)*plVar15;
          plVar3 = (longlong *)plVar15[3];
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
          __3_YAXPEAX_Z(plVar15);
          plVar15 = plVar14;
        } while (plVar14 != plStack_c8);
      }
      iVar8 = (**(code **)*param_1)(param_1,uVar10);
      if (iVar8 != 0) {
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          plVar15 = (longlong *)(*param_4 + -0x20 + uVar17 * 0x20);
          if (0xf < (ulonglong)plVar15[3]) {
            plVar15 = (longlong *)*plVar15;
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
          uStack_e8 = 0x1b1;
          plStack_e0 = plVar15;
          FUN_18057a4b0(0x180879360,4,&UNK_1807ea238,&UNK_1807ea1b8);
        }
        goto code_r0x00018069d4bd;
      }
      plVar15 = (longlong *)*plStack_c8;
      if (plVar15 != plStack_c8) {
code_r0x00018069cff0:
        puVar12 = (undefined8 *)
                  (**(code **)(*(longlong *)plVar15[2] + 0x100))((longlong *)plVar15[2],auStack_68);
        uVar6 = uStack_78;
        uVar13 = puVar12[2];
        if (0xf < (ulonglong)puVar12[3]) {
          puVar12 = (undefined8 *)*puVar12;
        }
        plVar14 = alStack_88;
        if (0xf < uStack_70) {
          plVar14 = (longlong *)CONCAT71(alStack_88[0]._1_7_,(undefined1)alStack_88[0]);
        }
        uVar16 = uVar13;
        if (uStack_78 < uVar13) {
          uVar16 = uStack_78;
        }
        if (uVar16 == 0) {
          uVar9 = 0;
        }
        else {
          uVar9 = func_0x00018074660a(plVar14,puVar12);
        }
        if (uVar9 == 0) {
          if (uVar6 < uVar13) {
            uVar9 = 0xffffffff;
          }
          else {
            uVar9 = (uint)(uVar6 != uVar13);
          }
        }
        if (0xf < uStack_50) {
          __3_YAXPEAX_Z(auStack_68[0]);
        }
        if (uVar9 != 0) goto code_r0x00018069d125;
        uVar13 = param_4[1] - *param_4 >> 5;
        if (uVar17 + 1 < uVar13) {
          plStack_b0 = (longlong *)0x0;
          lStack_a8 = 0;
          plStack_b0 = (longlong *)FUN_1805a18b0(uVar13,0);
          (**(code **)(*(longlong *)plVar15[2] + 0x128))((longlong *)plVar15[2],&plStack_b0);
          if (lStack_a8 != 0) {
            uVar10 = (**(code **)(*(longlong *)plVar15[2] + 0x68))();
            uStack_b8 = (**(code **)(*(longlong *)plVar15[2] + 0x58))();
            plVar14 = (longlong *)*plStack_b0;
            *plStack_b0 = (longlong)plStack_b0;
            plStack_b0[1] = (longlong)plStack_b0;
            lStack_a8 = 0;
            if (plVar14 != plStack_b0) {
              do {
                plVar14 = (longlong *)*plVar14;
                __3_YAXPEAX_Z();
              } while (plVar14 != plStack_b0);
            }
            __3_YAXPEAX_Z(plStack_b0);
            goto code_r0x00018069d125;
          }
          cVar7 = FUN_18057a5b0(4);
          if (cVar7 != '\0') {
            plVar14 = alStack_88;
            if (0xf < uStack_70) {
              plVar14 = (longlong *)CONCAT71(alStack_88[0]._1_7_,(undefined1)alStack_88[0]);
            }
            uVar10 = (**(code **)(*(longlong *)plVar15[2] + 0x58))();
            uVar11 = FUN_18057a310();
            uStack_e8 = 0x1c6;
            plStack_e0 = plVar14;
            uStack_d8 = uVar10;
            FUN_18057a4b0(uVar11,4,&UNK_1807ea170,&UNK_1807ea1b8);
          }
          plVar15 = (longlong *)*plStack_b0;
          *plStack_b0 = (longlong)plStack_b0;
          plStack_b0[1] = (longlong)plStack_b0;
          lStack_a8 = 0;
          if (plVar15 != plStack_b0) {
            do {
              plVar15 = (longlong *)*plVar15;
              __3_YAXPEAX_Z();
            } while (plVar15 != plStack_b0);
          }
          __3_YAXPEAX_Z(plStack_b0);
        }
        else {
          uVar10 = (**(code **)(*(longlong *)plVar15[2] + 0x58))();
          puVar5 = puStack_a0;
          *puStack_a0 = uVar10;
          cVar7 = FUN_18057a5b0(2);
          if (cVar7 != '\0') {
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
            plStack_e0 = (longlong *)CONCAT44(plStack_e0._4_4_,*puVar5);
            uStack_e8 = 0x1bd;
            FUN_18057a4b0(0x180879360,2,&UNK_1807ea220,&UNK_1807ea1b8);
          }
        }
        goto code_r0x00018069d4bd;
      }
code_r0x00018069d135:
      uVar17 = uVar17 + 1;
      param_1 = puStack_98;
    } while (uVar17 < (ulonglong)(param_4[1] - *param_4 >> 5));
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
    plVar15 = plRam0000000180879370;
    lVar4 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar14 = plVar15 + 1;
        *(int *)plVar14 = (int)*plVar14 + -1;
        UNLOCK();
        if ((int)*plVar14 == 0) {
          (**(code **)*plVar15)(plVar15);
          LOCK();
          piVar2 = (int *)((longlong)plVar15 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar15 + 8))(plVar15);
          }
        }
      }
    }
    else {
      iVar8 = *(int *)(lVar4 + 0x40);
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar14 = plVar15 + 1;
        *(int *)plVar14 = (int)*plVar14 + -1;
        UNLOCK();
        if ((int)*plVar14 == 0) {
          (**(code **)*plVar15)(plVar15);
          LOCK();
          piVar2 = (int *)((longlong)plVar15 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar15 + 8))(plVar15);
          }
        }
      }
      if (iVar8 < 5) {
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
        uStack_e8 = 0x1d7;
        FUN_18057a4b0(0x180879360,4,&UNK_1807ea150,&UNK_1807ea1b8);
      }
    }
code_r0x00018069d4bd:
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(CONCAT71(alStack_88[0]._1_7_,(undefined1)alStack_88[0]));
    }
    uStack_70 = 0xf;
    uStack_78 = 0;
    alStack_88[0]._0_1_ = 0;
    plVar15 = (longlong *)*plStack_c8;
    *plStack_c8 = (longlong)plStack_c8;
    plStack_c8[1] = (longlong)plStack_c8;
    uStack_c0 = 0;
    if (plVar15 != plStack_c8) {
      do {
        plVar14 = (longlong *)*plVar15;
        plVar3 = (longlong *)plVar15[3];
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
        __3_YAXPEAX_Z(plVar15);
        plVar15 = plVar14;
      } while (plVar14 != plStack_c8);
    }
    __3_YAXPEAX_Z();
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_108);
  return;
code_r0x00018069d125:
  plVar15 = (longlong *)*plVar15;
  if (plVar15 == plStack_c8) goto code_r0x00018069d135;
  goto code_r0x00018069cff0;
}

