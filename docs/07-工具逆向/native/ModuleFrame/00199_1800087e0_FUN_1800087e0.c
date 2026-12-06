
byte * FUN_1800087e0(longlong param_1,undefined8 param_2,byte *param_3)

{
  undefined8 uVar1;
  byte bVar2;
  byte *pbVar3;
  uint uVar4;
  
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    param_3 = (byte *)FUN_180001db0(1,*(undefined4 *)(param_1 + 0x20));
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x18);
    *param_3 = 0x12;
    param_3 = (byte *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    uVar4 = *(uint *)(param_1 + 0x24);
    *param_3 = 0x18;
    while( true ) {
      pbVar3 = param_3 + 1;
      bVar2 = (byte)uVar4;
      if (uVar4 < 0x80) break;
      uVar4 = uVar4 >> 7;
      *pbVar3 = bVar2 | 0x80;
      param_3 = pbVar3;
    }
    *pbVar3 = bVar2;
    param_3 = param_3 + 2;
  }
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    return param_3;
  }
  pbVar3 = (byte *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  return pbVar3;
}

