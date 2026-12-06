
undefined4 FUN_180005d74(longlong param_1,uint param_2,undefined8 param_3,undefined8 param_4)

{
  undefined4 uVar1;
  longlong lVar2;
  uint uVar3;
  longlong lVar4;
  
  lVar2 = func_0x0001807466ac(param_2,0x38);
  uVar3 = 0;
  if (lVar2 == 0) {
    uVar1 = 0xd;
  }
  else {
    if (param_2 != 0) {
      lVar4 = lVar2 - param_1;
      do {
        func_0x000180746604(lVar4 + param_1,param_1,0x38);
        *(uint *)(lVar4 + 0x14 + param_1) = uVar3;
        uVar3 = uVar3 + 1;
        param_1 = param_1 + 0x38;
      } while (uVar3 < param_2);
    }
    func_0x0001807466b8(lVar2,param_2,0x38,FUN_180005d44);
    uVar1 = FUN_1800056f4(lVar2,param_2,param_3,param_4,0xe);
    func_0x00018074608e(lVar2);
  }
  return uVar1;
}

