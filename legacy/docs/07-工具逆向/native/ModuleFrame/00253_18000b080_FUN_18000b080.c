
ulonglong FUN_18000b080(longlong param_1,undefined8 *param_2)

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
  
LAB_18000b095:
  do {
    while( true ) {
      pbVar5 = (byte *)*param_2;
      uVar7 = 0;
      if (pbVar5 < (byte *)param_2[1]) break;
LAB_18000b0b3:
      uVar4 = FUN_1801a6440(param_2,uVar7);
      uVar7 = (ulonglong)uVar4;
      *(uint *)(param_2 + 4) = uVar4;
      uVar4 = uVar4 - 1;
      pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
      if (uVar4 < 0x7f) goto LAB_18000b0ce;
LAB_18000b0e4:
      if (((int)uVar7 == 0) ||
         (pbVar5 = (byte *)(uVar7 & 0xffffffffffffff07), (char)pbVar5 == '\x04'))
      goto LAB_18000b1ed;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar6 = FUN_180001be0();
      }
      else {
        uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      uVar6 = FUN_1801a2980(param_2,uVar7,uVar6);
      if ((char)uVar6 == '\0') {
LAB_18000b219:
        return uVar6 & 0xffffffffffffff00;
      }
    }
    bVar1 = *pbVar5;
    uVar7 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto LAB_18000b0b3;
    pbVar5 = pbVar5 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar5;
LAB_18000b0ce:
    iVar3 = (int)(uVar7 >> 3);
    if (iVar3 != 1) break;
    if ((int)uVar7 != 8) goto LAB_18000b0e4;
    pbVar5 = (byte *)*param_2;
    if ((pbVar5 < (byte *)param_2[1]) && (bVar1 = *pbVar5, bVar1 < 0x80)) {
      *param_2 = pbVar5 + 1;
      uVar7 = (ulonglong)bVar1;
    }
    else {
      uVar6 = FUN_1801a6740(param_2,&local_18);
      uVar7 = local_18;
      if (local_10 == '\0') goto LAB_18000b219;
    }
    *(ulonglong *)(param_1 + 0x18) = uVar7 >> 1 ^ -(ulonglong)((uint)uVar7 & 1);
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    pcVar2 = (char *)*param_2;
    if ((pcVar2 < (char *)param_2[1]) && (*pcVar2 == '\x10')) {
      *param_2 = pcVar2 + 1;
      goto LAB_18000b183;
    }
  } while( true );
  if ((iVar3 != 2) || ((int)uVar7 != 0x10)) goto LAB_18000b0e4;
LAB_18000b183:
  pbVar5 = (byte *)*param_2;
  uVar6 = 0;
  if ((pbVar5 < (byte *)param_2[1]) && (uVar6 = (ulonglong)*pbVar5, *pbVar5 < 0x80)) {
    *param_2 = pbVar5 + 1;
  }
  else {
    uVar6 = FUN_1801a6560(param_2,uVar6);
    if ((longlong)uVar6 < 0) goto LAB_18000b219;
  }
  *(uint *)(param_1 + 0x20) = (uint)(uVar6 >> 1) & 0x7fffffff ^ -((uint)uVar6 & 1);
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
  pbVar5 = (byte *)param_2[1];
  if (((byte *)*param_2 == pbVar5) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar5 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_18000b1ed:
    return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
  }
  goto LAB_18000b095;
}

