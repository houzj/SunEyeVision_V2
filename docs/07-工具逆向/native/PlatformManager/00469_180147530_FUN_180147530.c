
undefined4 FUN_180147530(longlong param_1,longlong param_2)

{
  int iVar1;
  undefined4 uStack_4;
  
  func_0x00018014a194(*(undefined8 *)(*(longlong *)(param_1 + 0x10) + 0x248),
                      *(longlong *)(param_2 + 0x10) + 8,0);
  *(undefined8 *)(*(longlong *)(param_2 + 0x10) + 0x260) =
       *(undefined8 *)(*(longlong *)(param_1 + 0x10) + 0x260);
  *(undefined4 *)(*(longlong *)(param_2 + 0x10) + 600) =
       *(undefined4 *)(*(longlong *)(param_1 + 0x10) + 600);
  *(undefined8 *)(*(longlong *)(param_2 + 0x10) + 0x2c8) =
       *(undefined8 *)(*(longlong *)(param_1 + 0x10) + 0x2c8);
  *(undefined8 *)(*(longlong *)(param_2 + 0x10) + 0x248) =
       *(undefined8 *)(*(longlong *)(param_1 + 0x10) + 0x248);
  iVar1 = func_0x00018014d3dc(*(longlong *)(param_1 + 0x10) + 8,*(longlong *)(param_2 + 0x10) + 8);
  if (iVar1 == 0) {
    **(undefined4 **)(param_2 + 0x10) = 3;
    iVar1 = FUN_18014d3f8(*(longlong *)(param_2 + 0x10) + 8,FUN_1801478e0,FUN_1801476a0);
    uStack_4 = 0xffffffff;
    if (iVar1 == 0) {
      uStack_4 = 0;
    }
  }
  else {
    uStack_4 = 0xffffffff;
  }
  return uStack_4;
}

