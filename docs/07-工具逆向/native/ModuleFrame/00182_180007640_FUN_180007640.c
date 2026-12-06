
undefined8 FUN_180007640(undefined8 *param_1,uint *param_2)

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
      goto LAB_180007668;
    }
  }
  lVar2 = FUN_1801a6560(param_1,bVar3);
  uVar4 = (uint)lVar2;
  if (lVar2 < 0) {
    return 0;
  }
LAB_180007668:
  *param_2 = uVar4;
  return 1;
}

