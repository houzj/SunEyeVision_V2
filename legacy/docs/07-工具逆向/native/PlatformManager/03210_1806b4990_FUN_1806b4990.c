
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b4990(undefined8 param_1,char *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong lVar11;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  undefined8 *puStack_a0;
  undefined8 *puStack_98;
  undefined8 uStack_88;
  longlong *plStack_80;
  undefined8 *puStack_78;
  undefined8 *puStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  if (param_2 != (char *)0x0) {
    puStack_78 = (undefined8 *)0x0;
    puStack_70 = (undefined8 *)0x0;
    lVar11 = 0;
    uStack_68 = 0;
    uStack_40 = 0xf;
    uStack_48 = 0;
    uStack_58 = 0;
    if (*param_2 != '\0') {
      lVar11 = -1;
      do {
        lVar11 = lVar11 + 1;
      } while (param_2[lVar11] != '\0');
    }
    FUN_180577de0(&uStack_58,param_2,lVar11);
    FUN_18058cf50(&uStack_58,&UNK_1807cc60c,&puStack_78);
    if (0xf < uStack_40) {
      __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
    }
    puVar9 = puStack_70;
    puVar10 = puStack_78;
    if ((ulonglong)((longlong)puStack_70 - (longlong)puStack_78 >> 5) < 2) {
      puVar8 = puStack_78;
      if (puStack_78 == (undefined8 *)0x0) goto code_r0x0001806b4d6b;
      for (; puVar8 != puVar9; puVar8 = puVar8 + 4) {
        if (0xf < (ulonglong)puVar8[3]) {
          __3_YAXPEAX_Z(*puVar8);
        }
        puVar8[3] = 0xf;
        puVar8[2] = 0;
        *(undefined1 *)puVar8 = 0;
      }
    }
    else {
      puVar8 = puStack_78;
      if (0xf < (ulonglong)puStack_78[3]) {
        puVar8 = (undefined8 *)*puStack_78;
      }
      uVar5 = atoi(puVar8);
      uStack_88 = 0;
      plStack_80 = (longlong *)0x0;
      iVar6 = FUN_1806b0ec0(0,uVar5,&uStack_88);
      if (iVar6 == 0) {
        puVar8 = puVar10 + 4;
        cVar4 = FUN_1806b83c0(uStack_88,puVar8);
        if (cVar4 == '\0') {
          cVar4 = FUN_18057a5b0(2);
          if (cVar4 != '\0') {
            if (0xf < (ulonglong)puVar10[7]) {
              puVar8 = (undefined8 *)*puVar8;
            }
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              uRam0000000180879368 = 0;
              uRam0000000180879370 = 0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            puStack_a0 = (undefined8 *)CONCAT44(puStack_a0._4_4_,uVar5);
            uStack_a8 = 0x402;
            puStack_98 = puVar8;
            FUN_18057a4b0(0x180879360,2,&UNK_1807ed578,&UNK_1807ed438);
          }
        }
        else {
          cVar4 = FUN_18057a5b0(0);
          if (cVar4 != '\0') {
            if (0xf < (ulonglong)puVar10[7]) {
              puVar8 = (undefined8 *)*puVar8;
            }
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              uRam0000000180879368 = 0;
              uRam0000000180879370 = 0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            puStack_a0 = (undefined8 *)CONCAT44(puStack_a0._4_4_,uVar5);
            uStack_a8 = 0x3fe;
            puStack_98 = puVar8;
            FUN_18057a4b0(0x180879360,0,&UNK_1807ed5a8,&UNK_1807ed438);
          }
        }
        plVar3 = plStack_80;
        puVar8 = puVar10;
        if (plStack_80 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_80 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          puVar8 = puStack_78;
          puVar10 = puStack_78;
          puVar9 = puStack_70;
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_80)(plStack_80);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            puVar8 = puStack_78;
            puVar10 = puStack_78;
            puVar9 = puStack_70;
            if (*piVar2 == 0) {
              (**(code **)(*plStack_80 + 8))();
              puVar8 = puStack_78;
              puVar10 = puStack_78;
              puVar9 = puStack_70;
            }
          }
        }
        for (; puVar8 != puVar9; puVar8 = puVar8 + 4) {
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
          puVar8 = puVar10 + 4;
          if (0xf < (ulonglong)puVar10[7]) {
            puVar8 = (undefined8 *)*puVar8;
          }
          uVar7 = FUN_18057a310();
          uStack_a8 = 0x3f7;
          puStack_a0 = puVar8;
          FUN_18057a4b0(uVar7,4,&UNK_1807ecec0,&UNK_1807ed438);
        }
        plVar3 = plStack_80;
        puVar8 = puVar10;
        if (plStack_80 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_80 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          puVar8 = puStack_78;
          puVar10 = puStack_78;
          puVar9 = puStack_70;
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_80)(plStack_80);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            puVar8 = puStack_78;
            puVar10 = puStack_78;
            puVar9 = puStack_70;
            if (*piVar2 == 0) {
              (**(code **)(*plStack_80 + 8))();
              puVar8 = puStack_78;
              puVar10 = puStack_78;
              puVar9 = puStack_70;
            }
          }
        }
        for (; puVar8 != puVar9; puVar8 = puVar8 + 4) {
          if (0xf < (ulonglong)puVar8[3]) {
            __3_YAXPEAX_Z(*puVar8);
          }
          puVar8[3] = 0xf;
          puVar8[2] = 0;
          *(undefined1 *)puVar8 = 0;
        }
      }
    }
    __3_YAXPEAX_Z(puVar10);
  }
code_r0x0001806b4d6b:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_c8);
  return;
}

