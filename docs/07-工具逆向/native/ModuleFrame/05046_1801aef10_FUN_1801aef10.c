
ulonglong FUN_1801aef10(byte *param_1,int *param_2)

{
  uint uVar1;
  int iVar2;
  ulonglong uVar3;
  int iVar4;
  byte *pbVar5;
  byte *pbVar6;
  
  uVar3 = 0;
  pbVar5 = param_1;
  if (0xf < *(ulonglong *)(param_1 + 0x18)) {
    pbVar5 = *(byte **)param_1;
  }
  pbVar6 = pbVar5 + *(longlong *)(param_1 + 0x10);
  while( true ) {
    iVar2 = (int)uVar3;
    if (pbVar6 <= pbVar5) {
      *param_2 = iVar2;
      return CONCAT71((int7)(uVar3 >> 8),1);
    }
    iVar4 = *pbVar5 - 0x30;
    if ((9 < iVar4) || (iVar4 < 0)) {
      *param_2 = iVar2;
      return uVar3 & 0xffffffffffffff00;
    }
    if (iVar2 < -0xccccccc) break;
    uVar1 = iVar2 * 10;
    uVar3 = (ulonglong)uVar1;
    if ((int)uVar1 < (int)(*pbVar5 + 0x7fffffd0)) break;
    pbVar5 = pbVar5 + 1;
    uVar3 = (ulonglong)(uVar1 - iVar4);
  }
  *param_2 = -0x80000000;
  return uVar3 & 0xffffffffffffff00;
}

