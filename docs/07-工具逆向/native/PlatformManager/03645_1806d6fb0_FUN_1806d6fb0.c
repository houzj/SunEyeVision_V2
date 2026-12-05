
undefined1 FUN_1806d6fb0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined1 uVar1;
  longlong alStack_20 [3];
  
  alStack_20[0] = 0;
  alStack_20[1] = 0;
  alStack_20[2] = 0;
  FUN_1806d6b00(0,alStack_20,param_3,param_4,0xfffffffffffffffe);
  uVar1 = FUN_1806d7090(*(undefined8 *)(*(longlong *)(param_1 + 0x18) + 0x10),alStack_20,param_2);
  if (alStack_20[0] != 0) {
    func_0x000180745cac();
  }
  return uVar1;
}

