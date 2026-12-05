
/* WARNING: Removing unreachable block (ram,0x00018058fea2) */
/* WARNING: Removing unreachable block (ram,0x00018058fe76) */

ulonglong FUN_18058fe50(undefined8 *param_1,ushort *param_2,undefined8 param_3,ulonglong param_4)

{
  ushort uVar1;
  ulonglong uVar2;
  ushort *puVar3;
  ushort *puVar4;
  undefined8 *puVar5;
  int iVar6;
  ushort *puVar7;
  
  uVar2 = param_1[2];
  if (param_4 == 0) {
    return uVar2;
  }
  if (uVar2 < param_4) {
    return 0xffffffffffffffff;
  }
  puVar5 = param_1;
  if (7 < (ulonglong)param_1[3]) {
    puVar5 = (undefined8 *)*param_1;
  }
  uVar1 = *param_2;
  puVar7 = (ushort *)((longlong)puVar5 + (uVar2 - param_4) * 2);
  do {
    puVar4 = puVar7;
    uVar2 = param_4;
    puVar3 = param_2;
    if (*puVar7 == uVar1) {
      while( true ) {
        if (uVar2 == 0) goto code_r0x00018058fee6;
        if (*puVar4 != *puVar3) break;
        puVar4 = puVar4 + 1;
        uVar2 = uVar2 - 1;
        puVar3 = puVar3 + 1;
      }
      iVar6 = 1;
      if (*puVar4 < *puVar3) {
        iVar6 = -1;
      }
      if (iVar6 == 0) {
code_r0x00018058fee6:
        if (7 < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)puVar7 - (longlong)param_1 >> 1;
      }
    }
    puVar4 = (ushort *)func_0x0001805818c0(param_1);
    if (puVar7 == puVar4) {
      return 0xffffffffffffffff;
    }
    puVar7 = puVar7 + -1;
  } while( true );
}

