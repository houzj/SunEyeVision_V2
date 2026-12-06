
ulonglong FUN_1801a2c40(undefined8 *param_1,undefined4 param_2,undefined8 param_3)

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
      goto LAB_1801a2c78;
    }
  }
  uVar3 = FUN_1801a6560(param_1,bVar4);
  uVar5 = (uint)uVar3;
  if ((longlong)uVar3 < 0) {
    return uVar3 & 0xffffffffffffff00;
  }
LAB_1801a2c78:
  uVar2 = FUN_1801a4f10(param_3,param_2);
  uVar3 = FUN_1801a6340(param_1,uVar2,uVar5);
  return uVar3;
}

