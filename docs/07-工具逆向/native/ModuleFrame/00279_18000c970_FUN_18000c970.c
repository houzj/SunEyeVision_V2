
ulonglong FUN_18000c970(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  int iVar2;
  uint uVar3;
  byte *pbVar4;
  ulonglong uVar5;
  char *pcVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  
LAB_18000c985:
  pbVar4 = (byte *)*param_2;
  uVar8 = 0;
  if (pbVar4 < (byte *)param_2[1]) {
    bVar1 = *pbVar4;
    uVar8 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto LAB_18000c9a3;
    pbVar4 = pbVar4 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar4;
LAB_18000c9be:
    iVar2 = (int)(uVar8 >> 3);
    if (iVar2 == 1) {
      if ((int)uVar8 == 8) {
        pbVar4 = (byte *)*param_2;
        uVar8 = 0;
        if ((pbVar4 < (byte *)param_2[1]) && (uVar8 = (ulonglong)*pbVar4, *pbVar4 < 0x80)) {
          *param_2 = pbVar4 + 1;
        }
        else {
          uVar8 = FUN_1801a6560(param_2,uVar8);
          if ((longlong)uVar8 < 0) goto LAB_18000cb2f;
        }
        *(uint *)(param_1 + 0x30) = (uint)(uVar8 >> 1) & 0x7fffffff ^ -((uint)uVar8 & 1);
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
        pcVar6 = (char *)*param_2;
        if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '\x12')) goto LAB_18000ca61;
        goto LAB_18000c985;
      }
    }
    else if ((iVar2 == 2) && ((int)uVar8 == 0x12)) {
      do {
        if (*(int **)(param_1 + 0x28) == (int *)0x0) {
LAB_18000ca8c:
          FUN_1801a3ee0(param_1 + 0x18,*(int *)(param_1 + 0x24) + 1);
LAB_18000ca9a:
          **(int **)(param_1 + 0x28) = **(int **)(param_1 + 0x28) + 1;
          uVar7 = FUN_18000ddc0(*(undefined8 *)(param_1 + 0x18));
          *(undefined8 *)
           (*(longlong *)(param_1 + 0x28) + 8 + (longlong)*(int *)(param_1 + 0x20) * 8) = uVar7;
          *(int *)(param_1 + 0x20) = *(int *)(param_1 + 0x20) + 1;
        }
        else {
          iVar2 = **(int **)(param_1 + 0x28);
          if (iVar2 <= *(int *)(param_1 + 0x20)) {
            if (iVar2 == *(int *)(param_1 + 0x24)) goto LAB_18000ca8c;
            goto LAB_18000ca9a;
          }
          *(int *)(param_1 + 0x20) = *(int *)(param_1 + 0x20) + 1;
        }
        uVar8 = FUN_18019dfe0(param_2);
        if ((char)uVar8 == '\0') goto LAB_18000cb2f;
        pcVar6 = (char *)*param_2;
        if (((char *)param_2[1] <= pcVar6) || (*pcVar6 != '\x12')) goto LAB_18000cad9;
LAB_18000ca61:
        *param_2 = pcVar6 + 1;
      } while( true );
    }
  }
  else {
LAB_18000c9a3:
    uVar3 = FUN_1801a6440(param_2,uVar8);
    uVar8 = (ulonglong)uVar3;
    *(uint *)(param_2 + 4) = uVar3;
    uVar3 = uVar3 - 1;
    pbVar4 = (byte *)(ulonglong)CONCAT31((int3)(uVar3 >> 8),uVar3 < 0x7f);
    if (uVar3 < 0x7f) goto LAB_18000c9be;
  }
  if (((int)uVar8 == 0) || (pbVar4 = (byte *)(uVar8 & 0xffffffffffffff07), (char)pbVar4 == '\x04'))
  goto LAB_18000cb03;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar5 = FUN_180001be0();
  }
  else {
    uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  uVar8 = FUN_1801a2980(param_2,uVar8,uVar5);
  if ((char)uVar8 == '\0') {
LAB_18000cb2f:
    return uVar8 & 0xffffffffffffff00;
  }
  goto LAB_18000c985;
LAB_18000cad9:
  pbVar4 = (byte *)param_2[1];
  if (((byte *)*param_2 == pbVar4) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar4 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_18000cb03:
    return CONCAT71((int7)((ulonglong)pbVar4 >> 8),1);
  }
  goto LAB_18000c985;
}

