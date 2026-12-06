
longlong * FUN_1801920f0(longlong *param_1,longlong *param_2,undefined8 *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  uint uVar4;
  uint uVar5;
  ulonglong uVar6;
  undefined8 *puVar7;
  undefined8 *_Buf2;
  undefined8 *puVar8;
  ulonglong _Size;
  ulonglong uVar9;
  undefined8 *local_res8;
  
  uVar1 = param_1[5];
  uVar6 = FUN_1801761b0();
  uVar6 = uVar6 & uVar1;
  if ((ulonglong)param_1[6] <= uVar6) {
    uVar6 = uVar6 + (-1 - (uVar1 >> 1));
  }
  lVar2 = param_1[2];
  puVar3 = (undefined8 *)*param_1;
  puVar8 = *(undefined8 **)(lVar2 + uVar6 * 0x10);
  local_res8 = *(undefined8 **)(lVar2 + uVar6 * 0x10);
  do {
    puVar7 = puVar3;
    if (puVar8 != puVar3) {
      puVar7 = (undefined8 *)**(undefined8 **)(lVar2 + (uVar6 * 2 + 1) * 8);
    }
    if (local_res8 == puVar7) {
      *param_2 = (longlong)puVar3;
      return param_2;
    }
    uVar1 = param_3[2];
    puVar7 = local_res8 + 2;
    _Buf2 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      _Buf2 = (undefined8 *)*param_3;
    }
    uVar9 = local_res8[4];
    if (0xf < (ulonglong)local_res8[5]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    _Size = uVar1;
    if (uVar9 < uVar1) {
      _Size = uVar9;
    }
    uVar5 = 0;
    uVar4 = uVar5;
    if (_Size != 0) {
      uVar4 = memcmp(puVar7,_Buf2,_Size);
    }
    if (uVar4 == 0) {
      if (uVar1 <= uVar9) {
        uVar4 = (uint)(uVar9 != uVar1);
        goto LAB_1801921c9;
      }
    }
    else {
LAB_1801921c9:
      if (uVar4 == 0) break;
    }
    local_res8 = (undefined8 *)*local_res8;
  } while( true );
  uVar1 = local_res8[4];
  puVar8 = local_res8 + 2;
  if (0xf < (ulonglong)local_res8[5]) {
    puVar8 = (undefined8 *)*puVar8;
  }
  uVar6 = param_3[2];
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  uVar9 = uVar1;
  if (uVar6 < uVar1) {
    uVar9 = uVar6;
  }
  if (uVar9 != 0) {
    uVar5 = memcmp(param_3,puVar8,uVar9);
  }
  if (uVar5 == 0) {
    if (uVar1 <= uVar6) {
      uVar5 = (uint)(uVar6 != uVar1);
      goto LAB_180192226;
    }
  }
  else {
LAB_180192226:
    if (uVar5 == 0) goto LAB_180192234;
  }
  local_res8 = puVar3;
LAB_180192234:
  *param_2 = (longlong)local_res8;
  return param_2;
}

