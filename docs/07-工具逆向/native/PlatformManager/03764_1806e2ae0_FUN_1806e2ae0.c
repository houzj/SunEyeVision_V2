
longlong * FUN_1806e2ae0(longlong *param_1,longlong *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  
  uVar2 = param_1[5];
  uVar7 = FUN_1806c8470();
  uVar7 = uVar7 & uVar2;
  if ((ulonglong)param_1[6] <= uVar7) {
    uVar7 = uVar7 + (-1 - (uVar2 >> 1));
  }
  lVar3 = param_1[2];
  puVar4 = (undefined8 *)*param_1;
  puVar5 = *(undefined8 **)(lVar3 + uVar7 * 0x10);
  puVar11 = *(undefined8 **)(lVar3 + uVar7 * 0x10);
  puVar1 = (undefined8 *)(lVar3 + 8 + uVar7 * 0x10);
  do {
    puVar8 = puVar4;
    if (puVar5 != puVar4) {
      puVar8 = *(undefined8 **)*puVar1;
    }
    if (puVar11 == puVar8) goto code_r0x0001806e2c62;
    uVar2 = param_3[2];
    plVar10 = puVar11 + 2;
    puVar8 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      puVar8 = (undefined8 *)*param_3;
    }
    uVar7 = puVar11[4];
    if (0xf < (ulonglong)puVar11[5]) {
      plVar10 = (longlong *)*plVar10;
    }
    uVar12 = uVar2;
    if (uVar7 < uVar2) {
      uVar12 = uVar7;
    }
    if (uVar12 == 0) {
      uVar6 = 0;
    }
    else {
      uVar6 = func_0x00018074660a(plVar10,puVar8);
    }
    if (uVar6 == 0) {
      if (uVar2 <= uVar7) {
        uVar6 = (uint)(uVar7 != uVar2);
        goto code_r0x0001806e2bb9;
      }
    }
    else {
code_r0x0001806e2bb9:
      if (uVar6 == 0) break;
    }
    puVar11 = (undefined8 *)*puVar11;
  } while( true );
  uVar2 = param_3[3];
  puVar8 = puVar11;
  while( true ) {
    puVar9 = puVar4;
    if (puVar5 != puVar4) {
      puVar9 = *(undefined8 **)*puVar1;
    }
    if (puVar8 == puVar9) break;
    uVar7 = puVar8[4];
    plVar10 = puVar8 + 2;
    if (0xf < (ulonglong)puVar8[5]) {
      plVar10 = (longlong *)*plVar10;
    }
    uVar12 = param_3[2];
    puVar9 = param_3;
    if (0xf < uVar2) {
      puVar9 = (undefined8 *)*param_3;
    }
    uVar13 = uVar7;
    if (uVar12 < uVar7) {
      uVar13 = uVar12;
    }
    if (uVar13 == 0) {
      uVar6 = 0;
    }
    else {
      uVar6 = func_0x00018074660a(puVar9,plVar10);
    }
    if (uVar6 == 0) {
      if (uVar12 < uVar7) break;
      uVar6 = (uint)(uVar12 != uVar7);
    }
    if (uVar6 != 0) break;
    puVar8 = (undefined8 *)*puVar8;
  }
  if (puVar11 == puVar8) {
code_r0x0001806e2c62:
    *param_2 = (longlong)puVar4;
    param_2[1] = (longlong)puVar4;
  }
  else {
    *param_2 = (longlong)puVar11;
    param_2[1] = (longlong)puVar8;
  }
  return param_2;
}

