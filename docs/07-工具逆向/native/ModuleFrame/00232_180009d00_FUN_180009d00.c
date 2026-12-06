
byte * FUN_180009d00(longlong param_1,undefined8 param_2,byte *param_3)

{
  undefined8 uVar1;
  byte bVar2;
  byte *pbVar3;
  uint uVar4;
  
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    uVar4 = *(uint *)(param_1 + 0x20);
    *param_3 = 8;
    while( true ) {
      param_3 = param_3 + 1;
      bVar2 = (byte)uVar4;
      if (uVar4 < 0x80) break;
      uVar4 = uVar4 >> 7;
      *param_3 = bVar2 | 0x80;
    }
    *param_3 = bVar2;
    param_3 = param_3 + 1;
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x18);
    *param_3 = 0x12;
    param_3 = (byte *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    pbVar3 = (byte *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
    return pbVar3;
  }
  return param_3;
}

