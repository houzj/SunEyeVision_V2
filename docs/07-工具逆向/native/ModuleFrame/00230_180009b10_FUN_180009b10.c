
ulonglong FUN_180009b10(longlong param_1,longlong *param_2)

{
  char *pcVar1;
  int iVar2;
  longlong lVar3;
  uint uVar4;
  byte *pbVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  byte bVar8;
  
LAB_180009b25:
  do {
    while( true ) {
      pbVar5 = (byte *)*param_2;
      uVar7 = 0;
      if (pbVar5 < (byte *)param_2[1]) break;
LAB_180009b43:
      uVar4 = FUN_1801a6440(param_2,uVar7);
      uVar7 = (ulonglong)uVar4;
      *(uint *)(param_2 + 4) = uVar4;
      uVar4 = uVar4 - 1;
      pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
      if (uVar4 < 0x7f) goto LAB_180009b5e;
LAB_180009b74:
      if (((int)uVar7 == 0) ||
         (pbVar5 = (byte *)(uVar7 & 0xffffffffffffff07), (char)pbVar5 == '\x04'))
      goto LAB_180009c4d;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar6 = FUN_180001be0();
      }
      else {
        uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      uVar7 = FUN_1801a2980(param_2,uVar7,uVar6);
      if ((char)uVar7 == '\0') goto LAB_180009c79;
    }
    bVar8 = *pbVar5;
    uVar7 = (ulonglong)bVar8;
    if ((char)bVar8 < '\x01') goto LAB_180009b43;
    pbVar5 = pbVar5 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar8;
    *param_2 = (longlong)pbVar5;
LAB_180009b5e:
    iVar2 = (int)(uVar7 >> 3);
    if (iVar2 == 1) {
      if ((int)uVar7 != 8) goto LAB_180009b74;
      bVar8 = 0;
      if ((byte *)*param_2 < (byte *)param_2[1]) {
        bVar8 = *(byte *)*param_2;
        if (0x7f < bVar8) goto LAB_180009bc5;
        *(uint *)(param_1 + 0x20) = (uint)bVar8;
        *param_2 = *param_2 + 1;
      }
      else {
LAB_180009bc5:
        uVar7 = FUN_1801a6560(param_2,bVar8);
        *(int *)(param_1 + 0x20) = (int)uVar7;
        if ((longlong)uVar7 < 0) goto LAB_180009c79;
      }
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      pcVar1 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar1) || (*pcVar1 != '\x12')) goto LAB_180009b25;
      *param_2 = (longlong)(pcVar1 + 1);
    }
    else if ((iVar2 != 2) || ((int)uVar7 != 0x12)) goto LAB_180009b74;
    lVar3 = DAT_1802b15e8;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
    if (*(longlong *)(param_1 + 0x18) == lVar3) {
      FUN_180001ac0(param_1 + 0x18);
    }
    uVar7 = FUN_18019dfe0(param_2);
    if ((char)uVar7 == '\0') {
LAB_180009c79:
      return uVar7 & 0xffffffffffffff00;
    }
    pbVar5 = (byte *)param_2[1];
    if (((byte *)*param_2 == pbVar5) &&
       ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
        (pbVar5 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
        *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
      *(undefined4 *)(param_2 + 4) = 0;
      *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_180009c4d:
      return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
    }
  } while( true );
}

