
undefined8 FUN_1806f0e00(undefined8 *param_1,uint *param_2)

{
  byte *pbVar1;
  longlong lVar2;
  byte bVar3;
  uint uVar4;
  
  pbVar1 = (byte *)*param_1;
  bVar3 = 0;
  if (pbVar1 < (byte *)param_1[1]) {
    bVar3 = *pbVar1;
    uVar4 = (uint)bVar3;
    if (bVar3 < 0x80) {
      *param_1 = pbVar1 + 1;
      goto code_r0x0001806f0e28;
    }
  }
  lVar2 = FUN_1806f7de0(param_1,bVar3);
  uVar4 = (uint)lVar2;
  if (lVar2 < 0) {
    return 0;
  }
code_r0x0001806f0e28:
  *param_2 = uVar4;
  return 1;
}

