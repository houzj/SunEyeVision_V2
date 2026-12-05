
void FUN_180163b70(longlong param_1)

{
  ushort *puVar1;
  uint uVar2;
  short sVar3;
  short *psVar4;
  ulonglong uVar5;
  uint uVar6;
  ulonglong uVar7;
  
  uVar7 = (ulonglong)*(uint *)(param_1 + 0x74);
  uVar2 = *(uint *)(param_1 + 0x44);
  uVar5 = (ulonglong)uVar2;
  psVar4 = (short *)(*(longlong *)(param_1 + 0x68) + uVar7 * 2);
  do {
    puVar1 = (ushort *)(psVar4 + -1);
    psVar4 = psVar4 + -1;
    if (*puVar1 < uVar2) {
      sVar3 = 0;
    }
    else {
      sVar3 = *puVar1 - (short)uVar2;
    }
    *psVar4 = sVar3;
    uVar6 = (int)uVar7 - 1;
    uVar7 = (ulonglong)uVar6;
  } while (uVar6 != 0);
  psVar4 = (short *)(*(longlong *)(param_1 + 0x60) + uVar5 * 2);
  do {
    puVar1 = (ushort *)(psVar4 + -1);
    psVar4 = psVar4 + -1;
    if (*puVar1 < uVar2) {
      sVar3 = 0;
    }
    else {
      sVar3 = *puVar1 - (short)uVar2;
    }
    *psVar4 = sVar3;
    uVar6 = (int)uVar5 - 1;
    uVar5 = (ulonglong)uVar6;
  } while (uVar6 != 0);
  return;
}

