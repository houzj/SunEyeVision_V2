
void FUN_18072d160(int param_1,longlong *param_2,undefined1 param_3,byte *param_4)

{
  byte *pbVar1;
  byte bVar2;
  uint uVar3;
  ulonglong uVar4;
  
  for (uVar3 = param_1 * 8 | 2; 0x7f < uVar3; uVar3 = uVar3 >> 7) {
    *param_4 = (byte)uVar3 | 0x80;
    param_4 = param_4 + 1;
  }
  *param_4 = (byte)uVar3;
  uVar4 = (**(code **)(*param_2 + 0x70))(param_2);
  uVar3 = (uint)uVar4;
  while( true ) {
    pbVar1 = param_4 + 1;
    bVar2 = (byte)uVar4;
    if (uVar3 < 0x80) break;
    uVar4 = uVar4 >> 7 & 0x1ffffff;
    *pbVar1 = bVar2 | 0x80;
    uVar3 = (uint)uVar4;
    param_4 = pbVar1;
  }
  *pbVar1 = bVar2;
                    /* WARNING: Could not recover jumptable at 0x00018072d1f5. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_2 + 0x78))(param_2,param_3,param_4 + 2);
  return;
}

