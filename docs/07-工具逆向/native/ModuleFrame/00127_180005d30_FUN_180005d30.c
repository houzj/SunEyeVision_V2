
ulonglong FUN_180005d30(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  int iVar2;
  byte *pbVar3;
  int *piVar4;
  char *pcVar5;
  uint uVar6;
  byte *pbVar7;
  ulonglong uVar8;
  undefined8 uVar9;
  ulonglong uVar10;
  
LAB_180005d50:
  while( true ) {
    pbVar7 = (byte *)*param_2;
    uVar10 = 0;
    if (pbVar7 < (byte *)param_2[1]) break;
LAB_180005d6e:
    uVar6 = FUN_1801a6440(param_2,uVar10);
    uVar10 = (ulonglong)uVar6;
    *(uint *)(param_2 + 4) = uVar6;
    uVar6 = uVar6 - 1;
    pbVar7 = (byte *)(ulonglong)CONCAT31((int3)(uVar6 >> 8),uVar6 < 0x7f);
    if (uVar6 < 0x7f) goto LAB_180005d89;
LAB_180005d9f:
    if (((int)uVar10 == 0) ||
       (pbVar7 = (byte *)(uVar10 & 0xffffffffffffff07), (char)pbVar7 == '\x04')) goto LAB_180005f0a;
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar8 = FUN_180001be0();
    }
    else {
      uVar8 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    pbVar7 = (byte *)FUN_1801a2980(param_2,uVar10,uVar8);
    if ((char)pbVar7 == '\0') {
LAB_180005f41:
      return (ulonglong)pbVar7 & 0xffffffffffffff00;
    }
  }
  bVar1 = *pbVar7;
  uVar10 = (ulonglong)bVar1;
  if ((char)bVar1 < '\x01') goto LAB_180005d6e;
  pbVar7 = pbVar7 + 1;
  *(uint *)(param_2 + 4) = (uint)bVar1;
  *param_2 = pbVar7;
LAB_180005d89:
  iVar2 = (int)(uVar10 >> 3);
  if (iVar2 == 1) {
    if ((int)uVar10 != 8) goto LAB_180005d9f;
    pbVar3 = (byte *)*param_2;
    pbVar7 = (byte *)0x0;
    if ((pbVar3 < (byte *)param_2[1]) && (pbVar7 = (byte *)(ulonglong)*pbVar3, *pbVar3 < 0x80)) {
      *param_2 = pbVar3 + 1;
    }
    else {
      pbVar7 = (byte *)FUN_1801a6560(param_2,pbVar7);
      if ((longlong)pbVar7 < 0) goto LAB_180005f41;
    }
    *(uint *)(param_1 + 0x30) = (uint)((ulonglong)pbVar7 >> 1) & 0x7fffffff ^ -((uint)pbVar7 & 1);
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    pcVar5 = (char *)*param_2;
    if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\x12')) goto LAB_180005d50;
    pbVar7 = (byte *)(pcVar5 + 1);
    *param_2 = pbVar7;
  }
  else if ((iVar2 != 2) || ((int)uVar10 != 0x12)) goto LAB_180005d9f;
  piVar4 = (int *)(param_2 + 7);
  *piVar4 = *piVar4 + -1;
  if (-1 < *piVar4) {
    do {
      piVar4 = *(int **)(param_1 + 0x28);
      if (piVar4 == (int *)0x0) {
LAB_180005e67:
        FUN_1801a3ee0(param_1 + 0x18,*(int *)(param_1 + 0x24) + 1);
LAB_180005e76:
        **(int **)(param_1 + 0x28) = **(int **)(param_1 + 0x28) + 1;
        uVar9 = FUN_180006e50();
        *(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + (longlong)*(int *)(param_1 + 0x20) * 8)
             = uVar9;
        *(int *)(param_1 + 0x20) = *(int *)(param_1 + 0x20) + 1;
      }
      else {
        iVar2 = *(int *)(param_1 + 0x20);
        if (*piVar4 <= iVar2) {
          if (*piVar4 == *(int *)(param_1 + 0x24)) goto LAB_180005e67;
          goto LAB_180005e76;
        }
        uVar9 = *(undefined8 *)(piVar4 + (longlong)iVar2 * 2 + 2);
        *(int *)(param_1 + 0x20) = iVar2 + 1;
      }
      FUN_1801a61f0(param_2);
      pbVar7 = (byte *)FUN_180005490(uVar9,param_2);
      if (((char)pbVar7 == '\0') || (pbVar7 = (byte *)FUN_1801a5d10(param_2), (char)pbVar7 == '\0'))
      break;
      pcVar5 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\x12')) goto LAB_180005edd;
      *param_2 = pcVar5 + 1;
    } while( true );
  }
  goto LAB_180005f41;
LAB_180005edd:
  pbVar7 = (byte *)param_2[1];
  *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
  if (((byte *)*param_2 == pbVar7) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar7 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_180005f0a:
    return CONCAT71((int7)((ulonglong)pbVar7 >> 8),1);
  }
  goto LAB_180005d50;
}

