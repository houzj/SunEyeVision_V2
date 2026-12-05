
ulonglong FUN_180710f50(longlong param_1,undefined8 *param_2)

{
  char *pcVar1;
  int iVar2;
  uint uVar3;
  byte *pbVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  byte bVar7;
  
code_r0x000180710f65:
  do {
    while( true ) {
      pbVar4 = (byte *)*param_2;
      uVar6 = 0;
      if (pbVar4 < (byte *)param_2[1]) break;
code_r0x000180710f83:
      uVar3 = FUN_1806f7cc0(param_2,uVar6);
      uVar6 = (ulonglong)uVar3;
      *(uint *)(param_2 + 4) = uVar3;
      uVar3 = uVar3 - 1;
      pbVar4 = (byte *)(ulonglong)CONCAT31((int3)(uVar3 >> 8),uVar3 < 0x7f);
      if (uVar3 < 0x7f) goto code_r0x000180710f9e;
code_r0x000180710fb4:
      if (((int)uVar6 == 0) ||
         (pbVar4 = (byte *)(uVar6 & 0xffffffffffffff07), (char)pbVar4 == '\x04'))
      goto code_r0x00018071109f;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar5 = FUN_180571530();
      }
      else {
        uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      uVar6 = FUN_1806f41f0(param_2,uVar6,uVar5);
      if ((char)uVar6 == '\0') goto code_r0x0001807110cb;
    }
    bVar7 = *pbVar4;
    uVar6 = (ulonglong)bVar7;
    if ((char)bVar7 < '\x01') goto code_r0x000180710f83;
    pbVar4 = pbVar4 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar7;
    *param_2 = pbVar4;
code_r0x000180710f9e:
    iVar2 = (int)(uVar6 >> 3);
    if (iVar2 == 1) {
      if ((int)uVar6 != 8) goto code_r0x000180710fb4;
      pbVar4 = (byte *)*param_2;
      bVar7 = 0;
      if (pbVar4 < (byte *)param_2[1]) {
        bVar7 = *pbVar4;
        uVar6 = (ulonglong)bVar7;
        if (0x7f < bVar7) goto code_r0x000180711005;
        *param_2 = pbVar4 + 1;
      }
      else {
code_r0x000180711005:
        uVar6 = FUN_1806f7de0(param_2,bVar7);
        if ((longlong)uVar6 < 0) goto code_r0x0001807110cb;
      }
      *(int *)(param_1 + 0x18) = (int)uVar6;
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      pcVar1 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar1) || (*pcVar1 != '\x10')) goto code_r0x000180710f65;
      *param_2 = pcVar1 + 1;
    }
    else if ((iVar2 != 2) || ((int)uVar6 != 0x10)) goto code_r0x000180710fb4;
    pbVar4 = (byte *)*param_2;
    uVar3 = 0;
    if ((pbVar4 < (byte *)param_2[1]) && (uVar3 = (uint)*pbVar4, *pbVar4 < 0x80)) {
      *param_2 = pbVar4 + 1;
    }
    else {
      uVar6 = FUN_1806f7de0(param_2,uVar3);
      uVar3 = (uint)uVar6;
      if ((longlong)uVar6 < 0) {
code_r0x0001807110cb:
        return uVar6 & 0xffffffffffffff00;
      }
    }
    *(uint *)(param_1 + 0x1c) = uVar3;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
    pbVar4 = (byte *)param_2[1];
    if (((byte *)*param_2 == pbVar4) &&
       ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
        (pbVar4 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
        *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
      *(undefined4 *)(param_2 + 4) = 0;
      *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x00018071109f:
      return CONCAT71((int7)((ulonglong)pbVar4 >> 8),1);
    }
  } while( true );
}

