
ulonglong FUN_180571810(undefined8 *param_1,uint *param_2)

{
  byte *pbVar1;
  uint uVar2;
  ulonglong uVar3;
  
  pbVar1 = (byte *)*param_1;
  uVar3 = 0;
  if ((pbVar1 < (byte *)param_1[1]) && (uVar3 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
    *param_1 = pbVar1 + 1;
  }
  else {
    uVar3 = FUN_1806f7de0(param_1,uVar3);
    if ((longlong)uVar3 < 0) {
      return uVar3 & 0xffffffffffffff00;
    }
  }
  uVar2 = (uint)(uVar3 >> 1) & 0x7fffffff ^ -((uint)uVar3 & 1);
  *param_2 = uVar2;
  return CONCAT71((uint7)(uint3)(uVar2 >> 8),1);
}

