
ulonglong FUN_180576040(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  byte bVar1;
  int iVar2;
  int *piVar3;
  char *pcVar4;
  uint uVar5;
  byte *pbVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined4 uVar10;
  
  uVar10 = 0;
code_r0x000180576060:
  do {
    pbVar6 = (byte *)*param_2;
    uVar8 = 0;
    if (pbVar6 < (byte *)param_2[1]) {
      bVar1 = *pbVar6;
      uVar8 = (ulonglong)bVar1;
      if ((char)bVar1 < '\x01') goto code_r0x00018057607d;
      pbVar6 = pbVar6 + 1;
      *(uint *)(param_2 + 4) = (uint)bVar1;
      *param_2 = pbVar6;
code_r0x00018057609c:
      if (((int)(uVar8 >> 3) == 1) && ((int)uVar8 == 10)) {
        do {
          piVar3 = *(int **)(param_1 + 0x28);
          if (piVar3 == (int *)0x0) {
code_r0x0001805760d7:
            func_0x0001806f5760(param_1 + 0x18,*(int *)(param_1 + 0x24) + 1);
code_r0x0001805760e5:
            **(int **)(param_1 + 0x28) = **(int **)(param_1 + 0x28) + 1;
            uVar7 = FUN_180578400(*(undefined8 *)(param_1 + 0x18));
            *(undefined8 *)
             (*(longlong *)(param_1 + 0x28) + 8 + (longlong)*(int *)(param_1 + 0x20) * 8) = uVar7;
            *(int *)(param_1 + 0x20) = *(int *)(param_1 + 0x20) + 1;
          }
          else {
            iVar2 = *(int *)(param_1 + 0x20);
            if (*piVar3 <= iVar2) {
              if (*piVar3 == *(int *)(param_1 + 0x24)) goto code_r0x0001805760d7;
              goto code_r0x0001805760e5;
            }
            uVar7 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
            *(int *)(param_1 + 0x20) = iVar2 + 1;
          }
          uVar8 = FUN_1806ef7b0(param_2,uVar7);
          if ((char)uVar8 == '\0') goto code_r0x0001805761a5;
          pcVar4 = (char *)*param_2;
          if (((char *)param_2[1] <= pcVar4) || (*pcVar4 != '\n')) goto code_r0x000180576130;
          *param_2 = pcVar4 + 1;
        } while( true );
      }
    }
    else {
code_r0x00018057607d:
      uVar5 = FUN_1806f7cc0(param_2,uVar8);
      uVar8 = (ulonglong)uVar5;
      *(uint *)(param_2 + 4) = uVar5;
      uVar5 = uVar5 - 1;
      pbVar6 = (byte *)(ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
      if (uVar5 < 0x7f) goto code_r0x00018057609c;
    }
    if (((int)uVar8 == 0) || (pbVar6 = (byte *)(uVar8 & 0xffffffffffffff07), (char)pbVar6 == '\x04')
       ) goto code_r0x00018057615a;
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar9 = FUN_180571530();
    }
    else {
      uVar9 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    uVar8 = FUN_1806f41f0(param_2,uVar8,uVar9,param_4,uVar10);
    if ((char)uVar8 == '\0') {
code_r0x0001805761a5:
      return uVar8 & 0xffffffffffffff00;
    }
  } while( true );
code_r0x000180576130:
  pbVar6 = (byte *)param_2[1];
  if (((byte *)*param_2 == pbVar6) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar6 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x00018057615a:
    return CONCAT71((int7)((ulonglong)pbVar6 >> 8),1);
  }
  goto code_r0x000180576060;
}

