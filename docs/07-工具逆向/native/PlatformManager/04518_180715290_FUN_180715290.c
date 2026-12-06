
ulonglong FUN_180715290(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  char *pcVar2;
  int iVar3;
  uint uVar4;
  byte *pbVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uStack_18;
  char cStack_10;
  
code_r0x0001807152a5:
  do {
    while( true ) {
      pbVar5 = (byte *)*param_2;
      uVar7 = 0;
      if (pbVar5 < (byte *)param_2[1]) break;
code_r0x0001807152c3:
      uVar4 = FUN_1806f7cc0(param_2,uVar7);
      uVar7 = (ulonglong)uVar4;
      *(uint *)(param_2 + 4) = uVar4;
      uVar4 = uVar4 - 1;
      pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
      if (uVar4 < 0x7f) goto code_r0x0001807152de;
code_r0x0001807152f0:
      if (((int)uVar7 == 0) ||
         (pbVar5 = (byte *)(uVar7 & 0xffffffffffffff07), (char)pbVar5 == '\x04'))
      goto code_r0x0001807153d9;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar6 = FUN_180571530();
      }
      else {
        uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      uVar7 = FUN_1806f41f0(param_2,uVar7,uVar6);
      if ((char)uVar7 == '\0') {
code_r0x000180715405:
        return uVar7 & 0xffffffffffffff00;
      }
    }
    bVar1 = *pbVar5;
    uVar7 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto code_r0x0001807152c3;
    pbVar5 = pbVar5 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar5;
code_r0x0001807152de:
    iVar3 = (int)(uVar7 >> 3);
    if (iVar3 != 1) break;
    if ((int)uVar7 != 10) goto code_r0x0001807152f0;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == lRam000000018085ce30) {
      FUN_180571410(param_1 + 0x18);
    }
    uVar7 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)uVar7 == '\0') goto code_r0x000180715405;
    pcVar2 = (char *)*param_2;
    if ((pcVar2 < (char *)param_2[1]) && (*pcVar2 == '\x10')) {
      *param_2 = pcVar2 + 1;
      goto code_r0x00018071536d;
    }
  } while( true );
  if ((iVar3 != 2) || ((int)uVar7 != 0x10)) goto code_r0x0001807152f0;
code_r0x00018071536d:
  pbVar5 = (byte *)*param_2;
  if ((pbVar5 < (byte *)param_2[1]) && (bVar1 = *pbVar5, bVar1 < 0x80)) {
    *param_2 = pbVar5 + 1;
    uVar6 = (ulonglong)bVar1;
  }
  else {
    uVar7 = FUN_1806f7fc0(param_2,&uStack_18);
    uVar6 = uStack_18;
    if (cStack_10 == '\0') goto code_r0x000180715405;
  }
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
  *(bool *)(param_1 + 0x20) = uVar6 != 0;
  pbVar5 = (byte *)param_2[1];
  if (((byte *)*param_2 == pbVar5) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar5 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x0001807153d9:
    return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
  }
  goto code_r0x0001807152a5;
}

