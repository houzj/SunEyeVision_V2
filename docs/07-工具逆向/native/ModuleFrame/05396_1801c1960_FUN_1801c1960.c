
ulonglong FUN_1801c1960(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  int iVar2;
  int *piVar3;
  char *pcVar4;
  uint uVar5;
  undefined4 uVar6;
  byte *pbVar7;
  undefined8 uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  
LAB_1801c1980:
  do {
    pbVar7 = (byte *)*param_2;
    uVar10 = 0;
    if (pbVar7 < (byte *)param_2[1]) {
      bVar1 = *pbVar7;
      uVar10 = (ulonglong)bVar1;
      if ((char)bVar1 < '\x01') goto LAB_1801c199e;
      pbVar7 = pbVar7 + 1;
      *(uint *)(param_2 + 4) = (uint)bVar1;
      *param_2 = pbVar7;
LAB_1801c19bd:
      if (((int)(uVar10 >> 3) == 1) && ((int)uVar10 == 10)) {
        piVar3 = (int *)(param_2 + 7);
        *piVar3 = *piVar3 + -1;
        if (-1 < *piVar3) {
          do {
            piVar3 = *(int **)(param_1 + 0x28);
            if (piVar3 == (int *)0x0) {
LAB_1801c1a07:
              FUN_1801a3ee0(param_1 + 0x18,*(int *)(param_1 + 0x24) + 1);
LAB_1801c1a16:
              **(int **)(param_1 + 0x28) = **(int **)(param_1 + 0x28) + 1;
              uVar8 = FUN_1801c4570(0,*(undefined8 *)(param_1 + 0x18));
              *(undefined8 *)
               (*(longlong *)(param_1 + 0x28) + 8 + (longlong)*(int *)(param_1 + 0x20) * 8) = uVar8;
              *(int *)(param_1 + 0x20) = *(int *)(param_1 + 0x20) + 1;
            }
            else {
              iVar2 = *(int *)(param_1 + 0x20);
              if (*piVar3 <= iVar2) {
                if (*piVar3 == *(int *)(param_1 + 0x24)) goto LAB_1801c1a07;
                goto LAB_1801c1a16;
              }
              uVar8 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
              *(int *)(param_1 + 0x20) = iVar2 + 1;
            }
            uVar6 = FUN_1801a61f0(param_2);
            pbVar7 = (byte *)FUN_1801c1b10(uVar8,param_2);
            if (((char)pbVar7 == '\0') ||
               (pbVar7 = (byte *)FUN_1801a5d10(param_2,uVar6), (char)pbVar7 == '\0')) break;
            pcVar4 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar4) || (*pcVar4 != '\n')) goto LAB_1801c1a83;
            *param_2 = pcVar4 + 1;
          } while( true );
        }
        goto LAB_1801c1b07;
      }
    }
    else {
LAB_1801c199e:
      uVar5 = FUN_1801a6440(param_2,uVar10);
      uVar10 = (ulonglong)uVar5;
      *(uint *)(param_2 + 4) = uVar5;
      uVar5 = uVar5 - 1;
      pbVar7 = (byte *)(ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
      if (uVar5 < 0x7f) goto LAB_1801c19bd;
    }
    if (((int)uVar10 == 0) ||
       (pbVar7 = (byte *)(uVar10 & 0xffffffffffffff07), (char)pbVar7 == '\x04')) goto LAB_1801c1ab0;
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar9 = FUN_180001be0();
    }
    else {
      uVar9 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    pbVar7 = (byte *)FUN_1801a2980(param_2,uVar10,uVar9);
    if ((char)pbVar7 == '\0') {
LAB_1801c1b07:
      return (ulonglong)pbVar7 & 0xffffffffffffff00;
    }
  } while( true );
LAB_1801c1a83:
  pbVar7 = (byte *)param_2[1];
  *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
  if (((byte *)*param_2 == pbVar7) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar7 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c1ab0:
    return CONCAT71((int7)((ulonglong)pbVar7 >> 8),1);
  }
  goto LAB_1801c1980;
}

