
ulonglong FUN_1801bf4e0(longlong param_1,undefined8 *param_2)

{
  char *pcVar1;
  int iVar2;
  uint uVar3;
  byte *pbVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  byte bVar7;
  
LAB_1801bf4f5:
  do {
    while( true ) {
      pbVar4 = (byte *)*param_2;
      uVar6 = 0;
      if (pbVar4 < (byte *)param_2[1]) break;
LAB_1801bf513:
      uVar3 = FUN_1801a6440(param_2,uVar6);
      uVar6 = (ulonglong)uVar3;
      *(uint *)(param_2 + 4) = uVar3;
      uVar3 = uVar3 - 1;
      pbVar4 = (byte *)(ulonglong)CONCAT31((int3)(uVar3 >> 8),uVar3 < 0x7f);
      if (uVar3 < 0x7f) goto LAB_1801bf52e;
LAB_1801bf544:
      if (((int)uVar6 == 0) ||
         (pbVar4 = (byte *)(uVar6 & 0xffffffffffffff07), (char)pbVar4 == '\x04'))
      goto LAB_1801bf62f;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar5 = FUN_180001be0();
      }
      else {
        uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      uVar6 = FUN_1801a2980(param_2,uVar6,uVar5);
      if ((char)uVar6 == '\0') goto LAB_1801bf65b;
    }
    bVar7 = *pbVar4;
    uVar6 = (ulonglong)bVar7;
    if ((char)bVar7 < '\x01') goto LAB_1801bf513;
    pbVar4 = pbVar4 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar7;
    *param_2 = pbVar4;
LAB_1801bf52e:
    iVar2 = (int)(uVar6 >> 3);
    if (iVar2 == 1) {
      if ((int)uVar6 != 8) goto LAB_1801bf544;
      pbVar4 = (byte *)*param_2;
      bVar7 = 0;
      if (pbVar4 < (byte *)param_2[1]) {
        bVar7 = *pbVar4;
        uVar6 = (ulonglong)bVar7;
        if (0x7f < bVar7) goto LAB_1801bf595;
        *param_2 = pbVar4 + 1;
      }
      else {
LAB_1801bf595:
        uVar6 = FUN_1801a6560(param_2,bVar7);
        if ((longlong)uVar6 < 0) goto LAB_1801bf65b;
      }
      *(int *)(param_1 + 0x18) = (int)uVar6;
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      pcVar1 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar1) || (*pcVar1 != '\x10')) goto LAB_1801bf4f5;
      *param_2 = pcVar1 + 1;
    }
    else if ((iVar2 != 2) || ((int)uVar6 != 0x10)) goto LAB_1801bf544;
    pbVar4 = (byte *)*param_2;
    uVar3 = 0;
    if ((pbVar4 < (byte *)param_2[1]) && (uVar3 = (uint)*pbVar4, *pbVar4 < 0x80)) {
      *param_2 = pbVar4 + 1;
    }
    else {
      uVar6 = FUN_1801a6560(param_2,uVar3);
      uVar3 = (uint)uVar6;
      if ((longlong)uVar6 < 0) {
LAB_1801bf65b:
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
LAB_1801bf62f:
      return CONCAT71((int7)((ulonglong)pbVar4 >> 8),1);
    }
  } while( true );
}

