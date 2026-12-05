
ulonglong FUN_1800028d0(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  char *pcVar2;
  int iVar3;
  longlong lVar4;
  uint uVar5;
  byte *pbVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  
LAB_1800028e5:
  do {
    while( true ) {
      pbVar6 = (byte *)*param_2;
      uVar8 = 0;
      if (pbVar6 < (byte *)param_2[1]) break;
LAB_180002903:
      uVar5 = FUN_1801a6440(param_2,uVar8);
      uVar8 = (ulonglong)uVar5;
      *(uint *)(param_2 + 4) = uVar5;
      uVar5 = uVar5 - 1;
      pbVar6 = (byte *)(ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
      if (uVar5 < 0x7f) goto LAB_18000291e;
LAB_180002930:
      if (((int)uVar8 == 0) ||
         (pbVar6 = (byte *)(uVar8 & 0xffffffffffffff07), (char)pbVar6 == '\x04'))
      goto LAB_180002a01;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar7 = FUN_180001be0();
      }
      else {
        uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      uVar8 = FUN_1801a2980(param_2,uVar8,uVar7);
      if ((char)uVar8 == '\0') {
LAB_180002a2d:
        return uVar8 & 0xffffffffffffff00;
      }
    }
    bVar1 = *pbVar6;
    uVar8 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto LAB_180002903;
    pbVar6 = pbVar6 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar6;
LAB_18000291e:
    lVar4 = DAT_1802b15e8;
    iVar3 = (int)(uVar8 >> 3);
    if (iVar3 != 1) break;
    if ((int)uVar8 != 10) goto LAB_180002930;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == lVar4) {
      FUN_180001ac0(param_1 + 0x18);
    }
    uVar8 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)uVar8 == '\0') goto LAB_180002a2d;
    pcVar2 = (char *)*param_2;
    if ((pcVar2 < (char *)param_2[1]) && (*pcVar2 == '\x12')) {
      *param_2 = pcVar2 + 1;
      goto LAB_1800029ad;
    }
  } while( true );
  if ((iVar3 != 2) || ((int)uVar8 != 0x12)) goto LAB_180002930;
LAB_1800029ad:
  lVar4 = DAT_1802b15e8;
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
  if (*(longlong *)(param_1 + 0x20) == lVar4) {
    FUN_180001ac0(param_1 + 0x20);
  }
  uVar8 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x20));
  if ((char)uVar8 == '\0') goto LAB_180002a2d;
  pbVar6 = (byte *)param_2[1];
  if (((byte *)*param_2 == pbVar6) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar6 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_180002a01:
    return CONCAT71((int7)((ulonglong)pbVar6 >> 8),1);
  }
  goto LAB_1800028e5;
}

