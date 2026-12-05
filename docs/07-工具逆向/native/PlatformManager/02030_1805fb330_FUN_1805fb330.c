
/* WARNING: Removing unreachable block (ram,0x0001805fb368) */

longlong FUN_1805fb330(undefined8 *param_1,ushort param_2)

{
  ushort *puVar1;
  ushort *puVar2;
  undefined8 *puVar3;
  int iVar4;
  longlong lVar5;
  ushort *puVar6;
  ushort auStackX_10 [4];
  
  auStackX_10[0] = param_2;
  if (param_1[2] == 0) {
    return -1;
  }
  puVar3 = param_1;
  if (7 < (ulonglong)param_1[3]) {
    puVar3 = (undefined8 *)*param_1;
  }
  puVar6 = (ushort *)((longlong)puVar3 + (param_1[2] + -1) * 2);
  do {
    if (*puVar6 == param_2) {
      lVar5 = 1;
      puVar2 = auStackX_10;
      puVar1 = puVar6;
      while (*puVar1 == *puVar2) {
        puVar1 = puVar1 + 1;
        puVar2 = puVar2 + 1;
        lVar5 = lVar5 + -1;
        if (lVar5 == 0) goto code_r0x0001805fb3a8;
      }
      iVar4 = 1;
      if (*puVar1 < *puVar2) {
        iVar4 = -1;
      }
      if (iVar4 == 0) {
code_r0x0001805fb3a8:
        if (7 < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)puVar6 - (longlong)param_1 >> 1;
      }
    }
    puVar2 = (ushort *)func_0x0001805818c0(param_1);
    if (puVar6 == puVar2) {
      return -1;
    }
    puVar6 = puVar6 + -1;
  } while( true );
}

