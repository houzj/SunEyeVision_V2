
longlong * FUN_1801905a0(longlong *param_1,longlong *param_2,undefined8 *param_3)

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
  undefined8 *_Buf1;
  undefined8 *puVar10;
  ulonglong uVar11;
  ulonglong _Size;
  
  uVar2 = param_1[5];
  uVar7 = FUN_1801761b0();
  uVar7 = uVar7 & uVar2;
  if ((ulonglong)param_1[6] <= uVar7) {
    uVar7 = uVar7 + (-1 - (uVar2 >> 1));
  }
  lVar3 = param_1[2];
  puVar4 = (undefined8 *)*param_1;
  puVar5 = *(undefined8 **)(lVar3 + uVar7 * 0x10);
  puVar10 = *(undefined8 **)(lVar3 + uVar7 * 0x10);
  puVar1 = (undefined8 *)(lVar3 + 8 + uVar7 * 0x10);
  do {
    puVar8 = puVar4;
    if (puVar5 != puVar4) {
      puVar8 = *(undefined8 **)*puVar1;
    }
    if (puVar10 == puVar8) goto LAB_180190722;
    uVar2 = param_3[2];
    puVar8 = puVar10 + 2;
    puVar9 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      puVar9 = (undefined8 *)*param_3;
    }
    uVar7 = puVar10[4];
    if (0xf < (ulonglong)puVar10[5]) {
      puVar8 = (undefined8 *)*puVar8;
    }
    uVar11 = uVar2;
    if (uVar7 < uVar2) {
      uVar11 = uVar7;
    }
    if (uVar11 == 0) {
      uVar6 = 0;
    }
    else {
      uVar6 = memcmp(puVar8,puVar9,uVar11);
    }
    if (uVar6 == 0) {
      if (uVar2 <= uVar7) {
        uVar6 = (uint)(uVar7 != uVar2);
        goto LAB_180190679;
      }
    }
    else {
LAB_180190679:
      if (uVar6 == 0) break;
    }
    puVar10 = (undefined8 *)*puVar10;
  } while( true );
  uVar2 = param_3[3];
  puVar8 = puVar10;
  while( true ) {
    puVar9 = puVar4;
    if (puVar5 != puVar4) {
      puVar9 = *(undefined8 **)*puVar1;
    }
    if (puVar8 == puVar9) break;
    uVar7 = puVar8[4];
    puVar9 = puVar8 + 2;
    if (0xf < (ulonglong)puVar8[5]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar11 = param_3[2];
    _Buf1 = param_3;
    if (0xf < uVar2) {
      _Buf1 = (undefined8 *)*param_3;
    }
    _Size = uVar7;
    if (uVar11 < uVar7) {
      _Size = uVar11;
    }
    if (_Size == 0) {
      uVar6 = 0;
    }
    else {
      uVar6 = memcmp(_Buf1,puVar9,_Size);
    }
    if (uVar6 == 0) {
      if (uVar11 < uVar7) break;
      uVar6 = (uint)(uVar11 != uVar7);
    }
    if (uVar6 != 0) break;
    puVar8 = (undefined8 *)*puVar8;
  }
  if (puVar10 == puVar8) {
LAB_180190722:
    *param_2 = (longlong)puVar4;
    param_2[1] = (longlong)puVar4;
  }
  else {
    *param_2 = (longlong)puVar10;
    param_2[1] = (longlong)puVar8;
  }
  return param_2;
}

