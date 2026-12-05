
ulonglong FUN_1806f44b0(undefined8 *param_1,undefined4 param_2,undefined8 param_3)

{
  byte *pbVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  byte bVar4;
  uint uVar5;
  
  pbVar1 = (byte *)*param_1;
  bVar4 = 0;
  if (pbVar1 < (byte *)param_1[1]) {
    bVar4 = *pbVar1;
    uVar5 = (uint)bVar4;
    if (bVar4 < 0x80) {
      *param_1 = pbVar1 + 1;
      goto code_r0x0001806f44e8;
    }
  }
  uVar3 = FUN_1806f7de0(param_1,bVar4);
  uVar5 = (uint)uVar3;
  if ((longlong)uVar3 < 0) {
    return uVar3 & 0xffffffffffffff00;
  }
code_r0x0001806f44e8:
  uVar2 = FUN_1806f67c0(param_3,param_2);
  uVar3 = func_0x0001806f7bc0(param_1,uVar2,uVar5);
  return uVar3;
}

