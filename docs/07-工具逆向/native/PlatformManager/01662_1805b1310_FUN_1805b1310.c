
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b1310(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  ulonglong uVar5;
  uint uVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plVar9;
  longlong *plVar10;
  longlong *plVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  undefined8 *puVar14;
  undefined1 auStack_b8 [32];
  longlong lStack_98;
  longlong *plStack_88;
  undefined8 *puStack_80;
  longlong lStack_78;
  undefined8 uStack_70;
  longlong alStack_68 [2];
  ulonglong uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  lStack_78 = 0;
  plStack_88 = param_3;
  puStack_80 = (undefined8 *)FUN_180596c10(param_1,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805f1fa0(0x180879580,param_2);
  puVar14 = puStack_80;
  if (lStack_78 == 0) goto code_r0x0001805b1518;
  uStack_50 = 0xf;
  uStack_58 = 0;
  alStack_68[0]._0_1_ = 0;
  FUN_180577de0(alStack_68,&UNK_1807cf4f8,0xc);
  uVar13 = uStack_50;
  uVar5 = uStack_58;
  plVar9 = (longlong *)*param_3;
  plVar11 = plVar9;
  if (*(char *)(plVar9[1] + 0x19) == '\0') {
    plVar4 = (longlong *)CONCAT71(alStack_68[0]._1_7_,(undefined1)alStack_68[0]);
    plVar10 = plVar9;
    plVar7 = (longlong *)plVar9[1];
    do {
      plVar11 = plVar7;
      plVar7 = plVar11 + 4;
      plVar8 = alStack_68;
      if (0xf < uVar13) {
        plVar8 = plVar4;
      }
      uVar1 = plVar11[6];
      if (0xf < (ulonglong)plVar11[7]) {
        plVar7 = (longlong *)*plVar7;
      }
      uVar12 = uVar5;
      if (uVar1 < uVar5) {
        uVar12 = uVar1;
      }
      if (uVar12 == 0) {
        uVar6 = 0;
      }
      else {
        uVar6 = func_0x00018074660a(plVar7,plVar8);
      }
      if (uVar6 == 0) {
        if (uVar1 < uVar5) {
          uVar6 = 0xffffffff;
        }
        else {
          uVar6 = (uint)(uVar1 != uVar5);
        }
      }
      if ((int)uVar6 < 0) {
        plVar7 = (longlong *)plVar11[2];
        plVar11 = plVar10;
      }
      else {
        plVar7 = (longlong *)*plVar11;
      }
      plVar10 = plVar11;
      param_3 = plStack_88;
      puVar14 = puStack_80;
    } while (*(char *)((longlong)plVar7 + 0x19) == '\0');
  }
  if (plVar11 == plVar9) {
code_r0x0001805b14b6:
    plStack_88 = alStack_68;
    lStack_98 = FUN_1805b36c0(param_3);
    FUN_1805b3750(param_3,&plStack_88,plVar11,lStack_98 + 0x20);
    plVar11 = plStack_88;
    uVar13 = uStack_50;
  }
  else {
    plVar9 = plVar11 + 4;
    uVar1 = plVar11[6];
    if (0xf < (ulonglong)plVar11[7]) {
      plVar9 = (longlong *)*plVar9;
    }
    plVar7 = alStack_68;
    if (0xf < uVar13) {
      plVar7 = (longlong *)CONCAT71(alStack_68[0]._1_7_,(undefined1)alStack_68[0]);
    }
    uVar12 = uVar1;
    if (uVar5 < uVar1) {
      uVar12 = uVar5;
    }
    if (uVar12 == 0) {
      uVar6 = 0;
    }
    else {
      uVar6 = func_0x00018074660a(plVar7,plVar9);
    }
    if (uVar6 == 0) {
      if (uVar5 < uVar1) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(uVar5 != uVar1);
      }
    }
    if ((int)uVar6 < 0) goto code_r0x0001805b14b6;
  }
  if ((undefined8 **)(plVar11 + 8) != &puStack_80) {
    FUN_1805a9af0(plVar11 + 8,*puVar14,puVar14);
    uVar13 = uStack_50;
  }
  if (0xf < uVar13) {
    __3_YAXPEAX_Z(CONCAT71(alStack_68[0]._1_7_,(undefined1)alStack_68[0]));
  }
code_r0x0001805b1518:
  puVar2 = (undefined8 *)*puVar14;
  *puVar14 = puVar14;
  puVar14[1] = puVar14;
  while (puVar2 != puVar14) {
    puVar3 = (undefined8 *)*puVar2;
    if (0xf < (ulonglong)puVar2[6]) {
      __3_YAXPEAX_Z(puVar2[3]);
    }
    puVar2[6] = 0xf;
    puVar2[5] = 0;
    *(undefined1 *)(puVar2 + 3) = 0;
    __3_YAXPEAX_Z(puVar2);
    puVar2 = puVar3;
  }
  __3_YAXPEAX_Z(puVar14);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_b8);
  return;
}

