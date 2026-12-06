
ulonglong FUN_180575060(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  char *pcVar2;
  int iVar3;
  longlong lVar4;
  uint uVar5;
  byte *pbVar6;
  ulonglong uVar7;
  undefined8 uVar8;
  ulonglong uVar9;
  
code_r0x000180575075:
  do {
    while( true ) {
      pbVar6 = (byte *)*param_2;
      uVar9 = 0;
      if (pbVar6 < (byte *)param_2[1]) break;
code_r0x000180575093:
      uVar5 = FUN_1806f7cc0(param_2,uVar9);
      uVar9 = (ulonglong)uVar5;
      *(uint *)(param_2 + 4) = uVar5;
      uVar5 = uVar5 - 1;
      pbVar6 = (byte *)(ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
      if (uVar5 < 0x7f) goto code_r0x0001805750ae;
code_r0x0001805750c1:
      if (((int)uVar9 == 0) ||
         (pbVar6 = (byte *)(uVar9 & 0xffffffffffffff07), (char)pbVar6 == '\x04'))
      goto code_r0x00018057517f;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar7 = FUN_180571530();
      }
      else {
        uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      uVar9 = FUN_1806f41f0(param_2,uVar9,uVar7);
      if ((char)uVar9 == '\0') {
code_r0x0001805751ab:
        return uVar9 & 0xffffffffffffff00;
      }
    }
    bVar1 = *pbVar6;
    uVar9 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto code_r0x000180575093;
    pbVar6 = pbVar6 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar6;
code_r0x0001805750ae:
    iVar3 = (int)(uVar9 >> 3);
    if (iVar3 != 1) break;
    if ((int)uVar9 != 10) goto code_r0x0001805750c1;
    uVar8 = FUN_180571780(param_1);
    uVar9 = FUN_1805788f0(param_2,uVar8);
    if ((char)uVar9 == '\0') goto code_r0x0001805751ab;
    pcVar2 = (char *)*param_2;
    if ((pcVar2 < (char *)param_2[1]) && (*pcVar2 == 'R')) {
      *param_2 = pcVar2 + 1;
      goto code_r0x00018057512b;
    }
  } while( true );
  if ((iVar3 != 10) || ((int)uVar9 != 0x52)) goto code_r0x0001805750c1;
code_r0x00018057512b:
  lVar4 = lRam000000018085ce30;
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
  if (*(longlong *)(param_1 + 0x20) == lVar4) {
    FUN_180571410(param_1 + 0x20);
  }
  uVar9 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x20));
  if ((char)uVar9 == '\0') goto code_r0x0001805751ab;
  pbVar6 = (byte *)param_2[1];
  if (((byte *)*param_2 == pbVar6) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar6 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x00018057517f:
    return CONCAT71((int7)((ulonglong)pbVar6 >> 8),1);
  }
  goto code_r0x000180575075;
}

