
undefined4
FUN_1805b0ba0(undefined8 param_1,undefined8 param_2,undefined8 param_3,int param_4,
             undefined4 param_5,longlong *param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  longlong *plVar12;
  undefined4 uVar13;
  undefined4 extraout_XMM0_Da;
  int aiStackX_20 [2];
  longlong in_stack_ffffffffffffff18;
  undefined4 uVar14;
  longlong lStack_d8;
  longlong *plStack_d0;
  undefined8 *puStack_c8;
  undefined8 uStack_c0;
  undefined8 *puStack_b8;
  undefined8 uStack_b0;
  longlong lStack_a8;
  longlong *plStack_a0;
  int *piStack_98;
  undefined8 *apuStack_90 [2];
  longlong *plStack_80;
  longlong *plStack_70;
  undefined1 auStack_68 [8];
  undefined8 uStack_60;
  undefined1 auStack_58 [24];
  
  uStack_60 = 0xfffffffffffffffe;
  puStack_c8 = (undefined8 *)0x0;
  uStack_c0 = 0;
  aiStackX_20[0] = param_4;
  puStack_c8 = (undefined8 *)FUN_1805a1d40();
  puStack_b8 = (undefined8 *)0x0;
  uStack_b0 = 0;
  puStack_b8 = (undefined8 *)FUN_1805a1d40();
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  uVar13 = FUN_1805dd580(0x180879580,&lStack_a8,param_5);
  lVar8 = lStack_a8;
  uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff18 >> 0x20);
  if (lStack_a8 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807ce940,&UNK_1807cf3c8,CONCAT44(uVar14,0x4e8),param_5);
    }
    uVar13 = 0xe0000316;
  }
  else {
    cVar4 = *(char *)((longlong)puStack_c8[1] + 0x19);
    puVar6 = (undefined8 *)puStack_c8[1];
    puVar10 = puStack_c8;
    while (puVar9 = puVar6, cVar4 == '\0') {
      if (*(int *)(puVar9 + 4) < aiStackX_20[0]) {
        puVar6 = (undefined8 *)puVar9[2];
        puVar9 = puVar10;
      }
      else {
        puVar6 = (undefined8 *)*puVar9;
      }
      cVar4 = *(char *)((longlong)puVar6 + 0x19);
      puVar10 = puVar9;
    }
    if ((puVar10 == puStack_c8) || (aiStackX_20[0] < *(int *)(puVar10 + 4))) {
      piStack_98 = aiStackX_20;
      in_stack_ffffffffffffff18 = FUN_1805a2dc0(&puStack_c8,puStack_c8,&piStack_98);
      uVar13 = FUN_1805a2e00(&puStack_c8,apuStack_90,puVar10,in_stack_ffffffffffffff18 + 0x20,
                             in_stack_ffffffffffffff18);
      puVar10 = apuStack_90[0];
    }
    if (plStack_a0 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_a0 + 1) = (int)plStack_a0[1] + 1;
      UNLOCK();
      lVar8 = lStack_a8;
    }
    plVar11 = (longlong *)puVar10[6];
    puVar10[6] = plStack_a0;
    puVar10[5] = lVar8;
    plStack_70 = plVar11;
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar7 = plVar11 + 1;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)*plVar7 == 0) {
        uVar13 = (**(code **)*plVar11)(plVar11);
        LOCK();
        piVar2 = (int *)((longlong)plVar11 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          uVar13 = (**(code **)(*plStack_70 + 8))();
        }
      }
    }
    plVar11 = *(longlong **)*param_6;
    if (plVar11 != (longlong *)*param_6) {
      do {
        plVar7 = (longlong *)*param_7;
        plVar12 = (longlong *)*plVar7;
        if (plVar12 != plVar7) {
          do {
            if (*(int *)((longlong)plVar12 + 0x24) == (int)plVar11[5]) {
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
                uVar13 = FUN_180745c88(&UNK_18075e4e0);
              }
              plVar7 = plRam0000000180879370;
              lVar8 = lRam0000000180879368;
              if (plRam0000000180879370 != (longlong *)0x0) {
                LOCK();
                *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
                UNLOCK();
              }
              if (lVar8 == 0) {
                if (plVar7 == (longlong *)0x0) goto code_r0x0001805b0fc7;
                LOCK();
                plVar12 = plVar7 + 1;
                *(int *)plVar12 = (int)*plVar12 + -1;
                UNLOCK();
                if ((int)*plVar12 != 0) goto code_r0x0001805b0fc7;
                uVar13 = (**(code **)*plVar7)(plVar7);
                LOCK();
                piVar2 = (int *)((longlong)plVar7 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 != 0) goto code_r0x0001805b0fc7;
                lVar8 = *plVar7;
                goto code_r0x0001805b0fc4;
              }
              iVar3 = *(int *)(lVar8 + 0x40);
              if (plVar7 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar7 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)*plVar1 == 0) {
                  uVar13 = (**(code **)*plVar7)(plVar7);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar7 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (*piVar2 == 0) {
                    uVar13 = (**(code **)(*plVar7 + 8))(plVar7);
                  }
                }
              }
              uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff18 >> 0x20);
              if (iVar3 < 4) {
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
                in_stack_ffffffffffffff18 = CONCAT44(uVar14,0x4f8);
                uVar13 = FUN_18057a4b0(0x180879360,3,&UNK_1807cf3f0,&UNK_1807cf3c8,
                                       in_stack_ffffffffffffff18,
                                       *(undefined4 *)((longlong)plVar12 + 0x24));
              }
              goto code_r0x0001805b0fc7;
            }
            plVar12 = (longlong *)*plVar12;
          } while (plVar12 != plVar7);
        }
        if (0x3e6 < (int)plVar11[5] - 10000U) {
          if ((uRam000000018087957c & 1) == 0) {
            uRam000000018087957c = uRam000000018087957c | 1;
            FUN_1805d2e40();
            FUN_180745c88(&UNK_18075ec30);
          }
          FUN_1805d6520(0x180879580,&lStack_d8,(int)plVar11[5]);
          lVar8 = lStack_d8;
          uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff18 >> 0x20);
          if (lStack_d8 == 0) {
            cVar4 = FUN_18057a5b0(4);
            if (cVar4 != '\0') {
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
              FUN_18057a4b0(0x180879360,4,&UNK_1807cd220,&UNK_1807cf3c8,CONCAT44(uVar13,0x50b),
                            (int)plVar11[5]);
            }
            plVar11 = plStack_d0;
            if (plStack_d0 != (longlong *)0x0) {
              LOCK();
              plVar7 = plStack_d0 + 1;
              *(int *)plVar7 = (int)*plVar7 + -1;
              UNLOCK();
              if ((int)*plVar7 == 0) {
                (**(code **)*plStack_d0)(plStack_d0);
                LOCK();
                piVar2 = (int *)((longlong)plVar11 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plStack_d0 + 8))();
                }
              }
            }
            uVar13 = 0xe0000302;
            goto code_r0x0001805b1123;
          }
          plVar7 = (longlong *)FUN_18059f2c0(&puStack_b8,plVar11 + 4);
          if (plStack_d0 != (longlong *)0x0) {
            LOCK();
            *(int *)(plStack_d0 + 1) = (int)plStack_d0[1] + 1;
            UNLOCK();
            lVar8 = lStack_d8;
          }
          plVar12 = (longlong *)plVar7[1];
          plVar7[1] = (longlong)plStack_d0;
          *plVar7 = lVar8;
          uVar13 = extraout_XMM0_Da;
          plStack_80 = plVar12;
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            plVar7 = plVar12 + 1;
            *(int *)plVar7 = (int)*plVar7 + -1;
            UNLOCK();
            if ((int)*plVar7 == 0) {
              uVar13 = (**(code **)*plVar12)(plVar12);
              LOCK();
              piVar2 = (int *)((longlong)plVar12 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                uVar13 = (**(code **)(*plStack_80 + 8))();
              }
            }
          }
          plVar7 = plStack_d0;
          if (plStack_d0 != (longlong *)0x0) {
            LOCK();
            plVar12 = plStack_d0 + 1;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            if ((int)*plVar12 == 0) {
              uVar13 = (**(code **)*plStack_d0)(plStack_d0);
              LOCK();
              piVar2 = (int *)((longlong)plVar7 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                lVar8 = *plStack_d0;
                plVar7 = plStack_d0;
code_r0x0001805b0fc4:
                uVar13 = (**(code **)(lVar8 + 8))(plVar7);
              }
            }
          }
        }
code_r0x0001805b0fc7:
        if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
          plVar7 = (longlong *)plVar11[2];
          if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
            cVar4 = *(char *)(*plVar7 + 0x19);
            plVar11 = plVar7;
            plVar7 = (longlong *)*plVar7;
            while (cVar4 == '\0') {
              cVar4 = *(char *)(*plVar7 + 0x19);
              plVar11 = plVar7;
              plVar7 = (longlong *)*plVar7;
            }
          }
          else {
            cVar4 = *(char *)(plVar11[1] + 0x19);
            plVar12 = (longlong *)plVar11[1];
            plVar7 = plVar11;
            while ((plVar11 = plVar12, cVar4 == '\0' && (plVar7 == (longlong *)plVar11[2]))) {
              cVar4 = *(char *)(plVar11[1] + 0x19);
              plVar12 = (longlong *)plVar11[1];
              plVar7 = plVar11;
            }
          }
        }
      } while (plVar11 != (longlong *)*param_6);
    }
    cVar4 = FUN_180595170(uVar13,param_2);
    if (cVar4 == '\0') {
      uVar13 = FUN_1805b0850(param_1,param_3,&puStack_c8,&puStack_b8);
    }
    else {
      uVar13 = FUN_1805b0410();
    }
  }
code_r0x0001805b1123:
  plVar11 = plStack_a0;
  if (plStack_a0 != (longlong *)0x0) {
    LOCK();
    plVar7 = plStack_a0 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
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
  FUN_18059fb00(&puStack_b8,auStack_68,*puStack_b8,puStack_b8);
  __3_YAXPEAX_Z(puStack_b8);
  FUN_18059fb00(&puStack_c8,auStack_58,*puStack_c8,puStack_c8);
  __3_YAXPEAX_Z(puStack_c8);
  return uVar13;
}

