
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b11a0(undefined8 param_1,char *param_2,longlong param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined1 auStack_e8 [32];
  undefined8 uStack_c8;
  undefined8 *puStack_c0;
  undefined8 *puStack_b8;
  undefined8 uStack_b0;
  undefined8 *puStack_a8;
  undefined8 *puStack_a0;
  undefined8 uStack_98;
  longlong *plStack_90;
  longlong *plStack_88;
  int iStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_78 = param_4;
  if (param_3 != 0) {
    puStack_a8 = (undefined8 *)0x0;
    puStack_a0 = (undefined8 *)0x0;
    lVar12 = 0;
    uStack_98 = 0;
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    if (*param_2 != '\0') {
      lVar12 = -1;
      do {
        lVar12 = lVar12 + 1;
      } while (param_2[lVar12] != '\0');
    }
    FUN_180577de0(&uStack_68,param_2,lVar12);
    iVar5 = FUN_18058cf50(&uStack_68,&UNK_1807cc60c,&puStack_a8);
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
    }
    puVar11 = puStack_a0;
    puVar10 = puStack_a8;
    if ((iVar5 == 0) && (1 < (ulonglong)((longlong)puStack_a0 - (longlong)puStack_a8 >> 5))) {
      puVar8 = puStack_a8;
      if (0xf < (ulonglong)puStack_a8[3]) {
        puVar8 = (undefined8 *)*puStack_a8;
      }
      uVar6 = atoi(puVar8);
      plStack_90 = (longlong *)0x0;
      plStack_88 = (longlong *)0x0;
      iVar5 = FUN_1806b0ec0(0,uVar6,&plStack_90);
      if (iVar5 == 0) {
        puVar8 = puVar10 + 4;
        puStack_c0 = (undefined8 *)((ulonglong)puStack_c0 & 0xffffffffffffff00);
        uStack_c8 = uStack_78;
        iStack_80 = (**(code **)(*plStack_90 + 8))(plStack_90,uVar6,puVar8,param_3);
        if (iStack_80 == 0) {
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
          lVar12 = lRam0000000180879368;
          puVar9 = puVar10;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
            puVar9 = puStack_a8;
            puVar11 = puStack_a0;
          }
          if (lVar12 == 0) {
            if (plVar3 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar3 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              puVar9 = puStack_a8;
              puVar11 = puStack_a0;
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar3)(plVar3);
                LOCK();
                piVar2 = (int *)((longlong)plVar3 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                puVar9 = puStack_a8;
                puVar11 = puStack_a0;
                if (*piVar2 == 0) {
                  (**(code **)(*plVar3 + 8))(plVar3);
                  puVar9 = puStack_a8;
                  puVar11 = puStack_a0;
                }
              }
            }
          }
          else {
            iVar5 = *(int *)(lVar12 + 0x40);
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
            puVar9 = puStack_a8;
            puVar11 = puStack_a0;
            if (iVar5 < 3) {
              if (0xf < (ulonglong)puVar10[7]) {
                puVar8 = (undefined8 *)*puVar8;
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
              uStack_b0 = uStack_78;
              puStack_c0 = (undefined8 *)CONCAT44(puStack_c0._4_4_,uVar6);
              uStack_c8 = CONCAT44(uStack_c8._4_4_,0xbd);
              puStack_b8 = puVar8;
              FUN_18057a4b0(0x180879360,2,&UNK_1807ece70,&UNK_1807ece50);
              puVar9 = puStack_a8;
              puVar11 = puStack_a0;
            }
          }
          plVar3 = plStack_88;
          puVar10 = puVar9;
          if (plStack_88 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_88 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            puVar9 = puStack_a8;
            puVar11 = puStack_a0;
            puVar10 = puStack_a8;
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_88)(plStack_88);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar9 = puStack_a8;
              puVar11 = puStack_a0;
              puVar10 = puStack_a8;
              if (*piVar2 == 0) {
                (**(code **)(*plStack_88 + 8))();
                puVar9 = puStack_a8;
                puVar11 = puStack_a0;
                puVar10 = puStack_a8;
              }
            }
          }
          for (; puVar9 != puVar11; puVar9 = puVar9 + 4) {
            if (0xf < (ulonglong)puVar9[3]) {
              __3_YAXPEAX_Z(*puVar9);
            }
            puVar9[3] = 0xf;
            puVar9[2] = 0;
            *(undefined1 *)puVar9 = 0;
          }
          __3_YAXPEAX_Z(puVar10);
        }
        else {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            if (0xf < (ulonglong)puVar10[7]) {
              puVar8 = (undefined8 *)*puVar8;
            }
            uVar7 = FUN_18057a310();
            uStack_c8 = CONCAT44(uStack_c8._4_4_,0xba);
            puStack_c0 = puVar8;
            FUN_18057a4b0(uVar7,4,&UNK_1807ece98,&UNK_1807ece50);
          }
          plVar3 = plStack_88;
          puVar8 = puVar10;
          if (plStack_88 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_88 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            puVar10 = puStack_a8;
            puVar11 = puStack_a0;
            puVar8 = puStack_a8;
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_88)(plStack_88);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar10 = puStack_a8;
              puVar11 = puStack_a0;
              puVar8 = puStack_a8;
              if (*piVar2 == 0) {
                (**(code **)(*plStack_88 + 8))();
                puVar10 = puStack_a8;
                puVar11 = puStack_a0;
                puVar8 = puStack_a8;
              }
            }
          }
          for (; puVar10 != puVar11; puVar10 = puVar10 + 4) {
            if (0xf < (ulonglong)puVar10[3]) {
              __3_YAXPEAX_Z(*puVar10);
            }
            puVar10[3] = 0xf;
            puVar10[2] = 0;
            *(undefined1 *)puVar10 = 0;
          }
          __3_YAXPEAX_Z(puVar8);
        }
        goto code_r0x0001806b16d4;
      }
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        puVar8 = puVar10 + 4;
        if (0xf < (ulonglong)puVar10[7]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        uVar7 = FUN_18057a310();
        uStack_c8 = CONCAT44(uStack_c8._4_4_,0xb3);
        puStack_c0 = puVar8;
        FUN_18057a4b0(uVar7,4,&UNK_1807ecec0,&UNK_1807ece50);
      }
      plVar3 = plStack_88;
      puVar8 = puVar10;
      if (plStack_88 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_88 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar8 = puStack_a8;
        puVar11 = puStack_a0;
        puVar10 = puStack_a8;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_88)(plStack_88);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar8 = puStack_a8;
          puVar11 = puStack_a0;
          puVar10 = puStack_a8;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_88 + 8))();
            puVar8 = puStack_a8;
            puVar11 = puStack_a0;
            puVar10 = puStack_a8;
          }
        }
      }
      for (; puVar8 != puVar11; puVar8 = puVar8 + 4) {
        if (0xf < (ulonglong)puVar8[3]) {
          __3_YAXPEAX_Z(*puVar8);
        }
        puVar8[3] = 0xf;
        puVar8[2] = 0;
        *(undefined1 *)puVar8 = 0;
      }
    }
    else {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar7 = FUN_18057a310();
        uStack_c8 = CONCAT44(uStack_c8._4_4_,0xa9);
        FUN_18057a4b0(uVar7,4,&UNK_1807ecef0,&UNK_1807ece50);
      }
      puVar8 = puVar10;
      if (puVar10 == (undefined8 *)0x0) goto code_r0x0001806b16d4;
      for (; puVar8 != puVar11; puVar8 = puVar8 + 4) {
        if (0xf < (ulonglong)puVar8[3]) {
          __3_YAXPEAX_Z(*puVar8);
        }
        puVar8[3] = 0xf;
        puVar8[2] = 0;
        *(undefined1 *)puVar8 = 0;
      }
    }
    __3_YAXPEAX_Z(puVar10);
  }
code_r0x0001806b16d4:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

