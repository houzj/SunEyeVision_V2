
undefined8
FUN_180731a70(longlong param_1,undefined4 param_2,undefined1 param_3,longlong *param_4,
             undefined8 param_5)

{
  byte *pbVar1;
  byte bVar2;
  longlong lVar3;
  undefined8 uVar4;
  longlong lStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined4 uStack_40;
  undefined4 auStack_38 [2];
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined8 uStack_20;
  
  uStack_40 = 0;
  lStack_58 = 0;
  uStack_50 = 0;
  uStack_48 = 0;
  uStack_20 = 0;
  uStack_30 = 0;
  uStack_2c = 0;
  uStack_28 = 0;
  uStack_24 = 0;
  auStack_38[0] = param_2;
  lVar3 = FUN_18072e5c0(0,auStack_38);
  FUN_18072e8c0(param_1,&lStack_58,0,lVar3 + 0x20,lVar3);
  lVar3 = lStack_58;
  *(undefined8 *)(lStack_58 + 0x38) = param_5;
  if ((char)uStack_50 != '\0') {
    *(byte *)(lStack_58 + 0x32) = *(byte *)(lStack_58 + 0x32) & 0xf;
    *(undefined1 *)(lStack_58 + 0x30) = param_3;
    *(undefined1 *)(lStack_58 + 0x31) = 0;
    uVar4 = (**(code **)(*param_4 + 0x10))(param_4,*(undefined8 *)(param_1 + 0x10));
    pbVar1 = (byte *)(lVar3 + 0x32);
    *pbVar1 = *pbVar1 & 0xf0;
    *(undefined8 *)(lVar3 + 0x28) = uVar4;
    return uVar4;
  }
  bVar2 = *(byte *)(lStack_58 + 0x32) & 0xf0;
  *(byte *)(lStack_58 + 0x32) = bVar2;
  if (bVar2 != 0) {
                    /* WARNING: Could not recover jumptable at 0x000180731b4b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar4 = (**(code **)(**(longlong **)(lStack_58 + 0x28) + 0x18))
                      (*(longlong **)(lStack_58 + 0x28),param_4);
    return uVar4;
  }
  return *(undefined8 *)(lStack_58 + 0x28);
}

