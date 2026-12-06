
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b17f0(undefined8 param_1,char *param_2,longlong param_3,undefined8 param_4,
                  undefined8 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined *puVar13;
  undefined1 auStack_e8 [32];
  undefined8 *puStack_c8;
  undefined8 uStack_c0;
  undefined8 *puStack_b8;
  undefined8 uStack_b0;
  longlong *plStack_a8;
  longlong *plStack_a0;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  undefined8 *puStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  puStack_80 = param_5;
  uStack_78 = param_4;
  if ((param_2 == (char *)0x0) || (param_3 == 0)) goto code_r0x0001806b1b4c;
  puStack_98 = (undefined8 *)0x0;
  puStack_90 = (undefined8 *)0x0;
  lVar12 = 0;
  uStack_88 = 0;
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
  FUN_18058cf50(&uStack_68,&UNK_1807cc60c,&puStack_98);
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  puVar11 = puStack_90;
  puVar10 = puStack_98;
  if ((ulonglong)((longlong)puStack_90 - (longlong)puStack_98 >> 5) < 2) {
    puVar8 = puStack_98;
    if (puStack_98 == (undefined8 *)0x0) goto code_r0x0001806b1b4c;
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
    puVar8 = puStack_98;
    if (0xf < (ulonglong)puStack_98[3]) {
      puVar8 = (undefined8 *)*puStack_98;
    }
    uVar5 = atoi(puVar8);
    plStack_a8 = (longlong *)0x0;
    plStack_a0 = (longlong *)0x0;
    iVar6 = FUN_1806b0ec0(0,uVar5,&plStack_a8);
    if (iVar6 == 0) {
      puVar8 = puVar10 + 4;
      puStack_c8 = puStack_80;
      iVar6 = (**(code **)(*plStack_a8 + 0x18))(plStack_a8,puVar8,param_3,uStack_78);
      if (iVar6 == 0) {
        cVar4 = FUN_18057a5b0(2);
        if (cVar4 != '\0') {
          if (0xf < (ulonglong)puVar10[7]) {
            puVar8 = (undefined8 *)*puVar8;
          }
          uVar7 = FUN_18057a310();
          uStack_b0 = *puStack_80;
          puStack_c8 = (undefined8 *)CONCAT44(puStack_c8._4_4_,0x11c);
          puVar13 = &UNK_1807ecfc8;
          uVar9 = 2;
          puStack_b8 = puVar8;
code_r0x0001806b1ac6:
          uStack_c0 = (undefined8 *)CONCAT44(uStack_c0._4_4_,uVar5);
          FUN_18057a4b0(uVar7,uVar9,puVar13,&UNK_1807ecf78);
        }
      }
      else {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          if (0xf < (ulonglong)puVar10[7]) {
            puVar8 = (undefined8 *)*puVar8;
          }
          uVar7 = FUN_18057a310();
          uStack_b0 = CONCAT44(uStack_b0._4_4_,iVar6);
          puStack_c8 = (undefined8 *)CONCAT44(puStack_c8._4_4_,0x120);
          puVar13 = &UNK_1807ecfa0;
          uVar9 = 4;
          puStack_b8 = puVar8;
          goto code_r0x0001806b1ac6;
        }
      }
      plVar3 = plStack_a0;
      puVar8 = puVar10;
      if (plStack_a0 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_a0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar8 = puStack_98;
        puVar11 = puStack_90;
        puVar10 = puStack_98;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_a0)(plStack_a0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar8 = puStack_98;
          puVar11 = puStack_90;
          puVar10 = puStack_98;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_a0 + 8))();
            puVar8 = puStack_98;
            puVar11 = puStack_90;
            puVar10 = puStack_98;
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
        puVar8 = puVar10 + 4;
        if (0xf < (ulonglong)puVar10[7]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        uVar7 = FUN_18057a310();
        puStack_c8 = (undefined8 *)CONCAT44(puStack_c8._4_4_,0x115);
        uStack_c0 = puVar8;
        FUN_18057a4b0(uVar7,4,&UNK_1807ecec0,&UNK_1807ecf78);
      }
      plVar3 = plStack_a0;
      puVar8 = puVar10;
      if (plStack_a0 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_a0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar8 = puStack_98;
        puVar11 = puStack_90;
        puVar10 = puStack_98;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_a0)(plStack_a0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar8 = puStack_98;
          puVar11 = puStack_90;
          puVar10 = puStack_98;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_a0 + 8))();
            puVar8 = puStack_98;
            puVar11 = puStack_90;
            puVar10 = puStack_98;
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
  }
  __3_YAXPEAX_Z(puVar10);
code_r0x0001806b1b4c:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

