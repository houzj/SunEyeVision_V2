
void FUN_1801a61f0(undefined8 *param_1)

{
  byte bVar1;
  byte *pbVar2;
  longlong lVar3;
  uint uVar4;
  bool bVar6;
  uint uVar5;
  
  pbVar2 = (byte *)*param_1;
  uVar4 = 0;
  if (pbVar2 < (byte *)param_1[1]) {
    bVar1 = *pbVar2;
    uVar4 = (uint)bVar1;
    uVar5 = (uint)bVar1;
    if (bVar1 < 0x80) {
      *param_1 = pbVar2 + 1;
      bVar6 = true;
      goto LAB_1801a622d;
    }
  }
  lVar3 = FUN_1801a6560(param_1,uVar4);
  bVar6 = -1 < lVar3;
  uVar5 = (uint)lVar3;
LAB_1801a622d:
  uVar4 = 0;
  if (bVar6) {
    uVar4 = uVar5;
  }
  FUN_1801a6160(param_1,uVar4);
  return;
}

