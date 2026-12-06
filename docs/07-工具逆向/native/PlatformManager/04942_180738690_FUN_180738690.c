
int FUN_180738690(longlong param_1,undefined8 param_2,uint *param_3)

{
  int iVar1;
  byte abStackX_8 [8];
  
  iVar1 = (**(code **)(param_1 + 8))(*(undefined8 *)(param_1 + 0x38),param_2,abStackX_8,1);
  if (iVar1 == 1) {
    *param_3 = (uint)abStackX_8[0];
    return 0;
  }
  iVar1 = (**(code **)(param_1 + 0x30))(*(undefined8 *)(param_1 + 0x38),param_2);
  return -(uint)(iVar1 != 0);
}

