
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f0fb0(undefined8 param_1,int param_2,undefined4 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  char cVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  longlong *plVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  longlong lVar14;
  longlong lVar15;
  undefined1 auStack_208 [32];
  undefined4 uStack_1e8;
  undefined8 *puStack_1e0;
  undefined8 *puStack_1d8;
  longlong *plStack_1c8;
  longlong lStack_1c0;
  undefined4 auStack_1b8 [2];
  undefined8 uStack_1b0;
  undefined8 uStack_1a8;
  undefined1 uStack_1a0;
  undefined7 uStack_19f;
  undefined8 uStack_190;
  ulonglong uStack_188;
  undefined8 auStack_180 [3];
  ulonglong uStack_168;
  char acStack_158 [256];
  ulonglong uStack_58;
  
  uStack_1a8 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_208;
  lStack_1c0 = 0;
  uStack_1b0 = param_4;
  plVar9 = (longlong *)FUN_18058c5d0(param_1,0,0);
  plStack_1c8 = plVar9;
  if (param_2 == 1) {
    FUN_1805f0da0(param_1,param_3,&plStack_1c8);
  }
  else {
    if (param_2 != 0x14) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar10 = FUN_18057a310();
        puStack_1e0 = (undefined8 *)CONCAT44(puStack_1e0._4_4_,param_2);
        uStack_1e8 = 0x219f;
        FUN_18057a4b0(uVar10,4,&UNK_1807db350,&UNK_1807db378);
      }
      goto code_r0x0001805f1249;
    }
    FUN_1805f0ef0(param_1,param_3,&plStack_1c8);
  }
  acStack_158[0] = '\0';
  func_0x000180746610(acStack_158 + 1,0,0xff);
  _snprintf(acStack_158,0xff);
  lVar15 = 0;
  if (acStack_158[0] != '\0') {
    lVar14 = -1;
    do {
      lVar5 = lVar14 + 1;
      lVar15 = lVar14 + 1;
      lVar14 = lVar14 + 1;
    } while (acStack_158[lVar5] != '\0');
  }
  FUN_180577de0(param_4,acStack_158,lVar15);
  plVar9 = plStack_1c8;
  if (lStack_1c0 == 0) {
    cVar6 = FUN_18057a5b0(2);
    plVar9 = plStack_1c8;
    if (cVar6 != '\0') {
      uVar10 = FUN_18057a310();
      puStack_1e0 = (undefined8 *)CONCAT44(puStack_1e0._4_4_,param_3);
      uStack_1e8 = 0x21aa;
      FUN_18057a4b0(uVar10,2,&UNK_1807db410,&UNK_1807db378);
      plVar9 = plStack_1c8;
    }
  }
  else {
    for (plVar13 = (longlong *)*plStack_1c8; plVar13 != plVar9; plVar13 = (longlong *)*plVar13) {
      if (plVar13 != (longlong *)*plVar9) {
        FUN_180581e20(param_4,&UNK_1807cc60c,1);
      }
      auStack_1b8[0] = 2;
      plVar3 = (longlong *)plVar13[2];
      puVar11 = (undefined8 *)(**(code **)(*plVar3 + 0x100))(plVar3,auStack_180);
      puVar12 = (undefined8 *)(**(code **)(*plVar3 + 0x78))(plVar3,&uStack_1a0,auStack_1b8);
      if (0xf < (ulonglong)puVar11[3]) {
        puVar11 = (undefined8 *)*puVar11;
      }
      if (0xf < (ulonglong)puVar12[3]) {
        puVar12 = (undefined8 *)*puVar12;
      }
      uVar7 = (**(code **)(*plVar3 + 0x68))(plVar3);
      uVar8 = (**(code **)(*plVar3 + 0x58))(plVar3);
      uStack_1e8 = uVar7;
      puStack_1e0 = puVar12;
      puStack_1d8 = puVar11;
      _snprintf(acStack_158,0xff,&UNK_1807db400,uVar8);
      if (0xf < uStack_188) {
        __3_YAXPEAX_Z(CONCAT71(uStack_19f,uStack_1a0));
      }
      uStack_188 = 0xf;
      uStack_190 = 0;
      uStack_1a0 = 0;
      if (0xf < uStack_168) {
        __3_YAXPEAX_Z(auStack_180[0]);
      }
      param_4 = uStack_1b0;
      lVar15 = 0;
      if (acStack_158[0] != '\0') {
        lVar14 = -1;
        do {
          lVar5 = lVar14 + 1;
          lVar15 = lVar14 + 1;
          lVar14 = lVar14 + 1;
        } while (acStack_158[lVar5] != '\0');
      }
      FUN_180581e20(uStack_1b0,acStack_158,lVar15);
    }
  }
code_r0x0001805f1249:
  plVar13 = (longlong *)*plVar9;
  *plVar9 = (longlong)plVar9;
  plVar9[1] = (longlong)plVar9;
  if (plVar13 != plVar9) {
    do {
      plVar3 = (longlong *)*plVar13;
      plVar4 = (longlong *)plVar13[3];
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        plVar9 = plStack_1c8;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar9 = plStack_1c8;
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            plVar9 = plStack_1c8;
          }
        }
      }
      __3_YAXPEAX_Z(plVar13);
      plVar13 = plVar3;
    } while (plVar3 != plVar9);
  }
  __3_YAXPEAX_Z(plVar9);
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_208);
  return;
}

