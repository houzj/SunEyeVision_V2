
ulonglong FUN_1801c2740(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  char *pcVar2;
  int iVar3;
  uint uVar4;
  byte *pbVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  
LAB_1801c2755:
  do {
    while( true ) {
      pbVar5 = (byte *)*param_2;
      uVar8 = 0;
      if (pbVar5 < (byte *)param_2[1]) break;
LAB_1801c2773:
      uVar4 = FUN_1801a6440(param_2,uVar8);
      uVar8 = (ulonglong)uVar4;
      *(uint *)(param_2 + 4) = uVar4;
      uVar4 = uVar4 - 1;
      pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
      if (uVar4 < 0x7f) goto LAB_1801c278e;
LAB_1801c27a0:
      if (((int)uVar8 == 0) ||
         (pbVar5 = (byte *)(uVar8 & 0xffffffffffffff07), (char)pbVar5 == '\x04'))
      goto LAB_1801c285e;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar6 = FUN_180001be0();
      }
      else {
        uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      uVar8 = FUN_1801a2980(param_2,uVar8,uVar6);
      if ((char)uVar8 == '\0') {
LAB_1801c288a:
        return uVar8 & 0xffffffffffffff00;
      }
    }
    bVar1 = *pbVar5;
    uVar8 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto LAB_1801c2773;
    pbVar5 = pbVar5 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar5;
LAB_1801c278e:
    iVar3 = (int)(uVar8 >> 3);
    if (iVar3 != 1) break;
    if ((int)uVar8 != 10) goto LAB_1801c27a0;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == DAT_1802b15e8) {
      FUN_180001ac0(param_1 + 0x18);
    }
    uVar8 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)uVar8 == '\0') goto LAB_1801c288a;
    pcVar2 = (char *)*param_2;
    if ((pcVar2 < (char *)param_2[1]) && (*pcVar2 == '\x12')) {
      *param_2 = pcVar2 + 1;
      goto LAB_1801c281d;
    }
  } while( true );
  if ((iVar3 != 2) || ((int)uVar8 != 0x12)) goto LAB_1801c27a0;
LAB_1801c281d:
  uVar7 = FUN_180192470(param_1);
  uVar8 = FUN_1801b4db0(param_2,uVar7);
  if ((char)uVar8 == '\0') goto LAB_1801c288a;
  pbVar5 = (byte *)param_2[1];
  if (((byte *)*param_2 == pbVar5) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar5 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c285e:
    return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
  }
  goto LAB_1801c2755;
}

