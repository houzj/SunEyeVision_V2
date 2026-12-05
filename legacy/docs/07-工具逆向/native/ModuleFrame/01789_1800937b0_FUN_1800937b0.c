
/* WARNING: Removing unreachable block (ram,0x0001800937e8) */

longlong FUN_1800937b0(undefined8 *param_1,ushort param_2)

{
  ushort *puVar1;
  ushort *puVar2;
  undefined8 *puVar3;
  int iVar4;
  longlong lVar5;
  ushort *puVar6;
  ushort local_res10 [4];
  
  local_res10[0] = param_2;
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
      puVar2 = local_res10;
      puVar1 = puVar6;
      while (*puVar1 == *puVar2) {
        puVar1 = puVar1 + 1;
        puVar2 = puVar2 + 1;
        lVar5 = lVar5 + -1;
        if (lVar5 == 0) goto LAB_180093828;
      }
      iVar4 = 1;
      if (*puVar1 < *puVar2) {
        iVar4 = -1;
      }
      if (iVar4 == 0) {
LAB_180093828:
        if (7 < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)puVar6 - (longlong)param_1 >> 1;
      }
    }
    puVar2 = (ushort *)FUN_18003ee00(param_1);
    if (puVar6 == puVar2) {
      return -1;
    }
    puVar6 = puVar6 + -1;
  } while( true );
}

