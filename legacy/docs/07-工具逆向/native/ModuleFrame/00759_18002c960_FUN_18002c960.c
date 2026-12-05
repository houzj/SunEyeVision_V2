
undefined8 FUN_18002c960(short *param_1)

{
  short sVar1;
  undefined8 uVar2;
  
  sVar1 = *param_1;
  uVar2 = 0;
  if (sVar1 < 0x202) {
    if (sVar1 == 0x201) {
      uVar2 = (**(code **)(*(longlong *)(param_1 + 4) + 0x10))(param_1 + 4);
      return uVar2;
    }
    if (sVar1 == 6) {
      uVar2 = (**(code **)(*(longlong *)(param_1 + 0x168) + 0x10))();
      return uVar2;
    }
    if (sVar1 == 0xbd) {
      uVar2 = (**(code **)(*(longlong *)(param_1 + 200) + 0x10))();
      return uVar2;
    }
    if (sVar1 == 0xbe) {
      uVar2 = (**(code **)(*(longlong *)(param_1 + 0x8c) + 0x10))();
      return uVar2;
    }
    if (sVar1 == 0xfd) {
      uVar2 = (**(code **)(*(longlong *)(param_1 + 0x5c) + 0x10))();
      return uVar2;
    }
  }
  else if (sVar1 == 0x203) {
    uVar2 = (**(code **)(*(longlong *)(param_1 + 0x104) + 0x10))();
  }
  else {
    if (sVar1 == 0x205) {
      uVar2 = (**(code **)(*(longlong *)(param_1 + 0x30) + 0x10))(param_1 + 0x30);
      return uVar2;
    }
    if (sVar1 == 0x27e) {
      uVar2 = (**(code **)(*(longlong *)(param_1 + 0x138) + 0x10))();
      return uVar2;
    }
  }
  return uVar2;
}

