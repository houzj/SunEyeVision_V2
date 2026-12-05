
longlong FUN_1806a6d20(ushort *param_1,ushort param_2)

{
  ushort *puVar1;
  longlong lVar2;
  int iVar3;
  ushort *puVar4;
  ushort *puVar5;
  ushort *puVar6;
  longlong lVar7;
  ushort auStackX_10 [4];
  
  lVar2 = *(longlong *)(param_1 + 8);
  auStackX_10[0] = param_2;
  if ((lVar2 == 0) || (lVar2 == 0)) {
    return -1;
  }
  puVar1 = param_1;
  lVar7 = lVar2;
  puVar4 = param_1;
  if (7 < *(ulonglong *)(param_1 + 0xc)) {
    puVar1 = *(ushort **)param_1;
    puVar4 = *(ushort **)param_1;
  }
  do {
    while (lVar2 == 0) {
      puVar1 = (ushort *)0x0;
code_r0x0001806a6d81:
      if (puVar1 == (ushort *)0x0) {
        return -1;
      }
      lVar2 = 1;
      puVar5 = auStackX_10;
      puVar6 = puVar1;
      while (*puVar6 == *puVar5) {
        puVar6 = puVar6 + 1;
        puVar5 = puVar5 + 1;
        lVar2 = lVar2 + -1;
        if (lVar2 == 0) goto code_r0x0001806a6daa;
      }
      iVar3 = 1;
      if (*puVar6 < *puVar5) {
        iVar3 = -1;
      }
      if (iVar3 == 0) {
code_r0x0001806a6daa:
        if (7 < *(ulonglong *)(param_1 + 0xc)) {
          param_1 = *(ushort **)param_1;
        }
        return (longlong)puVar1 - (longlong)param_1 >> 1;
      }
      puVar5 = puVar1 + 1;
      lVar2 = lVar7 + (-1 - ((longlong)puVar1 - (longlong)puVar4 >> 1));
      puVar1 = puVar5;
      lVar7 = lVar2;
      puVar4 = puVar5;
    }
    if (*puVar1 == param_2) goto code_r0x0001806a6d81;
    lVar2 = lVar2 + -1;
    puVar1 = puVar1 + 1;
  } while( true );
}

