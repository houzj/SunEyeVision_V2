
undefined4 FUN_180002ee0(undefined4 param_1)

{
  uint uVar1;
  undefined4 uVar2;
  
  uVar1 = func_0x000180002d1c(0,param_1);
  if (uVar1 < 0x80) {
    uVar2 = *(undefined4 *)((longlong)(int)uVar1 * 0x10 + 0x18085d23c);
  }
  else {
    uVar2 = 0;
  }
  return uVar2;
}

