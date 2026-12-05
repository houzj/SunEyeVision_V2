
void FUN_180147f70(longlong *param_1,int param_2)

{
  longlong lVar1;
  
  lVar1 = *param_1;
  func_0x00018074608e(param_1);
  if (param_2 == 0) {
    FUN_18014d3f8(lVar1 + 8,FUN_1801478e0,FUN_1801476a0);
    (**(code **)(lVar1 + 0x2c8))(4,*(undefined8 *)(lVar1 + 0x268),0,0);
  }
  else if (*(int *)(lVar1 + 0x1c0) != 0) {
    FUN_18014fa30(lVar1 + 0x1c8,FUN_180147d90,(longlong)*(int *)(lVar1 + 0x2b0),0);
  }
  return;
}

