
ulonglong FUN_1801c3820(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  char *pcVar2;
  int iVar3;
  uint uVar4;
  byte *pbVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong local_18;
  char local_10;
  
LAB_1801c3835:
  do {
    while( true ) {
      pbVar5 = (byte *)*param_2;
      uVar7 = 0;
      if (pbVar5 < (byte *)param_2[1]) break;
LAB_1801c3853:
      uVar4 = FUN_1801a6440(param_2,uVar7);
      uVar7 = (ulonglong)uVar4;
      *(uint *)(param_2 + 4) = uVar4;
      uVar4 = uVar4 - 1;
      pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
      if (uVar4 < 0x7f) goto LAB_1801c386e;
LAB_1801c3880:
      if (((int)uVar7 == 0) ||
         (pbVar5 = (byte *)(uVar7 & 0xffffffffffffff07), (char)pbVar5 == '\x04'))
      goto LAB_1801c3969;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar6 = FUN_180001be0();
      }
      else {
        uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      uVar7 = FUN_1801a2980(param_2,uVar7,uVar6);
      if ((char)uVar7 == '\0') {
LAB_1801c3995:
        return uVar7 & 0xffffffffffffff00;
      }
    }
    bVar1 = *pbVar5;
    uVar7 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto LAB_1801c3853;
    pbVar5 = pbVar5 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar5;
LAB_1801c386e:
    iVar3 = (int)(uVar7 >> 3);
    if (iVar3 != 1) break;
    if ((int)uVar7 != 10) goto LAB_1801c3880;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == DAT_1802b15e8) {
      FUN_180001ac0(param_1 + 0x18);
    }
    uVar7 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)uVar7 == '\0') goto LAB_1801c3995;
    pcVar2 = (char *)*param_2;
    if ((pcVar2 < (char *)param_2[1]) && (*pcVar2 == '\x10')) {
      *param_2 = pcVar2 + 1;
      goto LAB_1801c38fd;
    }
  } while( true );
  if ((iVar3 != 2) || ((int)uVar7 != 0x10)) goto LAB_1801c3880;
LAB_1801c38fd:
  pbVar5 = (byte *)*param_2;
  if ((pbVar5 < (byte *)param_2[1]) && (bVar1 = *pbVar5, bVar1 < 0x80)) {
    *param_2 = pbVar5 + 1;
    uVar6 = (ulonglong)bVar1;
  }
  else {
    uVar7 = FUN_1801a6740(param_2,&local_18);
    uVar6 = local_18;
    if (local_10 == '\0') goto LAB_1801c3995;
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
LAB_1801c3969:
    return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
  }
  goto LAB_1801c3835;
}

