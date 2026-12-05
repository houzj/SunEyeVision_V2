
void FUN_18014a09c(longlong param_1)

{
  longlong lVar1;
  
  lVar1 = *(longlong *)(param_1 + 0x70);
  *(longlong *)(param_1 + 0x88) = lVar1;
  while (lVar1 != 0) {
    lVar1 = *(longlong *)(param_1 + 0x88);
    *(undefined8 *)(param_1 + 0x88) = *(undefined8 *)(lVar1 + 0x48);
    (**(code **)(lVar1 + 0x50))(lVar1,0);
    lVar1 = *(longlong *)(param_1 + 0x88);
  }
  return;
}

