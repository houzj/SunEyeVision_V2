
undefined8
FUN_1801df810(longlong param_1,undefined4 param_2,undefined1 param_3,longlong *param_4,
             undefined8 param_5)

{
  byte *pbVar1;
  byte bVar2;
  longlong lVar3;
  undefined8 uVar4;
  longlong local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  undefined4 local_40;
  undefined4 local_38 [2];
  undefined4 local_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined8 local_20;
  
  local_40 = 0;
  local_58 = 0;
  uStack_50 = 0;
  local_48 = 0;
  local_20 = 0;
  local_30 = 0;
  uStack_2c = 0;
  uStack_28 = 0;
  uStack_24 = 0;
  local_38[0] = param_2;
  lVar3 = FUN_1801dc3c0(0,local_38);
  FUN_1801dc6c0(param_1,&local_58,0,lVar3 + 0x20,lVar3);
  lVar3 = local_58;
  *(undefined8 *)(local_58 + 0x38) = param_5;
  if ((char)uStack_50 != '\0') {
    *(byte *)(local_58 + 0x32) = *(byte *)(local_58 + 0x32) & 0xf;
    *(undefined1 *)(local_58 + 0x30) = param_3;
    *(undefined1 *)(local_58 + 0x31) = 0;
    uVar4 = (**(code **)(*param_4 + 0x10))(param_4,*(undefined8 *)(param_1 + 0x10));
    pbVar1 = (byte *)(lVar3 + 0x32);
    *pbVar1 = *pbVar1 & 0xf0;
    *(undefined8 *)(lVar3 + 0x28) = uVar4;
    return uVar4;
  }
  bVar2 = *(byte *)(local_58 + 0x32) & 0xf0;
  *(byte *)(local_58 + 0x32) = bVar2;
  if (bVar2 != 0) {
                    /* WARNING: Could not recover jumptable at 0x0001801df8eb. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar4 = (**(code **)(**(longlong **)(local_58 + 0x28) + 0x18))
                      (*(longlong **)(local_58 + 0x28),param_4);
    return uVar4;
  }
  return *(undefined8 *)(local_58 + 0x28);
}

